using Npgsql;

namespace Spike10.Run;

// Measure 2: the docs' second claim, that a handler's token is cancelled after 60 seconds
public partial class Measures
{
    private void AddToken()
    {
        foreach (var rule in new[] { "fleet", "none" })
        foreach (var (way, five) in new[] { ("Heeds", false), ("Deaf", false), ("Blocks", false), ("Spins", false), ("Holds", false), ("Queues", false), ("Heeds", true), ("Deaf", true) })
            Add(2, way, $"{(rule == "fleet" ? "with Fleet's rule" : "without the rule")}{(five ? ", [MessageTimeout(5)]" : "")}", 1, 560, 12, new() { ["RULE"] = rule, ["TELLS"] = "yes" }, (stage, repeat) => TokenAsync(stage, repeat, way, five));
    }

    private static async Task<string> TokenAsync(Stage stage, int repeat, string way, bool five)
    {
        var (copy, other, _) = Choose(stage, repeat);
        var cab = stage.Cabs[stage.SlotsOf(copy)[0]][0];
        NpgsqlConnection? holder = way == "Queues" ? await stage.LockAsync() : null;
        await other.AskAsync($"stick 1 {way} any {(five ? 5 : 0)} {cab}");
        await stage.UntilAsync(() => copy.Of("STUCK", cab).Length == 1, "the cab is stuck", 30);
        var since = copy.Of("STUCK", cab)[0].At;
        for (var no = 2; no <= 4; no++) await other.AskAsync($"ping {no} {cab}");

        var went = await Stage.WithinAsync(async () => (await stage.EventsAsync(cab)).Count(x => x.No is 2 or 3 or 4) == 3, 480 - (DateTimeOffset.UtcNow - since).TotalSeconds);
        var before = await stage.EventsAsync(cab);
        var letGo = DateTimeOffset.UtcNow;
        var inbox = await InboxOfAsync(stage, cab);
        if (holder != null) await holder.DisposeAsync();
        await Task.WhenAll(copy.AskAsync("let-go"), other.AskAsync("let-go"));
        await Stage.WithinAsync(async () => await stage.EventsAsync(cab) is { } now && now.Any(x => x.No == 1) && now.Length >= 4, 20);
        await Task.Delay(5_000); // Whether it runs once more
        var after = (await stage.EventsAsync(cab))[before.Length..];

        string Times(string kind, DateTimeOffset until) => string.Join(", ", copy.Of(kind, cab).Where(x => x.At < until).Select(x => S(x.At - since) + (kind == "THREW" ? $" {x.Text.Split(' ')[^1]}" : ""))) is { Length: > 0 } some ? some : "never";
        var dead = await stage.DeadLettersAsync();
        return $"handler begun at {Times("STUCK", letGo)}; token cancelled at {Times("TOKEN", letGo)}; threw at {Times("THREW", letGo)}; {(went ? "the next three handled" : "the next three not handled in 8 min")}; recorded: {EventsOf(before, since)}; inbox: {inbox}"
            + $"\nlet go after {S(letGo - since)}: then recorded {EventsOf(after, letGo)}; begun again {copy.Of("STUCK", cab).Concat(other.Of("STUCK", cab)).Count(x => x.At > letGo)} times; dead letters: {(dead.Length == 0 ? "none" : string.Join(", ", dead))}"
            + $"\nthe log until then: {LogOf(copy, since, letGo)}"
            + $"\nthe log after it: {LogOf(copy, letGo)}";
    }

    // A waiting message has its cab only in its body, since the column group_id is empty
    private static async Task<string> InboxOfAsync(Stage stage, Guid cab)
    {
        var rows = await stage.QueryAsync($"select message_type || ' ' || status || ', attempts ' || attempts from fleet.wolverine_incoming_envelopes where status <> 'Handled' and position('{cab}'::bytea in body) > 0", r => r.GetString(0));
        return rows.Length == 0 ? "nothing waits" : string.Join(", ", rows.CountBy(x => x).Select(x => $"{x.Value} x {x.Key}"));
    }
}
