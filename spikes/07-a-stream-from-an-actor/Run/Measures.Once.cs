namespace Spike07.Run;

// The measures that need one run
public partial class Measures
{
    // Measure 1: a request that ends in the cab's own message
    private async Task<string[]> AskTheCabAsync(string what, string rule)
    {
        await using var stage = await StageAsync(1, "bell", settings: ("RULE", rule));
        List<string> lines = [];
        foreach (var (cab, where) in new[] { (stage.CabsOn(stage.A)[0], "the cab in the same copy"), (stage.CabsOn(stage.B)[0], "the cab in the other copy") })
        foreach (var busy in new[] { false, true })
        {
            if (busy)
            {
                stage.A.Tell($"busy 4000 {cab}");
                await Task.Delay(1000);
            }

            var (a, b, events) = ((await stage.A.StatsAsync()).CabAsked, (await stage.B.StatsAsync()).CabAsked, await stage.EventsOf(cab));
            var letters = await stage.CountAsync("select count(*) from fleet.wolverine_dead_letters");
            var from = DateTimeOffset.UtcNow;
            var saw = await CallAsync(stage.A.Port, "cab", cab);
            var took = DateTimeOffset.UtcNow - from;
            await Task.Delay(1000);
            var (ranA, ranB) = ((await stage.A.StatsAsync()).CabAsked - a, (await stage.B.StatsAsync()).CabAsked - b);
            var saved = await stage.EventsOf(cab) - events;
            lines.Add(Title(1, "the cab asked", what, $"{where}, {(busy ? "busy for 3 s more" : "idle")}", 1) +
                      $"the terminal saw: {saw}, after {took.TotalSeconds:0.00} s; the cab's handler ran {ranA} times in the terminal's copy and {ranB} in the other; " +
                      $"{saved} events saved, {await stage.CountAsync("select count(*) from fleet.wolverine_dead_letters") - letters} dead letters");
            if (busy) await Task.Delay(4000);
        }

        return [.. lines];
    }

    // Measure 7: a terminal that was away for longer than an offer holds, and a new one without a cursor
    private async Task<string[]> AwayAsync(string shape)
    {
        await using var stage = await StageAsync(7, shape);
        var cab = stage.CabsOn(stage.A)[0];
        List<string> lines = [];
        void Say(string what, string text) => lines.Add(Title(7, shape, what, "-", 1) + text);

        var before = stage.Open("before", shape, cab, stage.A);
        await StreamsOpenAsync(stage.A, 1);
        stage.A.Tell($"offer 1 {cab}");
        await Task.Delay(2000);
        stage.A.Tell($"withdraw 1 {cab}");
        await Task.Delay(2000);
        Say("1: offer 1 came, and was withdrawn after 2 s", $"the terminal got {Got(before)}, and shows {Shows(before)}. True is: nothing");

        await before.CloseAsync();
        var away = DateTimeOffset.UtcNow;
        await Task.Delay(1000);
        stage.A.Tell($"offer 2 {cab}");
        await Task.Delay(away.AddSeconds(34) - DateTimeOffset.UtcNow);
        var returned = stage.Open("returned early", shape, cab, stage.A, after: before.Cursor);
        await Task.Delay(1500);
        Say("2: away for 34 s. Offer 2 came and ran out", $"the terminal got {Got(returned)}, and shows {Shows(returned)}. True is: nothing");
        await returned.DisposeAsync();

        stage.A.Tell($"offer 3 {cab}");
        await Task.Delay(away.AddSeconds(40) - DateTimeOffset.UtcNow);
        var back = stage.Open("back", shape, cab, stage.A, after: before.Cursor);
        var fresh = stage.Open("new", shape, cab, stage.B);
        await Task.Delay(1500);
        Say("3: away for 40 s. Offer 2 ran out, offer 3 is open", $"the terminal got {Got(back)}, and shows {Shows(back)}. True is: offer 3");
        Say("4: a new terminal, which has no cursor", $"it got {Got(fresh)}, and shows {Shows(fresh)}. True is: offer 3");

        await Task.Delay(32_000);
        var open = (await stage.OffersOf(cab)).Single(x => x.No == 3).HoldsUntil;
        Say("5: offer 3 ran out while it was open", $"the terminal got {Got(back)}, and shows {Shows(back)}. True is: nothing" +
                                                   (shape == "screen" ? $". It heard {(back.Screens.Last().At - open).TotalMilliseconds:0} ms after the time was over" : ""));
        await CloseAsync([before, back, fresh]);
        return [.. lines];

        string Got(Terminal x) => shape == "screen"
            ? $"{Many(x.Screens.Length, "screen")} ({string.Join(", ", x.Screens.Select(y => y.Offer == 0 ? "nothing" : $"offer {y.Offer}"))})"
            : $"{Many(x.Arrivals.Length, "offer")} ({string.Join(", ", x.Arrivals.Select(y => $"{y.Offer.No}{(y.Offer.HoldsUntil.ToDateTimeOffset() < y.At ? ", already over" : "")}"))})";

        // A terminal of Bell knows only the offers, so it shows the last one it got. Its time is the terminal's own to judge
        string Shows(Terminal x)
        {
            if (shape == "screen") return x.Screens.LastOrDefault() is { Offer: > 0 } screen ? $"offer {screen.Offer}" : "nothing";
            if (x.Arrivals.LastOrDefault() is not { } last) return "nothing";
            return last.Offer.HoldsUntil.ToDateTimeOffset() < DateTimeOffset.UtcNow ? $"offer {last.Offer.No}, unless it looks at the offer's time itself" : $"offer {last.Offer.No}";
        }
    }

    // Measure 8: one terminal for each cab, half of them at each copy
    private async Task<string[]> CostAsync(string shape, string signal, int count)
    {
        // By itself, a pool keeps a connection that nobody uses for 5 minutes, so the count would be that of the cabs' busy start.
        // Here it keeps one for 5 seconds
        await using var stage = await StageAsync(8, shape, count, pool: ";Connection Idle Lifetime=5;Connection Pruning Interval=1", settings: ("SIGNAL", signal));
        var name = signal == "marten" ? "bell, Marten's signal" : shape;
        var cabs = stage.Cabs.SelectMany(x => x).Take(count).ToArray();
        List<string> lines = [];
        void Say(string what, string text) => lines.Add(Title(8, name, $"{count} terminals", what, 1) + text);

        // One stream at each copy first, so that what every stream shares is there already
        foreach (var copy in new[] { stage.A, stage.B })
        {
            await using var first = stage.Open("first", shape, cabs[0], copy);
            await StreamsOpenAsync(copy, 1);
            await Task.Delay(1000);
        }

        await StreamsOpenAsync(stage.A, 0);
        await StreamsOpenAsync(stage.B, 0);
        await Task.Delay(12_000);
        Stats[] none = [await stage.A.StatsAsync(true), await stage.B.StatsAsync(true)];
        var without = await stage.ConnectionsAsync();

        // Over one second, so that those that look once a second don't all look at the same instant
        var terminals = await Task.WhenAll(cabs.Select(async (cab, i) =>
        {
            await Task.Delay(i * 1000 / count);
            return stage.Open($"{i}", shape, cab, i % 2 == 0 ? stage.A : stage.B);
        }));
        await StreamsOpenAsync(stage.A, count / 2);
        await StreamsOpenAsync(stage.B, count / 2);
        await Task.Delay(5000);
        Stats[] all = [await stage.A.StatsAsync(true), await stage.B.StatsAsync(true)];

        // Twice the bell's 5 seconds, so that each of its streams is counted as often as the next
        Say("1: nothing new to send", $"{await ReadsAsync(10):0} reads a second; connections to PostgreSQL {await stage.ConnectionsAsync()}, and {without} without a stream; " +
                                      $"{(all.Sum(x => x.Heap) - none.Sum(x => x.Heap)) / 1024.0 / count:0} KB of heap for each open stream with its connection");
        await BurstAsync(1); // The first is slow, since much is done for the first time
        Say("2: an offer to every cab at once", await BurstAsync(2));

        stage.A.Tell($"positions {string.Join(' ', cabs)}");
        await Task.Delay(3000);
        var positions = await stage.CountAsync("select count(*) from fleet.mt_events where type = 'position_sent'");
        var reads = await ReadsAsync(10);
        positions = await stage.CountAsync("select count(*) from fleet.mt_events where type = 'position_sent'") - positions;
        Say("3: every cab sends its position each second", $"{reads:0} reads a second, for {positions / 10.0:0} positions a second; connections to PostgreSQL {await stage.ConnectionsAsync()}");
        Say("4: the same, and an offer to every cab at once", await BurstAsync(3));
        await stage.A.AskAsync("halt");
        await CloseAsync(terminals);
        return [.. lines];

        async Task<double> ReadsAsync(int seconds)
        {
            var from = DateTimeOffset.UtcNow;
            var before = (await stage.A.StatsAsync()).Reads + (await stage.B.StatsAsync()).Reads;
            await Task.Delay(seconds * 1000);
            return ((await stage.A.StatsAsync()).Reads + (await stage.B.StatsAsync()).Reads - before) / (DateTimeOffset.UtcNow - from).TotalSeconds;
        }

        async Task<string> BurstAsync(int no)
        {
            stage.A.Tell($"offer {no} {string.Join(' ', cabs)}");
            try
            {
                await UntilAsync(() => Task.FromResult(terminals.All(x => x.Arrivals.Any(y => y.Offer.No == no))), "every terminal has its offer", 15);
            }
            catch (TimeoutException)
            {
                // Said below
            }

            var got = terminals.SelectMany(x => x.Arrivals).Where(x => x.Offer.No == no).ToArray();
            var sent = got.Min(x => x.Offer.SentAt.ToDateTimeOffset());
            var late = got.Select(x => (x.At - x.Offer.RecordedAt.ToDateTimeOffset()).TotalMilliseconds).Order().ToArray();
            return $"{got.Length} of {count} arrived, the first {Received.Ms((got.Min(x => x.At) - sent).TotalMilliseconds)} and the last {Received.Ms((got.Max(x => x.At) - sent).TotalMilliseconds)} after they were sent; " +
                   $"the last was recorded {Received.Ms((got.Max(x => x.Offer.RecordedAt.ToDateTimeOffset()) - sent).TotalMilliseconds)} after; late {Received.Ms(late[0])} to {Received.Ms(late[^1])}, median {Received.Ms(Received.Median(late))}";
        }
    }

    // Measure 9: what a copy logs, and when a trace comes out
    private async Task<string[]> LogsAsync()
    {
        await using var stage = await StageAsync(9, "bell", settings: ("TELLS", "yes"));
        var cab = stage.CabsOn(stage.A)[0];
        List<string> lines = [];
        foreach (var way in new[] { "the terminal closes its stream", "the terminal's connection breaks" })
        {
            await using var relay = new Relay(stage.A.Port);
            var name = way.Split(' ')[^1];
            await using var terminal = new Terminal(name, "bell", cab, [("A", relay.Port)], false, 0);
            await UntilAsync(() => Task.FromResult(stage.A.Times("OPENED", name).Length == 1), "the stream is open");
            var open = stage.A.Times("OPENED", name)[0];
            stage.A.Tell($"offer {lines.Count + 1} {cab}");
            await Task.Delay(6000);
            var spans = stage.A.News.Count(x => x.What.StartsWith("SPAN") && x.At > open);
            var logged = stage.A.Log.Count;
            var close = DateTimeOffset.UtcNow;
            if (way.EndsWith("stream")) await terminal.CloseAsync();
            else
            {
                await Task.WhenAll(relay.DisposeAsync().AsTask());
            }

            await Task.Delay(1500);
            var closed = stage.A.Times("CLOSED", name).Select(x => (DateTimeOffset?)x).FirstOrDefault();
            lines.Add(Title(9, "bell", way, "traces", 1) + $"{spans} spans of the stream came out in the 6 s it was open, and then: " +
                      string.Join(", ", stage.A.News.Where(x => x.What.StartsWith("SPAN") && x.At > close.AddMilliseconds(-50)).Select(x => x.What.Split(' ') is var y ? $"{y[1]} at {At(x.At, close)}, {y[2]} s long, status {y[3]}" : "")) +
                      $". The stream was closed in Fleet at {At(closed, close)}");
            var log = stage.A.Log.Skip(logged).ToArray();
            lines.Add(Title(9, "bell", way, "logs", 1) + $"{log.Length} lines: " + string.Join(" // ", log.Select(Short)));
        }

        return [.. lines];

        // The time and the stack trace are left out
        static string Short(string line)
        {
            var trace = line.IndexOf("   at ", StringComparison.Ordinal);
            var text = trace > 0 ? $"{line[13..trace].Trim()} [and a stack trace of {line.Split("   at ").Length - 1} calls]" : line[13..];
            return text.Length > 420 ? text[..420] + "…" : text;
        }
    }
}
