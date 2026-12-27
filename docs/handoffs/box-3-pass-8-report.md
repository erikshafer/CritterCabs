# Box 3 · pass 8 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the four files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its 20 files with its command, check all 24 hashes, and commit the 20.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on Wolverine's actors, its event-sourced sagas, its HTTP endpoints, its gRPC support and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 12 minutes. Box 3's pass 7, the last like pass, took about 5 minutes from the plan's commit to its report. This one has seven files more, and 32 more tests that run.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 1 new file, this report, and 27 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 28 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `a580c49`.
- The four files were placed with the handoff's command in Git Bash, over the ones that were there, and committed as `5c5e79d`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All 24 hashes matched, and its 20 files were committed as `5d27ef2`.
- The three docs files were edited, with 2026-12-27 as the day, and committed as `8a7d39b`. Every line to be replaced was there word for word, once.
- Checks 1 to 9 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. One line of the edits says a little more than the handoff's own trials do. It was placed as written, and is deviation 1.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC as written. The suite took 60 seconds there, as it did alone on Linux.

One thing in the handoff's text does not agree with another: deviation 1. Nothing else turned out not to be true. The trials with both services as programs of their own, the kills, the 36 faults, the second import of the board files and the 11 runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

### What the review found

- **No fault in the placed code,** and nothing about it that the handoff or `docs/open-items.md` doesn't say already. This comes from reading the two new files, the patched `Ride.cs`, `Cab.cs` and `Calls.cs`, both `Program.cs` and the views that take the two events. No trial was made.
- **The three points that pass 7's report raised were followed up.** A time that can't be read is now refused as `InvalidArgument`, which the new tests hold. A pick-up sent again after the drop-off gets a 202, which a new spec holds. A ride whose drop-off passes its pick-up still has no time in Dispatch at which it began. The handoff chose that, and it is an open item.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft.

## Constraints

- Only the 28 paths of check 1 were touched. No pin moved, and the other slices, the other spec files, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Nothing had to be stopped. No container was running before the pass. The tests' own were gone soon after the run, and the containers, volumes and networks were then the same as before it. The compiler's background process ends by itself.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 07:55:21 | `handoff-lint` | This handoff at `b845db8`, and the 24 files at `8a7d39b` | Nothing | No findings, exit 0 |
| 07:55:34 | `wolverine-handlers-actors` | `Cab.cs`, `DropOffCustomer.cs`, Fleet's `Program.cs` | Nothing | Kept privately |
| 07:55:34 | `wolverine-handlers-sagas` | `Ride.cs`, `RecordDropOff.cs` | Nothing | Kept privately |
| 07:55:34 | `wolverine-integrations-grpc` | `dispatch.proto`, `RecordDropOff.cs`, `DropOffCustomer.cs`, `Calls.cs` | Nothing | Kept privately |
| 07:55:35 | `wolverine-http-fundamentals` | `DropOffCustomer.cs` | Nothing | Kept privately |
| 07:55:35 | `critterstack-sdd-bobcat-authoring` | `DropOffCustomerSpecs.cs`, `RecordDropOffSpecs.cs`, `FleetSpec.cs` | Nothing | Kept privately |
| 07:55:35 | `wolverine-messaging-logical-deduplication` | `DropOffCustomer.cs`, `RecordDropOff.cs` | Nothing | Kept privately |
| 07:55:35 | `wolverine-messaging-resiliency-policies` | `DropOffCustomer.cs`, `Calls.cs`, both `Program.cs` | Nothing | Kept privately |
| 07:55:35 | `wolverine-http-marten-integration` | `DropOffCustomer.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. These come close and were not used: `wolverine-http-sagas`, `wolverine-http-hybrid-handlers`, `wolverine-troubleshooting-http`, `marten-aggregate-handler-workflow`, `wolverine-messaging-handler-idempotency`, `wolverine-handlers-fundamentals`, `critterstack-troubleshooting-concurrency`, `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs`, `critterstack-sdd-event-model-import`, `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten` and `wolverine-testing-with-tunit`.

## Summary

**A ride now runs from the customer's request to the drop-off, on Erik's PC as in the cloud, and the cab is free again after it.** All 24 hashes match, the build has no warnings, 319 tests pass, none fail, and the ride's other 17 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass. With it box 3's last good state is met.

One thing is for Erik to weigh, deviation 1: a line in `docs/event-model/README.md` says that all 24 rides were over in every trial with a kill, and the handoff tells of one trial where one ride was not.

### Verified

`BASE` is `b845db8f54ac3d360ddea08386a68b0eb3b0c740`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `8a7d39b`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 28 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-8-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.ServiceDefaults/Calls.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. **The hashes.** All 24 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 24 files>
bbefb735587ee1d461680933c79de65ba0d82cf78498dbcaa9a9adf72ab6b663 *src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
abd957126531a9e34674da17f3dc83cde650233b66192f7c0ea7ab324c4c9936 *src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
66cbb17282c3088b34c7b11f7e36be05de9ec0d9ee7030058ac1e22210aa6ef9 *tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
b0b384b709bd7647b5e5a6540fb5cd4366f4bc9400c79f8f88f7f0b2c3eebf71 *tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
0eb685440b7e31d538d96623b0de60da5a040cea3882c65e5960165c61b8e93d *src/CritterCabs.Contracts/Protos/dispatch.proto
7b7b5e27368c2dbde883552be8d3a56a5fa5539092fb5c70ee690d7f0aa3c87b *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
bdbd0ebad4a3b77fdb1767b45204d3baaf773ad42f474638eb13c61e0ac78ba6 *src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
dcf4cea1cd02378fef7227a900ca1e01b02adacf5513ebb5a873e187eb5973ef *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
692e9d016e159da2da1e2c3bae983d1b38aaf35598c5813b0369de189a4455d9 *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
f4e4684d7c5c44b5d5d1a9586385b26bc957cd2bdcd651f2473afabf79cc1406 *src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
9732403889515327fe2c587e08251f8be726c9ff58d3288c8ec3df351b7ebdf3 *src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
8f0a70fda325e3dc09ee232eb893f8297231e7d4ad5dc32dc692b6fddd53051d *src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
dfe475a1339e4d1a91eb1709bea0e513a260a106a27fccf8d5cd88aa791d162d *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
4a246fd27bc43330420cd7ec9a3499bc7a7c573a3dd0a3ffbd4366f14c427250 *src/CritterCabs.ServiceDefaults/Calls.cs
91066923616e84a80ab0142d2c0871c32e17e5524c133438a17073cd692860f7 *tests/CritterCabs.Dispatch.Specs/EveryCall.cs
3d7812b940000a50f4843044e22d895a92a44c105dfab42952e0d27d89e927f9 *tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
c183e304455c61478366cc3c8fc29f832af66b4dd41e413408fb9656c8b0aefa *tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
bff440724418f16e4119b19da842e1c8cbb4454e7c38679a3e0d98fb787f5c2e *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
7fd20525dba64347b981e8330e8ab6288f209f0aaa5de33ea4e8ac538cd74b09 *tests/CritterCabs.Fleet.Specs/EveryCall.cs
b3877fa1b9c225bac8ee0476358b32046b7fa12224542f6b3e5697d9d737a93e *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
5dfd7022c456e508d9601bdceef194631e88fe78df8ba25f888f1d629eecd96b *tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
c1ad00b2891e72d6afc1118093e919bd04f8d99c44ddc6a2665bd8361d785f18 *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
afdd729edc4098524f80b5ff8546861e859707e1351d8067d875db236cf6a532 *tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
0b5869310bf1404bfe37a7a868190151b22b8ea31f9d871bc91202b9948736f6 *tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-27 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Fourteen of them are built, from the customer's request to the customer on board, with what the driver sees of it, and their 135 specs pass. The other 29 are pending: a driver's no, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board, and the customer reads that too. The ride stops there for now, since the drop-off comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Sixteen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 152 specs pass. The other 17 are pending: a driver's no and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Fourteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up and Release a cab in Fleet. The other 4 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Sixteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other 2 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **What is sent until it arrives.** A yes, a no, a pick-up, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **A drop-off, as built.** It takes the same way as a pick-up, with `CustomerDroppedOff` and `SendDropOff`. The cab is then free, and goes to the back of the line. It remembers the ride as its last one, so the drop-off or the pick-up of that ride sent again gets its 202 and records nothing. In Dispatch the ride is completed, also when its pick-up hasn't come yet, and the customer reads "Dropped off". A pick-up that comes after that changes nothing.
+- **How long a drop-off takes.** In a trial with 12 cabs and 24 rides a customer who looked once a second read "Dropped off" 0.7 seconds after the driver's 202, as the median, and 1.1 at most. With two copies of each service it took up to 4.5 seconds. Dispatch was killed, PostgreSQL was, and both services were, and each time all 24 rides were over in both services. The longest wait was 73 seconds, after both were killed.
+- **What is sent until it arrives.** A yes, a no, a pick-up, a drop-off, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
-Box 3: seven sessions, six spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, all spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-7. The drop-off, on both sides.
+7. The drop-off, on both sides. Met on 2026-12-27.
+| 3 | 7 | 2026-12-27 | The last two slices of box 3, Drop the customer off and Record the drop-off, built with their 15 specs green, and one more each in Pick the customer up and See a ride. A ride runs from the request to the drop-off: good state 7 |
-| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 13 specs |
+| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 14 specs |
-| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 17 specs |
-| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Handed off, 15 specs, and one more each in Pick the customer up and See a ride |
+| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 18 specs |
+| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Green, 15 specs |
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

Time Elapsed 00:00:09.63
$ echo $?
0
```

5. **The tests.** 336 in all: 319 passed, 17 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+14/x0/?0] (53s 512ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+214/x0/?8] (42s 962ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+91/x0/?9] (1m 00s 211ms)

  total: 336
  failed: 0
  succeeded: 319
  skipped: 17
  duration: 1m 00s 475ms
```

The text of the 9 specs under `DropOffCustomer` in `$S/specs.txt`, without their color codes:

```text
Feature: DropOffCustomer
═════════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, 
CustomerPickedUp, CustomerDroppedOff (5ms)
╭───┬────────────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event              │ values                                                                                                          │
├───┼────────────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned    │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                   │
│ 2 │ ShiftStarted       │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:    │
│   │                    │ 2027-01-04T06:00:00.0000000+00:00                                                                               │
│ 3 │ OfferReceived      │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,    │
│   │                    │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                    │
│ 4 │ OfferAccepted      │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                      │
│ 5 │ RideConfirmed      │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00            │
│ 6 │ CustomerPickedUp   │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00                                       │
│ 7 │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T08:25:00.0000000+00:00                                     │
╰───┴────────────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (9ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   DropOffCustomer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses, noes, pick-ups and drop-offs: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 14ms)


  drops the customer off OK
  ────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:25:02
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (15ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerDroppedOff is emitted on the Cab stream #Cab
╭───┬────────────────────┬─────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event              │ values                                                                      │ Verdict │
├───┼────────────────────┼─────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T08:25:00.0000000+00:00 │   OK    │
╰───┴────────────────────┴─────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the drop-off
        ✓ drop-off: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "droppedOffAt": 
"2027-01-04T08:25:00Z" }
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 20ms)


  leaves the next ride alone OK
  ────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, 
CustomerPickedUp, CustomerDroppedOff, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp (7ms)
╭────┬────────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ #  │ event              │ values                                                                                                         │
├────┼────────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1  │ CabCommissioned    │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                  │
│ 2  │ ShiftStarted       │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:   │
│    │                    │ 2027-01-04T06:00:00.0000000+00:00                                                                              │
│ 3  │ OfferReceived      │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,   │
│    │                    │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                   │
│ 4  │ OfferAccepted      │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                     │
│ 5  │ RideConfirmed      │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00           │
│ 6  │ CustomerPickedUp   │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00                                      │
│ 7  │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T08:25:00.0000000+00:00                                    │
│ 8  │ OfferReceived      │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Station", HoldsUntil: 2027-01-04T08:26:30.0000000+00:00, │
│    │                    │ OfferedAt: 2027-01-04T08:26:00.0000000+00:00                                                                   │
│ 9  │ OfferAccepted      │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, AcceptedAt: 2027-01-04T08:26:10.0000000+00:00                   │
│ 10 │ RideConfirmed      │ CabId: #Cab, RideId: #Ride2, Address: "2 Station Road", ConfirmedAt: 2027-01-04T08:26:11.0000000+00:00         │
│ 11 │ CustomerPickedUp   │ CabId: #Cab, RideId: #Ride2, PickedUpAt: 2027-01-04T08:30:00.0000000+00:00                                     │
╰────┴────────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:30
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (9ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   DropOffCustomer is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses, noes, pick-ups and drop-offs: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 17ms)


  lets the office record a drop off OK
  ───────────────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ And   DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (14ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerDroppedOff is emitted on the Cab stream #Cab
╭───┬────────────────────┬─────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event              │ values                                                                      │ Verdict │
├───┼────────────────────┼─────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T08:25:00.0000000+00:00 │   OK    │
╰───┴────────────────────┴─────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the drop-off
        ✓ drop-off: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "droppedOffAt": 
"2027-01-04T08:25:00Z" }
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 9, Wrongs: 0, Errors: 0
  Duration: 45ms (steps 21ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c99/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (2ms)
          status: 404
    ✓ Then  refused with "There is no such cab"
        ✓ reason: There is no such cab
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused
    ✓ And   no DropOffCustomer is sent

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 24ms (steps 2ms)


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
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (2ms)
          status: 409
    ✓ Then  refused with "Cab 12 does not have this ride"
        ✓ reason: Cab 12 does not have this ride
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no DropOffCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 7ms)


  refuses before the pick up OK
  ────────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T08:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (48ms)
          status: 409
    ✓ Then  refused with "The customer is not on board"
        ✓ reason: The customer is not on board
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no DropOffCustomer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 76ms (steps 53ms)


  takes a drop off whose time is before the pick up OK
  ───────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp
(6ms)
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
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T07:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (169ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerDroppedOff is emitted on the Cab stream #Cab
╭───┬────────────────────┬─────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event              │ values                                                                      │ Verdict │
├───┼────────────────────┼─────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T07:25:00.0000000+00:00 │   OK    │
╰───┴────────────────────┴─────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the drop-off (2ms)
        ✓ drop-off: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "droppedOffAt": 
"2027-01-04T07:25:00Z" }
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 222ms (steps 177ms)


  takes a drop off whose time is too far ahead OK
  ──────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp
(7ms)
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
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  DropOffCustomer(CabId: #Cab, RideId: #Ride, SentAt: 2027-01-04T15:25:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/rides/01a2dfb6-5c00-7000-8000-0000000000a1/drop-off" (16ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   CustomerDroppedOff is emitted on the Cab stream #Cab
╭───┬────────────────────┬─────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event              │ values                                                                      │ Verdict │
├───┼────────────────────┼─────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CustomerDroppedOff │ CabId: #Cab, RideId: #Ride, DroppedOffAt: 2027-01-04T15:25:00.0000000+00:00 │   OK    │
╰───┴────────────────────┴─────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears of the drop-off
        ✓ drop-off: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId": "01a2d07a-3680-7000-8000-000000000c12", "droppedOffAt": 
"2027-01-04T15:25:00Z" }
        ✓ yeses, noes and pick-ups: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 46ms (steps 23ms)
```

The text of the 6 specs under `RecordDropOff` there:

```text
Feature: RecordDropOff
═══════════════════════

  completes a ride whose cancel crossed the pick up OK
  ───────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideCancelled (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:10:01.0000000+00:00               │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabDropOff is received (9ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabDropOff │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", DroppedOffAt:            │
│   │            │ Timestamp(Seconds: 1799051100, Nanos: 0)                                                                                │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideCompleted is emitted on the Ride stream #Ride
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00 │   OK    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 33ms (steps 13ms)


  completes a ride whose pick up has not come yet OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (3ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabDropOff is received (8ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabDropOff │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", DroppedOffAt:            │
│   │            │ Timestamp(Seconds: 1799051100, Nanos: 0)                                                                                │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideCompleted is emitted on the Ride stream #Ride (1ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00 │   OK    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 12ms)


  completes the ride OK
  ────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideStarted (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25:05
    ✓ When  CabDropOff is received (52ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabDropOff │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", DroppedOffAt:            │
│   │            │ Timestamp(Seconds: 1799051100, Nanos: 0)                                                                                │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideCompleted is emitted on the Ride stream #Ride
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00 │   OK    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 78ms (steps 57ms)


  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned, RideStarted, RideCompleted (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
│ 4 │ RideStarted   │ RideId: #Ride, CabId: #Cab, StartedAt: 2027-01-04T08:10:00.0000000+00:00                                  │
│ 5 │ RideCompleted │ RideId: #Ride, CabId: #Cab, CompletedAt: 2027-01-04T08:25:00.0000000+00:00                                │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabDropOff is received (6ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabDropOff │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", DroppedOffAt:            │
│   │            │ Timestamp(Seconds: 1799051100, Nanos: 0)                                                                                │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RecordDropOff is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 27ms (steps 10ms)


  ignores a cab that does not have the ride OK
  ───────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                   │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00 │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 7, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 7, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:25
    ✓ When  CabDropOff is received (6ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabDropOff │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId: "01a2d07a-3680-7000-8000-000000000c12", DroppedOffAt:            │
│   │            │ Timestamp(Seconds: 1799051100, Nanos: 0)                                                                                │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RecordDropOff is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 10ms)


  refuses a ride dispatch does not know OK
  ───────────────────────────────────────────────
    ✓ When  Fleet calls Dispatch (2ms)
    ✓ Then  the call is refused: There is no such ride
        ✓ status: NotFound
        ✓ reason: There is no such ride
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 20ms (steps 2ms)
```

6. **The steps.** All 213 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  commissions a cab OK
  completes a ride whose cancel crossed the pick up OK
  completes a ride whose pick up has not come yet OK
  completes the ride OK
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
  does nothing the second time OK
  does nothing the second time OK
  does nothing when it comes again after the drop off OK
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
  gives the cab the address OK
  gives up after 10 minutes OK
  goes on saying why in another zone OK
  goes on when a cancel crossed the pick up OK
  ignores a cab that does not have the ride OK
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
  leaves the next ride alone OK
  leaves the next shift alone OK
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
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride the cab lost OK
  refuses a ride the cab never had OK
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
  refuses before the pick up OK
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
  stops looking when the ride is cancelled OK
  takes a drop off whose time is before the pick up OK
  takes a drop off whose time is too far ahead OK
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

7. **`handoff-lint`.** No findings, and 24 lines that say `same at`.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-8.md --base BASE --against HEAD
docs/handoffs/box-3-pass-8.md at b845db8, against docs/handoffs/template.md at b845db8
docs/handoffs/box-3-pass-8.md:816: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
docs/handoffs/box-3-pass-8.md:817: note: same at 8a7d39b: src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
docs/handoffs/box-3-pass-8.md:818: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
docs/handoffs/box-3-pass-8.md:819: note: same at 8a7d39b: tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
docs/handoffs/box-3-pass-8.md:820: note: same at 8a7d39b: src/CritterCabs.Contracts/Protos/dispatch.proto
docs/handoffs/box-3-pass-8.md:821: note: same at 8a7d39b: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-8.md:822: note: same at 8a7d39b: src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
docs/handoffs/box-3-pass-8.md:823: note: same at 8a7d39b: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-3-pass-8.md:824: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-8.md:825: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
docs/handoffs/box-3-pass-8.md:826: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
docs/handoffs/box-3-pass-8.md:827: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
docs/handoffs/box-3-pass-8.md:828: note: same at 8a7d39b: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-3-pass-8.md:829: note: same at 8a7d39b: src/CritterCabs.ServiceDefaults/Calls.cs
docs/handoffs/box-3-pass-8.md:830: note: same at 8a7d39b: tests/CritterCabs.Dispatch.Specs/EveryCall.cs
docs/handoffs/box-3-pass-8.md:831: note: same at 8a7d39b: tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
docs/handoffs/box-3-pass-8.md:832: note: same at 8a7d39b: tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
docs/handoffs/box-3-pass-8.md:833: note: same at 8a7d39b: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-3-pass-8.md:834: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/EveryCall.cs
docs/handoffs/box-3-pass-8.md:835: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
docs/handoffs/box-3-pass-8.md:836: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
docs/handoffs/box-3-pass-8.md:837: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-3-pass-8.md:838: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
docs/handoffs/box-3-pass-8.md:839: note: same at 8a7d39b: tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52077821048](https://github.com/erikshafer/CritterCabs/actions/runs/52077821048) passed at `8a7d39b`, the last commit pushed before this Summary was written. It too had 319 passed, 17 skipped and none failed.

### Deviations

1. **A line placed as written says more than the trials it comes from.** `docs/event-model/README.md` now says that Dispatch, PostgreSQL and both services were killed, "and each time all 24 rides were over in both services". That holds for the five trials in the handoff's table. But under it the handoff tells of two more in which both services were killed, and in one of them a ride was still looking for a cab when the trial ended after 136 seconds, with the other 23 over. A later change could say so.
2. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
3. **The pull request was opened before the tests had ended,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
4. **The pull request's body leaves out the text of the 15 specs under check 5,** and links to this report for it. With it the body would be longer than GitHub allows, 65,536 characters.
5. **Of the longer skills, only the parts that bear on this code were read.**
6. **A few commands more than the handoff names,** which only read: lists of the containers, volumes and networks before and after the tests, and of the programs after them.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 5 to 12.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once, as projected. CI runs once for the work and once for this report.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills and the handoff took the largest part of it.
- **The record:** 1 new file, this report, and 27 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 28 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
