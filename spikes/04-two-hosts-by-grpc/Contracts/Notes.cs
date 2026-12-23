using System.Collections.Concurrent;

namespace Spike04;

// What a service's handlers saw that no step of Bobcat's shows, for the specs to read. One for each host
public class Notes
{
    private readonly ConcurrentQueue<(string What, string Value)> _all = new();

    public void Add(string what, string? value) => _all.Enqueue((what, value ?? "nothing"));

    public string[] Of(string what) => [.. _all.Where(x => x.What == what).Select(x => x.Value)];
}
