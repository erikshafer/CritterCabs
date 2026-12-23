using System.Diagnostics;
using System.Text.Json;

namespace Spike05.Run;

public record Job(int No, int Seconds, Func<Task<string[]>> RunAsync);

public class Measures(string server, TextWriter output)
{
    private static readonly string? LogFolder = Environment.GetEnvironmentVariable("SPIKE_LOG");
    private static readonly int Repeats = int.Parse(Environment.GetEnvironmentVariable("SPIKE_REPEATS") ?? "3");
    private readonly List<Job> _jobs = [];
    private int _stages;

    public async Task<bool> RunAsync(int[] only, int atOnce)
    {
        var clock = Stopwatch.StartNew();
        for (var repeat = 1; repeat <= Repeats; repeat++) Add(repeat);
        var jobs = _jobs.Where(x => only.Length == 0 || only.Contains(x.No) || (x.No == 1 && only.Contains(2))).ToArray();

        // The longest first, so that no long one is left for the end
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
        var all = lines.SelectMany(x => x).Order(StringComparer.Ordinal).ToArray();
        foreach (var line in all) output.WriteLine(line);
        output.WriteLine($"done in {clock.Elapsed.TotalSeconds:0} s, {atOnce} at once, without the container's start");
        return !all.Any(x => x.Contains("| FAILED"));
    }

    private void Add(int repeat)
    {
        foreach (var timing in new[] { "own", "short" })
        {
            foreach (var way in new[] { "clean", "kill", "none" })
            foreach (var leader in new[] { true, false })
                Job(1, way, timing, leader ? "leader" : "not leader", repeat, timing == "own" && way == "kill" ? 130 : 60, "-", (stage, title) => StopAsync(stage, title, way, leader));
            Job(6, "clean", timing, "comes back", repeat, timing == "own" ? 260 : 120, "-", ComesBackAsync);
        }

        Job(3, "clean", "short", "time to finish", repeat, 40, "-", (stage, title) => HandlingAsync(stage, title, "clean"));
        Job(3, "clean", "short", "drain 2 s", repeat, 40, "2", (stage, title) => HandlingAsync(stage, title, "clean"));
        Job(3, "kill", "short", "-", repeat, 40, "-", (stage, title) => HandlingAsync(stage, title, "kill"));
        foreach (var way in new[] { "clean", "kill" })
        {
            Job(4, way, "short", "-", repeat, 50, "-", (stage, title) => HandedOnAsync(stage, title, way));
            if (repeat == 1) Job(4, way, "own", "-", repeat, way == "kill" ? 130 : 50, "-", (stage, title) => HandedOnAsync(stage, title, way));
            Job(5, way, "short", "-", repeat, 50, "-", (stage, title) => RemindersAsync(stage, title, way));
            Job(7, way, "own", "leader", repeat, 230, "-", (stage, title) => WatchedAsync(stage, title, way));
        }
    }

    private void Job(int no, string way, string timing, string what, int repeat, int seconds, string drain, Func<Stage, Func<int, string>, Task<string[]>> measure)
    {
        string Title(int measured) => $"{measured} | {way} | {timing} | {what} | {repeat} | ";
        _jobs.Add(new Job(no, seconds, async () =>
        {
            var name = $"stage{Interlocked.Increment(ref _stages)}_{no}_{way}_{timing}_{what.Replace(" ", "")}_{repeat}".Replace("-", "x");
            try
            {
                await using var stage = await Stage.SetAsync(server, name, timing, drain);
                var lines = await measure(stage, Title);
                await LogAsync(name, string.Join(Environment.NewLine, stage.Watcher.All.Select(x => JsonSerializer.Serialize(x))));
                Console.Error.WriteLine($"{DateTime.Now:HH:mm:ss} {name}");
                return lines;
            }
            catch (Exception e)
            {
                await LogAsync(name, e.ToString());
                return [Title(no) + $"FAILED: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}"];
            }
        }));
    }

    private static Task LogAsync(string name, string text) =>
        LogFolder == null ? Task.CompletedTask : File.AppendAllTextAsync(Path.Combine(LogFolder, name + ".txt"), text + Environment.NewLine);

    // Ends a node, and says when. A clean stop ends the process too, some time later
    private static async Task<DateTimeOffset> EndAsync(Stage stage, Child node, string way)
    {
        await stage.Watcher.LookAsync();
        var stop = DateTimeOffset.UtcNow;
        if (way == "clean") node.Tell("stop");
        else if (way == "kill") node.Kill();
        return stop;
    }

    private static string At(DateTimeOffset? at, DateTimeOffset stop) => at == null ? "never" : $"{(at.Value - stop).TotalSeconds:+0.0;-0.0} s";

    private static DateTimeOffset? When(Stage stage, DateTimeOffset after, Func<Facts, bool> what) =>
        stage.Watcher.All.Where(x => x.At > after).Where(what).Select(x => (DateTimeOffset?)x.At).FirstOrDefault();

    // Goes on sending until every message sent so far is handled and the slots have moved, and then stops the sender
    private static async Task<int> CatchUpAsync(Stage stage, Child sender, Guid[] cabs, Func<Facts, bool> moved, int seconds)
    {
        await stage.UntilAsync(async () =>
        {
            if (!moved(stage.Watcher.Now)) return false;
            var sent = await sender.AskAsync("sent");
            await Task.Delay(1000);
            foreach (var cab in cabs)
                if ((await stage.EventsAsync<Moved>(cab)).Select(x => x.No).Where(x => x <= sent).Distinct().Count() < sent) return false;
            return true;
        }, "the cab has caught up", seconds);
        await Task.Delay(3000);
        return await sender.AskAsync("halt");
    }

    private static async Task DrainedAsync(Stage stage, Guid[] cabs, int sent)
    {
        try
        {
            await stage.UntilAsync(async () =>
            {
                foreach (var cab in cabs)
                    if ((await stage.EventsAsync<Moved>(cab)).Select(x => x.No).Distinct().Count() < sent) return false;
                return true;
            }, "every message is handled", 30);
        }
        catch (TimeoutException)
        {
            // What is missing is counted as lost
        }

        await Task.Delay(5000); // For a second run of one
    }

    // Measures 1 and 2
    private static async Task<string[]> StopAsync(Stage stage, Func<int, string> title, string way, bool leader)
    {
        var stopped = stage.Nodes.Single(x => x.Number == stage.Watcher.Now.Leader == leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var (moves, stays) = (stage.CabOn(stopped), stage.CabOn(survivor));
        var slot = stage.SlotOf(moves);

        survivor.Tell($"send 1 100 {moves} {stays}");
        await Task.Delay(5000);
        var stop = await EndAsync(stage, stopped, way);
        if (way == "none") await Task.Delay(30_000);
        var sent = way == "none" ? await survivor.AskAsync("halt") : await CatchUpAsync(stage, survivor, [moves, stays], x => x.Slots[slot] == survivor.Number, 240);
        await DrainedAsync(stage, [moves, stays], sent);

        var moved = new Flow(await stage.EventsAsync<Moved>(moves), sent, stop, stage);
        var stayed = new Flow(await stage.EventsAsync<Moved>(stays), sent, stop, stage);
        await LogAsync($"flow{title(1).Replace(" ", "").Replace('|', '_')}", string.Join(Environment.NewLine, moved.Handled.Select(x =>
            $"{x.No} {x.Node} sent {At(x.SentAt, stop)} handled {At(x.At, stop)} attempt {x.Attempt} {string.Join(" > ", stage.Watcher.Places.GetValueOrDefault(x.MessageId, []).Select(p => $"{p.Where} {At(p.At, stop)}"))}")));
        var others = $"the cab on the other node: silent for {stayed.Silence()}";
        var dead = await stage.DeadLettersAsync();
        return
        [
            title(1) + (way == "none"
                ? $"silent for {moved.Silence()}; {others}"
                : $"silent for {moved.Silence()}; the slot moved at {At(When(stage, stop, x => x.Slots[slot] == survivor.Number), stop)}, the first message there at {At(moved.FirstOn(survivor.Name), stop)}, the node's row gone at {At(When(stage, stop, x => !x.Nodes.Contains(stopped.Number)), stop)}, caught up at {At(moved.CaughtUp, stop)}; {others}"),
            title(2) + $"{moved.Fate($"inbox {stopped.Number}")}; the cab on the other node: {stayed.Fate($"inbox {stopped.Number}")}{dead}"
        ];
    }

    // Measure 3
    private static async Task<string[]> HandlingAsync(Stage stage, Func<int, string> title, string way)
    {
        var stopped = stage.Nodes.Single(x => x.Number != stage.Watcher.Now.Leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var cab = stage.CabOn(stopped);
        var slot = stage.SlotOf(cab);
        survivor.Tell($"move {cab} 1 6000");
        await stage.UntilAsync(async () => (await stage.StepsAsync(cab)).Count > 0, "the handler has started", 30);
        await Task.Delay(1000);
        var stop = await EndAsync(stage, stopped, way);
        await stopped.ExitedAsync();
        var exited = DateTimeOffset.UtcNow;
        await stage.UntilAsync(async () => (await stage.EventsAsync<Moved>(cab)).Count > 0, "the message is handled", 60);
        await Task.Delay(12_000); // Twice as long as the handler takes, for a second run
        var steps = await stage.StepsAsync(cab);
        var events = await stage.EventsAsync<Moved>(cab);
        return
        [
            title(3) + $"the handler started {steps.Count(x => x.What == "started")} times ({string.Join(", ", steps.Where(x => x.What == "started").Select(x => $"on {Role(x.Node)} at {At(x.At, stop)}"))}) and got to its end {steps.Count(x => x.What == "finished")} times ({string.Join(", ", steps.Where(x => x.What == "finished").Select(x => $"on {Role(x.Node)} at {At(x.At, stop)}"))}); events {events.Count} ({string.Join(", ", events.Select(x => $"by {Role(x.Node)}, attempt {x.Attempt}"))}); the process ended at {At(exited, stop)}, the slot moved at {At(When(stage, stop, x => x.Slots[slot] == survivor.Number), stop)}{await stage.DeadLettersAsync()}"
        ];

        string Role(string node) => node == stopped.Name ? "the stopped node" : "the other";
    }

    // Measure 4
    private static async Task<string[]> HandedOnAsync(Stage stage, Func<int, string> title, string way)
    {
        var stopped = stage.Nodes.Single(x => x.Number != stage.Watcher.Now.Leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var cab = stage.CabOn(stopped);
        survivor.Tell($"order {cab} 1 6000");
        survivor.Tell($"order {cab} 2 1000");
        await stage.UntilAsync(async () => (await stage.StepsAsync(cab)).Count > 0 && (await stage.EventsAsync<Ordered>(cab)).Count == 2, "the first work is running and the second waits", 30);
        await Task.Delay(1000);
        var stop = await EndAsync(stage, stopped, way);
        await stopped.ExitedAsync();
        var exited = DateTimeOffset.UtcNow;
        async Task<List<(int No, string Node, DateTimeOffset At)>> WorkAsync() => await stage.QueryAsync(
            $"select (data->>'No')::int, data->>'Node', (data->>'At')::timestamptz from cabs.mt_doc_work where data->>'CabId' = '{cab}' order by 3",
            r => (r.GetInt32(0), r.GetString(1), r.GetFieldValue<DateTimeOffset>(2)));
        var waited = "";
        try
        {
            await stage.UntilAsync(async () => (await WorkAsync()).Select(x => x.No).Distinct().Count() == 2, "both pieces of work are done", 180);
        }
        catch (TimeoutException)
        {
            waited = "; not both done after 180 s";
        }

        await Task.Delay(12_000);
        var (steps, work, orders) = (await stage.StepsAsync(cab), await WorkAsync(), await stage.EventsAsync<Ordered>(cab));
        string Of(int no) =>
            $"started {steps.Count(x => x.No == no)} times ({string.Join(", ", steps.Where(x => x.No == no).Select(x => $"on {Role(x.Node)} at {At(x.At, stop)}"))}), saved {work.Count(x => x.No == no)} times ({string.Join(", ", work.Where(x => x.No == no).Select(x => $"by {Role(x.Node)} at {At(x.At, stop)}"))})";
        return [title(4) + $"running at the stop: {Of(1)}; waiting at the stop: {Of(2)}; the cab's own events {orders.Count}; the process ended at {At(exited, stop)}{waited}{await stage.DeadLettersAsync()}"];

        string Role(string node) => node == stopped.Name ? "the stopped node" : "the other";
    }

    // Measure 5: a one-time reminder every half second from just after the stop, so that some come due while no node
    // owns the slot, however short that is
    private static async Task<string[]> RemindersAsync(Stage stage, Func<int, string> title, string way)
    {
        const int count = 40;
        var stopped = stage.Nodes.Single(x => x.Number != stage.Watcher.Now.Leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var cab = stage.CabOn(stopped);
        var slot = stage.SlotOf(cab);
        var planned = DateTimeOffset.UtcNow.AddSeconds(12);
        survivor.Tell($"remind {cab} {planned.AddMilliseconds(250).ToUnixTimeMilliseconds()} {count} 500 5000");
        var other = stage.CabOn(survivor);
        survivor.Tell($"two {other}");
        await Task.Delay(planned - DateTimeOffset.UtcNow);
        var stop = await EndAsync(stage, stopped, way);
        await Task.Delay(35_000);

        var rings = await stage.EventsAsync<Rang>(cab);
        var ticks = await stage.EventsAsync<Ticked>(cab);
        var released = way == "kill" ? stop : When(stage, stop, x => x.Slots[slot] != stopped.Number)!.Value;
        var owned = When(stage, stop, x => x.Slots[slot] == survivor.Number)!.Value;
        string Of(string what, Func<Rang, bool> which)
        {
            var some = rings.Where(which).ToArray();
            if (some.Length == 0) return $"{what}: none came due";
            var late = some.Select(x => (x.At - x.DueAt).TotalSeconds).ToArray();
            return $"{what}: {some.Select(x => x.No).Distinct().Count()} fired, on {string.Join(" and ", some.Select(x => Role(x.Node)).Distinct())}, {late.Min():0.0} to {late.Max():0.0} s late";
        }

        var never = Enumerable.Range(1, count).Except(rings.Select(x => x.No)).Count();
        var order = rings.Zip(rings.Skip(1)).Count(x => x.Second.No < x.First.No);
        var gap = ticks.Zip(ticks.Skip(1), (a, b) => (b.At - a.At).TotalSeconds).DefaultIfEmpty().Max();
        return
        [
            title(5) + $"no node owned the slot from {At(released, stop)} to {At(owned, stop)}; one-time reminders due {Of("before that", x => x.DueAt < released)}; {Of("in that time", x => x.DueAt >= released && x.DueAt < owned)}; {Of("after it", x => x.DueAt >= owned)}; never fired {never}, fired twice {rings.GroupBy(x => x.No).Count(x => x.Count() > 1)}, out of order {order}; the recurring one fired at {string.Join(", ", ticks.Select(x => $"{(x.At - stop).TotalSeconds:0.0}{(x.Node == stopped.Name ? "" : "*")}"))} s (* on the other node), its longest gap {gap:0.0} s",
            title(5) + $"two reminders set by one handler, on a cab whose node stays: {await stage.RemindersAsync(other)} of 2 kept{await stage.DeadLettersAsync()}"
        ];

        string Role(string node) => node == stopped.Name ? "the stopped node" : "the other";
    }

    // Measure 6: numbered messages to one cab in each slot, sent from whichever node keeps running
    private static async Task<string[]> ComesBackAsync(Stage stage, Func<int, string> title)
    {
        var own = title(6).Contains("| own |");
        var stopped = stage.Nodes.Single(x => x.Number != stage.Watcher.Now.Leader);
        var sender = stage.Nodes.Single(x => x != stopped);
        var followed = stage.CabOn(stopped);
        var slot = stage.SlotOf(followed);
        var cabs = stage.Cabs.OrderBy(x => x.Key).Select(x => x.Contains(followed) ? followed : x.First()).ToArray();
        void Send(int from) => sender.Tell($"send {from} 100 {string.Join(' ', cabs)}");

        Send(1);
        await Task.Delay(5000);
        var began = stage.Watcher.Now;
        var stop = await EndAsync(stage, stopped, "clean");
        await stopped.ExitedAsync();
        await stage.UntilAsync(() => Task.FromResult(stage.Watcher.Now.Slots.All(x => x == sender.Number)), "every slot is on one node", 90);
        await Task.Delay(10_000);

        var fresh = await stage.AddNodeAsync();
        var joined = DateTimeOffset.UtcNow;
        await Task.Delay(own ? 75_000 : 20_000); // Wolverine checks the slots' places every 30 seconds, or every second
        await stage.Watcher.LookAsync();
        var afterJoin = stage.Watcher.Now;

        // One after the other, as a deployment does. The sender moves to the node that stays
        var replacing = DateTimeOffset.UtcNow;
        var sent = 0;
        foreach (var (old, stays) in new[] { (sender, (Child?)fresh), (fresh, null) })
        {
            var next = stays ?? stage.Nodes[^1];
            sent = await sender.AskAsync("halt");
            sender = next;
            Send(sent + 1);
            old.Tell("stop");
            await old.ExitedAsync();
            await stage.AddNodeAsync();
            await Task.Delay(5000);
        }

        await Task.Delay(own ? 70_000 : 20_000);
        sent = await sender.AskAsync("halt");
        await DrainedAsync(stage, cabs, sent);

        var facts = stage.Watcher.All;
        string Path(int which, DateTimeOffset from, int? start)
        {
            List<int?> path = [start];
            foreach (var x in facts.Where(x => x.At > from))
                if (x.Slots[which] != null && x.Slots[which] != path[^1]) path.Add(x.Slots[which]);
            return string.Join(">", path.Select(stage.NameOf));
        }

        var flows = new List<Flow>();
        foreach (var cab in cabs) flows.Add(new Flow(await stage.EventsAsync<Moved>(cab), sent, stop, stage));
        var flow = flows[slot];
        string Late(Flow x, DateTimeOffset from, DateTimeOffset to) => $"{x.LateOnes.Count(l => l.Message.At >= from && l.Message.At < to)}";
        var last = DateTimeOffset.MaxValue;
        var shifted = Enumerable.Range(0, Stage.Slots).Where(x => afterJoin.Slots[x] == fresh.Number).ToArray();
        return
        [
            title(6) + $"the new node was ready at {At(joined, stop)} and took {shifted.Length} of 4 slots ({string.Join(", ", shifted.Select(x => $"slot {x + 1} at {At(When(stage, joined.AddSeconds(-5), f => f.Slots[x] == fresh.Number), joined)} after that"))}); the cab, in slot {slot + 1}, {(shifted.Contains(slot) ? "moved again" : "stayed")}; from then to the deployment, by slot: silent for {string.Join(" / ", flows.Select(x => x.Silence(joined.AddSeconds(-5), replacing)))}, late {string.Join(" / ", flows.Select(x => Late(x, joined.AddSeconds(-5), replacing)))}"
            + $"; both nodes replaced, from {At(replacing, stop)}: the cab moved {Path(slot, replacing, afterJoin.Slots[slot]).Count(x => x == '>')} times ({Path(slot, replacing, afterJoin.Slots[slot])}), the four slots {string.Join(" / ", Enumerable.Range(0, Stage.Slots).Select(x => Path(x, replacing, afterJoin.Slots[x]).Count(c => c == '>')))} times, silent for {string.Join(" / ", flows.Select(x => x.Silence(replacing)))}, late {string.Join(" / ", flows.Select(x => Late(x, replacing, last)))}"
            + $"; over the whole run the cab moved {Path(slot, stop, began.Slots[slot]).Count(x => x == '>')} times; lost {flows.Sum(x => x.Lost)}, handled twice {flows.Sum(x => x.Twice)}{await stage.DeadLettersAsync()}"
        ];
    }

    // Measure 7
    private static async Task<string[]> WatchedAsync(Stage stage, Func<int, string> title, string way)
    {
        var stopped = stage.NodeOf(stage.Watcher.Now.Leader);
        var survivor = stage.Nodes.Single(x => x != stopped);
        var cab = stage.CabOn(stopped);
        var slot = stage.SlotOf(cab);
        await using var reader = new ConsoleReader(stage.ConsolePort);
        await stage.UntilAsync(() => Task.FromResult(reader.Shown.Count > 0 && Same(reader.Shown[^1], stage.Watcher.Now)), "CritterWatch shows what the database does", 90);
        survivor.Tell($"send 1 100 {cab}");
        await Task.Delay(5000);
        var stop = await EndAsync(stage, stopped, way);
        var sent = await CatchUpAsync(stage, survivor, [cab], x => x.Slots[slot] == survivor.Number, 240);
        var rest = stop.AddSeconds(180) - DateTimeOffset.UtcNow;
        if (rest > TimeSpan.Zero) await Task.Delay(rest);

        var shown = reader.Shown.Where(x => x.At > stop).ToArray();
        var counted = reader.Counted.Where(x => x.AskedAt > stop).ToArray();
        string Pair(string what, Func<Facts, bool> database, Func<Shown, bool> console) =>
            $"{what} at {At(When(stage, stop, database), stop)} in the database and {At(shown.Where(console).Select(x => (DateTimeOffset?)x.At).FirstOrDefault(), stop)} in CritterWatch";
        Facts Then(DateTimeOffset at) => stage.Watcher.All.Last(x => x.At <= at);
        double Differs(Func<Shown, Facts, bool> same) => shown.Zip(shown.Skip(1)).Where(x => !same(x.First, Then(x.First.At))).Sum(x => (x.Second.At - x.First.At).TotalSeconds);

        var failed = counted.Where(x => x.Failure != null).ToArray();
        var unowned = counted.Where(x => x.Unowned > 0).ToArray();
        var countedRight = counted.Where(x => x.Failure == null && x.Slots.All(s => s == survivor.Number)).Select(x => (DateTimeOffset?)x.At).FirstOrDefault();
        var timeline = await reader.TimelineAsync(stop);
        var flow = new Flow(await stage.EventsAsync<Moved>(cab), sent, stop, stage);
        var history = (await reader.HistoryAsync(cab)).GetProperty("value");
        var entries = history.GetProperty("entries").EnumerateArray().Where(x => x.GetProperty("summary").GetString() == "Handled Move").ToArray();
        var ids = entries.Select(x => x.GetProperty("messageId").GetString()).ToHashSet();
        await LogAsync($"watched{title(7).Replace(" ", "").Replace('|', '_')}", string.Join(Environment.NewLine,
            [$"stop {stop:HH:mm:ss.f}", .. reader.Raw, .. reader.Shown.Select(x => $"{At(x.At, stop)} {JsonSerializer.Serialize(x)}"), .. reader.Counted.Select(x => $"{At(x.AskedAt, stop)} {JsonSerializer.Serialize(x)}"), .. timeline.Select(x => $"{At(x.At, stop)} {x}"), history.ToString()]));
        return
        [
            title(7) + $"{Pair("the node gone", x => !x.Nodes.Contains(stopped.Number), x => !x.Nodes.Contains(stopped.Number))}; {Pair("the new leader", x => x.Leader == survivor.Number, x => x.Leader == survivor.Number)}; {Pair("the cab's slot without an owner", x => x.Slots[slot] == null, x => x.Slots[slot] == null)}; {Pair("the cab's slot on the other node", x => x.Slots[slot] == survivor.Number, x => x.Slots[slot] == survivor.Number)}"
            + $"; CritterWatch differed from the database for {Differs((a, b) => a.Nodes.SequenceEqual(b.Nodes)):0} s in the nodes, {Differs((a, b) => a.Leader == b.Leader):0} s in the leader, {Differs((a, b) => a.Slots.SequenceEqual(b.Slots)):0} s in the slots' owners"
            + $"; the counts of actors: {failed.Length} of {counted.Length} reads failed{(failed.Length == 0 ? "" : $", the last at {At(failed[^1].At, stop)}")}, {unowned.Length} showed a slot without an owner, all on the other node from {At(countedRight, stop)}; before that they said {string.Join(" then ", counted.Where(x => x.Failure == null).Select(x => $"[{x.ByNode}]").Aggregate(new List<string>(), (list, x) => { if (list.Count == 0 || list[^1] != x) list.Add(x); return list; }))}"
            + $"; alerts {(reader.Alerts.Count == 0 ? "none" : string.Join(", ", reader.Alerts.Select(x => $"{x.Key} at {At(x.Value, stop)}")))} in {(DateTimeOffset.UtcNow - stop).TotalSeconds:0} s; the timeline: {string.Join(", ", timeline.GroupBy(x => (x.Category, x.Title)).Select(x => $"'{x.Key.Title}'{(x.Count() > 1 ? $" x {x.Count()}" : "")} at {At(x.First().At, stop)}"))}"
            + $"; the cab's history: {entries.Length} of {flow.Handled.Count} handled messages, {flow.LateOnes.Count(x => ids.Contains(x.Message.MessageId.ToString()))} of the {flow.LateOnes.Length} late ones, partial {history.GetProperty("partial")}; the cab was silent for {flow.Silence()}{await stage.DeadLettersAsync()}"
        ];

        static bool Same(Shown a, Facts b) => a.Nodes.SequenceEqual(b.Nodes) && a.Leader == b.Leader && a.Slots.SequenceEqual(b.Slots);
    }
}
