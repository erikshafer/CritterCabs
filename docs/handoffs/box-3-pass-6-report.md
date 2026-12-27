# Box 3 · pass 6 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the two files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its four files with its command, check all 6 hashes, and commit the four.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-26 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on Marten's projections and reads, Wolverine's HTTP endpoints and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 10 minutes. Box 3's pass 5, the last like pass, took about 6 minutes from the plan's commit to its report. This one has far fewer files, and 6 more tests in all.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 1 new file, this report, and 9 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 10 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `f492bf8`.
- The two files were placed with the handoff's command in Git Bash, over the ones that were there, and committed as `319bcba`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. Its four files were committed as `87aaa25`. All 6 hashes matched.
- The three docs files were edited, with 2026-12-26 as the day, and committed as `68f1f62`. Every line to be replaced was there word for word, once.
- Checks 1 to 8 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC. The suite took 54 seconds there, and 57 to 103 on Linux, with two copies side by side.

Nothing in the handoff's text turned out not to be true. The trials with both services as programs of their own, the kills, the 25 faults, the rebuild on an older database and the 20 runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

### What the skills found

None of these changed a file. All come from reading the skills beside the code. None was tried.

- **The skill's advice for an address that is asked again and again would be wrong here.** `wolverine-http-marten-integration` gives `StreamOne<T>` for that, which sends the saved row as it is, with an `ETag`, and answers 304 while the row is the same. An offer whose time is over leaves no event, so its row stays the same. The terminal would go on showing it. The endpoint has to look at the clock, as it does.
- **The endpoint is `async` and loads by hand.** Since Wolverine 7.2, `wolverine-http-fundamentals` advises against both, also for a GET. It would take the cab and the screen as `[Entity]` parameters, which Wolverine loads in one round trip to the database. Now there are two, one to see that the cab exists and one for its screen. On the other hand, `[Entity]` would load the whole cab, whose snapshot grows with every shift, and the handoff avoids that on purpose. The office's board is written the same way.
- **The projection doesn't say which events it reads.** `marten-projections-single-stream` and `marten-advanced-optimization` say that Marten can't tell from an `Evolve` that is written by hand, and advise `IncludeType<T>()` for each event. They say it of the async daemon, which nothing here uses in normal running. A `projections rebuild` does go through it, and would then read every event of Fleet. The two older projections are the same.
- **The address takes any text as the cab's id.** `wolverine-http-fundamentals` advises `{cabId:guid}`. None of Fleet's addresses has it.
- **The projection keeps clear of the trap that the skill warns of most.** Inside `Evolve` the event's own time and Marten's are easily mixed up. This one reads only the event's own fields.
- **The specs check what is empty too.** `critterstack-sdd-bobcat-authoring` would name only the fields that a rule is about. These compare the whole screen on purpose: the text under check 5 has a line for each empty field, and that is what shows that nothing of the last customer stays.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft.
- **`wolverine-http-marten-integration` leaves out a limit.** Where it advises `StreamOne<T>` for an address that is asked again and again, it doesn't say that this fits only when the answer comes from the saved row alone, and not from the clock too. One sentence there would do. It is a small thing in a skill, and no fault of Wolverine's.

## Constraints

- Only the 10 paths of check 1 were touched. No pin moved, and the other slices, the other specs, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Nothing had to be stopped. After the tests no container, volume or network was left that was not there before. The compiler's background process and another project's PostgreSQL container were running before the pass, and were left alone.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 05:15:14 | `handoff-lint` | This handoff at `7785944`, and the 6 files at `68f1f62` | Nothing | No findings, exit 0 |
| 05:15:16 | `marten-projections-single-stream` | `TerminalScreen.cs`, Fleet's `Program.cs` | Nothing | The events that it doesn't name. Its times are as advised |
| 05:15:27 | `wolverine-http-marten-integration`, its parts on reads, missing data, casing and `ETag` | `TerminalScreen.cs` | Nothing | Its advice for an address asked again and again would be wrong here |
| 05:15:27 | `wolverine-http-fundamentals`, its parts on style, routes, answers, checks and pitfalls | `TerminalScreen.cs`, `EveryEndpoint.cs` | Nothing | `async`, two loads by hand, and an id of any text |
| 05:15:27 | `critterstack-sdd-bobcat-authoring`, its parts on base classes, layers, failures and false greens | `TerminalScreenSpecs.cs`, `FleetSpec.cs` | Nothing | It would compare fewer fields. None of its false greens is here |
| 05:15:28 | `marten-advanced-optimization`, its parts on appends, projections and streamed JSON | `TerminalScreen.cs`, Fleet's `Program.cs` | Nothing | The same on events that are not named |
| 05:15:28 | `critterstack-troubleshooting-projections`, its parts on startup and rebuilds | `TerminalScreen.cs`, Fleet's `Program.cs` | Nothing | Nothing that applies |
| 05:15:36 | `marten-advanced-indexes-and-query-optimization`, its tips on queries | `TerminalScreen.cs` | Nothing | Nothing to add. Both reads go by the id |

The times are those of the commands that read the skills. These come close and were not used: `critterstack-projection-troubleshooting`, on a projection that lags or is wrong; `marten-projections-raise-side-effects`, `marten-projections-event-enrichment`, `marten-projections-multi-stream`, `marten-projections-composite` and `marten-projections-flat-table`, on kinds of projection that this is not; `marten-advanced-async-daemon-deep-dive`, since this one is saved with the events; `critterstack-troubleshooting-linq`, `wolverine-refactor-to-compiled-query`, `wolverine-refactor-to-query-plan` and `wolverine-refactor-to-batched-loads`, on queries, or on changing them; `wolverine-http-hybrid-handlers` and `wolverine-http-sagas`, since the endpoint is neither; `wolverine-troubleshooting-http`, on endpoints that fail; `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs` and `critterstack-sdd-event-model-import`, which write specs, code and models rather than review them; and `marten-integration-testing`, `wolverine-testing-alba` and `wolverine-testing-integration-marten`, on hosts that Bobcat sets up here.

## Summary

**A cab's screen now shows its driver what to do, on Erik's PC as in the cloud.** All 6 hashes match, the build has no warnings, 259 tests pass, none fail, and the ride's other 42 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass.

Two things from the skills are good to know. Neither was tried, and both are under Context, for Erik to weigh:

- **Wolverine's skills advise another way to write this endpoint,** with the cab and the screen as parameters, in one round trip to the database and not two. It would load the whole cab each time, which the handoff avoids on purpose.
- **A rebuild of the projection reads every event of Fleet,** as far as the skills say, since the projection doesn't name the ones it needs. That is the same for the two older projections.

### Verified

`BASE` is `7785944f80b50aea3d97d81e97185cf938c68b44`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `68f1f62`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 10 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-6-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
```

2. **The hashes.** All 6 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 6 files>
2770cf933a1a6adc705c96766e29e7edc85b49420d019e14a9fadb05fcc090a2 *src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
bffb9466c154b888623db719cada564d9b03686af2facc82b94c9955f819bc3e *tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
d310ad7dcedeb6300e096fa833e708078618f9a2b8dcb9f7f8d52a484652fc8a *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
54264d0bca1b56baa3314a1b74293ea0ba24a0bfdb7adba1445dad911d558e06 *src/CritterCabs.Fleet/Program.cs
5ceb4d33ed0915b4ae6387b3ae9f9f922cf56f41844966570e24e3ec4271c566 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
46d78f1c022f37b9db5e00699de87c7c3856c73d06ff3b84b2a7f64d0461c4f9 *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-26 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Eleven of them are built, from the customer's request to the cab that is on its way, and their 102 specs pass. The other 50 are pending: a driver's no, the terminal's own screen, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next, and nothing shows a driver the offer yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Twelve of them are built, from the customer's request to the cab that is on its way, with what its driver sees of it, and their 115 specs pass. The other 42 are pending: a driver's no, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, takes a driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Eleven slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 7 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Twelve slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 6 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **The driver's screen, as built.** See the terminal follows the office's board. A projection keeps one row for each cab on shift, in the same transaction as the cab's events, and the read takes an offer off once its time is over. A cab with no row is off shift. The zone is the ride's, and not the cab's. Each offer, each release and each drop-off makes a new row, so nothing of one customer stays for the next. A release leaves its reason there until the next offer.
+- **What a driver sees, and when.** The terminal asks again and again, since nothing tells it of an offer. In a trial 24 terminals asked once a second, and their drivers had nothing else to go by. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
-Box 3: seven sessions, four spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, five spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-5. See the terminal.
+5. See the terminal. Met on 2026-12-26.
+| 3 | 5 | 2026-12-26 | One more slice of the ride, See the terminal, built with its 13 specs green: good state 5 |
-| 2, a ride | See the terminal, in Fleet | Handed off, 13 specs |
+| 2, a ride | See the terminal, in Fleet | Green, 13 specs |
```

4. **The build.** No warnings, no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.Console -> C:\Code\CritterCabs\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.AppHost -> C:\Code\CritterCabs\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.82
$ echo $?
0
```

5. **The tests.** 301 in all: 259 passed, 42 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+12/x0/?0] (47s 176ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+177/x0/?21] (38s 630ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+70/x0/?21] (53s 581ms)

  total: 301
  failed: 0
  succeeded: 259
  skipped: 42
  duration: 53s 851ms
```

The text of the 13 specs under `TerminalScreen` in `$S/specs.txt`, without their color codes:

```text
Feature: TerminalScreen
════════════════════════

  asks the driver to wait after a yes OK
  ─────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (6ms)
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
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (4ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Waiting
        ✓ OfferId: NULL
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ Zone: Harbour
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 10ms)


  says why a ride is gone OK
  ─────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (4ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Free
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: Customer cancelled

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 10ms)


  shows a cab that had no shift yet as off shift OK
  ────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (2ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Off shift
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 7ms)


  shows a cab that is off shift OK
  ───────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ShiftEnded (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T07:50:00.0000000+00:00                                           │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:50
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (3ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Off shift
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 8ms)


  shows a customer on board OK
  ───────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:10
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (6ms)
          status: 200
    ✓ Then  the TerminalScreen matches (1ms)
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: On board
        ✓ OfferId: NULL
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ Zone: Harbour
        ✓ Address: 1 Quay Street
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 40ms (steps 14ms)


  shows an offer by its zone OK
  ────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:05
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (2ms)
          status: 200
    ✓ Then  the TerminalScreen matches (1ms)
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Offer
        ✓ OfferId: 01a2dfb6-5c00-7000-8000-0000000000f1
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ Zone: Harbour
        ✓ Address: NULL
        ✓ HoldsUntil: 01/04/2027 08:00:30 +00:00
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 9ms)


  shows an offer no more after a no OK
  ───────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferDeclined (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferDeclined   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, DeclinedAt: 2027-01-04T08:00:10.0000000+00:00                         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (3ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Free
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 8ms)


  shows an offer no more at the second its time is over OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (7ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:30
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (3ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Free
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 10ms)


  shows an offer no more once its time is over OK
  ──────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:31
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (4ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Free
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 10ms)


  shows the address once the ride is confirmed OK
  ──────────────────────────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (4ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: On the way
        ✓ OfferId: NULL
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ Zone: Harbour
        ✓ Address: 1 Quay Street
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 10ms)


  shows the cab as free after the drop off OK
  ──────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed,
CustomerPickedUp, CustomerDroppedOff (8ms)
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
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (3ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Free
        ✓ OfferId: NULL
        ✓ RideId: NULL
        ✓ Zone: NULL
        ✓ Address: NULL
        ✓ HoldsUntil: NULL
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 40ms (steps 11ms)


  shows the next offer with nothing of the last ride OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased,
OfferReceived (6ms)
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
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:05:05
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (3ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Offer
        ✓ OfferId: 01a2dfb6-5c00-7000-8000-0000000000f2
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a2
        ✓ Zone: Station
        ✓ Address: NULL
        ✓ HoldsUntil: 01/04/2027 08:05:30 +00:00
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 9ms)


  shows the ride s zone wherever the cab is OK
  ───────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ZoneEntered, OfferReceived, ZoneEntered (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ZoneEntered     │ CabId: #Cab, ShiftId: #Shift, Zone: "Station", EnteredAt: 2027-01-04T07:40:00.0000000+00:00                        │
│ 4 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 5 │ ZoneEntered     │ CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", EnteredAt: 2027-01-04T08:00:03.0000000+00:00                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:05
    ✓ When  TerminalScreen is read from "/cabs/01a2d07a-3680-7000-8000-000000000c12/screen" (2ms)
          status: 200
    ✓ Then  the TerminalScreen matches
        ✓ TerminalScreen: TerminalScreen
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Status: Offer
        ✓ OfferId: 01a2dfb6-5c00-7000-8000-0000000000f1
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ Zone: Harbour
        ✓ Address: NULL
        ✓ HoldsUntil: 01/04/2027 08:00:30 +00:00
        ✓ Notice: NULL

  Succeeded with Rights: 12, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 8ms)

153 specification(s) — green, 21 acceptance: failing
  Succeeded with Rights: 1162, Wrongs: 0, Errors: 0

  Timing — 8.3s measured across 153 scenario(s)
    • does nothing the second time 1.1s (13% of measured time) — steps 997ms, outside steps 99ms
    • ignores a position after the shift 220ms (3% of measured time) — steps 196ms, outside steps 24ms
    • ends the shift once the ride is over 178ms (2% of measured time) — steps 153ms, outside steps 25ms
    step AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: {number}-01-04T08:{number}:{number}+{number}:{number}) is posted to {string} cost
900ms across 9 occurrence(s)
    step EndShift(CabId: #Cab, ShiftId: #Shift, SentAt: {number}-01-04T18:{number}:{number}+{number}:{number}) is posted to {string} cost
298ms across 11 occurrence(s)
    step the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted cost 260ms across 9 occurrence(s)
    lifecycle not measured -- fixture setup belongs to the test runner in the projected lane
```

6. **The steps.** All 176 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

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
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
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
  leaves the next shift alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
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
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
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
  refuses once the time is over OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
  replaces a cab s terminal OK
  requests a ride OK
  says nothing of an offer OK
  says why a ride is gone OK
  sends a cab that can t come to the back OK
  sends a cab to the back after a no or a lapse OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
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
  stops looking when the ride is cancelled OK
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  tells a late cab only that it is too late OK
```

7. **`handoff-lint`.** No findings, and 6 lines that say `same at`.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-6.md --base BASE --against HEAD
docs/handoffs/box-3-pass-6.md at 7785944, against docs/handoffs/template.md at 7785944
docs/handoffs/box-3-pass-6.md:275: note: same at 68f1f62: src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
docs/handoffs/box-3-pass-6.md:276: note: same at 68f1f62: tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
docs/handoffs/box-3-pass-6.md:277: note: same at 68f1f62: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-6.md:278: note: same at 68f1f62: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-3-pass-6.md:279: note: same at 68f1f62: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-3-pass-6.md:280: note: same at 68f1f62: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52061404066](https://github.com/erikshafer/CritterCabs/actions/runs/52061404066) passed at `68f1f62`, the last commit pushed before this Summary was written. It too had 259 passed, 42 skipped and none failed.

### Deviations

1. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
2. **The pull request was opened before the tests had ended,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
3. **The first skill was opened two seconds after `handoff-lint` had started,** and not after it had ended. Checks 1 to 6 had come out by then.
4. **Of the longer skills, only the parts that bear on this code were read.** The skills log names them.
5. **A few commands more than the handoff names,** which only read: lists of the containers, volumes, networks and programs before and after the tests.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 5 to 10.
- **Compute:** As projected: one build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills and the handoff took the largest part of it.
- **The record:** 1 new file, this report, and 9 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 10 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
