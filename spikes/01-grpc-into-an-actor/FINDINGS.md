# Spike 1: gRPC into an actor

*Measured on 2026-12-18 (US Central) on Erik's PC, with WolverineFx 7.2.0, Marten 10.4.0, SDK 11.0.101 and `postgres:19.0`. One node. The cab is an `EventSourcedActor`, and the contracts are code-first.*

## Question

When a gRPC unary call carries a message that an actor handles, what does Wolverine's gRPC shim do with it, and what shape lets the call be acknowledged while the message still goes through the actor's mailbox?

## Built

One program. It starts PostgreSQL, one host with the cab actor and three gRPC contracts, and a real client over HTTP/2. For measure 8 it also starts hosts in processes of their own, and kills them.

- **A, forward.** The request is the cab's own message, and Wolverine generates the shim.
- **B, send and acknowledge.** A service class written by hand sends the cab's message and returns a reply.
- **C, hand over.** The request has an ordinary handler, which returns the reply and cascades the cab's message.

Run it from the repo root, with Docker running. It takes about 70 seconds:

```sh
dotnet run --project spikes/01-grpc-into-an-actor
```

`-- only 3 5` runs only those measures. The two repros under `repro/` need no database.

## Measured

**The shim that Wolverine generates for A** is one line, from `dotnet run --project spikes/01-grpc-into-an-actor -- wolverine-diagnostics codegen-preview --grpc ForwardCalls`:

```csharp
public System.Threading.Tasks.Task<Spike01.MoveReply> Forward(Spike01.Move move, ProtoBuf.Grpc.CallContext context)
{
    return _bus.InvokeAsync<Spike01.MoveReply>(move, context.CancellationToken);
}
```

**In short.** Every repeat of a measure agreed with the others, apart from the times, and from which two calls won in measure 5.

| No. | Measure | A, forward | B, send | C, hand over |
|---|---|---|---|---|
| 2 | The reply, with a 500 ms handler | After the handler left | Before it left, within about 4 ms once warm | As B |
| 3 | A call during a 2-second message | Ran beside it and saved first. The message in the mailbox then failed its version check and ran again | Waited for it | As B |
| 4 | 20 calls, one after another | In order, but never placed on the cab's slot | In order | In order |
| 5 | 20 calls at once | 2 saved, 18 refused with `Aborted`, in 39 runs | 20 saved, none overlapping | As B |
| 6 | The handler throws | `FailedPrecondition`, and no dead letter | A reply, and a dead letter | As B |
| 7 | No such cab | `Internal`, and no dead letter | A reply, and a dead letter | As B |
| 8 | Killed after the reply | Not measured: A replies after the work | Handled once after the restart, 10 of 10 | As B |

The control, measure 1, sent 20 messages to one cab through the bus. They ran one at a time and in order.

An event-sourced actor's return value is an event, so in A the cab's handler has to put the reply in an `OutgoingMessages`. Without that, the work is saved and the caller gets `Cancelled`: the lines marked "no reply from the cab".

**Every line**, as number, shape, repeat and result. "Placed on the slot" counts the runs whose message carried the actor's identity, which Wolverine stamps on what it sends to an actor. Times in the first repeat of measure 2 include warming up.

```text
1 | bus | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; events 20 of 20, twice 0
1 | bus | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; events 20 of 20, twice 0
1 | bus | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; events 20 of 20, twice 0
2 | A | 1 | reply at 581 ms; handler entered at 72 ms, left at 577 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 1 | reply at 585 ms; handler entered at 72 ms, left at 577 ms; caller saw Cancelled (No message returned from method.); events 1 of 1, twice 0
2 | B | 1 | reply at 83 ms; handler entered at 71 ms, left at 577 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 1 | reply at 135 ms; handler entered at 134 ms, left at 640 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
2 | A | 2 | reply at 522 ms; handler entered at 4 ms, left at 518 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 2 | reply at 522 ms; handler entered at 4 ms, left at 518 ms; caller saw Cancelled (No message returned from method.); events 1 of 1, twice 0
2 | B | 2 | reply at 4 ms; handler entered at 5 ms, left at 518 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 2 | reply at 1 ms; handler entered at 2 ms, left at 518 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
2 | A | 3 | reply at 516 ms; handler entered at 1 ms, left at 512 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 3 | reply at 516 ms; handler entered at 1 ms, left at 512 ms; caller saw Cancelled (No message returned from method.); events 1 of 1, twice 0
2 | B | 3 | reply at 1 ms; handler entered at 2 ms, left at 512 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 3 | reply at 1 ms; handler entered at 2 ms, left at 512 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
3 | A | 1 | call's message entered before the first left (14 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 1 | call's message entered after the first left (2012 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 1 | call's message entered after the first left (2002 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
3 | A | 2 | call's message entered before the first left (14 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 2 | call's message entered after the first left (2006 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 2 | call's message entered after the first left (2016 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
3 | A | 3 | call's message entered before the first left (18 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 3 | call's message entered after the first left (2012 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 3 | call's message entered after the first left (2002 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
4 | A | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | A | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | A | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 1 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream '77e735c2-d1ad-465d-9107-295c3ae5a7fd', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 20 13
5 | B | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | C | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 2 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream '18c86ca4-59a3-4f14-a227-7b800a5ac588', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 2 20
5 | B | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | C | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 3 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream '39b3925e-706d-4040-80c5-e1b9bef2eb4a', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 14 8
5 | B | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | C | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
6 | A | 1 | caller saw FailedPrecondition (Move 1 was told to throw); runs 1; dead letters 0; events 0 of 0, twice 0
6 | B | 1 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
6 | C | 1 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
6 | A | 2 | caller saw FailedPrecondition (Move 1 was told to throw); runs 1; dead letters 0; events 0 of 0, twice 0
6 | B | 2 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
6 | C | 2 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
6 | A | 3 | caller saw FailedPrecondition (Move 1 was told to throw); runs 1; dead letters 0; events 0 of 0, twice 0
6 | B | 3 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
6 | C | 3 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0 of 0, twice 0
7 | A | 1 | caller saw Internal (Could not find an expected saga document of type Spike01.Cab for id '91f29061-b6b6-42f5-acb6-1de0f245938c'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 1 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 1 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | A | 2 | caller saw Internal (Could not find an expected saga document of type Spike01.Cab for id '2443b23b-20b3-4da4-94c7-50b20604b848'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 2 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 2 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | A | 3 | caller saw Internal (Could not find an expected saga document of type Spike01.Cab for id 'fffe5554-7e90-47df-b2c0-b99b1079953e'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 3 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 3 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
8 | B, killed on the reply | 1 | caller saw a reply with no 1 from 'service'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed in the handler | 1 | caller saw a reply with no 1 from 'service'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed on the reply | 1 | caller saw a reply with no 1 from 'handler'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed in the handler | 1 | caller saw a reply with no 1 from 'handler'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed on the reply | 2 | caller saw a reply with no 1 from 'service'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed in the handler | 2 | caller saw a reply with no 1 from 'service'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed on the reply | 2 | caller saw a reply with no 1 from 'handler'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed in the handler | 2 | caller saw a reply with no 1 from 'handler'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed on the reply | 3 | caller saw a reply with no 1 from 'service'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed in the handler | 3 | caller saw a reply with no 1 from 'service'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed on the reply | 3 | caller saw a reply with no 1 from 'handler'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed in the handler | 3 | caller saw a reply with no 1 from 'handler'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed on the reply | 4 | caller saw a reply with no 1 from 'service'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed in the handler | 4 | caller saw a reply with no 1 from 'service'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed on the reply | 4 | caller saw a reply with no 1 from 'handler'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed in the handler | 4 | caller saw a reply with no 1 from 'handler'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed on the reply | 5 | caller saw a reply with no 1 from 'service'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | B, killed in the handler | 5 | caller saw a reply with no 1 from 'service'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed on the reply | 5 | caller saw a reply with no 1 from 'handler'; at the kill the handler had not entered, with 0 events saved; after the restart it was handled; events in the stream 1
8 | C, killed in the handler | 5 | caller saw a reply with no 1 from 'handler'; at the kill the handler had entered, with 0 events saved; after the restart it was handled; events in the stream 1
```

## Finding

Wolverine's generated shim invokes the actor's message, so it runs at once, beside the actor's mailbox and not through it, and calls that overlap are refused: 18 of 20 in measure 5. Sending instead of forwarding lets the call be acknowledged in milliseconds while the mailbox keeps its order and loses nothing, even when the host is killed. B and C both do that and the measurements do not tell them apart, so they support B, as the one with less code.

## For the model

- The acknowledgement means only that the message is stored. A handler that throws, and a call for a cab that is not on shift, are both acknowledged, and then end as dead letters that the caller never hears of.
- No gRPC contract should use an actor's own message as its request with a generated shim. It compiles, and passes any test that makes one call at a time.
- A call into a cab is a command that is accepted, not answered. What came of it needs its own way back to the caller: an event, a message or a query.
- Whether a cab is on shift has to be checked before the reply, or handled by a `NotFound` method on the actor, if the caller is to be told. Neither was measured.
- A reply from A is the actor's own answer, after the work. Nothing here gives that and the mailbox together.

Nothing measured contradicts `docs/research/wolverine-7-actors-sagas-grpc.md` or Wolverine's docs at 7.2.0. The docs' tip that `InvokeAsync()` on an actor's message "still works" leaves out what measure 5 shows, and neither the actors page nor the gRPC pages say that a generated shim does just that.

**On WolverineFx 7.3.0.** The spike was run again on 2026-12-21 on Erik's PC, with Marten 10.5.0 and everything else as above. The finding and the shape it supports stand. Two results changed, each in 3 of 3 repeats, and both are fixes to the issues below:

- Measure 2, a cab that gives no reply: the caller now gets `Internal`, with a message that says the request was handled and its work may have been done. It was `Cancelled`.
- Measure 7, shape A, no such cab: the caller now gets `NotFound`. It was `Internal`.

Everything above this paragraph is as measured on 7.2.0.

## For JasperFx

Three issues drafted for JasperFx/wolverine, and opened on 2026-12-19 with the repros in full. A search of its issues on 2026-12-18 found none of them reported. All three are fixed in 7.3.0, the third in the docs, so the two repros now print the new answers and not the ones shown here.

### 1. A unary gRPC call whose handler returns nothing fails with `Cancelled`, after the work is done

Opened as [JasperFx/wolverine#6759](https://github.com/JasperFx/wolverine/issues/6759).

With WolverineFx.Grpc 7.2.0, when a handler succeeds but returns no response, `InvokeAsync<T>` returns null, the generated shim passes the null on, and the caller gets `Cancelled: No message returned from method.` The work is committed. A client that retries does it twice. A typed client from `AddWolverineGrpcClient<T>()` gets an `OperationCanceledException`, measured on 2026-12-19. Read in the source, the proto-first shim and a hand-written service that returns `Bus.InvokeAsync<T>()` behave the same. Only code-first was run.

It is easy to meet with an event-sourced saga or actor, whose return values are events and not responses.

Repro, with no database: `repro/no-reply.cs`. It prints:

```text
The caller got Cancelled: No message returned from method.
The handler finished 1 time(s)
InvokeAsync<Taken>() on the bus returned null
```

Suggested: have the shim answer with an error that names the message type and says that the handler gave no response. A startup check can't be exact, because a reply is matched at run time by the type of what the handler cascades. A warning where the handler's return types plainly can't hold the reply is as far as it goes (see the issue's comment of 2026-12-19).

### 2. `UnknownSagaException` reaches a gRPC caller as `Internal`

Opened as [JasperFx/wolverine#6760](https://github.com/JasperFx/wolverine/issues/6760).

A call for a saga or actor that does not exist throws `UnknownSagaException`, which `WolverineGrpcExceptionMapper` does not list, so the caller gets `Internal`. `RequiredDataMissingException`, for a missing aggregate, is `NotFound`. A caller cannot tell a missing saga from a server fault.

Repro, with no database: `repro/unknown-saga.cs`. It prints:

```text
The caller got Internal: Could not find an expected saga document of type Order for id 'none'. Note: new Sagas will not be available in storage until the first message succeeds.
```

Suggested: map it to `NotFound`.

### 3. Docs: say that a gRPC shim bypasses an actor's mailbox

Opened as [JasperFx/wolverine#6761](https://github.com/JasperFx/wolverine/issues/6761).

A contract whose request is an actor's message gets a generated shim that calls `InvokeAsync`, which runs outside the mailbox. Nothing warns of it. With 20 calls at once to one event-sourced actor, 18 were refused with `Aborted`.

Repro: this spike, with `-- only 5`.

Suggested: a warning on the actors page and the gRPC handlers page, with the send-and-acknowledge shape beside it. A startup warning when a generated shim's request is handled by an actor would be better still, or a gRPC counterpart of `AcceptedOperation<TActor>`.

## Posts

None yet.
