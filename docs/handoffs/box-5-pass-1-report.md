# Box 5 · pass 1 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the six files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its six files with its command, check all twelve hashes, and commit the six.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye. While the tests run, watch the processes called `CritterCabs.Fleet` from outside, since the test that kills a copy of Fleet with twelve terminals open was not tried on Windows.
6. Run `handoff-lint` for check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 8 to 20 minutes. Box 4's pass 3, the last like pass, took about 6 minutes from the plan's commit to its report. This one places and patches more files, and has more code to review.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 7 new files, the six from the appendices and this report, and 9 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 16 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `22132e3`.
- The six files were placed with the handoff's command in Git Bash and committed as `27a500a`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All twelve hashes matched, and its six files were committed as `27ef48c`.
- The three docs files were edited, with 2026-12-27 as the day, and committed as `fa84a23`. Every line to be replaced was there word for word, once.
- Checks 1 to 9 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC as written. The suite took 54 seconds there.

Nothing in the handoff turned out not to be true. Its trials and their times, the 19 faults and the 20 runs of the suite were not repeated. The handoff's numbers for them are its own, from Linux, and so are the 0.02 seconds that the README now gives. The one warning that it expects from Marten at Fleet's start was not looked for, since the suite's output holds nothing of Fleet's log.

### The test that kills a copy of Fleet, on Windows

It passed. The coordinator had pointed to it beforehand, since a connection to a port where nobody listens can take about 2 seconds on Windows, as long as a terminal waits for its first screen. A throwaway script outside the repo listed the processes called `CritterCabs.Fleet` a few times a second, and the open TCP connections on their gRPC ports:

| Time (UTC) | Copy 61912 | Copy 23556 |
|---|---|---|
| 01:49:14.7 | Starts, as a child of Aspire's `dcp.exe` | The same |
| 01:49:24.6 | 5 connections | 9 connections |
| 01:49:25.3 | None left | 9 |
| 01:49:25.4 | The process is gone | 9 |
| 01:49:25.9 | | 14 |
| 01:49:34.0 | | None left, the test is over |

So the other copy had as many connections as both had before, 0.8 seconds after the last look from before the kill. No terminal seems to have waited out the 2 seconds. Of the connections 1 and 2 were there before the terminals came, most likely Dispatch's, so they are not a count of streams. How many streams each terminal had is not known: the test prints that nowhere, and it only fails when they are not more than 12 in all.

### What the review found

- **No fault in the placed code.** This comes from reading the twelve files and Fleet's `Program.cs`, beside the run above.
- **The weak spot that box 4's pass 3 reported in this test is closed.** It would have passed if its kill hit nothing. Now it wants more than 12 streams for 12 terminals, and a terminal opens another only when one ends. With no copy killed there would be 12.
- **That check is on the sum.** It holds when one terminal alone had to call again. That every terminal shows the second offer is what covers the rest.

### On JasperFx products

No new finding.

## Constraints

- Only the 16 paths of check 1 were touched. No pin moved, and the other slices, the other spec files, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Nothing had to be stopped by hand. After the suite the containers, volumes and networks were the same as before it.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 01:50:55 | `handoff-lint` | This handoff at `bea97bd`, and the 12 files at `fa84a23` | Nothing | No findings, exit 0 |
| 01:51:31 | `wolverine-integrations-grpc` | `terminal.proto`, `WatchScreen.cs`, Fleet's `Program.cs`, `EveryCall.cs`, `Terminal.cs` | Nothing | Kept privately |
| 01:51:31 | `marten-projections-raise-side-effects` | `TerminalScreen.cs`, `ScreenBell.cs` | Nothing | Kept privately |
| 01:51:31 | `marten-projections-single-stream` | `TerminalScreen.cs` | Nothing | Kept privately |
| 01:51:31 | `wolverine-handlers-actors` | `WatchScreen.cs`, `TerminalScreen.cs` | Nothing | Kept privately |
| 01:51:31 | `critterstack-sdd-bobcat-authoring` | `WatchScreenSpecs.cs`, `FleetHost.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. These come close and were not used: `marten-operation-side-effects`, `marten-event-subscriptions`, `marten-projections-composite`, `marten-projections-event-enrichment`, `marten-projections-flat-table`, `marten-projections-multi-stream`, `critterstack-projection-troubleshooting`, `critterstack-troubleshooting-projections`, `critterstack-sdd-code-from-specs`, `critterstack-sdd-specs-from-model`, `critterstack-sdd-event-model-import`, `wolverine-testing-with-tunit` and `wolverine-testing-with-aspire`.

## Summary

**A cab's terminal now holds a gRPC stream open to Fleet and gets the driver's screen as it changes, on Erik's PC as in the cloud.** All twelve hashes match, the build has no warnings, and all 383 tests pass, with none skipped. The handoff worked on Windows as written, and nothing stopped the pass. Box 5's good state 1 is met.

**The test that kills a copy of Fleet with twelve terminals open passed on Windows too, on its first run.** Seen from outside, the connections of the dead copy were at the other one within about a second.

The review found no fault in the placed code. The weak spot that box 4's pass 3 reported in that test is closed: it now fails if its kill hits nothing. The 0.02 seconds that an offer takes to the terminal were not measured again here.

### Verified

`BASE` is `bea97bddbe74984f893aa28faba15a05d61d9e80`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `fa84a23`. `$S` is a temporary folder outside the repo.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 16 the handoff names, and nothing else.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-5-pass-1-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/terminal.proto
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/Terminal.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/OpenStreams.cs
tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs
```

2. **The hashes.** All twelve match. `diff --strip-trailing-cr` against the handoff's list, with the `*` taken out, printed nothing.

```text
$ sha256sum <the 12 files>
71eece56c4c4eaf804980dadb1c817f66082c9dae34a111478e3bbe311184d5a *src/CritterCabs.Contracts/Protos/terminal.proto
3d39cac86ae479d882edcb1ccb50f0c8199dcd791680844ce97e6a88a02b5d9d *src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs
99e3aa10ef3b6fb56060354e1efa331e82db988d56e6c88d2b9c28eefc56c90f *src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs
70ef45344492780bcbe32fd9c433acee2de9453c46cc33a9f44860c9cd8f41fe *tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs
b76be60b4fb3300d1514d872fccf30aa81291789bb969af93ec43a5bca5bfa36 *tests/CritterCabs.Fleet.Specs/OpenStreams.cs
5eac36062714c9c532eda4d718616adf6254e05a27ccbe5ae58539521e69986c *tests/CritterCabs.EndToEnd.Specs/Terminal.cs
22f198f3ab8fcf27b873dad3c3a3b4a3eab98f89d8eb5a8f2c622a25045274b5 *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
4fa5a2f8eb377b486aa6f088d1e4d7ebe6bd16114cce5831402ef59587dde7d2 *src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
a85b4f28a50b2dfe536c757990d7716267608140b3d6cd8ecf9d8441bf04018f *src/CritterCabs.Fleet/Program.cs
9e9d87ffca4a85debf536532c93b99d822ea6f74b05c74f278cda87da76769e0 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
15e0abb296f52beccff7437564da8fdc0ee9f369663c1fe4bc95f7cb36bc9446 *tests/CritterCabs.Fleet.Specs/EveryCall.cs
926863afd62d3df3454918961f436ad6f711bbfe8966980ef88ee0fe49ab33d3 *tests/CritterCabs.Fleet.Specs/FleetHost.cs
```

3. **The edits.** The handoff's lines with the day in place of `DATE`, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gives a cab's terminal a gRPC stream on which Fleet pushes the driver's screen. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
-- **What a driver sees, and when.** The terminal asks again and again, since nothing tells it of an offer. In a trial 24 terminals asked once a second, and their drivers had nothing else to go by. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
+- **The live screen, as built.** The terminal calls `WatchScreen` in `terminal.proto` and holds the stream open. It gets the whole screen at once, and again whenever it differs. The cab's save rings through PostgreSQL's `NOTIFY`, in the same transaction, so the ring comes when the change can be read, or not at all. `ScreenBell` hears it in each copy of Fleet and wakes the streams of that cab, whichever copy has the cab. An offer whose time is over records nothing, so the stream itself waits for that second. A ring can get lost with the connection to PostgreSQL, so each stream also looks every 5 seconds, and once when Fleet listens again.
+- **When a stream ends.** The terminal calls again and gets the screen as it stands, so it has nothing to catch up on. A copy of Fleet that is told to stop ends its streams by itself, or it would wait for them. A killed copy breaks them, and one that hangs is noticed by the terminal's pings.
+- **What a driver sees, and when.** In a trial through Aspire's one address, with 12 cabs on two copies of Fleet, an offer was on the terminal 0.02 seconds after Dispatch had made it, as the median. The most was 0.25 seconds, 1 with every connection to PostgreSQL cut, and 5.3 with a copy of Fleet killed, since a cab of the dead copy is silent for that long. Before the stream, 24 terminals asked over HTTP once a second. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
-Box 5: two sessions at most, none spent, and the first after v1. **Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.** One session is planned. The second is spare, for what the reviews find.
+Box 5: two sessions at most, one spent, and the first after v1. **Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.** One session is planned. The second is spare, for what the reviews find.
-1. The live screen: Fleet pushes the driver's screen to the terminal over an open stream, and a test kills a copy of Fleet while twelve terminals watch.
+1. The live screen: Fleet pushes the driver's screen to the terminal over an open stream, and a test kills a copy of Fleet while twelve terminals watch. Met on 2026-12-27.
+| 5 | 1 | 2026-12-27 | The live screen: Fleet pushes the driver's screen to the terminal over an open gRPC stream, also after a copy of Fleet dies, with four more specs green in See the terminal: good state 1 |
-| 2, a ride | See the terminal, in Fleet | Green, 16 specs. Four more are handed off |
+| 2, a ride | See the terminal, in Fleet | Green, 20 specs |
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

Time Elapsed 00:00:11.22
$ echo $?
0
```

5. **The tests.** 383 in all, and all passed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

Its summary:

```text
Test run summary: Passed!
  total: 383
  failed: 0
  succeeded: 383
  skipped: 0
  duration: 53s 667ms
```

6. **The specs, as steps.** All 255 came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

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
  sends an offer as soon as the cab has it OK
  sends the cab as free at the second its offer is over OK
  sends the end of the shift OK
  sends the screen at once when a terminal starts to watch OK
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
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-5-pass-1.md --base BASE --against HEAD
docs/handoffs/box-5-pass-1.md at bea97bd, against docs/handoffs/template.md at bea97bd
docs/handoffs/box-5-pass-1.md:368: note: same at fa84a23: src/CritterCabs.Contracts/Protos/terminal.proto
docs/handoffs/box-5-pass-1.md:369: note: same at fa84a23: src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs
docs/handoffs/box-5-pass-1.md:370: note: same at fa84a23: src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs
docs/handoffs/box-5-pass-1.md:371: note: same at fa84a23: tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs
docs/handoffs/box-5-pass-1.md:372: note: same at fa84a23: tests/CritterCabs.Fleet.Specs/OpenStreams.cs
docs/handoffs/box-5-pass-1.md:373: note: same at fa84a23: tests/CritterCabs.EndToEnd.Specs/Terminal.cs
docs/handoffs/box-5-pass-1.md:374: note: same at fa84a23: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-5-pass-1.md:375: note: same at fa84a23: src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
docs/handoffs/box-5-pass-1.md:376: note: same at fa84a23: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-5-pass-1.md:377: note: same at fa84a23: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-5-pass-1.md:378: note: same at fa84a23: tests/CritterCabs.Fleet.Specs/EveryCall.cs
docs/handoffs/box-5-pass-1.md:379: note: same at fa84a23: tests/CritterCabs.Fleet.Specs/FleetHost.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52205158308](https://github.com/erikshafer/CritterCabs/actions/runs/52205158308) passed at `fa84a23`, the last commit pushed before this Summary was written. It too had 383 passed, none skipped and none failed.

### Deviations

1. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
2. **The pull request was opened before the review with the skills,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
3. **The kill was watched, which the handoff doesn't ask for.** A throwaway script outside the repo listed Fleet's processes and their connections while the suite ran, because the coordinator had pointed to that test. It touched neither.
4. **Of the skills, only the parts that bear on this code were read,** except `wolverine-integrations-grpc` and `marten-projections-raise-side-effects`, which were read whole.
5. **A few commands more than the handoff names,** which changed nothing: lists of the containers, volumes and networks before and after, and a look into the documentation files of the Marten and JasperFx.Events packages.

### Spent against projected

- **Wall-clock:** About 6 minutes, from the plan's commit to this report. Projected: 8 to 20.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once, as projected. CI runs once for the work and once for this report.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The handoff and the skills took the largest part of it.
- **The record:** 7 new files, the six from the appendices and this report, and 9 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 16 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
