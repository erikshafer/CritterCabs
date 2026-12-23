using System.Text.Json;
using Npgsql;

namespace Spike05.Run;

public record Moved(int No, string Node, Guid MessageId, DateTimeOffset SentAt, DateTimeOffset At, int Attempt);

public record Ordered(int No, string Node, Guid MessageId, DateTimeOffset At);

public record Rang(int No, DateTimeOffset DueAt, string Node, DateTimeOffset At);

public record Ticked(string Node, DateTimeOffset At);

public record Step(int No, string Node, string What, DateTimeOffset At);

// One database with two nodes of the cab service and a console, for one run
public sealed class Stage : IAsyncDisposable
{
    public const int Slots = 4;
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };
    private readonly string _connection;
    private readonly string _name;
    private readonly string _timing;
    private readonly string _drain;
    private readonly List<Child> _children = [];
    private char _next = 'A';

    public NpgsqlDataSource Source { get; }
    public Watcher Watcher { get; private set; } = null!;
    public List<Child> Nodes { get; } = [];
    public int ConsolePort { get; } = Child.FreePort();

    // The cabs by the slot they are in
    public ILookup<int, Guid> Cabs { get; private set; } = null!;

    private Stage(string connection, string name, string timing, string drain)
    {
        (_connection, _name, _timing, _drain) = (connection, name, timing, drain);
        Source = NpgsqlDataSource.Create(connection);
    }

    public static async Task<Stage> SetAsync(string server, string name, string timing, string drain = "-", bool console = true)
    {
        await using (var admin = NpgsqlDataSource.Create(server)) await admin.CreateCommand($"create database {name}").ExecuteNonQueryAsync();
        var connection = new NpgsqlConnectionStringBuilder(server) { Database = name }.ConnectionString;
        var stage = new Stage(connection, name, timing, drain);
        try
        {
            await stage.Source.CreateCommand("create table trace (id bigserial primary key, at timestamptz, cab uuid, no int, node text, what text)").ExecuteNonQueryAsync();
            await stage.AddNodeAsync(); // The first node makes the tables
            await Task.WhenAll(stage.AddNodeAsync(), console ? stage.AddConsoleAsync() : Task.CompletedTask);
            stage.Watcher = new Watcher(stage.Source);

            // Twelve cabs, or twelve more until every slot has one
            for (var count = 12; stage.Cabs is not { Count: Slots }; count += 12)
            {
                stage.Nodes[0].Tell("start " + string.Join(' ', Enumerable.Range(0, 12).Select(_ => Guid.NewGuid())));
                await stage.UntilAsync(async () => (await stage.QueryAsync("select 1 from cabs.wolverine_actors", _ => 1)).Count == count, "the cabs are on shift", 60);
                stage.Cabs = (await stage.QueryAsync("select actor_id, placement_hash from cabs.wolverine_actors", r => (Id: Guid.Parse(r.GetString(0)), Slot: (int)(r.GetInt64(1) % Slots))))
                    .ToLookup(x => x.Slot, x => x.Id);
            }

            await stage.SettledAsync(2);
            return stage;
        }
        catch
        {
            await stage.DisposeAsync();
            throw;
        }
    }

    public async Task<Child> AddNodeAsync()
    {
        string name;
        lock (_children) name = $"{_next++}";
        var node = await Child.StartAsync(Programs.Cab, name, _name, name, _connection, _timing, _drain);
        lock (_children)
        {
            _children.Add(node);
            Nodes.Add(node);
        }

        return node;
    }

    private async Task AddConsoleAsync()
    {
        var console = await Child.StartAsync(Programs.Console, "console", _name, _connection, $"{ConsolePort}");
        lock (_children) _children.Add(console);
    }

    // Every slot has an owner, each node has at least one, and nothing has changed for 3 seconds
    public Task SettledAsync(int nodes, int seconds = 120) => UntilAsync(() =>
    {
        var now = Watcher.Now;
        return Task.FromResult(now.Nodes.Length == nodes && now.Leader != null && now.Slots.All(x => x != null) &&
                               now.Slots.Distinct().Count() == nodes && DateTimeOffset.UtcNow - now.At > TimeSpan.FromSeconds(3));
    }, $"{nodes} nodes share the slots", seconds);

    public Child NodeOf(int? number) => Nodes.Single(x => x.Number == number);

    public string NameOf(int? number) => number == null ? "nobody" : Nodes.FirstOrDefault(x => x.Number == number)?.Name ?? $"node {number}";

    public int SlotOf(Guid cab) => Cabs.Single(x => x.Contains(cab)).Key;

    // A cab in one of a node's slots
    public Guid CabOn(Child node) => Cabs.Where(x => Watcher.Now.Slots[x.Key] == node.Number).SelectMany(x => x).First();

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

    // A cab's events of one type, in the order of its stream
    public Task<List<T>> EventsAsync<T>(Guid cab) =>
        QueryAsync($"select data from cabs.mt_events where stream_id = '{cab}' and type = '{typeof(T).Name.ToLowerInvariant()}' order by version",
            r => JsonSerializer.Deserialize<T>(r.GetString(0), Json)!);

    public Task<List<Step>> StepsAsync(Guid cab) =>
        QueryAsync($"select no, node, what, at from trace where cab = '{cab}' order by id",
            r => new Step(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetFieldValue<DateTimeOffset>(3)));

    public async Task<int> RemindersAsync(Guid cab) =>
        (await QueryAsync($"select 1 from cabs.wolverine_actor_reminders where uri like '%{cab}'", _ => 1)).Count;

    public async Task<string> DeadLettersAsync()
    {
        var letters = await QueryAsync("select message_type || ', ' || exception_type from cabs.wolverine_dead_letters", r => r.GetString(0));
        return letters.Count == 0 ? "" : $"; dead letters {letters.Count}: {string.Join(" and ", letters.Distinct())}";
    }

    public async ValueTask DisposeAsync()
    {
        if (Watcher != null) await Watcher.DisposeAsync();
        await Task.WhenAll(_children.Select(x => x.DisposeAsync().AsTask()));
        await Source.DisposeAsync();
    }
}
