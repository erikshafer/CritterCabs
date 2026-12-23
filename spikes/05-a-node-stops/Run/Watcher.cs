using Npgsql;

namespace Spike05.Run;

// What the cab service's own tables say at one moment. A slot without an owner is null
public record Facts(DateTimeOffset At, int[] Nodes, int? Leader, int?[] Slots)
{
    public bool SameAs(Facts other) => Nodes.SequenceEqual(other.Nodes) && Leader == other.Leader && Slots.SequenceEqual(other.Slots);
}

// Where one message is: in its slot's queue, or taken in by a node, whose number is 0 once it has been released
public record Place(DateTimeOffset At, string Where);

// Reads the cab service's tables ten times a second, and keeps what changes
public sealed class Watcher : IAsyncDisposable
{
    private readonly NpgsqlDataSource _source;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _one = new(1);
    private readonly Task _loop;

    public List<Facts> Facts { get; } = [];
    public Dictionary<Guid, List<Place>> Places { get; } = [];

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

    public Facts Now
    {
        get
        {
            lock (Facts) return Facts.Count == 0 ? new Facts(DateTimeOffset.UtcNow, [], null, [null, null, null, null]) : Facts[^1];
        }
    }

    public Facts[] All
    {
        get
        {
            lock (Facts) return [.. Facts];
        }
    }

    public async Task LookAsync()
    {
        await _one.WaitAsync();
        try
        {
            await using var command = _source.CreateCommand("""
                select node_number, null::text, null::uuid, 0 from cabs.wolverine_nodes
                union all select n.node_number, a.id, null, 0 from cabs.wolverine_node_assignments a join cabs.wolverine_nodes n on n.id = a.node_id
                union all select null, 'queue', id, 0 from wolverine_queues.wolverine_queue_cabs1
                union all select null, 'queue', id, 0 from wolverine_queues.wolverine_queue_cabs2
                union all select null, 'queue', id, 0 from wolverine_queues.wolverine_queue_cabs3
                union all select null, 'queue', id, 0 from wolverine_queues.wolverine_queue_cabs4
                union all select null, 'inbox', id, owner_id from cabs.wolverine_incoming_envelopes where status <> 'Handled'
                """);
            List<int> nodes = [];
            int? leader = null;
            var slots = new int?[4];
            List<(Guid Id, string Where)> messages = [];
            var at = DateTimeOffset.UtcNow;
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var what = reader.IsDBNull(1) ? null : reader.GetString(1);
                    if (what == null) nodes.Add(reader.GetInt32(0));
                    else if (what == "queue") messages.Add((reader.GetGuid(2), "queue"));
                    else if (what == "inbox") messages.Add((reader.GetGuid(2), $"inbox {reader.GetInt32(3)}"));
                    else if (what.StartsWith("wolverine://leader")) leader = reader.GetInt32(0);
                    else if (what.StartsWith("wolverine-listener://postgresql/cabs") && char.IsDigit(what.TrimEnd('/')[^1])) slots[what.TrimEnd('/')[^1] - '1'] = reader.GetInt32(0);
                }
            }

            var facts = new Facts(at, [.. nodes.Order()], leader, slots);
            lock (Facts)
            {
                if (Facts.Count == 0 || !Facts[^1].SameAs(facts)) Facts.Add(facts);
                foreach (var (id, where) in messages)
                {
                    if (!Places.TryGetValue(id, out var places)) Places[id] = places = [];
                    if (places.Count == 0 || places[^1].Where != where) places.Add(new Place(at, where));
                }
            }
        }
        finally
        {
            _one.Release();
        }
    }

    // Where a message was last seen before a moment, or null if it had not been seen
    public string? WhereAt(Guid message, DateTimeOffset at)
    {
        lock (Facts) return Places.TryGetValue(message, out var places) ? places.LastOrDefault(x => x.At <= at)?.Where : null;
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _loop;
        _stop.Dispose();
    }
}
