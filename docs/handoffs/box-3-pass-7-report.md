# Box 3 · pass 7 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the four files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its 13 files with its command, check all 17 hashes, and commit the 13.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on Wolverine's actors, its event-sourced sagas, its HTTP endpoints, its gRPC support and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 12 minutes. Box 3's pass 6, the last like pass, took about 4 minutes from the plan's commit to its report. This one has twice the files, and 21 more tests that run.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 1 new file, this report, and 20 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 21 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `eb70511`.
- The four files were placed with the handoff's command in Git Bash, over the ones that were there, and committed as `d4e9a82`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. Its 13 files were committed as `163d15e`. All 17 hashes matched.
- The three docs files were edited, with 2026-12-27 as the day, and committed as `6dacbbc`. Every line to be replaced was there word for word, once.
- Checks 1 to 8 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC as written. The suite took 55 seconds there, and 50 alone on Linux.

Nothing in the handoff's text turned out not to be true. The trials with both services as programs of their own, the kills, the 31 faults, the second import of the board files and the 11 runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

### What the review found

None of these changed a file. The first was tried, in a throwaway copy outside the repo. The others come from reading.

- **A pick-up with a time that no clock gives is refused as the wrong kind.** Dispatch checks that the time is there, and not that it can be read. A call with `Seconds` at its largest value came back as `FailedPrecondition`, "Timestamp contains invalid values", where an id that can't be read gives `InvalidArgument`. By reading, Fleet's `SendUntilItArrives` would make such a call again for ever, since only an unknown ride and a wrong argument go to the dead letters. Fleet makes the time from a `DateTimeOffset`, so it can't send one. It matters only once something else calls Dispatch.
- **When a drop-off passes its pick-up on the way, Dispatch never learns when the ride began.** The two are sent apart, and either can wait for a later try. The ride then takes the drop-off, and ignores the pick-up that comes after it, as its spec says. So its stream has no `RideStarted`, and only Fleet has the time. It can't happen before the drop-off is built.
- **A pick-up sent again after the drop-off is refused,** with "Cab 12 does not have this ride", since the cab forgets a ride that is over. While the customer is on board the same repeat gets a 202. A shift is different: the cab remembers the ones that have ended. This can't happen before the drop-off is built either.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft.

## Constraints

- Only the 21 paths of check 1 were touched. No pin moved, and the other slices, the other spec files, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Nothing had to be stopped. The tests' own containers were gone soon after the run. Another project's PostgreSQL container was running before the pass, and was left alone. The compiler's background process, which the build started, ends by itself too.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 06:28:40 | `handoff-lint` | This handoff at `85e0b63`, and the 17 files at `6dacbbc` | Nothing | No findings, exit 0 |
| 06:29:00 | `wolverine-handlers-actors` | `Cab.cs`, `PickUpCustomer.cs`, Fleet's `Program.cs` | Nothing | Kept privately |
| 06:29:00 | `wolverine-integrations-grpc` | `dispatch.proto`, `RecordPickUp.cs`, `PickUpCustomer.cs`, `EveryCall.cs` | Nothing | Kept privately |
| 06:29:00 | `wolverine-handlers-sagas` | `Ride.cs`, `RecordPickUp.cs` | Nothing | Kept privately |
| 06:29:00 | `wolverine-http-fundamentals` | `PickUpCustomer.cs`, `EveryEndpoint.cs` | Nothing | Kept privately |
| 06:29:01 | `critterstack-sdd-bobcat-authoring` | `PickUpCustomerSpecs.cs`, `RecordPickUpSpecs.cs`, `FleetSpec.cs` | Nothing | Kept privately |
| 06:29:26 | `wolverine-messaging-logical-deduplication` | `PickUpCustomer.cs`, `RecordPickUp.cs` | Nothing | Kept privately |
| 06:29:26 | `wolverine-messaging-resiliency-policies` | `PickUpCustomer.cs`, `Calls.cs`, both `Program.cs` | Nothing | Kept privately |
| 06:30:07 | `wolverine-http-marten-integration` | `PickUpCustomer.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. These come close and were not used: `wolverine-http-sagas`, `wolverine-http-hybrid-handlers`, `wolverine-troubleshooting-http`, `marten-aggregate-handler-workflow`, `wolverine-messaging-handler-idempotency`, `wolverine-handlers-fundamentals`, `critterstack-troubleshooting-concurrency`, `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs`, `critterstack-sdd-event-model-import`, `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten` and `wolverine-testing-with-tunit`.

## Summary

**A driver can now say that the customer is on board, and the customer reads "On board", on Erik's PC as in the cloud.** All 17 hashes match, the build has no warnings, 287 tests pass, none fail, and the ride's other 29 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass.

Three things are good to know, and all are under Context, for Erik to weigh. None can happen today:

- **A pick-up with a time that can't be read is refused as the wrong kind,** so a caller that follows Fleet's rule would send it for ever. Fleet itself can't send one. This was tried.
- **When a drop-off passes its pick-up on the way, Dispatch never learns when the ride began.** This is from reading, and is for the drop-off's handoff.
- **A pick-up sent again after the drop-off is refused,** and not taken as a repeat. This is from reading too, and for the same handoff.

### Verified

`BASE` is `85e0b633377d2c4c81a0c7c973f09618bbf0c5fc`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `6dacbbc`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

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
docs/handoffs/box-3-pass-7-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. **The hashes.** All 17 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 17 files>
0b7f5f4b70dcd9e49f485e6226cfe41e14d623d346f0e07155f13d12bd62eb8e *src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
fb8778cadacf90d9ca8e0ba795c1389d287d7ba3b9fa44b4751a5418f32918dd *src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
0b83bc89104686c57954a5b9848a3da3e6290ee0cb858ebcb1c7c5a45e2d4491 *tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
5164f37583d8ff2ac88b1882b6a56936289b607f9501a0fce2adf538609d150a *tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
a6885ac229f32becfc0baeed6088b572f642dca33c6ea5c9569aae8741cc1531 *src/CritterCabs.Contracts/Protos/dispatch.proto
c850919a33a9d28adedd202f390e6686c24ba7700e539831ac25e023c1c9cfb3 *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
1299b7995525459c4accc1f85c7f49ffaf8115b46fbab9ce5a85da763a522e99 *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
55f151ca4442953dcf78a2ed46aebfc25fdff135c437b2a592db26350a16aaca *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
54c246a43655c76eb34e330e7dba9341890b003bb9edd541402431b06d74fa67 *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
6eeada8ef83cbe23dca70d5bb74fc2d7e7825b79460b9158322d30441ea18d3e *tests/CritterCabs.Dispatch.Specs/EveryCall.cs
7d290a5110d9395fecbeef42fe65750896e049d604bf1f6f43a7c9229b60697f *tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
355c6c9e871d7e136c4ff4351aa8fc5648f3c5d4fb25cf34eb1732971cf58996 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
f8869c4a7318f3f79bea7b4a8b45fa598a1b6b3ca70820b3b3f717064424722f *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
77fd6e13306ef7279f64266c57d6367a3d3b646a1d204d32a663a4a0e433383e *tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
aacf256ac9e88d54d8e411a6b4d47b2983796df6be1884623311958020ca3a05 *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
36f7af582198a652e0dacec34cfb5ee2c57b637ce0dc061cf9b4ffc44a239792 *tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
06553cc163a053c145ccf37a61a8595949009756ad434cb67d6103810d7079ce *tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-27 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Twelve of them are built, from the customer's request to the cab that is on its way, with what its driver sees of it, and their 115 specs pass. The other 42 are pending: a driver's no, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Fourteen of them are built, from the customer's request to the customer on board, with what the driver sees of it, and their 135 specs pass. The other 29 are pending: a driver's no, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board, and the customer reads that too. The ride stops there for now, since the drop-off comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Twelve slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 6 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Fourteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up and Release a cab in Fleet. The other 4 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **What is sent until it arrives.** A yes, a no, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **A pick-up, as built.** It takes the same way as a yes: the endpoint checks the saved cab, the cab checks again with the same method and records `CustomerPickedUp`, and `SendPickUp`, from the same save, brings it to Dispatch. There the ride begins, and the customer reads "On board". The time is the terminal's, from end to end, and nothing checks it. The ride remembers its cab after a cancel too, so a pick-up that crossed one still begins it, and a pick-up from any other cab changes nothing.
+- **How long a pick-up takes.** In a trial a customer who looked once a second read "On board" 0.4 seconds after the driver's 202, as the median, and 0.9 at most. With two copies of each service it took up to 5 seconds. Dispatch was killed, PostgreSQL was, and both services were, and all of the 79 pick-ups that were answered 202 began their ride. The longest wait was 73 seconds, after both were killed.
+- **What is sent until it arrives.** A yes, a no, a pick-up, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
-Box 3: seven sessions, five spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, six spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-6. The pick-up, on both sides.
+6. The pick-up, on both sides. Met on 2026-12-27.
+| 3 | 6 | 2026-12-27 | Two more slices of the ride, Pick the customer up and Record the pick-up, built with their 17 specs green, and three more in See the terminal: good state 6 |
-| 2, a ride | See the terminal, in Fleet | Green, 13 specs |
-| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Handed off, 17 specs, and 3 more in See the terminal |
+| 2, a ride | See the terminal, in Fleet | Green, 16 specs |
+| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 17 specs |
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
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.42
$ echo $?
0
```

5. **The tests.** 316 in all: 287 passed, 29 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+13/x0/?0] (46s 781ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+79/x0/?15] (54s 779ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+195/x0/?14] (38s 486ms)

  total: 316
  failed: 0
  succeeded: 287
  skipped: 29
  duration: 55s 027ms
```

The text of the 11 specs under `PickUpCustomer` in `$S/specs.txt`, without their color codes:

```text
Feature: PickUpCustomer
════════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp
(5ms)
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event            │ values                                                                                                            │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned  │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                     │
│ 2 │ ShiftStarted     │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:      │
│   │                  │ 2027-01-04T06:00:00.0000000+00:00                                                                                 │
│ 3 │ OfferReceived    │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,      │
│   │                  │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                      │
│ 4 │ OfferAccepted    │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                        │
│ 5 │ RideConfirmed    │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00              │
│ 6 │ CustomerPickedUp │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00                                         │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (9ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   PickUpCustomer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 39ms (steps 14ms)


  ignores a pick up that got past the check OK
  ───────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased
(6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:10:00.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is received (8ms)
    ✓ Then  PickUpCustomer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 14ms)


  leaves the next ride alone OK
  ────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased,
OfferReceived, OfferAccepted, RideConfirmed (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00            │
│ 7 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Station", HoldsUntil: 2027-01-04T08:05:30.0000000+00:00,     │
│   │                 │ OfferedAt: 2027-01-04T08:05:00.0000000+00:00                                                                       │
│ 8 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, AcceptedAt: 2027-01-04T08:05:10.0000000+00:00                       │
│ 9 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride2, Address: "2 Station Road", ConfirmedAt: 2027-01-04T08:05:11.0000000+00:00             │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is received (53ms)
    ✓ Then  PickUpCustomer is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 83ms (steps 59ms)


  lets the office record a pick up OK
  ──────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (1ms)
          status: 200
    ✓ And   PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (14ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerPickedUp is emitted on the Cab stream #Cab
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event            │ values                                                                    │ Verdict │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerPickedUp │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00 │   OK    │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the pick-up (1ms)
        ✓ pick-up: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "pickedUpAt":
"2027-01-04T08:10:00Z" }
        ✓ yeses and noes: 0

  Succeeded with Rights: 9, Wrongs: 0, Errors: 0
  Duration: 46ms (steps 21ms)


  picks the customer up OK
  ───────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10:02
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (57ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerPickedUp is emitted on the Cab stream #Cab
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event            │ values                                                                    │ Verdict │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerPickedUp │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00 │   OK    │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the pick-up (2ms)
        ✓ pick-up: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "pickedUpAt":
"2027-01-04T08:10:00Z" }
        ✓ yeses and noes: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 89ms (steps 65ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c99/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (3ms)
          status: 404
    ✓ Then  refused with "There is no such cab"
        ✓ reason: There is no such cab
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused
    ✓ And   no PickUpCustomer is sent

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 3ms)


  refuses a ride the cab lost OK
  ─────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased
(6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (3ms)
          status: 409
    ✓ Then  refused with "Cab 12 does not have this ride"
        ✓ reason: Cab 12 does not have this ride
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no PickUpCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 9ms)


  refuses a ride the cab never had OK
  ──────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (2ms)
          status: 409
    ✓ Then  refused with "Cab 12 does not have this ride"
        ✓ reason: Cab 12 does not have this ride
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no PickUpCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 7ms)


  refuses before dispatch has confirmed OK
  ───────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (2ms)
          status: 409
    ✓ Then  refused with "Dispatch has not confirmed this ride"
        ✓ reason: Dispatch has not confirmed this ride
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no PickUpCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 7ms)


  refuses the last ride once the cab has the next OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased,
OfferReceived, OfferAccepted, RideConfirmed (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00            │
│ 7 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Station", HoldsUntil: 2027-01-04T08:05:30.0000000+00:00,     │
│   │                 │ OfferedAt: 2027-01-04T08:05:00.0000000+00:00                                                                       │
│ 8 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, AcceptedAt: 2027-01-04T08:05:10.0000000+00:00                       │
│ 9 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride2, Address: "2 Station Road", ConfirmedAt: 2027-01-04T08:05:11.0000000+00:00             │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (2ms)
          status: 409
    ✓ Then  refused with "Cab 12 does not have this ride"
        ✓ reason: Cab 12 does not have this ride
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no PickUpCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 7ms)


  takes a pick up whose time is too far ahead OK
  ─────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  PickUpCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T15:10:00.0000000+00:00) is posted to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/pick-up" (15ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerPickedUp is emitted on the Cab stream #Cab
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event            │ values                                                                    │ Verdict │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerPickedUp │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T15:10:00.0000000+00:00 │   OK    │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the pick-up
        ✓ pick-up: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "pickedUpAt":
"2027-01-04T15:10:00Z" }
        ✓ yeses and noes: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 47ms (steps 20ms)
```

And of the 6 under `RecordPickUp`:

```text
Feature: RecordPickUp
══════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideStarted (7ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  CabPickUp is received (48ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabPickUp │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", PickedUpAt:               │
│   │           │ Timestamp(Seconds: 1799050200, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RecordPickUp is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 75ms (steps 55ms)


  goes on when a cancel crossed the pick up OK
  ───────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideCancelled (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:10:01.0000000+00:00               │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10:02
    ✓ When  CabPickUp is received (9ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabPickUp │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", PickedUpAt:               │
│   │           │ Timestamp(Seconds: 1799050200, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideStarted is emitted on the Ride stream #Ride
╭───┬─────────────┬──────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                   │ Verdict │
├───┼─────────────┼──────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideStarted │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00 │   OK    │
╰───┴─────────────┴──────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 13ms)


  ignores a cab that does not have the ride OK
  ───────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (3ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                   │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00 │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 7, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 7, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  CabPickUp is received (7ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabPickUp │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", PickedUpAt:               │
│   │           │ Timestamp(Seconds: 1799050200, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RecordPickUp is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 29ms (steps 10ms)


  ignores a pick up that comes after the drop off OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideCompleted (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00                                │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabPickUp is received (6ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabPickUp │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", PickedUpAt:               │
│   │           │ Timestamp(Seconds: 1799050200, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RecordPickUp is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 11ms)


  refuses a ride dispatch does not know OK
  ───────────────────────────────────────────────
    ✓ When  Fleet calls Dispatch (3ms)
    ✓ Then  the call is refused: There is no such ride
        ✓ status: NotFound
        ✓ reason: There is no such ride
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 22ms (steps 3ms)


  starts the ride OK
  ─────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:10:05
    ✓ When  CabPickUp is received (9ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabPickUp │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", PickedUpAt:               │
│   │           │ Timestamp(Seconds: 1799050200, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideStarted is emitted on the Ride stream #Ride
╭───┬─────────────┬──────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                   │ Verdict │
├───┼─────────────┼──────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideStarted │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00 │   OK    │
╰───┴─────────────┴──────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 13ms)
```

6. **The steps.** All 196 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  commissions a cab OK
  counts from a lapse when it then loses a ride OK
  counts waiting by fleet s own clock OK
  counts waiting from when the cab entered the zone OK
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
  does nothing when it comes again after the yes OK
  does nothing while an offer is open OK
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
  gives the cab the address OK
  gives up after 10 minutes OK
  goes on saying why in another zone OK
  goes on when a cancel crossed the pick up OK
  ignores a cab that does not have the ride OK
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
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
  ignores an end that got past the check OK
  ignores an offer at the second its time is over OK
  ignores an offer that got past the check OK
  ignores an offer whose time is over OK
  ignores an older position OK
  installs a cab s terminal OK
  keeps a cab s place after a no show in another zone OK
  keeps a cab s place after a no to a ride in another zone OK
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
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next shift alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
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
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride the cab lost OK
  refuses a ride the cab never had OK
  refuses a ride with no address OK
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
  refuses an offer the driver declined OK
  refuses before dispatch has confirmed OK
  refuses once the time is over OK
  refuses the last ride once the cab has the next OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
  replaces a cab s terminal OK
  requests a ride OK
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
  stops looking when the ride is cancelled OK
  takes a pick up whose time is too far ahead OK
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  tells a late cab only that it is too late OK
```

7. **`handoff-lint`.** No findings, and 17 lines that say `same at`.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-7.md --base BASE --against HEAD
docs/handoffs/box-3-pass-7.md at 85e0b63, against docs/handoffs/template.md at 85e0b63
docs/handoffs/box-3-pass-7.md:619: note: same at 6dacbbc: src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
docs/handoffs/box-3-pass-7.md:620: note: same at 6dacbbc: src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
docs/handoffs/box-3-pass-7.md:621: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
docs/handoffs/box-3-pass-7.md:622: note: same at 6dacbbc: tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
docs/handoffs/box-3-pass-7.md:623: note: same at 6dacbbc: src/CritterCabs.Contracts/Protos/dispatch.proto
docs/handoffs/box-3-pass-7.md:624: note: same at 6dacbbc: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-7.md:625: note: same at 6dacbbc: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-3-pass-7.md:626: note: same at 6dacbbc: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-7.md:627: note: same at 6dacbbc: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-3-pass-7.md:628: note: same at 6dacbbc: tests/CritterCabs.Dispatch.Specs/EveryCall.cs
docs/handoffs/box-3-pass-7.md:629: note: same at 6dacbbc: tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
docs/handoffs/box-3-pass-7.md:630: note: same at 6dacbbc: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-3-pass-7.md:631: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
docs/handoffs/box-3-pass-7.md:632: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
docs/handoffs/box-3-pass-7.md:633: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-3-pass-7.md:634: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
docs/handoffs/box-3-pass-7.md:635: note: same at 6dacbbc: tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52068865840](https://github.com/erikshafer/CritterCabs/actions/runs/52068865840) passed at `6dacbbc`, the last commit pushed before this Summary was written. It too had 287 passed, 29 skipped and none failed.

### Deviations

1. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
2. **The pull request was opened before the tests had ended,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
3. **One trial that the handoff doesn't name.** A test with a time that can't be read was added to a copy of the repo in a temporary folder and run there, alone, against a PostgreSQL container of its own. The copy is deleted, and nothing of it is in the branch.
4. **The pull request's body leaves out the text of the 17 specs under check 5,** and links to this report for it. With it the body would be longer than GitHub allows, 65,536 characters.
5. **Of the longer skills, only the parts that bear on this code were read.**
6. **A few commands more than the handoff names,** which only read: lists of the containers, volumes and networks before and after the tests, and of the programs after them.

### Spent against projected

- **Wall-clock:** About 5 minutes, from the plan's commit to this report. Projected: 5 to 12.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once, as projected. The trial came on top: one more build of Dispatch with its specs, and one test.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills and the handoff took the largest part of it.
- **The record:** 1 new file, this report, and 20 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 21 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
