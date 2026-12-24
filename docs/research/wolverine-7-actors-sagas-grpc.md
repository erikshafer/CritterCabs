# Wolverine 7: actors, sagas and gRPC

*Read from JasperFx's public docs and posts on 2026-12-18, before CritterCabs' footing. Nothing here was measured. Where a spike measures one of these points, its findings note is the better source.*

## Actors

Actors are in the WolverineFx.Actors package, new in Wolverine 7.0.

- An actor is a saga kept in memory on exactly one node, with a mailbox. It follows the saga conventions (`Start`, `Handle`, `NotFound`, `MarkCompleted()`), plus `StartOrHandle`. The base types are `Actor` and `EventSourcedActor`. `[Actor("alias")]` names it, and its identity is `actor://alias/{id}`, or `actor://alias/{tenant}/{id}`. The alias must stay stable.
- It is durable first: state is saved on every message. A failure discards the in-memory copy, and the retry reloads it.
- It is opt-in, through `opts.UseActors(...)`. `GlobalPartitioned(...)` sets the slots; one node owns a slot at a time; sharded queues from PostgreSQL, SQL Server, RabbitMQ, SQS, Azure Service Bus or Kafka carry them. The topology must be durable. It adds the tables `wolverine_actors` and `wolverine_actor_reminders`.
- `ForActor<T>` sets, for one type, its own slots, `IdleTimeout` (passivation), `MaxConcurrentActorsPerSlot` and `KeepCompletedFor`.
- State is stored in saga tables, as documents in Marten, Polecat or Fisher, through EF Core, or as an event stream (`EventSourcedActor`) in Marten, Polecat or Fisher.
- Reminders: `[ActorReminder]` on the type for recurring ones; `ScheduleReminder` and `CancelReminder` in a handler, one-time, by interval or by cron. A reused name replaces. They follow the registered `TimeProvider`.
- `IActorRegistry` starts, finds, queries, counts, stops, passivates, pauses and resumes actors, and controls their reminders. A pause holds the mailbox in order and survives a handover.
- Long work is done in steps, one chunk a message with the cursor saved alongside, or in one long handler that takes an `ActorStep` for progress and cancellation.
- An HTTP endpoint can return `AcceptedOperation<TActor>`: a 202 with a status endpoint.
- CritterWatch 2 has an Actor Explorer.

The limits the docs state:

- `InvokeAsync()` on an actor's message runs at once, outside the mailbox. Send instead.
- Request and reply between two actors can deadlock.
- No read-only handlers beside the mailbox. A message type that an actor handles cannot be handled anywhere else.
- No streams, no supervision trees, and no pinning one actor to a node.
- JasperFx's guide for Orleans and Akka.NET users says actors suit the volumes of business systems. It names presence, multiplayer games, thousands of messages a second for one key, and request and reply against objects held in memory as poor fits. It lists devices, one actor for each, as a good one.

What follows for CritterCabs: a cab on shift fits. Its raw GPS feed does not; only position changes that matter should reach the actor.

## Long-running workflows

- Workflow-as-code, `[DurableWorkflow]` with `IWorkflowContext`, did not ship. It was spiked and parked on 2026-11-20 (Wolverine issue 5405).
- What ships is sagas, made stronger: compensation (`CompensatingSaga`, `Compensate` methods, an undo stack); faults routed to a saga (`Handle(Fault<T>)`); event-sourced sagas on Marten, Polecat and Fisher; one message at a time for a saga, from 7.1; parent and child sagas, from 7.2; scheduled messages and saga timeouts that can be cancelled and rescheduled; `saga-flow`, which draws a saga as a Mermaid diagram.
- JasperFx's guidance: a saga for a flow that mostly waits and reacts; an actor for long work with progress and cancellation, and for heavy fan-in; an event-sourced saga when the history should be domain events.

## gRPC

- A gRPC service in WolverineFx.Grpc is a thin shim over `IMessageBus.InvokeAsync` or `StreamAsync`. The handler is an ordinary Wolverine handler.
- Proto-first contracts have all four call shapes generated. Code-first contracts have unary, server streaming and client streaming generated; bidirectional is written by hand.
- `AddWolverineGrpcClient<T>()` gives a typed client that carries Wolverine's envelope headers and maps `RpcException` to typed exceptions. Spike 6 measured that with a `.proto` contract it does not carry the right headers: every call has one wrong correlation id and no tenant id.
- Errors follow AIP-193. `[Deduplicated]` gives idempotency keys.
- A saga reached over a gRPC hop must be identified by a member of the message. The saga id header does not cross the hop.
- Before-middleware and `Validate` are not woven into client-streaming or bidirectional methods.

## Where actors and gRPC meet

Neither set of pages mentions the other. Reading both together:

1. The shim invokes, and an invoke on an actor's message bypasses the mailbox. A unary call that must respect the mailbox has to acknowledge and send, then report the outcome some other way. HTTP has `AcceptedOperation<TActor>` for this. Nothing like it is documented for gRPC.
2. An actor's identity is matched as a saga's is, so the actor's id belongs on the request message.
3. A gRPC call made inside a handler is not in the outbox. The durable shape is a cascaded message whose handler makes the call, with retries and an idempotency key.

## Around them

- Wolverine 7 loads pre-generated code in production. A Release build without `codegen write` fails at startup.
- The `critterstack` CLI has `import-event-model` and `describe-event-model`. Wolverine has `write-specs`, which writes a Bobcat spec for each example on the board, and `scaffold`.
- Bobcat has `WhenTimePasses`.

## Not verified

- Whether WolverineFx.Bobcat has steps for actors.
- Whether a gRPC message transport exists. An old package description mentions one; the current docs page does not.
- The 7.1 and 7.2 release notes themselves. What is said of them here is from JasperFx's post of 2026-12-16.

## Sources

- [Critter Stack 2027 is Here](https://jasperfx.net/news/critter-stack-on-net-11-is-here.html)
- [Actors in Wolverine 7](https://jasperfx.net/news/actors-in-wolverine-7)
- [Long Running Workflows with the Critter Stack](https://jasperfx.net/news/wolverine-for-long-running-workflows)
- [Actors guide](https://wolverinefx.net/guide/durability/actors)
- [Wolverine for Orleans and Akka.NET Users](https://wolverinefx.net/introduction/from-orleans-and-akka)
- [gRPC guide](https://wolverinefx.net/guide/grpc/), with its [streaming](https://wolverinefx.net/guide/grpc/streaming) and [sagas](https://wolverinefx.net/guide/grpc/sagas) pages
- [Wolverine issue 5405, durable workflow-as-code](https://github.com/JasperFx/wolverine/issues/5405)
- [Wolverine issue 5599, the actors epic](https://github.com/JasperFx/wolverine/issues/5599)
