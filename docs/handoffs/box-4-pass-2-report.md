# Box 4 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the three files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its 14 files with its command, check all 17 hashes, and commit the 14.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on Wolverine's actors, its event-sourced sagas, its HTTP endpoints, its gRPC support and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 4 to 12 minutes. Box 4's pass 1, the last like pass, took about 5 minutes from the plan's commit to its report. This one places one file more and patches four fewer, and has 16 more tests in the suite.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 2 new files, `CancelReasons.cs` and this report, and 19 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 21 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `e2d027b`.
- The three files were placed with the handoff's command in Git Bash and committed as `c83344b`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All 17 hashes matched, and its 14 files were committed as `681a550`.
- The three docs files were edited, with 2026-12-27 as the day, and committed as `be7d286`. Every line to be replaced was there word for word, once.
- Checks 1 to 9 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC as written. The suite took 63 seconds there, against 53 alone on Linux.

Nothing in the handoff turned out not to be true. The trials with both services as programs of their own, the kills, the 34 faults, the second import of the board files and the six runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

### What the review found

- **No fault in the placed code.** This comes from reading `CancelRide.cs`, `Ride.cs`, `CancelReasons.cs`, `FreeCab.cs` and the changed spec files, with `AssignRide.cs`, `RequestRide.cs`, `RideStatus.cs`, `ReleaseCab.cs`, `Cab.cs` and Dispatch's `Program.cs` beside them. No trial was made.
- **What the endpoint writes, the ride's next message sees.** [Wolverine's docs on event-sourced sagas](https://github.com/JasperFx/wolverine/blob/V7.3.0/docs/guide/durability/event-sourced-sagas.md) say that the saga's snapshot is written in the same transaction as its events. So a late yes finds the ride cancelled. That is from the docs of 7.3.0, the newest that were looked up, and the pin is 7.4.2.
- **The new docs lines agree with the handoff's numbers and with the charter's exit.** The slices' specs in `docs/state.md` add up to 64 and 187.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft.

## Constraints

- Only the 21 paths of check 1 were touched. No pin moved, and the other slices, the other spec files, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Nothing had to be stopped. After the tests, the containers and volumes were the same as before the pass. So were the networks, except that Docker's own default one, `bridge`, had a new id. Pass 1 saw the same. The pass gave Docker no command that does that, and why it was made anew was not looked into.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 11:13:10 | `handoff-lint` | This handoff at `d61776c`, and the 17 files at `be7d286` | Nothing | No findings, exit 0 |
| 11:13:41 | `wolverine-http-sagas` | `CancelRide.cs`, `Ride.cs` | Nothing | Kept privately |
| 11:14:03 | `wolverine-handlers-sagas` | `Ride.cs`, `CancelRide.cs` | Nothing | Kept privately |
| 11:14:03 | `wolverine-http-fundamentals` | `CancelRide.cs`, `EveryEndpoint.cs` | Nothing | Kept privately |
| 11:14:03 | `wolverine-http-marten-integration` | `CancelRide.cs` | Nothing | Kept privately |
| 11:14:03 | `critterstack-troubleshooting-concurrency` | `CancelRide.cs`, `TwiceOrAtOnce.cs`, Dispatch's `Program.cs` | Nothing | Kept privately |
| 11:14:03 | `wolverine-messaging-resiliency-policies` | `CancelRide.cs`, Dispatch's `Program.cs` | Nothing | Kept privately |
| 11:14:03 | `critterstack-sdd-bobcat-authoring` | `CancelRideSpecs.cs`, `DispatchSpec.cs`, the other changed spec files | Nothing | Kept privately |
| 11:14:03 | `wolverine-handlers-actors` | `Cab.cs`, `FreeCab.cs` | Nothing | Kept privately |
| 11:14:03 | `wolverine-integrations-grpc` | `fleet.proto`, `AssignRide.cs`, `ReleaseCab.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. The last eight were read by two commands sent together, and share the time of the first. These come close and were not used: `wolverine-http-hybrid-handlers`, `wolverine-troubleshooting-http`, `marten-aggregate-handler-workflow`, `marten-projections-single-stream`, `wolverine-messaging-logical-deduplication`, `wolverine-messaging-handler-idempotency`, `wolverine-handlers-fundamentals`, `wolverine-handlers-declarative-persistence`, `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs`, `critterstack-sdd-event-model-import`, `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten` and `wolverine-testing-with-tunit`.

## Summary

**A ride can now be cancelled until the pick-up, on Erik's PC as in the cloud, and its cab is free again.** All 17 hashes match, the build has no warnings, and all 369 tests pass, with none skipped. The handoff worked on Windows as written, and nothing stopped the pass. No spec of either chapter is pending, so box 4's good state 2 is met, and with it v1's exit.

The review of the placed code found no fault. The trials with the services killed were not repeated here.

### Verified

`BASE` is `d61776c79a8e876ac06e9adff20c763a035d1503`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `be7d286`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 21 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-4-pass-2-report.md
docs/state.md
src/CritterCabs.Contracts/CancelReasons.cs
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

2. **The hashes.** All 17 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 17 files>
60be99c40b668a597f238d9123b049081de7ca9dc86adb691d021fdb789f4049 *src/CritterCabs.Contracts/CancelReasons.cs
970116c9470dd4491c71919004f1bfdb10518a0a49142493ec2edefa1c6c8a0f *src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
d730fcb249345fb8978b105bd4dbd36d9c1873c6ebd550c0fa5ef026b8e38af1 *tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
0de0898eb0f084f530e3d585d2138759a75027006bc900fbe7a0b7f7184a287f *src/CritterCabs.Contracts/Protos/fleet.proto
f70cd020ff783d612b7b4e8d1b8e517497ddc2d275c7b5a33863f0622268b6ab *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
95d30c1ac826cd3ea4009cd9403423ca977ed59158269b8e9fd04f6a089b05e4 *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
31762f9642f44486440de70ecaa6fb5a6f4c8c1369c10da2e7b70e1ea0f5d68f *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
760d361fefcc7f2a54b8f6b9efaf2ec63cbebe9f5598cdf2a937b51f22156cb0 *src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
500d91896c92b121c9c714278fd8d565a475db45400cd8e78cd360d0692c8c61 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
ff96b68e6d26bf5f99655b85b614a24a2bb1de7be6ce916e5331a7355aa0fb4e *tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
4c007607beb9318a796134d6311b86ba0ecdba2efbdde226e236290fba3962c5 *tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
26153ef59919c0d2212ea6ad025a48458cdcd736c9f14d5d8547c427ecc5a5a1 *tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
23c727c77b7f43003ddedf1cea73deb13953e637d678028f1ec83950d7068914 *tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
0379be603966b2f661efad0a7b085f84bfc88a9124122a4de623a2342c925593 *tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
b96649064a839f856b6bb22867aefe583cb6797099dae03b52d495aace27fdb4 *tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
1083cef8dfbabb9fe1a156435f0565c93e0a58bd3117662873e622786b0b315e *tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
335dd724c503051dfdbbd260398d2701e495606ad570f7e74a29ddedbb1045dc *tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-27 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 62 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Seventeen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 172 specs pass. The last one, the cancel, is pending with its 9. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox runs two copies of Fleet. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Seventeen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other, Cancel a ride, is not, and what stands here about it comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+All 18 slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off, Cancel a ride and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off and Release a cab in Fleet. What stands here comes from the slices as built, the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **A cancel, as built.** The endpoint writes `RideCancelled` to the ride itself, as Request a ride does with its event, and saves the release for the cab with it. The ride gets no message, so a 204 says that the ride is cancelled. A yes, a pick-up or a lapse can be saved between the look and the save. Then the rule for two messages at the same instant, in `Program.cs`, runs the endpoint again, from its checks on. So a cancel that loses to a yes frees the cab that said it, and one that loses to a pick-up is refused.
+- **A pick-up beats a cancel only when the cab records it first.** The cab then ignores the release, and the ride goes on in Dispatch. After the release the cab refuses the pick-up. `docs/open-items.md` says what that means for the driver.
+- **How long a cancel takes.** In a trial with 24 cabs and 30 rides, about two in three of them cancelled at a random moment, the cab was released 0.01 seconds after the cancel, as the median, and 0.18 at most. With two copies of each service it took up to 4.9 seconds, and after Fleet was killed, alone or with Dispatch, up to 57. Every cancel that was answered 204 was recorded once, no cancelled ride was offered or given to a cab after that, and no cab was left with a ride.
-Box 4: three sessions, one spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
+Box 4: three sessions, two spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
-**V1 fits its cap of four boxes.** One of the ride's 18 slices is left, with 9 specs. V1's exit asks for every slice's specs green, so the second session below meets it.
+**V1 meets its exit, within its cap of four boxes.** All 25 slices of the two chapters are built, all their specs are green, and a shift and a ride run from start to end across both services.
-2. Cancel a ride: the customer or the office cancels, until the pick-up. All 18 slices are then green, and v1 meets its exit.
+2. Cancel a ride: the customer or the office cancels, until the pick-up. All 18 slices are then green, and v1 meets its exit. Met on 2026-12-27.
+| 4 | 2 | 2026-12-27 | The last slice of the ride, Cancel a ride, built with its 13 specs green, and four more in three slices of Fleet, two of them in chapter 1. V1 meets its exit: good state 2 |
-| 1, a cab's shift | All seven | Green, 62 specs |
+| 1, a cab's shift | All seven | Green, 64 specs |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 33 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 34 specs |
-| 2, a ride | Decline an offer, in Fleet | Green, 11 specs |
-| 2, a ride | The last one, Cancel a ride, in Dispatch | Handed off, 13 specs, and four more in three slices of Fleet |
+| 2, a ride | Decline an offer, in Fleet | Green, 12 specs |
+| 2, a ride | Cancel a ride, in Dispatch | Green, 13 specs |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.AppHost -> C:\Code\CritterCabs\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Console -> C:\Code\CritterCabs\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.25
$ echo $?
0
```

5. **The tests.** 369 in all, and all passed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+17/x0/?0] (51s 219ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+240/x0/?0] (45s 469ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+112/x0/?0] (1m 03s 196ms)

  total: 369
  failed: 0
  succeeded: 369
  skipped: 0
  duration: 1m 03s 403ms
```

The text of the 13 specs under `CancelRide` in `$S/specs.txt`, without their color codes:

```text
Feature: CancelRide
════════════════════

  cancels while dispatch looks for a cab OK
  ────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested(RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt:
2027-01-04T08:00:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (6ms)
          status: 204
    ✓ Then  the response is 204
        ✓ status: 204
    ✓ And   RideCancelled is emitted on the Ride stream #Ride
╭───┬───────────────┬─────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                      │ Verdict │
├───┼───────────────┼─────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:04:00.0000000+00:00 │   OK    │
╰───┴───────────────┴─────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 33ms (steps 11ms)


  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideCancelled (4ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                   │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00 │
│ 2 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:04:00.0000000+00:00              │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04:05
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 204
    ✓ Then  the response is 204
        ✓ status: 204
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 6ms)


  frees the cab that is on its way OK
  ──────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (3ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (8ms)
          status: 204
    ✓ Then  the response is 204
        ✓ status: 204
    ✓ And   RideCancelled is emitted on the Ride stream #Ride
╭───┬───────────────┬─────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                      │ Verdict │
├───┼───────────────┼─────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:04:00.0000000+00:00 │   OK    │
╰───┴───────────────┴─────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch releases cab 12: Customer cancelled
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId":
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Customer cancelled", "sentAt": "2027-01-04T08:04:00Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 11ms)


  records a no show OK
  ───────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:15
    ✓ When  CancelRide(RideId: #Ride, Reason: "No-show") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (7ms)
          status: 204
    ✓ Then  the response is 204
        ✓ status: 204
    ✓ And   RideCancelled is emitted on the Ride stream #Ride
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                           │ Verdict │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCancelled │ RideId: #Ride, Reason: "No-show", CancelledAt: 2027-01-04T08:15:00.0000000+00:00 │   OK    │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch releases cab 12: No-show
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId":
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "No-show", "sentAt": "2027-01-04T08:15:00Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 33ms (steps 11ms)


  refuses a no show before a cab has the ride OK
  ─────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:20
    ✓ When  CancelRide(RideId: #Ride, Reason: "No-show") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 409
    ✓ Then  refused with "No cab has this ride yet"
        ✓ reason: No cab has this ride yet
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 28ms (steps 6ms)


  refuses a reason dispatch does not know OK
  ─────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested(RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt:
2027-01-04T08:00:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CancelRide(RideId: #Ride, Reason: "Rain") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (3ms)
          status: 400
    ✓ Then  refused with "There is no reason called Rain"
        ✓ reason: There is no reason called Rain
    ✓ And   the response is 400
        ✓ status: 400
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 8ms)


  refuses a ride dispatch does not know OK
  ───────────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 08:04
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-000000000a99/cancel" (3ms)
          status: 404
    ✓ Then  refused with "There is no such ride"
        ✓ reason: There is no such ride
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 25ms (steps 3ms)


  refuses a ride that is over OK
  ─────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideStarted, RideCompleted (7ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
│ 5 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00                                │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:30
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel"
(213ms)
          status: 409
    ✓ Then  refused with "The ride is over" (1ms)
        ✓ reason: The ride is over
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 246ms (steps 221ms)


  refuses a ride that no cab was found for OK
  ──────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, NoCabFound (8ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                   │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00 │
│ 2 │ NoCabFound    │ RideId: #Ride, GaveUpAt: 2027-01-04T08:10:00.0000000+00:00                                               │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:11
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 409
    ✓ Then  refused with "The ride is over"
        ✓ reason: The ride is over
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 10ms)


  refuses a second cancel once the customer got in all the same OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideCancelled, RideStarted (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:10:01.0000000+00:00               │
│ 5 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10:05
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 409
    ✓ Then  refused with "The customer is on board"
        ✓ reason: The customer is on board
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 7ms)


  refuses another reason once the ride is cancelled OK
  ───────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideCancelled (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:04:00.0000000+00:00               │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:05
    ✓ When  CancelRide(RideId: #Ride, Reason: "No-show") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 409
    ✓ Then  refused with "This ride was already cancelled: Customer cancelled"
        ✓ reason: This ride was already cancelled: Customer cancelled
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 27ms (steps 7ms)


  refuses once the customer is on board OK
  ───────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideStarted (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:12
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (2ms)
          status: 409
    ✓ Then  refused with "The customer is on board"
        ✓ reason: The customer is on board
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 7ms)


  takes an open offer back OK
  ──────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:20
    ✓ When  CancelRide(RideId: #Ride, Reason: "Customer cancelled") is posted to "/rides/01a2dfb6-5c00-7000-8000-0000000000a1/cancel" (7ms)
          status: 204
    ✓ Then  the response is 204
        ✓ status: 204
    ✓ And   RideCancelled is emitted on the Ride stream #Ride
╭───┬───────────────┬─────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                      │ Verdict │
├───┼───────────────┼─────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:00:20.0000000+00:00 │   OK    │
╰───┴───────────────┴─────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch releases cab 12: Customer cancelled (1ms)
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId":
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Customer cancelled", "sentAt": "2027-01-04T08:00:20Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 13ms)
```

6. **The specs, as steps.** All 251 came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  cancels while dispatch looks for a cab OK
  commissions a cab OK
  completes a ride whose cancel crossed the pick up OK
  completes a ride whose pick up has not come yet OK
  completes the ride OK
  counts from a lapse when it then loses a ride OK
  counts waiting by fleet s own clock OK
  counts waiting by fleet s own clock after a drop off OK
  counts waiting by fleet s own clock after a move OK
  counts waiting from when the cab entered the zone OK
  declines the offer OK
  does not start an ended shift again OK
  does nothing once a cab has the ride OK
  does nothing once the ride is assigned OK
  does nothing once the ride is cancelled OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing when it comes again after the drop off OK
  does nothing when it comes again after the shift s end OK
  does nothing when it comes again after the shift s end OK
  does nothing when it comes again after the shift s end OK
  does nothing when it comes again after the yes OK
  does nothing while an offer is open OK
  drops the customer off OK
  ends a shift whose last position has a later time OK
  ends the shift OK
  ends the shift after the cab lost its ride OK
  ends the shift once the ride is over OK
  ends the shift while an offer is open OK
  finds a cab again after its drop off OK
  finds a cab at the second its offer s time is over OK
  finds a cab that was asked already when no other is free OK
  finds no cab OK
  finds no cab when the only free one said no OK
  finds the cab that has waited longest in the zone OK
  frees the cab that is on its way OK
  gives the cab the address OK
  gives up after 10 minutes OK
  goes by fleet s clock whether an offer is open OK
  goes on saying why in another zone OK
  goes on when a cancel crossed the pick up OK
  ignores a cab that does not have the ride OK
  ignores a cab that does not have the ride OK
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
  ignores a no that got past the check OK
  ignores a pick up that comes after the drop off OK
  ignores a pick up that got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a release once the customer is on board OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores a yes that comes after the lapse OK
  ignores a yes that got past the check OK
  ignores a yes to a cancelled ride OK
  ignores a yes to an earlier offer to the same cab OK
  ignores an answer that names a cab whose driver said no OK
  ignores an end that got past the check OK
  ignores an offer at the second its time is over OK
  ignores an offer that got past the check OK
  ignores an offer whose time is over OK
  ignores an older position OK
  installs a cab s terminal OK
  keeps a cab s place after a no show in another zone OK
  keeps a cab s place after a no to a ride in another zone OK
  keeps a cab s place after a no to a ride in another zone also when it got to the cab late OK
  keeps a cab s place after a yes that got to the cab late OK
  keeps a cab s place when it loses a ride OK
  keeps its place when it reports the same zone again OK
  leaves a second offer of the same ride alone OK
  leaves a second offer to the same cab alone OK
  leaves a second offer to the same cab alone OK
  leaves out a cab released after its shift OK
  leaves out a cab whose driver said no to this ride OK
  leaves out a cab whose shift ended OK
  leaves out a cab with a ride OK
  leaves out a cab with an open offer OK
  leaves the next cab s offer alone OK
  leaves the next offer alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next shift alone OK
  leaves the next shift s offer alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
  lets the office record a drop off OK
  lets the office record a pick up OK
  lists each cab on shift OK
  looks again when no cab is free OK
  looks for a cab that was not asked yet first OK
  looks in the other zones when the zone is empty OK
  looks in the ride s own zone first OK
  moves on when fleet refuses the offer OK
  moves on when the driver declines OK
  offers it to the next cab after a lapse OK
  offers it to the next cab after a no OK
  offers it to the same cab again when no other is free OK
  offers the ride to the cab fleet finds OK
  onboards a driver OK
  picks the customer up OK
  puts a second offer of the same ride to the cab OK
  puts the offer to a free cab OK
  records a new zone OK
  records a no show OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a no at the second the time is over OK
  refuses a no show before a cab has the ride OK
  refuses a no to an earlier offer of the same ride OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a reason dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride that is over OK
  refuses a ride that no cab was found for OK
  refuses a ride the cab lost OK
  refuses a ride the cab never had OK
  refuses a ride the cab never had OK
  refuses a ride with no address OK
  refuses a second cancel once the customer got in all the same OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a yes after the end of the shift OK
  refuses a yes at the second the time is over OK
  refuses a yes to an earlier offer of the same ride OK
  refuses a zone dispatch does not know OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses an end while the cab has a ride OK
  refuses an offer the cab does not have OK
  refuses an offer the cab does not have OK
  refuses an offer the driver accepted OK
  refuses an offer the driver declined OK
  refuses another reason once the ride is cancelled OK
  refuses before dispatch has confirmed OK
  refuses before the pick up OK
  refuses once the customer is on board OK
  refuses once the time is over OK
  refuses once the time is over OK
  refuses the last ride once the cab has the next OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
  replaces a cab s terminal OK
  requests a ride OK
  says no to an offer that gets to the cab just after its shift OK
  says nothing of an offer OK
  says why a ride is gone OK
  says why an offer was taken back OK
  sends a cab that can t come to the back OK
  sends a cab to the back after a no or a lapse OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
  shows a cab as free once its shift has started OK
  shows a cab as waiting after a yes OK
  shows a cab that had no shift yet as off shift OK
  shows a cab that is off shift OK
  shows a cab with a ride OK
  shows a cancelled ride OK
  shows a completed ride OK
  shows a completed ride whose cancel crossed the pick up OK
  shows a customer on board OK
  shows a customer on board OK
  shows a ride that goes on after a cancel OK
  shows a ride under way OK
  shows an offer by its zone OK
  shows an offer no more after a no OK
  shows an offer no more at the second its time is over OK
  shows an offer no more once its time is over OK
  shows an offer no more once its time is over OK
  shows an open offer OK
  shows that dispatch is looking for a cab OK
  shows that no cab was found OK
  shows the address once the ride is confirmed OK
  shows the cab as free after the drop off OK
  shows the newest zone OK
  shows the next offer with nothing of the last ride OK
  shows the ride s zone wherever the cab is OK
  shows which cab is on its way OK
  starts a shift OK
  starts the next shift OK
  starts the ride OK
  still looks a second before the 10 minutes are over OK
  stops looking when the ride is cancelled OK
  takes a drop off whose time is before the pick up OK
  takes a drop off whose time is too far ahead OK
  takes a no that gets to the cab after the offer s time OK
  takes a pick up whose time is too far ahead OK
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  takes an open offer back OK
  takes the next offer right after a no OK
  tells a late cab only that it is too late OK
  tells dispatch nothing of an offer whose time is over OK
```

7. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-4-pass-2.md --base BASE --against HEAD
docs/handoffs/box-4-pass-2.md at d61776c, against docs/handoffs/template.md at d61776c
docs/handoffs/box-4-pass-2.md:695: note: same at be7d286: src/CritterCabs.Contracts/CancelReasons.cs
docs/handoffs/box-4-pass-2.md:696: note: same at be7d286: src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
docs/handoffs/box-4-pass-2.md:697: note: same at be7d286: tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
docs/handoffs/box-4-pass-2.md:698: note: same at be7d286: src/CritterCabs.Contracts/Protos/fleet.proto
docs/handoffs/box-4-pass-2.md:699: note: same at be7d286: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-4-pass-2.md:700: note: same at be7d286: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-4-pass-2.md:701: note: same at be7d286: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-4-pass-2.md:702: note: same at be7d286: src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
docs/handoffs/box-4-pass-2.md:703: note: same at be7d286: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
docs/handoffs/box-4-pass-2.md:704: note: same at be7d286: tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
docs/handoffs/box-4-pass-2.md:705: note: same at be7d286: tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
docs/handoffs/box-4-pass-2.md:706: note: same at be7d286: tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
docs/handoffs/box-4-pass-2.md:707: note: same at be7d286: tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
docs/handoffs/box-4-pass-2.md:708: note: same at be7d286: tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
docs/handoffs/box-4-pass-2.md:709: note: same at be7d286: tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
docs/handoffs/box-4-pass-2.md:710: note: same at be7d286: tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
docs/handoffs/box-4-pass-2.md:711: note: same at be7d286: tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52099982444](https://github.com/erikshafer/CritterCabs/actions/runs/52099982444) passed at `be7d286`, the last commit pushed before this Summary was written. It too had 369 passed, none skipped and none failed.

### Deviations

1. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
2. **The pull request was opened before the review with the skills,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
3. **Of the skills, only the parts that bear on this code were read,** except `wolverine-http-sagas`, which was read whole. The skills on concurrency and on retries are about more than the topics the handoff names, and were added since the endpoint relies on such a rule.
4. **A few commands more than the handoff names,** which changed nothing: lists of the containers, volumes and networks before and after the tests, and one look into Wolverine's public docs.

### Spent against projected

- **Wall-clock:** About 5 minutes, from the plan's commit to this report. Projected: 4 to 12.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once, as projected. CI runs once for the work and once for this report.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills and the handoff took the largest part of it.
- **The record:** 2 new files, `CancelReasons.cs` and this report, and 19 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 21 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
