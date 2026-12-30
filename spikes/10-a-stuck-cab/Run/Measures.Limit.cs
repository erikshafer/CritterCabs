namespace Spike10.Run;

// Measure 1: the docs' first claim, that a slow actor never holds up any other actor. And measure 4: one with a long mailbox
public partial class Measures
{
    private void AddLimit()
    {
        foreach (var (way, count, limit) in new[] { ("Deaf", 1, 50), ("Deaf", 10, 50), ("Deaf", 49, 50), ("Deaf", 50, 50), ("Deaf", 51, 50), ("Heeds", 50, 50), ("Deaf", 9, 10), ("Deaf", 10, 10), ("Deaf", 99, 100), ("Deaf", 100, 100) })
            Add(1, way, $"{count} stuck, limit {limit}", 3, 130, count + 8, limit == 50 ? null : new() { ["LIMIT"] = $"{limit}" }, (stage, repeat) => LimitAsync(stage, repeat, way, count, limit));

        // Below the limit of each slot, but as many as Wolverine 7.5 lets a whole node run at once
        Add(1, "Deaf", "80 stuck, 40 in each of the copy's slots, limit 50", 3, 130, 48, null, (stage, repeat) => LimitAsync(stage, repeat, "Deaf", 40, 50, both: true));
    }

    private static async Task<string> LimitAsync(Stage stage, int repeat, string way, int count, int limit, bool both = false)
    {
        var (copy, other, which) = Choose(stage, repeat);
        var slots = stage.SlotsOf(copy);
        Guid[] stuck = [.. stage.Cabs[slots[0]][..count], .. both ? stage.Cabs[slots[1]][..count] : []];
        var groups = new (string Name, Guid[] Cabs)[]
        {
            ("same slot", stage.Cabs[slots[0]][count..]),
            ("the copy's other slot", stage.Cabs[slots[1]][^8..]),
            ("the other copy", [.. stage.SlotsOf(other).SelectMany(x => stage.Cabs[x][..4])])
        };

        await other.AskAsync($"stick 1 {way} any 0 {Cabs(stuck)}");
        await stage.UntilAsync(() => copy.Of("STUCK").Length >= Math.Min(count, limit) * (both ? 2 : 1), "the cabs are stuck", 30);
        var since = DateTimeOffset.UtcNow;
        int[] asks = [3, 30, 100];
        foreach (var ask in asks)
        {
            await WaitUntil(since.AddSeconds(ask));
            await other.AskAsync($"ping {ask} {Cabs(groups.SelectMany(x => x.Cabs))}");
        }

        await Task.Delay(10_000);
        var before = await stage.EventsAsync();
        var begun = copy.Of("STUCK").Length;
        var letGo = DateTimeOffset.UtcNow;
        await copy.AskAsync("let-go");
        var all = groups.SelectMany(x => x.Cabs).ToHashSet();
        var came = await Stage.WithinAsync(async () => (await stage.EventsAsync()).Count(x => x.Type == "pinged") == asks.Length * all.Count, 60);
        var late = (await stage.EventsAsync()).Where(x => x.Type == "pinged" && x.At > letGo).ToArray();

        var line = $"{which}; " + string.Join("; ", groups.Select(group => $"{group.Name}: " + string.Join(", ", asks.Select(ask =>
        {
            var handled = before.Where(x => x.No == ask && x.Type == "pinged" && group.Cabs.Contains(x.Cab)).Select(x => (x.At - x.SentAt!.Value).TotalMilliseconds).ToArray();
            return handled.Length == group.Cabs.Length ? $"after {ask} s {Ms(handled)}" : $"after {ask} s {handled.Length} of {group.Cabs.Length} handled{(handled.Length > 0 ? $" ({Ms(handled)})" : "")}";
        }))));
        return line + $"; let go after {S(letGo - since)}, {(late.Length > 0 ? $"and {late.Length} messages that had waited came {S(late.Max(x => x.At) - letGo)} later at most" : "with nothing left waiting")}{(came ? "" : ", but not all")}; tokens cancelled {copy.Of("TOKEN").Length}, handlers begun {begun}, slots moved {(stage.SlotsOf(copy).SequenceEqual(slots) ? "no" : "yes")}";
    }

    private void AddMailbox()
    {
        foreach (var sender in new[] { "the other copy", "its own copy" })
        foreach (var count in new[] { 900, 1000, 1100 })
            Add(4, "Deaf", $"{count} messages waiting, sent from {sender}", 1, 110, 12, new() { ["TELLS"] = "yes" }, (stage, repeat) => MailboxAsync(stage, repeat, count, sender == "its own copy"));
    }

    private static async Task<string> MailboxAsync(Stage stage, int repeat, int count, bool own)
    {
        var (copy, other, _) = Choose(stage, repeat);
        var slots = stage.SlotsOf(copy);
        var (stuck, rest, beside) = (stage.Cabs[slots[0]][0], stage.Cabs[slots[0]][1..9], stage.Cabs[slots[1]][..8]);
        await other.AskAsync($"stick 1 Deaf any 0 {stuck}");
        await stage.UntilAsync(() => copy.Of("STUCK").Length == 1, "the cab is stuck", 30);

        var from = DateTimeOffset.UtcNow;
        var flood = (own ? copy : other).AskAsync($"flood 10000 {count} {stuck}", 60);

        // One to each of the others, every second, from both copies, while the flood comes and for 70 seconds after it
        var no = 0;
        async Task AskOthersAsync()
        {
            no++;
            await Task.WhenAll(other.AskAsync($"ping {no} {Cabs(rest.Concat(beside))}"), copy.AskAsync($"ping {1000 + no} {Cabs(rest)}"), Task.Delay(1000));
        }

        while (!flood.IsCompleted) await AskOthersAsync();
        var sent = DateTimeOffset.UtcNow;
        while (DateTimeOffset.UtcNow < sent.AddSeconds(70)) await AskOthersAsync();
        var before = await stage.EventsAsync();
        var letGo = DateTimeOffset.UtcNow;
        await copy.AskAsync("let-go");
        for (var more = 0; more < 5; more++) await AskOthersAsync();
        var came = await Stage.WithinAsync(async () => await stage.CountAsync($"select count(*) from fleet.mt_events where type <> 'cab_started'") == count + 1 + no * 24, 60);
        var after = await stage.EventsAsync();

        string Of(string name, Guid[] cabs, bool fromOwn)
        {
            bool Is(Recorded x) => cabs.Contains(x.Cab) && x.No >= 1000 == fromOwn && x.Type == "pinged";
            var handled = before.Where(Is).ToArray();
            var late = after.Where(x => Is(x) && x.At > letGo && x.SentAt < letGo).ToArray();
            var line = $"{name}: longest wait {S(after.Where(Is).Max(x => x.At - x.SentAt!.Value))}";
            return late.Length == 0 ? line : line + $", the last one handled was sent {S(handled.Max(x => x.SentAt!.Value) - from)} after the first of the {count}, {late.Length} waited until the cab was let go, and then up to {S(late.Max(x => x.At) - letGo)}";
        }

        return $"all sent after {S(sent - from)}; {Of("same slot, sent from the other copy", rest, false)}; {Of("same slot, sent from its own copy", rest, true)}; {Of("the copy's other slot", beside, false)}; let go after {S(letGo - from)}, {(came ? "and all were handled" : "and not all were handled")} within {S(after.Max(x => x.At) - letGo)}; the log: {LogOf(copy, from, letGo)}";
    }
}
