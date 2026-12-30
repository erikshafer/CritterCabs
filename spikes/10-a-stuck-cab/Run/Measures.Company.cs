namespace Spike10.Run;

// Measure 7: the whole company, with cabs that get stuck on an offer
public partial class Measures
{
    private void AddCompany()
    {
        for (var repeat = 1; repeat <= Math.Min(repeats ?? 2, 2); repeat++)
        foreach (var customers in new[] { 10, 25 })
        foreach (var count in new[] { 0, 1, 3 })
        {
            var (now, title) = (repeat, $"7 | {(count == 0 ? "-" : "Deaf")} | {customers} customers, {(count == 0 ? "nothing" : count == 1 ? "one cab" : "three cabs")} stuck | {repeat} | ");
            _jobs.Add(new Job(7, title, 330, async () =>
            {
                await using var company = await Company.StartAsync(customers);
                var line = await RunCompanyAsync(company, count, now);
                Console.Error.WriteLine(title + line);
                return [.. line.Split('\n').Select(x => title + x)];
            }));
        }
    }

    private static async Task<string> RunCompanyAsync(Company company, int count, int repeat)
    {
        // The database's clock is Docker's, which can be a little off
        var clock = (await company.QueryAsync("fleet", "select clock_timestamp()", x => x.GetFieldValue<DateTimeOffset>(0)))[0] - DateTimeOffset.UtcNow;
        await company.StartSimulatorAsync();
        await Task.Delay(60_000);

        // Cabs of one copy, which is the leader in the second repeat
        var slots = company.Slots[^1];
        var copy = company.Copies.Single(x => x.Node == slots.Leader == (repeat == 2));
        var cabs = (await company.QueryAsync("fleet", "select a.actor_id::uuid, a.placement_hash, (f.data->>'CabNumber')::int from fleet.wolverine_actors a join fleet.mt_doc_freecab f on f.id = a.actor_id::uuid order by 3",
                x => (Id: x.GetGuid(0), Slot: (int)(Convert.ToInt64(x.GetValue(1)) % 4), Number: x.GetInt32(2))))
            .Where(x => slots.Owners[x.Slot] == copy.Node).Take(count).ToArray();
        var trouble = company.Trouble;
        foreach (var cab in cabs) await File.WriteAllTextAsync(Path.Combine(trouble, $"{cab.Number}"), $"{copy.ProcessId}");

        // From the moment that the last of them got stuck, or from now on when none is to
        var from = DateTimeOffset.UtcNow;
        if (count > 0)
        {
            await Company.UntilAsync(() => Task.FromResult(cabs.All(x => File.Exists(Path.Combine(trouble, $"{x.Number}.stuck")))), "the cabs are stuck", 240);
            from = DateTimeOffset.UtcNow;
            Console.Error.WriteLine($"stuck: {string.Join(", ", cabs.Select(x => $"cab {x.Number} {x.Id}"))}");
        }

        await Task.Delay(100_000);
        var health = await company.HealthAsync();
        await WaitUntil(from.AddSeconds(120));

        var stuck = cabs.Select(x => x.Id).ToHashSet();
        var those = string.Join(", ", stuck.Select(x => $"'{x}'").DefaultIfEmpty("''"));
        var of = string.Join(" or ", stuck.Select(x => $"position('{x}'::bytea in body) > 0"));
        var waiting = count == 0 ? [] : await company.QueryAsync("fleet", $"select split_part(message_type, '.', -1) from fleet.wolverine_incoming_envelopes where status <> 'Handled' and ({of})", x => x.GetString(0));
        var screens = count == 0 ? [] : await company.QueryAsync("fleet", $"select s.data->>'Status' || ', ' || case when (f.data->>'HasRide')::bool then 'with a ride' else 'free' end from fleet.mt_doc_terminalscreen s join fleet.mt_doc_freecab f on f.id = s.id where s.id::text in ({those})", x => x.GetString(0));
        var killed = DateTimeOffset.UtcNow;
        if (count > 0) using (var process = System.Diagnostics.Process.GetProcessById(copy.ProcessId)) process.Kill();
        await Task.Delay(75_000);

        DateTimeOffset Here(DateTimeOffset at) => at - clock;
        var asked = (await company.QueryAsync("dispatch", "select stream_id, timestamp from dispatch.mt_events where type = 'ride_requested'", x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1)))))
            .Where(x => x.At >= from && x.At < killed).ToArray();
        var offers = await company.QueryAsync("dispatch", "select stream_id, timestamp, (data->>'CabId')::uuid, (data->>'OfferId')::uuid from dispatch.mt_events where type = 'ride_offered' order by timestamp",
            x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1)), Cab: x.GetGuid(2), Offer: x.GetGuid(3)));
        var assigned = (await company.QueryAsync("dispatch", "select stream_id, min(timestamp) from dispatch.mt_events where type = 'ride_assigned' group by 1", x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1))))).ToDictionary(x => x.Ride, x => x.At);
        var ended = (await company.QueryAsync("dispatch", "select stream_id, type from dispatch.mt_events where type in ('ride_cancelled', 'no_cab_found')", x => (Ride: x.GetGuid(0), Type: x.GetString(1)))).ToLookup(x => x.Ride, x => x.Type);

        var during = offers.Where(x => x.At >= from.AddSeconds(-1) && x.At < killed).ToArray();
        var toStuck = during.Where(x => stuck.Contains(x.Cab)).ToArray();

        // A ride that never got a cab counts as the longest
        var waits = asked.Select(x => assigned.TryGetValue(x.Ride, out var at) ? (at - x.At).TotalSeconds : double.PositiveInfinity).Order().ToArray();
        string Wait(double seconds) => double.IsPositiveInfinity(seconds) ? "never" : $"{seconds:0.0} s";
        var never = asked.Where(x => !assigned.ContainsKey(x.Ride)).ToArray();
        var line = $"{(repeat == 2 ? "the leader" : "not the leader")}; in 2 minutes {asked.Length} rides asked for and {during.Length} offers made, {toStuck.Length} of them to the stuck{(count > 1 ? $" ({string.Join(", ", toStuck.CountBy(x => x.Cab).Select(x => x.Value))})" : "")}, for {toStuck.DistinctBy(x => x.Ride).Count()} rides"
            + $"; until a ride had a cab {(waits.Length == 0 ? "-" : $"{Wait(waits[waits.Length / 2])} as the median, {Wait(waits.Where(double.IsFinite).DefaultIfEmpty(double.PositiveInfinity).Max())} at most")}, {never.Length} never{(never.Length == 0 ? "" : $" ({string.Join(", ", never.SelectMany(x => ended[x.Ride].DefaultIfEmpty("still looking")).CountBy(x => x).Select(x => $"{x.Value} {x.Key.Replace('_', ' ')}"))})")}"
            + $"; for {asked.Count(x => offers.FirstOrDefault(y => y.Ride == x.Ride) is { Offer: var id } first && id != Guid.Empty && stuck.Contains(first.Cab))} rides the first offer went to a stuck cab"
            + $"; after 100 s Aspire: {health}; dead letters: {(await company.QueryAsync("fleet", "select count(*) from fleet.wolverine_dead_letters", x => x.GetInt64(0)))[0]} in Fleet, {(await company.QueryAsync("dispatch", "select count(*) from dispatch.wolverine_dead_letters", x => x.GetInt64(0)))[0]} in Dispatch";
        if (count == 0) return line;

        line += $"; the drivers' screens and the list of free cabs: {string.Join(" / ", screens)}; waiting for them: {string.Join(", ", waiting.CountBy(x => x).Select(x => $"{x.Value} {x.Key}"))}; Fleet's log names a stuck cab in {company.Logs.Count(x => x.Resource.StartsWith("fleet") && x.At > from && x.At < killed && Severe(x.Text) && cabs.Any(y => x.Text.Contains($"{y.Id}")))} warnings or errors";

        var events = await company.QueryAsync("fleet", $"select stream_id, type, timestamp, data->>'OfferId' from fleet.mt_events where stream_id::text in ({those}) order by timestamp", x => (Cab: x.GetGuid(0), Type: x.GetString(1), At: Here(x.GetFieldValue<DateTimeOffset>(2)), Offer: x.IsDBNull(3) ? Guid.Empty : Guid.Parse(x.GetString(3))));
        var old = toStuck.Select(x => x.Offer).ToHashSet();
        foreach (var cab in cabs)
        {
            var after = events.Where(x => x.Cab == cab.Id && x.At > killed).ToArray();
            var still = (await company.QueryAsync("fleet", $"select count(*) from fleet.wolverine_incoming_envelopes where status <> 'Handled' and position('{cab.Id}'::bytea in body) > 0", x => x.GetInt64(0)))[0];
            line += $"\nafter the kill, cab {cab.Number}: {(after.Length == 0 ? "no event in 75 s" : $"its first event after {S(after[0].At - killed)}, {after[0].Type}")}; of its {toStuck.Count(x => x.Cab == cab.Id)} old offers {after.Count(x => x.Type == "offer_received" && old.Contains(x.Offer))} recorded; then {after.Count(x => x.Type == "offer_received" && !old.Contains(x.Offer))} new offers, {after.Count(x => x.Type == "offer_accepted")} accepted; {still} messages still wait";
        }

        return line;

        static bool Severe(string text) => text.Contains("warn", StringComparison.OrdinalIgnoreCase) || text.Contains("fail", StringComparison.OrdinalIgnoreCase) || text.Contains("error", StringComparison.OrdinalIgnoreCase);
    }
}
