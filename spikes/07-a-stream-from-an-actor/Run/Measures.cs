using System.Diagnostics;

namespace Spike07.Run;

public record Job(int No, int Seconds, Func<Task<string[]>> RunAsync);

// The runs, side by side. What each measures is in the other files of this class
public partial class Measures(Postgres postgres, TextWriter output)
{
    private static readonly int Repeats = int.Parse(Environment.GetEnvironmentVariable("SPIKE_REPEATS") ?? "3");
    private readonly List<Job> _jobs = [];
    private int _stages;

    public async Task<bool> RunAsync(int[] only, int atOnce)
    {
        var clock = Stopwatch.StartNew();
        AddAll();
        var jobs = _jobs.Where(x => only.Length == 0 || only.Contains(x.No)).ToArray();

        // Measure 8 counts milliseconds with 200 terminals, so it runs after the others and three at a time
        var lines = await SideBySideAsync(jobs.Where(x => x.No != 8), atOnce);
        lines.AddRange(await SideBySideAsync(jobs.Where(x => x.No == 8), Math.Min(atOnce, 3)));
        foreach (var line in lines.Order(StringComparer.Ordinal)) output.WriteLine(line);
        output.WriteLine($"done in {clock.Elapsed.TotalSeconds:0} s, {atOnce} at once, without the container's start");
        return !lines.Any(x => x.Contains("| FAILED"));
    }

    // The longest first, so that no long one is left for the end
    private static async Task<List<string>> SideBySideAsync(IEnumerable<Job> jobs, int atOnce)
    {
        using var places = new SemaphoreSlim(atOnce);
        var lines = await Task.WhenAll(jobs.OrderByDescending(x => x.Seconds).Select(async job =>
        {
            await places.WaitAsync();
            try
            {
                return await job.RunAsync();
            }
            finally
            {
                places.Release();
            }
        }));
        return [.. lines.SelectMany(x => x)];
    }

    private void AddAll()
    {
        Add(1, "the cab asked", "no retry rule", 1, 40, () => AskTheCabAsync("no retry rule", "none"));
        Add(1, "the cab asked", "a retry rule that matches", 1, 40, () => AskTheCabAsync("a retry rule that matches", "any"));
        for (var repeat = 1; repeat <= Repeats; repeat++)
        {
            var no = repeat;
            foreach (var shape in new[] { "told", "look", "bell" })
            {
                Add(2, shape, "nothing stopped", no, 40, () => StopAsync(shape, "nothing stopped", no, null, false, false));
                foreach (var leader in new[] { true, false })
                {
                    var which = leader ? "the leader" : "not the leader";
                    Add(2, shape, $"kill, {which}", no, 50, () => StopAsync(shape, $"kill, {which}", no, "kill", leader, false));
                    Add(2, shape, $"clean stop, {which}, streams don't notice", no, 80, () => StopAsync(shape, $"clean stop, {which}, streams don't notice", no, "stop", leader, false));
                    Add(2, shape, $"clean stop, {which}, streams end", no, 45, () => StopAsync(shape, $"clean stop, {which}, streams end", no, "stop", leader, true));
                }
            }

            Add(3, "bell", "no stream", no, 45, () => HowLongAsync("no stream", no, 0, false));
            foreach (var streams in new[] { 1, 24 })
            foreach (var ends in new[] { true, false })
            {
                var what = $"{streams} {(streams == 1 ? "stream" : "streams")}, {(ends ? "ending on the stop" : "taking no notice")}";
                Add(3, "bell", what, no, ends ? 45 : 75, () => HowLongAsync(what, no, streams, ends));
            }

            Add(3, "bell", "24 streams, taking no notice, a limit of 5 s", no, 50, () => HowLongAsync("24 streams, taking no notice, a limit of 5 s", no, 24, false, 5));

            foreach (var pings in new[] { true, false }) Add(4, "bell", pings ? "Fleet pings" : "Fleet doesn't", no, 110, () => SilentAsync(no, pings));
            Add(5, "load", "the database is away", no, 60, () => FailsFirstAsync(no));
            foreach (var shape in new[] { "look", "bell" }) Add(6, shape, "the database goes away", no, 80, () => DatabaseAwayAsync(shape, no));
        }

        foreach (var shape in new[] { "bell", "screen" }) Add(7, shape, "away for 40 s", 1, 105, () => AwayAsync(shape));
        foreach (var (shape, signal) in new[] { ("look", "own"), ("bell", "own"), ("bell", "marten") })
        foreach (var terminals in new[] { 24, 200 }) Add(8, signal == "marten" ? "bell, Marten's signal" : shape, $"{terminals} terminals", 1, terminals, () => CostAsync(shape, signal, terminals));
        Add(9, "bell", "logs and traces", 1, 40, LogsAsync);
    }

    private void Add(int no, string shape, string what, int repeat, int seconds, Func<Task<string[]>> measure) => _jobs.Add(new Job(no, seconds, async () =>
    {
        var clock = Stopwatch.StartNew();
        string[] lines;
        try
        {
            lines = await measure();
        }
        catch (Exception e)
        {
            lines = [Title(no, shape, what, "-", repeat) + $"FAILED: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}"];
            Console.Error.WriteLine(e);
        }

        Console.Error.WriteLine($"{DateTime.UtcNow:HH:mm:ss} {no} {shape}, {what}, {repeat}: {clock.Elapsed.TotalSeconds:0} s");
        return lines;
    }));

    private static string Title(int no, string shape, string what, string whose, int repeat) => $"{no} | {shape} | {what} | {whose} | {repeat} | ";

    private async Task<Stage> StageAsync(int no, string shape, int cabs = 12, Postgres? on = null, string pool = "", params (string Key, string Value)[] settings)
    {
        var all = settings.ToDictionary(x => x.Key, x => x.Value);
        all.TryAdd("SHAPE", shape);
        return await Stage.SetAsync((on ?? postgres).Connection, $"m{no}_{Interlocked.Increment(ref _stages)}", all, cabs, pool);
    }

    private static Task StreamsOpenAsync(Child copy, int count) => UntilAsync(async () => (await copy.StatsAsync()).Open == count, $"{count} streams are open in {copy.Name}");

    private static async Task UntilAsync(Func<Task<bool>> done, string what, int seconds = 60)
    {
        var until = DateTimeOffset.UtcNow.AddSeconds(seconds);
        while (!await done())
        {
            if (DateTimeOffset.UtcNow > until) throw new TimeoutException($"waited {seconds} s until {what}");
            await Task.Delay(100);
        }
    }

    private static string Many(int count, string what) => $"{count} {what}{(count == 1 ? "" : "s")}";

    private static string At(DateTimeOffset? at, DateTimeOffset from) => at == null ? "never" : $"{(at.Value - from).TotalSeconds:+0.0;-0.0} s";

    // The terminal's streams: where, and how and when each but the last ended
    private static string Streams(Terminal terminal, DateTimeOffset from)
    {
        var tries = terminal.Tries;
        var ended = tries.Where(x => x.Until != null && x.How != "closed").ToArray();
        if (ended.Length > 4) return $"{tries.Length} streams, of which {string.Join(", ", ended.GroupBy(x => x.How).Select(x => $"{x.Count()} {x.Key}"))}";
        return "streams: " + string.Join(", ", [.. ended.Select(x => $"{x.Copy} {x.How} at {At(x.Until, from)}"), $"{tries[^1].Copy} open"]);
    }

    // Goes on until the terminals have all that their cabs recorded, or the time is over. Told never gets it all
    private static async Task DrainAsync(Stage stage, IEnumerable<Terminal> terminals, int seconds = 8)
    {
        var until = DateTimeOffset.UtcNow.AddSeconds(seconds);
        foreach (var terminal in terminals)
        {
            var recorded = (await stage.OffersOf(terminal.Cab)).Select(x => x.No).ToArray();
            while (DateTimeOffset.UtcNow < until && recorded.Except(terminal.Arrivals.Select(x => x.Offer.No)).Any()) await Task.Delay(100);
        }

        await Task.Delay(1000); // For one that comes twice
    }

    // A terminal at each copy for each of two cabs, one cab in each copy
    private static (Terminal Terminal, string Whose)[] Four(Stage stage, string shape, Child one, string oneName, Child other, string otherName)
    {
        List<(Terminal, string)> all = [];
        foreach (var (cabOn, cabName) in new[] { (one, oneName), (other, otherName) })
        foreach (var (at, atName) in new[] { (one, oneName), (other, otherName) })
        {
            var whose = $"cab in {cabName}, terminal at {(at == cabOn ? "the same" : atName)}";
            all.Add((stage.Open($"{all.Count + 1}", shape, stage.CabsOn(cabOn)[0], at), whose));
        }

        return [.. all];
    }

    private static async Task CloseAsync(IEnumerable<Terminal> terminals) => await Task.WhenAll(terminals.Select(x => x.DisposeAsync().AsTask()));
}
