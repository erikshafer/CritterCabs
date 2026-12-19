# Box 1 · pass 2 — report

## Plan

1. Commit this plan and the projected spend, on `box-1/pass-2-grpc-into-an-actor`, cut from `19a5a86`.
2. Place Appendix A as `Directory.Packages.props` with the handoff's `awk` command, and compare its hash.
3. Build the spike in `spikes/01-grpc-into-an-actor/`: one program that starts PostgreSQL 19.0, one host with the cab actor and the three gRPC shapes, and a real client over HTTP/2. For measure 8, the same program runs as a child process that can be killed.
4. Try each measurement alone until the trace shows what it is meant to show. Then review the code with the two skills the handoff names, changing no file for them.
5. Run the whole program from start to finish, and copy its lines into `FINDINGS.md`. Record the code Wolverine generates for shape A's shim.
6. Write the Finding from the lines, and draft an issue for any bug or gap. Open nothing.
7. Change the one row in `docs/state.md`, run the "Done when" checks, finish this report, push and open the pull request. Do not merge.

## Projected spend

- **Wall-clock:** 30 to 45 minutes. Pass 1 took about 2 minutes, and is not a like pass: it wrote no code.
- **Compute:** Ten to twenty builds and runs of one small program, with one PostgreSQL container for each run. The final run should take about a minute.
- **Erik's attention:** None during the pass, unless it stops. Then one read of the Finding, and one ruling on the merge.
- **Context and tokens:** One session, shared with the drafting of spike 2's handoff. Wolverine's source is the long read.
- **The record:** One spike folder, one pins file, one row on the state page, one report, one branch, one pull request.
- **Scope:** The handoff's question and its eight measures; nothing under `src/` or `tests/`.
- **Account usage:** One session on the Claude plan; no subagents.

## Task

- The plan and projected spend were committed first, as `cdabadf`. Appendix A was placed with the handoff's `awk` command, and its hash matched.
- The spike is in `spikes/01-grpc-into-an-actor/`: one program, with its findings note and two small repros under `repro/`. Its 80 lines cover every measure, shape and repeat.
- The generated shim for shape A is recorded in `FINDINGS.md`.
- One row of `docs/state.md` was replaced with the handoff's text.

## Role

The Finding says what the measurements support, and rules nothing. B and C came out equal, and the note says so; B is named because it is less code.

## Context

- Everything the handoff listed as read, and not measured, held: the shim invokes, an invoke bypasses the mailbox, a sent message is placed on the actor's slot, and a message whose copy went stale is retried once.
- Finding: TUnit is pinned at 1.95.1 and the highest stable is 1.95.6. Erik has ruled that it stays.
- Three findings for JasperFx are drafted in `FINDINGS.md`: `Cancelled` for a call whose work was done, `Internal` for a saga that does not exist, and a gap in the docs. None is opened.
- The two skills found nothing wrong in the spike's code. Both hold one thing the note should be read with: `UnknownSagaException` can also mean a message that outran its saga's start, and a `NotFound` method is the place to deal with a late one.

## Constraints

- Only the named paths changed. No package outside Appendix A was used, nothing was merged, and no issue was opened.
- The spike removed its own container and stopped its own processes. Two older containers on Erik's PC use the same image, and were left alone.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 01:18 | `wolverine-handlers-sagas` | `Cab.cs`, `Calls.cs`, `CabHost.cs` | Nothing | The id is on the message, and `Start` and `Handle` follow the conventions. A `NotFound` would keep a late message out of the dead letters |
| 01:18 | `wolverine-integrations-grpc` | `Calls.cs`, `CabHost.cs`, `Measures.cs` | Nothing | The service class only sends, and the handlers throw ordinary exceptions. The skill does not cover actors, or a handler that gives no response |

## Summary

Wolverine's generated shim invokes the actor's message, so it runs beside the actor's mailbox and not through it. Of 20 calls at once, 18 were refused and their work was never done. Sending the message and acknowledging it (shape B), or handing it to an ordinary handler that cascades it (shape C), keeps the mailbox's order and lost nothing when the host was killed. The measurements support B, as the one with less code. The whole note is `spikes/01-grpc-into-an-actor/FINDINGS.md`.

### Verified

`BASE` is `19a5a860b6662db2b5bee84333c1197d55e004cd`.

1. **Paths.** Only the named files, and files in the spike's folder.

```text
$ git diff --name-only 19a5a860b6662db2b5bee84333c1197d55e004cd...HEAD
Directory.Packages.props
docs/handoffs/box-1-pass-2-report.md
docs/state.md
spikes/01-grpc-into-an-actor/Cab.cs
spikes/01-grpc-into-an-actor/CabHost.cs
spikes/01-grpc-into-an-actor/Calls.cs
spikes/01-grpc-into-an-actor/Child.cs
spikes/01-grpc-into-an-actor/FINDINGS.md
spikes/01-grpc-into-an-actor/Measures.cs
spikes/01-grpc-into-an-actor/Program.cs
spikes/01-grpc-into-an-actor/Spike01.csproj
spikes/01-grpc-into-an-actor/repro/no-reply.cs
spikes/01-grpc-into-an-actor/repro/unknown-saga.cs
```

2. **Appendix A.** The hash is the handoff's.

```text
$ sha256sum Directory.Packages.props
11fc5cb92d91ec4ce2d88979e5149a3e3f78e0dfd16c502bff96d321aedacf82 *Directory.Packages.props
```

3. **Pins.** Every pin is on NuGet and listed.

```sh
export LC_ALL=C.UTF-8
grep -oP 'Include="\K[^"]+" Version="[^"]+' Directory.Packages.props | sed 's/" Version="/ /' | while read -r id v; do
  l=${id,,}
  all=$(curl -sSf "https://api.nuget.org/v3-flatcontainer/$l/index.json" | tr -d '\r' | grep -oP '"\K[0-9][^"]*(?=")')
  flag(){ curl -sSf --compressed "https://api.nuget.org/v3/registration5-gz-semver2/$l/$1.json" | grep -oP '"listed":\s*\K(true|false)'; }
  top=$(grep -v -- - <<<"$all" | sort -V | tail -1)
  echo "$id | pin $v | listed: $(flag "$v") | highest stable: $top | listed: $(flag "$top")"
done
```

```text
CritterWatch | pin 2.1.0 | listed: true | highest stable: 2.1.0 | listed: true
Wolverine.CritterWatch | pin 2.1.0 | listed: true | highest stable: 2.1.0 | listed: true
WolverineFx | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Actors | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Grpc | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Bobcat | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.Marten | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
WolverineFx.RuntimeCompilation | pin 7.2.0 | listed: true | highest stable: 7.2.0 | listed: true
Marten | pin 10.4.0 | listed: true | highest stable: 10.4.0 | listed: true
Bobcat | pin 1.5.2 | listed: true | highest stable: 1.5.2 | listed: true
Bobcat.TUnit | pin 1.5.2 | listed: true | highest stable: 1.5.2 | listed: true
Alba | pin 9.0.1 | listed: true | highest stable: 9.0.1 | listed: true
TUnit | pin 1.95.1 | listed: true | highest stable: 1.95.6 | listed: true
Testcontainers.PostgreSql | pin 4.17.0 | listed: true | highest stable: 4.17.0 | listed: true
```

4. **Solution.** It builds, and holds no project.

```text
$ dotnet build CritterCabs.slnx; echo $?; cat CritterCabs.slnx
  Determining projects to restore...
C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]

Build succeeded.

C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.03
0
<Solution>
</Solution>
```

5. **The spike.** It exits 0 and prints 80 lines, the same as in `FINDINGS.md`.

```text
$ dotnet run --project spikes/01-grpc-into-an-actor
[testcontainers.org 00:00:00.08] Connected to Docker:
  Host: npipe://./pipe/docker_engine
  Server Version: 29.10.1
  Kernel Version: 6.6.87.2-microsoft-standard-WSL2
  API Version: 1.57
  Operating System: Docker Desktop
  Total Memory: 30.18 GB
  Labels: 
    com.docker.desktop.address=npipe://\\.\pipe\docker_cli
[testcontainers.org 00:00:00.25] Docker container 27fb7ef7b200 created
[testcontainers.org 00:00:00.28] Start Docker container 27fb7ef7b200
[testcontainers.org 00:00:00.48] Wait for Docker container 27fb7ef7b200 to complete readiness checks
[testcontainers.org 00:00:01.52] Docker container 27fb7ef7b200 ready
[testcontainers.org 00:00:01.65] Docker container 90c733d51c13 created
[testcontainers.org 00:00:01.66] Start Docker container 90c733d51c13
[testcontainers.org 00:00:01.87] Wait for Docker container 90c733d51c13 to complete readiness checks
[testcontainers.org 00:00:01.88] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container 90c733d51c13
[testcontainers.org 00:00:02.94] Execute "pg_isready --host localhost --dbname postgres --username postgres" at Docker container 90c733d51c13
[testcontainers.org 00:00:02.99] Docker container 90c733d51c13 ready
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
done in 67 s, without the container's start
[testcontainers.org 00:01:10.21] Delete Docker container 90c733d51c13
$ echo $?
0
```

6. **Containers.** None is the spike's. The two listed are older, and not from this repo.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED      STATUS                  PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   3 days ago   Created                           bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   7 days ago   Exited (0) 7 days ago             marten-snapshot-repro-pg
```

### Deviations

1. **A fourth row in measure 2.** Shape A was also measured with a cab that gives no reply. An event-sourced actor's return value is an event, so shape A answers only when the cab puts its reply in an `OutgoingMessages`. Both ways are shown.
2. **Measure 8 at two moments.** The host was killed as soon as the reply came, and, in five more repeats, once the handler had been entered. The first alone never caught the handler running.
3. **One thread for both.** `AGENTS.md` makes an implementing thread a session of its own. This pass ran in the thread that drafted its handoff, since a new thread on Erik's PC could not be started, and spike 2's handoff was drafted in it outside the checkout.

### Spent against projected

- **Wall-clock:** About 8 minutes from the plan commit to this report, against 30 to 45.
- **Compute:** Seven runs of the program or parts of it, each with its own container, against ten to twenty. The final run took 67 seconds after the container's start.
- **Erik's attention:** None so far, as projected.
- **Context and tokens:** One session, as projected, shared with spike 2's draft. Tokens were not measured.
- **The record:** As projected, plus two repro files.
- **Scope:** As projected, plus the two additions under Deviations.
- **Account usage:** One session and no subagents, as projected. Plan usage was not measured.
