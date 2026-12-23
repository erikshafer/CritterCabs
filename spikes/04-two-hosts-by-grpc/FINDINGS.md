# Spike 4: two services in one spec run

*Measured on 2026-12-22 (US Central) on Erik's PC, with WolverineFx 7.3.0, Marten 10.5.0, Alba 9.0.1, Bobcat 1.5.2, TUnit 1.95.9, SDK 11.0.101 and `postgres:19.0`. The caller holds the cab, an `EventSourcedActor`. The other service holds the ride. Each is one node with its own schemas.*

## Question

Can two hosts started with Alba in one spec run call each other by gRPC?

## Built

Two services, `Caller` and `Other`, each a web app with its own `Program.cs`. `Contracts` holds the code-first contracts. `Specs` is a TUnit project of 147 specs on `WolverineSpec` and `[BobcatScenario]`. A spec that fails is a measurement.

- **A, in memory.** Both services start with `AlbaHost.For<T>`. Each typed client's channel gets the other host's test server as its handler.
- **B, over a connection.** The same services start on Kestrel, each on a port of `127.0.0.1` that the system picks, over HTTP/2 without TLS.

Each spec has a pair of hosts of its own. Run it from the repo root, with Docker running. It takes about 50 seconds:

```sh
dotnet test --project spikes/04-two-hosts-by-grpc/Specs
```

`BOBCAT_SPEC_CONSOLE_FILE=<file>` writes the rendered specifications to a file. The repro is `repro/handled.cs`.

**What a shape needs, all of it set from the specs** (`Specs/Pairs.cs`). No service's `Program.cs` or handler knows of a shape.

| Shape | Needs |
|---|---|
| Both | A schema and a connection string by `UseSetting`. A database for each pair, which is for speed only (see measure 7) |
| A | `services.Configure<WolverineGrpcCodeFirstClientOptions>(typeof(TContract).FullName!, …)`, which sets the channel's `HttpHandler` to the other host's `Server.CreateHandler()`. It is looked up on the client's first call, so either host can start first |
| B | `JasperFxEnvironment.AutoStartHost = true`. A `WebApplicationFactory<T>` with `UseKestrel`, on port 0, with `HttpProtocols.Http2`. Each service's address put into the other's configuration once both have started |

## Measured

147 specs, each with a pair of hosts of its own: 126 pass and 21 fail, in 22 of the 23 repeated runs and in the run reported here. They print 160 lines. The 21 are measurements:

| Failing specs | How many | Why |
|---|---|---|
| `the_other_service_handles_the_call` | 6, in A and B | `ThenHandled<T>(by)` does not see a call (issue 2) |
| `a_ride_is_offered_while_the_other_service_is_down` | 12, in A | The work is never done (measure 4) |
| `a_ride_is_offered` | 3, in B | Kestrel's default protocols refuse gRPC without TLS (measure 3) |

What follows holds for every repeat of the 23 runs, 69 of each, unless it says otherwise.

### 1. One slice across two services

A and B gave the same answers to every step, in every repeat. Without `AlsoTrack`, the other service had already written its second event when the act ended in 5 of 138 repeats. That is a race, and nothing to rely on.

| | Only the caller tracked | With `AlsoTrack(other)` |
|---|---|---|
| The act waits for | The cab, the call, and the outcome back at the cab | The same, and the message that the other service's handler cascades |
| `ThenEvents(RideAccepted)` | passes | passes |
| `ThenEvents(RideAccepted, RideSettled)` | fails: the outcome is a message of its own, so its event is not the act's | fails |
| `ThenCaused<RideSettled>` | passes | passes |
| `ThenCaused<CabAssigned>`, the other service's event | fails | passes |
| `ThenMessageSent<AssignCab>`, the call | fails: a call is not a sent message | fails |
| `ThenHandled<AssignCab>()` | fails | passes |
| **`ThenHandled<AssignCab>("other")`** | fails | **fails, though the other service handled it** |
| `ThenHandled<TellCustomer>("other")`, the cascaded message | fails | passes |

The spec reads and arranges the other service's store with a second `WolverineScenario`, made on the other host. Its `GivenEvents`, `ThenEventsOn` and `ThenAggregate` are recorded in the same specification. This is measure 1's, rendered by Bobcat:

```text
Feature: One slice across two services, in memory
══════════════════════════════════════════════════

  an offered ride is assigned to the cab (repeat: 1) OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded ShiftStarted(CabId: #Cab, Driver: "Ann") (157ms)
    ✓ And   the Ride stream has already recorded RideRequested(RideId: #Ride, Customer: "Bo") (101ms)
    ✓ When  OfferRide(CabId: #Cab, RideId: #Ride) is received (952ms)
    ✓ Then  RideAccepted is emitted (9ms)
╭───┬──────────────┬────────────────────────────┬─────────╮
│ # │ event        │ values                     │ Verdict │
├───┼──────────────┼────────────────────────────┼─────────┤
│ 1 │ RideAccepted │ CabId: #Cab, RideId: #Ride │   OK    │
╰───┴──────────────┴────────────────────────────┴─────────╯
    ✓ And   AskForRide(CabId: #Cab, RideId: #Ride) is sent (3ms)
        ✓ CabId: fa7f46f6-3684-43ce-bbd8-59ed987647f7
        ✓ RideId: 27d2a4a1-b39f-4551-ac18-f9bd98534c33
    ✓ And   AskForRide is handled by caller (1ms)
        ✓ handled: yes
    ✓ And   AssignCab is handled (3ms)
        ✓ handled: yes
    ✓ And   CabAssigned, CustomerTold are emitted on the Ride stream #Ride after version 1 (6ms)
╭───┬──────────────┬────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                 │ Verdict │
├───┼──────────────┼────────────────────────────────────────┼─────────┤
│ 1 │ CabAssigned  │ RideId: #Ride, CabId: #Cab, Driver: "" │   OK    │
│ 2 │ CustomerTold │ RideId: #Ride                          │   OK    │
╰───┴──────────────┴────────────────────────────────────────┴─────────╯
    ✓ And   the Ride #Ride matches (10ms)
╭───┬───────┬─────────╮
│ # │ CabId │ Verdict │
├───┼───────┼─────────┤
│ 1 │ #Cab  │   OK    │
╰───┴───────┴─────────╯
    ✓ And   RideAnswer is handled by caller
        ✓ handled: yes
    ✓ And   RideAccepted, RideSettled are emitted on the Cab stream #Cab after version 1 (2ms)
╭───┬──────────────┬────────────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                         │ Verdict │
├───┼──────────────┼────────────────────────────────────────────────┼─────────┤
│ 1 │ RideAccepted │ CabId: #Cab, RideId: #Ride                     │   OK    │
│ 2 │ RideSettled  │ CabId: #Cab, RideId: #Ride, Answer: "assigned" │   OK    │
╰───┴──────────────┴────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 19, Wrongs: 0, Errors: 0
  Duration: 1294ms (steps 1244ms)
```

### 2. Each calls the other

- **(a)** The other service calls the caller back inside the first call. It works in A and B, with either host started first.
- **(b)** The other service starts a call of its own, which the caller acknowledges, and it sends the cab a message. That message comes through the cab's queue, in A and B. The act is on the other service, so it needs `AlsoTrack(caller)`. Without it the act ends before the cab has its event.

### 3. Failures the caller sees

| Failure | A | B | The handler was told to stop |
|---|---|---|---|
| Refused, with a subclass of `InvalidOperationException` | `InvalidOperationException` (`FailedPrecondition`) | the same | |
| Refused, with a subclass of `Exception` | `RpcException` (`Internal`), with the message as its detail | the same | |
| Not found | `KeyNotFoundException` (`NotFound`) | the same | |
| The caller cancels | `OperationCanceledException` (`Cancelled`) | the same | yes, in both |
| **The deadline passes** | **It varies: `OperationCanceledException` (`Cancelled`) in 40 of 69, `RpcException` (`Internal`, "The application reset the request") in 29** | **`TimeoutException` (`DeadlineExceeded`)** | yes, in both |
| **The other service's Kestrel has its default protocols** | **cannot be shown: every spec passes** | **`RpcException` (`Internal`), `HTTP_1_1_REQUIRED`** | the call never arrives |

The caller sees the domain exception's base type, never the type that the handler threw.

**What a refused call looks like to the steps.** With `AlsoTrack(other)` and a handler that threw, `ThenHandled<AssignCab>()` passes. Its documentation says that it means "handled successfully". The records hold no exception.

### 4. An outage

The other service is stopped, and a new host for it starts 2 seconds later. The caller tries again only on `Unavailable`, for up to 8 seconds.

| Shape | While it is down, the caller sees | Is the work done? |
|---|---|---|
| **A** | `RpcException` (`Internal`), with an `ObjectDisposedException` in its detail. Not tried again | **No.** The client keeps the stopped host's handler |
| A, with the host looked up on each call | The same | No. The first call fails as `Internal`, so there is no second |
| A, looked up on each call, and refusing while the host is down | `RpcException` (`Unavailable`) | Yes |
| **B** | `RpcException` (`Unavailable`), three times. If the client had not called before: the same in 29 of 69, and nothing at all in 40 | **Yes**, on the same port, by the same client |

So the smallest change that brings A to the new host is a handler of our own. It looks the host up on each call, and throws an `HttpRequestException` with a `SocketException` (`ConnectionRefused`) inside while there is none. That is `InMemoryRefusing` in `Pairs.cs`. It then shows what we wrote into it, and not what a connection does.

On Windows, a connection to a closed port of `127.0.0.1` takes 2.0 seconds to be refused (timed apart from the specs, three times). That is as long as the outage. It would explain the repeats of B that saw nothing: the first connection was still being tried when the new host came up. All 40 were in the parallel runs. One at a time, all 9 saw `Unavailable`.

### 5. What crosses with a call

| | A | B |
|---|---|---|
| Correlation id | the same, and the act's | the same, and the act's |
| Trace id | **different** | the same |
| Idempotency key | the same | the same |
| A second call with the same key | the work is done once, and its caller sees `RpcException` (`AlreadyExists`) | the same |

### 6. An act by HTTP, in A

The act waits for the caller's whole chain, and with `AlsoTrack(other)` for the other service's as well. The steps read differently from measure 1: every event counts as the act's own, so `ThenEvents(RideAccepted)` fails and `ThenCaused` is the step to use.

### 7. What a pair costs

| Median (lowest to highest), ms | A | B |
|---|---|---|
| Start a pair, nothing else running, in a parallel run | 776 (707 to 883) | 822 (734 to 926) |
| Start a pair, one spec at a time | 779 (694 to 983) | 763 (690 to 1028) |
| Start the first pair of its shape, one spec at a time | 2268 (2229 to 2431), the first pair of the run | 852 (825 to 887) |
| Start a pair among the others, in a parallel run | 8729 (7873 to 9954) | 8815 (7696 to 9641) |
| Stop a pair at rest, for each host | 8 to 47 | 9 to 51 |

Either order of stopping works, at rest and during a call. None hung, and none failed a spec. Stopping during a call that takes 3 seconds:

| Stopped first | A | B |
|---|---|---|
| The caller | It waits for the call, 3.0 to 3.5 s, and gets its answer | The same |
| **The other service** | It stops at once, within 0.23 s. **The caller sees `RpcException` (`Unknown`)**, though the work still finishes | It finishes the call first, 3.3 to 4.0 s, and **the caller gets its answer** |

In the lines below, "pair 16 of the run" counts the pairs as TUnit made them, not as they started.

### 8. The whole run, repeated

| | Runs | Runs that pass every spec that passed on the first | Time for the command |
|---|---|---|---|
| In parallel | 20 | 19 | 50.5 to 52.8 s |
| One spec at a time | 3 | 3 | 304 to 320 s |

The 21 specs that fail are the same in every run. One other spec failed once, in the eighth run: `a_pair_is_stopped(3, False)`, in A. Its other service could not start, because a connection to PostgreSQL failed with "Only one usage of each socket address (protocol/network address/port) is normally permitted". No call had been made.

That is Windows with no local port to give, most likely, and it is not about the shape. One run raised the PC's count of closed connections still held (`TIME_WAIT`) from about 950 to about 4,000, of 16,384 ports, and seven runs had gone before that failure without a pause. The count was taken after the 23 runs, so the cause is inferred and not seen. A suite that runs once does not come near it.

### Every line of one run

This run is the one in the report's check 4. The lines are sorted.

```text
1 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2101 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2215 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2209 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2535 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2306 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2569 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2374 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2577 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1741 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2060 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1783 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1813 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
2 | A | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | A, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | A, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
2 | B | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | B, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | B, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | B, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
3 | A, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, deadline passes | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, deadline passes | 2 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, deadline passes | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | A, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | A, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | A, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, Kestrel's default protocols | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
3 | B, Kestrel's default protocols | 2 | the caller saw RpcException (Unavailable), RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
3 | B, Kestrel's default protocols | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
3 | B, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, deadline passes | 1 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | B, deadline passes | 2 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | B, deadline passes | 3 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | B, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | B, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | B, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | B, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
4 | A | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2536 ms
4 | A | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2943 ms
4 | A | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2754 ms
4 | A, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3861 ms
4 | A, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3165 ms
4 | A, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3176 ms
4 | A, host looked up on each call | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2934 ms
4 | A, host looked up on each call | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2869 ms
4 | A, host looked up on each call | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2748 ms
4 | A, host looked up on each call, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3377 ms
4 | A, host looked up on each call, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3023 ms
4 | A, host looked up on each call, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3030 ms
4 | A, host looked up on each call, refusing while it is down | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4919 ms
4 | A, host looked up on each call, refusing while it is down | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5011 ms
4 | A, host looked up on each call, refusing while it is down | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4870 ms
4 | A, host looked up on each call, refusing while it is down, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4612 ms
4 | A, host looked up on each call, refusing while it is down, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5085 ms
4 | A, host looked up on each call, refusing while it is down, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4772 ms
4 | B | 1 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2890 ms
4 | B | 2 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 3060 ms
4 | B | 3 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 3122 ms
4 | B, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4349 ms
4 | B, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4549 ms
4 | B, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4800 ms
5 | A | 1 | correlation id the same, and the act's; trace id different (eb56ee23597525bf4e18635b11ad6a33 at the caller, 5bdeb9b12da9396fd1d83d71fdbd2f32 at the other service); key the same
5 | A | 2 | correlation id the same, and the act's; trace id different (4ab9dc6f69b37643fb500a45bf32ceb4 at the caller, bb50ce2b1bc577e61b50337890fdb11b at the other service); key the same
5 | A | 3 | correlation id the same, and the act's; trace id different (e38ba3928829c976b8b58125584d3c47 at the caller, 0443d4e57001f02237a3b5f5b08b0f0f at the other service); key the same
5 | A, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B | 1 | correlation id the same, and the act's; trace id the same; key the same
5 | B | 2 | correlation id the same, and the act's; trace id the same; key the same
5 | B | 3 | correlation id the same, and the act's; trace id the same; key the same
5 | B, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
6 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
6 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
6 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
6 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
6 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
6 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7 | A, caller stopped first | 1 | started in 735 ms as pair 10 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 10 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 2 | started in 756 ms as pair 56 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 10 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 3 | started in 807 ms as pair 95 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 13 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 1 | started in 8494 ms as pair 6 of the run, 29 others starting; caller stopped in 3353 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 2 | started in 8348 ms as pair 54 of the run, 43 others starting; caller stopped in 3414 ms, then other service stopped in 245 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 3 | started in 8647 ms as pair 90 of the run, 10 others starting; caller stopped in 3358 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
7 | A, during a call, other service stopped first | 1 | started in 8488 ms as pair 91 of the run, 32 others starting; other service stopped in 89 ms, then caller stopped in 3259 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 2 | started in 8528 ms as pair 101 of the run, 30 others starting; other service stopped in 89 ms, then caller stopped in 3201 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 3 | started in 8546 ms as pair 109 of the run, 26 others starting; other service stopped in 89 ms, then caller stopped in 3201 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, first pair of this shape | 1 | started in 8488 ms as pair 91 of the run, 32 others starting; other service stopped in 89 ms, then caller stopped in 3259 ms
7 | A, host looked up on each call, first pair of this shape | 1 | started in 4681 ms as pair 102 of the run, 36 others starting; other service stopped in 298 ms, then caller stopped in 16 ms, then other service stopped in 12 ms
7 | A, host looked up on each call, refusing while it is down, first pair of this shape | 1 | started in 4707 ms as pair 110 of the run, 34 others starting; other service stopped in 239 ms, then caller stopped in 14 ms, then other service stopped in 265 ms
7 | A, other service started first, first pair of this shape | 1 | started in 8554 ms as pair 49 of the run, 19 others starting; caller stopped in 341 ms, then other service stopped in 230 ms
7 | A, other service stopped first | 1 | started in 746 ms as pair 99 of the run, 0 others starting; other service stopped in 12 ms, then caller stopped in 13 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 2 | started in 744 ms as pair 105 of the run, 0 others starting; other service stopped in 13 ms, then caller stopped in 14 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 3 | started in 759 ms as pair 108 of the run, 0 others starting; other service stopped in 13 ms, then caller stopped in 15 ms; the caller saw none; the other service's work: finished
7 | B, Kestrel's default protocols, first pair of this shape | 1 | started in 8350 ms as pair 20 of the run, 46 others starting; caller stopped in 127 ms, then other service stopped in 56 ms
7 | B, caller stopped first | 1 | started in 775 ms as pair 124 of the run, 0 others starting; caller stopped in 17 ms, then other service stopped in 11 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 2 | started in 792 ms as pair 129 of the run, 0 others starting; caller stopped in 17 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 3 | started in 790 ms as pair 134 of the run, 0 others starting; caller stopped in 15 ms, then other service stopped in 11 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 1 | started in 8548 ms as pair 125 of the run, 21 others starting; caller stopped in 3353 ms, then other service stopped in 310 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 2 | started in 8457 ms as pair 128 of the run, 38 others starting; caller stopped in 3350 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 3 | started in 8627 ms as pair 130 of the run, 2 others starting; caller stopped in 3398 ms, then other service stopped in 375 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 1 | started in 8637 ms as pair 133 of the run, 7 others starting; other service stopped in 3638 ms, then caller stopped in 378 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 2 | started in 8569 ms as pair 135 of the run, 31 others starting; other service stopped in 3651 ms, then caller stopped in 370 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 3 | started in 8480 ms as pair 137 of the run, 30 others starting; other service stopped in 3535 ms, then caller stopped in 405 ms; the caller saw none; the other service's work: finished
7 | B, first pair of this shape | 1 | started in 8227 ms as pair 42 of the run, 53 others starting; caller stopped in 363 ms, then other service stopped in 222 ms
7 | B, other service started first, first pair of this shape | 1 | started in 8478 ms as pair 39 of the run, 28 others starting; caller stopped in 150 ms, then other service stopped in 128 ms
7 | B, other service stopped first | 1 | started in 766 ms as pair 138 of the run, 0 others starting; other service stopped in 10 ms, then caller stopped in 15 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 2 | started in 758 ms as pair 142 of the run, 0 others starting; other service stopped in 15 ms, then caller stopped in 16 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 3 | started in 778 ms as pair 144 of the run, 0 others starting; other service stopped in 12 ms, then caller stopped in 20 ms; the caller saw none; the other service's work: finished
```

### Every spec of that run

126 passed, 21 failed, 0 skipped. In brackets: the repeat, and the variant where a spec has one.

| Class | Spec | Passed | Failed |
|---|---|---|---|
| `ByHttp` | `a_ride_is_offered_over_http` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `CallBackConnected` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackConnectedOtherFirst` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackInMemory` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackInMemoryOtherFirst` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CostConnected` | `a_pair_is_stopped` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `CostConnected` | `a_pair_is_stopped_during_a_call` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `CostInMemory` | `a_pair_is_stopped` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `CostInMemory` | `a_pair_is_stopped_during_a_call` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `DefaultProtocols` | `a_ride_is_offered` | - | (1) (2) (3) |
| `FailuresConnected` | `the_caller_cancels` | (1) (2) (3) | - |
| `FailuresConnected` | `the_deadline_passes` | (1) (2) (3) | - |
| `FailuresConnected` | `the_ride_is_cancelled` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `FailuresConnected` | `the_ride_is_closed` | (1) (2) (3) | - |
| `FailuresConnected` | `there_is_no_such_ride` | (1) (2) (3) | - |
| `FailuresInMemory` | `the_caller_cancels` | (1) (2) (3) | - |
| `FailuresInMemory` | `the_deadline_passes` | (1) (2) (3) | - |
| `FailuresInMemory` | `the_ride_is_cancelled` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `FailuresInMemory` | `the_ride_is_closed` | (1) (2) (3) | - |
| `FailuresInMemory` | `there_is_no_such_ride` | (1) (2) (3) | - |
| `OneSliceConnected` | `an_offered_ride_is_assigned_and_only_the_caller_is_tracked` | (1) (2) (3) | - |
| `OneSliceConnected` | `an_offered_ride_is_assigned_to_the_cab` | (1) (2) (3) | - |
| `OneSliceConnected` | `the_other_service_handles_the_call` | - | (1) (2) (3) |
| `OneSliceInMemory` | `an_offered_ride_is_assigned_and_only_the_caller_is_tracked` | (1) (2) (3) | - |
| `OneSliceInMemory` | `an_offered_ride_is_assigned_to_the_cab` | (1) (2) (3) | - |
| `OneSliceInMemory` | `the_other_service_handles_the_call` | - | (1) (2) (3) |
| `OutageConnected` | `a_ride_is_offered_while_the_other_service_is_down` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `OutageInMemory` | `a_ride_is_offered_while_the_other_service_is_down` | - | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) |
| `OutageInMemoryLookedUp` | `a_ride_is_offered_while_the_other_service_is_down` | - | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) |
| `OutageInMemoryRefusing` | `a_ride_is_offered_while_the_other_service_is_down` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `OwnCallConnected` | `a_cancelled_ride_is_lost_to_its_cab` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `OwnCallInMemory` | `a_cancelled_ride_is_lost_to_its_cab` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `WhatCrossesConnected` | `a_call_carries_its_ids` | (1) (2) (3) | - |
| `WhatCrossesConnected` | `a_ride_is_offered_twice` | (1) (2) (3) | - |
| `WhatCrossesInMemory` | `a_call_carries_its_ids` | (1) (2) (3) | - |
| `WhatCrossesInMemory` | `a_ride_is_offered_twice` | (1) (2) (3) | - |

## Finding

**Yes.** Two hosts started with Alba in one spec run call each other by gRPC, in both directions, one call inside another, and with either host started first. Nothing in the services changes for it.

**For a slice's specs the measurements support shape A, with a few specs in shape B beside them.** A and B agree on all that a slice states: which events each service appends, what is sent, the refusals, and the key. A is also the shape that Alba's `Scenario` works in, for an act by HTTP. It is not cheaper: a pair in B starts and stops as fast, and both gave the same result in every run but one, where the database could not be reached.

**What A hides,** and needs B or another kind of test:

- **Whether the services can speak to each other at all.** A has no port, address or protocol. With Kestrel's default protocols and no TLS every call fails in B, while every spec in A passes. This is the one place found where a spec in memory passes and the running services would fail.
- **A deadline.** A never gives `DeadlineExceeded`, and what it gives varies from run to run.
- **An outage.** A gives `Internal`, where a connection gives `Unavailable`. So a retry policy cannot be specified in A without a handler that plays the outage.
- **A stop during a call.** In A the other service stops at once and the caller sees `Unknown`. In B it finishes the call first, and the caller gets its answer.
- **The trace id.** It does not cross in A.

**Where repeats disagree.** The deadline in A, and a first call into an outage in B, as measures 3 and 4 say. In B with Kestrel's default protocols, 7 of 69 repeats saw one `Unavailable` before the `Internal`. Apart from the race in measure 1, which measure 6 also saw (3 of 69), no step gave a different answer in another repeat.

Not measured in either shape: two processes, TLS, and a network between them. In B both services still run in one process.

## For the model

**What a spec that spans two services can state with Bobcat's steps:**

- Given events in either service's store, When a message or an HTTP request, and Then events in either store.
- That the caller sent a message, handled it, or dead-lettered it.
- That a call was refused, by the event that the refusal leads to at the cab.

**What it needs of our own:**

- A base class that starts the pair, makes the second `WolverineScenario`, and keeps spike 3's `[After(Test)]` hook.
- `AlsoTrack(other)` in every such spec. Without it the act does not wait for what the other service does after it has answered.
- **Something other than `ThenHandled` for a call**, in either form, until the two issues below are fixed. One form fails when the call worked, and the other passes when it was refused. The other service's events can say it instead, with `Other.ThenEventsOn<Ride>(id, afterVersion, …)`.

**For the services:**

- Each needs a Kestrel endpoint set to HTTP/2 for gRPC, unless it has TLS. The default does not work, and only a spec over a connection guards it. Such a spec must start the service on the Kestrel settings it will really run with. This spike's B sets the protocol from the specs, so it would hide a service that lacks it.
- A refusal that the caller must tell apart from a fault needs an exception that Wolverine's table maps, such as a subclass of `InvalidOperationException`. Any other arrives as `Internal`.
- The caller's retry policy must name what it tries again: a deadline that passed arrives as `TimeoutException`, and an outage as `RpcException` with `Unavailable`.
- A repeat of a claimed key arrives as `AlreadyExists`, and the caller's handler must read it as done.

**For the specs' speed:** give each pair its own database in the one container. Marten and Wolverine each take one advisory lock for their migrations, per database and whatever the schema, so pairs that start together in one database start one after another. The run took 72 seconds that way, and 46 with a database for each pair (one run of each, before the last specs were added).

## For JasperFx

Drafted, and neither of them opened. A search of JasperFx/wolverine's open and closed issues on 2026-12-22 found neither. The code is the same on its `main` at `81afd1630`. Both are shown by `repro/handled.cs`, which needs no database. Its last two lines are the same message through a queue, for comparison. It printed:

```text
Works: records: ExecutionStarted (exception: none), ExecutionFinished (exception: none)
Works: ThenHandled<Works>() passes; ThenHandled<Works>("other") fails
Throws: records: ExecutionStarted (exception: none), ExecutionFinished (exception: none)
Throws: ThenHandled<Throws>() passes; ThenHandled<Throws>("other") fails
Throws: records: Sent (exception: none), Received (exception: none), ExecutionStarted (exception: none), ExecutionFinished (exception: none), MovedToErrorQueue (exception: InvalidOperationException)
Throws: ThenHandled<Throws>() fails; ThenHandled<Throws>("other") fails
```

**Checked again on WolverineFx 7.4.0 and 7.4.1,** each with Marten 10.6.0, which they need. This was done outside the repo, and no pin moved. The repro prints the same six lines on both. All 147 specs ran once on each: the same 126 pass and the same 21 fail, and no line holds an answer that 7.3.0 had not given. The code behind both issues is unchanged at `V7.4.1`. In `docs/guide/testing-with-bobcat.md` the lines named below have moved down by 10, to 504 and 665, and say the same.

### 1. JasperFx/wolverine: `ThenHandled<T>()` passes when the handler of an invoked message threw

> With WolverineFx.Bobcat 7.3.0, a message is invoked with `InvokeAsync`, its handler throws, and the code that invoked it catches the exception. `ThenHandled<T>()` passes, and the guide says that it means "handled successfully" and "at least one execution completed without an exception". The same happens to a gRPC call that the other service refuses, since a gRPC service invokes. A specification can be green over a handler that failed.
>
> The cause looks like `WolverineRuntime.ExecutionFinished(Envelope, Exception, double)` in `WolverineRuntime.Tracking.cs`. It is given the exception, and records `ExecutionFinished` in the tracked session without it. `WolverineScenario.successesOf` then counts an `ExecutionFinished` record with no exception as a success. The same message through a queue is not affected: its move to the error queue is a record with the exception, and the step fails as it should.
>
> Expected: the record carries the exception, and `ThenHandled<T>()` fails. Repro attached, `Throws`.

### 2. JasperFx/wolverine: `ThenHandled<T>(by)` fails for an invoked message that was handled

> With WolverineFx.Bobcat 7.3.0 and `AlsoTrack(other)`, a gRPC call is handled in the service `other`. `ThenHandled<T>()` passes and `ThenHandled<T>("other")` fails, with "it ran once and no attempt succeeded". The tracked records are `ExecutionStarted` and `ExecutionFinished`, both by `other`.
>
> The cause looks like `WolverineScenario.succeededIn`, which counts only `MessageSucceeded`. An invoked message has no such record, and `successesOf`, behind `ThenHandled<T>()`, allows for that. If `succeededIn` is changed to count `ExecutionFinished` as well, it needs the fix of the first issue, or it will pass for a call that was refused.
>
> Expected: `ThenHandled<T>(by)` passes for a message that was invoked in that service. Repro attached, `Works`.

### Lines in the documentation

At Wolverine's `V7.3.0`:

- **`docs/guide/testing-with-bobcat.md`, line 494**, "At least one execution completed without an exception": contradicted for an invoked message, by issue 1.
- **The same guide, line 655**, "a `T` was (not) handled in that service": contradicted for an invoked message, by issue 2.
- **The same guide, lines 328 to 338**, on an act by HTTP without WolverineFx.Bobcat.Http: they hold, and measure 6 shows them.
- **`docs/guide/grpc/handlers.md`, lines 370 to 375**, which say that the trace id does not cross on the test server: they hold. The deadline's status and the stop during a call differ there too, and the guide does not say so.
- **`docs/guide/grpc/client.md`, lines 155 to 165**, the table of exceptions: it holds in B. In A `DeadlineExceeded` never arrives. That is the test server's doing, and not Wolverine's.
- **Alba's guide** does not mention gRPC or `Server.CreateHandler()` for a second app, except for an identity server in `docs/guide/security.md`. A gap, and not a fault.
- **`docs/research/wolverine-7-actors-sagas-grpc.md`** is not contradicted. Its line 40 says that the typed client maps `RpcException` to typed exceptions. That needs a limit: `Unavailable`, `Internal`, `Unknown` and `AlreadyExists` stay an `RpcException`.

## Posts

None yet.
