namespace Spike07.Run;

public partial class Measures
{
    // Measure 2: the question itself. A way of null stops nothing
    private async Task<string[]> StopAsync(string shape, string what, int repeat, string? way, bool leader, bool ends)
    {
        await using var stage = await StageAsync(2, shape, settings: ("ENDS", ends ? "yes" : "no"));
        var stopping = way == null || leader ? stage.Leader : stage.Other(stage.Leader);
        var staying = stage.Other(stopping);
        var terminals = way == null
            ? Four(stage, shape, stopping, "one copy", staying, "the other")
            : Four(stage, shape, stopping, "the copy that stops", staying, "the other");
        await StreamsOpenAsync(stopping, 2);
        await StreamsOpenAsync(staying, 2);

        Guid[] cabs = [terminals[0].Terminal.Cab, terminals[2].Terminal.Cab];
        staying.Tell($"send 200 {string.Join(' ', cabs)}");
        await Task.Delay(5000);
        var stop = DateTimeOffset.UtcNow;
        DateTimeOffset? gone = null;
        if (way == "kill") stopping.Kill();
        if (way == "stop") stopping.Tell("stop");
        if (way != null)
        {
            gone = await stopping.ExitedAsync();
            await UntilAsync(async () =>
            {
                foreach (var cab in cabs)
                    if (!(await stage.OffersOf(cab)).Any(x => x.RecordedAt > stop && x.Copy == staying.Name)) return false;
                return true;
            }, "both cabs have gone on");
        }

        await Task.Delay(10_000);
        await staying.AskAsync("halt");
        await Task.Delay(1000); // For the cabs to record what is on its way
        await DrainAsync(stage, terminals.Select(x => x.Terminal));

        List<string> lines = [];
        foreach (var (cab, name) in new[] { (cabs[0], way == null ? "one copy" : "the copy that stops"), (cabs[1], "the other") })
        {
            var recorded = await stage.OffersOf(cab);
            var wentOn = recorded.Where(x => x.Copy == staying.Name).Select(x => (DateTimeOffset?)x.RecordedAt).Min();
            lines.Add(Title(2, shape, what, $"cab in {name}, the cab itself", repeat) +
                      $"recorded {recorded.Count}, {Received.OutOfOrder(recorded)} after a later one, silent for {Received.Silence([.. recorded.Select(x => x.RecordedAt)], stop)}" +
                      (cab == cabs[0] && way != null ? $", went on in the other copy at {At(wentOn, stop)}. The copy was gone at {At(gone, stop)}" : ""));
        }

        foreach (var (terminal, whose) in terminals)
            lines.Add(Title(2, shape, what, whose, repeat) + new Received(terminal.Arrivals, await stage.OffersOf(terminal.Cab), stop).Text + ". " + Streams(terminal, stop));
        await CloseAsync(terminals.Select(x => x.Terminal));
        return [.. lines];
    }

    // Measure 3: a clean stop of a copy with so many open streams
    private async Task<string[]> HowLongAsync(string what, int repeat, int streams, bool ends, int limit = 0)
    {
        await using var stage = await StageAsync(3, "bell", settings: [("ENDS", ends ? "yes" : "no"), ("STOPLIMIT", $"{limit}")]);
        var stopping = stage.Other(stage.Leader);
        var staying = stage.Leader;
        var cab = stage.CabsOn(stopping)[0];
        var terminals = Enumerable.Range(1, streams).Select(x => stage.Open($"{x}", "bell", cab, stopping)).ToArray();
        await StreamsOpenAsync(stopping, streams);
        staying.Tell($"send 200 {cab}");
        await Task.Delay(5000);

        var stop = DateTimeOffset.UtcNow;
        stopping.Tell("stop");
        var gone = await stopping.ExitedAsync();
        await UntilAsync(async () => (await stage.OffersOf(cab)).Any(x => x.Copy == staying.Name), "the cab has gone on");
        await Task.Delay(3000);
        await staying.AskAsync("halt");
        await Task.Delay(1000);
        await DrainAsync(stage, terminals);

        var recorded = await stage.OffersOf(cab);
        var last = recorded.Where(x => x.Copy == stopping.Name).Max(x => x.RecordedAt);
        var first = recorded.Where(x => x.Copy == staying.Name).Min(x => x.RecordedAt);
        var moved = stage.Watcher.All.Where(x => x.At > stop && !x.Slots.Contains(stopping.Number) && x.Slots.All(y => y != null)).Select(x => (DateTimeOffset?)x.At).FirstOrDefault();
        var text = $"gone at {At(gone, stop)}, handled its cab until {At(last, stop)}, its slots were the other's at {At(moved, stop)}, which handled the cab from {At(first, stop)}";
        if (streams > 0)
        {
            var ended = terminals.Select(x => x.Tries[0]).ToArray();
            var received = terminals.Select(x => new Received(x.Arrivals, recorded, stop)).ToArray();
            text += $". The streams {string.Join(" or ", ended.Select(x => x.How).Distinct())} from {At(ended.Min(x => x.Until), stop)} to {At(ended.Max(x => x.Until), stop)}; lost {received.Sum(x => x.Lost.Length)}, twice {received.Sum(x => x.Twice)}";
        }

        await CloseAsync(terminals);
        return [Title(3, "bell", what, "a clean stop", repeat) + text];
    }
}
