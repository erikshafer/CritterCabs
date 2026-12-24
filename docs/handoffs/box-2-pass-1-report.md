# Box 2 · pass 1 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their 2 hashes, and commit them.
3. Apply the handoff's patch to the ten files with its command, check the other 10 hashes, and commit them.
4. Make the edits in the three files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
8. Review the placed code with the JasperFx AI skills on Wolverine's actors and HTTP endpoints, Marten's event streams and indexes, and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 10 minutes. Box 1's pass 13, the last like pass, took about 3 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** One new file, this report, and 15 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 16 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `f92f4d1`.
- Appendices A and B were placed with the handoff's command in Git Bash, and committed as `5511c0e`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. The ten files were committed as `94b4307`. All 12 hashes matched.
- The three files were edited, with 2026-12-24 as the day, and committed as `1739eee`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Eleven JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

Nothing in it turned out not to be true.

**This handoff on Windows,** which it calls not tried, works as written, the ten-file patch included. The suite took 7.5 seconds on Erik's PC.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The install is saved before the 202.** Wolverine's generated code for `PUT /cabs/{cabId}/terminal`, printed with `codegen-preview`, checks, puts the message to the cab in the outbox, saves, and only then answers.
- **A clash ends in the cab, as the handoff says.** The generated code for the cab's `InstallTerminal` catches `DocumentAlreadyExistsException` from the save, drops what the outbox held, calls `OnCommitFailed` and completes the message. It does so only on the message's final attempt. So a retry policy that covers this exception, if Fleet ever gets one, would run the install again before the cab ignores it.
- **`TypedResults.Accepted` is the right 202 here.** The skill on HTTP endpoints prefers `AcceptResponse`, but that one always sends a `Location` header. For a 202 without one it names the form that the endpoint uses.
- **The cab's id is in the address and in the body,** so OpenAPI would show it twice. The skill would split them with `[AsParameters]`. The endpoint checks that the two agree instead, as Start a shift does.
- **The new index makes saving a cab a little dearer.** By the skill on indexes, PostgreSQL can't use its cheap in-place update on a document with a computed index. The index on a cab's number had that cost already.
- **The step `ThenTheRefusalGives` is `protected`.** The skill on Bobcat says that such a step isn't recorded. This one records itself through `ScenarioRecorder`, and it is in the rendered specs, as under check 5.

### On JasperFx products

- No new bug was found in Wolverine, Marten or Bobcat, so there is no new draft. The gap in WolverineFx.Bobcat.Http that the handoff names was not looked at again.
- **The JasperFx AI skills on Erik's PC say nothing of Wolverine's actors.** None names `UseActors`, `[Actor]` or `EventSourcedActor`. That adds to the gap that box 1's passes 12 and 13 found, which is still there: none mentions `OnCommitFailed` or `WhileActingOn`. The ones that mention Wolverine 7 write of it as still to come, so the copies on the PC may only be out of date.

## Constraints

- Only the 16 paths of check 1 were touched. No pin moved, and the canvas, the glossary, the rulings and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 14:57:28 | `handoff-lint` | This handoff at `58d14ed`, and the 12 files at `1739eee` | Nothing | No findings, exit 0 |
| 14:57:47 | `wolverine-http-fundamentals` | `InstallTerminal.cs`, `CommissionCab.cs`, `OnboardDriver.cs` | Nothing | The 202 is the form it names. The cab's id is in the address and the body. Its command prints the generated code |
| 14:57:47 | `wolverine-http-marten-integration` | `InstallTerminal.cs`, `CommissionCab.cs`, `OnboardDriver.cs` | Nothing | It has the endpoint append the event itself. Here the cab does, as ruled |
| 14:57:47 | `marten-aggregate-handler-workflow` | `Cab.cs` | Nothing | Nothing more. It does not cover actors |
| 14:57:47 | `marten-advanced-indexes-and-query-optimization` | `Program.cs`, `InstallTerminal.cs` | Nothing | The cost of a computed index on each save |
| 14:57:47 | `marten-projections-single-stream` | `Cab.cs` | Nothing | Nothing |
| 14:57:47 | `critterstack-sdd-bobcat-authoring` | `InstallTerminalSpecs.cs`, `FleetSpec.cs`, `CommissionCabSpecs.cs`, `OnboardDriverSpecs.cs` | Nothing | A `protected` step, which records itself |
| 14:57:47 | `critterstack-sdd-specs-from-model` | `InstallTerminalSpecs.cs`, `CabShiftModel.cs` | Nothing | Nothing |
| 14:57:47 | `critterstack-sdd-code-from-specs` | `InstallTerminal.cs`, `Cab.cs`, against the 6 specs | Nothing | Nothing |
| 14:57:47 | `critterstack-troubleshooting-concurrency` | `Cab.cs`, `Program.cs` | Nothing | Nothing. A unique clash is not in its family of exceptions |
| 14:57:47 | `critterstack-troubleshooting-stream-identity` | `Cab.cs`, `InstallTerminal.cs` | Nothing | Nothing. The endpoint refuses an unknown cab before the message is sent |
| 14:57:47 | `wolverine-messaging-resiliency-policies` | `Cab.cs`, `Program.cs` | Nothing | Without a policy or a method such as `OnCommitFailed`, a failed message ends in the dead letter queue, as the handoff says |

The eleven at 14:57:47 were loaded together, and the time is that of the command just before them. These come close and were not used:

- `wolverine-http-hybrid-handlers` is about one handler for HTTP and messages, `wolverine-http-sagas` and `wolverine-handlers-sagas` are about sagas, and `critterstack-sdd-event-model-import` is about the import.
- `wolverine-messaging-logical-deduplication` is about answering a repeated request. Box 1's pass 13 ran it, and the open item it was for is closed by this slice.
- `marten-advanced-cross-stream-operations` and `marten-advanced-dynamic-consistency-boundary` are about one decision over several streams, which a unique index makes here.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten`, `wolverine-testing-with-tunit` and `marten-integration-testing` are about tests that are not Bobcat specs. They come close to `EveryEndpoint.cs`.
- `wolverine-troubleshooting-http`, `critterstack-troubleshooting-projections` and `critterstack-projection-troubleshooting` start from an error, and there was none.

## Summary

Install a terminal is built. Its 6 specs pass on Erik's PC and on CI, with the 20 specs from before and the plain tests. The other 19 specs stay pending. All 12 hashes match, the build has no warnings, and no check stopped the pass. The handoff worked on Windows as written.

The review found no fault in the code, and no new bug in a JasperFx product. The JasperFx AI skills on Erik's PC don't cover Wolverine's actors, so the cab's own code was reviewed from what Wolverine generates for it.

### Verified

`BASE` is `58d14ed8aa9cf450164238606a6cc6949a652ad1`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `1739eee`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 16 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only 58d14ed8aa9cf450164238606a6cc6949a652ad1...HEAD
README.md
docs/event-model/README.md
docs/event-model/chapter-1.json
docs/handoffs/box-2-pass-1-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
```

2. **The hashes.** All 12 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs src/CritterCabs.Fleet/Program.cs src/CritterCabs.Fleet/Features/CabShift/Cab.cs src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs tests/CritterCabs.Fleet.Specs/FleetSpec.cs tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs docs/event-model/chapter-1.json src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
160c907ec3ca98bea6fff52da753ca138af0799dd2d3f68fe783190c06cd943b *src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
2de25ff64221c11ed49ff124c8a991a48e2a327d46ac97b28846d139dcf09392 *tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
12265296abacb75f7c674a010cdc7b4ca8d5e9fb53dd83562d31db23d9a0b112 *src/CritterCabs.Fleet/Program.cs
b5848a82cee1f74e7810a3ea45cf546ed587ba753bdc38244ae40a19148bac06 *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
39229c6070d1a7e1fc1e809386324417fc462a6bb8b37b6a93e79a43a85f84dd *src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
3d16c606a59357615fd6da7cdb240fa6bab2d03614bbb23c22b628374da174d4 *src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
ded95b09d1622620bec75b86db17ddd3572a86400ed5b2a4287ec4e2fe86555f *tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
9f032082f87e7742f593ea65e2271bb7693304285159dee188840fcae95e2670 *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
d021d7b35fb1f277ce9b8b98af83f5e2080d9f570f9d9610f54f62c07a8e1cde *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
3fd8c27cea0043d278400ae243dce06e1cf35bf6b18a3df60b42c64c188dd703 *tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
070467207d9ac811d2050d183dd0ea302190e3cc04ad7fdd1af3ddae28c09d60 *docs/event-model/chapter-1.json
83ed9643c63ed8709f01a1c5dcd6bb63071cc1b751b4fcda6ce834feb3c88fa2 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

3. **The edits.** The handoff's lines with 2026-12-24 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 58d14ed8aa9cf450164238606a6cc6949a652ad1...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Three slices are built in Fleet, Start a shift, Commission a cab and Onboard a driver, and their 20 specs pass. The chapter's other 24 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Four slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver and Install a terminal, and their 26 specs pass. The chapter's other 19 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 44 |
+| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 45 |
-- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-- **Terminals.** A cab's own message installs its terminal, so the endpoint's check refuses a terminal that belongs to another cab. Two installs of one terminal at the same instant can both pass that check. A unique index on the snapshot's terminal can stop the second, but only after the call was answered. On Marten 10.6.0 alone, one terminal installed in two cabs at the same instant was saved for one cab and refused for the other with a `DocumentAlreadyExistsException`, in each of 25 rounds. It was not tried with Wolverine.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. Both refusals give the id of the cab or driver that has the number, so an office that never got the answer to its first call sends it again. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
+- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
-Box 2: seven sessions, none spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, one spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-1. Install a terminal, green. Until then no shift starts outside the specs, since a start needs the cab's terminal.
+1. Install a terminal, green. Met on 2026-12-24: a shift can now start outside the specs.
+| 2 | 1 | 2026-12-24 | The fourth slice, Install a terminal, built with its 6 specs green |
-| Whether a unique index on a cab's terminal holds in Fleet as it did on Marten alone, and what the cab does when two installs of one terminal clash. The one on its number holds | The handoff for Install a terminal |
-| How the office learns the id of a cab or a driver when the answer that carries it is lost. The same number sent again is refused, and no view shows a cab that has never been on shift, or any driver's id | The handoff for Install a terminal, which needs the cab's id |
+| How the office sees which terminal a cab has, which no view shows. So it can't see either that a cab ignored an install that was answered 202 | The handoff for See the cabs on shift |
-| 1, a cab's shift | Install a terminal | Handed off |
+| 1, a cab's shift | Install a terminal | Green |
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

Time Elapsed 00:00:06.02
$ echo $?
0
```

5. **The specs.** 53 in all, 34 passed, 19 skipped and none failed. The summary, and then the text of the 6 specs under `InstallTerminal` and of `refuses a number that is in use` under `CommissionCab`, from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 53
  failed: 0
  succeeded: 34
  skipped: 19
  duration: 7s 528ms
```

Under `InstallTerminal`:

```text
  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, TerminalInstalled (4ms)
╭───┬───────────────────┬────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                             │
├───┼───────────────────┼────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00      │
│ 2 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal, SentAt: 2027-01-01T09:05:00.0000000+00:00) is put to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/terminal" (102ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   InstallTerminal is handled (3ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 133ms (steps 109ms)


  ignores a terminal that got past the check OK
  ────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   Cab #Cab2 has already recorded CabCommissioned, TerminalInstalled (3ms)
╭───┬───────────────────┬─────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                              │
├───┼───────────────────┼─────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00       │
│ 2 │ TerminalInstalled │ CabId: #Cab2, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴─────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal, SentAt: 2027-01-01T09:05:00.0000000+00:00) is received (13ms)
    ✓ Then  InstallTerminal is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 43ms (steps 19ms)


  installs a cab s terminal OK
  ───────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal, SentAt: 2027-01-01T09:05:00.0000000+00:00) is put to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/terminal" (11ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   TerminalInstalled is emitted on the Cab stream #Cab
╭───┬───────────────────┬────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event             │ values                                                                             │ Verdict │
├───┼───────────────────┼────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │   OK    │
╰───┴───────────────────┴────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 15ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal, SentAt: 2027-01-01T09:05:00.0000000+00:00) is put to
"/cabs/01a2d07a-3680-7000-8000-000000000c99/terminal" (2ms)
          status: 404
    ✓ Then  refused with "There is no such cab"
        ✓ reason: There is no such cab
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 26ms (steps 2ms)


  refuses a terminal that belongs to another cab OK
  ────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   Cab #Cab2 has already recorded CabCommissioned, TerminalInstalled (6ms)
╭───┬───────────────────┬─────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                              │
├───┼───────────────────┼─────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00       │
│ 2 │ TerminalInstalled │ CabId: #Cab2, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴─────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal, SentAt: 2027-01-01T09:05:00.0000000+00:00) is put to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/terminal" (18ms)
          status: 409
    ✓ Then  refused with "This terminal is installed in cab 7"
        ✓ reason: This terminal is installed in cab 7
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 58ms (steps 28ms)


  replaces a cab s terminal OK
  ───────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, TerminalInstalled (3ms)
╭───┬───────────────────┬────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                             │
├───┼───────────────────┼────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00      │
│ 2 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:05
    ✓ When  InstallTerminal(CabId: #Cab, TerminalId: #Terminal2, SentAt: 2027-01-01T09:05:00.0000000+00:00) is put to
"/cabs/01a2d07a-3680-7000-8000-000000000c12/terminal" (17ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   TerminalInstalled is emitted on the Cab stream #Cab
╭───┬───────────────────┬─────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event             │ values                                                                              │ Verdict │
├───┼───────────────────┼─────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal2, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │   OK    │
╰───┴───────────────────┴─────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 20ms)
```

Under `CommissionCab`:

```text
  refuses a number that is in use OK
  ─────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (12ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ When  CommissionCab(CabNumber: 12, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/cabs" (3ms)
          status: 409
    ✓ Then  refused with "There is already a cab 12"
        ✓ reason: There is already a cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   the refusal gives the cabId (1ms)
        ✓ cabId: 01a2d07a-3680-7000-8000-000000000c12
    ✓ And   nothing is caused

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 16ms)
```

6. **All 26 as steps.** The lines are the handoff's. `diff --strip-trailing-cr` against them printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  installs a cab s terminal OK
  onboards a driver OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 12 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-1.md --base 58d14ed8aa9cf450164238606a6cc6949a652ad1 --against HEAD
docs/handoffs/box-2-pass-1.md at 58d14ed, against docs/handoffs/template.md at 58d14ed
docs/handoffs/box-2-pass-1.md:355: note: same at 1739eee: src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
docs/handoffs/box-2-pass-1.md:356: note: same at 1739eee: tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
docs/handoffs/box-2-pass-1.md:357: note: same at 1739eee: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-2-pass-1.md:358: note: same at 1739eee: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-2-pass-1.md:359: note: same at 1739eee: src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
docs/handoffs/box-2-pass-1.md:360: note: same at 1739eee: src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
docs/handoffs/box-2-pass-1.md:361: note: same at 1739eee: tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
docs/handoffs/box-2-pass-1.md:362: note: same at 1739eee: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
docs/handoffs/box-2-pass-1.md:363: note: same at 1739eee: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-2-pass-1.md:364: note: same at 1739eee: tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
docs/handoffs/box-2-pass-1.md:365: note: same at 1739eee: docs/event-model/chapter-1.json
docs/handoffs/box-2-pass-1.md:366: note: same at 1739eee: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **The CI workflow.** It passed at `1739eee`, the last commit pushed before this Summary: [run 51609626929](https://github.com/erikshafer/CritterCabs/actions/runs/51609626929).

```text
$ gh pr checks 37
build-and-specs	pass	1m0s	https://github.com/erikshafer/CritterCabs/actions/runs/51609626929/job/159518395534
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
2. The handoff doesn't say how to make the edits in the three files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.
3. For the review, the built Fleet was run twice from the repo's folder with Wolverine's `codegen-preview`, to print the code it generates for the endpoint and for the cab. The connection string was a made-up one, so no database was reached, and `git status` was clean afterwards.
4. `wolverine-messaging-resiliency-policies` was used in the review, though its description names error handling and not actors. No skill covers actors, and this one covers what happens to a cab's message that fails.

### Spent against projected

- **Wall-clock:** About 3 minutes, from the plan's commit to this report. Projected: 5 to 10.
- **Compute:** As projected, with one more small build and two runs of `codegen-preview`.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The eleven skills took the largest part of it.
- **The record:** One new file, this report, and 15 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 16 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
