using System.Text.Json;
using Npgsql;
using Wolverine.Actors;

namespace Spike10.Run;

// One event of a cab. Its number is the message's, and 0 for one that Wolverine recorded by itself
public record Recorded(Guid Cab, long Version, string Type, int No, string Copy, DateTimeOffset? SentAt, DateTimeOffset At);

// One database with its copies of the small Fleet, for one run
public sealed class Stage : IAsyncDisposable
{
    public const int Slots = 4;
    private static readonly SemaphoreSlim Starting = new(6); // Each start writes and builds code, which would slow the runs beside it
    private static int _fours;
    private readonly string _name;
    private readonly List<Child> _copies = [];

    public NpgsqlDataSource Source { get; }
    public Watcher Watcher { get; private set; } = null!;
    public Guid[][] Cabs { get; } // By the slot they are in
    public Child A => _copies[0];
    public Child B => _copies[1];

    private Stage(string connection, string name, int cabs)
    {
        _name = name;
        Source = NpgsqlDataSource.Create(connection + ";Maximum Pool Size=5");
        Cabs = [.. Enumerable.Range(0, Slots).Select(slot => Some(slot).Take(cabs).ToArray())];

        static IEnumerable<Guid> Some(int slot)
        {
            while (true)
                if (Guid.NewGuid() is var id && ActorIdentity.SlotFor(ActorIdentity.PlacementHash($"{ActorIdentity.UriFor("cab", id)}"), Slots) == slot) yield return id;
        }
    }

    public static async Task<Stage> SetAsync(string server, int cabs, Dictionary<string, string>? settings = null, int copies = 2, bool onFour = false)
    {
        // Both copies on the same four processors of the PC, others than those of the run before
        nint? processors = onFour ? (nint)(0xFL << (4 * (Interlocked.Increment(ref _fours) % (Environment.ProcessorCount / 4)))) : null;
        await Starting.WaitAsync();
        var name = $"run_{Guid.NewGuid():N}";
        Stage? stage = null;
        try
        {
            await using (var admin = NpgsqlDataSource.Create(server + ";Maximum Pool Size=1")) await admin.CreateCommand($"create database {name}").ExecuteNonQueryAsync();
            var connection = new NpgsqlConnectionStringBuilder(server) { Database = name }.ConnectionString;
            stage = new Stage(connection, name, cabs);
            for (var copy = 0; copy < copies; copy++) stage._copies.Add(await Child.StartAsync($"{(char)('A' + copy)}", connection, settings ?? [], processors)); // The first one makes the tables
            stage.Watcher = new Watcher(stage.Source);

            // Each copy has its share of the slots, and nothing has changed for 3 seconds
            await stage.UntilAsync(() => stage.Watcher.All.Where(x => x.At > DateTimeOffset.UtcNow.AddSeconds(-3)).ToArray() is { Length: > 10 } last
                && last.All(x => x.Alive.Count == copies && x.Leader != null && x.Slots.All(y => y != null) && x.Slots.CountBy(y => y!.Value).All(y => y.Value == Slots / copies)
                    && x.Slots.SequenceEqual(last[0].Slots) && x.Leader == last[0].Leader), "the copies share the slots", 120);

            await stage.A.AskAsync("start " + string.Join(' ', stage.Cabs.SelectMany(x => x)), 60);
            await stage.UntilAsync(async () => await stage.CountAsync("select count(*) from fleet.wolverine_actors") == cabs * Slots, "the cabs are there", 60);
            return stage;
        }
        catch
        {
            if (stage != null) await stage.DisposeAsync();
            throw;
        }
        finally
        {
            Starting.Release();
        }
    }

    public Child? Leader => _copies.SingleOrDefault(x => x.Number == Watcher.Now.Leader);

    public Child Other(Child copy) => copy == A ? B : A;

    // The slots that a copy has now
    public int[] SlotsOf(Child copy) => [.. Watcher.Now.Slots.Index().Where(x => x.Item == copy.Number).Select(x => x.Index)];

    // The slots that it had then
    public int[] SlotsBefore(Child copy, DateTimeOffset at) => [.. Watcher.All.Last(x => x.At < at).Slots.Index().Where(x => x.Item == copy.Number).Select(x => x.Index)];

    public Task UntilAsync(Func<bool> done, string what, int seconds) => UntilAsync(() => Task.FromResult(done()), what, seconds);

    public async Task UntilAsync(Func<Task<bool>> done, string what, int seconds)
    {
        if (!await WithinAsync(done, seconds)) throw new TimeoutException($"{_name}: waited {seconds} s until {what}. {JsonSerializer.Serialize(Watcher?.Now)}");
    }

    // Whether it came to be in that time
    public static async Task<bool> WithinAsync(Func<Task<bool>> done, double seconds)
    {
        var until = DateTimeOffset.UtcNow.AddSeconds(seconds);
        while (!await done())
        {
            if (DateTimeOffset.UtcNow > until) return false;
            await Task.Delay(100);
        }

        return true;
    }

    public async Task<T[]> QueryAsync<T>(string sql, Func<NpgsqlDataReader, T> read)
    {
        await using var command = Source.CreateCommand(sql);
        List<T> rows = [];
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) rows.Add(read(reader));
        return [.. rows];
    }

    public async Task<long> CountAsync(string sql) => (await QueryAsync(sql, r => r.GetInt64(0))).Single();

    // In the order in which each cab recorded them
    public Task<Recorded[]> EventsAsync(Guid? cab = null) => QueryAsync($"""
        select stream_id, version, type, coalesce((data->>'No')::int, 0), coalesce(data->>'Copy', '-'), (data->>'SentAt')::timestamptz, coalesce((data->>'At')::timestamptz, timestamp)
        from fleet.mt_events where type <> 'cab_started'{(cab == null ? "" : $" and stream_id = '{cab}'")} order by stream_id, version
        """, r => new Recorded(r.GetGuid(0), r.GetInt64(1), r.GetString(2), r.GetInt32(3), r.GetString(4), r.IsDBNull(5) ? null : r.GetFieldValue<DateTimeOffset>(5), r.GetFieldValue<DateTimeOffset>(6)));

    public Task<string[]> DeadLettersAsync() => QueryAsync("select message_type || ' with ' || coalesce(exception_type, 'no exception') from fleet.wolverine_dead_letters", r => r.GetString(0));

    // Holds the lock that the way Queues waits for, until it is disposed
    public async Task<NpgsqlConnection> LockAsync()
    {
        var connection = await Source.OpenConnectionAsync();
        await using var command = new NpgsqlCommand("select pg_advisory_lock(10)", connection);
        await command.ExecuteNonQueryAsync();
        return connection;
    }

    public async ValueTask DisposeAsync()
    {
        if (Watcher != null) await Watcher.DisposeAsync();
        await Task.WhenAll(_copies.Select(x => x.DisposeAsync().AsTask()));
        await Source.DisposeAsync();
    }
}
