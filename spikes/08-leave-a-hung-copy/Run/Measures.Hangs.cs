namespace Spike08.Run;

// Measures 1 and 2: ten calls a second, while something is wrong with a copy, or with neither
public partial class Measures
{
    private static readonly string[] Hangs = ["still", "stuck", "starved"];

    // What happens 3 seconds after the calls began, and how long it lasts. The second word is for the copy that has the connection
    private record Case(string Name, double Seconds, Action<Child, Child> Begin, Action<Child, Child> End);

    private void AddHangs()
    {
        for (var repeat = 1; repeat <= (repeats ?? 3); repeat++)
        foreach (var way in Ways.All)
        foreach (var hang in Hangs)
        {
            var no = repeat;
            var what = new Case(hang, 20, (held, _) => held.Hang(hang), (held, _) => held.GoOn());
            Add(1, way, $"{hang}, {(Ways.KnowsBoth(way) ? "both addresses" : "new ones at random")}", no, 32, () => CallAsync(way, what, 0));
            if (!Ways.KnowsBoth(way) && way != Ways.Front)
                Add(1, way, $"{hang}, first three to the hung copy", no, 32, () => CallAsync(way, what, 3));

            // The trial's 25 seconds ended some of today's calls with another error
            if (way == Ways.Today && hang != "starved") Add(1, way, $"{hang} for 25 s, new ones at random", no, 37, () => CallAsync(way, what with { Seconds = 25 }, 0));
        }
    }

    private void AddNothingHangs()
    {
        Case[] cases =
        [
            new("nothing wrong", 20, (_, _) => { }, (_, _) => { }),
            new("both slow, 1.5 s for 15 s", 15, (held, other) => { held.Tell("slow 1500"); other.Tell("slow 1500"); }, (held, other) => { held.Tell("slow 0"); other.Tell("slow 0"); }),
            new("one still for 1.5 s", 1.5, (held, _) => held.Hang("still"), (held, _) => held.GoOn()),
            new("one killed", 20, (held, _) => held.Kill(), (_, _) => { }),
            new("one stopped cleanly", 20, (held, _) => held.Tell("stop"), (_, _) => { })
        ];
        foreach (var way in Ways.All)
        {
            foreach (var what in cases) Add(2, way, what.Name, 1, (int)what.Seconds + 12, () => CallAsync(way, what, 0));
            Add(2, way, "their database away for 3 s, then busy", 1, 32, () => WithDatabaseAsync(way, true));
            Add(2, way, "their database away for 3 s, then busy, and it takes nothing back", 1, 32, () => WithDatabaseAsync(way, false));
        }
    }

    // Both copies wait for one database that does one thing at a time, and has a line of 30 calls to work off
    private static async Task<string> WithDatabaseAsync(string way, bool takesBack)
    {
        await using var database = new Database(takesBack);
        return await CallAsync(way, new Case("", 20, (_, _) => database.Away(TimeSpan.FromSeconds(3)), (_, _) => { }), 0, database.Port) + $"; the database worked for {Many(database.Worked, "call")}";
    }

    private static async Task<string> CallAsync(string way, Case what, int toTheHung, int database = 0)
    {
        await using var a = await Child.StartAsync("A");
        await using var b = await Child.StartAsync("B");
        await using var relay = new Relay([a, b], asks: way == Ways.Front);
        using var channel = Ways.Channel(way, relay.Port, [a.Port, b.Port]);
        var fleet = new FleetCalls.FleetCallsClient(channel);

        if (database > 0)
            foreach (var copy in new[] { a, b }) copy.Tell($"database {database}");

        // Both copies have answered once before anything is measured, or the first answers would be slow
        foreach (var copy in new[] { a, b }) await WarmAsync(copy);
        var held = (await Traffic.OnceAsync(fleet, 1)).Copy == "B" ? b : a;
        var other = held == a ? b : a;

        var traffic = Traffic.RunAsync(fleet, 3 + what.Seconds + 7, 10);
        await Task.Delay(2950); // Between two calls
        if (toTheHung > 0) relay.Next(held, toTheHung);
        var from = DateTimeOffset.UtcNow;
        what.Begin(held, other);
        await Task.Delay(TimeSpan.FromSeconds(what.Seconds));
        var until = DateTimeOffset.UtcNow;
        what.End(held, other);

        var calls = await traffic;
        await Task.Delay(1000); // For what still runs in a copy
        return Line(calls, from, until, held, other, Connections.To(Ways.KnowsBoth(way) ? [a.Port, b.Port] : [relay.Port]));
    }

    private static async Task WarmAsync(Child copy)
    {
        using var channel = Grpc.Net.Client.GrpcChannel.ForAddress($"http://127.0.0.1:{copy.Port}", new() { HttpHandler = new HttpClientHandler(), DisposeHttpClient = true });
        await new FleetCalls.FleetCallsClient(channel).AskAsync(new Question());
    }

    private static string Line(Call[] calls, DateTimeOffset from, DateTimeOffset until, Child held, Child other, DateTimeOffset[] connections)
    {
        var meanwhile = calls.Where(x => x.At >= from && x.At < until).ToArray();
        var lost = meanwhile.Where(x => x.Error != null).ToArray();
        var outside = calls.Except(meanwhile).Count(x => x.Error != null);
        var answered = meanwhile.Where(x => x.Error == null).Select(x => x.Took.TotalSeconds).ToArray();

        var made = calls.ToDictionary(x => x.Number, x => x.At);
        var (here, there) = (held.Ran.Where(x => made.ContainsKey(x.Number)).ToArray(), other.Ran.Where(x => made.ContainsKey(x.Number)).ToArray());
        var late = here.Where(x => x.At >= until && made[x.Number] < until).ToArray();
        var times = here.Concat(there).CountBy(x => x.Number).ToDictionary();

        var line = $"{lost.Length} of {meanwhile.Length} got no answer";
        if (lost.Length > 0) line += $" ({string.Join(", ", lost.CountBy(x => x.Error!).OrderByDescending(x => x.Value).Select(x => $"{x.Value} {x.Key}"))}), the last made at +{(lost.Max(x => x.At) - from).TotalSeconds:0.0} s";
        line += $"; before and after, {outside} of {calls.Length - meanwhile.Length}";
        line += answered.Length > 0 ? $"; slowest answer {answered.Max():0.00} s, {answered.Count(x => x > 0.5)} over 0.5 s" : "; no answer at all";
        line += $"; {Many(connections.Count(x => x >= from), "new connection")}";

        // Whether the caller still waited is what the caller says. The copy hears of it later, or never
        var ended = calls.ToDictionary(x => x.Number, x => x.At + x.Took);
        var vain = late.Where(x => ended[x.Number] < x.At).ToArray();
        line += $"; once it went on, the copy ran {Many(late.Length, "old call")}, {vain.Length} that nobody waited for any more, which it knew of {vain.Count(x => x.CallerIsGone)}";
        line += $"; {here.Select(x => x.Number).Intersect(there.Select(x => x.Number)).Count()} ran in both copies";
        return line + $"; run once {times.Count(x => x.Value == 1)}, twice {times.Count(x => x.Value == 2)}, more often {times.Count(x => x.Value > 2)}, never {calls.Count(x => !times.ContainsKey(x.Number))}";
    }
}
