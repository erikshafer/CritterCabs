namespace Spike10.Run;

// What the lines of more than one measure tell
public partial class Measures
{
    // When a copy gave no sign of life for more than 3 seconds, by this program's clock
    private static (double From, double To, bool Back)[] Silences(Stage stage, Child copy, DateTimeOffset since)
    {
        List<(double, double, bool)> silences = [];
        DateTimeOffset? sign = null, heard = null;
        foreach (var facts in stage.Watcher.All)
        {
            if (!facts.Alive.TryGetValue(copy.Number, out var newest) || newest == sign) continue;
            if (heard != null && facts.At > since && (facts.At - heard.Value).TotalSeconds > 3) silences.Add(((heard.Value - since).TotalSeconds, (facts.At - since).TotalSeconds, true));
            (sign, heard) = (newest, facts.At);
        }

        var end = stage.Watcher.Now.At;
        if (heard != null && (end - heard.Value).TotalSeconds > 3) silences.Add(((heard.Value - since).TotalSeconds, (end - since).TotalSeconds, false));
        return [.. silences];
    }

    private static string SilencesOf(Stage stage, Child copy, DateTimeOffset since) => Silences(stage, copy, since) is { Length: > 0 } some
        ? "silent " + string.Join(" and ", some.Select(x => $"from {x.From:0.0} s {(x.Back ? $"to {x.To:0.0} s" : $"until the end at {x.To:0.0} s")}"))
        : "never silent";

    // Who had how many slots, each time that this changed
    private static string SlotsSince(Stage stage, DateTimeOffset since, params (Child Copy, string Name)[] copies)
    {
        List<string> story = [];
        string? last = null;
        foreach (var facts in stage.Watcher.All.Where(x => x.At > since))
        {
            var now = string.Join(", ", copies.Select(x => $"{x.Name} {facts.Slots.Count(y => y == x.Copy.Number)}")) + (facts.Slots.Count(x => x == null) is > 0 and var nobody ? $", nobody {nobody}" : "");
            if (last != null && now != last) story.Add($"after {S(facts.At - since)} {now}");
            last = now;
        }

        return story.Count == 0 ? "no slot moved" : "slots: " + string.Join("; ", story);
    }

    // What became of each slot that changed hands
    private static string MovesSince(Stage stage, DateTimeOffset since, int cabsSlot, Child copy)
    {
        List<string> stories = [];
        var facts = stage.Watcher.All.Where(x => x.At > since.AddSeconds(-1)).ToArray();
        string Who(int? number) => number == null ? "nobody" : number == copy.Number ? "the copy" : "the other";
        for (var slot = 0; slot < Stage.Slots; slot++)
        {
            var story = Who(facts[0].Slots[slot]);
            for (var i = 1; i < facts.Length; i++)
                if (facts[i].Slots[slot] != facts[i - 1].Slots[slot]) story += $", {Who(facts[i].Slots[slot])} from {S(facts[i].At - since)}";
            if (story.Contains(',')) stories.Add($"{(slot == cabsSlot ? "the cab's slot" : Who(facts[0].Slots[slot]) == "the copy" ? "the copy's other slot" : "a slot of the other")}: {story}");
        }

        return stories.Count == 0 ? "no slot moved" : string.Join("; ", stories);
    }

    // The log since then, each kind of line once, with the parts cut that differ from run to run. It leaves out what is
    // said at Information of each message that comes and is handled, and of each question for /health
    private static string LogOf(Child copy, DateTimeOffset since, DateTimeOffset? until = null, int most = 8)
    {
        var lines = copy.Of("LOG").Where(x => x.At > since && !IsRoutine().IsMatch(x.Text) && (until == null || x.At < until)).Select(x => (Text: Shorten(x.Text), x.At)).GroupBy(x => x.Text).ToArray();
        return lines.Length == 0 ? "nothing" : string.Join(" / ", lines.Take(most).Select(x => $"{(x.Count() > 1 ? $"{x.Count()} times from {S(x.First().At - since)}" : S(x.First().At - since))}: {x.Key}")) + (lines.Length > most ? $" / and {lines.Length - most} other kinds" : "");
    }

    [System.Text.RegularExpressions.GeneratedRegex("^Information (Microsoft.AspNetCore|.*(Started processing|Finished processing|Successfully processed))")]
    private static partial System.Text.RegularExpressions.Regex IsRoutine();

    private static string Shorten(string text)
    {
        text = System.Text.RegularExpressions.Regex.Replace(text, "[0-9a-f]{8}-?[0-9a-f]{4}-?[0-9a-f]{4}-?[0-9a-f]{4}-?[0-9a-f]{12}", "<id>");
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\d+ ms|cabs\d|count \d+", x => x.Value[0] == 'c' ? x.Value.TrimEnd("0123456789 ".ToCharArray()) + "<n>" : "<n> ms");
        return text.Length > 300 ? text[..300] + "…" : text;
    }

    // The events of one cab in the order in which it recorded them
    private static string EventsOf(IEnumerable<Recorded> events, DateTimeOffset since) => string.Join(", ", events.OrderBy(x => x.Version).Select(x => $"{(x.No == 0 ? x.Type : $"no. {x.No}")}{(x.Type == "was_stuck" ? " (the one that stuck)" : "")} at {x.Copy} after {S(x.At - since)}")) is { Length: > 0 } some ? some : "none";
}
