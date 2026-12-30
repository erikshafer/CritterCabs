using System.Text.Json;

namespace Spike10.Run;

// Measure 6: what gets a stuck cab going again
public partial class Measures
{
    private void AddWaysOut()
    {
        string[] moves = ["PinAgent", "a clean stop", "a kill"];
        foreach (var way in (string[])["PauseAsync and ResumeAsync", "StopAsync", "PassivateAsync", "CancelStepAsync", .. moves])
        foreach (var cause in new[] { "the cause sits in one copy", "the cause comes with the message" })
            Add(6, "Deaf", $"{way}, {cause}", 3, 120, 12, null, (stage, repeat) => WayOutAsync(stage, repeat, way, cause.Contains("one copy") ? "one" : "any"));

        // Moving the slot stopped a slot of the other copy too, until the cab was let go. So once more, with the cab let go much later
        Add(6, "Deaf", "PinAgent, the cause comes with the message, let go after 150 s", 3, 200, 12, null, (stage, repeat) => WayOutAsync(stage, repeat, "PinAgent", "any", 150));
        foreach (var way in moves) Add(6, "-", $"{way}, nothing stuck", 3, 60, 12, null, (stage, repeat) => WayOutAsync(stage, repeat, way, "none"));
        foreach (var (way, what) in new[] { ("Heeds", "an ActorStep that throws when its token is cancelled"), ("Returns", "an ActorStep that returns when its token is cancelled"), ("Deaf", "an ActorStep that takes no notice of its token") })
            Add(6, way, $"{what}, CancelStepAsync", 3, 80, 12, new() { ["TELLS"] = "yes", ["TIMEOUT"] = "5" }, (stage, repeat) => StepAsync(stage, repeat, way));
    }

    private static async Task<string> WayOutAsync(Stage stage, int repeat, string way, string cause, int? longer = null)
    {
        var (copy, other, which) = Choose(stage, repeat);
        var slots = stage.SlotsOf(copy);
        var cab = stage.Cabs[slots[0]][0];
        var stuck = cause != "none";

        // Five times a second, one message for a cab of each slot, which nothing that follows holds up
        using var stop = new CancellationTokenSource();
        var beats = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
            List<Task> sent = [];
            for (var no = 1000; !stop.IsCancellationRequested; no++)
            {
                await timer.WaitForNextTickAsync();
                sent.Add(other.AskAsync($"ping {no} {Cabs(stage.Cabs.Select(x => x[1 + no % 10]))}"));
            }

            await Task.WhenAll(sent);
        });

        await Task.Delay(2000);
        if (stuck)
        {
            await other.AskAsync($"stick 1 Deaf {(cause == "one" ? copy.Name : "any")} 0 {cab}");
            await stage.UntilAsync(() => copy.Of("STUCK").Length == 1, "the cab is stuck", 30);
        }

        for (var no = 2; no <= 4; no++) await other.AskAsync($"ping {no} {cab}");
        await Task.Delay(2000);

        var since = DateTimeOffset.UtcNow;
        var answer = way switch
        {
            "PinAgent" => $"{await other.AskAsync($"pin {slots[0]} {other.Number}", 90)}",
            "a clean stop" => $"{await copy.AskAsync("stop")}",
            "a kill" => Killed(),
            "PauseAsync and ResumeAsync" => $"{await other.AskAsync($"pause {cab}")}, {await other.AskAsync($"resume {cab}")}",
            _ => $"{await other.AskAsync($"{way switch { "StopAsync" => "end", "PassivateAsync" => "passivate", _ => "cancel-step" }} {cab}")}"
        };
        if (way == "a clean stop") // Ended when the process is gone
        {
            await Task.WhenAny(copy.EndsAsync(), Task.Delay(120_000));
            answer = copy.HasEnded ? $"the process ended after {S(DateTimeOffset.UtcNow - since)}" : "the process had not ended after 120 s";
        }

        // A cab that is moved gets its messages after a while, and is let go 20 seconds after that. The others are let go after 20
        var moves = way is "PinAgent" or "a clean stop" or "a kill";
        async Task<bool> HandledAsync() => (await stage.EventsAsync(cab)).Count(x => x.No is 2 or 3 or 4) == 3;
        if (moves) await Stage.WithinAsync(HandledAsync, 45);
        if (longer != null) await WaitUntil(since.AddSeconds(longer.Value));
        else if (stuck) await Task.Delay(20_000);
        else await Task.Delay(8_000);
        var before = await stage.EventsAsync(cab);
        var letGo = DateTimeOffset.UtcNow;
        var begun = copy.Of("STUCK").Length + other.Of("STUCK").Length;
        if (stuck)
        {
            await Task.WhenAll(new[] { copy, other }.Where(x => !x.HasEnded).Select(x => x.AskAsync("let-go")));
            await Stage.WithinAsync(async () => await HandledAsync() && (await stage.EventsAsync(cab)).Any(x => x.No == 1), 20);
            await Task.Delay(3_000);
        }

        await other.AskAsync($"ping 5 {cab}"); // Whether it is still a cab like the others
        await Stage.WithinAsync(async () => (await stage.EventsAsync(cab)).Any(x => x.No == 5), 10);
        await stop.CancelAsync();
        await beats;
        var all = await stage.EventsAsync();
        var after = all.Where(x => x.Cab == cab).ToArray()[before.Length..];

        // The longest time without a message handled in that slot, from just before the way out until the cab is let go
        string Silent(int slot)
        {
            var times = all.Where(x => x.No >= 1000 && x.At > since.AddSeconds(-1) && x.At < letGo && stage.Cabs[slot].Contains(x.Cab)).Select(x => x.At).Append(letGo).Order().ToArray();
            return S(times.Zip(times[1..], (a, b) => b - a).Max());
        }

        string Name(Child one) => one == copy ? "the copy" : "the other";
        string Named(string text) => text.Replace($" at {copy.Name} ", " at the copy ").Replace($" at {other.Name} ", " at the other ");
        var line = $"{which}; {answer}; {(stuck ? Named($"until it was let go the cab recorded {EventsOf(before, since)}") : Named($"the cab recorded {EventsOf(before, since)}"))}; silent at most: the slot's other cabs {Silent(slots[0])}, the copy's other slot {Silent(slots[1])}, the other copy's {string.Join(" and ", stage.SlotsBefore(other, since).Select(Silent))}; {MovesSince(stage, since, slots[0], copy)}";
        if (stuck) line += $"; begun {begun} times ({string.Join(", ", copy.Of("STUCK").Select(x => (x.At, Name(copy))).Concat(other.Of("STUCK").Select(x => (x.At, Name(other)))).Where(x => x.Item1 < letGo).OrderBy(x => x.Item1).Select(x => $"{x.Item2} {S(x.Item1 - since)}"))})"
            + Named($"; let go after {S(letGo - since)}: then recorded {EventsOf(after, letGo)}, begun again {copy.Of("STUCK").Length + other.Of("STUCK").Length - begun} times");
        else line += Named($"; and then {EventsOf(after, letGo)}");
        var warned = copy.Of("LOG").Where(x => x.At > since).ToArray();
        return line + $"; the copy's log: {LogOf(copy, since, most: 4)}{(warned.Any(x => x.Text.Contains($"{cab}")) ? ", names the cab" : warned.Length > 0 ? ", doesn't name the cab" : "")}";

        string Killed()
        {
            copy.Kill();
            return "killed";
        }
    }

    private static async Task<string> StepAsync(Stage stage, int repeat, string way)
    {
        var (copy, other, which) = Choose(stage, repeat);
        var cab = stage.Cabs[stage.SlotsOf(copy)[0]][0];
        await other.AskAsync($"stick 1 {way} any step {cab}");
        await stage.UntilAsync(() => copy.Of("STUCK").Length == 1, "the cab is stuck", 30);
        var since = copy.Of("STUCK")[0].At;
        for (var no = 2; no <= 4; no++) await other.AskAsync($"ping {no} {cab}");
        await WaitUntil(since.AddSeconds(15)); // Late after 5, and longer than DefaultExecutionTimeout, which is 5 here
        var cut = copy.Of("TOKEN").Length;
        var report = await other.AskAsync($"progress {cab}");
        var late = report.ValueKind != JsonValueKind.Object ? $"{report}" : $"{report.GetProperty("Processed")} of {report.GetProperty("Total")}, last progress {(DateTimeOffset.UtcNow - report.GetProperty("LastProgressAt").GetDateTimeOffset()).TotalSeconds:0} s ago, expected within {report.GetProperty("ExpectedProgressWithin")}";
        var meters = (await copy.AskAsync("meters")).GetProperty("Values").EnumerateObject().Where(x => x.Name.Contains("steps") && !x.Name.IsPublished()).Select(x => $"{x.Name} {x.Value}").ToArray();
        var log = LogOf(copy, since);
        var steps = copy.Of("STEP").Select(x => $"{S(x.At - since)} {x.Text}").ToArray();

        var asked = DateTimeOffset.UtcNow;
        var answer = await other.AskAsync($"cancel-step {cab}");
        await Task.Delay(20_000);
        var before = await stage.EventsAsync(cab);
        var letGo = DateTimeOffset.UtcNow;
        await copy.AskAsync("let-go");
        await Stage.WithinAsync(async () => (await stage.EventsAsync(cab)).Length >= 4, 15);
        await Task.Delay(2_000);
        var after = (await stage.EventsAsync(cab))[before.Length..];
        var begun = copy.Of("STUCK").Where(x => x.At > asked).ToArray();

        return $"{which}, DefaultExecutionTimeout 5 s; after 15 s: token cancelled {cut} times, the step's own report {late}, instruments: {string.Join(", ", meters)}, observer: {(steps.Length == 0 ? "nothing" : string.Join(" / ", steps))}, the log: {log}"
            + $"\nCancelStepAsync answered {answer}; token cancelled {(copy.Of("TOKEN").FirstOrDefault(x => x.At > asked) is { } token ? $"after {S(token.At - asked)}" : "never")}, begun again {begun.Count(x => x.At < letGo)} times{(begun.Length > 0 ? $", first after {S(begun[0].At - asked)}" : "")}; recorded in the 20 s after it: {EventsOf(before, asked)}; let go: then {EventsOf(after, letGo)}; observer since: {string.Join(" / ", copy.Of("STEP").Where(x => x.At > asked).Select(x => $"{S(x.At - asked)} {x.Text}"))}; the log since: {LogOf(copy, asked)}";
    }
}
