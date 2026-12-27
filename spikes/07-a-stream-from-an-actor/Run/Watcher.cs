using Npgsql;

namespace Spike07.Run;

// What Fleet's own tables say at one moment. A slot without an owner is null
public record Facts(DateTimeOffset At, int[] Nodes, int? Leader, int?[] Slots)
{
    public bool SameAs(Facts other) => Nodes.SequenceEqual(other.Nodes) && Leader == other.Leader && Slots.SequenceEqual(other.Slots);
}

// Reads those tables ten times a second, and keeps what changes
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
                while (await timer.WaitForNextTickAsync(_stop.Token))
                {
                    try
                    {
                        await LookAsync();
                    }
                    catch (NpgsqlException)
                    {
                        // The database is away
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
        });
    }

    public Facts Now
    {
        get
        {
            lock (_facts) return _facts.Count == 0 ? new Facts(DateTimeOffset.UtcNow, [], null, [null, null, null, null]) : _facts[^1];
        }
    }

    public Facts[] All
    {
        get
        {
            lock (_facts) return [.. _facts];
        }
    }

    private async Task LookAsync()
    {
        await using var command = _source.CreateCommand("""
            select node_number, null::text from fleet.wolverine_nodes
            union all select n.node_number, a.id from fleet.wolverine_node_assignments a join fleet.wolverine_nodes n on n.id = a.node_id
            """);
        List<int> nodes = [];
        int? leader = null;
        var slots = new int?[Stage.Slots];
        var at = DateTimeOffset.UtcNow;
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                if (reader.IsDBNull(1)) nodes.Add(reader.GetInt32(0));
                else if (reader.GetString(1).TrimEnd('/') is var what && what.StartsWith("wolverine://leader")) leader = reader.GetInt32(0);
                else if (what.StartsWith("wolverine-listener://postgresql/cabs") && char.IsDigit(what[^1])) slots[what[^1] - '1'] = reader.GetInt32(0);
            }
        }

        var facts = new Facts(at, [.. nodes.Order()], leader, slots);
        lock (_facts)
            if (_facts.Count == 0 || !_facts[^1].SameAs(facts)) _facts.Add(facts);
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _loop;
        _stop.Dispose();
    }
}
