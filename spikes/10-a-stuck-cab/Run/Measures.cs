using System.Diagnostics;
using System.Globalization;

namespace Spike10.Run;

public record Job(int No, string Title, int Seconds, Func<Task<string[]>> RunAsync);

// The runs, side by side. What each measures is in the other files of this class
public partial class Measures(TextWriter output, string[] cases, int? repeats)
{
    private readonly List<Job> _jobs = [];
    private Postgres _postgres = null!;

    public async Task<bool> RunAsync(int[] only, int atOnce)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var clock = Stopwatch.StartNew();
        AddLimit();
        AddToken();
        AddWholeCopy();
        AddMailbox();
        AddWhoNotices();
        AddWaysOut();
        AddCompany();

        var jobs = _jobs.Where(x => (only.Length == 0 || only.Contains(x.No)) && (cases.Length == 0 || cases.All(x.Title.Contains))).ToArray();
        List<string> lines = [];
        if (jobs.Any(x => x.No != 7))
        {
            await using var postgres = _postgres = await Postgres.StartAsync();
            lines.AddRange(await SideBySideAsync(jobs.Where(x => x.No is not (3 or 7)), atOnce));
            lines.AddRange(await SideBySideAsync(jobs.Where(x => x.No == 3), Math.Min(atOnce, 6))); // With nothing beside them
        }

        lines.AddRange(await SideBySideAsync(jobs.Where(x => x.No == 7), Math.Min(atOnce, 6))); // Each has a PostgreSQL of its own
        foreach (var line in lines) output.WriteLine(line);
        output.WriteLine($"done in {clock.Elapsed.TotalMinutes:0.0} min");
        return !lines.Any(x => x.Contains("| FAILED"));
    }

    // The longest first, so that no long one is left for the end. The lines come out in the order of the measures
    private static async Task<string[]> SideBySideAsync(IEnumerable<Job> jobs, int atOnce)
    {
        using var places = new SemaphoreSlim(atOnce);
        var lines = await Task.WhenAll(jobs.Index().OrderByDescending(x => x.Item.Seconds).Select(async job =>
        {
            await places.WaitAsync();
            try { return (job.Index, Lines: await GuardedAsync(job.Item)); }
            finally { places.Release(); }
        }));
        return [.. lines.OrderBy(x => x.Index).SelectMany(x => x.Lines)];
    }

    private static async Task<string[]> GuardedAsync(Job job)
    {
        try
        {
            return await job.RunAsync();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"{job.Title}{e}");
            return [$"{job.Title}FAILED: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}"];
        }
    }

    // One run on a stage of its own. Its line is "measure | way | case | repeat | what came out"
    private void Add(int no, string way, string what, int times, int seconds, int cabs, Dictionary<string, string>? settings, Func<Stage, int, Task<string>> measure, int copies = 2, bool onFour = false)
    {
        for (var repeat = 1; repeat <= Math.Min(repeats ?? times, times); repeat++)
        {
            var (now, title) = (repeat, $"{no} | {way} | {what} | {repeat} | ");
            _jobs.Add(new Job(no, title, seconds, async () =>
            {
                await using var stage = await Stage.SetAsync(_postgres.Connection, cabs, settings, copies, onFour);
                var line = await measure(stage, now);
                Console.Error.WriteLine(title + line);
                return [.. line.Split('\n').Select(x => title + x)];
            }));
        }
    }

    // The copy that gets the stuck cabs: the leader in every second repeat, and the other in the rest
    private static (Child Copy, Child Other, string Which) Choose(Stage stage, int repeat)
    {
        var leader = stage.Leader!;
        return repeat % 2 == 1 ? (stage.Other(leader), leader, "not the leader") : (leader, stage.Other(leader), "the leader");
    }

    private static string Cabs(IEnumerable<Guid> cabs) => string.Join(' ', cabs);

    private static string Ms(double[] times) => times.Length == 0 ? "-" : $"{times.Order().ElementAt(times.Length / 2):0} ms, at most {times.Max():0}";

    private static string S(TimeSpan time) => $"{time.TotalSeconds:0.0} s";

    private static Task WaitUntil(DateTimeOffset at) => Task.Delay(at - DateTimeOffset.UtcNow is { Ticks: > 0 } wait ? wait : TimeSpan.Zero);
}
