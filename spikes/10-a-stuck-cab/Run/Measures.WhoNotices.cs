using System.Text.Json;

namespace Spike10.Run;

// Measure 5: what shows that a cab is stuck, and what of it names the cab
public partial class Measures
{
    private void AddWhoNotices()
    {
        foreach (var (what, count, waiting) in new[] { ("nothing stuck", 0, 0), ("one stuck, nothing waiting", 1, 0), ("one stuck, 3 waiting", 1, 3), ("50 of one slot stuck", 50, 0), ("one stuck, 1100 waiting", 1, 1100) })
            Add(5, count == 0 ? "-" : "Deaf", what, 1, 340, 60, new() { ["TELLS"] = "yes" }, (stage, repeat) => WhoNoticesAsync(stage, repeat, count, waiting));
    }

    private static async Task<string> WhoNoticesAsync(Stage stage, int repeat, int count, int waiting)
    {
        var (copy, other, _) = Choose(stage, repeat);
        var slots = stage.SlotsOf(copy);
        var cab = stage.Cabs[slots[0]][0]; // The one that is looked for. In the first case nothing is wrong with it
        var busy = stage.Cabs.SelectMany(x => x[55..57]).ToArray();
        for (var no = 1; no <= 3; no++) await other.AskAsync($"ping {no} {Cabs(stage.Cabs.SelectMany(x => x))}"); // Each cab has done something before
        if (count > 0) await other.AskAsync($"stick 10 Deaf any 0 {Cabs(stage.Cabs[slots[0]][..count])}");
        await stage.UntilAsync(() => copy.Of("STUCK").Length == count, "the cabs are stuck", 30);
        var since = DateTimeOffset.UtcNow;
        if (waiting > 0) await other.AskAsync($"flood 10000 {waiting} {cab}", 60);

        List<string> lines = [];
        var beat = 100;
        foreach (var seconds in new[] { 10, 90, 300 })
        {
            while (DateTimeOffset.UtcNow < since.AddSeconds(seconds)) // The company goes on: two cabs of each slot get a message every 2 seconds
                await Task.WhenAll(other.AskAsync($"ping {beat++} {Cabs(busy)}"), Task.Delay(2000));

            var (meters, of) = ((await copy.AskAsync("meters")), await copy.AskAsync($"find {cab}"));
            var nodes = await stage.QueryAsync("select node_number, now() - health_check from fleet.wolverine_nodes order by 1", r => $"node {r.GetInt32(0)} {r.GetTimeSpan(1).TotalSeconds:0} s ago");
            var inbox = await stage.QueryAsync($"select count(*), coalesce(extract(epoch from now() - min(timestamp)), 0)::float8, count(*) filter (where position('{cab}'::bytea in body) > 0), count(group_id) from fleet.wolverine_incoming_envelopes where status <> 'Handled'",
                r => $"{r.GetInt64(0)} not handled, by the column timestamp the oldest came {r.GetDouble(1):0} s ago, {r.GetInt64(2)} have the cab in their body, {r.GetInt64(3)} a group_id");
            var log = copy.Of("LOG").Concat(other.Of("LOG")).Where(x => x.At > since).ToArray();
            var values = meters.GetProperty("Values").EnumerateObject().Where(x => !x.Name.EndsWith("(published)")).ToDictionary(x => x.Name, x => x.Value.GetDouble());
            lines.Add($"after {seconds} s: /health {await copy.HealthAsync()}; nodes: {string.Join(", ", nodes)}; the registry: {Registry(of)}; inbox: {inbox.Single()}; the log: {LogOf(copy, since)}{(log.Any(x => x.Text.Contains($"{cab}")) ? ", names the cab" : ", doesn't name the cab")}");
            lines.Add($"after {seconds} s, instruments: {string.Join(", ", values.OrderBy(x => x.Key).Select(x => $"{x.Key} {x.Value:0.##}"))}; {(values.Keys.Any(x => x.Contains($"{cab}")) ? "one names the cab" : "none names the cab")}");
            var spans = meters.GetProperty("Spans").EnumerateObject().ToArray();
            lines.Add($"after {seconds} s, traces: {spans.Sum(x => x.Value.GetInt64())} spans ended, {spans.Where(x => x.Name.Contains($"{cab}")).Sum(x => x.Value.GetInt64())} of them name the cab; begun and not ended, so not exported: {meters.GetProperty("Open")}");
        }

        var never = (await copy.AskAsync("meters")).GetProperty("Values").EnumerateObject().Select(x => x.Name).ToArray();
        lines.Add("instruments without a value: " + string.Join(", ", never.Where(x => x.EndsWith(" (published)")).Select(x => x[..^12]).Where(x => !never.Any(y => y.StartsWith(x) && !y.IsPublished()))));
        return string.Join('\n', lines);
    }

    private static string Registry(JsonElement of) => of.ValueKind != JsonValueKind.Object
        ? $"{of}"
        : $"{of.GetProperty("Status")}, last activity {(DateTimeOffset.UtcNow - of.GetProperty("LastActivity").GetDateTimeOffset()).TotalSeconds:0} s ago, place {of.GetProperty("Place")} of {of.GetProperty("Of")} in LastActivityAscending";
}

internal static class Names
{
    public static bool IsPublished(this string name) => name.EndsWith(" (published)");
}
