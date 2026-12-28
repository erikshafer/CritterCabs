using System.Net.Sockets;

namespace Spike08.Run;

// Measures 4 and 5: the whole company, with its simulator, while each copy of Fleet in turn stands still
public partial class Measures
{
    private const int Still = 25;
    private readonly List<(string Way, int Repeat, Func<Task<string[]>> RunAsync)> _companies = [];

    // One time that a copy stood still
    private record StoodStill(FleetCopy Copy, DateTimeOffset From, DateTimeOffset Until, bool IsLeader, bool HasDispatch);

    private void AddCompany()
    {
        // Measures 1 and 2 don't say which of Ping and Redial is the second best, so all of them run
        for (var repeat = 1; repeat <= Math.Min(repeats ?? 2, 2); repeat++)
        foreach (var (way, patch) in new[] { (Ways.Today, null), (Ways.Ping1, "ping.patch"), (Ways.Redial, "redial.patch"), (Ways.Beside, "beside.patch") })
        {
            var no = repeat;
            _companies.Add((way, no, () => RunCompanyAsync(way, patch, no, withFifth: way == Ways.Today && no == 1)));
        }
    }

    private async Task<string[]> RunCompanyAsync(string way, string? patch, int repeat, bool withFifth)
    {
        await using var company = await Company.StartAsync(patch, seconds: 5 * Still + 5);
        var clock = (await company.QueryAsync("fleet", "select clock_timestamp()", x => x.GetFieldValue<DateTimeOffset>(0)))[0] - DateTimeOffset.UtcNow;
        await company.StartSimulatorAsync();

        // The leader first in one repeat, and last in the other
        List<StoodStill> times = [];
        var leader = company.Slots[^1].Leader;
        foreach (var copy in company.Copies.OrderBy(x => (x.Node == leader) == (repeat == 1) ? 0 : 1))
        {
            await Task.Delay(TimeSpan.FromSeconds(Still));
            var isLeader = company.Slots[^1].Leader == copy.Node;
            var hasDispatch = company.Logs.LastOrDefault(IsCallToFleet)?.Resource == copy.Name;
            var from = DateTimeOffset.UtcNow;
            StandStill.Stop(copy.ProcessId);
            await Task.Delay(TimeSpan.FromSeconds(Still));
            times.Add(new StoodStill(copy, from, DateTimeOffset.UtcNow, isLeader, hasDispatch));
            StandStill.GoOn(copy.ProcessId);
        }

        LogLine? verdict = null;
        await Company.UntilAsync(() => Task.FromResult((verdict = company.Logs.LastOrDefault(x => x.Resource == "simulator" && x.Text.Contains(" is well"))) != null), "the simulator has its verdict", 420);
        await Task.Delay(2000);

        List<string> lines = [];
        foreach (var (time, index) in times.Select((x, i) => (x, i)))
            lines.Add($"4 | {way} | {(index == 0 ? "first" : "second")} time, {(time.IsLeader ? "the leader" : "not the leader")}, {(time.HasDispatch ? "with" : "without")} Dispatch's connection | {repeat} | {await DescribeAsync(company, time, clock)}");
        lines.Add($"4 | {way} | whole run | {repeat} | {await WholeRunAsync(company, verdict!)}");
        if (withFifth) lines.AddRange(await ProxyAsync(company));
        return [.. lines];
    }

    private static bool IsCallToFleet(LogLine x) => x.Resource.StartsWith("fleet-") && x.Text.Contains("Request starting") && x.Text.Contains("/crittercabs.FleetCalls/");

    private static async Task<string> DescribeAsync(Company company, StoodStill time, TimeSpan clock)
    {
        // The database's clock is Docker's, which can be a little off
        DateTimeOffset Here(DateTimeOffset at) => at - clock;
        var asked = (await company.QueryAsync("dispatch", "select (data->>'RideId')::uuid, timestamp from dispatch.mt_events where type = 'ride_requested'", x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1)))))
            .Where(x => x.At >= time.From && x.At < time.Until).ToArray();
        var made = await company.QueryAsync("dispatch", "select (data->>'RideId')::uuid, timestamp, (data->>'CabId')::uuid, (data->>'CabNumber')::int from dispatch.mt_events where type = 'ride_offered' order by timestamp",
            x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1)), Cab: x.GetGuid(2), Number: x.GetInt32(3)));
        var recorded = await company.QueryAsync("fleet", "select (data->>'RideId')::uuid, timestamp, (data->>'CabId')::uuid from fleet.mt_events where type = 'offer_received' order by timestamp",
            x => (Ride: x.GetGuid(0), At: Here(x.GetFieldValue<DateTimeOffset>(1)), Cab: x.GetGuid(2)));
        var slotOf = (await company.QueryAsync("fleet", "select actor_id, placement_hash from fleet.wolverine_actors where alias = 'cab'", x => (Cab: Guid.Parse(x.GetString(0)), Hash: Convert.ToInt64(x.GetValue(1)))))
            .ToDictionary(x => x.Cab, x => (int)(x.Hash % 4));

        // Whose cab it was when the offer went to it
        bool AtTheStill(Guid cab, DateTimeOffset at) => company.Slots.Last(x => x.At <= at).Owners.TryGetValue(slotOf[cab], out var node) && node == time.Copy.Node;

        string Waits(Func<Guid, DateTimeOffset?> first)
        {
            var waits = asked.Select(x => first(x.Ride) - x.At).ToArray();
            var had = waits.OfType<TimeSpan>().Select(x => x.TotalSeconds).Order().ToArray();
            return had.Length == 0 ? "never" : $"{had[had.Length / 2]:0.0} s as the median, {had[^1]:0.0} at most, {waits.Length - had.Length} never";
        }

        var line = $"{asked.Length} rides asked for; until Dispatch had a cab to offer it to, {Waits(ride => made.Where(x => x.Ride == ride).Select(x => (DateTimeOffset?)x.At).FirstOrDefault())}";
        line += $"; until a cab had the offer, {Waits(ride => recorded.Where(x => x.Ride == ride).Select(x => (DateTimeOffset?)x.At).FirstOrDefault())}";

        // The longest gap that lies in this time, at least in part
        var marks = recorded.Select(x => x.At).ToArray();
        var gap = marks.Zip(marks.Skip(1)).Where(x => x.Second > time.From && x.First < time.Until).MaxBy(x => x.Second - x.First);
        line += $"; no cab got an offer for {(gap.Second - gap.First).TotalSeconds:0.0} s, from {(gap.First - time.From).TotalSeconds:+0.0;-0.0} s";

        var during = made.Where(x => x.At >= time.From && x.At < time.Until).ToArray();
        var toTheStill = during.Where(x => AtTheStill(x.Cab, x.At)).ToArray();
        line += $"; {during.Length} offers went out, {toTheStill.Length} of them to {toTheStill.DistinctBy(x => x.Cab).Count()} cabs in the copy that stood still";
        if (toTheStill.Length > 0) line += $" ({string.Join(", ", toTheStill.CountBy(x => x.Number).OrderByDescending(x => x.Value).Select(x => $"cab {x.Key} {x.Value}"))})";
        line += $" and {during.Length - toTheStill.Length} to {during.Where(x => !toTheStill.Contains(x)).DistinctBy(x => x.Cab).Count()} in the other; {recorded.Count(x => x.At >= time.From && x.At < time.Until)} were recorded";

        var logs = company.Logs;
        line += $"; Dispatch took {logs.Count(x => x.Resource.StartsWith("dispatch") && x.At >= time.From && x.At < time.Until + TimeSpan.FromSeconds(5) && x.Text.Contains("Fleet did not say which cab"))} questions without an answer for \"no cab\"";
        line += $"; once it went on, the copy took {logs.Count(x => IsCallToFleet(x) && x.Resource == time.Copy.Name && x.At >= time.Until && x.At < time.Until + TimeSpan.FromSeconds(1))} calls in its first second";
        var moved = company.Slots.FirstOrDefault(x => x.At > time.From && x.At < time.Until && x.Owners.Count == 4 && x.Owners.Values.All(y => y != time.Copy.Node));
        return line + $"; its slots {(moved == null ? "stayed" : $"went to the other copy after {(moved.At - time.From).TotalSeconds:0} s")}";
    }

    private static async Task<string> WholeRunAsync(Company company, LogLine verdict)
    {
        var offers = await company.QueryAsync("fleet", "select count(*)::int from fleet.mt_events where type = 'offer_received' group by data->>'OfferId'", x => x.GetInt32(0));
        var rides = (await company.QueryAsync("dispatch", "select count(*)::int from dispatch.mt_events where type = 'ride_requested'", x => x.GetInt32(0)))[0];
        List<string> dead = [];
        foreach (var service in new[] { "fleet", "dispatch" })
        {
            var types = await company.QueryAsync(service, $"select message_type, exception_type from {service}.wolverine_dead_letters", x => $"{x.GetString(0)} with {(x.IsDBNull(1) ? "no exception" : x.GetString(1))}");
            dead.Add($"{types.Length} dead letters in {char.ToUpperInvariant(service[0])}{service[1..]}{(types.Length > 0 ? $" ({string.Join(", ", types.CountBy(x => x).Select(x => $"{x.Value} {x.Key}"))})" : "")}");
        }

        var wrong = company.Logs.Where(x => x.Resource == "simulator" && x.Text.Contains("WRONG: ")).Select(x => x.Text.Split("WRONG: ")[1]).ToArray();
        return $"{rides} rides; {offers.Length} offers recorded, {offers.Count(x => x > 1)} of them twice; {string.Join(", ", dead)}; the simulator says \"{verdict.Text.Split("  ")[^1].Split(':')[0]}\"{(wrong.Length > 0 ? $", since {string.Join(" and ", wrong)}" : "")}";
    }

    // Measure 5: 24 new connections to Aspire's proxy, one after the other. Its own to a copy says which one it took
    private static async Task<string[]> ProxyAsync(Company company)
    {
        var (first, second) = (company.Copies[0], company.Copies[1]);
        List<string> lines = [await ConnectAsync("both well")];
        StandStill.Stop(first.ProcessId);
        lines.Add(await ConnectAsync("the first standing still"));
        StandStill.GoOn(first.ProcessId);
        await Task.Delay(1000);
        using (var process = System.Diagnostics.Process.GetProcessById(first.ProcessId)) process.Kill();
        await Task.Delay(1000);
        lines.Add(await ConnectAsync("the first killed"));
        return [.. lines];

        async Task<string> ConnectAsync(string what)
        {
            List<TcpClient> open = [];
            Dictionary<string, int> went = new() { ["first"] = 0, ["second"] = 0, ["neither"] = 0 };
            List<double> took = [];
            for (var connection = 0; connection < 24; connection++)
            {
                var (before, start) = (Both(), DateTimeOffset.UtcNow);
                var client = new TcpClient();
                open.Add(client);
                await client.ConnectAsync("localhost", company.FleetPort);
                var to = "neither";
                while (to == "neither" && DateTimeOffset.UtcNow - start < TimeSpan.FromSeconds(5))
                {
                    await Task.Delay(20);
                    var now = Both();
                    to = now.First.Except(before.First).Any() ? "first" : now.Second.Except(before.Second).Any() ? "second" : "neither";
                }

                went[to]++;
                took.Add((DateTimeOffset.UtcNow - start).TotalSeconds);
            }

            foreach (var client in open) client.Dispose();
            return $"5 | Aspire's proxy | {what} | 1 | of 24 new connections {went["first"]} went to the first copy, {went["second"]} to the second and {went["neither"]} to neither; {took.Max():0.00} s at most until it had made its own";
        }

        (HashSet<int> First, HashSet<int> Second) Both() => (Company.ConnectionsAt(first), Company.ConnectionsAt(second));
    }
}
