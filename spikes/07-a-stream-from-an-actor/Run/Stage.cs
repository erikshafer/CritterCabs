using System.Text.Json;
using Npgsql;

namespace Spike07.Run;

public record OfferMade(int No, string Copy, DateTimeOffset SentAt, DateTimeOffset RecordedAt, DateTimeOffset HoldsUntil);

// One database with two copies of the small Fleet, for one run
public sealed class Stage : IAsyncDisposable
{
    public const int Slots = 4;
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private readonly string _connection;
    private readonly string _name;
    private readonly List<Child> _copies = [];

    public NpgsqlDataSource Source { get; }
    public Watcher Watcher { get; private set; } = null!;
    public Child A => _copies[0];
    public Child B => _copies[1];

    // The cabs by the slot they are in
    public ILookup<int, Guid> Cabs { get; private set; } = null!;

    private Stage(string connection, string name)
    {
        (_connection, _name) = (connection, name);
        Source = NpgsqlDataSource.Create(connection);
    }

    public static async Task<Stage> SetAsync(string server, string name, Dictionary<string, string> settings, int cabs = 12, string pool = "")
    {
        await using (var admin = NpgsqlDataSource.Create(server)) await admin.CreateCommand($"create database {name}").ExecuteNonQueryAsync();
        var stage = new Stage(new NpgsqlConnectionStringBuilder(server) { Database = name }.ConnectionString + pool, name);
        try
        {
            stage._copies.Add(await Child.StartAsync("A", stage._connection, settings)); // The first one makes the tables
            stage._copies.Add(await Child.StartAsync("B", stage._connection, settings));
            stage.Watcher = new Watcher(stage.Source);

            // So many cabs, or so many more until every slot has one
            for (var count = cabs; stage.Cabs is not { Count: Slots }; count += cabs)
            {
                stage.A.Tell("start " + string.Join(' ', Enumerable.Range(0, cabs).Select(_ => Guid.NewGuid())));
                await stage.UntilAsync(async () => (await stage.QueryAsync("select 1 from fleet.wolverine_actors", _ => 1)).Count == count, "the cabs are on shift", 60);
                stage.Cabs = (await stage.QueryAsync("select actor_id, placement_hash from fleet.wolverine_actors", r => (Id: Guid.Parse(r.GetString(0)), Slot: (int)(r.GetInt64(1) % Slots))))
                    .ToLookup(x => x.Slot, x => x.Id);
            }

            // Every slot has an owner, each copy has at least one, and nothing has changed for 3 seconds
            await stage.UntilAsync(() =>
            {
                var now = stage.Watcher.Now;
                return Task.FromResult(now.Nodes.Length == 2 && now.Leader != null && now.Slots.All(x => x != null) && now.Slots.Distinct().Count() == 2 &&
                                       DateTimeOffset.UtcNow - now.At > TimeSpan.FromSeconds(3));
            }, "the copies share the slots", 120);
            return stage;
        }
        catch
        {
            await stage.DisposeAsync();
            throw;
        }
    }

    public Child Leader => _copies.Single(x => x.Number == Watcher.Now.Leader);

    public Child Other(Child copy) => copy == A ? B : A;

    // The cabs in one copy's slots
    public Guid[] CabsOn(Child copy) => [.. Cabs.Where(x => Watcher.Now.Slots[x.Key] == copy.Number).SelectMany(x => x)];

    public async Task UntilAsync(Func<Task<bool>> done, string what, int seconds)
    {
        var until = DateTimeOffset.UtcNow.AddSeconds(seconds);
        while (!await done())
        {
            if (DateTimeOffset.UtcNow > until) throw new TimeoutException($"{_name}: waited {seconds} s until {what}. The database shows {JsonSerializer.Serialize(Watcher.Now)}");
            await Task.Delay(100);
        }
    }

    public async Task<List<T>> QueryAsync<T>(string sql, Func<NpgsqlDataReader, T> read)
    {
        await using var command = Source.CreateCommand(sql);
        List<T> rows = [];
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) rows.Add(read(reader));
        return rows;
    }

    // What the cab recorded, in the order of its stream
    public Task<List<OfferMade>> OffersOf(Guid cab) =>
        QueryAsync($"select data from fleet.mt_events where stream_id = '{cab}' and type = 'offer_made' order by version",
            r => JsonSerializer.Deserialize<OfferMade>(r.GetString(0), Json)!);

    public async Task<long> CountAsync(string sql) => (await QueryAsync(sql, r => r.GetInt64(0))).Single();

    public Task<long> EventsOf(Guid cab) => CountAsync($"select count(*) from fleet.mt_events where stream_id = '{cab}'");

    // A terminal knows both copies, and begins at the one it is given
    public Terminal Open(string name, string shape, Guid cab, Child first, bool pings = false, long after = 0) =>
        new(name, shape, cab, [(first.Name, first.Port), (Other(first).Name, Other(first).Port)], pings, after);

    public async Task<string> ConnectionsAsync() => string.Join(" and ",
        (await QueryAsync("select application_name, count(*) from pg_stat_activity where datname = current_database() and application_name in ('A', 'B') group by 1 order by 1", r => r.GetInt64(1))));

    public async ValueTask DisposeAsync()
    {
        if (Watcher != null) await Watcher.DisposeAsync();
        await Task.WhenAll(_copies.Select(x => x.DisposeAsync().AsTask()));
        await Source.DisposeAsync();
    }
}
