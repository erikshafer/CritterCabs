# Spike 2: an actor calls another service

*Measured on 2026-12-18 (US Central) on Erik's PC, with WolverineFx 7.2.0, Marten 10.4.0, SDK 11.0.101 and `postgres:19.0`. The cab is an `EventSourcedActor`, each service is one node with its own message storage, and the contracts are code-first.*

## Question

How does an actor make a call to another service that survives a failure: a cascaded message, a typed gRPC client and `[Deduplicated]`? And does Wolverine have a gRPC message transport?

## Built

One program. It starts PostgreSQL, a caller with the cab actor, and another service that saves one row for each piece of work it does. Where a measure kills a service, that service runs in a process of its own.

- **A, call inside.** The cab's handler makes the call, with a typed client.
- **B, cascade, then call.** The cab cascades a message to a durable local queue. An ordinary handler makes the call and cascades the outcome back to the cab.
- **C, cascade, then call with a key.** As B, with the message's id sent as `idempotency-key`, and `[Deduplicated]` on the gRPC method.
- **C, key in the handler.** Added by the pass. The key is on the request, and `[Deduplicated]` is on the handler behind the method, so that the key is claimed in the transaction that saves the work.
- **D, message transport.** The cab cascades a message that Wolverine's gRPC transport carries, with the endpoints in the buffered mode they have by default.
- **D, inline.** Added by the pass. As D, with both endpoints in inline mode.

The caller tries a failed call again for up to 7 seconds, but only when the failure may pass: the service is down, the connection broke, or the call was cancelled.

Run it from the repo root, with Docker running. It takes about 70 seconds:

```sh
dotnet run --project spikes/02-actor-calls-a-service
```

`-- only 3 5` runs only those measures. The repros under `repro/` run by themselves.

**How the failures were made:**

- **Measure 2.** The other service is stopped, and started again 3 seconds later. The caller uses `127.0.0.1` and not `localhost`. Windows takes 2 seconds to refuse a closed port on each of `localhost`'s two addresses, and in a trial one call waited out the whole outage.
- **Measure 3.** An interceptor in the other service resets the call's stream, once, after the method has finished, with its work saved and its key kept.
- **Measure 4.** A Marten session listener throws, once, just before the cab's event is saved.
- **Measures 5 to 7.** The process to be killed writes to a table that it has reached the moment, and waits there. The program kills it only after it reads that, and then reads the rows and events before the restart. The moments are: after the cab's commit and before Wolverine sends anything (5), after the reply and before anything is saved (6), and in the other service's handler, before its save (7).

## Measured

**In short.** Every repeat of a measure agreed with the others, apart from the times, the number of retries in measure 7, and measure 9.

| No. | Measure | A | B | C | C, key in the handler | D | D, inline |
|---|---|---|---|---|---|---|---|
| 1 | Mailbox held, with a 500 ms call | About 510 ms | About 5 ms | About 5 ms | About 5 ms | About 6 ms | About 515 ms |
| 2 | The service is down for 3 s | Done once; the cab was held all that time | Done once | Done once | Done once | Done once | **Never done** |
| 3 | The reply is lost | **Done twice** | **Done twice** | Done once; refused as a duplicate | Done once; the cab was told of a failure | | |
| 4 | The cab's save fails once | **Done twice** | Done once | Done once | Done once | Done once | Done once |
| 5 | The caller is killed before the call | | Done once | Done once | Done once | **Never done** | **Never done** |
| 6 | The caller is killed after the work | **Done twice** | **Done twice** | Done once; refused as a duplicate | Done once; the cab was told of a failure | | |
| 7 | The other service is killed in the work | | | **Never done**; refused as a duplicate | Done once | | |
| 8 | The work is refused for good | The cab is not told | The cab is told, by a fault | As B | As B | As B | As B |
| 9 | 20 messages at once | | Out of order | Out of order | Out of order | Out of order in 1 of 3 | In order |

In measure 8 no shape tried the work again. In A the cab's own message ended as a dead letter, and its event was not saved.

**Every line**, as number, shape, repeat and result. "Rows" counts the work done. Times are from when the cab's handler began, and the first repeat of measure 1 includes warming up.

```text
1 | A | 1 | rows 1; the cab learned 'done' at 632 ms; its next message was handled at 635 ms
1 | B | 1 | rows 1; the cab learned 'done' at 788 ms; its next message was handled at 92 ms
1 | C | 1 | rows 1; the cab learned 'done' at 788 ms; its next message was handled at 92 ms
1 | C, key in the handler | 1 | rows 1; the cab learned 'done' at 797 ms; its next message was handled at 92 ms
1 | D | 1 | rows 1; the cab learned 'done' at 788 ms; its next message was handled at 137 ms
1 | D, inline | 1 | rows 1; the cab learned 'done' at 788 ms; its next message was handled at 732 ms
1 | A | 2 | rows 1; the cab learned 'done' at 520 ms; its next message was handled at 522 ms
1 | B | 2 | rows 1; the cab learned 'done' at 526 ms; its next message was handled at 5 ms
1 | C | 2 | rows 1; the cab learned 'done' at 527 ms; its next message was handled at 5 ms
1 | C, key in the handler | 2 | rows 1; the cab learned 'done' at 525 ms; its next message was handled at 5 ms
1 | D | 2 | rows 1; the cab learned 'done' at 532 ms; its next message was handled at 7 ms
1 | D, inline | 2 | rows 1; the cab learned 'done' at 526 ms; its next message was handled at 521 ms
1 | A | 3 | rows 1; the cab learned 'done' at 510 ms; its next message was handled at 512 ms
1 | B | 3 | rows 1; the cab learned 'done' at 516 ms; its next message was handled at 5 ms
1 | C | 3 | rows 1; the cab learned 'done' at 516 ms; its next message was handled at 5 ms
1 | C, key in the handler | 3 | rows 1; the cab learned 'done' at 515 ms; its next message was handled at 5 ms
1 | D | 3 | rows 1; the cab learned 'done' at 514 ms; its next message was handled at 5 ms
1 | D, inline | 3 | rows 1; the cab learned 'done' at 516 ms; its next message was handled at 512 ms
2 | A | 1 | the service was back at 3003 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 4 times; its event was saved at 3848 ms; the cab learned 'done' at 3848 ms
2 | B | 1 | the service was back at 2963 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 12 ms; the cab learned 'done' at 3815 ms
2 | C | 1 | the service was back at 2963 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 12 ms; the cab learned 'done' at 3843 ms
2 | C, key in the handler | 1 | the service was back at 2963 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 12 ms; the cab learned 'done' at 3845 ms
2 | D | 1 | the service was back at 2963 ms; rows 1; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 11 ms; the cab learned 'done' at 3491 ms
2 | D, inline | 1 | the service was back at 2963 ms; rows 0; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 12 ms; the cab learned 'nothing'
2 | A | 2 | the service was back at 2951 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 4 times; its event was saved at 3888 ms; the cab learned 'done' at 3888 ms
2 | B | 2 | the service was back at 3000 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 5 ms; the cab learned 'done' at 3932 ms
2 | C | 2 | the service was back at 3000 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 5 ms; the cab learned 'done' at 3938 ms
2 | C, key in the handler | 2 | the service was back at 3000 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 5 ms; the cab learned 'done' at 3934 ms
2 | D | 2 | the service was back at 3000 ms; rows 1; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 4 ms; the cab learned 'done' at 4103 ms
2 | D, inline | 2 | the service was back at 3000 ms; rows 0; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 5 ms; the cab learned 'nothing'
2 | A | 3 | the service was back at 2956 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 4 times; its event was saved at 3886 ms; the cab learned 'done' at 3887 ms
2 | B | 3 | the service was back at 3005 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 5 ms; the cab learned 'done' at 3944 ms
2 | C | 3 | the service was back at 3005 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 4 ms; the cab learned 'done' at 3944 ms
2 | C, key in the handler | 3 | the service was back at 3005 ms; rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the cab's handler ran 1 times; its event was saved at 4 ms; the cab learned 'done' at 3944 ms
2 | D | 3 | the service was back at 3005 ms; rows 1; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 4 ms; the cab learned 'done' at 4112 ms
2 | D, inline | 3 | the service was back at 3005 ms; rows 0; calls 0; the caller saw no failure; the cab's handler ran 1 times; its event was saved at 4 ms; the cab learned 'nothing'
3 | A | 1 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | B | 1 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | C | 1 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal), 1 x RpcException (AlreadyExists); rows 1; the cab learned 'refused as a duplicate'
3 | C, key in the handler | 1 | replies lost 1; calls 6; the caller saw 1 x RpcException (Internal), 5 x OperationCanceledException (Cancelled); rows 1; the cab learned 'a fault, System.OperationCanceledException'
3 | A | 2 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | B | 2 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | C | 2 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal), 1 x RpcException (AlreadyExists); rows 1; the cab learned 'refused as a duplicate'
3 | C, key in the handler | 2 | replies lost 1; calls 6; the caller saw 1 x RpcException (Internal), 5 x OperationCanceledException (Cancelled); rows 1; the cab learned 'a fault, System.OperationCanceledException'
3 | A | 3 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | B | 3 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal); rows 2; the cab learned 'done'
3 | C | 3 | replies lost 1; calls 2; the caller saw 1 x RpcException (Internal), 1 x RpcException (AlreadyExists); rows 1; the cab learned 'refused as a duplicate'
3 | C, key in the handler | 3 | replies lost 1; calls 6; the caller saw 1 x RpcException (Internal), 5 x OperationCanceledException (Cancelled); rows 1; the cab learned 'a fault, System.OperationCanceledException'
4 | A | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 2; the cab learned 'done'
4 | B | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C, key in the handler | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D, inline | 1 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | A | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 2; the cab learned 'done'
4 | B | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C, key in the handler | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D, inline | 2 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | A | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 2; the cab learned 'done'
4 | B | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | C, key in the handler | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
4 | D, inline | 3 | saves failed 1; the cab's handler ran 2 times; its event saved 1 times; rows 1; the cab learned 'done'
5 | B | 1 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C | 1 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C, key in the handler | 1 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | D | 1 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | D, inline | 1 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | B | 2 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C | 2 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C, key in the handler | 2 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | D | 2 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | D, inline | 2 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | B | 3 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C | 3 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C, key in the handler | 3 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | D | 3 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | D, inline | 3 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | B | 4 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C | 4 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C, key in the handler | 4 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | D | 4 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | D, inline | 4 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | B | 5 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C | 5 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | C, key in the handler | 5 | at the kill: events 1, rows 0; after the restart: events 1, rows 1; calls 1; the caller saw no failure; the cab learned 'done'
5 | D | 5 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
5 | D, inline | 5 | at the kill: events 1, rows 0; after the restart: events 1, rows 0; calls 0; the caller saw no failure; the cab learned 'nothing'
6 | A | 1 | at the kill: events 0, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | B | 1 | at the kill: events 1, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | C | 1 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 2; the caller saw 1 x RpcException (AlreadyExists); the cab learned 'refused as a duplicate'
6 | C, key in the handler | 1 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 7; the caller saw 6 x OperationCanceledException (Cancelled); the cab learned 'a fault, System.OperationCanceledException'
6 | A | 2 | at the kill: events 0, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | B | 2 | at the kill: events 1, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | C | 2 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 2; the caller saw 1 x RpcException (AlreadyExists); the cab learned 'refused as a duplicate'
6 | C, key in the handler | 2 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 7; the caller saw 6 x OperationCanceledException (Cancelled); the cab learned 'a fault, System.OperationCanceledException'
6 | A | 3 | at the kill: events 0, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | B | 3 | at the kill: events 1, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | C | 3 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 2; the caller saw 1 x RpcException (AlreadyExists); the cab learned 'refused as a duplicate'
6 | C, key in the handler | 3 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 7; the caller saw 6 x OperationCanceledException (Cancelled); the cab learned 'a fault, System.OperationCanceledException'
6 | A | 4 | at the kill: events 0, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | B | 4 | at the kill: events 1, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | C | 4 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 2; the caller saw 1 x RpcException (AlreadyExists); the cab learned 'refused as a duplicate'
6 | C, key in the handler | 4 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 7; the caller saw 6 x OperationCanceledException (Cancelled); the cab learned 'a fault, System.OperationCanceledException'
6 | A | 5 | at the kill: events 0, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | B | 5 | at the kill: events 1, rows 1; after the restart: events 1, rows 2; calls 2; the caller saw no failure; the cab learned 'done'
6 | C | 5 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 2; the caller saw 1 x RpcException (AlreadyExists); the cab learned 'refused as a duplicate'
6 | C, key in the handler | 5 | at the kill: events 1, rows 1; after the restart: events 1, rows 1; calls 7; the caller saw 6 x OperationCanceledException (Cancelled); the cab learned 'a fault, System.OperationCanceledException'
7 | C | 1 | at the kill: claims 1, rows 0; after the restart: rows 0; calls 4; the caller saw 3 x RpcException (Unavailable), 1 x RpcException (AlreadyExists); the work was begun 1 times; the cab learned 'refused as a duplicate'
7 | C, key in the handler | 1 | at the kill: claims 0, rows 0; after the restart: rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the work was begun 2 times; the cab learned 'done'
7 | C | 2 | at the kill: claims 1, rows 0; after the restart: rows 0; calls 4; the caller saw 3 x RpcException (Unavailable), 1 x RpcException (AlreadyExists); the work was begun 1 times; the cab learned 'refused as a duplicate'
7 | C, key in the handler | 2 | at the kill: claims 0, rows 0; after the restart: rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the work was begun 2 times; the cab learned 'done'
7 | C | 3 | at the kill: claims 1, rows 0; after the restart: rows 0; calls 4; the caller saw 3 x RpcException (Unavailable), 1 x RpcException (AlreadyExists); the work was begun 1 times; the cab learned 'refused as a duplicate'
7 | C, key in the handler | 3 | at the kill: claims 0, rows 0; after the restart: rows 1; calls 4; the caller saw 3 x RpcException (Unavailable); the work was begun 2 times; the cab learned 'done'
7 | C | 4 | at the kill: claims 1, rows 0; after the restart: rows 0; calls 2; the caller saw 1 x RpcException (Unavailable), 1 x RpcException (AlreadyExists); the work was begun 1 times; the cab learned 'refused as a duplicate'
7 | C, key in the handler | 4 | at the kill: claims 0, rows 0; after the restart: rows 1; calls 2; the caller saw 1 x RpcException (Unavailable); the work was begun 2 times; the cab learned 'done'
7 | C | 5 | at the kill: claims 1, rows 0; after the restart: rows 0; calls 2; the caller saw 1 x RpcException (Unavailable), 1 x RpcException (AlreadyExists); the work was begun 1 times; the cab learned 'refused as a duplicate'
7 | C, key in the handler | 5 | at the kill: claims 0, rows 0; after the restart: rows 1; calls 2; the caller saw 1 x RpcException (Unavailable); the work was begun 2 times; the cab learned 'done'
8 | A | 1 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 0 times; the cab learned 'nothing'; dead letters at the caller: Spike02.AskInside, System.InvalidOperationException
8 | B | 1 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C | 1 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C, key in the handler | 1 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | D | 1 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.WorkOrder, Spike02.WorkRefusedException
8 | D, inline | 1 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.InlineWorkOrder, Spike02.WorkRefusedException
8 | A | 2 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 0 times; the cab learned 'nothing'; dead letters at the caller: Spike02.AskInside, System.InvalidOperationException
8 | B | 2 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C | 2 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C, key in the handler | 2 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | D | 2 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.WorkOrder, Spike02.WorkRefusedException
8 | D, inline | 2 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.InlineWorkOrder, Spike02.WorkRefusedException
8 | A | 3 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 0 times; the cab learned 'nothing'; dead letters at the caller: Spike02.AskInside, System.InvalidOperationException
8 | B | 3 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C | 3 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | C, key in the handler | 3 | calls 1; the caller saw 1 x InvalidOperationException (FailedPrecondition); the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, System.InvalidOperationException'; dead letters at the caller: Spike02.CallWork, System.InvalidOperationException
8 | D | 3 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.WorkOrder, Spike02.WorkRefusedException
8 | D, inline | 3 | calls 0; the caller saw no failure; the work was tried 1 times; rows 0; the cab's event saved 1 times; the cab learned 'a fault, Spike02.WorkRefusedException'; dead letters at the other service: Spike02.InlineWorkOrder, Spike02.WorkRefusedException
9 | B | 1 | the work was done out of order (1 3 2 4 6 5 7 8 9 10 13 11 18 17 19 16 15 14 12 20); rows 20
9 | C | 1 | the work was done out of order (13 10 6 8 9 1 2 7 12 5 4 3 11 14 17 16 15 18 19 20); rows 20
9 | C, key in the handler | 1 | the work was done out of order (5 8 6 9 3 2 1 4 7 10 11 12 13 14 16 15 17 18 19 20); rows 20
9 | D | 1 | the work was done out of order (1 2 3 4 5 6 7 8 11 9 10 12 14 13 15 17 16 18 19 20); rows 20
9 | D, inline | 1 | the work was done in order; rows 20
9 | B | 2 | the work was done out of order (17 11 12 1 14 13 5 6 15 16 10 3 7 18 20 9 2 19 8 4); rows 20
9 | C | 2 | the work was done out of order (7 2 5 6 4 3 1 8 9 10 16 18 11 12 14 15 13 17 19 20); rows 20
9 | C, key in the handler | 2 | the work was done out of order (2 1 3 5 4 10 9 8 7 11 6 12 17 16 15 13 14 18 19 20); rows 20
9 | D | 2 | the work was done in order; rows 20
9 | D, inline | 2 | the work was done in order; rows 20
9 | B | 3 | the work was done out of order (4 3 16 2 17 7 18 19 8 6 5 11 1 9 14 10 12 20 15 13); rows 20
9 | C | 3 | the work was done out of order (4 1 6 5 9 7 8 2 3 10 11 12 13 14 16 17 19 18 20 15); rows 20
9 | C, key in the handler | 3 | the work was done out of order (14 2 13 19 3 10 1 15 20 12 7 4 6 16 5 11 9 17 18 8); rows 20
9 | D | 3 | the work was done in order; rows 20
9 | D, inline | 3 | the work was done in order; rows 20
10 | D, sender, nothing asked | 1 | accepted, and the endpoint is BufferedInMemory
10 | D, sender, inline | 1 | accepted, and the endpoint is Inline
10 | D, sender, buffered | 1 | accepted, and the endpoint is BufferedInMemory
10 | D, sender, durable | 1 | refused at startup with InvalidOperationException: Endpoint of type GrpcEndpoint does not support EndpointMode.Durable
10 | D, sender, durable by policy | 1 | accepted, and the endpoint is BufferedInMemory
10 | D, listener, nothing asked | 1 | accepted, and the endpoint is BufferedInMemory
10 | D, listener, inline | 1 | accepted, and the endpoint is Inline
10 | D, listener, buffered | 1 | accepted, and the endpoint is BufferedInMemory
10 | D, listener, durable | 1 | refused at startup with InvalidOperationException: Endpoint of type GrpcEndpoint does not support EndpointMode.Durable
10 | D, listener, durable by policy | 1 | accepted, and the endpoint is BufferedInMemory
```

## Finding

The cab cascades a message to a durable local queue, whose handler makes the call: that never lost the cab's request and never held its mailbox, but none of the four shapes gets the work done exactly once through every failure. Without a key the work was done twice, and with `[Deduplicated]` on the gRPC method it was never done at all when the other service was killed in the middle of it. C is the nearest of the four, and claiming the key in the other service's handler closed that gap, though its caller then cannot tell a duplicate from a failure.

Yes, Wolverine has a gRPC message transport, but it is not durable: a cab's message was lost in all 10 kills.

A caller should treat a call refused as a duplicate as "claimed, outcome unknown" and not as done. It should ask the other service whether the work exists.

## For the model

- A cab never calls another service in its own handler. It cascades a message, and the outcome comes back to it as another message.
- Each such call has three outcomes to model: done, refused for good, and unknown. `Handle(Fault<T>)` on the cab tells it when its message ends as a dead letter.
- The other service claims the key in the transaction that saves its work. With Wolverine today that is `[Deduplicated]` on the handler, and the caller needs a way to ask what became of a key.
- The key here was the cascaded message's id, which is the same on every retry. A key from the business, such as the cab and the number of the ask, would also catch a cab that asks twice. That was not measured.
- The other service does not get the messages in the order they were cascaded. Order has to be in the data, or the queue has to keep it, which was not measured.

**Against what was read.** Nothing measured contradicts `docs/research/wolverine-7-actors-sagas-grpc.md` or Wolverine's docs at 7.2.0. Two lines of the research note can now be read with more behind them. Line 51, on the durable shape, holds, but a key on the gRPC method is not safe when the other service is killed. Line 62 asks whether a gRPC message transport exists, and it does. In Wolverine's docs, the gRPC deduplication page says of a failed call that "a retry with the same key gets through", and leaves out the hard kill that the idempotency page names.

## For JasperFx

Two issues and one comment drafted for JasperFx/wolverine. None is opened. A search of its issues on 2026-12-18 found neither issue reported.

### 1. gRPC: a hard kill strands a `[Deduplicated]` key, and the retry is told the call "has already been handled"

A `[Deduplicated]` gRPC method commits its claim before the handler runs. If the process is killed in the handler, the claim stays. Every retry with the same key is then refused with `AlreadyExists: A call with this 'idempotency-key' has already been handled`, for 24 hours by default, though the work was never done. In 5 kills out of 5, the work was lost.

The idempotency page says so, in its last point under "When a node dies mid-handler". The gRPC deduplication page does not. Under "Failed calls do not poison the key" it says that a retry with the same key gets through.

Versions: WolverineFx.Grpc and WolverineFx.Marten 7.2.0, Marten 10.4.0, .NET SDK 11.0.101, PostgreSQL 19.0.

Repro: `repro/stranded-key.cs`, run twice against an empty database. The first run kills itself in the handler. It prints:

```text
First run: the handler will kill this process
```

```text
The caller got AlreadyExists: A call with this 'idempotency-key' has already been handled
Orders saved: 0
```

The ask: say on the gRPC page that a hard kill strands the key, and show `[Deduplicated]` on a handler that commits through Marten, whose claim is in the handler's transaction. In the same measure that variant did the work once, 5 times out of 5.

Possible follow-ups:

- A refusal that does not say "handled" while the first call's outcome is not known.
- Let a retry of the same message take the claim over, as a recovered message does in a handler. The typed client already sends `message-id` with each call.

### 2. Docs: the gRPC message transport has no page, and is not durable

`ListenAtGrpcPort()` and `ToGrpcEndpoint()` are public in WolverineFx.Grpc 7.2.0, and the docs do not mention them. Someone who finds them has no way to learn these things:

- They accept inline and buffered modes only. `UseDurableOutbox()` and `UseDurableInbox()` are refused at startup, but `UseDurableOutboxOnAllSendingEndpoints()` and `UseDurableInboxOnAllListeners()` skip them and say nothing.
- A message is lost when the sender is killed between its commit and the send: 10 out of 10. With `SendInline()` it is also lost when the receiver is down: 3 out of 3, with an error in the log and no dead letter.
- The listener binds every network interface, without TLS.

Versions: WolverineFx.Grpc 7.2.0, .NET SDK 11.0.101.

Repro, with no database: `repro/not-durable.cs`. It prints, beside a warning that no handlers were found:

```text
UseDurableOutbox(): InvalidOperationException: Endpoint of type GrpcEndpoint does not support EndpointMode.Durable
UseDurableOutboxOnAllSendingEndpoints(): accepted, and the endpoint is BufferedInMemory
```

The ask: a page for the transport that says when to use it and what it does not promise.

Possible follow-ups:

- A warning at startup when a durability policy skips an endpoint.
- Durable mode for the gRPC transport.

### 3. A comment for [JasperFx/wolverine#6759](https://github.com/JasperFx/wolverine/issues/6759)

> A duplicate meets this too. When a gRPC method's request is handled by a `[Deduplicated]` message handler, a repeat is discarded, `InvokeAsync<T>()` gives no response, and the caller gets `Cancelled: No message returned from method.` It cannot tell "already done" from a cancelled call, so it tries again and fails every time. In a measurement with a reply lost after the work was saved, all 5 retries ended this way, 3 times out of 3. `AlreadyExists`, which a `[Deduplicated]` gRPC method answers, would say it.

Repro: this spike, with `-- only 3`, shape "C, key in the handler".

## Posts

None yet.
