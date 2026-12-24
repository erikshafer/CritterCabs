# Spike 6: `.proto` contracts

*Measured on 2026-12-23 (US Central) on Erik's PC, with WolverineFx 7.4.1, Marten 10.6.0, Grpc.Tools 2.86.0, Alba 9.0.1, Bobcat 1.5.2, TUnit 1.95.9, SDK 11.0.101 and `postgres:19.0`. WolverineFx.Grpc brings Google.Protobuf 3.31.1 and the Grpc.Net packages at 2.76.0. The caller holds the cab, an `EventSourcedActor`. The other service holds the ride. Each is one node with its own schemas.*

## Question

Do spike 1's call into the cab and spike 4's two services in one spec run still work with `.proto` contracts? The weight is on what changes, and on what is lost without an error.

## Built

Spike 4's four projects, with their contracts moved to `.proto` files, and spike 1's call into the cab added to the caller. `Contracts` compiles the `.proto` files once. `Specs` is a TUnit project of 216 specs on `WolverineSpec` and `[BobcatScenario]`. A spec that fails is a measurement. Run it from the repo root, with Docker running. It takes about 45 seconds:

```sh
dotnet test --project spikes/06-proto-contracts/Specs
```

| Shape | What it is |
|---|---|
| Hand over | An empty proto stub. Wolverine generates the service, and a handler of its own answers and cascades the cab's message |
| Send | A service class written by hand over the generated base class. It sends the cab's message and answers |
| In memory | Spike 4's shape A. Both hosts start with Alba, and each client gets the other's test server |
| Connected | Spike 4's shape B. Both run on Kestrel, on free ports of `127.0.0.1`, over HTTP/2 without TLS |

The call into the cab is made over a real connection, by a plain client of the `.proto` file.

**Every change that the move from spikes 1 and 4 needed:**

| Where | Change |
|---|---|
| Contracts | Interfaces and classes became `.proto` files. `Contracts.csproj` got Grpc.Tools, with `PrivateAssets="all"`, and a `Protobuf` item |
| A name | `rpc WhoDrives (WhoDrives)` does not compile, since a call and a message in one package cannot share a name. The call is now `AskWhoDrives` |
| Values | Each `Guid` became a `string`, and each sent time a `google.protobuf.Timestamp`. The handlers parse the first and convert the second |
| Each `Program.cs` | `AddCodeFirstGrpc()` became `AddGrpc()`. `AddWolverineGrpc()` lost its `IncludeCodeFirstContract<T>()`. The client is registered by its generated class: `AddWolverineGrpcClient<RideCalls.RideCallsClient>(…)` |
| Each service | One empty abstract class for each gRPC service, with `[WolverineGrpcService]` over the generated base class. With code-first contracts there was none |
| Handlers | They take the generated client, and call `AssignAsync(request, deadline: …, cancellationToken: …)` in place of `Assign(request, new CallContext(…))` |
| The cab's own message | A record of its own, `Move`, with a `Guid` and a `DateTimeOffset`. In spike 1's shape C the request and the cab's message were already two classes |
| In memory | The specs set the channel's handler through `GrpcClientFactoryOptions`, and not `WolverineGrpcCodeFirstClientOptions` |
| Connected | Nothing |

Neither way to connect changes a service's `Program.cs` or handlers. Spike 4's measure 7, what a pair costs, was left out as the handoff says.

## Measured

216 specs, each with a pair of hosts of its own: 195 pass and 21 fail. They print 303 lines. The 21 are the same measurements that fail in spike 4:

| Failing specs | How many | Why |
|---|---|---|
| `the_other_service_handles_the_call` | 6, In memory and Connected | `ThenHandled<T>(by)` does not see a call (spike 4's issue 2) |
| `a_ride_is_offered_while_the_other_service_is_down` | 12, In memory | The work is never done |
| `a_ride_is_offered` | 3, Connected | Kestrel's default protocols refuse gRPC without TLS |

**The control.** Spikes 1 and 4 ran first, as they stand, on this pass's pins. Both gave the answers their notes give for the newest WolverineFx each names: spike 1 on 7.3.0, and spike 4 on 7.4.1, with 126 passed and the same 21 failed.

### 1. What Wolverine generates

It is still the one line. From the caller's project, with any connection string set, since the command connects to nothing:

```sh
dotnet run --project spikes/06-proto-contracts/Caller -- wolverine-diagnostics codegen-preview --grpc HandOverCalls
```

```csharp
public sealed class HandOverCallsGrpcHandler : Spike06.HandOverCallsGrpcService
{
    private readonly Wolverine.IMessageBus _bus;

    public HandOverCallsGrpcHandler(Wolverine.IMessageBus bus)
    {
        _bus = bus;
    }

    public override System.Threading.Tasks.Task<Spike06.MoveReply> HandOver(Spike06.MoveCab request, Grpc.Core.ServerCallContext context)
    {
        return _bus.InvokeAsync<Spike06.MoveReply>(request, context.CancellationToken);
    }
}
```

With a `Validate` method on the stub, `--grpc HandOverValidatedCalls` shows it called before that line:

```csharp
var nullableOfStatus = Spike06.HandOverValidatedCallsGrpcService.Validate(request);
if (nullableOfStatus.HasValue)
{
    throw new Grpc.Core.RpcException(nullableOfStatus.Value);
}
```

**A stub's own override of a call is never run.** The generated class overrides the call again, and the Wolverine handler answers. The build gives no warning, and the start logs none. `repro/stub-override.cs` prints:

```text
started, with every warning and error above this line
answered by the Wolverine handler
```

### 2. The call and the mailbox

As in spike 1, for both shapes and in 3 of 3 repeats each:

| | Hand over | Send |
|---|---|---|
| The reply, with a 500 ms handler | Before the handler left: 4 to 6 ms once warm, 111 to 124 ms on a first call | The same: 3 to 5 ms once warm, 14 to 21 ms on a first call |
| A call during a 2-second message | Waited for it, and saved after it | The same |
| 20 calls, one after another | 20 placed on the slot, in order, none overlapping, all saved once | The same |
| 20 calls at once | 20 placed on the slot, none overlapping, all saved once | The same |

### 3. A call that cannot succeed

Hand over and Send gave the same answers, in 3 of 3 repeats:

| | The caller sees | Dead letters |
|---|---|---|
| The cab's handler throws | A reply | 1, `InvalidOperationException` |
| No such cab | A reply | 1, `UnknownSagaException` |
| An id that is not a GUID | `Internal`, "Unrecognized Guid format." | 0 |
| An empty id | `Internal`, "Unrecognized Guid format." | 0 |
| No sent time | `Internal`, "Object reference not set to an instance of an object." | 0 |
| An id of zeros, which is a GUID | A reply | 1, `IndeterminateSagaStateIdException` |

The first two are as spike 1 found. The next three could not happen to an id with code-first contracts, where the `Guid` was part of the contract. `Internal` reads to a caller as this service's fault, and not as its own.

**The smallest change that gives `InvalidArgument`:**

| | Hand over | Send |
|---|---|---|
| An `ArgumentException` from the code that reads the request | `InvalidArgument` for all three | `InvalidArgument` for all three |
| `public static Status? Validate(MoveCab request)` on the service | `InvalidArgument` for all three, and the handler never runs | **Never run, and nothing says so. Still `Internal`** |

Wolverine weaves `Validate` into the classes that it generates. A class written by hand over the `.proto` file's base class is mapped as it is. `repro/validate.cs` shows it.

### 4. What becomes of the values

In 3 of 3 repeats, from the sender's clock to the event in the cab's stream:

- **The GUID** arrives as the same GUID, also when it was sent in capitals and without dashes.
- **The time** is the same tick, for the PC's clock and for the last tick of a second.
- **The offset is lost.** A time at -06:00 or +05:30 arrives as the same moment at +00:00. A `Timestamp` has no place for an offset.
- **A sender that is not .NET can send more than .NET can hold.** 123,456,789 nanoseconds arrive as 123,456,700. The other 89 are lost without an error.

### 5. A generated class as a Wolverine message

On Wolverine's default serializer, System.Text.Json. No line shows an error.

| Field | Sent | From a PostgreSQL queue, and from the stored body of a durable local queue |
|---|---|---|
| Text | Ann's | Ann's |
| `Timestamp` | a time | the same tick |
| `Timestamp` | not set | not set |
| `optional` number | 0 | 0 |
| **`optional` number** | **not set** | **set, to 0** |
| **`repeated`** | **a and b** | **empty** |
| **`oneof`** | **the street, "Main"** | **the stand, 0** |
| `oneof` | the stand, 4 | the stand, 4 |
| **`oneof`** | **not set** | **the stand, 0** |

**A durable local queue hides it.** Its handler was given the very object that was sent, with nothing missing. The copy that Wolverine stored, and would read after a restart, had lost the same as the other queue's. The stored JSON holds the tags and the street. It is the reading that drops them: a `repeated` field has no setter, and each side of the `oneof` is set in turn, so the last one wins.

Wolverine's docs offer the WolverineFx.Protobuf package for such messages. It is not pinned, and was not tried.

### 6. Two ways to connect in memory

Both work, with either host started first, and with a call back inside a call, in 12 of 12. Neither touches a service.

| | The specs set, for each client |
|---|---|
| The channel's handler | `services.Configure<GrpcClientFactoryOptions>(typeof(TClient).FullName!, o => o.ChannelOptionsActions.Add(c => c.HttpHandler = …))` |
| The primary handler | `services.AddHttpClient(typeof(TClient).FullName!).ConfigurePrimaryHttpMessageHandler(() => …)` |

They differ in one thing that the 12 specs could not show, since no service here adds anything to a client's HTTP pipeline. **The channel's handler replaces that whole pipeline.** `repro/pipeline.cs`, on Microsoft's client factory alone:

```text
the channel's handler: the spec's handler was called 1 time(s), and the service's own 0 time(s)
the primary handler: the spec's handler was called 1 time(s), and the service's own 1 time(s)
```

So with the first way, a service that adds a retry to its client would have specs that never run it.

### 7. Spike 4's measures again

The same specs pass and fail. Of the 43 pairs of measure and shape, 39 gave the control's answers in every line, with ids and times left out. The other four:

| Measure and shape | Control | Here |
|---|---|---|
| **7.5, both shapes** | **The correlation id is the act's, 3 of 3** | **It is not, 3 of 3 (measure 8)** |
| 7.3, In memory, the deadline passes | `Cancelled` or `Internal`, by chance | The same two |
| 7.3, Connected, Kestrel's default protocols | `Internal` | `Internal`, in one repeat after two `Unavailable`. Spike 4's note has the same |

Measure 7.4, a first call into an outage when Connected, met the outage in 1 of 3 repeats, and in the others the other service was back first. That race is in spike 4's note too.

### 8. What crosses with a call

Two acts, one after the other, each with a trace and a tenant of its own, through one client. In 3 of 3 repeats, In memory and Connected alike, but for the trace id:

| | As it stands | Header trusted | Header trusted, and the interceptor made for each client |
|---|---|---|---|
| Correlation id, act 1 | **Not the act's. The trace id of act 1** | the same | the act's |
| Correlation id, act 2 | **Not the act's. The trace id of act 1 again** | the same | the act's |
| Tenant id | **`*DEFAULT*`, for north and for south** | **`*DEFAULT*`** | north, then south |
| Trace id, Connected | crosses | crosses | crosses |
| Trace id, In memory | does not (the test server) | does not | does not |
| Idempotency key, a member of the message | crosses | crosses | crosses |

**So the second call carries something of the first's**, and so does every later one: they all arrive under one correlation id, which belongs to none of them.

**Why.** `AddWolverineGrpcClient<T>()` adds the interceptor that writes the headers without naming a scope, and the client factory then makes it once for each channel. It reads the ids from the message context of the moment it was made, and not from the handler that calls. A code-first client gets a new interceptor each time it is resolved, so there it works.

**The smallest change that carries them,** on the caller:

```csharp
var name = typeof(RideCalls.RideCallsClient).FullName!;
services.Configure<GrpcClientFactoryOptions>(name, o => o.InterceptorRegistrations.Add(new InterceptorRegistration(InterceptorScope.Client,
    sp => new WolverineGrpcClientPropagationInterceptor(sp, sp.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
```

The tenant id needs a second change, on the service that is called: `AddWolverineGrpc(grpc => grpc.TrustTenantIdHeader = true)`. That is Wolverine's rule since 7.0 and holds for both kinds of contract. It is not a fault.

`repro/propagation.cs` shows a `.proto` client and a code-first one side by side, called from the same handler, with the header trusted:

```text
caller's handler:      correlation id 686900ed-1b71-4d6d-9168-a1ef0e1aec59, tenant north
  proto-first client:  correlation id 91c45fd5-41a1-45bb-b5ed-79db2bd3a12b, tenant *DEFAULT*
  code-first client:   correlation id 686900ed-1b71-4d6d-9168-a1ef0e1aec59, tenant north
caller's handler:      correlation id 2c0bd12d-e866-419a-ac54-41919187002a, tenant south
  proto-first client:  correlation id 91c45fd5-41a1-45bb-b5ed-79db2bd3a12b, tenant *DEFAULT*
  code-first client:   correlation id 2c0bd12d-e866-419a-ac54-41919187002a, tenant south
```

### 9. Where the `.proto` file is compiled

This folder keeps the first way. The second was tried in a copy outside the repo, with the calls split into one file for each direction. Each service compiled both, as `Server` on one side and `Client` on the other.

| | Once, in a contracts project | In each service |
|---|---|---|
| Grpc.Tools | In one project | In both services |
| `dotnet build Caller`, `dotnet build Other` | 0 errors | 0 errors |
| `dotnet build Specs` | 0 errors | **19 errors** |
| To name a message, a spec needs | Nothing | An alias, in every file that names one |

15 of the 19 errors were `CS0433`, one for each place that named a message or a client: *The type 'AssignCab' exists in both 'Caller, …' and 'Other, …'*. The other four were clients that the specs use and no service did, since the caller compiled `moves.proto` as `Server` only.

What made it build was `Aliases="global,caller"` and `Aliases="global,other"` on the two project references, `moves.proto` compiled as `Both`, and this in each of the five files. The second `using` has to come after the namespace, or the ambiguous name wins:

```csharp
extern alias other;
namespace Spike06.Specs;
using AssignCab = other::Spike06.AssignCab;
```

All 216 specs then ran, with the same 195 passed and 21 failed. **The wrong alias compiles too.** With the caller's `AssignCab` named in `OneSlice.cs`, the 6 repeats of `an_offered_ride_is_assigned_to_the_cab` failed at `ThenHandled<AssignCab>()`, though the other service had handled the call, and the lines said "the call's records: none".

### 10. The whole run, repeated

| | Runs | Runs that pass every spec that passed on the first | TUnit's time |
|---|---|---|---|
| In parallel | 5 | 4 | 38 to 41 s |
| One spec at a time | 1 | 1 | 400 s |

**The third run failed 42 more specs, and none of them for its contracts.** The PC had no local port left. Every new failure is a connection to PostgreSQL that could not be opened. All but one of them say "Only one usage of each socket address (protocol/network address/port) is normally permitted", and that one says only that it failed to connect. These are the 42, in every repeat of each:

| Class | Spec | New failures |
|---|---|---|
| `OutageConnected`, `OutageInMemoryRefusing` | `a_ride_is_offered_while_the_other_service_is_down` | 12 |
| `OwnCallConnected`, `OwnCallInMemory` | `a_cancelled_ride_is_lost_to_its_cab` | 12 |
| `Parcels` | `a_parcel_is_sent` | 6 |
| `WhatCrossesConnected`, `WhatCrossesInMemory` | `a_call_carries_its_ids` | 6 |
| `WhatCrossesConnected`, `WhatCrossesInMemory` | `a_ride_is_offered_twice` | 6 |

Spike 4 saw this once and inferred the cause. Here it was counted, in three more runs back to back, of 16,384 ports:

| Run | Closed connections still held (`TIME_WAIT`), at the start | The most during the run | Failed specs |
|---|---|---|---|
| 1 | 881 | 6,474 | 21 |
| 2 | 6,456 | 11,081 | 21 |
| 3 | 11,003 | 14,986, with 15,268 connections in all | 62 |

One run leaves some 5,000 behind, and Windows takes a minute or more to give them back. The third run in a row meets the limit. This is the PC and the specs, and not gRPC. What opens so many was not looked into. The 41 new failures of that run are of the same five specs.

In the first six, the runs after it passed again. No other spec varied.

### Every line of one run

The first of the six runs, which is the one the report shows. Its columns are the measure, the shape, the repeat and what happened. Measure 7.1 is spike 4's measure 1, and so on.

```text
2.2 | Hand over | 1 | call 1: reply at 116 ms; handler entered at 326 ms, left at 834 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 4 ms; handler entered at 6 ms, left at 508 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Hand over | 2 | call 1: reply at 111 ms; handler entered at 180 ms, left at 686 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 6 ms; handler entered at 8 ms, left at 542 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Hand over | 3 | call 1: reply at 124 ms; handler entered at 246 ms, left at 746 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 4 ms; handler entered at 5 ms, left at 509 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Send | 1 | call 1: reply at 14 ms; handler entered at 150 ms, left at 653 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 4 ms; handler entered at 7 ms, left at 508 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Send | 2 | call 1: reply at 21 ms; handler entered at 141 ms, left at 650 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 3 ms; handler entered at 6 ms, left at 513 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Send | 3 | call 1: reply at 17 ms; handler entered at 89 ms, left at 621 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 5 ms; handler entered at 6 ms, left at 557 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Hand over | 1 | call's message entered after the first left (2080 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Hand over | 2 | call's message entered after the first left (2326 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Hand over | 3 | call's message entered after the first left (2029 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Send | 1 | call's message entered after the first left (2084 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Send | 2 | call's message entered after the first left (2087 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.3 | Send | 3 | call's message entered after the first left (2196 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.4 | Hand over | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Hand over | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Hand over | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Send | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Send | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Send | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Hand over | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Hand over | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Hand over | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Send | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Send | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.5 | Send | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
3 | Hand over, a Validate method on the proto stub, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, a Validate method on the proto stub, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, a Validate method on the proto stub, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, checked in the handler, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, checked in the handler, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, checked in the handler, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, a Validate method on the service class, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, a Validate method on the service class, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, a Validate method on the service class, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, checked in the service class, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, checked in the service class, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, checked in the service class, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3.6 | Hand over, the cab's handler throws | 1 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Hand over, the cab's handler throws | 2 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Hand over, the cab's handler throws | 3 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Send, the cab's handler throws | 1 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Send, the cab's handler throws | 2 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Send, the cab's handler throws | 3 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.7 | Hand over, no such cab | 1 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Hand over, no such cab | 2 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Hand over, no such cab | 3 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Send, no such cab | 1 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Send, no such cab | 2 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Send, no such cab | 3 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 1 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 2 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 3 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
4 | Hand over, the id in capitals and without dashes | 1 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3022633-06:00, at the cab 2026-12-23T18:47:57.3022633+00:00, in the event 2026-12-23T18:47:57.3022633+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the id in capitals and without dashes | 2 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3329129-06:00, at the cab 2026-12-23T18:47:57.3329129+00:00, in the event 2026-12-23T18:47:57.3329129+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the id in capitals and without dashes | 3 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3409755-06:00, at the cab 2026-12-23T18:47:57.3409755+00:00, in the event 2026-12-23T18:47:57.3409755+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the last tick of a second, at +05:30 | 1 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
4 | Hand over, the last tick of a second, at +05:30 | 2 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
4 | Hand over, the last tick of a second, at +05:30 | 3 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
4 | Hand over, the sender's clock, with its offset | 1 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3022633-06:00, at the cab 2026-12-23T18:47:57.3022633+00:00, in the event 2026-12-23T18:47:57.3022633+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the sender's clock, with its offset | 2 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3329129-06:00, at the cab 2026-12-23T18:47:57.3329129+00:00, in the event 2026-12-23T18:47:57.3329129+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the sender's clock, with its offset | 3 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3409755-06:00, at the cab 2026-12-23T18:47:57.3409755+00:00, in the event 2026-12-23T18:47:57.3409755+00:00: the same tick, offset -06:00:00 became 00:00:00
5 | A PostgreSQL queue, a rating of 0, two tags and a street | 1 | sent [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the handler got a copy [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 0]; error: none
5 | A PostgreSQL queue, no rating, no tags and a stand | 1 | sent [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the handler got a copy [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 4]; error: none
5 | A PostgreSQL queue, only a text | 1 | sent [text "Cy's", at not set, rating not set, tags none, place not set]; the handler got a copy [text "Cy's", at not set, rating 0, tags none, place stand 0]; error: none
5 | A durable local queue, a rating of 0, two tags and a street | 1 | sent [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the handler got the same object [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the stored body, read back: [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 0]; the stored body: {"text":"Ann's","at":{"seconds":1798018200,"nanos":123456700},"rating":0,"hasRating":true,"tags":["a","b"],"street":"Main","hasStreet":true,"stand":0,"hasStand":false,"placeCase":5}; error: none
5 | A durable local queue, no rating, no tags and a stand | 1 | sent [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the handler got the same object [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the stored body, read back: [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 4]; the stored body: {"text":"Bo's","at":{"seconds":1798018200,"nanos":123456700},"rating":0,"hasRating":false,"tags":[],"street":"","hasStreet":false,"stand":4,"hasStand":true,"placeCase":6}; error: none
5 | A durable local queue, only a text | 1 | sent [text "Cy's", at not set, rating not set, tags none, place not set]; the handler got the same object [text "Cy's", at not set, rating not set, tags none, place not set]; the stored body, read back: [text "Cy's", at not set, rating 0, tags none, place stand 0]; the stored body: {"text":"Cy's","at":null,"rating":0,"hasRating":false,"tags":[],"street":"","hasStreet":false,"stand":0,"hasStand":false,"placeCase":0}; error: none
6 | In memory | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler, other service started first | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler, other service started first | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, by the primary handler, other service started first | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, other service started first | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, other service started first | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, other service started first | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.1 | Connected | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 976 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1090 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 929 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | Connected, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | Connected, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | Connected, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1104 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1604 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1303 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1286 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1624 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1864 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | In memory, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | In memory, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | In memory, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1694 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1472 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1884 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.2 | Connected | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | Connected | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | Connected | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | Connected, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.2 | Connected, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller4…
7.2 | Connected, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
7.2 | In memory | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | In memory | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | In memory | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | In memory, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | In memory, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
7.2 | In memory, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.2 | In memory, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.3 | Connected, Kestrel's default protocols | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
7.3 | Connected, Kestrel's default protocols | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
7.3 | Connected, Kestrel's default protocols | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
7.3 | Connected, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | Connected, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | Connected, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | Connected, deadline passes | 1 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7.3 | Connected, deadline passes | 2 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7.3 | Connected, deadline passes | 3 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7.3 | Connected, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | Connected, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | Connected, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, deadline passes | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, deadline passes | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, deadline passes | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | In memory, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | In memory, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.4 | Connected | 1 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2835 ms
7.4 | Connected | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5354 ms
7.4 | Connected | 3 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2807 ms
7.4 | Connected, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4714 ms
7.4 | Connected, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4276 ms
7.4 | Connected, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4017 ms
7.4 | In memory | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2696 ms
7.4 | In memory | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3192 ms
7.4 | In memory | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2533 ms
7.4 | In memory, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3799 ms
7.4 | In memory, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3637 ms
7.4 | In memory, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3909 ms
7.4 | In memory, host looked up on each call | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3118 ms
7.4 | In memory, host looked up on each call | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3052 ms
7.4 | In memory, host looked up on each call | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2984 ms
7.4 | In memory, host looked up on each call, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3472 ms
7.4 | In memory, host looked up on each call, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3649 ms
7.4 | In memory, host looked up on each call, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3683 ms
7.4 | In memory, host looked up on each call, refusing while it is down | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4998 ms
7.4 | In memory, host looked up on each call, refusing while it is down | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4908 ms
7.4 | In memory, host looked up on each call, refusing while it is down | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5038 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4732 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4592 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4650 ms
7.5 | Connected | 1 | correlation id different (e1feea4d-4347-48a1-a0e4-8b5df7f1a586 at the caller, 6cbcf38a3c4882a55a1ba398e92f4af2 at the other service), and not the act's; trace id the same; key the same
7.5 | Connected | 2 | correlation id different (19bdcb11-aa54-4ce0-aa39-71ff7eb9eb07 at the caller, 0992723fb25e4d2f57b6f2a43c3aaedd at the other service), and not the act's; trace id the same; key the same
7.5 | Connected | 3 | correlation id different (1c4c43c3-1679-4225-b02e-31cb3c94efca at the caller, 822d2f5c98a56d9110a2bf3af0c4519f at the other service), and not the act's; trace id the same; key the same
7.5 | Connected, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | Connected, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | Connected, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory | 1 | correlation id different (65c8c0d2-b1ac-47c4-89f0-125e3bd1a283 at the caller, ed33431b3533cfb8afbd8bb696124a75 at the other service), and not the act's; trace id different (ed33431b3533cfb8afbd8bb696124a75 at the caller, 47ec4c2a7940850686294bae99b30c0b at the other service); key the same
7.5 | In memory | 2 | correlation id different (c612e3fc-7027-4952-9831-8f4f42fbf5a3 at the caller, 01c16e8e6667f14098c8dc6422f76824 at the other service), and not the act's; trace id different (01c16e8e6667f14098c8dc6422f76824 at the caller, 6b3d180258a87de05ca4742db4658ee1 at the other service); key the same
7.5 | In memory | 3 | correlation id different (65ae6fd5-3768-4e37-8943-3d4166fdc985 at the caller, 71c65bd390cc82da3b6f0d41ce788e18 at the other service), and not the act's; trace id different (71c65bd390cc82da3b6f0d41ce788e18 at the caller, d1d0349317a7b43ca7b1a8ad8187f75e at the other service); key the same
7.5 | In memory, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.6 | In memory | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.6 | In memory | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.6 | In memory | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.6 | In memory, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7.6 | In memory, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7.6 | In memory, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
8 | Connected, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act be44e726-3dfb-4027-bed7-4bd60ab55736, caller be44e726-3dfb-4027-bed7-4bd60ab55736, other service 161dfefe855db34cc95cbc36577b91ed); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 5d0755ab-2398-4027-beb8-3fffdcea8c4b, caller 5d0755ab-2398-4027-beb8-3fffdcea8c4b, other service c3875afc80247f5c9e7a143de0a25f00); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act 2ae8859d-9af6-4a56-b77f-4fb0c8a1b90a, caller 2ae8859d-9af6-4a56-b77f-4fb0c8a1b90a, other service 53562c1e65ced0b05630f97e808b354b); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act 7742d870-4bcb-4641-87ff-a3d047cce2b1, caller 7742d870-4bcb-4641-87ff-a3d047cce2b1, other service 161dfefe855db34cc95cbc36577b91ed); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act 6dd0150a-6053-48a7-b5c5-bbf6013e9076, caller 6dd0150a-6053-48a7-b5c5-bbf6013e9076, other service c3875afc80247f5c9e7a143de0a25f00); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act e028f451-f4fd-4d14-881a-65df7dc037e0, caller e028f451-f4fd-4d14-881a-65df7dc037e0, other service 53562c1e65ced0b05630f97e808b354b); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act de1d9a07-1ba8-457f-9c1b-3f44c6adb13f, caller de1d9a07-1ba8-457f-9c1b-3f44c6adb13f, other service 0a1c0c9596ce7c058e74b19c91539f86); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 392cb0fc-0e99-47d0-8280-3e21fd9af955, caller 392cb0fc-0e99-47d0-8280-3e21fd9af955, other service 984de0648ce00a15418aebbeac735ae9); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act a36c45a6-ac6e-4e26-836b-cb3186dae87e, caller a36c45a6-ac6e-4e26-836b-cb3186dae87e, other service 8916650f72bae0b202968eb87094d6ee); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act cc3addc7-9a8c-4a06-b81f-b7f908a0a19d, caller cc3addc7-9a8c-4a06-b81f-b7f908a0a19d, other service 0a1c0c9596ce7c058e74b19c91539f86); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act 48f5b5df-6e75-4358-a8a7-e96e06b5ef87, caller 48f5b5df-6e75-4358-a8a7-e96e06b5ef87, other service 984de0648ce00a15418aebbeac735ae9); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 2128e50c-5220-45b3-9dc9-bb858da19683, caller 2128e50c-5220-45b3-9dc9-bb858da19683, other service 8916650f72bae0b202968eb87094d6ee); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 1 | correlation id the same, the act's (act ec8358fc-7d43-4bc5-ab27-befa02ce61a0, caller ec8358fc-7d43-4bc5-ab27-befa02ce61a0, other service ec8358fc-7d43-4bc5-ab27-befa02ce61a0); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 2 | correlation id the same, the act's (act 4352350f-fa6d-4c7e-a277-90b1d4107320, caller 4352350f-fa6d-4c7e-a277-90b1d4107320, other service 4352350f-fa6d-4c7e-a277-90b1d4107320); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 3 | correlation id the same, the act's (act d4c3f9f6-5a51-4cac-b3e2-66d200786953, caller d4c3f9f6-5a51-4cac-b3e2-66d200786953, other service d4c3f9f6-5a51-4cac-b3e2-66d200786953); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 1 | correlation id the same, the act's (act 4bd7ee51-bce1-45d1-927c-4eeed90c7093, caller 4bd7ee51-bce1-45d1-927c-4eeed90c7093, other service 4bd7ee51-bce1-45d1-927c-4eeed90c7093); tenant id at the caller south, at the other service south; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 2 | correlation id the same, the act's (act bc74cd58-c241-4728-b1d1-50e39d075128, caller bc74cd58-c241-4728-b1d1-50e39d075128, other service bc74cd58-c241-4728-b1d1-50e39d075128); tenant id at the caller south, at the other service south; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 3 | correlation id the same, the act's (act 504f581c-6a73-4771-b46e-48d115a59a33, caller 504f581c-6a73-4771-b46e-48d115a59a33, other service 504f581c-6a73-4771-b46e-48d115a59a33); tenant id at the caller south, at the other service south; trace id the same; key the same
8 | In memory, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act 89d3c408-07f2-441d-95bd-e44dac04b911, caller 89d3c408-07f2-441d-95bd-e44dac04b911, other service a98869a14fb3f540e7e7c2aef9b19a07); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act b732d80b-e02e-4678-a8b9-4718d20f62c4, caller b732d80b-e02e-4678-a8b9-4718d20f62c4, other service dd284d9417e9cc002cb3f2441bd3130d); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act ad64f281-6a3c-46f6-9b78-15e17e044f1c, caller ad64f281-6a3c-46f6-9b78-15e17e044f1c, other service ec27c21c665213307bb9a35f34aad0cd); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act 77c5dc98-0331-41ed-8154-d8709836fcf8, caller 77c5dc98-0331-41ed-8154-d8709836fcf8, other service a98869a14fb3f540e7e7c2aef9b19a07); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act e2ef2341-aa24-4e0b-9548-059f580877bc, caller e2ef2341-aa24-4e0b-9548-059f580877bc, other service dd284d9417e9cc002cb3f2441bd3130d); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 29f5a5da-be06-419d-a40f-7de6d80f3dc9, caller 29f5a5da-be06-419d-a40f-7de6d80f3dc9, other service ec27c21c665213307bb9a35f34aad0cd); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act 379c256a-0ceb-4425-8886-827ecc492dd7, caller 379c256a-0ceb-4425-8886-827ecc492dd7, other service b1ed3ae8826a6b19f7bcf2721de45117); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 2f3931f6-c05b-461e-8dde-9f0000770c46, caller 2f3931f6-c05b-461e-8dde-9f0000770c46, other service af932c46391f3a97121dbc4737f2b133); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act 9995cf7e-6842-402e-af93-1eca1c433cd5, caller 9995cf7e-6842-402e-af93-1eca1c433cd5, other service eb9bbefd7f8bb97d0c7b11e191e9c4aa); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act d35fd7af-33ea-47e3-9aa3-693c577c9832, caller d35fd7af-33ea-47e3-9aa3-693c577c9832, other service b1ed3ae8826a6b19f7bcf2721de45117); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act d86a785d-8716-43d2-961a-627be05101fb, caller d86a785d-8716-43d2-961a-627be05101fb, other service af932c46391f3a97121dbc4737f2b133); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 980644ef-0eb5-4833-ae20-6927a688ddcc, caller 980644ef-0eb5-4833-ae20-6927a688ddcc, other service eb9bbefd7f8bb97d0c7b11e191e9c4aa); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 1 | correlation id the same, the act's (act 5042eeb6-e643-4e33-83fd-89325b61242c, caller 5042eeb6-e643-4e33-83fd-89325b61242c, other service 5042eeb6-e643-4e33-83fd-89325b61242c); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 2 | correlation id the same, the act's (act c72fdaa9-89f0-47a1-b6c8-64d485e4783c, caller c72fdaa9-89f0-47a1-b6c8-64d485e4783c, other service c72fdaa9-89f0-47a1-b6c8-64d485e4783c); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 3 | correlation id the same, the act's (act 889326ae-b68a-4f85-88a4-5b5cb0292db6, caller 889326ae-b68a-4f85-88a4-5b5cb0292db6, other service 889326ae-b68a-4f85-88a4-5b5cb0292db6); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 1 | correlation id the same, the act's (act 40a266f7-6fb5-48e4-8307-983750da5958, caller 40a266f7-6fb5-48e4-8307-983750da5958, other service 40a266f7-6fb5-48e4-8307-983750da5958); tenant id at the caller south, at the other service south; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 2 | correlation id the same, the act's (act d16015ba-d642-4713-964b-042bf4d0e7a3, caller d16015ba-d642-4713-964b-042bf4d0e7a3, other service d16015ba-d642-4713-964b-042bf4d0e7a3); tenant id at the caller south, at the other service south; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 3 | correlation id the same, the act's (act 215c7d48-f11b-46da-8c87-59c56ed72e0d, caller 215c7d48-f11b-46da-8c87-59c56ed72e0d, other service 215c7d48-f11b-46da-8c87-59c56ed72e0d); tenant id at the caller south, at the other service south; trace id different; key the same
```

### Every spec of that run

195 passed, 21 failed, 0 skipped. In brackets: the values a spec was run with, the repeat among them.

| Class | Spec | Passed | Failed |
|---|---|---|---|
| `ByHttp` | `a_ride_is_offered_over_http` | (1, False) (1, True) (2, False) (2, True) (3, False) (3, True) | - |
| `CallBackConnected` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackConnectedOtherFirst` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackInMemory` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `CallBackInMemoryOtherFirst` | `the_other_service_asks_the_caller_who_drives` | (1) (2) (3) | - |
| `ConnectingByChannel` | `each_service_reaches_the_other` | (1) (2) (3) | - |
| `ConnectingByChannelOtherFirst` | `each_service_reaches_the_other` | (1) (2) (3) | - |
| `ConnectingByHttpClient` | `each_service_reaches_the_other` | (1) (2) (3) | - |
| `ConnectingByHttpClientOtherFirst` | `each_service_reaches_the_other` | (1) (2) (3) | - |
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
| `IdsConnected` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IdsConnectedForEachClient` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IdsConnectedTrusting` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IdsInMemory` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IdsInMemoryForEachClient` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IdsInMemoryTrusting` | `two_acts_through_one_client` | (1) (2) (3) | - |
| `IntoTheCab` | `a_call_waits_for_the_message_before_it` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
| `IntoTheCab` | `a_request_is_bad` | (Hand over, , 1) (Hand over, , 2) (Hand over, , 3) (Hand over, a Validate method on the proto stub, 1) (Hand over, a Validate method on the proto stub, 2) (Hand over, a Validate method on the proto stub, 3) (Hand over, checked in the handler, 1) (Hand over, checked in the handler, 2) (Hand over, checked in the handler, 3) (Send, , 1) (Send, , 2) (Send, , 3) (Send, a Validate method on the service class, 1) (Send, a Validate method on the service class, 2) (Send, a Validate method on the service class, 3) (Send, checked in the service class, 1) (Send, checked in the service class, 2) (Send, checked in the service class, 3) | - |
| `IntoTheCab` | `the_cabs_handler_throws` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
| `IntoTheCab` | `the_reply_does_not_wait_for_the_cab` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
| `IntoTheCab` | `the_values_arrive` | (1) (2) (3) | - |
| `IntoTheCab` | `there_is_no_such_cab` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
| `IntoTheCab` | `twenty_calls_at_once` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
| `IntoTheCab` | `twenty_calls_one_after_another` | (Hand over, 1) (Hand over, 2) (Hand over, 3) (Send, 1) (Send, 2) (Send, 3) | - |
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
| `Parcels` | `a_parcel_is_sent` | (a rating of 0, two tags and a street, local://parcels) (a rating of 0, two tags and a street, postgresql://parcels) (no rating, no tags and a stand, local://parcels) (no rating, no tags and a stand, postgresql://parcels) (only a text, local://parcels) (only a text, postgresql://parcels) | - |
| `WhatCrossesConnected` | `a_call_carries_its_ids` | (1) (2) (3) | - |
| `WhatCrossesConnected` | `a_ride_is_offered_twice` | (1) (2) (3) | - |
| `WhatCrossesInMemory` | `a_call_carries_its_ids` | (1) (2) (3) | - |
| `WhatCrossesInMemory` | `a_ride_is_offered_twice` | (1) (2) (3) | - |

## Finding

**Yes, both still work.** The call into the cab answers in milliseconds and keeps the mailbox's order. The two services call each other in one spec run, and the same specs pass and fail as with code-first contracts. No repeat of measures 2 to 4, 6 or 8 disagreed with another, apart from the times in measure 2.

**But a `.proto` contract loses five things, and four of them without an error:**

1. **The correlation id and the tenant id of a call.** Every call through a client arrives under one correlation id, which belongs to none of them, and without a tenant. This is a bug in WolverineFx.Grpc, and one registration works around it.
2. **Parts of a generated class that travels on a queue.** Lists come back empty, a `oneof` changes sides, and a number that was not set becomes 0. A durable local queue hides it until a restart.
3. **A proto stub's own code for a call,** and a `Validate` method on a service class written by hand. Neither is ever run.
4. **The offset of a time.** The moment itself is kept to the tick.
5. **The check that an id is an id.** This one is loud but misleading: a bad id, an empty one and a missing time reach the caller as `Internal`.

**For the call into the cab, the measurements now support Hand over.** They still do not tell the two shapes apart in what the mailbox does. Spike 1 chose Send for having less code. With a `.proto` file Hand over has less, an empty class and one handler, and it alone can use `Validate`.

**To connect in memory, they support the primary handler.** Both ways passed every spec, and only the primary handler leaves a service's own HTTP pipeline in place. The specs here use the channel's handler for all but measure 6.

**To compile the `.proto` file, they support once, in a contracts project.** Both ways build and run. Compiling in each service costs an alias in every spec file that names a message, and lets a spec name the wrong copy.

**Where repeats disagree,** it is where spike 4's did: the deadline In memory, a first call into an outage when Connected, and an `Unavailable` before the `Internal` on Kestrel's default protocols.

## For the model

What the first gRPC slice's handoff must hold that it would not need with C# contracts:

**Projects and packages**

- A contracts project that holds the `.proto` files and compiles them once, with `GrpcServices="Both"`. Both services and the specs reference it.
- In it, Grpc.Tools with `PrivateAssets="all"`, and WolverineFx.Grpc, which brings the libraries that the generated code uses.
- `AddGrpc()` in each service, in place of `AddCodeFirstGrpc()`.
- One empty abstract class with `[WolverineGrpcService]` for each gRPC service. It holds no code but `Validate`.
- Until the bug is fixed, the client-scoped interceptor of measure 8 for each client, and a spec with two acts that guards it. One act is not enough to show an id that sticks, only one that is wrong.

**Rules for a `.proto` file**

- An id is a `string` that holds a GUID. A `Validate` method on the proto stub refuses one that is not, and an empty one, with `InvalidArgument`. If an id of zeros should be refused too, `Validate` has to say so: here it was answered, and ended as a dead letter.
- A sent time is a `google.protobuf.Timestamp`. It can be missing, so `Validate` checks it. What reads it gets UTC. If the sender's local time matters, it needs a field of its own.
- A call and a message do not share a name. A call can be named for what is asked, as `AskWhoDrives`, and the message for what it says.

**Which classes may travel on a queue**

- None of the generated ones, on the default serializer. A handler turns the request into a record of its own service before it sends, publishes or cascades anything. The cab's own message is such a record already.
- The specs will not catch a slip on a local queue, since the handler gets the object that was sent.

**For the specs:** on Windows, a suite of this size can run out of local ports when it runs three times in a row without a pause. A failure that names a "socket address" is that, and not the code.

**Unchanged from spikes 1 and 4:** the reply means only that the message was accepted, a handler that throws and a cab that is not on shift are answered and end as dead letters, and a few specs must be Connected.

## For JasperFx

Four drafted, and none opened. On 2026-12-23 a search of JasperFx/wolverine's open and closed issues and pull requests found none of them. The nearest are [#6811](https://github.com/JasperFx/wolverine/issues/6811) and [#6814](https://github.com/JasperFx/wolverine/issues/6814), both closed, on what the docs say of the client's headers. The code of the client's registration, its interceptor and the three service chains is the same on `main` as at `V7.4.1`. No repro needs a database. Each runs in `repro/` with `dotnet run --file <name>.cs`.

### 1. JasperFx/wolverine: a proto-first typed client sends one correlation id with every call, and no tenant id

> With WolverineFx.Grpc 7.4.1, a client registered with `AddWolverineGrpcClient<Greeter.GreeterClient>()` and called from a message handler does not send the handler's `correlation-id` or `tenant-id`. Every call through the client carries one correlation id, the one made when the channel was. So unrelated messages arrive at the other service under one correlation id, and a call made for a tenant runs there for the default one, even with `TrustTenantIdHeader = true`. A code-first client in the same handler sends the right ids.
>
> The cause looks like `WolverineGrpcClientExtensions.cs`, lines 132 to 135. `httpBuilder.AddInterceptor(sp => new WolverineGrpcClientPropagationInterceptor(sp, …))` names no scope, and Grpc.Net.ClientFactory's default is `InterceptorScope.Channel`. The interceptor is then made once, and `sp` is not the calling handler's scope.
>
> Suggested: `AddInterceptor(InterceptorScope.Client, sp => …)` for that interceptor. Give the exception interceptor the same scope, or it is no longer the outermost one, which the comment above it asks for. Adding the propagation interceptor a second time that way, from the outside, carried both ids in 12 of 12 calls. A test would need two messages with different ids through one host, since one is not enough to show an id that sticks.
>
> Repro: `propagation.cs`, with the `Protos` project.

### 2. JasperFx/wolverine: a proto stub's own override of an RPC is silently replaced

> With WolverineFx.Grpc 7.4.1, an abstract class with `[WolverineGrpcService]` over a generated base class can override an RPC itself. It compiles, and the generated wrapper overrides the RPC again, so the method is never run. If a handler for the request exists, that answers. Nothing is said at the build or at the start.
>
> `docs/guide/grpc/contracts.md` says that proto-first handlers "must live on separate classes, not on the stub itself". A concrete stub is refused at the start, and this is the same mistake with one keyword more.
>
> Suggested: refuse it at the start in the same way, or leave out of the wrapper any RPC that the stub overrides.
>
> Repro: `stub-override.cs`, with the `Protos` project.

### 3. JasperFx/wolverine: the default serializer loses data from a class generated by protoc, without an error

> With WolverineFx 7.4.1, a class generated from a `.proto` file can be a message on any queue. It is written with System.Text.Json, and read back with its `repeated` fields empty, its `oneof` on the last side declared, or unset if that side is a message, and its unset `optional` numbers and text set to 0 and empty. No exception is thrown. On a durable local queue the handler gets the original object, so it only shows after a restart.
>
> With proto-first gRPC such classes are at hand in every service, and cascading or publishing one is an easy slip.
>
> Suggested: when a message type implements `Google.Protobuf.IMessage` and its serializer is the JSON one, warn or refuse at the start, and point to `WolverineFx.Protobuf`. If that is too much, a warning in the gRPC guide and beside "Protobuf Serialization" in `docs/guide/messages.md`.
>
> Repro: `generated-message.cs`, with the `Protos` project. It sends over TCP to itself, and prints:
>
> ```text
> sent:     tags [a, b], rating 5, place Street 'Main'
> received: tags [], rating 5, place Stand '0'
>           errors: 0
> sent:     tags [], rating not set, place None ''
> received: tags [], rating 0, place Stand '0'
>           errors: 0
> ```

### 4. JasperFx/wolverine: `Validate` is never run on a service class written by hand over a `.proto` file's base class

> With WolverineFx.Grpc 7.4.1, a concrete class whose name ends in `GrpcService`, over a generated base class, is mapped as it is. A `public static Status? Validate(TRequest)` on it is not woven, and nothing says so. The guide's "Validate convention" names proto-first stubs and hand-written code-first classes, and not this third kind.
>
> It is the class that somebody would write for an actor. "gRPC and actors" in `docs/guide/grpc/handlers.md` says to write the service by hand and send, and shows it for a code-first contract only.
>
> Suggested: a sentence in both sections, and a warning at the start for such a class with a `Validate` method. For an actor, the guide could also show the handler that answers and cascades, which works with an empty proto stub and keeps `Validate`.
>
> Repro: `validate.cs`, with the `Protos` project. It prints "answered by the service, and Validate did not run".

### Lines in the documentation

Wolverine's docs at `V7.4.1`:

- **`docs/guide/grpc/client.md`, lines 7 to 11,** the ids are stamped "whenever an `IMessageContext` is resolvable from the current DI scope", and a call "preserves the same correlation identity a message-bus hop would": contradicted for a proto-first client, by issue 1.
- **The same page, lines 84 to 86,** "On each call it resolves `IMessageContext` from the current DI scope": contradicted for a proto-first client, by issue 1.
- **The same page, on the order of the interceptors,** "a fresh stamp of the current `IMessageContext`": contradicted in the same way.
- **`docs/guide/grpc/handlers.md`, lines 153 to 201,** the Validate convention: holds for a proto stub. It leaves out issue 4's class.
- **The same page, lines 38 to 64,** gRPC and actors: holds, and does not show a `.proto` contract.

This repo's notes, which this pass does not change:

- **`docs/research/wolverine-7-actors-sagas-grpc.md`, line 40,** a typed client "that carries Wolverine's envelope headers": not with a `.proto` contract.
- **Spike 4's findings, line 150,** the correlation id is "the same, and the act's": for code-first contracts only.
- **Spike 1's findings, line 139,** which supports B, sending, "as the one with less code": with a `.proto` contract C, handing over, has less.

## Posts

None yet.
