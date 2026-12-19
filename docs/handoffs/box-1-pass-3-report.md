# Report: box 1 · pass 3

## Plan

1. Write the caller, with the cab actor and shapes A to D, and the other service, with one table of the work it does. One project, with each service also able to run in a process of its own.
2. Add the faults: a lost reply, a save that fails once, a service that is down, and kills at a known moment. Build until every measure prints.
3. Review the running code with the two skills the handoff names, and log what they find.
4. Make the final run, and write `FINDINGS.md` from it, with any JasperFx finding as a drafted issue and a small repro.
5. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** 30 to 60 minutes.
- **Compute:** Ten to twenty runs of the program or parts of it on Erik's PC, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and projected spend were committed first, as `6c4c17c`.
- The spike is in `spikes/02-actor-calls-a-service/`: one program, with its findings note and two small repros under `repro/`. Its 164 lines cover every measure, shape and repeat.
- It takes 66 seconds once the container is up. Most of that is the waits that the question needs: a 3-second outage, retries of up to 7 seconds, and 30 hosts started and killed or stopped in processes of their own.

## Role

The Finding says what the measurements support, and rules nothing. No shape was without a failure, and the note says so.

## Context

- What the handoff listed as read held when measured: the stranded claim, `AlreadyExists` arriving as an `RpcException`, and the transport's modes. The transport's listener on every interface and without TLS was read in its source, and not measured.
- Two issues and one comment for JasperFx are drafted in `FINDINGS.md`. None is opened.
- On Windows a closed port on `localhost` takes about 4 seconds to be refused, 2 for each of its two addresses. In the first trial of measure 2 this hid the outage from every shape, so the program uses `127.0.0.1`.
- In the last full run before the final one, two things were not fair, and were changed: the caller was read before its retries had ended in measure 6, and the 20 messages of measure 9 came one by one, and not as one burst.
- `wolverine-messaging-logical-deduplication` found that a message id names a delivery, and that a key should come from the business. The handoff fixes the key as the message's id, so the code stays, and the note says what a business key would add.

## Constraints

- Only the named paths changed. No package was added or moved, nothing was merged, and no issue was opened.
- The spike removed its own containers and stopped its own processes by their handles. A throwaway container for `repro/stranded-key.cs` was removed too. Two older containers on Erik's PC use the same image, and were left alone.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:29 | `wolverine-messaging-logical-deduplication` | `Messages.cs`, `Caller.cs`, `Other.cs` | Nothing | The key should be a business fact, not a message id. A claim rides the transaction on a handler that commits through Marten, and is compensated elsewhere |
| 02:29 | `wolverine-integrations-grpc` | `Messages.cs`, `Caller.cs`, `Other.cs` | Nothing | The key is lower case, and `[Deduplicated]` is on a unary method with a `CallContext`. The skill does not name the message transport, or a key stranded by a kill |

## Summary

None of the four shapes gets the work done exactly once through every failure. A call inside the cab's handler holds its mailbox and can do the work twice. Cascading a message to a durable local queue, whose handler makes the call, never lost the cab's request. Without a key it can do the work twice. With `[Deduplicated]` on the gRPC method it never did, but when the other service was killed in the middle of the work, the retry was refused as a duplicate and the work was never done. Claiming the key in the other service's handler, a variant added here, closed that gap. Wolverine does have a gRPC message transport. It is not durable, and lost the message in all 10 kills. The whole note is `spikes/02-actor-calls-a-service/FINDINGS.md`.

### Verified

`BASE` is `ba1f5be0730bebf3949ec6a761ae2060ed2de3db`.

1. **Paths.** Only the report, and files in the spike's folder.

```text
$ git diff --name-only ba1f5be0730bebf3949ec6a761ae2060ed2de3db...HEAD
docs/handoffs/box-1-pass-3-report.md
spikes/02-actor-calls-a-service/Caller.cs
spikes/02-actor-calls-a-service/Child.cs
spikes/02-actor-calls-a-service/FINDINGS.md
spikes/02-actor-calls-a-service/Measures.cs
spikes/02-actor-calls-a-service/Messages.cs
spikes/02-actor-calls-a-service/Other.cs
spikes/02-actor-calls-a-service/Program.cs
spikes/02-actor-calls-a-service/Spike02.csproj
spikes/02-actor-calls-a-service/Trace.cs
spikes/02-actor-calls-a-service/repro/not-durable.cs
spikes/02-actor-calls-a-service/repro/stranded-key.cs
```

2. **Solution.** It builds, and holds no project.

```text
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]

Build succeeded.

C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.02
$ echo $?
0
$ cat CritterCabs.slnx
<Solution>
</Solution>
```

3. **The spike.** It exits 0 and prints 164 lines, the same as in `FINDINGS.md`.

```text
$ dotnet run --project spikes/02-actor-calls-a-service
[testcontainers.org 00:00:00.08] Connected to Docker:
  Host: npipe://./pipe/docker_engine
  Server Version: 29.10.1
  Kernel Version: 6.6.87.2-microsoft-standard-WSL2
  API Version: 1.57
  Operating System: Docker Desktop
  Total Memory: 30.18 GB
  Labels: 
    com.docker.desktop.address=npipe://\\.\pipe\docker_cli
[testcontainers.org 00:00:00.25] Docker container 043d7bd1e68a created
[testcontainers.org 00:00:00.28] Start Docker container 043d7bd1e68a
[testcontainers.org 00:00:00.47] Wait for Docker container 043d7bd1e68a to complete readiness checks
[testcontainers.org 00:00:01.51] Docker container 043d7bd1e68a ready
[testcontainers.org 00:00:01.64] Docker container adde63c92ec8 created
[testcontainers.org 00:00:01.65] Start Docker container adde63c92ec8
[testcontainers.org 00:00:01.86] Wait for Docker container adde63c92ec8 to complete readiness checks
[testcontainers.org 00:00:01.87] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container adde63c92ec8
[testcontainers.org 00:00:02.93] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container adde63c92ec8
[testcontainers.org 00:00:02.98] Docker container adde63c92ec8 ready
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
done in 66 s, without the container's start
$ echo $?
0
```

4. **Containers and processes.** None is the spike's. The two containers listed are older, and not from this repo.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED      STATUS                  PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   3 days ago   Created                           bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   7 days ago   Exited (0) 7 days ago             marten-snapshot-repro-pg
$ tasklist //FI "IMAGENAME eq Spike02.exe"
INFO: No tasks are running which match the specified criteria.
```

### Deviations

1. **Two variants beside the four shapes.** "C, key in the handler" was added once measure 7 showed that C loses work, to see if claiming the key in the handler's transaction closes the gap. Wolverine's idempotency page points to it, and so does the deduplication skill. "D, inline" was added because the transport has two modes and they fail differently.
2. **Code changed after the skills were run.** The first variant, the burst in measure 9 and the longer wait in measure 6 came after the two runs at 02:29, and before the final run. The skills were not run again.
3. **The repro for the drafted comment is the spike itself,** with `-- only 3`, and not a small program of its own.
4. **One thread for both.** This pass ran in the thread that drafted its handoff, as pass 2 did, since a new thread on Erik's PC could not be started.

### Spent against projected

- **Wall-clock:** About 15 minutes from the plan commit to this report, against 30 to 60.
- **Compute:** About 16 runs of the program or parts of it, against ten to twenty. The final run took 66 seconds after the container's start.
- **Erik's attention:** None so far, as projected.
- **Context and tokens:** One session, as projected, shared with passes 1 and 2. Tokens were not measured.
- **The record:** As projected, plus two repro files.
- **Scope:** As projected, plus the two variants under Deviations.
- **Account usage:** One session and no subagents, as projected. Plan usage was not measured.
