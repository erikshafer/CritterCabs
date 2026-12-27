# Spike 7: a gRPC stream from an actor

*Measured on 2026-12-27 (US Central) on Erik's PC, with WolverineFx 7.4.3, Marten 10.7.0, SDK 11.0.101 and `postgres:19.0`. Two copies of a small Fleet, four slots on PostgreSQL queues, Fleet's own timings, twelve databases side by side. Everything ran on one PC, so no time below holds a network.*

## Question

Fleet pushes each new offer to a driver's terminal over an open gRPC stream. Does every offer arrive once and in order, also when the copy of Fleet that holds the cab is killed, and how late does it come?

## Built

- **`Contracts/`**, one `.proto` file with seven server streams. Wolverine generates the service from a proto stub.
- **`Fleet/`**, a small Fleet. The cab is an `EventSourcedActor` on Marten. Each offer's event says its number, which copy recorded it, when it was sent and when it was recorded. A copy takes its commands, `stop` among them, from standard input. Its settings are those that the handoff names from `src/CritterCabs.Fleet`.
- **`Run/`**, which starts the copies as processes, stops or kills them, plays the terminals and prints the lines below. A terminal knows both copies, and opens a new stream at the other one 0.1 seconds after its stream ended or broke. A relay between terminal and Fleet can go silent without closing anything.
- **`repro/`**, four small programs for the drafts below.

The shapes differ in how an open stream learns of a new offer:

| Shape | How |
|---|---|
| Told | The cab cascades a message to a local queue, whose handler passes the offer to the streams open in the same process |
| Look | The stream reads the cab's events after the terminal's cursor once a second. The cursor is the version of the last event the terminal has had, and each new stream starts with it |
| Bell | As Look, but it reads when PostgreSQL's `NOTIFY` names its cab, and every 5 seconds in any case. The cab queues the `NOTIFY` on its Marten session, so it goes out with the event or not at all |
| Screen | Measure 7 only. As Bell, but it sends the screen as it stands: on opening, whenever it changes, and when an offer's time is over |

Run it from the repo root, with Docker running. It takes about 9 minutes:

```sh
dotnet run --project spikes/07-a-stream-from-an-actor/Run
```

`-- only 3 5` runs only those measures, and `at-once 4` sets how many databases run side by side.

## Measured

**In short, measure 2.** Each cell sums up six runs, three with the leader and three with the other copy. "Moved" are the terminals whose own stream ended with the stop.

| | Told | Look | Bell |
|---|---|---|---|
| Lost, over all runs | 3,197 of 10,736 | 0 of 10,728 | 0 of 10,744 |
| Got twice | 0 | 0 | 0 |
| Out of the cab's order | 0, but it does happen | 0 | 0 |
| Late, as the median of a run | 2 to 3 ms | 0.35 to 0.69 s | 4 ms |
| Late, at most: terminals that stayed | 80 ms | 1.0 s | 30 ms |
| Late, at most: terminals that moved | 78 ms | 1.1 s | 123 ms |

- **Told (2)** lost every offer when cab and terminal were at different copies, 456 of 456 with nothing stopped, and no error said so. A kill or a clean stop put such a terminal right, since only one copy was left, but the 25, 26 or 176 offers from before never came. In a clean stop, a terminal at the cab's own copy lost 1 offer in 11 of 12 runs. In one trial it also got offers in another order than the cab's, after a kill. The second run, below, shows more of that. Its line says "in the cab's order" also where nothing came.
- **The cab itself (2)** was silent for 4.9 to 5.8 s after a kill, and 0.2 to 1.2 s after a clean stop. No cab recorded an offer after a later one, so the only gap a terminal had was the cab's.
- **A clean stop (3).** With a stream that takes no notice the copy was gone after 30.1 s, with 24 as with 1. It went on handling its cab until +30.0 s, its slots moved after that, and each stream broke with `Unavailable`. With streams that end by themselves it was gone after 0.1 s, as with no stream at all, and its cab went on at the other copy after 0.2 to 0.9 s. With `HostOptions.ShutdownTimeout` at 5 seconds, streams that take no notice held it for 5.1 s.
- **A silent line (4).**
  - *Silent for 10 s.* In 11 of 12 runs nobody noticed, and everything came when the line was back. In one the terminal's ping gave up at +9.9 s, and it went on at the other copy.
  - *Silent for 40 s.* A terminal that pings noticed after 9.9 to 12.3 s, and one that doesn't noticed nothing. Both had everything as soon as the line was back.
  - *Dead, where a new connection would work.* A terminal that pings had everything after 11.2 to 12.5 s, from the other copy. One that doesn't never noticed, and got none of the 375 or 376 offers of the next 75 s.
  - *Fleet's side.* With pings of its own it dropped a silent terminal's stream after 11.9 to 12.5 s. Without them it still had the stream when the measure ended, after 81 s.
  - The relay takes in what is sent to it while it is silent. On a real dead line TCP itself would give up at some time, later than this measure lasted.
- **A stream that fails first (5).** While the database was away, a handler that loads the cab before it returns its stream gave one that ended well and empty, with Fleet's rule, 6 times in 6. Without the rule the caller got the error, and so it did from a handler that loads inside its stream, with the rule or without. No handler ran a second time. Over gRPC the error was `Internal`, and over `StreamAsync` alone `NpgsqlException`. Each took about 8.5 s on this PC, where it takes that long to find that PostgreSQL is away.
- **The database goes away (6).** Nothing was lost or doubled, 0 of 2,900. Bell's streams held through both. After the cut an offer was at most 0.21 s late. Look's streams held through the cut, and each broke once with `Internal` while PostgreSQL was stopped. That is so on Windows (see the second run, below).
- **After an absence (7).** Bell sent offers that were already over: 1 of 2 to a terminal that was away for 40 s, and 2 of 3 to a new one. It showed a withdrawn offer as open, and said nothing when one ran out. The screen was right in all five steps, and said that an offer had run out 4 ms after its time.
- **Logs and traces (9).** No span of an open stream comes out while it is open. At its end two do, Wolverine's `wolverine.streaming`, with status `Error`, and ASP.NET Core's. A terminal that closes its stream, or loses its connection, leaves a warning with a stack trace of 17 calls, "Mapped System.OperationCanceledException … to gRPC status Cancelled", and three lines at `Information`.
- **The cab asked for a stream (1).** Its handler ran beside the mailbox and not through it: in the terminal's own copy, also when the other held the cab, and at once while the cab was busy for 3 more seconds. Wolverine took the `IAsyncEnumerable` for an event of the cab, and Marten couldn't save it. No offer came and nothing was saved. The terminal saw `Unimplemented`, or, with a retry rule that matches, a stream that ended well and empty.

**What it costs (8),** with 24 terminals and with 200:

| | Look | Bell | Bell on Marten's own signal |
|---|---|---|---|
| Reads a second, nothing new | 24 and 198 | 5 and 40 | 5 and 40 |
| Reads a second, each cab sending its position | 24 and 197 | 24 and 200 | 575 and 27,050 |
| One offer to each cab at once: the last arrives after | 1.0 and 1.1 s | 22 and 60 ms | 38 and 189 ms |
| The same, with positions | 1.0 and 1.1 s | 29 and 145 ms | 55 and 97 ms |
| Memory for each open stream | 36 and 38 KB | 40 and 37 KB | 39 and 37 KB |

Bell's connections were at most 13 for each copy, as were Look's but for one count of 21. Marten's signal took 99, all that its pool allows. The 36 or 37 "without a stream" in some lines are left from starting 200 cabs. Memory counts Fleet's managed heap, with the stream's connection.

**Repeats disagree in three places,** none of them on what was lost by Look or Bell. Look's latest offer in the outage was 11.8 or 11.9 s late in two repeats and 1.0 in the third. Probably that depends on whether the stream had just read when PostgreSQL stopped. A 10-second silence was once just long enough for the terminal's ping. And Told lost its one offer in 11 of 12 clean stops.

**A second run, for the look-over,** went through everything once, and measures 5 and 6 three times more, in a Linux container with four cores and up to five databases side by side. Look and Bell lost none of 11,156 offers and doubled none, and the cab was silent for 4.6 to 5.7 s after a kill. Its lines are not below. What differed:

- **Told got offers out of the cab's order** for 10 of the 14 terminals that were at their cab's own copy, also with nothing stopped. So it isn't sound there either.
- **While PostgreSQL was stopped, every stream broke 12 to 23 times,** Bell's too, since on Linux a call to it fails at once. Each new one failed as fast, until PostgreSQL was back. A terminal that waits only 0.1 s before it tries again keeps Fleet busy with that.
- **Bell can be late there too.** For 3 of 16 terminals one offer, recorded just before PostgreSQL stopped, came 10.7 or 10.8 s late.
- **A busy small machine is slower.** With 200 terminals, Bell's last offer came after 0.3 s, and after 1.0 s with positions. Look's came after 1.2 and 1.6.

**The class that Wolverine generates (1).** The other six methods are the same but for their types:

```text
$ dotnet run --project spikes/07-a-stream-from-an-actor/Fleet -- wolverine-diagnostics codegen-preview --grpc DriverTerminal
gRPC service chain: DriverTerminal
DriverTerminalGrpcHandler

// <auto-generated/>
#pragma warning disable
using Wolverine;

namespace Internal.Generated.WolverineHandlers
{
    // START: DriverTerminalGrpcHandler
    [global::System.CodeDom.Compiler.GeneratedCode("JasperFx", "1.0.0")]
    public sealed class DriverTerminalGrpcHandler : Spike07.Fleet.DriverTerminalStub
    {
        private readonly Wolverine.IMessageBus _bus;

        public DriverTerminalGrpcHandler(Wolverine.IMessageBus bus)
        {
            _bus = bus;
        }

        public override async System.Threading.Tasks.Task Told(Spike07.OffersAsTold request, Grpc.Core.IServerStreamWriter<Spike07.Offer> responseStream, Grpc.Core.ServerCallContext context)
        {
            await foreach (var item in _bus.StreamAsync<Spike07.Offer>(request, context.CancellationToken))
            {
                await responseStream.WriteAsync(item, context.CancellationToken);
            }
        }
        …
    }
}
```

**Every line,** as number, shape, case, terminal or cab, repeat and result, from the one run at `209e818`. It took 8 minutes and 36 seconds, and exited 0. Times with a sign count from the stop, the kill, the silence or the cut. Offers count from the terminal's first on. Measure 5's "the database is there" is its control, run once.

```text
1 | the cab asked | a retry rule that matches | the cab in the other copy, busy for 3 s more | 1 | the terminal saw: ended well with 0 offers, after 0.00 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the other copy, idle | 1 | the terminal saw: ended well with 0 offers, after 0.00 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the same copy, busy for 3 s more | 1 | the terminal saw: ended well with 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | a retry rule that matches | the cab in the same copy, idle | 1 | the terminal saw: ended well with 0 offers, after 0.25 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the other copy, busy for 3 s more | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the other copy, idle | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the same copy, busy for 3 s more | 1 | the terminal saw: Unimplemented after 0 offers, after 0.01 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
1 | the cab asked | no retry rule | the cab in the same copy, idle | 1 | the terminal saw: Unimplemented after 0 offers, after 0.25 s; the cab's handler ran 1 times in the terminal's copy and 0 in the other; 0 events saved, 0 dead letters
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 1.1 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.7 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 26 ms, silent for 0.9 s from +30.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 1.0 s from +30.1 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.6 s from +30.1 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 15 ms, silent for 0.9 s from +30.0 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 231, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.3 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +40.2 s. streams: B Unavailable at +30.0 s, A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +28.0 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 4 ms, at most 26 ms, silent for 0.2 s from +27.8 s. streams: A open
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 231, 0 after a later one, silent for 0.2 s from +28.0 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +17.0 s
2 | bell | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.2 s from +36.8 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -3.8 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 1.1 s from +0.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 0.7 s from +0.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 105 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 1.0 s from +0.1 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.6 s from +0.1 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from -3.8 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 81, 0 after a later one, silent for 1.1 s from +0.0 s, went on in the other copy at +1.1 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 79, 0 after a later one, silent for 0.7 s from +0.0 s, went on in the other copy at +0.7 s. The copy was gone at +0.1 s
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 105 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from -3.8 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 81, got 81, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -4.4 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +7.0 s. streams: A open
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from -3.8 s
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 81, 0 after a later one, silent for 0.2 s from -4.4 s
2 | bell | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 79, 0 after a later one, silent for 0.2 s from +7.0 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.7 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.9 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 29 ms, silent for 0.5 s from +30.0 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.6 s from +30.1 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.9 s from +30.0 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.5 s from +30.0 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.5 s from +30.0 s, went on in the other copy at +30.5 s. The copy was gone at +30.1 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 106 ms, silent for 0.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.2 s from +29.2 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +22.8 s. streams: A Unavailable at +30.0 s, B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +28.4 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.2 s from +29.2 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 4 ms, at most 30 ms, silent for 0.2 s from +28.4 s. streams: B open
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.2 s from +28.4 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.2 s from +29.2 s
2 | bell | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.2 s from +22.8 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.3 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.4 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.5 s from +0.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from +0.1 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.4 s from +0.1 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.3 s from +0.0 s, went on in the other copy at +0.3 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.4 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.5 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 107 ms, silent for 0.3 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from -3.0 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +2.8 s. streams: B open
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +0.8 s
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 78, 0 after a later one, silent for 0.2 s from +8.2 s
2 | bell | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from -1.4 s
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 5.5 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.4 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.0 s from -0.2 s. streams: A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 23 ms, silent for 5.5 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.4 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.0 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 100, 0 after a later one, silent for 5.0 s from -0.2 s, went on in the other copy at +4.8 s. The copy was gone at +0.0 s
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 118 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 123 ms, silent for 0.3 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from -3.4 s. streams: A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +14.8 s. streams: A open
2 | bell | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +8.6 s. streams: A open
2 | bell | kill, not the leader | cab in the other, the cab itself | 1 | recorded 102, 0 after a later one, silent for 0.2 s from -3.4 s
2 | bell | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from -1.0 s
2 | bell | kill, not the leader | cab in the other, the cab itself | 3 | recorded 100, 0 after a later one, silent for 0.2 s from +8.6 s
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 5.8 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 5.2 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.5 s from -0.2 s. streams: B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.8 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 5.2 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 5.5 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 104, 0 after a later one, silent for 5.8 s from -0.2 s, went on in the other copy at +5.6 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 101, 0 after a later one, silent for 5.2 s from -0.2 s, went on in the other copy at +5.0 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 121 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 120 ms, silent for 0.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 1 | recorded 104, got 104, lost 0, twice 0, in the cab's order, late 4 ms, at most 22 ms, silent for 0.2 s from +14.2 s. streams: B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 2 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.2 s from +5.0 s. streams: B open
2 | bell | kill, the leader | cab in the other, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +13.6 s. streams: B open
2 | bell | kill, the leader | cab in the other, the cab itself | 1 | recorded 104, 0 after a later one, silent for 0.2 s from +14.2 s
2 | bell | kill, the leader | cab in the other, the cab itself | 2 | recorded 101, 0 after a later one, silent for 0.2 s from +5.0 s
2 | bell | kill, the leader | cab in the other, the cab itself | 3 | recorded 102, 0 after a later one, silent for 0.2 s from +13.6 s
2 | bell | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.2 s from -4.6 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -1.2 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from +6.8 s. streams: B open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 18 ms, silent for 0.2 s from -4.6 s. streams: A open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 20 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +6.8 s. streams: A open
2 | bell | nothing stopped | cab in one copy, the cab itself | 1 | recorded 75, 0 after a later one, silent for 0.2 s from -4.6 s
2 | bell | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -1.2 s
2 | bell | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from +6.8 s
2 | bell | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.2 s from -1.2 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from +6.8 s. streams: A open
2 | bell | nothing stopped | cab in the other, terminal at the same | 1 | recorded 75, got 75, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | bell | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.2 s from -1.2 s. streams: B open
2 | bell | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 4 ms, at most 16 ms, silent for 0.2 s from +6.8 s. streams: B open
2 | bell | nothing stopped | cab in the other, the cab itself | 1 | recorded 75, 0 after a later one, silent for 0.2 s from -4.6 s
2 | bell | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -1.2 s
2 | bell | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from +6.8 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from -4.1 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 510 ms, at most 1.0 s, silent for 1.0 s from +34.3 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 501 ms, at most 1.0 s, silent for 1.0 s from +4.0 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 532 ms, at most 1.0 s, silent for 1.0 s from +21.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 500 ms, at most 1.0 s, silent for 1.0 s from +34.2 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 485 ms, at most 1.0 s, silent for 1.0 s from +4.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 231, 0 after a later one, silent for 1.0 s from +30.0 s, went on in the other copy at +31.0 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.9 s from +30.0 s, went on in the other copy at +30.9 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 231, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 534 ms, at most 1.0 s, silent for 1.0 s from +21.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +34.2 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 503 ms, at most 1.0 s, silent for 1.0 s from +4.1 s. streams: B Unavailable at +30.0 s, A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 514 ms, at most 1.0 s, silent for 1.0 s from -4.1 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 230, got 230, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +34.3 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 231, got 231, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +4.0 s. streams: A open
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 231, 0 after a later one, silent for 0.2 s from +14.4 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 230, 0 after a later one, silent for 0.2 s from +31.0 s
2 | look | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 231, 0 after a later one, silent for 0.2 s from +7.8 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 502 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 467 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 549 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 552 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 528 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 80, 0 after a later one, silent for 1.0 s from -0.2 s, went on in the other copy at +0.8 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.3 s from +0.0 s, went on in the other copy at +0.3 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 80, 0 after a later one, silent for 0.8 s from +0.0 s, went on in the other copy at +0.8 s. The copy was gone at +0.1 s
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 573 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 551 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 559 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: B ended well at +0.0 s, A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 511 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 501 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 80, got 80, lost 0, twice 0, in the cab's order, late 496 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 80, 0 after a later one, silent for 0.2 s from +1.2 s
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +8.4 s
2 | look | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 80, 0 after a later one, silent for 0.2 s from +2.2 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 530 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 515 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 518 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 525 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 228, 0 after a later one, silent for 0.5 s from +30.0 s, went on in the other copy at +30.5 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.6 s from +30.0 s, went on in the other copy at +30.6 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.4 s from +30.0 s, went on in the other copy at +30.4 s. The copy was gone at +30.1 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 525 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 518 ms, at most 1.0 s, silent for 1.0 s from -4.0 s. streams: A Unavailable at +30.0 s, B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 528 ms, at most 1.0 s, silent for 1.0 s from +1.0 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from +25.3 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 228, got 228, lost 0, twice 0, in the cab's order, late 517 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: B open
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 228, 0 after a later one, silent for 0.2 s from +31.6 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +31.6 s
2 | look | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 228, 0 after a later one, silent for 0.2 s from +30.4 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 490 ms, at most 1.0 s, silent for 1.0 s from +3.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 505 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 489 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 569 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 551 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 567 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 79, 0 after a later one, silent for 0.6 s from +0.0 s, went on in the other copy at +0.6 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +4.8 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 77, 0 after a later one, silent for 0.2 s from +1.0 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 581 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 549 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 566 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A ended well at +0.0 s, B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 79, got 79, lost 0, twice 0, in the cab's order, late 520 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 504 ms, at most 1.0 s, silent for 1.0 s from +6.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 488 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: B open
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 79, 0 after a later one, silent for 0.2 s from +8.0 s
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 77, 0 after a later one, silent for 0.2 s from +1.0 s
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 386 ms, at most 1.0 s, silent for 5.0 s from +0.0 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 579 ms, at most 1.0 s, silent for 6.1 s from -0.1 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 689 ms, at most 1.0 s, silent for 6.0 s from +0.0 s. streams: A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 470 ms, at most 1.1 s, silent for 5.0 s from +0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 677 ms, at most 1.0 s, silent for 6.2 s from -0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 391 ms, at most 1.1 s, silent for 5.0 s from +0.1 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 99, 0 after a later one, silent for 4.9 s from -0.2 s, went on in the other copy at +4.7 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 101, 0 after a later one, silent for 5.2 s from -0.2 s, went on in the other copy at +5.0 s. The copy was gone at +0.0 s
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 571 ms, at most 1.1 s, silent for 1.1 s from -1.0 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 509 ms, at most 1.0 s, silent for 1.0 s from +7.2 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 558 ms, at most 1.1 s, silent for 1.1 s from -1.0 s. streams: B Unavailable at +0.0 s, A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 99, got 99, lost 0, twice 0, in the cab's order, late 537 ms, at most 1.0 s, silent for 1.0 s from +11.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 523 ms, at most 1.0 s, silent for 1.0 s from -0.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 498 ms, at most 1.0 s, silent for 1.0 s from +14.1 s. streams: A open
2 | look | kill, not the leader | cab in the other, the cab itself | 1 | recorded 99, 0 after a later one, silent for 0.2 s from +2.6 s
2 | look | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from +12.4 s
2 | look | kill, not the leader | cab in the other, the cab itself | 3 | recorded 101, 0 after a later one, silent for 0.2 s from +0.6 s
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 387 ms, at most 1.0 s, silent for 5.1 s from -0.1 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 652 ms, at most 1.0 s, silent for 6.1 s from +0.0 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 633 ms, at most 1.0 s, silent for 6.1 s from +0.0 s. streams: B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 350 ms, at most 1.0 s, silent for 5.3 s from -0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 690 ms, at most 1.0 s, silent for 6.1 s from +0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 672 ms, at most 1.0 s, silent for 6.1 s from +0.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 100, 0 after a later one, silent for 5.1 s from -0.2 s, went on in the other copy at +4.9 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 103, 0 after a later one, silent for 5.6 s from -0.2 s, went on in the other copy at +5.4 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 102, 0 after a later one, silent for 5.6 s from -0.2 s, went on in the other copy at +5.4 s. The copy was gone at +0.0 s
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 524 ms, at most 1.0 s, silent for 1.0 s from -1.1 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 534 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 539 ms, at most 1.0 s, silent for 1.1 s from -1.0 s. streams: A Unavailable at +0.0 s, B open
2 | look | kill, the leader | cab in the other, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 524 ms, at most 1.0 s, silent for 1.0 s from -1.1 s. streams: B open
2 | look | kill, the leader | cab in the other, terminal at the same | 2 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 535 ms, at most 1.0 s, silent for 1.0 s from +10.1 s. streams: B open
2 | look | kill, the leader | cab in the other, terminal at the same | 3 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 511 ms, at most 1.0 s, silent for 1.0 s from +8.1 s. streams: B open
2 | look | kill, the leader | cab in the other, the cab itself | 1 | recorded 100, 0 after a later one, silent for 0.2 s from -2.6 s
2 | look | kill, the leader | cab in the other, the cab itself | 2 | recorded 103, 0 after a later one, silent for 0.2 s from +8.6 s
2 | look | kill, the leader | cab in the other, the cab itself | 3 | recorded 102, 0 after a later one, silent for 0.2 s from +13.0 s
2 | look | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 486 ms, at most 1.0 s, silent for 1.0 s from +0.0 s. streams: B open
2 | look | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: A open
2 | look | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: A open
2 | look | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | nothing stopped | cab in one copy, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.6 s
2 | look | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -1.8 s
2 | look | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 494 ms, at most 1.0 s, silent for 1.0 s from +5.1 s. streams: A open
2 | look | nothing stopped | cab in the other, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 476 ms, at most 1.0 s, silent for 1.0 s from +9.1 s. streams: B open
2 | look | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 480 ms, at most 1.0 s, silent for 1.0 s from +2.0 s. streams: B open
2 | look | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 487 ms, at most 1.0 s, silent for 1.0 s from +0.0 s. streams: B open
2 | look | nothing stopped | cab in the other, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | look | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.6 s
2 | look | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -1.8 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +39.2 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.2 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.6 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 229, got 228, lost 1, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.8 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 0.7 s from +30.0 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 227, got 226, lost 1, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.5 s from +29.8 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.7 s from +30.0 s, went on in the other copy at +30.7 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 227, 0 after a later one, silent for 0.2 s from +30.0 s, went on in the other copy at +30.3 s. The copy was gone at +30.1 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +39.2 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 229, got 53, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +36.6 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +33.6 s. streams: B Unavailable at +30.0 s, A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.2 s from +28.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 229, got 229, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +13.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 227, got 227, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 0.2 s from +28.4 s. streams: A open
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 229, 0 after a later one, silent for 0.2 s from +39.2 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 229, 0 after a later one, silent for 0.2 s from +13.4 s
2 | told | clean stop, not the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 227, 0 after a later one, silent for 0.2 s from +21.8 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +0.8 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 10 ms, silent for 0.2 s from +6.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +2.0 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 74 ms, silent for 0.6 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 77, got 76, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.4 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.7 s from -0.2 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +6.4 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.5 s from +0.0 s, went on in the other copy at +0.5 s. The copy was gone at +0.1 s
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +7.4 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 9 ms, silent for 0.2 s from +6.4 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +2.0 s. streams: B ended well at +0.0 s, A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 1 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from +7.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 2 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from +6.4 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from +2.0 s. streams: A open
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 1 | recorded 78, 0 after a later one, silent for 0.2 s from +7.4 s
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 2 | recorded 77, 0 after a later one, silent for 0.2 s from +6.4 s
2 | told | clean stop, not the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from +2.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 1 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +32.4 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 2 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +36.8 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the other | 3 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +32.0 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 1 | recorded 227, got 226, lost 1, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.4 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 2 | recorded 232, got 231, lost 1, twice 0, in the cab's order, late 3 ms, at most 67 ms, silent for 1.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, terminal at the same | 3 | recorded 232, got 231, lost 1, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 1.3 s from +29.8 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 1 | recorded 227, 0 after a later one, silent for 0.3 s from +30.0 s, went on in the other copy at +30.3 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 2 | recorded 232, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.1 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the copy that stops, the cab itself | 3 | recorded 232, 0 after a later one, silent for 1.1 s from +30.0 s, went on in the other copy at +31.2 s. The copy was gone at +30.1 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 1 | recorded 227, got 51, lost 176, twice 0, in the cab's order, late 2 ms, at most 4 ms, silent for 0.2 s from +32.4 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 2 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 3 ms, silent for 0.2 s from +31.2 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the copy that stops | 3 | recorded 232, got 56, lost 176, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +38.0 s. streams: A Unavailable at +30.0 s, B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 1 | recorded 227, got 227, lost 0, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.2 s from +29.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 2 | recorded 232, got 232, lost 0, twice 0, in the cab's order, late 3 ms, at most 67 ms, silent for 0.2 s from +28.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, terminal at the same | 3 | recorded 232, got 232, lost 0, twice 0, in the cab's order, late 3 ms, at most 70 ms, silent for 0.2 s from +20.6 s. streams: B open
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 1 | recorded 227, 0 after a later one, silent for 0.2 s from +9.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 2 | recorded 232, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | clean stop, the leader, streams don't notice | cab in the other, the cab itself | 3 | recorded 232, 0 after a later one, silent for 0.2 s from +20.6 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 1 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 2 | recorded 82, got 56, lost 26, twice 0, in the cab's order, late 3 ms, at most 7 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the other | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +8.2 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 1 | recorded 77, got 76, lost 1, twice 0, in the cab's order, late 3 ms, at most 73 ms, silent for 0.4 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 2 | recorded 82, got 81, lost 1, twice 0, in the cab's order, late 3 ms, at most 73 ms, silent for 1.4 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, terminal at the same | 3 | recorded 78, got 77, lost 1, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.6 s from -0.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +1.2 s, went on in the other copy at +0.2 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 2 | recorded 82, 0 after a later one, silent for 1.2 s from +0.0 s, went on in the other copy at +1.2 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the copy that stops, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.4 s from +0.0 s, went on in the other copy at +0.4 s. The copy was gone at +0.1 s
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 1 | recorded 77, got 51, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 2 | recorded 82, got 56, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +4.6 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the copy that stops | 3 | recorded 78, got 52, lost 26, twice 0, in the cab's order, late 3 ms, at most 6 ms, silent for 0.2 s from +8.2 s. streams: A ended well at +0.0 s, B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 1 | recorded 77, got 77, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 2 | recorded 82, got 82, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +4.6 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, terminal at the same | 3 | recorded 78, got 78, lost 0, twice 0, in the cab's order, late 3 ms, at most 76 ms, silent for 0.2 s from -1.4 s. streams: B open
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 1 | recorded 77, 0 after a later one, silent for 0.2 s from +1.2 s
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 2 | recorded 82, 0 after a later one, silent for 0.2 s from +4.6 s
2 | told | clean stop, the leader, streams end | cab in the other, the cab itself | 3 | recorded 78, 0 after a later one, silent for 0.2 s from -1.4 s
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 1 | recorded 100, got 75, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.8 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.4 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the other | 3 | recorded 103, got 78, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.6 s. streams: A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 5.0 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 5.4 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, terminal at the same | 3 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 3 ms, at most 66 ms, silent for 5.5 s from -0.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 1 | recorded 100, 0 after a later one, silent for 5.0 s from -0.2 s, went on in the other copy at +4.8 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the copy that stops, the cab itself | 3 | recorded 103, 0 after a later one, silent for 5.5 s from -0.2 s, went on in the other copy at +5.3 s. The copy was gone at +0.0 s
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 1 | recorded 100, got 74, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +5.8 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +5.4 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the copy that stops | 3 | recorded 103, got 77, lost 26, twice 0, in the cab's order, late 3 ms, at most 5 ms, silent for 0.2 s from +7.2 s. streams: B Unavailable at +0.0 s, A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 1 | recorded 100, got 100, lost 0, twice 0, in the cab's order, late 3 ms, at most 75 ms, silent for 0.2 s from +5.8 s. streams: A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from -0.2 s. streams: A open
2 | told | kill, not the leader | cab in the other, terminal at the same | 3 | recorded 103, got 103, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +7.2 s. streams: A open
2 | told | kill, not the leader | cab in the other, the cab itself | 1 | recorded 100, 0 after a later one, silent for 0.2 s from +2.2 s
2 | told | kill, not the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from -0.2 s
2 | told | kill, not the leader | cab in the other, the cab itself | 3 | recorded 103, 0 after a later one, silent for 0.2 s from +10.0 s
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 1 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +10.2 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 2 | recorded 102, got 77, lost 25, twice 0, in the cab's order, late 3 ms, at most 12 ms, silent for 0.2 s from +13.6 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the other | 3 | recorded 101, got 76, lost 25, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.8 s. streams: B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 78 ms, silent for 5.4 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 63 ms, silent for 5.4 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 5.3 s from -0.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 1 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 2 | recorded 102, 0 after a later one, silent for 5.4 s from -0.2 s, went on in the other copy at +5.2 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the copy that stops, the cab itself | 3 | recorded 101, 0 after a later one, silent for 5.3 s from -0.2 s, went on in the other copy at +5.1 s. The copy was gone at +0.0 s
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 1 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +3.2 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 2 | recorded 102, got 76, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.0 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the copy that stops | 3 | recorded 101, got 75, lost 26, twice 0, in the cab's order, late 3 ms, at most 4 ms, silent for 0.2 s from +9.8 s. streams: A Unavailable at +0.0 s, B open
2 | told | kill, the leader | cab in the other, terminal at the same | 1 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 80 ms, silent for 0.2 s from +3.2 s. streams: B open
2 | told | kill, the leader | cab in the other, terminal at the same | 2 | recorded 102, got 102, lost 0, twice 0, in the cab's order, late 3 ms, at most 63 ms, silent for 0.2 s from +9.0 s. streams: B open
2 | told | kill, the leader | cab in the other, terminal at the same | 3 | recorded 101, got 101, lost 0, twice 0, in the cab's order, late 3 ms, at most 69 ms, silent for 0.2 s from +9.8 s. streams: B open
2 | told | kill, the leader | cab in the other, the cab itself | 1 | recorded 102, 0 after a later one, silent for 0.2 s from +3.2 s
2 | told | kill, the leader | cab in the other, the cab itself | 2 | recorded 102, 0 after a later one, silent for 0.2 s from +13.6 s
2 | told | kill, the leader | cab in the other, the cab itself | 3 | recorded 101, 0 after a later one, silent for 0.2 s from +9.8 s
2 | told | nothing stopped | cab in one copy, terminal at the other | 1 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the other | 2 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the other | 3 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: B open
2 | told | nothing stopped | cab in one copy, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -1.0 s. streams: A open
2 | told | nothing stopped | cab in one copy, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +3.8 s. streams: A open
2 | told | nothing stopped | cab in one copy, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 71 ms, silent for 0.2 s from -2.4 s. streams: A open
2 | told | nothing stopped | cab in one copy, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | nothing stopped | cab in one copy, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.8 s
2 | told | nothing stopped | cab in one copy, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -2.4 s
2 | told | nothing stopped | cab in the other, terminal at one copy | 1 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at one copy | 2 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at one copy | 3 | recorded 76, got 0, lost 76, twice 0, in the cab's order. streams: A open
2 | told | nothing stopped | cab in the other, terminal at the same | 1 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -1.0 s. streams: B open
2 | told | nothing stopped | cab in the other, terminal at the same | 2 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 68 ms, silent for 0.2 s from +8.8 s. streams: B open
2 | told | nothing stopped | cab in the other, terminal at the same | 3 | recorded 76, got 76, lost 0, twice 0, in the cab's order, late 3 ms, at most 72 ms, silent for 0.2 s from -2.4 s. streams: B open
2 | told | nothing stopped | cab in the other, the cab itself | 1 | recorded 76, 0 after a later one, silent for 0.2 s from -1.0 s
2 | told | nothing stopped | cab in the other, the cab itself | 2 | recorded 76, 0 after a later one, silent for 0.2 s from -4.8 s
2 | told | nothing stopped | cab in the other, the cab itself | 3 | recorded 76, 0 after a later one, silent for 0.2 s from -2.4 s
3 | bell | 1 stream, ending on the stop | a clean stop | 1 | gone at +0.1 s, handled its cab until -0.2 s, its slots were the other's at +0.8 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, ending on the stop | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.6 s, which handled the cab from +0.6 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, ending on the stop | a clean stop | 3 | gone at +0.1 s, handled its cab until -0.2 s, its slots were the other's at +0.2 s, which handled the cab from +0.2 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 1 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.6 s, which handled the cab from +30.6 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 2 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +31.1 s, which handled the cab from +31.2 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 1 stream, taking no notice | a clean stop | 3 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.8 s, which handled the cab from +30.8 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 1 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.7 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.7 s, which handled the cab from +0.8 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, ending on the stop | a clean stop | 3 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.9 s, which handled the cab from +0.9 s. The streams ended well from +0.0 s to +0.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 1 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +31.1 s, which handled the cab from +31.1 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 2 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.6 s, which handled the cab from +30.6 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice | a clean stop | 3 | gone at +30.1 s, handled its cab until +30.0 s, its slots were the other's at +30.3 s, which handled the cab from +30.3 s. The streams Unavailable from +30.0 s to +30.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 1 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +6.0 s, which handled the cab from +6.1 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 2 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +5.3 s, which handled the cab from +5.3 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | 24 streams, taking no notice, a limit of 5 s | a clean stop | 3 | gone at +5.1 s, handled its cab until +5.0 s, its slots were the other's at +5.9 s, which handled the cab from +5.9 s. The streams Unavailable from +5.0 s to +5.0 s; lost 0, twice 0
3 | bell | no stream | a clean stop | 1 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.6 s, which handled the cab from +0.7 s
3 | bell | no stream | a clean stop | 2 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +1.0 s, which handled the cab from +1.1 s
3 | bell | no stream | a clean stop | 3 | gone at +0.1 s, handled its cab until +0.0 s, its slots were the other's at +0.5 s, which handled the cab from +0.6 s
4 | bell | silent for 10 s | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | both ping | 3 | the terminal noticed at +9.9 s (Internal), opened 1 more, had caught up at +10.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +10.0 s
4 | bell | silent for 10 s | neither pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | neither pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | neither pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 10 s | the terminal pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +10.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | Fleet pings | 1 | the terminal noticed at +40.0 s (Unavailable), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for 40 s | Fleet pings | 2 | the terminal noticed at +40.0 s (Unavailable), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | Fleet pings | 3 | the terminal noticed at +40.0 s (Internal), opened 1 more, had caught up at +40.1 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for 40 s | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | both ping | 3 | the terminal noticed at +9.9 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for 40 s | neither pings | 1 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | neither pings | 2 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | neither pings | 3 | the terminal noticed nothing, opened 0 more, had caught up at +40.0 s at A; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for 40 s | the terminal pings | 1 | the terminal noticed at +12.2 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 400, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for 40 s | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for 40 s | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 3 more, had caught up at +40.0 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +40.0 s
4 | bell | silent for good | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for good | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | silent for good | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | both ping | 3 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | silent for good | neither pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | neither pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | neither pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 1 | the terminal noticed at +11.0 s (Internal), opened 7 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | silent for good | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 7 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | Fleet pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | the connection dead, a new one works | Fleet pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | Fleet pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | both ping | 1 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +11.9 s
4 | bell | the connection dead, a new one works | both ping | 2 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | both ping | 3 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.2 s at B; recorded 401, lost 0, twice 0, in order; A kept its first stream until +12.5 s
4 | bell | the connection dead, a new one works | neither pings | 1 | the terminal noticed nothing, opened 0 more, never caught up; recorded 400, lost 375, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | neither pings | 2 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | neither pings | 3 | the terminal noticed nothing, opened 0 more, never caught up; recorded 401, lost 376, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 1 | the terminal noticed at +12.2 s (Internal), opened 1 more, had caught up at +12.5 s at B; recorded 400, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 2 | the terminal noticed at +11.1 s (Internal), opened 1 more, had caught up at +11.4 s at B; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
4 | bell | the connection dead, a new one works | the terminal pings | 3 | the terminal noticed at +12.3 s (Internal), opened 1 more, had caught up at +12.5 s at B; recorded 401, lost 0, twice 0, in order; A still kept its first stream after 81 s
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 1 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 2 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is away | 3 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 1 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 2 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is away | 3 | the caller saw: ended well with 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | Fleet's rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.2 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.6 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads before it returns its stream | no rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.1 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | Fleet's rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 1 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 2 | the caller saw: NpgsqlException after 0 offers, after 8.4 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is away | 3 | the caller saw: NpgsqlException after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, StreamAsync alone | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 1 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 2 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is away | 3 | the caller saw: Internal after 0 offers, after 8.5 s; the handler ran once
5 | loads inside its stream | no rule, gRPC | the database is there | 1 | the caller saw: ended well with 1 offer, after 0.0 s; the handler ran once
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 7 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.0 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 6 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 11.0 s from +0.0 s; the cab itself was silent for 11.0 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.8 s
6 | bell | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 3 | recorded 57, got 57, lost 0, twice 0, in the cab's order, late 4 ms, at most 14 ms, silent for 11.3 s from +0.0 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream held; PostgreSQL was back at +11.0 s
6 | bell | every connection cut | cab in one copy, terminal at the other | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 197 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 5 ms, at most 204 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 123 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 205 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 5 ms, at most 184 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 116 ms, silent for 0.5 s from -0.2 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 21 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 13 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 1 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 19 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 17 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | bell | every connection cut | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 4 ms, at most 12 ms, silent for 0.8 s from -0.2 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 550 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 2 | recorded 58, got 58, lost 0, twice 0, in the cab's order, late 597 ms, at most 11.9 s, silent for 1.0 s from +11.1 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 459 ms, at most 1.0 s, silent for 11.8 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 550 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 2 | recorded 58, got 58, lost 0, twice 0, in the cab's order, late 600 ms, at most 11.9 s, silent for 1.0 s from +12.1 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 565 ms, at most 1.0 s, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 545 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 2 | recorded 59, got 59, lost 0, twice 0, in the cab's order, late 590 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 530 ms, at most 990 ms, silent for 11.1 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 1 | recorded 62, got 62, lost 0, twice 0, in the cab's order, late 545 ms, at most 11.9 s, silent for 12.0 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +11.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 2 | recorded 59, got 59, lost 0, twice 0, in the cab's order, late 595 ms, at most 11.8 s, silent for 11.9 s from -0.9 s; the cab itself was silent for 11.3 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +4.7 s; PostgreSQL was back at +10.8 s
6 | look | PostgreSQL stopped for 10 s | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 454 ms, at most 1.0 s, silent for 11.8 s from +0.0 s; the cab itself was silent for 11.1 s from +0.0 s, 0 after a later one; the stream broke once, 1 Internal, the last at +9.5 s; PostgreSQL was back at +11.8 s
6 | look | every connection cut | cab in one copy, terminal at the other | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 451 ms, at most 1.0 s, silent for 1.0 s from -1.0 s; the cab itself was silent for 0.2 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the other | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from -3.0 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the other | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 550 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 466 ms, at most 1.0 s, silent for 1.0 s from -4.0 s; the cab itself was silent for 0.2 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 2 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 475 ms, at most 1.0 s, silent for 1.0 s from -2.0 s; the cab itself was silent for 0.3 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in one copy, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 550 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.4 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 443 ms, at most 1.0 s, silent for 1.0 s from -4.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 2 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 461 ms, at most 1.0 s, silent for 1.0 s from -2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at one copy | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 1 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 437 ms, at most 1.0 s, silent for 1.0 s from -1.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 2 | recorded 60, got 60, lost 0, twice 0, in the cab's order, late 449 ms, at most 1.0 s, silent for 1.0 s from -3.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
6 | look | every connection cut | cab in the other, terminal at the same | 3 | recorded 61, got 61, lost 0, twice 0, in the cab's order, late 516 ms, at most 1.0 s, silent for 1.0 s from +2.0 s; the cab itself was silent for 0.8 s from -0.2 s, 0 after a later one; the stream held
7 | bell | 1: offer 1 came, and was withdrawn after 2 s | - | 1 | the terminal got 1 offer (1), and shows offer 1. True is: nothing
7 | bell | 2: away for 34 s. Offer 2 came and ran out | - | 1 | the terminal got 1 offer (2, already over), and shows offer 2, unless it looks at the offer's time itself. True is: nothing
7 | bell | 3: away for 40 s. Offer 2 ran out, offer 3 is open | - | 1 | the terminal got 2 offers (2, already over, 3), and shows offer 3. True is: offer 3
7 | bell | 4: a new terminal, which has no cursor | - | 1 | it got 3 offers (1, already over, 2, already over, 3), and shows offer 3. True is: offer 3
7 | bell | 5: offer 3 ran out while it was open | - | 1 | the terminal got 2 offers (2, already over, 3), and shows offer 3, unless it looks at the offer's time itself. True is: nothing
7 | screen | 1: offer 1 came, and was withdrawn after 2 s | - | 1 | the terminal got 3 screens (nothing, offer 1, nothing), and shows nothing. True is: nothing
7 | screen | 2: away for 34 s. Offer 2 came and ran out | - | 1 | the terminal got 1 screen (nothing), and shows nothing. True is: nothing
7 | screen | 3: away for 40 s. Offer 2 ran out, offer 3 is open | - | 1 | the terminal got 1 screen (offer 3), and shows offer 3. True is: offer 3
7 | screen | 4: a new terminal, which has no cursor | - | 1 | it got 1 screen (offer 3), and shows offer 3. True is: offer 3
7 | screen | 5: offer 3 ran out while it was open | - | 1 | the terminal got 2 screens (offer 3, nothing), and shows nothing. True is: nothing. It heard 4 ms after the time was over
8 | bell | 200 terminals | 1: nothing new to send | 1 | 40 reads a second; connections to PostgreSQL 5 and 4, and 3 and 37 without a stream; 37 KB of heap for each open stream with its connection
8 | bell | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 11 ms and the last 60 ms after they were sent; the last was recorded 54 ms after; late 6 ms to 45 ms, median 19 ms
8 | bell | 200 terminals | 3: every cab sends its position each second | 1 | 200 reads a second, for 202 positions a second; connections to PostgreSQL 13 and 11
8 | bell | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 34 ms and the last 145 ms after they were sent; the last was recorded 140 ms after; late 4 ms to 106 ms, median 44 ms
8 | bell | 24 terminals | 1: nothing new to send | 1 | 5 reads a second; connections to PostgreSQL 5 and 4, and 3 and 2 without a stream; 40 KB of heap for each open stream with its connection
8 | bell | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 9 ms and the last 22 ms after they were sent; the last was recorded 18 ms after; late 3 ms to 16 ms, median 6 ms
8 | bell | 24 terminals | 3: every cab sends its position each second | 1 | 24 reads a second, for 24 positions a second; connections to PostgreSQL 5 and 3
8 | bell | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 8 ms and the last 29 ms after they were sent; the last was recorded 24 ms after; late 4 ms to 16 ms, median 8 ms
8 | bell, Marten's signal | 200 terminals | 1: nothing new to send | 1 | 40 reads a second; connections to PostgreSQL 5 and 5, and 3 and 37 without a stream; 37 KB of heap for each open stream with its connection
8 | bell, Marten's signal | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 120 ms and the last 189 ms after they were sent; the last was recorded 169 ms after; late 14 ms to 142 ms, median 56 ms
8 | bell, Marten's signal | 200 terminals | 3: every cab sends its position each second | 1 | 27050 reads a second, for 202 positions a second; connections to PostgreSQL 99 and 99
8 | bell, Marten's signal | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 31 ms and the last 97 ms after they were sent; the last was recorded 71 ms after; late 10 ms to 53 ms, median 31 ms
8 | bell, Marten's signal | 24 terminals | 1: nothing new to send | 1 | 5 reads a second; connections to PostgreSQL 4 and 3, and 3 and 2 without a stream; 39 KB of heap for each open stream with its connection
8 | bell, Marten's signal | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 11 ms and the last 38 ms after they were sent; the last was recorded 28 ms after; late 5 ms to 11 ms, median 7 ms
8 | bell, Marten's signal | 24 terminals | 3: every cab sends its position each second | 1 | 575 reads a second, for 24 positions a second; connections to PostgreSQL 13 and 1
8 | bell, Marten's signal | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 30 ms and the last 55 ms after they were sent; the last was recorded 39 ms after; late 3 ms to 38 ms, median 8 ms
8 | look | 200 terminals | 1: nothing new to send | 1 | 198 reads a second; connections to PostgreSQL 5 and 6, and 2 and 36 without a stream; 38 KB of heap for each open stream with its connection
8 | look | 200 terminals | 2: an offer to every cab at once | 1 | 200 of 200 arrived, the first 50 ms and the last 1.1 s after they were sent; the last was recorded 138 ms after; late 30 ms to 1.1 s, median 486 ms
8 | look | 200 terminals | 3: every cab sends its position each second | 1 | 197 reads a second, for 203 positions a second; connections to PostgreSQL 13 and 21
8 | look | 200 terminals | 4: the same, and an offer to every cab at once | 1 | 200 of 200 arrived, the first 60 ms and the last 1.1 s after they were sent; the last was recorded 93 ms after; late 34 ms to 1.0 s, median 449 ms
8 | look | 24 terminals | 1: nothing new to send | 1 | 24 reads a second; connections to PostgreSQL 3 and 2, and 2 without a stream; 36 KB of heap for each open stream with its connection
8 | look | 24 terminals | 2: an offer to every cab at once | 1 | 24 of 24 arrived, the first 46 ms and the last 1.0 s after they were sent; the last was recorded 18 ms after; late 43 ms to 1.0 s, median 514 ms
8 | look | 24 terminals | 3: every cab sends its position each second | 1 | 24 reads a second, for 24 positions a second; connections to PostgreSQL 3 and 2
8 | look | 24 terminals | 4: the same, and an offer to every cab at once | 1 | 24 of 24 arrived, the first 19 ms and the last 1.0 s after they were sent; the last was recorded 35 ms after; late 14 ms to 999 ms, median 497 ms
9 | bell | the terminal closes its stream | logs | 1 | 4 lines: warn: Wolverine.Grpc.WolverineGrpcExceptionInterceptor[0] Mapped System.OperationCanceledException thrown by /spike07.DriverTerminal/Bell to gRPC status Cancelled System.OperationCanceledException: The operation was canceled. [and a stack trace of 17 calls] // info: Grpc.AspNetCore.Server.ServerCallHandler[7] Error status code 'Cancelled' with detail 'The operation was canceled.' raised. // info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1] Executed endpoint 'gRPC - /spike07.DriverTerminal/Bell' // info: Microsoft.AspNetCore.Hosting.Diagnostics[2] Request finished HTTP/2 POST http://127.0.0.1:52034/spike07.DriverTerminal/Bell - 200 - application/grpc 6212.2345ms
9 | bell | the terminal closes its stream | traces | 1 | 0 spans of the stream came out in the 6 s it was open, and then: wolverine.streaming at +0.0 s, 6.10 s long, status Error, Microsoft.AspNetCore.Hosting.HttpRequestIn at +0.0 s, 6.21 s long, status Unset. The stream was closed in Fleet at +0.0 s
9 | bell | the terminal's connection breaks | logs | 1 | 4 lines: warn: Wolverine.Grpc.WolverineGrpcExceptionInterceptor[0] Mapped System.OperationCanceledException thrown by /spike07.DriverTerminal/Bell to gRPC status Cancelled System.OperationCanceledException: The operation was canceled. [and a stack trace of 17 calls] // info: Grpc.AspNetCore.Server.ServerCallHandler[7] Error status code 'Cancelled' with detail 'The operation was canceled.' raised. // info: Microsoft.AspNetCore.Routing.EndpointMiddleware[1] Executed endpoint 'gRPC - /spike07.DriverTerminal/Bell' // info: Microsoft.AspNetCore.Hosting.Diagnostics[2] Request finished HTTP/2 POST http://127.0.0.1:55885/spike07.DriverTerminal/Bell - 200 - application/grpc 6116.7602ms
9 | bell | the terminal's connection breaks | traces | 1 | 0 spans of the stream came out in the 6 s it was open, and then: wolverine.streaming at +0.0 s, 6.11 s long, status Error, Microsoft.AspNetCore.Hosting.HttpRequestIn at +0.0 s, 6.12 s long, status Unset. The stream was closed in Fleet at +0.0 s
```

## Finding

**Yes, if the stream reads the cab's events from where the terminal left off, and no if the cab only tells it.**

- **Once, and in order.** The cabs recorded 12,186 offers in Look's and Bell's runs, and each had two terminals. All 24,372 arrived, none twice and all in the cab's order: with nothing stopped, in 12 kills and 24 clean stops, and when the database went away. Told lost every offer that was recorded by the other copy, without an error.
- **After a kill.** Nothing is lost, but the cab itself records nothing for about 5 seconds, until the other copy has it. With Bell, a terminal whose copy was killed had each offer from the other one at most 0.12 seconds late.
- **How late.** Bell's offers came 4 ms after the cab had recorded them, as the median, and 0.12 seconds at most, or 0.21 when the database's connections were cut. An offer that is recorded just before the database stops can come only once it is back: Look's after 11.9 seconds, and Bell's, in the second run, after 10.8. Look's came after half a second, and 1.1 at most. This is one PC, so a phone's network comes on top.

**Where it goes wrong, it says nothing.** A terminal without pings waits for ever on a dead connection. A handler that loads something before it returns its stream gives an empty one that ends well while the database is away, because of the retry rule that Fleet has. A copy with an open stream takes 30 seconds to stop. All three have a cure, below.

**Against what was read or measured before:**

- *Wolverine's docs:* `docs/guide/grpc/streaming.md`, line 305 at `V7.4.3`, says that "an exception thrown **before** the first `yield return` surfaces on the client". With a retry rule that matches, it doesn't for a handler that fails before it returns its stream.
- *The research note and spikes 1 and 5:* no contradiction. Spike 1's finding, that a call which carries the actor's own message runs beside the mailbox, holds for streams too. The note's "Neither set of pages mentions the other", on actors and gRPC, is out of date: Wolverine's `docs/guide/grpc/handlers.md` now has "gRPC and actors".

## For the model

Nothing changes until Erik rules that Fleet gets a stream. If it does, this is what the measurements support.

**The shape: Bell, with a cursor.** Look lost nothing either, and is simpler, but it is no sooner than a terminal that asks once a second. Told can't be mended by a setting: it works only while the cab and the stream are in the same copy, and nothing says when they aren't. For nothing to be lost, Bell needs all of these:

- **The cursor.** It is what made up for every kill, stop and tunnel. No signal did.
- **The ear before the first read,** so that nothing falls between the two.
- **A look every 5 seconds without a ring,** and one for every open stream when the listening connection comes back. A `NOTIFY` sent while nobody listens is gone.
- **`notify offers, '<cab id>'` on the cab's own Marten session.** `select pg_notify(…)` breaks the cab's save (draft 3).
- **A handler that is one iterator,** and loads nothing before it returns its stream. Fleet has a retry rule for `NpgsqlException`, and with it a handler that loads first tells the driver "nothing for you" while the database is away (draft 1).

**What it costs beside asking once a second.** The gain is time: 4 ms and not half a second, and at most 0.12 seconds and not a second. It isn't fewer reads, once the cabs drive. A cab that sends a position each second rings its own bell each second, so Bell then reads as often as Look, and as often as today's terminals ask. A bell that rings only for what a terminal shows would save those reads; that was not tried. Each copy keeps one connection to PostgreSQL that listens, and each stream takes about 40 KB of memory. Marten's own signal is no way round the cab's `NOTIFY`: it names no cab, so every save wakes every stream, 27,050 reads a second with 200 terminals.

**The screen, not each offer.** An event is true when it is recorded, and a driver needs what is true now. After 40 seconds away Bell sent offers that were already over, showed a withdrawn one as open, and said nothing when an open one ran out. The screen was right each time. It also needs no cursor, since what it sends each time is the whole of it, and nothing is lost that the driver could still use. Its projection has to be saved with the cab's events, as Fleet's `TerminalScreen` already is. The run on Erik's PC tried it only where nothing was stopped. The second run took it through 2 kills, 2 clean stops and 2 cuts of every connection: no terminal's screen ever went back to an older offer, and each showed the cab's last one at the end. A new offer showed after 5 to 7 ms, as the median, and 0.21 s at most.

**What each side needs:**

- **A terminal:**
  - Pings every 5 seconds, and an answer within 5. Without them it can wait for ever on a dead connection. With them it knows after 10 to 12 seconds.
  - A new stream after every end, also one that ended well, with a short wait before it.
  - The time until which an offer holds, by Fleet's clock, since nothing comes when it runs out, unless the stream carries the screen.
- **A copy of Fleet:**
  - Pings of its own, or it keeps the streams of terminals that are gone, for as long as it runs or until TCP gives up.
  - Streams that end on `IHostApplicationLifetime.ApplicationStopping`. Otherwise a stop takes 30 seconds.
  - `HostOptions.ShutdownTimeout` of a few seconds, for a stream that forgets to end. With 5 seconds the copy was gone after 5.1 seconds.
  - A log filter, or each terminal that closes its stream leaves a warning with a stack trace (draft 4).
- **The AppHost:** Those settings are Fleet's own. The AppHost has to give a terminal Fleet's `grpc` address, which speaks only HTTP/2. That is one address for both copies, with Aspire's proxy behind it, where the terminals here knew both. Whether a new stream then gets to the copy that is left, whether pings go through, and how long Aspire's own stop waits for a copy with an open stream, was not measured.

**What a stream still can't tell a driver:**

- **That their cab is silent.** For about 5 seconds after a kill, the cab records nothing. The stream at the other copy stays open and says nothing, as it does when there is no offer.
- **That the line is dead,** until the ping's answer is missing. An offer holds for 30 seconds, and 10 to 12 of them can be gone.
- **Whether a yes counted.** The answer goes the other way, as a call of its own, and what the cab made of it shows only in the next screen.

## For JasperFx

Five drafted, and none opened. On 2026-12-27 a search of the open and closed issues and pull requests of JasperFx/wolverine and JasperFx/marten found none of them open or mended. The code behind 1, 2 and 4 and the page behind 5 are the same on Wolverine's `main`, at `fc073e5`, as at `V7.4.3`, and the repros for 1, 2, 4 and 5 print the same on it. Each repro runs by itself in `repro/`, with `dotnet run --file <name>`. Those for 2 and 3 need Docker, and the others no database.

### 1. JasperFx/wolverine: a streaming handler that fails before it returns its stream gives an empty one, when a retry rule matches

> With WolverineFx 7.4.3, take a handler that loads something and then returns an `IAsyncEnumerable<T>`, and a rule such as `opts.OnException<TimeoutException>().RetryTimes(3)`. When the load fails, `IMessageBus.StreamAsync<T>()` ends well with no items. The handler isn't run again, and the caller gets no error, over gRPC either. A client can't tell that from a stream with nothing in it. Without the rule the caller gets the exception. `InvokeAsync<T>()` with the same rule runs the handler again and answers.
>
> `Executor.StreamCoreAsync` and `TracingExecutor`'s own copy of it await `InvokeAsync(context, cancellation)` and don't look at the `InvokeResult` that comes back. With a rule that matches, that is `TryAgain`. `envelope.Response` is then null, and the method takes the `stream == null` branch, sets the span to `Ok` and ends. `InvokeInlineAsync` has the loop that is missing here: `while (await InvokeAsync(context, cancellation) == InvokeResult.TryAgain) envelope.Attempts++;`.
>
> Suggested: the same loop, since nothing has been sent to the caller yet, and an exception when there is still no stream after it. `docs/guide/grpc/streaming.md` says that an exception before the first `yield return` "surfaces on the client", which holds only for a handler that is one iterator, or with no rule that matches.
>
> Repro: `empty-stream.cs`.

```text
With no rule:
  StreamAsync, fails once : the caller's call threw TimeoutException; the handler ran 1 time(s)
  InvokeAsync, fails once : the caller's call threw TimeoutException; the handler ran 1 time(s)
With OnException<TimeoutException>().RetryTimes(3):
  StreamAsync, fails once : the caller's call ended well, with 0 of 3 items; the handler ran 1 time(s)
  InvokeAsync, fails once : the caller's call answered 3; the handler ran 2 time(s)
```

### 2. JasperFx/wolverine: an event-sourced actor that returns `IAsyncEnumerable<T>` has the stream itself appended as an event

> With WolverineFx.Actors and WolverineFx.Marten 7.4.3, an `EventSourcedActor` has a handler `IAsyncEnumerable<int> Handle(CountFrom command)`, and a caller asks for `bus.StreamAsync<int>(new CountFrom(id))`. The generated code calls `eventStream.AppendOne(outgoing1)` with the enumerable. The caller gets `NotSupportedException`, "The type 'Counter+<Handle>d__5' can only be serialized using async serialization methods", which names neither the actor nor the rule it broke. With a retry rule that matches, issue 1 turns that into an empty stream with no error at all.
>
> `EventSourcedSagaReturnActionSource.Build` takes only `IAsyncEnumerable<object>` as a list of events. Any other `IAsyncEnumerable<T>` falls through to the last line, which takes the value for one event.
>
> Suggested: refuse it when the code is generated, with a message that names the handler. An actor can't well hold a stream open anyway, since a stream runs beside its mailbox. "gRPC and actors" in `docs/guide/grpc/handlers.md` could say so too. It tells a caller who needs the outcome to have the actor publish it, and not how that gets to the node that holds the caller's stream.
>
> Repro: `stream-from-an-actor.cs`.

```text
The caller got NotSupportedException: The type 'Counter+<Handle>d__5' can only be serialized using async serialization methods. Path: $.
Events saved: 1, the start's among them
```

### 3. JasperFx/marten: `QueueSqlCommand` with SQL that returns a row can hide a failed concurrency check

> With Marten 10.7.0, SQL that is queued with `session.QueueSqlCommand` and returns a row shifts every answer after it in the batch by one. The next command reads that row as its own answer. Two things come of it:
>
> - **A lost write that nobody hears of.** Queue `select 1`, or `select pg_notify('offers', 'cab 12')`, and then store a document with optimistic concurrency that another session has changed meanwhile. `SaveChangesAsync` gives no error, and the document keeps the other session's value. Without the queued SQL, with `notify offers, 'cab 12'`, or with the select queued after the `Store`, it throws the `ConcurrencyException` that it should.
> - **A save that fails for no visible reason.** `select pg_notify(…)` beside an appended event and an inline snapshot gives `InvalidCastException: Reading as 'System.Int64' is not supported for fields having DataTypeName 'void'`. The error names neither the statement nor the snapshot.
>
> #5210 was the same mistake in Marten's own signal, mended by #5214, and #5219 added a test that holds Marten's own operations to it. SQL that a caller queues can't be held to it by a test.
>
> The cause is known in the code. The remarks on Weasel's `QueuedSqlOperation` say that queued SQL which returns rows would misalign every operation after it, and that its own batch executor refuses it with a `SurplusResultSetsException`. Marten's `OperationPage` doesn't refuse it, on `master` at `7276813` either. Marten's `docs/documents/storing.md` warns of it for an operation that one writes oneself, and no page says it of `QueueSqlCommand`.
>
> Suggested: refuse it in Marten too, since the lost write gives no sign, with an error that names the statement, and say in `docs/documents/execute-custom-sql.md` that a queued statement must not return a row. `docs/configuration/storeoptions.md` speaks of "a guard function queued with `QueueSqlCommand`", which is a select of a function as well.
>
> Repro: `queued-select.cs`.

```text
A document that another session has changed, so that its save has to fail:
  notify offers, 'cab 12', queued before the Store: ConcurrencyException, and the document says "the other's"
  select pg_notify('offers', 'cab 12'), queued before the Store: no error, and the document says "the other's"
  select 1, queued before the Store: no error, and the document says "the other's"
  select 1, queued after the Store: ConcurrencyException, and the document says "the other's"
An appended event with an inline snapshot:
  notify offers, 'cab 12': saved
    the stream now has 2 of 2 events
  select pg_notify('offers', 'cab 12'): InvalidCastException: Reading as 'System.Int64' is not supported for fields having DataTypeName 'void'.
    the stream now has 1 of 2 events
  select 1: saved
    the stream now has 2 of 2 events
```

### 4. JasperFx/wolverine: a client that closes its own gRPC stream leaves a warning with a stack trace

> With WolverineFx.Grpc 7.4.3, a client that opens a server stream and later cancels it, which is how such a stream normally ends, makes the server log a warning with a full stack trace: "Mapped System.OperationCanceledException thrown by /spike07.DriverTerminal/Bell to gRPC status Cancelled". A service with many clients that come and go fills its log with them, and a real failure is lost among them.
>
> `WolverineGrpcExceptionInterceptor.Translate` logs every exception as a warning. Suggested: when the exception is an `OperationCanceledException` and `context.CancellationToken` is cancelled, log it at `Debug` or `Information`, without the exception. The span's `Error` status for such an end is documented in `docs/guide/grpc/streaming.md`, so it is no part of this. It does count each ordinary close as a failed trace.
>
> Repro: `open-stream.cs`, its first part.

### 5. JasperFx/wolverine, docs: what a server stream that stays open needs

> `docs/guide/grpc/streaming.md` covers a stream that ends by itself. For one that stays open, for a terminal or a dashboard, three things are missing, and each fails without an error:
>
> - **A host that stops waits for its open streams,** for 30 seconds by .NET's default, and goes on handling its messages and its actors meanwhile. The handler's token isn't cancelled by the stop. A stream has to end on `IHostApplicationLifetime.ApplicationStopping` by itself. In the repro `StopAsync` takes 30.0 s.
> - **Neither side notices a dead connection without HTTP/2 pings.** Those are `KeepAlivePingDelay` and `KeepAlivePingTimeout`, on the client's `SocketsHttpHandler` and on Kestrel's `Http2` limits, and both are off by default.
> - **A stream resumes only if its request says from where.** The example could carry a cursor.
>
> Repro: `open-stream.cs`, its second part.

## Posts

None yet.
