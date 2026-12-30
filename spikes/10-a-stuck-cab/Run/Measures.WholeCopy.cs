namespace Spike10.Run;

// Measure 3: how many stuck cabs silence their whole copy, and what the other copy does then
public partial class Measures
{
    private void AddWholeCopy()
    {
        Dictionary<string, string> four = new() { ["DOTNET_PROCESSOR_COUNT"] = "4" };
        foreach (var (way, count) in new[] { ("Blocks", 4), ("Blocks", 8), ("Blocks", 20), ("Blocks", 40), ("Blocks", 80), ("Spins", 2), ("Spins", 4), ("Spins", 8) })
            Add(3, way, $"{count} over two slots, 4 processors", 3, 150, Math.Max(count / 2, 8) + 4, four, (stage, repeat) => WholeCopyAsync(stage, repeat, way, count));

        // DOTNET_PROCESSOR_COUNT tells .NET how many threads to begin with, and keeps no process off the PC's other processors. This does
        foreach (var count in new[] { 4, 8 })
            Add(3, "Spins", $"{count} over two slots, both copies kept on the same 4 of the PC's processors", 3, 150, 12, four, (stage, repeat) => WholeCopyAsync(stage, repeat, "Spins", count), onFour: true);
        Add(3, "Blocks", "100 over two slots, the PC's processors", 3, 150, 54, null, (stage, repeat) => WholeCopyAsync(stage, repeat, "Blocks", 100));
        Add(3, "Holds", "25 in each of four slots, one copy alone", 3, 150, 30, null, AloneAsync, copies: 1);
    }

    private static async Task<string> WholeCopyAsync(Stage stage, int repeat, string way, int count)
    {
        var (copy, other, which) = Choose(stage, repeat);
        var cabs = stage.SlotsOf(copy).SelectMany(x => stage.Cabs[x][..(count / 2)]).ToArray();
        await Task.Delay(20_000); // A fresh program has more threads than it will have later
        var since = DateTimeOffset.UtcNow;
        await other.AskAsync($"stick 1 {way} any 0 {Cabs(cabs)}");

        // At least a minute after the last cab got stuck, at whichever copy
        DateTimeOffset Last() => copy.Of("STUCK").Concat(other.Of("STUCK")).Select(x => x.At).Append(since).Max();
        while (DateTimeOffset.UtcNow < Last().AddSeconds(62) && DateTimeOffset.UtcNow < since.AddSeconds(180)) await Task.Delay(500);

        Guid[] At(Child one) => [.. one.Of("STUCK").Select(x => x.Cab).Distinct()];
        string Stuck(Child one) => one.Of("STUCK") is { Length: > 0 } some ? $"{At(one).Length} got stuck there, from {S(some[0].At - since)} to {S(some.Max(x => x.At) - since)}" : "none got stuck there";
        return $"{which}; the copy: {Stuck(copy)}, {SilencesOf(stage, copy, since)}; the other: {Stuck(other)}, {SilencesOf(stage, other, since)}; {SlotsSince(stage, since, (copy, "the copy"), (other, "the other"))}; {At(copy).Intersect(At(other)).Count()} of {count} messages ran at both; followed for {S(DateTimeOffset.UtcNow - since)}";
    }

    private static async Task<string> AloneAsync(Stage stage, int repeat)
    {
        var copy = stage.A;
        var rest = stage.Cabs.SelectMany(x => x[25..27]).ToArray();
        await Task.Delay(20_000);
        var since = DateTimeOffset.UtcNow;
        var sent = copy.AskAsync($"stick 1 Holds any 0 {Cabs(stage.Cabs.SelectMany(x => x[..25]))}", 100);
        await Task.Delay(10_000);
        var clock = DateTimeOffset.UtcNow;
        var ping = await copy.AskAsync($"ping 2 {Cabs(rest)}", 50);
        var answered = DateTimeOffset.UtcNow - clock;
        await WaitUntil(since.AddSeconds(75));
        var handled = (await stage.EventsAsync()).Count(x => x.No == 2);
        var health = await copy.HealthAsync();
        var held = await stage.CountAsync("select count(*) from pg_stat_activity where datname = current_database() and state like 'idle in transaction%'");
        return $"alone; {copy.Of("STUCK").Select(x => x.Cab).Distinct().Count()} got stuck, sending them answered {(sent.IsCompleted ? $"{sent.Result}" : "nothing yet")}, {held} connections held; {SilencesOf(stage, copy, since)}; {SlotsSince(stage, since, (copy, "the copy"))}; a message to 8 other cabs after 10 s: sending answered \"{ping}\" after {S(answered)}, {handled} of 8 handled; /health: {health}; the log: {LogOf(copy, since, most: 4)}";
    }
}
