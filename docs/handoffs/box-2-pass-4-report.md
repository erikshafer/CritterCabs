# Box 2 · pass 4 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their 2 hashes, and commit them.
3. Apply the handoff's patch to the three files with its command, check the other 3 hashes, and commit them.
4. Make the edits in the three files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
8. Review the placed code with the JasperFx AI skills on Marten's projections and queries, Wolverine's HTTP endpoints, and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 3 to 10 minutes. Box 2's pass 2, the last pass that built a slice, took about 3 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** One new file, this report, and 8 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 9 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `fc3501b`.
- Appendices A and B were placed with the handoff's command and committed as `75fcc81`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. The three files were committed as `0c3f1a7`. All 5 hashes matched.
- The three docs files were edited, with 2026-12-24 as the day, and committed as `7932c8e`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Nine JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

One line in it turned out not to be true: "No new finding on a JasperFx product". There is a small one, under "On JasperFx products" below.

**This handoff on Windows,** which it calls not tried, works as written. The suite ran once on Erik's PC and took 8.8 seconds.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The read only reads.** Wolverine's generated code for `GET /cabs/on-shift`, printed with `codegen-preview`, opens a session, calls the endpoint and writes the JSON. It saves nothing and sends nothing. The skill on HTTP endpoints says why: the endpoint asks for an `IQuerySession`, which Wolverine's transactions leave alone.
- **`Evolve` is the form the skill prefers in new code.** It warns of one easy mistake there: taking the time from the event's envelope, which is when Marten saved it. This projection takes the start's own `StartedAt`.
- **If the board ever moves to the background,** the projection should first name its events with `IncludeType`. Marten can't see them inside `Evolve`, so the skill says to list them for a projection that runs async. This one runs inline, with the save, so it needs nothing now.
- **Sending the rows straight from the database would be wrong here.** The skill on HTTP with Marten offers `StreamMany`, which sends stored JSON without reading it. The board has to compare each offer's time with the clock first, or it would show an offer that is over as still open.
- **The order of zones is the database's.** PostgreSQL sorts the names by its own collation, so a database set up with another one could order some names differently. The skill on indexes offers a computed index for a sort, which 40 rows do not need.
- **The specs are strict where it matters.** They compare whole rows, and `Expect.Exactly` checks the order and that nothing else is on the board. So an empty board is checked too.
- **The Event Model and the code agree on this view.** `describe-event-model` shows no disagreement. It lists `GET /cabs/on-shift` as a slice of its own, outside the chapter, next to the view that it reads. It also notes that no event has a field named `Since` or `Status`, which is so: the projection works them out.

### On JasperFx products

- **A small gap in WolverineFx.Bobcat: the last step of each of these specs reads "the ExpectedItems matches".** `ExpectedItems` is Bobcat's own type, which means nothing to a reader. A bare list reads "the collection matches", with its items. The check itself is right, and only its wording is off. It is the same on 7.4.2 and on 7.4.3, the newest. Nothing works around it: the spec's text below shows it as it is.
- It is drafted as an issue for JasperFx/wolverine, with a repro of one small file that needs no database. The draft is outside the repo, with Erik's other parked drafts, and nothing was posted.

## Constraints

- Only the 9 paths of check 1 were touched. No pin moved, and the board file, the canvas, the glossary, the rulings and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 21:53:53 | `handoff-lint` | This handoff at `d92586c`, and the 5 files at `7932c8e` | Nothing | No findings, exit 0 |
| 21:53:53 | `marten-projections-single-stream` | `CabOnShift.cs`, `Program.cs` | Nothing | `Evolve` is its preferred form, and the time is the event's own. `IncludeType` if it ever runs async |
| 21:53:53 | `wolverine-http-fundamentals` | `CabOnShift.cs` | Nothing | A read with `IQuerySession` stays out of transactions. Its command prints the generated code |
| 21:53:53 | `wolverine-http-marten-integration` | `CabOnShift.cs` | Nothing | It offers `StreamMany`, which would skip the check of an offer's time |
| 21:53:53 | `critterstack-sdd-bobcat-authoring` | `CabOnShiftSpecs.cs` | Nothing | A bare list matches in any order, and `Expect.Exactly` claims it, as the handoff says |
| 21:53:53 | `marten-advanced-indexes-and-query-optimization` | `CabOnShift.cs` | Nothing | No index is needed at this size |
| 21:53:53 | `critterstack-sdd-specs-from-model` | `CabOnShiftSpecs.cs` | Nothing | It asks that a view's spec check the values, and these do |
| 21:53:53 | `critterstack-sdd-code-from-specs` | `CabOnShift.cs`, against the 12 specs | Nothing | Its command for the Event Model shows no disagreement |
| 21:53:53 | `critterstack-troubleshooting-projections` | `CabOnShift.cs`, `Program.cs` | Nothing | Nothing. The projection only overrides `Evolve`, so none of its startup failures apply |
| 21:53:53 | `critterstack-troubleshooting-linq` | `CabOnShift.cs` | Nothing | Nothing. The query only sorts, and it is read async |

The nine after `handoff-lint` were loaded together, just after it, and the time is that of the command before them. These come close and were not used:

- `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-flat-table`, `marten-projections-event-enrichment` and `marten-projections-raise-side-effects` are about kinds of projection that this is not.
- `marten-advanced-async-daemon-deep-dive` and `critterstack-projection-troubleshooting` are about projections that run in the background. This one is saved with the events.
- `wolverine-refactor-to-compiled-query`, `wolverine-refactor-to-query-plan`, `wolverine-refactor-to-batched-loads` and `wolverine-handlers-query-plans` are about changing how a query is written, and this pass changes nothing.
- `wolverine-troubleshooting-http` starts from an error, and there was none. `wolverine-http-hybrid-handlers` and `wolverine-http-sagas` are about endpoints that also take messages or start sagas.
- `critterstack-sdd-event-model-import` is about the import, which ran before this pass.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten`, `wolverine-testing-with-tunit` and `marten-integration-testing` are about tests that are not Bobcat specs.

## Summary

**See the cabs on shift is built, and its 12 specs pass** on Erik's PC and on CI. The office can ask Fleet for every cab at work now, by zone, and see which are free. The 35 specs from before still pass, and 145 stay pending. All 5 hashes match, the build has no warnings, and no check stopped the pass. The handoff worked on Windows as written.

The review found no fault in the code. It found one small gap in WolverineFx.Bobcat, in how a step reads, which is drafted as an issue and not posted.

### Verified

`BASE` is `d92586c06317ea76378d0ab39d6aeaf0b55f4020`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `7932c8e`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 9 the handoff names, and nothing else.

```text
$ git diff --name-only d92586c06317ea76378d0ab39d6aeaf0b55f4020...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-4-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/Known.cs
```

2. **The hashes.** All 5 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs src/CritterCabs.Fleet/Program.cs tests/CritterCabs.Fleet.Specs/Known.cs
aa63d2b1b1aa36bc59c86f0b40b9bcf451a563aa9c1b17f3c53ce3fb66cd7803 *src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
7bb7ddda49253f9de341aef4f62265363fb0181478c75ae63c71b8ebbde0e045 *tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
35804ab335b3285347b61f8bad3acd1e782d4c268648675c7b18c8bc4c38b321 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
81093ba6575c2d6d774c1b57c0dda6f1dc771dffebda711a95e3462530cf75bd *src/CritterCabs.Fleet/Program.cs
41e7fc64e034f59f106d7761a38a7610f1b42b379f6d804f10fdc5144ad47830 *tests/CritterCabs.Fleet.Specs/Known.cs
```

3. **The edits.** `diff --strip-trailing-cr` against the handoff's lines, with 2026-12-24 for `DATE`, printed nothing.

```text
$ git diff -U0 d92586c06317ea76378d0ab39d6aeaf0b55f4020...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 18 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Six slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal, Enter a zone and See the cabs on shift, and their 47 specs pass. The chapter's other 11 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position and lists the cabs on shift over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+- **The office's board, as built.** See the cabs on shift is the first view. A projection keeps one row for each cab on shift, in the same transaction as the cab's events, so the board is never behind the cab. It can be behind a call that was answered 202 until the cab has recorded it: with two copies of Fleet, a start showed up to 3.75 seconds after its answer.
+- **An offer that nobody answers leaves no event.** So no projection can take it off the board. The row says until when the offer holds, and the read compares that with Fleet's clock. A list that filters on Free in the database would get this wrong.
+- **An event for a cab that is off shift.** A cab can be released after its shift, when the shift ended while an offer was open. In the first design, Marten then made an empty row, cab 0 in no zone. So the projection says itself what an event does when there is no row.
-Box 2: seven sessions, three spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, four spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-4. See the cabs on shift, green.
+4. See the cabs on shift, green. Met on 2026-12-24: the office sees every cab at work, and which are free.
+| 2 | 4 | 2026-12-24 | The sixth slice, See the cabs on shift, built with its 12 specs green |
-| 1, a cab's shift | See the cabs on shift | Handed off |
+| 1, a cab's shift | See the cabs on shift | Green |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:05.48
$ echo $?
0
```

5. **The specs.** 204 in all, 59 passed, 145 skipped and none failed, on the only run. The summary, and then the text of the 12 specs under `CabOnShift`, from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 204
  failed: 0
  succeeded: 59
  skipped: 145
  duration: 8s 844ms
```

Under `CabOnShift`:

```text
  leaves out a cab released after its shift OK
  ───────────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, ShiftEnded, CabReleased (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T18:00:20.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T17:59:50.0000000+00:00                                                                       │
│ 4 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T18:00:00.0000000+00:00                                           │
│ 5 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T18:00:10.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 18:00:10
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value: []

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 10ms)


  leaves out a cab whose shift ended OK
  ────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, ShiftEnded (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T18:00:00.0000000+00:00                                           │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 18:00
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (3ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value: []

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 11ms)


  lists each cab on shift OK
  ─────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (19ms)
    ✓ And   Driver #Driver2 has already recorded DriverOnboarded(DriverId: #Driver2, DriverNumber: 9, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted (8ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   Cab #Cab2 has already recorded CabCommissioned, ShiftStarted (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Station", StartedAt:     │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:00 (1ms)
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (162ms)
          status: 200
    ✓ Then  the ExpectedItems matches (7ms)
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)
        ✓ value[1]: CabOnShift(CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverNumber: 9, Zone: "Station", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 9, Wrongs: 0, Errors: 0
  Duration: 250ms (steps 205ms)


  shows a cab as free again after a no OK
  ──────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferDeclined (4ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 10ms)


  shows a cab as free again after the drop off OK
  ──────────────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed,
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (1ms)
          status: 200
    ✓ Then  the ExpectedItems matches (1ms)
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 10ms)


  shows a cab as free again when it lost its ride OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased
(3ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 9ms)


  shows a cab as waiting after a yes OK
  ────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (3ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Waiting", RideId: #Ride, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 9ms)


  shows a cab with a ride OK
  ─────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (3ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "On the way", RideId: #Ride, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 28ms (steps 9ms)


  shows a customer on board OK
  ───────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "On board", RideId: #Ride, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 13ms)


  shows an offer no more once its time is over OK
  ──────────────────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (4ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (1ms)
          status: 200
    ✓ Then  the ExpectedItems matches (1ms)
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 10ms)


  shows an open offer OK
  ─────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (4ms)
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
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (1ms)
          status: 200
    ✓ Then  the ExpectedItems matches (1ms)
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Harbour", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Offer", RideId: null, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 54ms (steps 10ms)


  shows the newest zone OK
  ───────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (5ms)
    ✓ And   the Cab stream has already recorded CabCommissioned, ShiftStarted, ZoneEntered (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ZoneEntered     │ CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", EnteredAt: 2027-01-04T06:20:00.0000000+00:00                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  CabOnShift[] is read from "/cabs/on-shift" (2ms)
          status: 200
    ✓ Then  the ExpectedItems matches
        ✓ collection: collection
        ✓ value[0]: CabOnShift(CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverNumber: 4, Zone: "Old Town", Since:
2027-01-04T06:00:00.0000000+00:00, Status: "Free", RideId: null, HoldsUntil: null)

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 45ms (steps 13ms)
```

6. **The 47 specs as steps.** `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  leaves out a cab released after its shift OK
  leaves out a cab whose shift ended OK
  lists each cab on shift OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
  shows a cab as waiting after a yes OK
  shows a cab with a ride OK
  shows a customer on board OK
  shows an offer no more once its time is over OK
  shows an open offer OK
  shows the newest zone OK
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 5 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-4.md --base d92586c06317ea76378d0ab39d6aeaf0b55f4020 --against HEAD
docs/handoffs/box-2-pass-4.md at d92586c, against docs/handoffs/template.md at d92586c
docs/handoffs/box-2-pass-4.md:217: note: same at 7932c8e: src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
docs/handoffs/box-2-pass-4.md:218: note: same at 7932c8e: tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
docs/handoffs/box-2-pass-4.md:219: note: same at 7932c8e: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
docs/handoffs/box-2-pass-4.md:220: note: same at 7932c8e: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-2-pass-4.md:221: note: same at 7932c8e: tests/CritterCabs.Fleet.Specs/Known.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **CI.** [Run 51673662128](https://github.com/erikshafer/CritterCabs/actions/runs/51673662128) passed at `7932c8e`, the last commit pushed before this Summary was written.

```text
$ gh pr checks 45
build-and-specs	pass	59s	https://github.com/erikshafer/CritterCabs/actions/runs/51673662128/job/159731909473
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
2. The handoff doesn't say how to make the edits in the three docs files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.
3. For the review, the built Fleet was run from the repo's folder with `codegen-preview` once and with `describe-event-model` a few times. The connection string was a made-up one, so no database was reached, and `git status` was clean afterwards.
4. For the finding on WolverineFx.Bobcat, a small test project outside the repo ran on 7.4.2 and on 7.4.3, and Wolverine's public source and issues were read on GitHub. No pin in this repo moved.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 3 to 10.
- **Compute:** As projected, with the runs of deviations 3 and 4 more.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The nine skills took the largest part of it.
- **The record:** One new file, this report, and 8 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 9 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
