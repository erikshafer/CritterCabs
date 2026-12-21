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
| 9 | 20 messages at once | | Order not kept | Order not kept | Order not kept | Out of order in 1 of 3 | In order |

**Two measures vary between runs.** In measure 9, how far B, C and D leave the order changes with the run: on the look-over's run B and C mostly kept it. Read the row as "order is not promised", and not as "always out of order". In measure 7 the caller makes two calls or four, depending on what else is running. With `-- only 7` it makes two. The outcome was the same in every repeat.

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
- The other service claims the key in the transaction that saves its work. With Wolverine today that is `[Deduplicated]` on the handler, and the caller needs a way to ask what became of a key. A repeat then reaches the caller as `Cancelled`, and Wolverine's idempotency page calls deduplication on a handler "fire-and-forget only", so a caller that waits for a reply is outside what it promises.
- The key here was the cascaded message's id, which is the same on every retry. A key from the business, such as the cab and the number of the ask, would also catch a cab that asks twice. That was not measured.
- The other service does not get the messages in the order they were cascaded. Order has to be in the data, or the queue has to keep it, which was not measured.

**Against what was read.** Two lines of Wolverine's docs at 7.2.0 need a caveat here:

- The gRPC deduplication page says, under "Failed calls do not poison the key", that "a retry with the same key gets through". After a hard kill it did not, 5 times out of 5 (measure 7). The sentence is about a call that throws, so the page leaves the hard kill out and does not deny it. The idempotency page names it.
- The runtime page calls inline endpoints "safer" for delivery when there is no durable inbox or outbox. On the gRPC transport, with the service down, inline lost the message 3 times out of 3 and buffered delivered it 3 times out of 3 (measure 2). The verification below found why: Wolverine's inline sender tries again for about 0.4 seconds, and then drops the message.

Nothing contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, but two of its lines can now be read with more behind them. Line 51, on the durable shape, holds, but a key on the gRPC method is not safe when the other service is killed. Line 62 asks whether a gRPC message transport exists, and it does.

**On WolverineFx 7.3.0.** The spike and the stranded-key repro were run again on 2026-12-21 on Erik's PC, with Marten 10.5.0 and everything else as above. Everything above this paragraph is as measured on 7.2.0. What changed:

- **C, key in the handler: the caller can now tell a duplicate from a failure.** In measures 3 and 6, in every repeat, a repeat reaches the caller as `AlreadyExists`, after 2 calls and not 6 or 7, and the cab learns "refused as a duplicate" and not a fault. The work is still done once.
- **C, key on the method: a hard kill still strands the key by default.** Measure 7 is still never done, 5 times out of 5. 7.3.0 adds a lease, off unless asked for: with `[Deduplicated(LeaseInSeconds = 10)]` in the stranded-key repro, a retry 1.9 seconds after the kill was refused, and one 22.8 seconds after it got a reply, with the order saved. Without the lease, a retry 41.5 seconds after the kill was still refused.
- **The lease has a cost, read in the docs and not measured:** a call that runs longer than its lease can be taken over by a retry, and then the work is done twice.

What did not change: the cab still cascades to a durable local queue, the gRPC message transport is still not durable, and a call refused as a duplicate still means "claimed, outcome unknown". Whether CritterCabs claims the key in the handler or on the method with a lease is not ruled. The measurements support the handler, which needs no lease to size.

Two notes above did not hold in this run. In measure 9, D was out of order in 2 of 3 repeats and not 1. In measure 7, `-- only 7` made four calls in one of its repeats and two in the others.

## For JasperFx

Posted on JasperFx/wolverine on 2026-12-18 (US Central), on Erik's yes. Each holds its repro in full. An independent thread then checked them and ran every repro again: none was wrong in its main point, and three needed corrections, which were posted as comments on Erik's choice. All are closed in 7.3.0: the docs now say what was asked, a discarded duplicate is `AlreadyExists`, and the lease is the way out of a stranded key.

1. [JasperFx/wolverine#6762](https://github.com/JasperFx/wolverine/issues/6762), an issue. A hard kill strands a `[Deduplicated]` gRPC key, and the docs say that a retry gets through. It asks for the docs to say so. The closed [#4566](https://github.com/JasperFx/wolverine/issues/4566) explains why the claim on a gRPC method cannot be in a transaction. [Corrected in a comment](https://github.com/JasperFx/wolverine/issues/6762#issuecomment-7860079425): the typed client sends `id` and not `message-id`, and the handler variant has the cost named under "For the model".
2. [JasperFx/wolverine#6763](https://github.com/JasperFx/wolverine/issues/6763), an issue. The gRPC message transport has no docs page and is never durable, and the durability policies skip it without a warning. [Corrected in a comment](https://github.com/JasperFx/wolverine/issues/6763#issuecomment-7860080065), with the cause of the inline loss.
3. [A comment on JasperFx/wolverine#6759](https://github.com/JasperFx/wolverine/issues/6759#issuecomment-7859522437). A duplicate that a `[Deduplicated]` handler discards reaches the gRPC caller as `Cancelled`, like any handler that gives no response. [A second comment](https://github.com/JasperFx/wolverine/issues/6759#issuecomment-7860079774) adds to the issue and corrects the first.

## Posts

None yet.
