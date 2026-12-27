using Grpc.Core;
using Grpc.Net.Client;
using Npgsql;

namespace Spike07.Run;

public partial class Measures
{
    private const int WatchedFor = 75;

    // Measure 4: eight terminals of one cab, each behind relays of its own
    private async Task<string[]> SilentAsync(int repeat, bool fleetPings)
    {
        await using var stage = await StageAsync(4, "bell", settings: ("PINGS", fleetPings ? "yes" : "no"));
        var cab = stage.CabsOn(stage.A)[0];
        var cases = new[] { "silent for 10 s", "silent for 40 s", "silent for good", "the connection dead, a new one works" }
            .SelectMany(way => new[] { true, false }.Select(pings => (Way: way, Pings: pings))).Select((x, i) =>
            {
                Relay[] relays = [new(stage.A.Port), new(stage.B.Port)];
                return (x.Way, x.Pings, Relays: relays, Terminal: new Terminal($"{i}", "bell", cab, [("A", relays[0].Port), ("B", relays[1].Port)], x.Pings, 0));
            }).ToArray();
        await StreamsOpenAsync(stage.A, cases.Length);
        stage.B.Tell($"send 200 {cab}");
        await Task.Delay(5000);

        var start = DateTimeOffset.UtcNow;
        foreach (var x in cases)
            foreach (var relay in x.Relays)
            {
                if (x.Way.StartsWith("silent")) relay.GoSilent();
                else relay.ForgetConnections();
            }

        foreach (var (seconds, way) in new[] { (10, "silent for 10 s"), (40, "silent for 40 s") })
        {
            await Task.Delay(start.AddSeconds(seconds) - DateTimeOffset.UtcNow);
            foreach (var relay in cases.Where(x => x.Way == way).SelectMany(x => x.Relays)) relay.SpeakAgain();
        }

        await Task.Delay(start.AddSeconds(WatchedFor) - DateTimeOffset.UtcNow);
        await stage.B.AskAsync("halt");
        await Task.Delay(6000);

        var recorded = await stage.OffersOf(cab);
        List<string> lines = [];
        foreach (var x in cases)
        {
            var arrivals = x.Terminal.Arrivals;
            var after = arrivals.Where(y => y.At > start.AddMilliseconds(300)).ToArray();
            var late = after.LastOrDefault(y => y.At - y.Offer.RecordedAt.ToDateTimeOffset() > TimeSpan.FromSeconds(1));
            var noticed = x.Terminal.Tries.FirstOrDefault(y => y.Until > start);
            var received = new Received(arrivals, recorded, start);
            var closed = stage.A.Times("CLOSED", x.Terminal.Name).Select(y => (DateTimeOffset?)y).FirstOrDefault();
            var tries = x.Terminal.Tries.Length - 1;
            lines.Add(Title(4, "bell", $"{x.Way}", (x.Pings, fleetPings) switch { (true, true) => "both ping", (true, false) => "the terminal pings", (false, true) => "Fleet pings", _ => "neither pings" }, repeat) +
                      $"the terminal noticed {(noticed == null ? "nothing" : $"at {At(noticed.Until, start)} ({noticed.How})")}, opened {tries} more, " +
                      (after.Length == 0 ? "never caught up" : $"had caught up at {At(late?.At, start)} at {late?.Offer.SentBy}") +
                      $"; recorded {received.Recorded}, lost {received.Lost.Length}, twice {received.Twice}, {(received.InOrder ? "in order" : "NOT in order")}; " +
                      $"A {(closed == null ? $"still kept its first stream after {WatchedFor + 6} s" : $"kept its first stream until {At(closed, start)}")}");
        }

        await CloseAsync(cases.Select(x => x.Terminal));
        foreach (var relay in cases.SelectMany(x => x.Relays)) await relay.DisposeAsync();
        return [.. lines];
    }

    // Measure 5: a stream that fails before its first offer. It stops a PostgreSQL of its own
    private async Task<string[]> FailsFirstAsync(int repeat)
    {
        await using var own = await Postgres.StartAsync();
        var rules = new[] { ("fleet", "Fleet's rule"), ("none", "no rule") };
        var stages = await Task.WhenAll(rules.Select(x => StageAsync(5, "bell", on: own, settings: ("RULE", x.Item1))));
        List<string> lines = [];
        try
        {
            foreach (var away in new[] { false, true })
            {
                if (away) await own.StopAsync();
                foreach (var (stage, rule) in stages.Zip(rules, (stage, x) => (stage, x.Item2)))
                foreach (var where in new[] { "before", "inside" })
                foreach (var over in new[] { "gRPC", "StreamAsync alone" })
                {
                    var cab = stage.CabsOn(stage.A)[0];
                    var before = (await stage.A.StatsAsync()).Loads;
                    var from = DateTimeOffset.UtcNow;
                    var saw = over == "gRPC" ? await CallAsync(stage.A.Port, where, cab) : await stage.A.AskAsync($"alone {where} {cab}");
                    var took = DateTimeOffset.UtcNow - from;
                    await Task.Delay(1000); // For a retry that comes later
                    var ran = (await stage.A.StatsAsync()).Loads - before;
                    if (away || repeat == 1)
                        lines.Add(Title(5, $"loads {(where == "before" ? "before it returns its stream" : "inside its stream")}", $"{rule}, {over}", away ? "the database is away" : "the database is there", repeat) +
                                  $"the caller saw: {saw}, after {took.TotalSeconds:0.0} s; the handler ran {(ran == 1 ? "once" : $"{ran} times")}");
                }
            }
        }
        finally
        {
            foreach (var stage in stages) await stage.DisposeAsync();
        }

        return [.. lines];
    }

    private static async Task<string> CallAsync(int port, string where, Guid cab)
    {
        using var channel = GrpcChannel.ForAddress($"http://127.0.0.1:{port}");
        var client = new DriverTerminal.DriverTerminalClient(channel);
        return await SeeAsync(where switch
        {
            "before" => client.LoadBefore(new LoadsBefore { CabId = $"{cab}" }, deadline: DateTime.UtcNow.AddSeconds(30)),
            "inside" => client.LoadInside(new LoadsInside { CabId = $"{cab}" }, deadline: DateTime.UtcNow.AddSeconds(30)),
            _ => client.AskTheCab(new OffersFromTheCab { CabId = $"{cab}" }, deadline: DateTime.UtcNow.AddSeconds(30))
        });
    }

    private static async Task<string> SeeAsync(AsyncServerStreamingCall<Offer> call)
    {
        var got = 0;
        using (call)
        {
            try
            {
                while (await call.ResponseStream.MoveNext(CancellationToken.None)) got++;
                return $"ended well with {Many(got, "offer")}";
            }
            catch (RpcException e)
            {
                return $"{e.StatusCode} after {Many(got, "offer")}";
            }
        }
    }

    // Measure 6: every connection is cut, and later PostgreSQL stops for 10 seconds
    private async Task<string[]> DatabaseAwayAsync(string shape, int repeat)
    {
        await using var own = await Postgres.StartAsync();
        await using var stage = await StageAsync(6, shape, on: own);
        var terminals = Four(stage, shape, stage.A, "one copy", stage.B, "the other");
        await StreamsOpenAsync(stage.A, 2);
        await StreamsOpenAsync(stage.B, 2);
        Guid[] cabs = [terminals[0].Terminal.Cab, terminals[2].Terminal.Cab];
        stage.A.Tell($"send 200 {string.Join(' ', cabs)}");
        await Task.Delay(5000);

        var cut = DateTimeOffset.UtcNow;
        await stage.CountAsync("select count(pg_terminate_backend(pid)) from pg_stat_activity where datname = current_database() and pid <> pg_backend_pid()");
        await Task.Delay(8000);

        var stop = DateTimeOffset.UtcNow;
        await own.StopAsync();
        await Task.Delay(TimeSpan.FromSeconds(10));
        await own.StartAgainAsync();
        var back = DateTimeOffset.UtcNow;
        NpgsqlConnection.ClearAllPools();
        await UntilAsync(async () =>
        {
            foreach (var cab in cabs)
                if (!(await stage.OffersOf(cab)).Any(x => x.RecordedAt > back)) return false;
            return true;
        }, "both cabs have gone on");
        await Task.Delay(10_000);
        await stage.A.AskAsync("halt");
        await Task.Delay(1000);
        await DrainAsync(stage, terminals.Select(x => x.Terminal));

        // What was recorded in the last second before PostgreSQL stopped can come after the stop, so it counts with the stop
        var second = stop.AddSeconds(-1);
        List<string> lines = [];
        foreach (var (what, from, until) in new[] { ("every connection cut", cut, stop), ("PostgreSQL stopped for 10 s", stop, DateTimeOffset.MaxValue) })
        foreach (var (terminal, whose) in terminals)
        {
            var since = what.StartsWith("every") ? DateTimeOffset.MinValue : second;
            var recorded = (await stage.OffersOf(terminal.Cab)).Where(x => x.RecordedAt >= since && x.RecordedAt < (from == cut ? second : until)).ToList();
            var numbers = recorded.Select(x => x.No).ToHashSet();
            var broke = terminal.Tries.Where(x => x.Until >= from && x.Until < until).ToArray();
            lines.Add(Title(6, shape, what, whose, repeat) + new Received([.. terminal.Arrivals.Where(x => numbers.Contains(x.Offer.No))], recorded, from).Text +
                      $"; the cab itself was silent for {Received.Silence([.. recorded.Select(x => x.RecordedAt)], from)}, {Received.OutOfOrder(recorded)} after a later one; " +
                      (broke.Length == 0 ? "the stream held" : $"the stream broke {(broke.Length == 1 ? "once" : $"{broke.Length} times")}, {string.Join(", ", broke.GroupBy(x => x.How).Select(x => $"{x.Count()} {x.Key}"))}, the last at {At(broke[^1].Until, from)}") +
                      (from == stop ? $"; PostgreSQL was back at {At(back, from)}" : ""));
        }

        await CloseAsync(terminals.Select(x => x.Terminal));
        return [.. lines];
    }
}
