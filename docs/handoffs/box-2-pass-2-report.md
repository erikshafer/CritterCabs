# Box 2 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A, B and C with the handoff's command in Git Bash, check their 3 hashes, and commit them.
3. Apply the handoff's patch to the three files with its command, check the other 3 hashes, and commit them.
4. Make the edits in the three files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
8. Review the placed code with the JasperFx AI skills on Wolverine's actors and HTTP endpoints, Marten's event streams, and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 3 to 10 minutes. Box 2's pass 1, the last like pass, took about 3 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Three new files, this report among them, and 7 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 10 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `2c62e46`.
- Appendices A, B and C were placed with the handoff's command and committed as `6fc5723`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. The three files were committed as `dea9867`. All 6 hashes matched.
- The three files were edited, with 2026-12-24 as the day, and committed as `c8961c6`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Nine JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

Nothing in it turned out not to be true.

**This handoff on Windows,** which it calls not tried, works as written. The suite ran once on Erik's PC and took 8.4 seconds.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The position is saved before the 202.** Wolverine's generated code for the endpoint, printed with `codegen-preview`, checks, puts the message to the cab in the outbox, saves, and only then answers.
- **An ignored position appends nothing.** The skill on HTTP endpoints warns that a handler that returns null for an event can throw. The generated code for the cab's `EnterZone` checks for null first, so that does not happen here.
- **The four specs that ignore a position can't pass on nothing.** Each asks for `ThenHandled<EnterZone>()` next to `ThenNothingCaused()`, which is the pairing the skill on Bobcat advises.
- **The time comes from the event itself,** `EnteredAt`, and not from when Marten saved it. The skill on single-stream projections names that mix-up as an easy one to make. It also prefers one `Evolve` method to several `Apply` methods in new code, and says that working code needs no change.
- **`TypedResults.Accepted` is the right 202 here,** as in pass 1: the skill names it for a 202 without a `Location` header.
- **Two ids are now in the address and in the body,** the cab's and the shift's, so OpenAPI would show both twice. The skill would split them with `[AsParameters]`. The endpoint checks that they agree instead, as the other slices do.
- **An address with an id that is not a Guid gets a bare 404,** with no reason, from Wolverine's generated code. That holds for every endpoint with an id in its address, not only this one.

### On JasperFx products

- No new bug was found in Wolverine, Marten or Bobcat, so there is no new draft. The gap in Wolverine's docs that the handoff names was not looked at again.
- **The JasperFx AI skills on Erik's PC still say nothing of Wolverine's actors.** A search of them for `UseActors`, `EventSourcedActor`, `[Actor`, `OnCommitFailed` and `WhileActingOn` found none. They also write of Wolverine 7 as still to come, so the copies may only be out of date. Pass 1 found the same.

## Constraints

- Only the 10 paths of check 1 were touched. No pin moved, and the board file, the canvas, the glossary, the rulings and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 16:21:14 | `handoff-lint` | This handoff at `9016409`, and the 6 files at `c8961c6` | Nothing | No findings, exit 0 |
| 16:21:48 | `wolverine-http-fundamentals` | `EnterZone.cs`, `SentTime.cs`, `StartShift.cs` | Nothing | The 202 is the form it names. Two ids are in the address and the body. Its warning on a null event does not apply. Its command prints the generated code |
| 16:21:48 | `wolverine-http-marten-integration` | `EnterZone.cs` | Nothing | It has the endpoint append the event itself. Here the cab does, as ruled |
| 16:21:48 | `marten-aggregate-handler-workflow` | `Cab.cs` | Nothing | Nothing more. It does not cover actors |
| 16:21:48 | `critterstack-sdd-bobcat-authoring` | `EnterZoneSpecs.cs`, `EveryEndpoint.cs` | Nothing | The specs that ignore a position are paired as it advises |
| 16:21:48 | `critterstack-sdd-specs-from-model` | `EnterZoneSpecs.cs` | Nothing | Nothing |
| 16:21:48 | `critterstack-sdd-code-from-specs` | `EnterZone.cs`, `Cab.cs`, against the 9 specs | Nothing | Nothing |
| 16:21:48 | `marten-projections-single-stream` | `Cab.cs` | Nothing | The time is the event's own. It prefers `Evolve` in new code |
| 16:21:48 | `critterstack-troubleshooting-stream-identity` | `Cab.cs`, `EnterZone.cs` | Nothing | Nothing. The endpoint refuses an unknown cab before the message is sent |
| 16:21:48 | `critterstack-troubleshooting-concurrency` | `Cab.cs` | Nothing | Nothing |

The nine at 16:21:48 were loaded together, and the time is that of the command just before them. These come close and were not used:

- `wolverine-http-hybrid-handlers` is about one handler for HTTP and messages, and `critterstack-sdd-event-model-import` is about the import, which this pass does not touch.
- `wolverine-messaging-logical-deduplication` is about answering a repeated request. Here the cab ignores the repeat, as ruled.
- `wolverine-messaging-resiliency-policies` is about messages that fail. Pass 1 ran it over the cab, and this slice adds no new way to fail.
- `marten-advanced-indexes-and-query-optimization` is about indexes and queries, and this slice adds neither.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten` and `wolverine-testing-with-tunit` are about tests that are not Bobcat specs. They come close to `EveryEndpoint.cs`.

## Summary

Enter a zone is built. Its 9 specs pass on Erik's PC and on CI, with the 26 specs from before and the plain tests. The other 10 specs stay pending. All 6 hashes match, the build has no warnings, and no check stopped the pass. The handoff worked on Windows as written.

The review found no fault in the code, and no new bug in a JasperFx product. The JasperFx AI skills on Erik's PC don't cover Wolverine's actors, so the cab's own code was reviewed from what Wolverine generates for it.

### Verified

`BASE` is `90164094abda99df28b187e1a1582d11f8f8e3d2`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `c8961c6`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 10 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only 90164094abda99df28b187e1a1582d11f8f8e3d2...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-2-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
src/CritterCabs.Fleet/Features/CabShift/SentTime.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

2. **The hashes.** All 6 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs src/CritterCabs.Fleet/Features/CabShift/SentTime.cs tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs src/CritterCabs.Fleet/Features/CabShift/Cab.cs src/CritterCabs.Fleet/Features/CabShift/StartShift.cs tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
7415baa82a73b0630494d472d17843d9a911ee1f80a40b707578bceba3b65199 *src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
606ccb3f0a78527a6da59cb24e255168b298f1e06416cf757d3f17c678cdf8e5 *src/CritterCabs.Fleet/Features/CabShift/SentTime.cs
323e621cecd327caa51a8f6768a8c1ec551976ade66b26f0ab4f6168a6ebc548 *tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
25f8ae28ad5227d9226acd43b305437a844225fe4217a1d26b4e1ae61c1d78b3 *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
5471eb5a6c7b73ddd67900734f666872e6e92f1d2e6e15924bb549da9dab239f *src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
5a10f9f0dda232a22820089c12e2b8c30a7a01fd7461dae6ba488347ad26d08d *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. **The edits.** The handoff's lines with 2026-12-24 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 90164094abda99df28b187e1a1582d11f8f8e3d2...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Four slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver and Install a terminal, and their 26 specs pass. The chapter's other 19 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 10 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Ten specs are like this. Each says so in its note, and pass 10 added the outcome to each.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it.
+- **Positions, as built.** Enter a zone follows Start a shift: the endpoint checks and answers 202, and the cab records. The cab keeps the sent time of its shift's newest position, which the start sets first, and ignores a position that is no newer. With two copies of Fleet on one database, eight positions of one cab were sent at the same instant in a mixed order, for each of 25 cabs. Each cab ended on the newest, and none went back. A newer position in the same zone is recorded too, or an older one that comes after it would be taken for a move.
+- **A position right after its start.** The endpoint refuses it with "Cab 12 has no such shift" until the cab has recorded the start. With one copy of Fleet that took up to 0.14 seconds. With two it took up to 5, since a copy looks into its queue for the other's messages every 5 seconds, and up to 54 after one of the two was killed. The sender sends it again. That never helps when the cab ignored the start, as it does the second of two at the same instant: both are answered 202, and one of the two shifts stays unknown. To let such a position through to the cab is no way round: messages from two copies can overtake each other, and 10 of 50 first positions got ahead of their start and were lost.
-Box 2: seven sessions, one spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, two spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-2. Enter a zone, green.
+2. Enter a zone, green. Met on 2026-12-24: a cab on shift says where it is.
+| 2 | 2 | 2026-12-24 | The fifth slice, Enter a zone, built with its 9 specs green |
-| 1, a cab's shift | Enter a zone | Handed off |
+| 1, a cab's shift | Enter a zone | Green |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.68
$ echo $?
0
```

5. **The specs.** 56 in all, 46 passed, 10 skipped and none failed, on the only run. The summary, and then the text of the 9 specs under `EnterZone`, from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 56
  failed: 0
  succeeded: 46
  skipped: 10
  duration: 8s 444ms
```

Under `EnterZone`:

```text
  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ZoneEntered (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ZoneEntered     │ CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", EnteredAt: 2027-01-04T06:20:00.0000000+00:00                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (9ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   EnterZone is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 14ms)


  ignores a position after the shift OK
  ────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ShiftEnded (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T18:00:00.0000000+00:00                                           │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 18:05
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Station", SentAt: 2027-01-04T18:05:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (9ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   EnterZone is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 16ms)


  ignores a position from an earlier shift OK
  ──────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ShiftEnded, ShiftStarted (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T18:00:00.0000000+00:00                                           │
│ 4 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift2, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:      │
│   │                 │ 2027-01-05T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-05 06:10
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Station", SentAt: 2027-01-05T06:10:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (10ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   EnterZone is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 14ms)


  ignores an older position OK
  ───────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ZoneEntered (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ZoneEntered     │ CabId: #Cab, ShiftId: #Shift, Zone: "Harbour", EnteredAt: 2027-01-04T06:30:00.0000000+00:00                        │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:30
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (15ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   EnterZone is handled (3ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 48ms (steps 23ms)


  records a new zone OK
  ────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (7ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (186ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   ZoneEntered is emitted on the Cab stream #Cab
╭───┬─────────────┬──────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                       │ Verdict │
├───┼─────────────┼──────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ ZoneEntered │ CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", EnteredAt: 2027-01-04T06:20:00.0000000+00:00 │   OK    │
╰───┴─────────────┴──────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 220ms (steps 193ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Station", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c99/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (2ms)
          status: 404
    ✓ Then  refused with "There is no such cab"
        ✓ reason: There is no such cab
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 23ms (steps 2ms)


  refuses a shift the cab never had OK
  ───────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift2, Zone: "Station", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2e46e-db00-7000-8000-000000000002/zones" (2ms)
          status: 404
    ✓ Then  refused with "Cab 12 has no such shift"
        ✓ reason: Cab 12 has no such shift
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 8ms)


  refuses a time too far ahead OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Old Town", SentAt: 2027-01-04T09:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (2ms)
          status: 400
    ✓ Then  refused with "The sent time is more than 5 minutes ahead"
        ✓ reason: The sent time is more than 5 minutes ahead
    ✓ And   the response is 400
        ✓ status: 400
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 27ms (steps 6ms)


  refuses a zone fleet does not know OK
  ────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 06:20
    ✓ When  EnterZone(CabId: #Cab, ShiftId: #Shift, Zone: "Moon", SentAt: 2027-01-04T06:20:00.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/shifts/01a2df48-7f00-7000-8000-000000000001/zones" (2ms)
          status: 400
    ✓ Then  refused with "There is no zone called Moon"
        ✓ reason: There is no zone called Moon
    ✓ And   the response is 400
        ✓ status: 400
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 7ms)
```

6. **The 35 specs as steps.** `diff --strip-trailing-cr` against the handoff's lines printed nothing.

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
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 6 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-2.md --base 90164094abda99df28b187e1a1582d11f8f8e3d2 --against HEAD
docs/handoffs/box-2-pass-2.md at 9016409, against docs/handoffs/template.md at 9016409
docs/handoffs/box-2-pass-2.md:165: note: same at c8961c6: src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
docs/handoffs/box-2-pass-2.md:166: note: same at c8961c6: src/CritterCabs.Fleet/Features/CabShift/SentTime.cs
docs/handoffs/box-2-pass-2.md:167: note: same at c8961c6: tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
docs/handoffs/box-2-pass-2.md:168: note: same at c8961c6: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-2-pass-2.md:169: note: same at c8961c6: src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
docs/handoffs/box-2-pass-2.md:170: note: same at c8961c6: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **CI.** [Run 51623755714](https://github.com/erikshafer/CritterCabs/actions/runs/51623755714) passed at `c8961c6`, the last commit pushed before this Summary was written.

```text
$ gh pr checks 39
build-and-specs	pass	59s	https://github.com/erikshafer/CritterCabs/actions/runs/51623755714/job/159565770217
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
2. The handoff doesn't say how to make the edits in the three files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.
3. For the review, the built Fleet was run twice from the repo's folder with Wolverine's `codegen-preview`, to print the code it generates for the endpoint and for the cab. The connection string was a made-up one, so no database was reached, and `git status` was clean afterwards.

### Spent against projected

- **Wall-clock:** About 3 minutes, from the plan's commit to this report. Projected: 3 to 10.
- **Compute:** As projected, with two runs of `codegen-preview` more.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The nine skills took the largest part of it.
- **The record:** Three new files, this report among them, and 7 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 10 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
