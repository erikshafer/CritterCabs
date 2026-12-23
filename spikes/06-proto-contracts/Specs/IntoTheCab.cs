using System.Diagnostics;
using Bobcat;
using Bobcat.TUnit;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Net.Client;
using JasperFx.Core;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Spike06.Specs;

// Measures 2 to 4. A call into the cab over a real connection, by a client of the .proto file with nothing of Wolverine's in it
[BobcatFeature("A call into the cab"), BobcatScenario]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class IntoTheCab(Connected pair) : PairSpec(pair)
{
    private const string HandOver = "Hand over", Send = "Send";

    // Measure 2, spike 1's measures 2 to 5
    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public async Task the_reply_does_not_wait_for_the_cab(string shape, int repeat)
    {
        await StartShiftAsync();

        // The first call also warms up, so the second is the one to compare
        var lines = new List<string>();
        for (var no = 1; no <= 2; no++)
        {
            var (start, replied, seen) = (0L, 0L, "");
            await WhenTracked($"call {no} is made", async () =>
            {
                start = Stopwatch.GetTimestamp();
                seen = await CallAsync(shape, Request(no, 500));
                replied = Stopwatch.GetTimestamp();
            });
            var run = Runs.Single(x => x.Move.No == no);
            lines.Add($"call {no}: reply at {Ms(start, replied)} ms; handler entered at {Ms(start, run.Entered)} ms, left at {Ms(start, run.Left)} ms; caller saw {seen}");
        }

        Line("2.2", shape, repeat.ToString(), $"{string.Join("; ", lines)}; {await StreamAsync(2)}");
    }

    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public async Task a_call_waits_for_the_message_before_it(string shape, int repeat)
    {
        await StartShiftAsync();
        var seen = "";
        await WhenTracked("a call is made during a message of 2 seconds", async bus =>
        {
            await bus.SendAsync(new Move(Cab, 1, 2000, false, DateTimeOffset.UtcNow));
            await WithinAsync(5.Seconds(), () => Task.FromResult(Runs.Length > 0));
            seen = await CallAsync(shape, Request(2, 100));
        });

        var (first, second) = (Runs.First(x => x.Move.No == 1), Runs.First(x => x.Move.No == 2));
        Line("2.3", shape, repeat.ToString(), $"call's message entered {(second.Entered < first.Left ? "before" : "after")} the first left ({Ms(first.Entered, second.Entered)} ms after the first entered); "
            + $"runs of the first {Runs.Count(x => x.Move.No == 1)}, of the call's {Runs.Count(x => x.Move.No == 2)}; caller saw {seen}; {await StreamAsync(2)}");
    }

    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public async Task twenty_calls_one_after_another(string shape, int repeat)
    {
        await StartShiftAsync();
        var seen = new List<string>();
        await WhenTracked("20 calls are made, one after another", async () =>
        {
            for (var no = 1; no <= 20; no++) seen.Add(await CallAsync(shape, Request(no, 10)));
        });

        Line("2.4", shape, repeat.ToString(), $"{RunsLine()}, {Order()}; callers saw {Tally(seen)}; {await StreamAsync(20)}");
    }

    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public async Task twenty_calls_at_once(string shape, int repeat)
    {
        await StartShiftAsync();
        string[] seen = [];
        await WhenTracked("20 calls are made at once",
            async () => seen = await Task.WhenAll(Enumerable.Range(1, 20).Select(no => CallAsync(shape, Request(no, 50)))));

        Line("2.5", shape, repeat.ToString(), $"{RunsLine()}; callers saw {Tally(seen)}; {await StreamAsync(20)}");
    }

    // Measure 3, spike 1's measures 6 and 7
    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public async Task the_cabs_handler_throws(string shape, int repeat)
    {
        await StartShiftAsync();
        var request = Request(1, 0);
        request.Throw = true;
        await FailsAsync("3.6", shape, repeat, "the cab's handler throws", request);
    }

    [Test, Arguments(HandOver, 1), Arguments(HandOver, 2), Arguments(HandOver, 3), Arguments(Send, 1), Arguments(Send, 2), Arguments(Send, 3)]
    public Task there_is_no_such_cab(string shape, int repeat) => FailsAsync("3.7", shape, repeat, "no such cab", Request(1, 0));

    // What a .proto file lets through, and the two places to refuse it
    [Test]
    [Arguments(HandOver, "", 1), Arguments(HandOver, "", 2), Arguments(HandOver, "", 3)]
    [Arguments(HandOver, "checked in the handler", 1), Arguments(HandOver, "checked in the handler", 2), Arguments(HandOver, "checked in the handler", 3)]
    [Arguments(HandOver, "a Validate method on the proto stub", 1), Arguments(HandOver, "a Validate method on the proto stub", 2), Arguments(HandOver, "a Validate method on the proto stub", 3)]
    [Arguments(Send, "", 1), Arguments(Send, "", 2), Arguments(Send, "", 3)]
    [Arguments(Send, "checked in the service class", 1), Arguments(Send, "checked in the service class", 2), Arguments(Send, "checked in the service class", 3)]
    [Arguments(Send, "a Validate method on the service class", 1), Arguments(Send, "a Validate method on the service class", 2), Arguments(Send, "a Validate method on the service class", 3)]
    public async Task a_request_is_bad(string shape, string refusal, int repeat)
    {
        await StartShiftAsync();
        Pair.Caller.Services.GetRequiredService<MoveSettings>().Checks = refusal.StartsWith("checked");
        var validated = refusal.Contains("Validate");
        var name = refusal == "" ? shape : $"{shape}, {refusal}";

        await FailsAsync("3", name, repeat, "an id that is not a GUID", Request(1, 0, "cab 54"), validated);
        await FailsAsync("3", name, repeat, "an empty id", Request(2, 0, ""), validated);
        var untimed = Request(3, 0);
        untimed.SentAt = null;
        await FailsAsync("3", name, repeat, "no sent time", untimed, validated);

        // Text that is a GUID, though no cab has it. No check here refuses it
        await FailsAsync("3", name, repeat, "an id of zeros", Request(4, 0, Guid.Empty.ToString()), validated);
    }

    private int _deadLettersBefore;

    private async Task FailsAsync(string measure, string shape, int repeat, string failure, MoveCab request, bool validated = false)
    {
        DeadLettersFailTheAct = false;
        var seen = "";
        await WhenTracked($"a call is made with {failure}", async () => seen = await CallAsync(shape, request, validated));

        // A little longer than it has to be, so that a late one is seen
        await Task.Delay(300);
        var letters = await DeadLettersAsync();
        var added = letters.Skip(_deadLettersBefore).ToArray();
        _deadLettersBefore = letters.Length;
        var runs = Runs.Count(x => x.Move.No == request.No);
        var events = (await StreamAsync(Pair.Caller, Cab)).OfType<Moved>().Count(x => x.No == request.No);
        Line(measure, $"{shape}, {failure}", repeat.ToString(), $"caller saw {seen.Replace(Cab.ToString(), "C")}; runs {runs}; dead letters {added.Length}{(added.Length > 0 ? $" ({Join(added.Distinct())})" : "")}; events {events}");
    }

    // Measure 4. What becomes of the values
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task the_values_arrive(int repeat)
    {
        await StartShiftAsync();
        var now = DateTimeOffset.Now;
        (string What, string Id, Timestamp SentAt, DateTimeOffset? Sent)[] calls =
        [
            ("the sender's clock, with its offset", Cab.ToString(), Timestamp.FromDateTimeOffset(now), now),
            ("the last tick of a second, at +05:30", Cab.ToString(), Timestamp.FromDateTimeOffset(Tick), Tick),
            ("123456789 nanoseconds, which .NET's clock cannot say", Cab.ToString(), new Timestamp { Seconds = 1_800_000_000, Nanos = 123_456_789 }, null),
            ("the id in capitals and without dashes", Cab.ToString("N").ToUpperInvariant(), Timestamp.FromDateTimeOffset(now), now)
        ];

        for (var no = 1; no <= calls.Length; no++)
        {
            var (what, id, sentAt, sent) = calls[no - 1];
            await WhenTracked($"a call is made with {what}", () => CallAsync(HandOver, new MoveCab { CabId = id, No = no, SentAt = sentAt }));
            var atTheCab = Runs.Single(x => x.Move.No == no).Move;
            var saved = (await StreamAsync(Pair.Caller, Cab)).OfType<Moved>().Single(x => x.No == no).SentAt;
            Line("4", $"Hand over, {what}", repeat.ToString(), $"id sent as {(id == Cab.ToString() ? "C" : "C in another spelling")}, at the cab {(atTheCab.CabId == Cab ? "the same GUID" : "another GUID")}; "
                + (sent is { } s
                    ? $"sent {s:O}, at the cab {atTheCab.SentAt:O}, in the event {saved:O}: {(saved.UtcTicks == s.UtcTicks ? "the same tick" : $"{saved.UtcTicks - s.UtcTicks} ticks off")}, offset {(saved.Offset == s.Offset ? "kept" : $"{s.Offset} became {saved.Offset}")}"
                    : $"sent {sentAt}, at the cab {atTheCab.SentAt:O}, in the event {saved:O}: {sentAt.Nanos - Timestamp.FromDateTimeOffset(saved).Nanos} nanoseconds lost"));
        }
    }

    private static readonly DateTimeOffset Tick = new DateTimeOffset(2026, 12, 31, 23, 59, 59, TimeSpan.FromMinutes(330)).AddTicks(9_999_999);

    private Run[] Runs => Trace.Of(Cab);

    private Task StartShiftAsync() => GivenEvents<Cab>(Cab, new ShiftStarted(Cab, "Ann"));

    private MoveCab Request(int no, int takeMs, string? id = null) =>
        new() { CabId = id ?? Cab.ToString(), No = no, TakeMs = takeMs, SentAt = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow) };

    private GrpcChannel? _channel;

    private async Task<string> CallAsync(string shape, MoveCab request, bool validated = false)
    {
        var channel = _channel ??= GrpcChannel.ForAddress(Pair.CallerAddress);
        try
        {
            var reply = await ((shape.StartsWith(HandOver), validated) switch
            {
                (true, false) => new HandOverCalls.HandOverCallsClient(channel).HandOverAsync(request),
                (true, true) => new HandOverValidatedCalls.HandOverValidatedCallsClient(channel).HandOverAsync(request),
                (false, false) => new SendCalls.SendCallsClient(channel).SendAsync(request),
                (false, true) => new SendValidatedCalls.SendValidatedCallsClient(channel).SendAsync(request)
            });
            return $"a reply with no {reply.No} from '{reply.From}'";
        }
        catch (RpcException e)
        {
            return $"{e.StatusCode} ({e.Status.Detail.ReplaceLineEndings(" ")})";
        }
    }

    [After(Test)]
    public void CloseTheChannel() => _channel?.Dispose();

    private string RunsLine()
    {
        var runs = Runs.OrderBy(x => x.Entered).ToArray();
        var overlapping = runs.Where((x, i) => runs.Where((y, j) => j != i && y.Entered < x.Left && x.Entered < y.Left).Any()).Count();
        return $"runs {runs.Length}, of them retries {runs.Length - runs.DistinctBy(x => x.Move.No).Count()}, overlapping {overlapping}, placed on the slot {runs.Count(x => x.ActorId != null)}";
    }

    private string Order()
    {
        var order = Runs.OrderBy(x => x.Entered).Select(x => x.Move.No).Distinct().ToArray();
        return order.SequenceEqual(order.Order()) ? "handled in order" : "handled out of order: " + string.Join(" ", order);
    }

    // Waits a little longer than it has to, so that a late or second event is seen
    private async Task<string> StreamAsync(int expected)
    {
        await Task.Delay(700);
        var order = (await StreamAsync(Pair.Caller, Cab)).OfType<Moved>().Select(x => x.No).ToArray();
        return $"events {order.Length} of {expected}, twice {order.GroupBy(x => x).Count(x => x.Count() > 1)}{(order.Length is > 1 and < 20 ? ", saved in the order " + string.Join(" ", order) : "")}";
    }

    // The database is this pair's own, so every dead letter in it is this spec's
    private async Task<string[]> DeadLettersAsync()
    {
        await using var connection = new NpgsqlConnection(Pair.Connection);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("select exception_type from caller.wolverine_dead_letters order by sent_at", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var letters = new List<string>();
        while (await reader.ReadAsync()) letters.Add(reader.GetString(0));
        return [.. letters];
    }

    private static long Ms(long from, long to) => (long)Stopwatch.GetElapsedTime(from, to).TotalMilliseconds;

    private static string Tally(IEnumerable<string> seen) =>
        string.Join(", ", seen.Select(x => x.Contains(" no ") ? "a reply" : x).GroupBy(x => x).Select(x => $"{x.Count()} x {x.Key}"));
}
