using Npgsql;

namespace Spike10.Run;

// What Fleet's own tables say at one moment: who leads, who has each slot, and when each node last said that it is alive
public record Facts(DateTimeOffset At, Dictionary<int, DateTimeOffset> Alive, int? Leader, int?[] Slots);

// Reads those tables ten times a second, and keeps it all
public sealed class Watcher : IAsyncDisposable
{
    private readonly NpgsqlDataSource _source;
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _loop;
    private readonly List<Facts> _facts = [];

    public Watcher(NpgsqlDataSource source)
    {
        _source = source;
        _loop = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
            try
            {
                while (await timer.WaitForNextTickAsync(_stop.Token)) await LookAsync();
            }
            catch (OperationCanceledException)
            {
            }
        });
    }

    public Facts[] All
    {
        get { lock (_facts) return [.. _facts]; }
    }

    public Facts Now
    {
        get { lock (_facts) return _facts.Count == 0 ? new Facts(DateTimeOffset.UtcNow, [], null, new int?[Stage.Slots]) : _facts[^1]; }
    }

    private async Task LookAsync()
    {
        await using var command = _source.CreateCommand("""
            select node_number, null::text, health_check from fleet.wolverine_nodes
            union all select n.node_number, a.id, n.health_check from fleet.wolverine_node_assignments a join fleet.wolverine_nodes n on n.id = a.node_id
            """);
        Dictionary<int, DateTimeOffset> alive = [];
        int? leader = null;
        var slots = new int?[Stage.Slots];
        var at = DateTimeOffset.UtcNow;
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                if (reader.IsDBNull(1)) alive[reader.GetInt32(0)] = reader.GetFieldValue<DateTimeOffset>(2);
                else if (reader.GetString(1).TrimEnd('/') is var what && what.StartsWith("wolverine://leader")) leader = reader.GetInt32(0);
                else if (what.StartsWith("wolverine-listener://postgresql/cabs") && char.IsDigit(what[^1])) slots[what[^1] - '1'] = reader.GetInt32(0);
            }
        }

        lock (_facts) _facts.Add(new Facts(at, alive, leader, slots));
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _loop;
        _stop.Dispose();
    }
}
