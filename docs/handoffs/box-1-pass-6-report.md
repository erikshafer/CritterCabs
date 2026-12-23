# Report: box 1 · pass 6

## Plan

1. Move the pins by placing Appendix A, and check each pin on NuGet.
2. Add the two switches to spike 3's project, `ResetFirst` and `ClockInParallel`, check that without them the project runs as before, and commit them before measuring.
3. Review the switches and the layouts with the two JasperFx AI skills the handoff names, and log what they find.
4. Run the seven layouts for their 23 runs, and the repro once. Keep every run's output outside the repo, and compare its lines and its failed specs with those of layout 1's last run by script, not by eye.
5. Read every line that differs, and look for a spec that passes beside a line that shows another spec's reminder.
6. Place Appendices B and C, if no measurement makes a sentence in them untrue, and update `FINDINGS.md`.
7. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** About an hour and a half. The 23 runs take about 25 minutes of it by the trial's times, and Erik's PC is faster than the trial's container.
- **Compute:** 23 measured runs of the specs and one of the repro, on Erik's PC, each with its own `postgres:19.0` container. A few more to try the switches.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One session.
- **The record:** This report, a few lines in spike 3's project, a paragraph and some corrections in its findings note, and the three appendices.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The plan and projected spend were committed first, as `649d8c0`.
- The pins moved in `af7db00`, by placing Appendix A.
- The two switches are in spike 3's project since `0c80454`, before any measured run. Each is a constant that the project file defines, as `SharedHost` is. `ResetFirst` adds a `[Before(Test)]` hook that calls `ResetAsync()` and leaves measure 7's specs alone. `ClockInParallel` compiles `[NotInParallel]` out of the time specs on Bobcat's clock and the two reminder specs of `Shift`.
- The 23 runs and the repro were made in the order of the handoff's table, one after another. A script outside the repo compared their lines and failed specs.
- Appendices B and C were placed after the measuring. No measurement makes a sentence in them untrue.
- `FINDINGS.md` has the changes the handoff lists. The paragraph "On WolverineFx 7.4.1" answers the question.

## Role

The appendices are placed as text. The trial's answer was looked at for where it does not hold, and layout 5 is that place: it passes the same specs as layout 1, and its lines show another spec's clock in every run. The findings note says what each layout costs, and rules nothing.

## Context

- **Where this pass differs from the trial.** Layouts 1 and 2 agree with it, and so do both filtered ones. Layout 3 passed 58 and failed 26, where the trial had 56 and 28. Layout 4 passed 39 and failed 45, where it had 46 and 38. Both depend on what runs at the same time, or before, and the answer they give is the same.
- **Layout 5 is worse than the trial showed.** Beside the late fourth check-in, a reminder due in 15 minutes fired after only 14 minutes and 59 seconds of its spec's own time, in all three runs. The specs still pass, because both come after the step.
- **Runs of one layout that disagree:** layout 5, whose runs have 3, 6 and 3 lines that differ, and layout 4, where the same 45 specs fail in each run and one or two lines of measure 5 in shape B vary. The runs of layouts 1 and 2 and the filtered ones agree.
- **On Bobcat's clock, "nothing happens" needs no wait.** The spike's 2.5 seconds there are its own, spent after the steps to fill its lines.
- Layout 1's last run differs from the lines in `FINDINGS.md` in 18 lines, all in measures 5, 6 and 7. Nine specs that failed on 7.3.0 pass, and six that passed fail, as in the trial.
- Other programs were in use on Erik's PC during the runs, among them another project's command-line runs. The times within a layout still agree to within 6 seconds.
- NuGet had no version that the handoff does not name.
- No new finding in a JasperFx product. The missing step for a reminder, and what the guide says about TUnit and parallel specs, stay as `FINDINGS.md` had them.
- What the two skills found, as claims about the switches and the layouts:
  - Both advise one host with a reset at the start of each spec, one spec at a time. That is layout 2, and on 7.4.1 it holds for an actor.
  - Both say that new ids make a reset unnecessary, or rarely necessary. Layout 3 shows that this is not so for an actor with a reminder.
  - `critterstack-sdd-bobcat-authoring` says that `WolverineSpec`s can run in parallel. On one host they cannot, as layout 4 shows. `wolverine-testing-test-parallelization` names that as a mistake.
  - `critterstack-sdd-bobcat-authoring` says that the adapter fails a test with gathered wrongs, which Bobcat.TUnit 1.5.2 does not.
  - Neither mentions Bobcat's clock or actors, so neither warns of layout 5.

## Constraints

- Only the named paths changed. No pin but Appendix A's moved, nothing was merged, no issue was opened, and the repro, the glossary and the rulings are as they were.
- The runs removed their own containers. Two older containers on Erik's PC use the same image, and were left alone.

| Time (UTC, 2026-12-23) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:11 | `critterstack-sdd-bobcat-authoring` | The two switches and the layouts | Nothing | Its advice is layout 2. Three of its claims do not hold here, above |
| 02:11 | `wolverine-testing-test-parallelization` | The two switches and the layouts | Nothing | The reset belongs at the start of a spec, as the switch has it, and two tracked sessions on one host are a mistake. Its preferred way, new ids and no cleanup, does not hold for reminders |

## Summary

CritterCabs is on WolverineFx 7.4.1 and Marten 10.6.0, and both of spike 3's workarounds can go. The price is the same for each: the specs it concerns run one at a time.

- **The host's own clock can go.** A reminder is now handled inside `WhenTimePasses` on a host that calls `ShareClock()`, and one step gives every check-in that comes due. The 12 time specs take 29 seconds on Bobcat's clock, one at a time, and 14 on the host's own, in parallel. About 15 of the 29 are the spike's own waiting.
- **A host for each spec can go,** if the specs that share a host run one at a time with `ResetAsync()` before each. Five runs of five gave the same result as a host for each spec, in about 102 seconds and not 61. Without the reset 8 more specs fail, and in parallel 27 more.
- **Bobcat's clock in parallel is not safe, though it looks as good.** All three runs passed the same specs as before, in about half the time, and in each of them reminders fired on another spec's clock just after a step had ended.

In the project as it is, 66 specs pass and 18 fail, where it was 63 and 21 on 7.3.0. The repro shows both Wolverine issues fixed. Which layout CritterCabs uses is left open for the first slice's handoff. The state page and the README are up to date with spikes 3 and 4.

### Verified

`BASE` is `032d011dcab4b43157ff2e402e47b216ad065b68`. Every `dotnet` command ran with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1`, and with what deviations 1 and 2 name.

1. **Paths.**

```text
$ git diff --name-only 032d011dcab4b43157ff2e402e47b216ad065b68...HEAD
Directory.Packages.props
README.md
docs/handoffs/box-1-pass-6-report.md
docs/state.md
spikes/03-bobcat-specs-an-actor/CabSpec.cs
spikes/03-bobcat-specs-an-actor/FINDINGS.md
spikes/03-bobcat-specs-an-actor/Spike03.csproj
spikes/03-bobcat-specs-an-actor/TimePasses.cs
spikes/03-bobcat-specs-an-actor/WithoutTime.cs
```

2. **The placed files.** Each is its appendix.

```text
$ sha256sum Directory.Packages.props docs/state.md README.md
6ae153cbb45c397fda4b9a9b83d233968e9bb73256cd5b6924bbd482cb26489e *Directory.Packages.props
ce3c6bf503998c92776284f76af7a34d0a3a0991134a761d7e7baf3535faa27e *docs/state.md
3d395608d8a559ea826a8a8dfaa92e1876ec7730ea3f04b78fc9ab624171b1d7 *README.md
```

3. **NuGet.** Every pin is there and listed. Read on 2026-12-22 (US Central) from the two endpoints that the handoff names, by a script outside the repo.

```text
package | pin | listed | highest stable version listed
CritterWatch | 2.1.0 | true | 2.1.0
Wolverine.CritterWatch | 2.1.0 | true | 2.1.0
WolverineFx | 7.4.1 | true | 7.4.1
WolverineFx.Actors | 7.4.1 | true | 7.4.1
WolverineFx.Grpc | 7.4.1 | true | 7.4.1
WolverineFx.Bobcat | 7.4.1 | true | 7.4.1
WolverineFx.Marten | 7.4.1 | true | 7.4.1
WolverineFx.RuntimeCompilation | 7.4.1 | true | 7.4.1
Marten | 10.6.0 | true | 10.6.0
Bobcat | 1.5.2 | true | 1.5.2
Bobcat.TUnit | 1.5.2 | true | 1.5.2
Alba | 9.0.1 | true | 9.0.1
TUnit | 1.95.9 | true | 1.95.10
Testcontainers.PostgreSql | 4.17.0 | true | 4.17.0
```

4. **Builds.** All five exit 0, and the solution holds no project.

```text
$ dotnet build CritterCabs.slnx
  Determining projects to restore...
C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]

Build succeeded.

C:\Program Files\dotnet\sdk\11.0.101\NuGet.targets(200,5): warning : Unable to find a project to restore! [C:\Code\CritterCabs\CritterCabs.slnx]
    1 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.11
$ echo $?
0
$ cat CritterCabs.slnx
<Solution>
</Solution>
$ dotnet build spikes/01-grpc-into-an-actor
  Determining projects to restore...
  Restored C:\Code\CritterCabs\spikes\01-grpc-into-an-actor\Spike01.csproj (in 297 ms).
  Spike01 -> C:\Code\CritterCabs\spikes\01-grpc-into-an-actor\bin\Debug\net11.0\Spike01.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.17
$ echo $?
0
$ dotnet build spikes/02-actor-calls-a-service
  Determining projects to restore...
  Restored C:\Code\CritterCabs\spikes\02-actor-calls-a-service\Spike02.csproj (in 294 ms).
  Spike02 -> C:\Code\CritterCabs\spikes\02-actor-calls-a-service\bin\Debug\net11.0\Spike02.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.20
$ echo $?
0
$ dotnet build spikes/03-bobcat-specs-an-actor
  Determining projects to restore...
  All projects are up-to-date for restore.
  Spike03 -> C:\Code\CritterCabs\spikes\03-bobcat-specs-an-actor\bin\Debug\net11.0\Spike03.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:00.76
$ echo $?
0
$ dotnet build spikes/04-two-hosts-by-grpc/Specs
  Determining projects to restore...
  Restored C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Other\Other.csproj (in 316 ms).
  Restored C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Caller\Caller.csproj (in 316 ms).
  Restored C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Contracts\Contracts.csproj (in 316 ms).
  Restored C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Specs\Specs.csproj (in 316 ms).
  Contracts -> C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Contracts\bin\Debug\net11.0\Contracts.dll
  Other -> C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Other\bin\Debug\net11.0\Other.dll
  Caller -> C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Caller\bin\Debug\net11.0\Caller.dll
  Specs -> C:\Code\CritterCabs\spikes\04-two-hosts-by-grpc\Specs\bin\Debug\net11.0\Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.30
$ echo $?
0
```

5. **The spike.** The last run of layout 1 prints 84 lines. The exit code is 2 because 18 specs fail, and each failure is a measurement. Stack traces, Bobcat's reports and the schemas' SQL are cut. Under each failed spec is the feature it belongs to, from Bobcat's report.

```text
$ dotnet test --project spikes/03-bobcat-specs-an-actor
Running tests from C:\Code\CritterCabs\spikes\03-bobcat-specs-an-actor\bin\Debug\net11.0\Spike03.dll (net11.0|x64)
1 | A | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 1197 ms
2 | A | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 188 ms
7 | B, same id after ResetAsync, first spec | 3 | cab 737b6c37 is left with 2 event(s), 1 reminder(s), in memory
5 | B | 3 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
5 | B | 2 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
1 | A, no events | 2 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
2 | A | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 91 ms
1 | A, mailbox busy for 500 ms | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); 691 ms
1 | A, no events | 1 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
7 | B, same id after ResetAsync, first spec | 2 | cab 139e3903 is left with 2 event(s), 1 reminder(s), in memory
5 | B, a second short | 3 | handled in the step 0; PickupMissed in the stream: 0
7 | B, same id after ResetAsync, first spec | 1 | cab 80afcbc1 is left with 2 event(s), 1 reminder(s), in memory
3 | A | 1 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
7 | B, same id after ResetAsync, second spec | 3 | cab 737b6c37 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 737b6c37's stream within 2.5 s more: 0
7 | B, same id, first spec | 2 | cab 5ff8ffe1 is left with 2 event(s), 1 reminder(s), in memory
2 | A | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 71 ms
7 | A, same id, first spec | 1 | cab d52ae762 is left with 2 event(s), 1 reminder(s), in memory
6 | B, a minute at a time | 3 | handled in the step 3; CheckedIn in the stream: 3
7 | A, same id, second spec | 1 | cab d52ae762 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab d52ae762's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (137ms)
    Feature: Same cab id, shared clock, 1
7 | B, same id, second spec | 2 | cab 5ff8ffe1 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 5ff8ffe1's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 584ms)
    Feature: Same cab id, host's clock, 2
7 | B, same id, first spec | 3 | cab 82eb8d06 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, first spec | 2 | cab 731e6f2d is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, second spec | 2 | cab 731e6f2d begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 731e6f2d's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (105ms)
    Feature: Same cab id, shared clock, 2
3 | A | 2 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
7 | A, same id, first spec | 3 | cab bf159bf1 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, second spec | 3 | cab bf159bf1 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab bf159bf1's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (113ms)
    Feature: Same cab id, shared clock, 3
6 | B, a minute at a time | 1 | handled in the step 3; CheckedIn in the stream: 3
7 | B, same id after ResetAsync, second spec | 2 | cab 139e3903 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 139e3903's stream within 2.5 s more: 0
7 | B, same id after ResetAsync, second spec | 1 | cab 80afcbc1 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 80afcbc1's stream within 2.5 s more: 0
7 | A, same id after ResetAsync, first spec | 1 | cab cae01383 is left with 2 event(s), 1 reminder(s), in memory
1 | A | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 107 ms
1 | A | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 124 ms
2 | A, no events | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 238 ms
2 | A, no events | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 292 ms
7 | B, new id, first spec | 2 | cab 73a80dd7 is left with 2 event(s), 1 reminder(s), in memory
2 | A, no events | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 406 ms
7 | B, same id, first spec | 1 | cab 20bc4a31 is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, second spec | 3 | cab 82eb8d06 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 82eb8d06's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 563ms)
    Feature: Same cab id, host's clock, 3
1 | A, no events | 3 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
7 | B, new id, first spec | 1 | cab c91b4a8f is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, first spec | 3 | cab 6a24efdb is left with 2 event(s), 1 reminder(s), in memory
1 | A, mailbox busy for 500 ms | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); 597 ms
1 | A, mailbox busy for 500 ms | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); 601 ms
3 | A | 3 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
5 | B | 1 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
6 | B, a minute at a time | 2 | handled in the step 3; CheckedIn in the stream: 3
5 | B, a second short | 1 | handled in the step 0; PickupMissed in the stream: 0
5 | B, a second short | 2 | handled in the step 0; PickupMissed in the stream: 0
6 | B | 3 | handled in the step 1; CheckedIn in the stream: 1
6 | B | 1 | handled in the step 1; CheckedIn in the stream: 1
6 | B | 2 | handled in the step 1; CheckedIn in the stream: 1
7 | B, same id, second spec | 1 | cab 20bc4a31 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 20bc4a31's stream within 2.5 s more: 1
7 | B, new id, second spec | 1 | cab b85a3ba9 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab c91b4a8f's stream within 2.5 s more: 1
7 | B, new id, second spec | 2 | cab c1915d70 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 73a80dd7's stream within 2.5 s more: 1
failed a_cab_checks_in_every_minute(3) (3s 103ms)
    Feature: Time passes, on the host's own clock
failed a_cab_checks_in_every_minute(2) (3s 107ms)
    Feature: Time passes, on the host's own clock
failed a_cab_checks_in_every_minute(1) (3s 194ms)
    Feature: Time passes, on the host's own clock
7 | B, new id, second spec | 3 | cab c2316c53 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 6a24efdb's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 662ms)
    Feature: Same cab id, host's clock, 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 791ms)
    Feature: New cab id, host's clock, 2
failed then_a_cab_accepts_a_ride_and_time_passes (2s 562ms)
    Feature: New cab id, host's clock, 1
failed then_a_cab_accepts_a_ride_and_time_passes (2s 576ms)
    Feature: New cab id, host's clock, 3
7 | A, same id after ResetAsync, second spec | 1 | cab cae01383 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab cae01383's stream within 2.5 s more: 0
7 | A, same id after ResetAsync, first spec | 2 | cab c1d8f7b8 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 2 | cab c1d8f7b8 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab c1d8f7b8's stream within 2.5 s more: 0
7 | A, same id after ResetAsync, first spec | 3 | cab 0a64d45e is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 3 | cab 0a64d45e begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 0a64d45e's stream within 2.5 s more: 0
7 | A, new id, first spec | 1 | cab d0f662f0 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 1 | cab 78959a10 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab d0f662f0's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (84ms)
    Feature: New cab id, shared clock, 1
7 | A, new id, first spec | 2 | cab 61dae72e is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 2 | cab a860384b begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 61dae72e's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (95ms)
    Feature: New cab id, shared clock, 2
7 | A, new id, first spec | 3 | cab d4205535 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 3 | cab 502fac32 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab d4205535's stream within 2.5 s more: 1
failed then_a_cab_accepts_a_ride_and_time_passes (96ms)
    Feature: New cab id, shared clock, 3
6 | A, the shift given as an event | 2 | after a message to the cab, the registry has: none
5 | A, a second short | 3 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
6 | A, the shift given as an event | 3 | after a message to the cab, the registry has: none
6 | A, the shift given as an event | 1 | after a message to the cab, the registry has: none
6 | A | 3 | handled in the step 3; CheckedIn in the stream: 3 when the step ended, 3 after 2.5 s more
6 | A | 1 | handled in the step 3; CheckedIn in the stream: 3 when the step ended, 3 after 2.5 s more
5 | A, a second short | 2 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A, a second short | 1 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A | 3 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream: 1 when the step ended, 1 within 2.5 s more
5 | A | 2 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream: 1 when the step ended, 1 within 2.5 s more
5 | A | 1 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream: 1 when the step ended, 1 within 2.5 s more
6 | A | 2 | handled in the step 3; CheckedIn in the stream: 3 when the step ended, 3 after 2.5 s more
4 | A, a step of the spike's own | 3 | the spec reads the reminder from IActorRegistry, and passes
4 | A | 3 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(3) (88ms)
    Feature: A cab's shift
4 | A, a step of the spike's own | 1 | the spec reads the reminder from IActorRegistry, and passes
4 | A, a step of the spike's own | 2 | the spec reads the reminder from IActorRegistry, and passes
4 | A | 2 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(2) (74ms)
    Feature: A cab's shift
4 | A | 1 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
failed a_pickup_has_a_deadline(1) (72ms)
    Feature: A cab's shift
...
Test run summary: Failed!
  total: 84
  failed: 18
  succeeded: 66
  skipped: 0
  duration: 58s 761ms
Test run completed with non-success exit code: 2. At least one test failed. See: https://aka.ms/testingplatform/exitcodes
$ echo $?
2
```

The other 22 runs, each with TUnit's summary on one line. The lines that differ from the run above are given once, with a count, and without times and with the cabs' ids as `X1` and `X2`. A filtered run is compared on its own 12 lines.

```text
$ dotnet test --project spikes/03-bobcat-specs-an-actor
run 1: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 02s 451ms; exit code 2; 84 lines, 0 differ
run 2: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 02s 367ms; exit code 2; 84 lines, 0 differ
run 3: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 01s 275ms; exit code 2; 84 lines, 0 differ
run 4: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 01s 442ms; exit code 2; 84 lines, 0 differ

$ dotnet test --project spikes/03-bobcat-specs-an-actor -p:SharedHost=true -p:ResetFirst=true -- --maximum-parallel-tests 1
run 1: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 42s 940ms; exit code 2; 84 lines, 0 differ
run 2: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 43s 239ms; exit code 2; 84 lines, 0 differ
run 3: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 42s 287ms; exit code 2; 84 lines, 0 differ
run 4: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 41s 796ms; exit code 2; 84 lines, 0 differ
run 5: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 1m 41s 920ms; exit code 2; 84 lines, 0 differ

$ dotnet test --project spikes/03-bobcat-specs-an-actor -p:SharedHost=true -- --maximum-parallel-tests 1
run 1: total: 84, failed: 26, succeeded: 58, skipped: 0, duration: 1m 41s 747ms; exit code 2; 84 lines, 10 differ
  2 x  5 | B, a second short | handled in the step 0 (and 1 for other cabs); PickupMissed in the stream: 0
  1 x  6 | B, a minute at a time | handled in the step 3 (and 11 for other cabs); CheckedIn in the stream: 3
  1 x  6 | B, a minute at a time | handled in the step 3 (and 6 for other cabs); CheckedIn in the stream: 3
  1 x  6 | B, a minute at a time | handled in the step 3 (and 8 for other cabs); CheckedIn in the stream: 3
  1 x  6 | B | handled in the step 1 (and 5 for other cabs); CheckedIn in the stream: 1
  1 x  6 | B | handled in the step 1 (and 1 for other cabs); CheckedIn in the stream: 1
  2 x  5 | A, a second short | handled in the step 0 (and 1 for other cabs); PickupMissed in the stream within 2.5 s more: 0
  1 x  5 | A | handled in the step 1 (and 1 for other cabs); ThenHandled passes; ThenEvents fails; PickupMissed in the stream: 1 when the step ended, 1 within 2.5 s more
  also fails: Time passes, on Bobcat's shared clock / a_pickup_is_missed_when_its_deadline_passes: 1
  also fails: Time passes, on Bobcat's shared clock / a_pickup_is_not_missed_a_second_before_its_deadline: 2
  also fails: Time passes, on the host's own clock / a_cab_checks_in_minute_by_minute: 3
  also fails: Time passes, on the host's own clock / a_pickup_is_not_missed_a_second_before_its_deadline: 2

$ dotnet test --project spikes/03-bobcat-specs-an-actor -p:SharedHost=true
run 1: total: 84, failed: 45, succeeded: 39, skipped: 0, duration: 37s 965ms; exit code 2; 84 lines, 30 differ
run 2: total: 84, failed: 45, succeeded: 39, skipped: 0, duration: 41s 509ms; exit code 2; 84 lines, 30 differ
run 3: total: 84, failed: 45, succeeded: 39, skipped: 0, duration: 37s 892ms; exit code 2; 84 lines, 30 differ
  9 x  1 | A | the act appended none; ThenEvents fails; ran on nothing; N ms   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  2 | A | the act saw no error; ThenRefusedWith fails; ThenNoEvents passes; tried 0 time(s); ThenDeadLettered fails; rows in wolverine_dead_letters 0; N ms   [3 in run 1, 3 in run 2, 3 in run 3]
  6 x  5 | B | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream when the step ended: 0   [2 in run 1, 2 in run 2, 2 in run 3]
  1 x  5 | B | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream when the step ended: 1   [1 in run 1]
  9 x  1 | A, no events | the act appended none; ThenEvents fails   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  1 | A, mailbox busy for 500 ms | the act appended none; N ms   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  3 | A | the act appended none and sent none; ThenEvents fails; ThenMessageSent fails; ThenHandled fails   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  6 | B, a minute at a time | handled in the step 0; CheckedIn in the stream: 1   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  2 | A, no events | the act saw no error; ThenRefusedWith fails; ThenNoEvents passes; tried 0 time(s); ThenDeadLettered fails; rows in wolverine_dead_letters 0; N ms   [3 in run 1, 3 in run 2, 3 in run 3]
  9 x  6 | B | handled in the step 0; CheckedIn in the stream: 0   [3 in run 1, 3 in run 2, 3 in run 3]
  6 x  5 | A, a second short | handled in the step 0 (and 1 for other cabs); PickupMissed in the stream within 2.5 s more: 0   [2 in run 1, 2 in run 2, 2 in run 3]
  3 x  5 | A | handled in the step 1 (and 1 for other cabs); ThenHandled passes; ThenEvents fails; PickupMissed in the stream: 1 when the step ended, 1 within 2.5 s more   [1 in run 1, 1 in run 2, 1 in run 3]
  1 x  5 | B | handled in the step 1 (and 2 for other cabs); ThenHandled passes; ThenEvents fails; PickupMissed in the stream when the step ended: 1   [1 in run 2]
  1 x  5 | B | handled in the step 0 (and 1 for other cabs); ThenHandled passes; ThenEvents fails; PickupMissed in the stream when the step ended: 0   [1 in run 3]
  also fails: A cab's shift / a_boarding_is_told_to_dispatch: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: A cab's shift / a_busy_cab_accepts_a_ride_once_it_is_free: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: A cab's shift / a_cab_off_shift_refuses_a_ride: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: A cab's shift / a_cab_on_shift_accepts_a_ride: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: A cab's shift / a_cab_starts_its_shift: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: A cab's shift / a_cab_with_no_events_refuses_a_ride: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: Time passes, on Bobcat's shared clock / a_pickup_is_missed_when_its_deadline_passes: 1 in run 1, 1 in run 2, 1 in run 3
  also fails: Time passes, on Bobcat's shared clock / a_pickup_is_not_missed_a_second_before_its_deadline: 2 in run 1, 2 in run 2, 2 in run 3
  also fails: Time passes, on the host's own clock / a_cab_checks_in_minute_by_minute: 3 in run 1, 3 in run 2, 3 in run 3
  also fails: Time passes, on the host's own clock / a_pickup_is_missed_when_its_deadline_passes: 3 in run 1, 3 in run 2, 3 in run 3

$ dotnet test --project spikes/03-bobcat-specs-an-actor -p:ClockInParallel=true
run 1: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 33s 337ms; exit code 2; 84 lines, 3 differ
run 2: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 28s 256ms; exit code 2; 84 lines, 6 differ
run 3: total: 84, failed: 18, succeeded: 66, skipped: 0, duration: 33s 603ms; exit code 2; 84 lines, 3 differ
  7 x  6 | A | handled in the step 3; CheckedIn in the stream: 3 when the step ended, 4 after 2.5 s more   [2 in run 1, 3 in run 2, 2 in run 3]
  5 x  5 | A, a second short | handled in the step 0; PickupMissed in the stream within 2.5 s more: 1   [1 in run 1, 3 in run 2, 1 in run 3]

$ dotnet test --project spikes/03-bobcat-specs-an-actor -- --treenode-filter "/*/*/SharedClock/*"
run 1: total: 12, failed: 0, succeeded: 12, skipped: 0, duration: 29s 285ms; exit code 0; 12 lines, 0 differ
run 2: total: 12, failed: 0, succeeded: 12, skipped: 0, duration: 29s 350ms; exit code 0; 12 lines, 0 differ
run 3: total: 12, failed: 0, succeeded: 12, skipped: 0, duration: 29s 121ms; exit code 0; 12 lines, 0 differ

$ dotnet test --project spikes/03-bobcat-specs-an-actor -- --treenode-filter "/*/*/OwnClock/*"
run 1: total: 12, failed: 3, succeeded: 9, skipped: 0, duration: 13s 746ms; exit code 2; 12 lines, 0 differ
run 2: total: 12, failed: 3, succeeded: 9, skipped: 0, duration: 14s 004ms; exit code 2; 12 lines, 0 differ
run 3: total: 12, failed: 3, succeeded: 9, skipped: 0, duration: 14s 043ms; exit code 2; 12 lines, 0 differ
```

6. **The repro.** It prints the three lines, and `diff` finds no difference. `expected.txt` holds the handoff's three lines (deviation 3).

```text
$ dotnet run --file reminders.cs > repro.txt
$ echo $?
0
$ grep -E '^(1\. |2\. |   The clock itself)' repro.txt
1. ShareClock: the reminder was handled inside WhenTimePasses: True
   The clock itself: the reminder was handled inside WhenTimePasses: True
2. After ResetAsync the registry has 0 reminders, and 0 was handled when it came due
$ grep -E '^(1\. |2\. |   The clock itself)' repro.txt | diff --strip-trailing-cr expected.txt -
$ echo $?
0
```

7. **Containers and processes.** The two containers are older ones of Erik's, and were there before the first run. The second command looks for every process that has a spike's folder or program in its command line, and the third for .NET's build servers. No build of this pass started one (deviation 2).

```text
$ docker ps --all --filter ancestor=postgres:19.0
CONTAINER ID   IMAGE           COMMAND                  CREATED       STATUS                   PORTS     NAMES
3439eac120a3   postgres:19.0   "docker-entrypoint.s…"   7 days ago    Created                            bobcat-readmodel-wait-repro-pg
6dcfcb40d76e   postgres:19.0   "docker-entrypoint.s…"   11 days ago   Exited (0) 11 days ago             marten-snapshot-repro-pg
$ @(Get-CimInstance Win32_Process | Where-Object { $_.ProcessId -ne $PID -and $_.CommandLine -match '0[1-4]-(grpc|actor|bobcat|two)|Spike0\d\.(dll|exe)|reminders' }).Count
0
$ @(Get-CimInstance Win32_Process | Where-Object { $_.Name -match 'MSBuild|VBCSCompiler' -or $_.CommandLine -match '/nodemode' }).Count
0
```

### Deviations

1. Git Bash ran the measured commands with `MSYS_NO_PATHCONV=1`, so that the filters that start with `/` reach `dotnet` as written. The coordinator had warned that Git Bash may turn them into Windows paths.
2. Every `dotnet` command also ran with `MSBUILDDISABLENODEREUSE=1` and `UseSharedCompilation=false`, so no build started a build server or used one of the other project's that were running on the PC. So check 7 had none to stop.
3. The repro prints its three lines among 700 others, the container's log and the schemas' SQL. Check 6 compares the three lines, picked out with `grep`, and not the whole output.
4. Five runs beyond the handoff's 23: four to try the switches before they were committed, and one of the time specs on Bobcat's clock that rendered them, for how long their steps take. `FINDINGS.md` uses the last for one sentence, and says so.

### Spent against projected

- **Wall-clock:** About 45 minutes, 22 of them for the 23 runs. Projected: an hour and a half.
- **Compute:** 28 runs of the specs, 23 of them measured, and one of the repro. As projected.
- **Erik's attention:** One question on how it was going. Projected: none until the pull request.
- **Context and tokens:** One session. As projected.
- **The record:** This report, about 20 lines in spike 3's project, its findings note and the three appendices. As projected.
- **Scope:** What the handoff names, and nothing else. As projected.
- **Account usage:** One session, no subagents. As projected.
