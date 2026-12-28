using System.Diagnostics;
using System.Globalization;

namespace Spike08.Run;

public record Job(int No, int Seconds, Func<Task<string[]>> RunAsync);

// The runs, side by side. What each measures is in the other files of this class
public partial class Measures(TextWriter output, string[] ways, int? repeats)
{
    private readonly List<Job> _jobs = [];

    public async Task<bool> RunAsync(int[] only, int atOnce)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var clock = Stopwatch.StartNew();
        AddHangs();
        AddNothingHangs();
        AddInside();
        AddCompany();

        var lines = await SideBySideAsync(_jobs.Where(x => only.Length == 0 || only.Contains(x.No)), atOnce);
        if (only.Length == 0 || only.Contains(4) || only.Contains(5))
        {
            // Four companies at a time, once the small runs are over
            var companies = _companies.Where(x => ways.Length == 0 || ways.Contains(x.Way)).Select(x => new Job(4, x.Repeat == 1 ? 2 : 1, () => Guarded($"4 | {x.Way} | whole run | {x.Repeat} | ", x.RunAsync)));
            lines.AddRange(await SideBySideAsync(companies, 4));
        }

        foreach (var line in lines.Order(StringComparer.Ordinal)) output.WriteLine(line);
        output.WriteLine($"done in {clock.Elapsed.TotalSeconds:0} s");
        foreach (var (detail, times) in Traffic.Details.OrderByDescending(x => x.Value)) Console.Error.WriteLine($"{times} x {detail}");
        return !lines.Any(x => x.Contains("| FAILED"));
    }

    // The longest first, so that no long one is left for the end
    private static async Task<List<string>> SideBySideAsync(IEnumerable<Job> jobs, int atOnce)
    {
        using var places = new SemaphoreSlim(atOnce);
        var lines = await Task.WhenAll(jobs.OrderByDescending(x => x.Seconds).Select(async job =>
        {
            await places.WaitAsync();
            try { return await job.RunAsync(); }
            finally { places.Release(); }
        }));
        return [.. lines.SelectMany(x => x)];
    }

    private void Add(int no, string way, string what, int repeat, int seconds, Func<Task<string>> measure)
    {
        if (ways.Length > 0 && !ways.Contains(way)) return;
        var title = $"{no} | {way} | {what} | {repeat} | ";
        _jobs.Add(new Job(no, seconds, () => Guarded(title, async () => [title + await measure()])));
    }

    private static async Task<string[]> Guarded(string title, Func<Task<string[]>> measure)
    {
        try
        {
            return await measure();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"{title}{e}");
            return [title + $"FAILED: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}"];
        }
    }

    private static string Many(int count, string what) => $"{count} {what}{(count == 1 ? "" : "s")}";
}
