# Box 1 · pass 13 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A to E with the handoff's command in Git Bash, check their 5 hashes, and commit them.
3. Apply the handoff's patch to the board file and the model with its command, check the 2 hashes, and commit them.
4. Make the edits in the three files from the handoff's own lines, with 2026-12-23 as the day, which it still is in US Central. Compare the changed lines with the handoff's, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
8. Review the placed code with the JasperFx AI skills on HTTP endpoints, Marten's event streams, projections and indexes, and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 10 minutes. Pass 12, the last like pass, took about 4 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Two new files, one of them this report, and nine edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 11 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `2767ab6`.
- Appendices A to E were placed with the handoff's command in Git Bash, and committed as `f852d18`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. The two files were committed as `5784f8c`. All 7 hashes matched.
- The three files were edited, with 2026-12-23 as the day, and committed as `89f4ae2`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Eleven JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

Nothing in it turned out not to be true.

**This handoff on Windows,** which it calls untried, works as written, the patch piped from `awk` into `git apply` included. The suite took 8.0 seconds on Erik's PC.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The save comes before the answer, as with a cab.** Wolverine's generated code for `POST /drivers`, printed with `codegen-preview`, looks for the number, saves, and only then writes the 201. A `DocumentAlreadyExistsException` from the save goes to `OnCommitFailed`, which writes the 409, after what the outbox held is dropped.
- **A lost answer has a ready-made way out, for the open item on it.** Wolverine has `[DeduplicatedWithResponse]`, which answers a repeated request that carries the same `Idempotency-Key` header with the first answer, its id included. It is in WolverineFx.Http 7.4.2. In a copy outside the repo, Wolverine generated code for this endpoint with it, `Created<Guid>` and `OnCommitFailed` included. That code was read and not run, so no repeat was sent. It needs a client that sends the key and the same bytes again, a new table, and a scope: without sign-in, a key can't be tied to a user. It is for Erik to weigh, for a cab as well, when the open item comes up. It does not help with the other open item, on how a terminal learns the driver's id.
- **`OnCommitFailed` answers for any unique clash in that save,** as with a cab. The number is the only one that can clash today, since the driver's id is new each time.
- **The index makes each save of a driver a little dearer.** By the skill on indexes, PostgreSQL can't use its cheap in-place update on a document with a computed index. A driver is saved once in this chapter, so that costs nothing worth naming.
- **The skills would return `CreationResponse`,** as they said of a cab. The finding in pass 12's handoff is the reason not to.

### On JasperFx products

- No new bug was found in Wolverine, Marten or Bobcat, so there is no new draft. The gap in `SpecificationBody` that the handoff names was not looked at again.
- **The gap in the JasperFx AI skills that pass 12 found is still there, and has a second part.** None of the Wolverine, Marten, Polecat, Fisher or Critter Stack skills on Erik's PC mentions `OnCommitFailed`. The Bobcat skills show a concurrent writer only with `WhileActing`, for a dynamic consistency boundary, and none mentions `WhileActingOn`, which both new specs use.

## Constraints

- Only the 11 paths of check 1 were touched. No pin moved, and the canvas, the glossary and the rulings were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:47:10 | `handoff-lint` | This handoff at `5544b2f`, and the 7 files at `89f4ae2` | Nothing | No findings, exit 0 |
| 02:47:29 | `wolverine-http-marten-integration` | `OnboardDriver.cs` | Nothing | It would return `CreationResponse` |
| 02:47:29 | `wolverine-http-fundamentals` | `OnboardDriver.cs` | Nothing | It prefers `CreationResponse`, and allows `Created` where that does not fit. Its command prints the endpoint's generated code |
| 02:47:29 | `marten-aggregate-handler-workflow` | `OnboardDriver.cs` | Nothing | Nothing more |
| 02:47:29 | `marten-advanced-indexes-and-query-optimization` | `Program.cs`, `OnboardDriver.cs` | Nothing | The cost of a computed index on each save |
| 02:47:29 | `marten-projections-single-stream` | `Program.cs`, with `Driver.cs` | Nothing | Nothing |
| 02:47:29 | `critterstack-sdd-bobcat-authoring` | `OnboardDriverSpecs.cs`, `CommissionCabSpecs.cs` | Nothing | Nothing in the specs. It does not mention `WhileActingOn` |
| 02:47:29 | `critterstack-sdd-specs-from-model` | `OnboardDriverSpecs.cs`, `CommissionCabSpecs.cs` | Nothing | It lists a concurrent writer among the cases worth a spec, which both now have |
| 02:47:29 | `critterstack-sdd-code-from-specs` | `OnboardDriver.cs`, against the 3 specs | Nothing | Nothing |
| 02:47:29 | `critterstack-troubleshooting-concurrency` | `OnboardDriver.cs`, `Program.cs` | Nothing | Nothing. A unique clash is not in its family of exceptions |
| 02:47:29 | `critterstack-troubleshooting-stream-identity` | `OnboardDriver.cs` | Nothing | Nothing. The driver's id is new each time, so its stream can't clash |
| 02:48:00 | `wolverine-messaging-logical-deduplication` | `OnboardDriver.cs` | Nothing | `[DeduplicatedWithResponse]`, for the open item on a lost answer |

The ten at 02:47:29 were loaded together, and the time is that of the command just before them. These come close and were not used:

- `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-event-enrichment`, `marten-projections-flat-table`, `marten-projections-raise-side-effects`, `marten-advanced-cross-stream-operations`, `marten-advanced-dynamic-consistency-boundary`, `marten-advanced-async-daemon-deep-dive`, `marten-event-subscriptions`, `marten-event-versioning-and-upcasting` and `marten-archiving-and-stream-compaction` are about kinds of projections and event work that this slice does not have.
- `wolverine-http-hybrid-handlers` is about one handler for HTTP and messages, `wolverine-http-sagas` is about sagas, and `critterstack-sdd-event-model-import` is about the import.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten`, `wolverine-testing-with-tunit` and `marten-integration-testing` are about tests that are not Bobcat specs. They come close to `EveryEndpoint.cs`.
- `wolverine-troubleshooting-http`, `critterstack-troubleshooting-projections` and `critterstack-projection-troubleshooting` start from an error, and there was none.

## Summary

Onboard a driver is built. Its 3 specs pass on Erik's PC and on CI, with the new spec for two cabs at the same instant, the 16 specs from before and the plain tests. The other 24 specs stay pending. All 7 hashes match, the build has no warnings, and no check stopped the pass. The handoff worked on Windows as written, its patch included.

The review found no fault in the code, and no new bug in a JasperFx product. It found one thing for Erik to weigh, under Context: Wolverine's `[DeduplicatedWithResponse]` could settle the open item on a lost answer, for cabs and drivers. Wolverine generated code for this endpoint with it, in a copy outside the repo, but that code was not run.

### Verified

`BASE` is `5544b2fe39b23feb087f7acfa418dcdb3cc0ec30`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `89f4ae2`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 11 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only 5544b2fe39b23feb087f7acfa418dcdb3cc0ec30...HEAD
README.md
docs/event-model/README.md
docs/event-model/chapter-1.json
docs/handoffs/box-1-pass-13-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
```

2. **The hashes.** All 7 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/Program.cs src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs docs/event-model/chapter-1.json src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
c51da92fbf97a0cd444292bd1bd44662d4e7cb028bfd0e25afcac425701b114d *src/CritterCabs.Fleet/Program.cs
0ef930c0562434b2442c6d132d463b0255e3337aef161ac6af1c7daf11217541 *src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
40aac7e7c58bd4624fa2db9bad38421032f9cd3063791eb0817dbedcdaa67fc7 *tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
fa7e8641b823ce9c30f91621ad3a7c6c4330ed1b465a166a527387ddf0840e22 *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
3ed30805b20d82a626e1da156c50ee5945f4b2abe0921c8fb2c8028db8ba5cde *tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
565b608f14a8ecabb0b3b899427ff527e39bb9af241acc9cdc60d5fd09641462 *docs/event-model/chapter-1.json
66e105f178d0cf3cdf05345079ab199a34c4accb7393644400c4429f33286e3d *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

3. **The edits.** The handoff's lines with 2026-12-23 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 5544b2fe39b23feb087f7acfa418dcdb3cc0ec30...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Two slices are built in Fleet, Start a shift and Commission a cab, and their 16 specs pass. The chapter's other 26 are pending. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Three slices are built in Fleet, Start a shift, Commission a cab and Onboard a driver, and their 20 specs pass. The chapter's other 24 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab and starts its shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 42 |
+| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 44 |
-- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver has the same shape. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-Box 1: seven sessions, six spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, seven spent. Deliverable: chapter 1's first slice built, with its specs green.
+| 1 | 7 | 2026-12-23 | The third slice, Onboard a driver, built with its 3 specs green |
-| How the office learns a cab's id when the answer to its commission is lost. The same number sent again is refused, and no view shows a cab that has never been on shift | The handoff for Install a terminal, which needs the id |
+| How the office learns the id of a cab or a driver when the answer that carries it is lost. The same number sent again is refused, and no view shows a cab that has never been on shift, or any driver's id | The handoff for Install a terminal, which needs the cab's id |
+| How a cab's terminal learns the driver's id, which a start has to name. A driver has a number, and only the answer to the office's call holds the id | The first program that starts a shift, such as a terminal or a simulator |
-| 1, a cab's shift | Onboard a driver | Handed off |
+| 1, a cab's shift | Onboard a driver | Green |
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

Time Elapsed 00:00:02.53
$ echo $?
0
```

5. **The specs.** 50 in all, 26 passed, 24 skipped and none failed. The summary, and then the text of the 3 specs under `OnboardDriver` and of the new one under `CommissionCab`, from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 50
  failed: 0
  succeeded: 26
  skipped: 24
  duration: 7s 970ms
```

Under `OnboardDriver`:

```text
  onboards a driver OK
  ───────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ When  OnboardDriver(DriverNumber: 4, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/drivers" (5ms)
          status: 201
    ✓ Then  the response is 201
        ✓ status: 201
    ✓ And   DriverOnboarded is emitted on the Driver stream #Driver
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event           │ values                                                                             │ Verdict │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ DriverOnboarded │ DriverId: #Driver, DriverNumber: 4, OnboardedAt: 2027-01-01T09:00:00.0000000+00:00 │   OK    │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 29ms (steps 5ms)


  refuses a number that is in use OK
  ─────────────────────────────────────────
    ✓ Given the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (17ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ When  OnboardDriver(DriverNumber: 4, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/drivers" (3ms)
          status: 409
    ✓ Then  refused with "There is already a driver 4"
        ✓ reason: There is already a driver 4
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 20ms)


  refuses the second of two at the same instant OK
  ───────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   while the act runs, a concurrent writer appends DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) to Driver #Driver
    ✓ When  OnboardDriver(DriverNumber: 4, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/drivers" (7ms)
          status: 409
    ✓ Then  refused with "There is already a driver 4"
        ✓ reason: There is already a driver 4
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 33ms (steps 7ms)
```

Under `CommissionCab`:

```text
  refuses the second of two at the same instant OK
  ───────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   while the act runs, a concurrent writer appends CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) to Cab #Cab (1ms)
    ✓ When  CommissionCab(CabNumber: 12, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/cabs" (10ms)
          status: 409
    ✓ Then  refused with "There is already a cab 12"
        ✓ reason: There is already a cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 11ms)
```

6. **All 20 as steps.** The lines are the handoff's. `diff --strip-trailing-cr` against them printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  onboards a driver OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 7 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-13.md --base 5544b2fe39b23feb087f7acfa418dcdb3cc0ec30 --against HEAD
docs/handoffs/box-1-pass-13.md at 5544b2f, against docs/handoffs/template.md at 5544b2f
docs/handoffs/box-1-pass-13.md:149: note: same at 89f4ae2: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-1-pass-13.md:150: note: same at 89f4ae2: src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
docs/handoffs/box-1-pass-13.md:151: note: same at 89f4ae2: tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
docs/handoffs/box-1-pass-13.md:152: note: same at 89f4ae2: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
docs/handoffs/box-1-pass-13.md:153: note: same at 89f4ae2: tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
docs/handoffs/box-1-pass-13.md:154: note: same at 89f4ae2: docs/event-model/chapter-1.json
docs/handoffs/box-1-pass-13.md:155: note: same at 89f4ae2: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **The CI workflow.** It passed at `89f4ae2`, the last commit pushed before this Summary: [run 51494551425](https://github.com/erikshafer/CritterCabs/actions/runs/51494551425).

```text
$ gh pr checks 34
build-and-specs	pass	48s	https://github.com/erikshafer/CritterCabs/actions/runs/51494551425/job/159138215409
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
2. A copy of the repo in a temporary folder, outside the repo, was built twice during the review, to print the endpoint's generated code: once as frozen, and once with `[DeduplicatedWithResponse]` on it. No database was used. Nothing from it is in the repo, and it is deleted.
3. The handoff doesn't say how to make the edits in the three files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.

### Spent against projected

- **Wall-clock:** About 3 minutes, from the plan's commit to this report. Projected: 5 to 10.
- **Compute:** As projected, with two more builds of a copy for the review.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The eleven skills took the largest part of it.
- **The record:** One new file, this report, and ten edited ones, in five commits, with one pull request. Projected: two new files and nine edited. `OnboardDriverSpecs.cs` was there already, with its specs pending.
- **Scope:** The 11 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
