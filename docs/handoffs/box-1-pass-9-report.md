# Box 1 · pass 9 — report

## Plan

1. Place Appendix A and check its hash.
2. Run the control: spikes 1 and 4 as they stand, once each, and keep their lines.
3. Read what the measures rest on in Wolverine's source at `V7.4.1`: how a proto stub's service is generated, how a `.proto` client is registered and what its interceptors read, and how the default serializer treats a generated class.
4. Copy spike 4's four projects to `spikes/06-proto-contracts/`, move their contracts to a `.proto` file, and get spike 4's specs to run with nothing else changed. Then add the call into the cab, by Hand over and by Send.
5. Add the specs for measures 3 to 6 and 8, and read every line that surprises against the source before it is written down. Measures 1 and 9 are commands. The way of compiling the `.proto` file that the specs do not use is tried in a copy outside the repo.
6. Review the running code with `wolverine-integrations-grpc` and the other JasperFx AI skills that fit, and log what they find.
7. Make the final run, then measure 10's six runs, and compare every line with the control's.
8. Search JasperFx/wolverine for each finding, and draft the ones that are new, each with a repro that needs no database.
9. Write `FINDINGS.md`, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About two hours. Pass 5, the last like it, took about one, 36 minutes of it for 23 repeated runs. This pass has six repeated runs and more to measure.
- **Compute:** Some 30 runs of the specs on Erik's PC, each with its own `postgres:19.0` container, and one run each of spikes 1 and 4.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One long session.
- **The record:** This report, the spike's folder with its findings note and two to four repros, one pin, and one pull request.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and the projected spend were committed first, as `e88733c`, and the pin after them, as `4f7a54c`.
- The control ran next: spikes 1 and 4, once each, with no file changed. Both gave the answers that their notes give.
- The spike is in `spikes/06-proto-contracts/`: spike 4's four projects on `.proto` contracts, spike 1's call into the cab, one TUnit project of 216 specs, the findings note, and five small programs under `repro/`. Four of those go with a drafted issue. A run prints 303 lines.
- Measure 9's second way, the `.proto` file compiled in each service, was tried in a copy outside the repo. The folder keeps the first way.
- The specs were committed as `54f2789` before the measured runs, and have not changed since.
- A run takes about 45 seconds with its container, which is under the two minutes the handoff aims for. One spec at a time it takes under seven minutes, which only measure 10 needs.

## Role

The Finding says what the measurements support, and rules nothing. No failing spec was changed to pass. What surprised was run again before it was written down: the correlation id was tried with two acts that each had a trace of its own, because in one trace the first act's id and the second's look the same.

## Context

- All six things that the handoff's trial saw held when measured again. Three went further:
  - The correlation id does not only fail to cross. Every call carries the one id that was made with the channel, and it is no act's.
  - The lost list and `oneof` were seen over a real PostgreSQL queue, and an `optional` number that was not set comes back as 0. A durable local queue hides all of it, since its handler gets the object that was sent.
  - The override that is never run has a companion: a `Validate` method on a service class written by hand over the `.proto` file's base class is never run either.
- Four issues for JasperFx/wolverine are drafted in `FINDINGS.md`, each with a repro that needs no database. None is opened.
- One of measure 10's six runs failed 42 more specs, because Windows had no local port left. Three more runs, back to back and with the ports counted, showed it again. `FINDINGS.md` has the counts, and names the 42.
- After the pull request was open, its look-over asked for corrections to the text of `FINDINGS.md` and this report. Each was checked against this pass's results first, two of them with a small program outside the repo: the order of two interceptors by scope, and what a `oneof` becomes for each type of last side. No code changed, and no measurement.
- NuGet had TUnit 1.95.10, as the handoff says, and nothing else that is newer than a pin.
- From the skills:
  - `wolverine-integrations-grpc` says that a typed client "adds envelope-header propagation". For a `.proto` client that is not so on 7.4.1. It also describes the tenant id as a round trip with no configuration, which since 7.0 needs `TrustTenantIdHeader = true`. It says it is written for 6.32.0.
  - The same skill's rules for `Validate` hold for a proto stub. It does not say that a class written by hand over a generated base class never runs it.
  - `wolverine-testing-integration` says never to wait for a fixed time. The specs do it twice, for 300 and 700 ms, to see whether a second event or a late dead letter comes, which no signal announces.

## Constraints

- Only the named paths changed. No pin moved but Appendix A's, no package was added, nothing was merged, and no issue was opened.
- The specs removed their own containers. Two older containers on Erik's PC use the same image, and were left alone. The compiler server that this pass's builds had started was stopped by its id. Three MSBuild processes on the PC are older than the pass's first command, and were left alone.

| Time (UTC, 2026-12-23) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 18:46 | `wolverine-integrations-grpc` | The whole spike | Nothing | The claims on propagation, the tenant id and `Validate`, above. It has nothing on generated classes as messages |
| 18:47 | `wolverine-testing-integration` | `Specs` | Nothing | It advises `AlsoTrack` for a message that crosses hosts, and new ids for each test, as the specs do. The fixed waits, above |
| 18:47 | `wolverine-testing-alba` | `Specs` | Nothing | It calls a new `AlbaHost` for each test a mistake. The specs do that on purpose, as spike 3 found a cab needs. It has nothing on a second host or on gRPC |

Listed on the PC and not used: `critterstack-sdd-bobcat-authoring`, `wolverine-testing-with-tunit`, `wolverine-testing-test-parallelization`, `wolverine-testing-integration-marten` and `wolverine-messaging-logical-deduplication`, which pass 5 ran over the same specs before they moved here; and `wolverine-testing-with-testcontainers`, `wolverine-testing-with-aspire` and `marten-event-versioning-and-upcasting`, which cover other tools or stored events. No skill on the PC is about `.proto` files or message serialization alone.

## Summary

Yes, both still work with `.proto` contracts. The call into the cab answers in milliseconds and keeps the mailbox's order, and the two services call each other in one spec run. The same 21 of spike 4's specs fail as with code-first contracts, and the other 195 of 216 pass.

Five things are lost, and four of them without an error:

1. Every call through a `.proto` client carries one correlation id that belongs to no call, and no tenant id. This is a bug in WolverineFx.Grpc. One registration works around it.
2. A generated class that travels on a queue loses its lists, can change sides in a `oneof`, and turns a number that was not set into 0. A durable local queue hides it until a restart.
3. A proto stub's own override of a call is never run, and neither is `Validate` on a service class written by hand.
4. A time keeps its tick and loses its offset.
5. A bad id, an empty id and a missing time reach the caller as `Internal`. A `Validate` method on the proto stub makes them `InvalidArgument`.

The measurements support three choices: Hand over for the call into the cab, which with a `.proto` file has the least code; the primary handler to connect in memory; and one contracts project that compiles the `.proto` files once.

Four issues for JasperFx/wolverine are drafted in `FINDINGS.md`, each with a repro, and none is opened.

### Verified

`BASE` is `0cd0f2953c0a51c4594e7bcc28a06ce74d8dd259`, the squash merge of pull request 21.

1. **Paths.** The pins, the report, and files in the spike's folder.

```text
$ git diff --name-only 0cd0f2953c0a51c4594e7bcc28a06ce74d8dd259...HEAD
Directory.Packages.props
docs/handoffs/box-1-pass-9-report.md
spikes/06-proto-contracts/Caller/Cab.cs
spikes/06-proto-contracts/Caller/Caller.csproj
spikes/06-proto-contracts/Caller/Handlers.cs
spikes/06-proto-contracts/Caller/Moves.cs
spikes/06-proto-contracts/Caller/Program.cs
spikes/06-proto-contracts/Contracts/Contracts.csproj
spikes/06-proto-contracts/Contracts/Notes.cs
spikes/06-proto-contracts/Contracts/Protos/calls.proto
spikes/06-proto-contracts/Contracts/Protos/moves.proto
spikes/06-proto-contracts/Contracts/Protos/parcel.proto
spikes/06-proto-contracts/FINDINGS.md
spikes/06-proto-contracts/Other/Other.csproj
spikes/06-proto-contracts/Other/Program.cs
spikes/06-proto-contracts/Other/Ride.cs
spikes/06-proto-contracts/Specs/Connecting.cs
spikes/06-proto-contracts/Specs/EachCallsTheOther.cs
spikes/06-proto-contracts/Specs/Failures.cs
spikes/06-proto-contracts/Specs/Ids.cs
spikes/06-proto-contracts/Specs/IntoTheCab.cs
spikes/06-proto-contracts/Specs/OneSlice.cs
spikes/06-proto-contracts/Specs/Outage.cs
spikes/06-proto-contracts/Specs/PairSpec.cs
spikes/06-proto-contracts/Specs/Pairs.cs
spikes/06-proto-contracts/Specs/Parcels.cs
spikes/06-proto-contracts/Specs/Specs.csproj
spikes/06-proto-contracts/Specs/WhatCrosses.cs
spikes/06-proto-contracts/repro/Protos/Protos.csproj
spikes/06-proto-contracts/repro/Protos/repro.proto
spikes/06-proto-contracts/repro/generated-message.cs
spikes/06-proto-contracts/repro/pipeline.cs
spikes/06-proto-contracts/repro/propagation.cs
spikes/06-proto-contracts/repro/stub-override.cs
spikes/06-proto-contracts/repro/validate.cs
```

2. **The pins.** The hash is the handoff's.

```text
$ sha256sum Directory.Packages.props
28ad61aabd92797d5a54cd65449e695398cf3937fa996abc7cc6dd410c8fac82 *Directory.Packages.props
```

3. **NuGet.** Every pin is there and listed. Read from the two endpoints that the handoff names, by a script outside the repo that prints one line for each pin.

```text
$ bash pins.sh
CritterWatch 2.1.0: on NuGet yes, listed true, highest stable listed 2.1.0
Wolverine.CritterWatch 2.1.0: on NuGet yes, listed true, highest stable listed 2.1.0
WolverineFx 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Actors 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Grpc 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.AI 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Bobcat 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Http 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Http.Marten 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.Marten 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.RuntimeCompilation 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
WolverineFx.SignalR 7.4.1: on NuGet yes, listed true, highest stable listed 7.4.1
Marten 10.6.0: on NuGet yes, listed true, highest stable listed 10.6.0
Marten.PgVector 10.6.0: on NuGet yes, listed true, highest stable listed 10.6.0
Bobcat 1.5.2: on NuGet yes, listed true, highest stable listed 1.5.2
Bobcat.TUnit 1.5.2: on NuGet yes, listed true, highest stable listed 1.5.2
Alba 9.0.1: on NuGet yes, listed true, highest stable listed 9.0.1
TUnit 1.95.9: on NuGet yes, listed true, highest stable listed 1.95.10
Grpc.Tools 2.86.0: on NuGet yes, listed true, highest stable listed 2.86.0
Testcontainers.PostgreSql 4.17.0: on NuGet yes, listed true, highest stable listed 4.17.0
```

4. **Solution.** It builds, and holds no project.

```text
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
<sdk>\NuGet.targets(200,5): warning : Unable to find a project to restore! [<repo>\CritterCabs.slnx]

Build succeeded.

<sdk>\NuGet.targets(200,5): warning : Unable to find a project to restore! [<repo>\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.03
$ echo $?
0
$ cat CritterCabs.slnx
<Solution>
</Solution>
```

5. **The control.** Both commands ran to their end, and changed nothing. Spike 4's exit code is 2 because 21 of its specs are measurements that fail. Stack traces, Testcontainers' log and Bobcat's reports are cut.

```text
$ dotnet run --project spikes/01-grpc-into-an-actor -- only 2 3 4 5 6 7
2 | A | 1 | reply at 663 ms; handler entered at 142 ms, left at 651 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 1 | reply at 667 ms; handler entered at 142 ms, left at 651 ms; caller saw Internal (The Spike01.Move request was handled, but no Spike01.MoveReply response was returned. Its work may have been done, so do not retry it blindly. A Wolverine handler behind a gRPC method must return the response type (or add it to its OutgoingMessages).); events 1 of 1, twice 0
2 | B | 1 | reply at 85 ms; handler entered at 154 ms, left at 662 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 1 | reply at 158 ms; handler entered at 158 ms, left at 662 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
2 | A | 2 | reply at 521 ms; handler entered at 4 ms, left at 516 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 2 | reply at 520 ms; handler entered at 1 ms, left at 517 ms; caller saw Internal (The Spike01.Move request was handled, but no Spike01.MoveReply response was returned. Its work may have been done, so do not retry it blindly. A Wolverine handler behind a gRPC method must return the response type (or add it to its OutgoingMessages).); events 1 of 1, twice 0
2 | B | 2 | reply at 1 ms; handler entered at 2 ms, left at 517 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 2 | reply at 1 ms; handler entered at 2 ms, left at 517 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
2 | A | 3 | reply at 520 ms; handler entered at 1 ms, left at 515 ms; caller saw a reply with no 1 from 'cab'; events 1 of 1, twice 0
2 | A, no reply from the cab | 3 | reply at 520 ms; handler entered at 1 ms, left at 515 ms; caller saw Internal (The Spike01.Move request was handled, but no Spike01.MoveReply response was returned. Its work may have been done, so do not retry it blindly. A Wolverine handler behind a gRPC method must return the response type (or add it to its OutgoingMessages).); events 1 of 1, twice 0
2 | B | 3 | reply at 1 ms; handler entered at 2 ms, left at 505 ms; caller saw a reply with no 1 from 'service'; events 1 of 1, twice 0
2 | C | 3 | reply at 1 ms; handler entered at 1 ms, left at 505 ms; caller saw a reply with no 1 from 'handler'; events 1 of 1, twice 0
3 | A | 1 | call's message entered before the first left (9 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 1 | call's message entered after the first left (2019 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 1 | call's message entered after the first left (2019 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
3 | A | 2 | call's message entered before the first left (10 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 2 | call's message entered after the first left (2019 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 2 | call's message entered after the first left (2005 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
3 | A | 3 | call's message entered before the first left (14 ms after the first entered); runs of the first 2, of the call's 1; caller saw a reply with no 2 from 'cab'; events 2 of 2, twice 0, saved in the order 2 1
3 | B | 3 | call's message entered after the first left (2005 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | C | 3 | call's message entered after the first left (2005 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
4 | A | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | A | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | A | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 0, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | B | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
4 | C | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 1 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream 'd4985b36-6091-47c4-a96f-eedff6d4d46b', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 8 11
5 | B | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | C | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 2 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream '933c0720-6892-4057-99d4-30eb08477457', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 7 5
5 | B | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | C | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
5 | A | 3 | runs 39, of them retries 19, overlapping 39, placed on the slot 0; callers saw 18 x Aborted (Unexpected starting version number for event stream '37605091-e8a2-4478-b387-807f0bd6ba1f', expected 2 but was 3), 2 x a reply; events 2 of 20, twice 0, saved in the order 17 18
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
7 | A | 1 | caller saw NotFound (Could not find an expected saga document of type Spike01.Cab for id '188c43ef-0aeb-43ef-a267-e7d8a5ffbe51'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 1 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 1 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | A | 2 | caller saw NotFound (Could not find an expected saga document of type Spike01.Cab for id 'd78bed04-3bd4-4f52-abfa-8a336992f776'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 2 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 2 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | A | 3 | caller saw NotFound (Could not find an expected saga document of type Spike01.Cab for id '76030e55-689a-492c-8d04-8cec4b99f1e0'. Note: new Sagas will not be available in storage until the first message succeeds.); runs 0; dead letters 0; events 0 of 0, twice 0
7 | B | 3 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
7 | C | 3 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0 of 0, twice 0
done in 27 s, without the container's start
$ echo $?
0
$ dotnet test --project spikes/04-two-hosts-by-grpc/Specs
Running tests from <repo>\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64)
3 | B, Kestrel's default protocols | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
3 | B, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
failed a_ride_is_offered(1) (1s 590ms)
3 | A, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, Kestrel's default protocols | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
failed a_ride_is_offered(3) (1s 739ms)
3 | B, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
2 | A | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
6 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
3 | B, deadline passes | 1 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | A, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
6 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
3 | B, deadline passes | 2 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
2 | A | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7 | A, first pair of this shape | 1 | started in 7127 ms as pair 9 of the run, 29 others starting; caller stopped in 82 ms, then other service stopped in 23 ms
3 | B, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | A, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
2 | A, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, Kestrel's default protocols | 2 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
2 | B, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7 | A, other service started first, first pair of this shape | 1 | started in 7259 ms as pair 18 of the run, 1 others starting; caller stopped in 53 ms, then other service stopped in 88 ms
7 | B, Kestrel's default protocols, first pair of this shape | 1 | started in 6709 ms as pair 39 of the run, 59 others starting; caller stopped in 54 ms, then other service stopped in 81 ms
failed a_ride_is_offered(2) (3s 047ms)
7 | B, other service started first, first pair of this shape | 1 | started in 6922 ms as pair 97 of the run, 46 others starting; caller stopped in 114 ms, then other service stopped in 108 ms
3 | A, deadline passes | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
2 | B, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
3 | B, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
2 | B, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | A, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
2 | B | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
2 | B | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7 | A, during a call, other service stopped first | 1 | started in 7206 ms as pair 71 of the run, 19 others starting; other service stopped in 105 ms, then caller stopped in 2998 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 2 | started in 6615 ms as pair 74 of the run, 63 others starting; other service stopped in 105 ms, then caller stopped in 2998 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 3 | started in 7199 ms as pair 79 of the run, 24 others starting; other service stopped in 105 ms, then caller stopped in 3006 ms; the caller saw RpcException (Unknown); the other service's work: finished
3 | B, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
2 | A | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
2 | A, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | A, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7 | B, during a call, caller stopped first | 1 | started in 6838 ms as pair 124 of the run, 53 others starting; caller stopped in 3123 ms, then other service stopped in 361 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 2 | started in 7182 ms as pair 128 of the run, 14 others starting; caller stopped in 3135 ms, then other service stopped in 372 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 1 | started in 7189 ms as pair 5 of the run, 22 others starting; caller stopped in 3140 ms, then other service stopped in 371 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 3 | started in 6907 ms as pair 67 of the run, 50 others starting; caller stopped in 3134 ms, then other service stopped in 381 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 3 | started in 7038 ms as pair 130 of the run, 37 others starting; caller stopped in 3103 ms, then other service stopped in 421 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 2 | started in 6916 ms as pair 55 of the run, 49 others starting; caller stopped in 3110 ms, then other service stopped in 427 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 1 | started in 6891 ms as pair 133 of the run, 51 others starting; other service stopped in 3513 ms, then caller stopped in 197 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 3 | started in 7008 ms as pair 141 of the run, 35 others starting; other service stopped in 3513 ms, then caller stopped in 220 ms; the caller saw none; the other service's work: finished
7 | B, first pair of this shape | 1 | started in 7008 ms as pair 141 of the run, 35 others starting; other service stopped in 3513 ms, then caller stopped in 220 ms
7 | B, during a call, other service stopped first | 2 | started in 7123 ms as pair 138 of the run, 30 others starting; other service stopped in 3610 ms, then caller stopped in 200 ms; the caller saw none; the other service's work: finished
3 | A, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, deadline passes | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, deadline passes | 3 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, deadline passes | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
2 | B | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | A, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | B, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
2 | A, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
1 | B | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2419 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2550 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | A, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
1 | B, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2623 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | A, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
1 | B | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2571 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2869 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2802 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
failed the_other_service_handles_the_call(1) (3s 061ms)
1 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2456 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
failed the_other_service_handles_the_call(3) (3s 083ms)
failed the_other_service_handles_the_call(2) (3s 315ms)
1 | B, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
failed the_other_service_handles_the_call(2) (3s 078ms)
1 | A, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2643 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2605 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
failed the_other_service_handles_the_call(3) (3s 379ms)
failed the_other_service_handles_the_call(1) (3s 367ms)
1 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2243 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2633 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 3202 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
2 | B, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
2 | B | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller4…
2 | B | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | B, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
2 | A | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller4…
2 | A, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
2 | A | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
4 | B | 2 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 3972 ms
5 | B | 3 | correlation id the same, and the act's; trace id the same; key the same
5 | A | 1 | correlation id the same, and the act's; trace id different (558f92b32b5f64b4abc16dfdea095a78 at the caller, 2d76e7acffca259e3487b6196e3f3206 at the other service); key the same
5 | A | 2 | correlation id the same, and the act's; trace id different (43bf9ed43be8b41fd01cff69261acfa1 at the caller, b0aad6965adcbfecc779a38c8d24906b at the other service); key the same
5 | B, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A | 3 | correlation id the same, and the act's; trace id different (8a83d0978f142b9fb34f48db70924f85 at the caller, c53ea2416f474b4aa4c86152922cec8a at the other service); key the same
5 | A, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
2 | A | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
5 | B | 1 | correlation id the same, and the act's; trace id the same; key the same
5 | A, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B | 2 | correlation id the same, and the act's; trace id the same; key the same
5 | A, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
4 | A | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3424 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (4s 086ms)
4 | A | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3364 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 948ms)
4 | A | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3349 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 887ms)
4 | A, host looked up on each call | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3092 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (3s 650ms)
4 | A, host looked up on each call | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3152 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 719ms)
4 | A, host looked up on each call | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3075 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 555ms)
4 | B | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5664 ms
4 | A, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2947 ms
4 | B | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5974 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (5s 077ms)
4 | A, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3128 ms
4 | A, host looked up on each call, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3105 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (5s 086ms)
4 | A, host looked up on each call, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2991 ms
4 | A, host looked up on each call, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3062 ms
4 | A, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3012 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (5s 117ms)
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (4s 848ms)
7 | A, host looked up on each call, first pair of this shape | 1 | started in 3579 ms as pair 78 of the run, 34 others starting; other service stopped in 249 ms, then caller stopped in 20 ms, then other service stopped in 15 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (4s 852ms)
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (4s 867ms)
4 | A, host looked up on each call, refusing while it is down | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4877 ms
4 | A, host looked up on each call, refusing while it is down | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4881 ms
4 | B, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4778 ms
4 | A, host looked up on each call, refusing while it is down | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4917 ms
4 | B, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4756 ms
4 | B, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4644 ms
4 | A, host looked up on each call, refusing while it is down, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4560 ms
4 | A, host looked up on each call, refusing while it is down, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4510 ms
4 | A, host looked up on each call, refusing while it is down, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4543 ms
7 | A, host looked up on each call, refusing while it is down, first pair of this shape | 1 | started in 3493 ms as pair 122 of the run, 28 others starting; other service stopped in 247 ms, then caller stopped in 50 ms, then other service stopped in 267 ms
7 | B, other service stopped first | 3 | started in 682 ms as pair 144 of the run, 0 others starting; other service stopped in 9 ms, then caller stopped in 14 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 1 | started in 723 ms as pair 127 of the run, 0 others starting; caller stopped in 13 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 2 | started in 729 ms as pair 132 of the run, 0 others starting; caller stopped in 14 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 1 | started in 703 ms as pair 139 of the run, 0 others starting; other service stopped in 10 ms, then caller stopped in 12 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 2 | started in 732 ms as pair 143 of the run, 0 others starting; other service stopped in 10 ms, then caller stopped in 13 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 3 | started in 712 ms as pair 136 of the run, 0 others starting; caller stopped in 17 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 1 | started in 657 ms as pair 17 of the run, 0 others starting; caller stopped in 15 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 2 | started in 650 ms as pair 59 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 1 | started in 660 ms as pair 92 of the run, 0 others starting; other service stopped in 8 ms, then caller stopped in 14 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 2 | started in 677 ms as pair 93 of the run, 0 others starting; other service stopped in 11 ms, then caller stopped in 12 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 3 | started in 687 ms as pair 95 of the run, 0 others starting; other service stopped in 11 ms, then caller stopped in 13 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 3 | started in 676 ms as pair 90 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 8 ms; the caller saw none; the other service's work: finished
<repo>\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64) failed with 21 error(s) [+126/x21/?0] (43s 559ms)
Test run summary: Failed!
  total: 147
  failed: 21
  succeeded: 126
  skipped: 0
  duration: 43s 743ms
Test run completed with non-success exit code: 2. At least one test failed. See: https://aka.ms/testingplatform/exitcodes
$ echo $?
2
$ git status --porcelain spikes/01-grpc-into-an-actor spikes/04-two-hosts-by-grpc
```

6. **The spike.** It runs 216 specs and prints 303 lines, the same as in `FINDINGS.md`. The exit code is 2 because 21 specs fail, and each failure is a measurement. Stack traces, SQL and Bobcat's reports are cut.

```text
$ dotnet test --project spikes/06-proto-contracts/Specs
Running tests from <repo>\spikes\06-proto-contracts\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64)
7.3 | Connected, Kestrel's default protocols | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | Connected, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | In memory, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.2 | In memory | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
failed a_ride_is_offered(1) (1s 293ms)
7.3 | In memory, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.6 | In memory, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7.3 | Connected, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
6 | In memory, by the primary handler, other service started first | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, deadline passes | 3 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
6 | In memory, by the primary handler | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.6 | In memory | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.2 | In memory | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, Kestrel's default protocols | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
6 | In memory, other service started first | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, deadline passes | 1 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
6 | In memory, by the primary handler | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
failed a_ride_is_offered(3) (2s 960ms)
7.2 | Connected, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, deadline passes | 2 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7.2 | In memory, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.6 | In memory | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.6 | In memory, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
6 | In memory, other service started first | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
6 | In memory | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | Connected, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.2 | Connected | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.3 | Connected, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.2 | Connected | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | Connected, Kestrel's default protocols | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
6 | In memory, by the primary handler, other service started first | 1 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory, other service started first | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | Connected, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
failed a_ride_is_offered(2) (5s 120ms)
7.3 | In memory, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.2 | In memory, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.6 | In memory | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
7.2 | Connected, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
6 | In memory, by the primary handler, other service started first | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.2 | Connected, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7.3 | In memory, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7.2 | In memory | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, deadline passes | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | Connected, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.6 | In memory, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
7.2 | In memory, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
6 | In memory, by the primary handler | 3 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | In memory | 2 | the caller saw none; the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7.3 | In memory, deadline passes | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, deadline passes | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7.3 | In memory, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | Send, checked in the service class, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3.7 | Send, no such cab | 3 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Send, no such cab | 2 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
8 | Connected, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act 2ae8859d-9af6-4a56-b77f-4fb0c8a1b90a, caller 2ae8859d-9af6-4a56-b77f-4fb0c8a1b90a, other service 53562c1e65ced0b05630f97e808b354b); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act e028f451-f4fd-4d14-881a-65df7dc037e0, caller e028f451-f4fd-4d14-881a-65df7dc037e0, other service 53562c1e65ced0b05630f97e808b354b); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act be44e726-3dfb-4027-bed7-4bd60ab55736, caller be44e726-3dfb-4027-bed7-4bd60ab55736, other service 161dfefe855db34cc95cbc36577b91ed); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act 7742d870-4bcb-4641-87ff-a3d047cce2b1, caller 7742d870-4bcb-4641-87ff-a3d047cce2b1, other service 161dfefe855db34cc95cbc36577b91ed); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
3 | Hand over, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 3 | correlation id the same, the act's (act d4c3f9f6-5a51-4cac-b3e2-66d200786953, caller d4c3f9f6-5a51-4cac-b3e2-66d200786953, other service d4c3f9f6-5a51-4cac-b3e2-66d200786953); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 3 | correlation id the same, the act's (act 504f581c-6a73-4771-b46e-48d115a59a33, caller 504f581c-6a73-4771-b46e-48d115a59a33, other service 504f581c-6a73-4771-b46e-48d115a59a33); tenant id at the caller south, at the other service south; trace id the same; key the same
8 | In memory, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act ad64f281-6a3c-46f6-9b78-15e17e044f1c, caller ad64f281-6a3c-46f6-9b78-15e17e044f1c, other service ec27c21c665213307bb9a35f34aad0cd); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 29f5a5da-be06-419d-a40f-7de6d80f3dc9, caller 29f5a5da-be06-419d-a40f-7de6d80f3dc9, other service ec27c21c665213307bb9a35f34aad0cd); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
3.7 | Send, no such cab | 1 | caller saw a reply with no 1 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.7 | Hand over, no such cab | 1 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3.6 | Send, the cab's handler throws | 2 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3.6 | Send, the cab's handler throws | 3 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
8 | Connected, tenant header trusted, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 392cb0fc-0e99-47d0-8280-3e21fd9af955, caller 392cb0fc-0e99-47d0-8280-3e21fd9af955, other service 984de0648ce00a15418aebbeac735ae9); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act 48f5b5df-6e75-4358-a8a7-e96e06b5ef87, caller 48f5b5df-6e75-4358-a8a7-e96e06b5ef87, other service 984de0648ce00a15418aebbeac735ae9); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
3.6 | Send, the cab's handler throws | 1 | caller saw a reply with no 1 from 'service'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3 | Hand over, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 2 | correlation id the same, the act's (act 4352350f-fa6d-4c7e-a277-90b1d4107320, caller 4352350f-fa6d-4c7e-a277-90b1d4107320, other service 4352350f-fa6d-4c7e-a277-90b1d4107320); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 2 | correlation id the same, the act's (act bc74cd58-c241-4728-b1d1-50e39d075128, caller bc74cd58-c241-4728-b1d1-50e39d075128, other service bc74cd58-c241-4728-b1d1-50e39d075128); tenant id at the caller south, at the other service south; trace id the same; key the same
3.6 | Hand over, the cab's handler throws | 2 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
8 | Connected, tenant header trusted, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act a36c45a6-ac6e-4e26-836b-cb3186dae87e, caller a36c45a6-ac6e-4e26-836b-cb3186dae87e, other service 8916650f72bae0b202968eb87094d6ee); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 2128e50c-5220-45b3-9dc9-bb858da19683, caller 2128e50c-5220-45b3-9dc9-bb858da19683, other service 8916650f72bae0b202968eb87094d6ee); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 1 | 1 | correlation id the same, the act's (act ec8358fc-7d43-4bc5-ab27-befa02ce61a0, caller ec8358fc-7d43-4bc5-ab27-befa02ce61a0, other service ec8358fc-7d43-4bc5-ab27-befa02ce61a0); tenant id at the caller north, at the other service north; trace id the same; key the same
8 | Connected, tenant header trusted, interceptor for each client, act 2 | 1 | correlation id the same, the act's (act 4bd7ee51-bce1-45d1-927c-4eeed90c7093, caller 4bd7ee51-bce1-45d1-927c-4eeed90c7093, other service 4bd7ee51-bce1-45d1-927c-4eeed90c7093); tenant id at the caller south, at the other service south; trace id the same; key the same
3.6 | Hand over, the cab's handler throws | 3 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
3 | Hand over, checked in the handler, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
8 | Connected, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 5d0755ab-2398-4027-beb8-3fffdcea8c4b, caller 5d0755ab-2398-4027-beb8-3fffdcea8c4b, other service c3875afc80247f5c9e7a143de0a25f00); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act 6dd0150a-6053-48a7-b5c5-bbf6013e9076, caller 6dd0150a-6053-48a7-b5c5-bbf6013e9076, other service c3875afc80247f5c9e7a143de0a25f00); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
3.7 | Hand over, no such cab | 2 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 1 | correlation id the same, the act's (act 5042eeb6-e643-4e33-83fd-89325b61242c, caller 5042eeb6-e643-4e33-83fd-89325b61242c, other service 5042eeb6-e643-4e33-83fd-89325b61242c); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 1 | correlation id the same, the act's (act 40a266f7-6fb5-48e4-8307-983750da5958, caller 40a266f7-6fb5-48e4-8307-983750da5958, other service 40a266f7-6fb5-48e4-8307-983750da5958); tenant id at the caller south, at the other service south; trace id different; key the same
8 | In memory, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act b732d80b-e02e-4678-a8b9-4718d20f62c4, caller b732d80b-e02e-4678-a8b9-4718d20f62c4, other service dd284d9417e9cc002cb3f2441bd3130d); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act e2ef2341-aa24-4e0b-9548-059f580877bc, caller e2ef2341-aa24-4e0b-9548-059f580877bc, other service dd284d9417e9cc002cb3f2441bd3130d); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act 379c256a-0ceb-4425-8886-827ecc492dd7, caller 379c256a-0ceb-4425-8886-827ecc492dd7, other service b1ed3ae8826a6b19f7bcf2721de45117); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act d35fd7af-33ea-47e3-9aa3-693c577c9832, caller d35fd7af-33ea-47e3-9aa3-693c577c9832, other service b1ed3ae8826a6b19f7bcf2721de45117); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
4 | Hand over, the sender's clock, with its offset | 2 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3329129-06:00, at the cab 2026-12-23T18:47:57.3329129+00:00, in the event 2026-12-23T18:47:57.3329129+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, the last tick of a second, at +05:30 | 2 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
4 | Hand over, the sender's clock, with its offset | 3 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3409755-06:00, at the cab 2026-12-23T18:47:57.3409755+00:00, in the event 2026-12-23T18:47:57.3409755+00:00: the same tick, offset -06:00:00 became 00:00:00
3.7 | Hand over, no such cab | 3 | caller saw a reply with no 1 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.UnknownSagaException); events 0
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 3 | correlation id the same, the act's (act 889326ae-b68a-4f85-88a4-5b5cb0292db6, caller 889326ae-b68a-4f85-88a4-5b5cb0292db6, other service 889326ae-b68a-4f85-88a4-5b5cb0292db6); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 3 | correlation id the same, the act's (act 215c7d48-f11b-46da-8c87-59c56ed72e0d, caller 215c7d48-f11b-46da-8c87-59c56ed72e0d, other service 215c7d48-f11b-46da-8c87-59c56ed72e0d); tenant id at the caller south, at the other service south; trace id different; key the same
3 | Send, a Validate method on the service class, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
8 | In memory, tenant header trusted, interceptor for each client, act 1 | 2 | correlation id the same, the act's (act c72fdaa9-89f0-47a1-b6c8-64d485e4783c, caller c72fdaa9-89f0-47a1-b6c8-64d485e4783c, other service c72fdaa9-89f0-47a1-b6c8-64d485e4783c); tenant id at the caller north, at the other service north; trace id different; key the same
8 | In memory, tenant header trusted, interceptor for each client, act 2 | 2 | correlation id the same, the act's (act d16015ba-d642-4713-964b-042bf4d0e7a3, caller d16015ba-d642-4713-964b-042bf4d0e7a3, other service d16015ba-d642-4713-964b-042bf4d0e7a3); tenant id at the caller south, at the other service south; trace id different; key the same
3 | Send, checked in the service class, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
8 | In memory, tenant header trusted, act 1 | 2 | correlation id different, not the act's, but the trace id of the first act (act 2f3931f6-c05b-461e-8dde-9f0000770c46, caller 2f3931f6-c05b-461e-8dde-9f0000770c46, other service af932c46391f3a97121dbc4737f2b133); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 2 | correlation id different, not the act's, but the trace id of the first act (act d86a785d-8716-43d2-961a-627be05101fb, caller d86a785d-8716-43d2-961a-627be05101fb, other service af932c46391f3a97121dbc4737f2b133); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
3 | Send, checked in the service class, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
8 | In memory, tenant header trusted, act 1 | 3 | correlation id different, not the act's, but the trace id of the first act (act 9995cf7e-6842-402e-af93-1eca1c433cd5, caller 9995cf7e-6842-402e-af93-1eca1c433cd5, other service eb9bbefd7f8bb97d0c7b11e191e9c4aa); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, tenant header trusted, act 2 | 3 | correlation id different, not the act's, but the trace id of the first act (act 980644ef-0eb5-4833-ae20-6927a688ddcc, caller 980644ef-0eb5-4833-ae20-6927a688ddcc, other service eb9bbefd7f8bb97d0c7b11e191e9c4aa); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
8 | Connected, tenant header trusted, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act de1d9a07-1ba8-457f-9c1b-3f44c6adb13f, caller de1d9a07-1ba8-457f-9c1b-3f44c6adb13f, other service 0a1c0c9596ce7c058e74b19c91539f86); tenant id at the caller north, at the other service *DEFAULT*; trace id the same; key the same
8 | Connected, tenant header trusted, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act cc3addc7-9a8c-4a06-b81f-b7f908a0a19d, caller cc3addc7-9a8c-4a06-b81f-b7f908a0a19d, other service 0a1c0c9596ce7c058e74b19c91539f86); tenant id at the caller south, at the other service *DEFAULT*; trace id the same; key the same
3 | Hand over, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an id that is not a GUID | 3 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
3 | Send, an id that is not a GUID | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an id that is not a GUID | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an id that is not a GUID | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an id that is not a GUID | 1 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
4 | Hand over, the sender's clock, with its offset | 1 | id sent as C, at the cab the same GUID; sent 2026-12-23T12:47:57.3022633-06:00, at the cab 2026-12-23T18:47:57.3022633+00:00, in the event 2026-12-23T18:47:57.3022633+00:00: the same tick, offset -06:00:00 became 00:00:00
3.6 | Hand over, the cab's handler throws | 1 | caller saw a reply with no 1 from 'handler'; runs 1; dead letters 1 (System.InvalidOperationException); events 0
8 | In memory, act 1 | 1 | correlation id different, not the act's, but the trace id of the first act (act 89d3c408-07f2-441d-95bd-e44dac04b911, caller 89d3c408-07f2-441d-95bd-e44dac04b911, other service a98869a14fb3f540e7e7c2aef9b19a07); tenant id at the caller north, at the other service *DEFAULT*; trace id different; key the same
8 | In memory, act 2 | 1 | correlation id different, not the act's, but the trace id of the first act (act 77c5dc98-0331-41ed-8154-d8709836fcf8, caller 77c5dc98-0331-41ed-8154-d8709836fcf8, other service a98869a14fb3f540e7e7c2aef9b19a07); tenant id at the caller south, at the other service *DEFAULT*; trace id different; key the same
4 | Hand over, the last tick of a second, at +05:30 | 3 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
3 | Hand over, checked in the handler, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 2 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
3 | Hand over, checked in the handler, an id that is not a GUID | 2 | caller saw InvalidArgument (cab_id is not a GUID: 'cab 54'); runs 0; dead letters 0; events 0
4 | Hand over, the last tick of a second, at +05:30 | 1 | id sent as C, at the cab the same GUID; sent 2026-12-31T23:59:59.9999999+05:30, at the cab 2026-12-31T18:29:59.9999999+00:00, in the event 2026-12-31T18:29:59.9999999+00:00: the same tick, offset 05:30:00 became 00:00:00
3 | Send, a Validate method on the service class, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, an empty id | 2 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Send, an empty id | 1 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, an empty id | 3 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, an empty id | 1 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Hand over, an empty id | 3 | caller saw Internal (Unrecognized Guid format.); runs 0; dead letters 0; events 0
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 3 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
4 | Hand over, the id in capitals and without dashes | 2 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3329129-06:00, at the cab 2026-12-23T18:47:57.3329129+00:00, in the event 2026-12-23T18:47:57.3329129+00:00: the same tick, offset -06:00:00 became 00:00:00
4 | Hand over, 123456789 nanoseconds, which .NET's clock cannot say | 1 | id sent as C, at the cab the same GUID; sent "2027-01-15T08:00:00.123456789Z", at the cab 2027-01-15T08:00:00.1234567+00:00, in the event 2027-01-15T08:00:00.1234567+00:00: 89 nanoseconds lost
3 | Hand over, checked in the handler, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
4 | Hand over, the id in capitals and without dashes | 3 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3409755-06:00, at the cab 2026-12-23T18:47:57.3409755+00:00, in the event 2026-12-23T18:47:57.3409755+00:00: the same tick, offset -06:00:00 became 00:00:00
3 | Hand over, checked in the handler, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, a Validate method on the service class, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, checked in the handler, an empty id | 2 | caller saw InvalidArgument (cab_id is not a GUID: ''); runs 0; dead letters 0; events 0
3 | Send, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 3 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, no sent time | 2 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Send, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, a Validate method on the proto stub, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Send, checked in the service class, no sent time | 1 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
3 | Hand over, no sent time | 3 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
3 | Hand over, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, checked in the service class, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
4 | Hand over, the id in capitals and without dashes | 1 | id sent as C in another spelling, at the cab the same GUID; sent 2026-12-23T12:47:57.3022633-06:00, at the cab 2026-12-23T18:47:57.3022633+00:00, in the event 2026-12-23T18:47:57.3022633+00:00: the same tick, offset -06:00:00 became 00:00:00
2.5 | Send | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
7.1 | Connected | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 929 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 976 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1104 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
2.5 | Send | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
7.1 | Connected | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1090 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | Send, a Validate method on the service class, no sent time | 1 | caller saw Internal (Object reference not set to an instance of an object.); runs 0; dead letters 0; events 0
7.1 | Connected, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
2.4 | Hand over | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.3 | Hand over | 3 | call's message entered after the first left (2029 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Hand over | 2 | call 1: reply at 111 ms; handler entered at 180 ms, left at 686 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 6 ms; handler entered at 8 ms, left at 542 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
failed the_other_service_handles_the_call(1) (1s 411ms)
2.4 | Send | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Send | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
3 | Hand over, checked in the handler, no sent time | 2 | caller saw InvalidArgument (sent_at is not set); runs 0; dead letters 0; events 0
2.2 | Hand over | 3 | call 1: reply at 124 ms; handler entered at 246 ms, left at 746 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 4 ms; handler entered at 5 ms, left at 509 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.2 | Hand over | 1 | call 1: reply at 116 ms; handler entered at 326 ms, left at 834 ms; caller saw a reply with no 1 from 'handler'; call 2: reply at 4 ms; handler entered at 6 ms, left at 508 ms; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
2.4 | Hand over | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
7.1 | Connected, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1303 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | Send, a Validate method on the service class, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
7.1 | Connected, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
3 | Hand over, checked in the handler, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, checked in the handler, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, a Validate method on the service class, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
2.2 | Send | 3 | call 1: reply at 17 ms; handler entered at 89 ms, left at 621 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 5 ms; handler entered at 6 ms, left at 557 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | Send, checked in the service class, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, a Validate method on the proto stub, an id of zeros | 1 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
2.4 | Hand over | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.4 | Send | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20, handled in order; callers saw 20 x a reply; events 20 of 20, twice 0
2.2 | Send | 2 | call 1: reply at 21 ms; handler entered at 141 ms, left at 650 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 3 ms; handler entered at 6 ms, left at 513 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
7.1 | Connected, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
3 | Send, an id of zeros | 2 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, an id of zeros | 3 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Send, checked in the service class, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
2.2 | Send | 1 | call 1: reply at 14 ms; handler entered at 150 ms, left at 653 ms; caller saw a reply with no 1 from 'service'; call 2: reply at 4 ms; handler entered at 7 ms, left at 508 ms; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | Hand over, a Validate method on the proto stub, an id of zeros | 3 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
3 | Hand over, a Validate method on the proto stub, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
2.5 | Hand over | 3 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
7.1 | In memory | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1286 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1472 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | Connected, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1604 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | Send, a Validate method on the service class, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
failed the_other_service_handles_the_call(3) (1s 586ms)
2.3 | Hand over | 1 | call's message entered after the first left (2080 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
7.1 | In memory, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1694 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
2.5 | Hand over | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
2.3 | Send | 2 | call's message entered after the first left (2087 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
3 | Send, an id of zeros | 1 | caller saw a reply with no 4 from 'service'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
2.3 | Send | 1 | call's message entered after the first left (2084 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
7.1 | In memory | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1624 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | Hand over, checked in the handler, an id of zeros | 2 | caller saw a reply with no 4 from 'handler'; runs 0; dead letters 1 (Wolverine.Persistence.Sagas.IndeterminateSagaStateIdException); events 0
failed the_other_service_handles_the_call(2) (1s 680ms)
2.5 | Hand over | 1 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
7.1 | In memory, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1884 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
7.1 | In memory | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1864 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
7.1 | In memory, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
2.3 | Hand over | 2 | call's message entered after the first left (2326 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'handler'; events 2 of 2, twice 0, saved in the order 1 2
7.1 | In memory, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
2.3 | Send | 3 | call's message entered after the first left (2196 ms after the first entered); runs of the first 1, of the call's 1; caller saw a reply with no 2 from 'service'; events 2 of 2, twice 0, saved in the order 1 2
2.5 | Send | 2 | runs 20, of them retries 0, overlapping 0, placed on the slot 20; callers saw 20 x a reply; events 20 of 20, twice 0
failed the_other_service_handles_the_call(2) (2s 260ms)
failed the_other_service_handles_the_call(1) (2s 208ms)
failed the_other_service_handles_the_call(3) (1s 874ms)
7.4 | Connected | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5354 ms
7.2 | In memory, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.2 | Connected | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | In memory, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.2 | In memory, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
7.2 | Connected, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
7.2 | Connected | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
5 | A durable local queue, no rating, no tags and a stand | 1 | sent [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the handler got the same object [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the stored body, read back: [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 4]; the stored body: {"text":"Bo's","at":{"seconds":1798018200,"nanos":123456700},"rating":0,"hasRating":false,"tags":[],"street":"","hasStreet":false,"stand":4,"hasStand":true,"placeCase":6}; error: none
7.2 | Connected | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | In memory | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.2 | Connected, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
7.2 | In memory | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.4 | Connected | 3 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2807 ms
7.5 | Connected | 3 | correlation id different (1c4c43c3-1679-4225-b02e-31cb3c94efca at the caller, 822d2f5c98a56d9110a2bf3af0c4519f at the other service), and not the act's; trace id the same; key the same
7.2 | In memory | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
7.4 | In memory | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2696 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 232ms)
7.4 | Connected | 1 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2835 ms
7.2 | Connected, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller4…
5 | A durable local queue, only a text | 1 | sent [text "Cy's", at not set, rating not set, tags none, place not set]; the handler got the same object [text "Cy's", at not set, rating not set, tags none, place not set]; the stored body, read back: [text "Cy's", at not set, rating 0, tags none, place stand 0]; the stored body: {"text":"Cy's","at":null,"rating":0,"hasRating":false,"tags":[],"street":"","hasStreet":false,"stand":0,"hasStand":false,"placeCase":0}; error: none
7.5 | In memory | 1 | correlation id different (65c8c0d2-b1ac-47c4-89f0-125e3bd1a283 at the caller, ed33431b3533cfb8afbd8bb696124a75 at the other service), and not the act's; trace id different (ed33431b3533cfb8afbd8bb696124a75 at the caller, 47ec4c2a7940850686294bae99b30c0b at the other service); key the same
7.5 | In memory | 3 | correlation id different (65ae6fd5-3768-4e37-8943-3d4166fdc985 at the caller, 71c65bd390cc82da3b6f0d41ce788e18 at the other service), and not the act's; trace id different (71c65bd390cc82da3b6f0d41ce788e18 at the caller, d1d0349317a7b43ca7b1a8ad8187f75e at the other service); key the same
5 | A durable local queue, a rating of 0, two tags and a street | 1 | sent [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the handler got the same object [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the stored body, read back: [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 0]; the stored body: {"text":"Ann's","at":{"seconds":1798018200,"nanos":123456700},"rating":0,"hasRating":true,"tags":["a","b"],"street":"Main","hasStreet":true,"stand":0,"hasStand":false,"placeCase":5}; error: none
7.5 | Connected | 1 | correlation id different (e1feea4d-4347-48a1-a0e4-8b5df7f1a586 at the caller, 6cbcf38a3c4882a55a1ba398e92f4af2 at the other service), and not the act's; trace id the same; key the same
7.4 | In memory | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2533 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (3s 081ms)
7.5 | Connected, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | Connected, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory | 2 | correlation id different (c612e3fc-7027-4952-9831-8f4f42fbf5a3 at the caller, 01c16e8e6667f14098c8dc6422f76824 at the other service), and not the act's; trace id different (01c16e8e6667f14098c8dc6422f76824 at the caller, 6b3d180258a87de05ca4742db4658ee1 at the other service); key the same
7.5 | Connected, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | Connected | 2 | correlation id different (19bdcb11-aa54-4ce0-aa39-71ff7eb9eb07 at the caller, 0992723fb25e4d2f57b6f2a43c3aaedd at the other service), and not the act's; trace id the same; key the same
7.4 | Connected, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4017 ms
7.5 | In memory, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.5 | In memory, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike06.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike06.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
7.4 | In memory, host looked up on each call | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2984 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (3s 548ms)
7.4 | In memory, host looked up on each call | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3052 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 686ms)
7.4 | In memory, host looked up on each call | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3118 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 659ms)
7.4 | In memory | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3192 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 728ms)
7.4 | Connected, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4276 ms
5 | A PostgreSQL queue, a rating of 0, two tags and a street | 1 | sent [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags a+b, place street "Main"]; the handler got a copy [text "Ann's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 0]; error: none
5 | A PostgreSQL queue, no rating, no tags and a stand | 1 | sent [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating not set, tags none, place stand 4]; the handler got a copy [text "Bo's", at 2026-12-23T09:30:00.1234567+00:00, rating 0, tags none, place stand 4]; error: none
7.4 | In memory, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3637 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (5s 323ms)
5 | A PostgreSQL queue, only a text | 1 | sent [text "Cy's", at not set, rating not set, tags none, place not set]; the handler got a copy [text "Cy's", at not set, rating 0, tags none, place stand 0]; error: none
7.4 | In memory, host looked up on each call, refusing while it is down | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4908 ms
7.4 | In memory, host looked up on each call, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3683 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (5s 277ms)
7.4 | In memory, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3799 ms
7.4 | In memory, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3909 ms
7.4 | In memory, host looked up on each call, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3472 ms
7.4 | In memory, host looked up on each call, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3649 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (5s 528ms)
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (5s 416ms)
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (5s 519ms)
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (5s 427ms)
7.4 | Connected, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4714 ms
7.4 | In memory, host looked up on each call, refusing while it is down | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5038 ms
7.4 | In memory, host looked up on each call, refusing while it is down | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4998 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4732 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4592 ms
7.4 | In memory, host looked up on each call, refusing while it is down, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4650 ms
<repo>\spikes\06-proto-contracts\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64) failed with 21 error(s) [+195/x21/?0] (40s 777ms)
Test run summary: Failed!
  total: 216
  failed: 21
  succeeded: 195
  skipped: 0
  duration: 40s 949ms
Test run completed with non-success exit code: 2. At least one test failed. See: https://aka.ms/testingplatform/exitcodes
$ echo $?
2
```

7. **Containers and processes.** Run more than 15 seconds after the last run. The two containers are older ones of Erik's. The second command, in PowerShell, looks for every process that has a spike's folder or its programs in its command line, and finds none.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   7 days ago    Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   12 days ago   Exited (0) 12 days ago             marten-snapshot-repro-pg
$ @(Get-CimInstance Win32_Process | Where-Object { $_.ProcessId -ne $PID -and $_.CommandLine -match '06-proto-contracts|Specs\.(dll|exe)|01-grpc-into-an-actor|04-two-hosts-by-grpc' }).Count
0
```

8. **The findings note.** It has the form's seven headings.

```text
$ grep "^## " spikes/06-proto-contracts/FINDINGS.md
## Question
## Built
## Measured
## Finding
## For the model
## For JasperFx
## Posts
```

### Deviations

1. The run that check 6 shows is the first of measure 10's five parallel runs, and not one more run of its own.
2. Three runs were added after measure 10's six, with the PC's ports counted, to see why one of the six had failed more specs.
3. `repro/pipeline.cs` goes with no issue. It shows, on Microsoft's client factory alone, the one difference between measure 6's two ways that the specs could not show.
4. In Verified, two folders on Erik's PC are written as `<repo>` and `<sdk>`, since no committed log may hold a path of his PC. Nothing else in the lines that are kept was changed.
5. The pull request's body is this Summary without the measure lines of checks 5 and 6. With them it is about twice what GitHub allows. They are all here and in `FINDINGS.md`.

### Spent against projected

- **Wall-clock:** About half an hour, ten minutes of it for measure 10's six runs. Projected: about two hours.
- **Compute:** 11 full runs of the specs, one of them of the copy outside the repo, and some 7 runs of a few specs while building. Spikes 1 and 4 ran once each. Projected: some 30 runs.
- **Erik's attention:** None until the pull request. As projected.
- **Context and tokens:** One long session, whose context filled up once and was summarised. Projected: one long session.
- **The record:** The spike's folder with its findings note, four repros and one more small program, this report, one pin and one pull request. Projected: two to four repros, and otherwise the same.
- **Scope:** What the handoff names, and nothing else. As projected.
- **Account usage:** One session, no subagents. As projected.
