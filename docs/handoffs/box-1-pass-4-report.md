# Report: box 1 · pass 4

## Plan

1. Move the TUnit pin with Appendix A's file, and check its hash.
2. Write one TUnit project: the cab actor on Marten, a host for shape A and one for shape B, the clock that shape B moves, and one group of specs for each measure. Build until every measure prints.
3. Where neither clock handles the reminder inside its step, look for shape C, with pinned packages only.
4. Review the running specs with the JasperFx AI skills on Erik's PC that cover them, and log what they find.
5. Make the final run, then measure 8's 25 runs, and write `FINDINGS.md` from them, with any JasperFx finding as a drafted issue and a small repro.
6. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** 60 to 90 minutes.
- **Compute:** Forty to sixty runs of the specs on Erik's PC, 25 of them for measure 8, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note, the TUnit pin, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and projected spend were committed first, as `4bf0f62`. The TUnit pin moved next, with Appendix A's command, as `3b8e5bf`.
- The spike is in `spikes/03-bobcat-specs-an-actor/`: one TUnit project of 84 specs, its findings note, and one repro under `repro/`. It prints one line for each spec, 84 in all.
- Shapes A and B were measured. Shape C was not built, since B handles the reminder inside its step.
- A run takes about 55 seconds with its container.

## Role

The Finding says what the measurements support, and rules nothing. The specs changed for no skill, and no failing spec was changed to pass.

## Context

- What the handoff listed as read held when measured: a reminder is not played inside `WhenTimePasses` on a host that calls `ShareClock()`, `ThenMessageScheduled` does not see a reminder, and `ResetAsync` leaves a slot's reminders in place.
- Three issues for JasperFx are drafted in `FINDINGS.md`, with a gap and four places in the documentation. None is opened.
- Bobcat.TUnit 1.5.2 passes a test whose steps found a wrong. The first trial was green for this reason. The specs' base class has an `[After(Test)]` hook that makes such a test fail, and the findings note says so.
- Erik's public repro of that bug was copied to a scratch folder and run there on this pass's versions. The clone itself was not touched.
- Local `main` was behind, and was fast-forwarded to the base commit before the branch was cut.

## Constraints

- Only the named paths changed. No pin but TUnit's moved, no package was added, nothing was merged, and no issue was opened.
- The spike removed its own containers. Two older containers on Erik's PC use the same image, and were left alone.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 07:36 | `critterstack-sdd-bobcat-authoring` | `CabSpec.cs`, `WithoutTime.cs`, `TimePasses.cs`, `OneAfterAnother.cs` | Nothing | Arrange with events and act once: a spec about a deadline cannot, since no Given sets a reminder. It says that the adapter fails a test with gathered wrongs, which is not so on TUnit, and that `WolverineSpec` can run in parallel, which is not so on one host |
| 07:36 | `wolverine-testing-with-tunit` | The same, and `Hosts.cs` | Nothing | It advises one host for the whole session, and never to wait for a set time. The specs do neither: the first broke them, and "not handled" has no signal to wait for |
| 07:36 | `wolverine-testing-integration-marten` | `Hosts.cs`, `CabSpec.cs` | Nothing | The host is in solo mode, as it advises. It resets data between tests, which measure 7 shows is not enough for an actor |
| 07:36 | `wolverine-testing-test-parallelization` | `Hosts.cs`, `OneAfterAnother.cs` | Nothing | It names two tracked sessions on one host as a mistake, as the shared runs show, and advises a host of its own for each |

Listed on the PC and not used: `wolverine-testing-integration`, `wolverine-testing-with-testcontainers`, `marten-integration-testing`, `marten-aggregate-handler-workflow`, `wolverine-handlers-sagas` and `wolverine-messaging-scheduled-messages`. The first three cover the same ground as the four above, and the others cover handlers and messages, not specs. No skill on the PC mentions `EventSourcedActor` or `[ActorReminder]`.

## Summary

Bobcat can specify CritterCabs' cab, with one condition: the host needs a clock of its own. Given events, a When that goes through the cab's mailbox, and exact Then events all work, and so do refusals and cascaded messages. A reminder is handled inside its step when the host's own `TimeProvider` is moved in a `WhenTracked` step (shape B). It is not when the host calls `ShareClock()` and the spec calls `WhenTimePasses` (shape A): there it fires just after the step.

Three limits matter for the model. `GivenEvents` sets no reminder, so a spec about time begins with a message. No step shows that a reminder was set, so a spec reads it from `IActorRegistry`. And each spec needs a host of its own, because a new cab id or `ResetAsync` does not stop an earlier spec's reminder from firing.

The suite gave the same result in 25 repeated runs, 20 in parallel and 5 one at a time. Of its 84 specs 63 pass, and the 21 that fail are measurements. Three issues for JasperFx are drafted in `FINDINGS.md`, and none is opened. One of them matters to every TUnit project: Bobcat.TUnit reports a specification with wrongs as passed.

### Verified

`BASE` is `7783286aeeeecece75811c1748dad41a2b8cd0a7`.

1. **Paths.** The pin, the report, and files in the spike's folder.

```text
$ git diff --name-only 7783286aeeeecece75811c1748dad41a2b8cd0a7...HEAD
Directory.Packages.props
docs/handoffs/box-1-pass-4-report.md
spikes/03-bobcat-specs-an-actor/Cab.cs
spikes/03-bobcat-specs-an-actor/CabSpec.cs
spikes/03-bobcat-specs-an-actor/FINDINGS.md
spikes/03-bobcat-specs-an-actor/Hosts.cs
spikes/03-bobcat-specs-an-actor/OneAfterAnother.cs
spikes/03-bobcat-specs-an-actor/Spike03.csproj
spikes/03-bobcat-specs-an-actor/TimePasses.cs
spikes/03-bobcat-specs-an-actor/WithoutTime.cs
spikes/03-bobcat-specs-an-actor/repro/reminders.cs
```

2. **The pins file.** It is its appendix.

```text
$ sha256sum Directory.Packages.props
e60a3b30122734f22a9a18b25ee76a2c12a6e7a65dadd4c0a12fb8dd0a6a8512 *Directory.Packages.props
```

3. **NuGet.** Every pin is there and listed. Read on 2026-12-22 from the two endpoints that the handoff names, by a script outside the repo. Marten and TUnit have a newer stable version. No pin was moved for that.

```text
package | pin | listed | highest stable version listed
CritterWatch | 2.1.0 | true | 2.1.0
Wolverine.CritterWatch | 2.1.0 | true | 2.1.0
WolverineFx | 7.3.0 | true | 7.3.0
WolverineFx.Actors | 7.3.0 | true | 7.3.0
WolverineFx.Grpc | 7.3.0 | true | 7.3.0
WolverineFx.Bobcat | 7.3.0 | true | 7.3.0
WolverineFx.Marten | 7.3.0 | true | 7.3.0
WolverineFx.RuntimeCompilation | 7.3.0 | true | 7.3.0
Marten | 10.5.0 | true | 10.6.0
Bobcat | 1.5.2 | true | 1.5.2
Bobcat.TUnit | 1.5.2 | true | 1.5.2
Alba | 9.0.1 | true | 9.0.1
TUnit | 1.95.9 | true | 1.95.10
Testcontainers.PostgreSql | 4.17.0 | true | 4.17.0
```

4. **Solution.** It builds, and holds no project.

```text
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]

Build succeeded.

C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.01
$ echo $?
0
$ cat CritterCabs.slnx
<Solution>
</Solution>
```

5. **The spike.** It runs 84 specs and prints 84 lines, the same as in `FINDINGS.md`. The exit code is 2 because 21 specs fail, and each failure is a measurement. Stack traces, Bobcat's reports and the schemas' SQL are cut (deviation 1).

```text
$ dotnet test --project spikes/03-bobcat-specs-an-actor
Running tests from C:\Code\CritterCabs\spikes\03-bobcat-specs-an-actor\bin\Debug\net11.0\Spike03.dll (net11.0|x64)
3 | A | 1 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
7 | B, new id, first spec | 1 | cab 2609d8d3 is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, first spec | 2 | cab 2db6c647 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, first spec | 1 | cab ca450f44 is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, first spec | 3 | cab fdb984eb is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, second spec | 1 | cab ca450f44 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab ca450f44's stream within 2.5 s more: 1
6 | B, a minute at a time | 3 | handled in the step 3; CheckedIn in the stream: 3
7 | A, same id, first spec | 2 | cab af105edd is left with 2 event(s), 1 reminder(s), in memory
5 | B, a second short | 2 | handled in the step 0; PickupMissed in the stream: 0
6 | B | 3 | handled in the step 1; CheckedIn in the stream: 1
failed a_cab_checks_in_every_minute(3) (3s 704ms)
7 | B, new id, second spec | 2 | cab 4c64b90e begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 2db6c647's stream within 2.5 s more: 1
7 | B, new id, second spec | 1 | cab fd62a9ba begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 2609d8d3's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 572ms)
failed then_a_cab_accepts_a_ride_and_time_passes (2s 571ms)
5 | B | 2 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
7 | A, same id, second spec | 2 | cab af105edd begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab af105edd's stream within 2.5 s more: 1
7 | B, same id, second spec | 3 | cab fdb984eb begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab fdb984eb's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 563ms)
2 | A, no events | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 92 ms
7 | B, same id after ResetAsync, first spec | 2 | cab 229b711c is left with 2 event(s), 1 reminder(s), in memory
1 | A, mailbox busy for 500 ms | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); 649 ms
7 | B, same id after ResetAsync, first spec | 1 | cab 73265a0d is left with 2 event(s), 1 reminder(s), in memory
5 | B | 3 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
1 | A, no events | 2 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
6 | B, a minute at a time | 1 | handled in the step 3; CheckedIn in the stream: 3
2 | A | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 71 ms
7 | B, same id after ResetAsync, second spec | 2 | cab 229b711c begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 229b711c's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 614ms)
3 | A | 3 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
7 | B, same id after ResetAsync, second spec | 1 | cab 73265a0d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 73265a0d's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 584ms)
1 | A | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 73 ms
1 | A | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 125 ms
1 | A, no events | 3 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
1 | A, no events | 1 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
2 | A, no events | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 183 ms
2 | A, no events | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 259 ms
1 | A | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 285 ms
2 | A | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 311 ms
7 | A, same id, first spec | 3 | cab 80d19d4e is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, first spec | 3 | cab 7539de2b is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id after ResetAsync, first spec | 3 | cab be20b22d is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, first spec | 2 | cab e45560c1 is left with 2 event(s), 1 reminder(s), in memory
2 | A | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 510 ms
7 | B, same id, first spec | 1 | cab 16c84bb3 is left with 2 event(s), 1 reminder(s), in memory
3 | A | 2 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
1 | A, mailbox busy for 500 ms | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); 673 ms
1 | A, mailbox busy for 500 ms | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); 619 ms
5 | B | 1 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
7 | A, same id, second spec | 3 | cab 80d19d4e begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 80d19d4e's stream within 2.5 s more: 1
6 | B | 1 | handled in the step 1; CheckedIn in the stream: 1
failed a_cab_checks_in_every_minute(1) (2s 601ms)
7 | A, same id after ResetAsync, first spec | 1 | cab 4dc53f6d is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 1 | cab 4dc53f6d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 4dc53f6d's stream within 2.5 s more: 1
6 | B, a minute at a time | 2 | handled in the step 3; CheckedIn in the stream: 3
5 | B, a second short | 3 | handled in the step 0; PickupMissed in the stream: 0
6 | B | 2 | handled in the step 1; CheckedIn in the stream: 1
5 | B, a second short | 1 | handled in the step 0; PickupMissed in the stream: 0
failed a_cab_checks_in_every_minute(2) (3s 140ms)
7 | B, same id after ResetAsync, second spec | 3 | cab be20b22d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab be20b22d's stream within 2.5 s more: 1
7 | B, same id, second spec | 2 | cab e45560c1 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab e45560c1's stream within 2.5 s more: 1
7 | B, new id, second spec | 3 | cab 651e5de1 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 7539de2b's stream within 2.5 s more: 1
7 | B, same id, second spec | 1 | cab 16c84bb3 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 16c84bb3's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 656ms)
failed then_a_cab_accepts_a_ride_and_time_passes (2s 733ms)
failed then_a_cab_accepts_a_ride_and_time_passes (2s 591ms)
failed then_a_cab_accepts_a_ride_and_time_passes (2s 779ms)
7 | A, same id after ResetAsync, first spec | 2 | cab 3f5e4846 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 2 | cab 3f5e4846 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 3f5e4846's stream within 2.5 s more: 1
7 | A, same id after ResetAsync, first spec | 3 | cab c68f616a is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 3 | cab c68f616a begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab c68f616a's stream within 2.5 s more: 1
7 | A, new id, first spec | 1 | cab fcfdf453 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 1 | cab 5d7606e0 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab fcfdf453's stream within 2.5 s more: 1
7 | A, new id, first spec | 2 | cab 7da3df48 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 2 | cab 029328d6 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 7da3df48's stream within 2.5 s more: 1
7 | A, new id, first spec | 3 | cab 45ce030d is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 3 | cab b967e43f begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 45ce030d's stream within 2.5 s more: 1
6 | A, the shift given as an event | 2 | after a message to the cab, the registry has: none
5 | A, a second short | 3 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
6 | A, the shift given as an event | 3 | after a message to the cab, the registry has: none
6 | A, the shift given as an event | 1 | after a message to the cab, the registry has: none
6 | A | 3 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
failed a_cab_checks_in_every_minute(3) (2s 577ms)
6 | A | 1 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
failed a_cab_checks_in_every_minute(1) (2s 571ms)
5 | A, a second short | 2 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A, a second short | 1 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A | 3 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
failed a_pickup_is_missed_when_its_deadline_passes(3) (1s 061ms)
5 | A | 2 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
failed a_pickup_is_missed_when_its_deadline_passes(2) (1s 037ms)
5 | A | 1 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
failed a_pickup_is_missed_when_its_deadline_passes(1) (932ms)
6 | A | 2 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
failed a_cab_checks_in_every_minute(2) (2s 577ms)
4 | A, a step of the spike's own | 3 | the spec reads the reminder from IActorRegistry, and passes
4 | A | 3 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(3) (67ms)
4 | A, a step of the spike's own | 1 | the spec reads the reminder from IActorRegistry, and passes
4 | A, a step of the spike's own | 2 | the spec reads the reminder from IActorRegistry, and passes
4 | A | 2 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(2) (59ms)
4 | A | 1 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(1) (61ms)
Test run summary: Failed!
  total: 84
  failed: 21
  succeeded: 63
  skipped: 0
  duration: 57s 452ms
Test run completed with non-success exit code: 2. At least one test failed. See: https://aka.ms/testingplatform/exitcodes
$ echo $?
2
```

6. **Nothing left running.** Fifteen seconds after the last run, the only containers are the two older ones, and no process of the spike is running.

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   6 days ago    Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   11 days ago   Exited (0) 11 days ago             marten-snapshot-repro-pg
$ tasklist | grep -iE "Spike03|reminders"
$ echo $?
1
```

Checks 7, 8 and 9 are for the look-over. The pull request is opened right after this report is committed.

### Deviations

1. **Check 5's output is cut.** In full it is 4,341 lines, since TUnit prints everything a failed spec wrote. The report keeps every measure's line, every failed spec's name and TUnit's summary.
2. **Measurements added.** The recurring reminder a minute at a time in shape B, a recurring reminder on a cab whose shift was given as an event, measure 7 in shape B, a mailbox held by an earlier message, a refusal by a cab with no events, and the reminder read from the registry. They print lines of their own.
3. **A host for each spec, and some specs one at a time.** Bobcat's documentation advises one host for all. On one host most specs lost each other's messages in parallel, so the suite gives each its own, and `-p:SharedHost=true` shows the other layout. The specs that move or read Bobcat's clock carry `[NotInParallel]`, also in measure 8's 20 runs with TUnit's default parallelism.
4. **A hook that works around a bug.** Without the `[After(Test)]` hook described under Context, TUnit would report all 84 specs as passed.
5. **One more clock in the repro.** To show the cause of the first drafted issue, `repro/reminders.cs` also starts a host whose `TimeProvider` is the clock that `WhenTimePasses` moves. That is a possible shape C. It is in no measure, and the Finding does not rest on it.
6. **Measure 9 is not a printed line.** What Bobcat renders is described and pasted in `FINDINGS.md`.

### Spent against projected

- **Wall-clock:** About an hour from the plan commit to this report, against 60 to 90 minutes.
- **Compute:** About 40 runs of the specs, 25 of them for measure 8, against forty to sixty. The repro ran 6 times.
- **Erik's attention:** None so far, as projected.
- **Context and tokens:** One session, as projected. Tokens were not measured.
- **The record:** As projected, plus one repro file.
- **Scope:** As projected, plus the measurements under Deviations.
- **Account usage:** One session and no subagents, as projected. Plan usage was not measured.
