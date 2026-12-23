# Report: box 1 · pass 5

## Plan

1. Read what the specs rest on in the sources at the pinned versions: WolverineFx.Bobcat's steps, the typed client, and Alba's host.
2. Write four projects in `spikes/04-two-hosts-by-grpc/`: the contracts, the caller with the cab, the other service, and the specs. Get measure 1 through in shape A, then in shape B, with neither service's own files changed for a shape.
3. Add one group of specs for each of measures 2 to 7, and read every line that surprises against the source before it is written down.
4. Review the running specs with the JasperFx AI skills on Erik's PC that cover them, and log what they find.
5. Make the final run, then measure 8's 23 runs, and write `FINDINGS.md` from them, with any JasperFx finding as a drafted issue and a small repro.
6. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** Two to three hours. Pass 4 took about one, with one host for each spec and no gRPC.
- **Compute:** Forty to sixty runs of the specs on Erik's PC, 23 of them for measure 8, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding. Docker Desktop is already running.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note and a repro or two, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and projected spend were committed first, as `629ae3f`.
- The spike is in `spikes/04-two-hosts-by-grpc/`: the caller, the other service, their contracts, one TUnit project of 147 specs, the findings note, and one repro under `repro/`. It prints 160 lines, one or more for each measure, shape and repeat.
- Shapes A and B were measured. Measure 4 has two more forms of A, to find the smallest change that reaches the new host. Measure 3 has a form of B on Kestrel's default protocols, to look for a fault that A hides.
- Each pair has its own database in the one container, and each host its own schemas in that database. Pairs that share a database wait for each other's migration locks, and the run then took 72 seconds in place of 46.
- A run takes about 50 seconds with its container. One spec at a time it takes over five minutes, which only measure 8 needs.

## Role

The Finding says what the measurements support, and rules nothing. The specs changed for no skill, and no failing spec was changed to pass.

## Context

- What the handoff's trial saw held when measured again: `Internal` against `Unavailable` in an outage, the trace id that does not cross in A, and `ThenHandled<T>(by)` failing on a call.
- Two issues for JasperFx/wolverine are drafted in `FINDINGS.md`. Issue 1 was found in this pass: `ThenHandled<T>()` passes on a call that was refused. Neither is opened.
- One of the 23 repeated runs had an extra failure, where a host could not open a connection to PostgreSQL. The likely cause is inferred, and `FINDINGS.md` says how.
- NuGet had the same newer versions that the handoff names, and no others, when check 2 was run. WolverineFx 7.4.1 came out during the pass.
- After the pull request was open, Erik asked whether the findings hold on 7.4.0. They do, on 7.4.0 and on 7.4.1, as `FINDINGS.md` says under "For JasperFx". That was run in copies outside the repo, and no pin moved.
- From the skills:
  - `wolverine-integrations-grpc` says that the caller catches the same exception type that the handler threw. Measured, it catches only the base type that Wolverine's table maps, and any other exception arrives as `RpcException`.
  - `wolverine-testing-integration` says that an exception in the other host fails the test by default. A refused call does not: its record holds no exception, which is the cause of the first drafted issue.
  - `critterstack-sdd-bobcat-authoring` says that the adapter fails a test with gathered wrongs. On TUnit it does not, as spike 3 found.

## Constraints

- Only the named paths changed. No pin moved, no package was added, nothing was merged, and no issue was opened.
- The spike removed its own containers. Two older containers on Erik's PC use the same image, and were left alone. The build servers that this pass's first build had started were stopped by their ids.

| Time (UTC, 2026-12-23) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 00:35 | `wolverine-integrations-grpc` | The whole spike | Nothing | The claim about exception types, above. It has nothing on testing |
| 00:35 | `wolverine-testing-alba` | `Specs` | Nothing | It calls a new `AlbaHost` for each test a mistake. The specs do that on purpose, as spike 3 found a cab needs. It advises a longer timeout than the default 5 seconds; the specs use 15 |
| 00:35 | `wolverine-testing-with-tunit` | `Specs` | Nothing | It advises one host for the session, which the specs do not follow for the same reason. It has nothing on two hosts |
| 00:35 | `critterstack-sdd-bobcat-authoring` | `Specs` | Nothing | Arrange with events and act once, as the specs do. The claim about gathered wrongs, above. It has nothing on a second service |
| 00:35 | `wolverine-testing-integration` | `Specs` | Nothing | It advises `AlsoTrack` for a message that crosses hosts, as the specs do. The claim about exceptions, above |
| 00:35 | `wolverine-testing-integration-marten` | `Specs` | Nothing | The hosts are in solo mode, as it advises. That does not avoid the migration locks |
| 00:35 | `wolverine-testing-test-parallelization` | `Specs` | Nothing | It advises new ids and a database for each fixture, as the specs do |
| 00:39 | `wolverine-messaging-logical-deduplication` | The whole spike | Nothing | The key is a domain fact on the message, and a repeat is `AlreadyExists` over gRPC, as measured. It warns that of two calls at once, the loser may do its work first; that was not measured |

Listed on the PC and not used: `wolverine-testing-with-aspire`, `wolverine-testing-with-testcontainers`, `wolverine-testing-with-nunit`, `wolverine-testing-with-mstest`, `marten-integration-testing`, `wolverine-handlers-sagas` and `critterstack-arch-new-project-wolverine-marten`. The first five cover other tools or the same ground as those above, and the last two cover handlers and setup, not specs.

## Summary

Yes: two hosts started with Alba in one spec run call each other by gRPC, in both directions, and nothing in the services changes for it. The measurements support specs in memory for a slice, with a few over a real connection beside them. The two agree on all that a slice states: each service's events, what is sent, the refusals and the idempotency key.

In memory hides five things. The worst is that Kestrel's default settings refuse every gRPC call without TLS, while every spec in memory passes. The others are a deadline's status, an outage, a stop during a call, and the trace id. A spec that spans two services needs `AlsoTrack(other)` and a second `WolverineScenario` for the other service's store.

`ThenHandled` cannot be trusted on a call. `ThenHandled<T>(by)` fails when the call worked, and `ThenHandled<T>()` passes when it was refused. Both are drafted as issues for JasperFx/wolverine in `FINDINGS.md`, with a repro, and neither is opened.

Of 147 specs 126 pass, and the 21 that fail are measurements. In 22 of 23 repeated runs the result was the same, and in one a further spec failed, because its host could not open a connection to PostgreSQL.

### Verified

`BASE` is `bf431ed6a284da367ec75834e8748098469b2601`.

1. **Paths.** The report, and files in the spike's folder.

```text
$ git diff --name-only bf431ed6a284da367ec75834e8748098469b2601...HEAD
docs/handoffs/box-1-pass-5-report.md
spikes/04-two-hosts-by-grpc/Caller/Cab.cs
spikes/04-two-hosts-by-grpc/Caller/Caller.csproj
spikes/04-two-hosts-by-grpc/Caller/Handlers.cs
spikes/04-two-hosts-by-grpc/Caller/Program.cs
spikes/04-two-hosts-by-grpc/Contracts/Calls.cs
spikes/04-two-hosts-by-grpc/Contracts/Contracts.csproj
spikes/04-two-hosts-by-grpc/Contracts/Notes.cs
spikes/04-two-hosts-by-grpc/FINDINGS.md
spikes/04-two-hosts-by-grpc/Other/Other.csproj
spikes/04-two-hosts-by-grpc/Other/Program.cs
spikes/04-two-hosts-by-grpc/Other/Ride.cs
spikes/04-two-hosts-by-grpc/Specs/Cost.cs
spikes/04-two-hosts-by-grpc/Specs/EachCallsTheOther.cs
spikes/04-two-hosts-by-grpc/Specs/Failures.cs
spikes/04-two-hosts-by-grpc/Specs/OneSlice.cs
spikes/04-two-hosts-by-grpc/Specs/Outage.cs
spikes/04-two-hosts-by-grpc/Specs/PairSpec.cs
spikes/04-two-hosts-by-grpc/Specs/Pairs.cs
spikes/04-two-hosts-by-grpc/Specs/Specs.csproj
spikes/04-two-hosts-by-grpc/Specs/WhatCrosses.cs
spikes/04-two-hosts-by-grpc/repro/handled.cs
```

2. **NuGet.** Every pin is there and listed. Read on 2026-12-22 (US Central) from the two endpoints that the handoff names, by a script outside the repo.

```text
package | pin | listed | highest stable version listed
CritterWatch | 2.1.0 | true | 2.1.0
Wolverine.CritterWatch | 2.1.0 | true | 2.1.0
WolverineFx | 7.3.0 | true | 7.4.0
WolverineFx.Actors | 7.3.0 | true | 7.4.0
WolverineFx.Grpc | 7.3.0 | true | 7.4.0
WolverineFx.Bobcat | 7.3.0 | true | 7.4.0
WolverineFx.Marten | 7.3.0 | true | 7.4.0
WolverineFx.RuntimeCompilation | 7.3.0 | true | 7.4.0
Marten | 10.5.0 | true | 10.6.0
Bobcat | 1.5.2 | true | 1.5.2
Bobcat.TUnit | 1.5.2 | true | 1.5.2
Alba | 9.0.1 | true | 9.0.1
TUnit | 1.95.9 | true | 1.95.10
Testcontainers.PostgreSql | 4.17.0 | true | 4.17.0
```

3. **Solution.** It builds, and holds no project.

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

4. **The spike.** It runs 147 specs and prints 160 lines, the same as in `FINDINGS.md`. The exit code is 2 because 21 specs fail, and each failure is a measurement. Stack traces, Bobcat's reports and the schemas' SQL are cut, as the handoff allows. This run came after the 23 of measure 8.

```text
$ dotnet test --project spikes/04-two-hosts-by-grpc/Specs
Running tests from C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64)
3 | B, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | B, not found | 1 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, not found | 2 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, deadline passes | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, deadline passes | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
6 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
2 | A, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, deadline passes | 2 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | A, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | B, deadline passes | 1 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
3 | A, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
6 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
3 | A, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | A, deadline passes | 2 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpResetTestException: The application reset the request with error code 8."; the other service's work: told to stop; the cab's fault: RpcException; the act's error: none; ride: none
6 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
3 | B, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
2 | A | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | B, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
2 | B, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, Kestrel's default protocols | 1 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
2 | A | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7 | B, Kestrel's default protocols, first pair of this shape | 1 | started in 8350 ms as pair 20 of the run, 46 others starting; caller stopped in 127 ms, then other service stopped in 56 ms
failed a_ride_is_offered(1) (3s 757ms)
2 | B, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
2 | A | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, refused, an InvalidOperationException | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
7 | B, other service started first, first pair of this shape | 1 | started in 8478 ms as pair 39 of the run, 28 others starting; caller stopped in 150 ms, then other service stopped in 128 ms
2 | A, other service started first | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
6 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
3 | B, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
2 | B, other service started first | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, deadline passes | 3 | the caller saw TimeoutException (DeadlineExceeded), detail "none"; the other service's work: told to stop; the cab's fault: TimeoutException; the act's error: none; ride: none
7 | A, during a call, other service stopped first | 3 | started in 8546 ms as pair 109 of the run, 26 others starting; other service stopped in 89 ms, then caller stopped in 3201 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 2 | started in 8528 ms as pair 101 of the run, 30 others starting; other service stopped in 89 ms, then caller stopped in 3201 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, during a call, other service stopped first | 1 | started in 8488 ms as pair 91 of the run, 32 others starting; other service stopped in 89 ms, then caller stopped in 3259 ms; the caller saw RpcException (Unknown); the other service's work: finished
7 | A, first pair of this shape | 1 | started in 8488 ms as pair 91 of the run, 32 others starting; other service stopped in 89 ms, then caller stopped in 3259 ms
3 | A, refused, an Exception | 3 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
2 | B | 3 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, caller cancels | 2 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
7 | B, during a call, caller stopped first | 2 | started in 8457 ms as pair 128 of the run, 38 others starting; caller stopped in 3350 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 2 | started in 8348 ms as pair 54 of the run, 43 others starting; caller stopped in 3414 ms, then other service stopped in 245 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 1 | started in 8494 ms as pair 6 of the run, 29 others starting; caller stopped in 3353 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
7 | B, during a call, caller stopped first | 1 | started in 8548 ms as pair 125 of the run, 21 others starting; caller stopped in 3353 ms, then other service stopped in 310 ms; the caller saw none; the other service's work: finished
7 | A, during a call, caller stopped first | 3 | started in 8647 ms as pair 90 of the run, 10 others starting; caller stopped in 3358 ms, then other service stopped in 308 ms; the caller saw none; the other service's work: finished
3 | B, Kestrel's default protocols | 2 | the caller saw RpcException (Unavailable), RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
7 | B, during a call, caller stopped first | 3 | started in 8627 ms as pair 130 of the run, 2 others starting; caller stopped in 3398 ms, then other service stopped in 375 ms; the caller saw none; the other service's work: finished
2 | B | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
7 | B, during a call, other service stopped first | 3 | started in 8480 ms as pair 137 of the run, 30 others starting; other service stopped in 3535 ms, then caller stopped in 405 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 1 | started in 8637 ms as pair 133 of the run, 7 others starting; other service stopped in 3638 ms, then caller stopped in 378 ms; the caller saw none; the other service's work: finished
7 | B, during a call, other service stopped first | 2 | started in 8569 ms as pair 135 of the run, 31 others starting; other service stopped in 3651 ms, then caller stopped in 370 ms; the caller saw none; the other service's work: finished
6 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> fails
3 | B, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
3 | A, caller cancels | 1 | the caller saw OperationCanceledException (Cancelled), detail "A task was canceled."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
2 | B | 1 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
failed a_ride_is_offered(2) (5s 412ms)
7 | B, first pair of this shape | 1 | started in 8227 ms as pair 42 of the run, 53 others starting; caller stopped in 363 ms, then other service stopped in 222 ms
3 | B, Kestrel's default protocols | 3 | the caller saw RpcException (Internal), detail "Error starting gRPC call. HttpRequestException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError) HttpProtocolException: The HTTP/2 server closed the connection. HTTP/2 error code 'HTTP_1_1_REQUIRED' (0xd). (HttpProtocolError)"; cab: RideAccepted, RideSettled; ride: none
3 | A, refused, an InvalidOperationException | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | B, refused, an Exception | 1 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
2 | A, other service started first | 2 | (a) the driver the other service was told: Ann; cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold
3 | B, refused, an Exception | 2 | the caller saw RpcException (Internal), detail "Ride R is closed"; the other service's work: none; the cab's fault: RpcException; the act's error: none; ride: none
failed a_ride_is_offered(3) (6s 209ms)
3 | B, caller cancels | 3 | the caller saw OperationCanceledException (Cancelled), detail "Call canceled by the client."; the other service's work: told to stop; the cab's fault: OperationCanceledException; the act's error: none; ride: none
6 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; ThenEvents(RideAccepted) fails; ThenMessageSent<OfferRide> passes; ThenCaused<CabAssigned> passes
3 | A, refused, an InvalidOperationException, with AlsoTrack | 2 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 2 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
7 | A, other service started first, first pair of this shape | 1 | started in 8554 ms as pair 49 of the run, 19 others starting; caller stopped in 341 ms, then other service stopped in 230 ms
3 | A, not found | 3 | the caller saw KeyNotFoundException (NotFound), detail "There is no ride R"; the other service's work: none; the cab's fault: KeyNotFoundException; the act's error: none; ride: none
1 | B, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1783 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | A, refused, an InvalidOperationException, with AlsoTrack | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 1 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
3 | A, refused, an InvalidOperationException, with AlsoTrack | 3 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
3 | A, refused, an InvalidOperationException, what the steps say | 3 | the refused call's records: ExecutionStarted (no exception), ExecutionFinished (no exception); ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenNotHandled<AssignCab>() fails
1 | B | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 1741 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 1813 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
3 | A, refused, an InvalidOperationException | 1 | the caller saw InvalidOperationException (FailedPrecondition), detail "Ride R is cancelled"; the other service's work: none; the cab's fault: InvalidOperationException; the act's error: none; ride: none
1 | B, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2060 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | B, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2374 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
failed the_other_service_handles_the_call(1) (2s 748ms)
1 | A, ThenHandled(by) as a step of the spec | 2 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | B | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2577 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
failed the_other_service_handles_the_call(2) (2s 960ms)
1 | B, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, ThenHandled(by) as a step of the spec | 1 | the call's records: ExecutionStarted by other, ExecutionFinished by other
1 | A, ThenHandled(by) as a step of the spec | 3 | the call's records: ExecutionStarted by other, ExecutionFinished by other
failed the_other_service_handles_the_call(2) (3s 093ms)
1 | A | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2215 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2209 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
failed the_other_service_handles_the_call(3) (3s 357ms)
failed the_other_service_handles_the_call(1) (3s 358ms)
failed the_other_service_handles_the_call(3) (3s 053ms)
1 | A, with AlsoTrack | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2535 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 3 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2569 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A, with AlsoTrack | 2 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned, CustomerTold; 2306 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> passes; ThenCaused<CustomerTold> passes; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> passes; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() passes; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() passes; ThenHandled<TellCustomer>(other) passes; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
1 | A | 1 | when the act ended, cab: RideAccepted, RideSettled; ride: CabAssigned; 2101 ms; ThenEvents(RideAccepted) passes; ThenEvents(RideAccepted, RideSettled) fails; ThenCaused<RideSettled> passes; ThenCaused<CabAssigned> fails; ThenCaused<CustomerTold> fails; ThenMessageSent<AskForRide> passes; ThenMessageSent<AssignCab> fails; ThenMessageSent<RideAnswer> passes; ThenMessageSent<TellCustomer> fails; ThenHandled<AskForRide>() passes; ThenHandled<AskForRide>(caller) passes; ThenHandled<AssignCab>() fails; ThenHandled<AssignCab>(other) fails; ThenHandled<TellCustomer>() fails; ThenHandled<TellCustomer>(other) fails; ThenHandled<RideAnswer>() passes; ThenHandled<RideAnswer>(caller) passes
2 | B, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | B | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller3…
4 | B | 1 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 2890 ms
2 | B | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | B, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | A, with AlsoTrack | 1 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
4 | B | 2 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 3060 ms
2 | A | 2 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A | 3 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
2 | A, with AlsoTrack | 2 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller2…
2 | A, with AlsoTrack | 3 | (b) when the act ended, cab: RideLost; later, cab: RideLost; ThenHandled<LoseRide>(caller) passes; LoseRide came by local:global-caller1…
2 | A | 1 | (b) when the act ended, cab: none; later, cab: RideLost; ThenHandled<LoseRide>(caller) fails; LoseRide came by none
4 | B | 3 | the caller saw none, last detail ""; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 3122 ms
4 | A | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2754 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (3s 728ms)
5 | A | 1 | correlation id the same, and the act's; trace id different (eb56ee23597525bf4e18635b11ad6a33 at the caller, 5bdeb9b12da9396fd1d83d71fdbd2f32 at the other service); key the same
5 | B | 2 | correlation id the same, and the act's; trace id the same; key the same
5 | B | 1 | correlation id the same, and the act's; trace id the same; key the same
5 | B | 3 | correlation id the same, and the act's; trace id the same; key the same
4 | A | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2536 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 404ms)
5 | B, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A | 3 | correlation id the same, and the act's; trace id different (e38ba3928829c976b8b58125584d3c47 at the caller, 0443d4e57001f02237a3b5f5b08b0f0f at the other service); key the same
5 | A | 2 | correlation id the same, and the act's; trace id different (4ab9dc6f69b37643fb500a45bf32ceb4 at the caller, bb50ce2b1bc577e61b50337890fdb11b at the other service); key the same
5 | B, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | B, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
4 | A, host looked up on each call | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2748 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, False) (3s 378ms)
5 | A, same key twice | 2 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A, same key twice | 1 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
5 | A, same key twice | 3 | the second caller saw RpcException (AlreadyExists), detail "This Spike04.AssignCab request is a duplicate of one that was already handled, so it was discarded and there is no Spike04.CabAccepted response. Do not retry it."; ride: CabAssigned, CustomerTold; the act's error: none
4 | A | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2943 ms
4 | A, host looked up on each call | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2869 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 599ms)
failed a_ride_is_offered_while_the_other_service_is_down(2, False) (3s 630ms)
4 | A, host looked up on each call | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 2934 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, False) (3s 641ms)
4 | A, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3176 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (5s 039ms)
4 | A, host looked up on each call, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3023 ms
4 | A, host looked up on each call, called before | 3 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3030 ms
4 | A, called before | 2 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3165 ms
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (4s 665ms)
7 | A, host looked up on each call, first pair of this shape | 1 | started in 4681 ms as pair 102 of the run, 36 others starting; other service stopped in 298 ms, then caller stopped in 16 ms, then other service stopped in 12 ms
failed a_ride_is_offered_while_the_other_service_is_down(3, True) (4s 794ms)
failed a_ride_is_offered_while_the_other_service_is_down(2, True) (4s 885ms)
4 | B, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4349 ms
4 | A, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3861 ms
4 | A, host looked up on each call, called before | 1 | the caller saw RpcException (Internal), last detail "Error starting gRPC call. ObjectDisposedException: Cannot access a disposed object. Object name: 'Microsoft.AspNetCore.TestHost.TestServer'."; the cab's answer: a fault, Grpc.Core.RpcException; ride: none; the act's error: none; 3377 ms
4 | B, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4549 ms
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (5s 708ms)
failed a_ride_is_offered_while_the_other_service_is_down(1, True) (5s 071ms)
4 | A, host looked up on each call, refusing while it is down | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4870 ms
4 | B, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error connecting to subchannel."; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4800 ms
4 | A, host looked up on each call, refusing while it is down | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4919 ms
4 | A, host looked up on each call, refusing while it is down | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5011 ms
4 | A, host looked up on each call, refusing while it is down, called before | 3 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4772 ms
4 | A, host looked up on each call, refusing while it is down, called before | 1 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 4612 ms
4 | A, host looked up on each call, refusing while it is down, called before | 2 | the caller saw RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), RpcException (Unavailable), last detail "Error starting gRPC call. HttpRequestException: The other service is stopped SocketException: No connection could be made because the target machine actively re…"; the cab's answer: assigned; ride: CabAssigned; the act's error: none; 5085 ms
7 | A, host looked up on each call, refusing while it is down, first pair of this shape | 1 | started in 4707 ms as pair 110 of the run, 34 others starting; other service stopped in 239 ms, then caller stopped in 14 ms, then other service stopped in 265 ms
7 | B, other service stopped first | 3 | started in 778 ms as pair 144 of the run, 0 others starting; other service stopped in 12 ms, then caller stopped in 20 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 1 | started in 775 ms as pair 124 of the run, 0 others starting; caller stopped in 17 ms, then other service stopped in 11 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 2 | started in 792 ms as pair 129 of the run, 0 others starting; caller stopped in 17 ms, then other service stopped in 9 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 1 | started in 766 ms as pair 138 of the run, 0 others starting; other service stopped in 10 ms, then caller stopped in 15 ms; the caller saw none; the other service's work: finished
7 | B, other service stopped first | 2 | started in 758 ms as pair 142 of the run, 0 others starting; other service stopped in 15 ms, then caller stopped in 16 ms; the caller saw none; the other service's work: finished
7 | B, caller stopped first | 3 | started in 790 ms as pair 134 of the run, 0 others starting; caller stopped in 15 ms, then other service stopped in 11 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 1 | started in 735 ms as pair 10 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 10 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 2 | started in 756 ms as pair 56 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 10 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 1 | started in 746 ms as pair 99 of the run, 0 others starting; other service stopped in 12 ms, then caller stopped in 13 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 2 | started in 744 ms as pair 105 of the run, 0 others starting; other service stopped in 13 ms, then caller stopped in 14 ms; the caller saw none; the other service's work: finished
7 | A, other service stopped first | 3 | started in 759 ms as pair 108 of the run, 0 others starting; other service stopped in 13 ms, then caller stopped in 15 ms; the caller saw none; the other service's work: finished
7 | A, caller stopped first | 3 | started in 807 ms as pair 95 of the run, 0 others starting; caller stopped in 16 ms, then other service stopped in 13 ms; the caller saw none; the other service's work: finished
C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll (net11.0|x64) failed with 21 error(s) [+126/x21/?0] (49s 244ms)
Test run summary: Failed!
  total: 147
  failed: 21
  succeeded: 126
  skipped: 0
  duration: 49s 480ms
Test run completed with non-success exit code: 2. At least one test failed. See: https://aka.ms/testingplatform/exitcodes
$ echo $?
2
```

5. **Containers and processes.** The two containers are older ones of Erik's. The second command looks for every process that has the spike's folder or its programs in its command line, and finds none. The build servers were stopped before it.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   7 days ago    Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   11 days ago   Exited (0) 11 days ago             marten-snapshot-repro-pg
$ @(Get-CimInstance Win32_Process | Where-Object { $_.ProcessId -ne $PID -and $_.CommandLine -match '04-two-hosts-by-grpc|Specs\.(dll|exe)|handled' }).Count
0
```

### Deviations

None.

### Spent against projected

- **Wall-clock:** About one hour, 20 minutes of it for the 20 parallel runs and 16 for the 3 others. Projected: 2 to 3 hours.
- **Compute:** About 35 runs of the specs: 23 for measure 8, the one reported here, and the rest while building, some of them of a few specs only. Projected: 40 to 60 runs.
- **Erik's attention:** None until the Finding. As projected.
- **Context and tokens:** One session, whose context filled up once and was summarised. Projected: one session.
- **The record:** The spike's folder with its findings note and one repro, and this report. As projected.
- **Scope:** What the handoff names, and nothing else. As projected.
- **Account usage:** One session, no subagents. As projected.
