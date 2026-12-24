# Box 1 · pass 12 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A to F with the handoff's command in Git Bash, check the 6 hashes, and commit them.
3. Make the edits in the three files from the handoff's own lines, with 2026-12-23 as the day. Compare the changed lines with the handoff's, and commit them.
4. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on HTTP endpoints, Marten's event streams, projections and indexes, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 10 minutes. Pass 11, the last like pass, took about 4 minutes from the plan's commit to its report, with more files and more skills.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Two new files, seven edited ones and this report, in about four commits on one branch, with one pull request.
- **Scope:** The 10 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `5729bc6`.
- Appendices A to F were placed with the handoff's command in Git Bash. All 6 hashes matched, and the files were committed as `55823f8`.
- The three files were edited, with 2026-12-23 as the day, and committed as `4185984`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 and check 8 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Ten JasperFx AI skills then reviewed the placed code.

## Role

The appendices and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

**One statement in it turned out not to be true.** "The tests that are not specs" says that a spec, with its one act, can't show two commissions at the same instant. On WolverineFx.Bobcat 7.4.2 it can, for two: `WhileActingOn<Cab>(id, events)` has another writer save a cab between the endpoint's look and its save. In a copy outside the repo, one such spec passed: it got the 409 and "There is already a cab 12" from `OnCommitFailed`. With `OnCommitFailed` taken out it failed, with a 500. So that path can be a spec that hits it every time. The model would need that spec first, since the audit fails for one it does not have. `CabNumbers` still shows what this does not: eight real posts, and one cab saved. Nothing was changed for this. It is for Erik to weigh, also for Onboard a driver, which has the same shape.

**This handoff on Windows,** which it calls untried, works as written. The suite took 8.2 seconds on Erik's PC.

### What the skills found

None of these is a fault in the frozen code, and none changed a file.

- **The save comes before the answer.** Wolverine's generated code for the endpoint, printed with `codegen-preview`, saves first and only then writes the 201. When the save fails on the index, it drops what the outbox held and writes the 409. So the handoff's account of both is right.
- **The look uses the index too.** Marten's SQL for the look and the unique index have the same expression, and PostgreSQL's plan for it, with sequential scans turned off for the test, was an index scan on `mt_doc_cab_uidx_cab_number`.
- **`OnCommitFailed` answers for any unique clash in that save,** not only for the number, since the exception is the same for all. Today the number is the only one that can clash, as the cab's id is new each time. A slice whose save can clash on two indexes has to tell them apart.
- **The index makes each save of a cab a little dearer.** By the skill on indexes, PostgreSQL can't use its cheap in-place update on a document with a computed index. For one company's cabs that is small.
- **The skills would return `CreationResponse`,** and prefer it to ASP.NET Core's `Created`. The handoff's finding on its `Location` header is the reason not to.

### On JasperFx products

- No new bug was found in Wolverine, Marten or Bobcat, so there is no new draft. The handoff's finding on `CreationResponse` was not tried again here.
- **A gap in the JasperFx AI skills, as installed on Erik's PC:** none of the Wolverine, Marten, Polecat, Fisher or Critter Stack skills mentions `OnCommitFailed`. The one that names `DocumentAlreadyExistsException` does so for a rebuild, and not for a unique index. So the way this slice refuses the second of two is in none of them.

## Constraints

- Only the 10 paths of check 1 were touched. No pin moved.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 00:10:02 | `handoff-lint` | This handoff at `07faea6`, and the 6 files at `4185984` | Nothing | No findings, exit 0 |
| 00:10:20 | `wolverine-http-marten-integration` | `CommissionCab.cs` | Nothing | It would return `CreationResponse` |
| 00:10:20 | `critterstack-troubleshooting-concurrency` | `CommissionCab.cs`, `Program.cs` | Nothing | Nothing. A unique clash is not in its family of exceptions |
| 00:10:20 | `marten-advanced-indexes-and-query-optimization` | `Program.cs`, `CommissionCab.cs` | Nothing | The cost of a computed index on each save |
| 00:10:20 | `marten-aggregate-handler-workflow` | `CommissionCab.cs` | Nothing | Nothing more. Its command prints the endpoint's generated code |
| 00:10:20 | `marten-projections-single-stream` | `Program.cs`, with `Cab.cs` | Nothing | Nothing |
| 00:10:20 | `wolverine-http-fundamentals` | `CommissionCab.cs`, `StartShift.cs` | Nothing | It prefers `CreationResponse`, and allows `Created` where that does not fit |
| 00:10:20 | `critterstack-sdd-bobcat-authoring` | `CommissionCabSpecs.cs`, `CabNumbers.cs`, `EveryEndpoint.cs` | Nothing | `WhileActing`, and from it the spec tried in the copy |
| 00:10:20 | `critterstack-sdd-specs-from-model` | `CommissionCabSpecs.cs` | Nothing | It lists a concurrent writer among the cases worth a spec |
| 00:10:51 | `critterstack-sdd-code-from-specs` | `CommissionCab.cs`, against the 2 specs | Nothing | Nothing more |
| 00:10:51 | `critterstack-troubleshooting-stream-identity` | `CommissionCab.cs` | Nothing | Nothing. The cab's id is new each time, so its stream can't clash |

The eight at 00:10:20 were loaded together, and the two at 00:10:51 too. These come close and were not used:

- `critterstack-troubleshooting-projections` and `wolverine-http-hybrid-handlers` were only searched, for `DocumentAlreadyExistsException` and for `Created`.
- `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-event-enrichment`, `marten-projections-flat-table`, `marten-projections-raise-side-effects`, `marten-advanced-cross-stream-operations`, `marten-advanced-dynamic-consistency-boundary`, `marten-advanced-async-daemon-deep-dive` and `marten-event-subscriptions` are about kinds of projections and event work that this slice does not have.
- `wolverine-http-sagas` is about sagas, and `critterstack-sdd-event-model-import` is about the import.
- `wolverine-testing-alba`, `wolverine-testing-integration`, `wolverine-testing-integration-marten`, `wolverine-testing-with-tunit` and `marten-integration-testing` are about tests that are not Bobcat specs. They come close to `CabNumbers.cs` and `EveryEndpoint.cs`.
- `wolverine-troubleshooting-http` starts from an error, and there was none.

## Summary

Commission a cab is built. Its 2 specs pass on Erik's PC and on CI, with the 14 of Start a shift and the three tests that came with it. The other 26 specs stay pending. All 6 hashes match, the build has no warnings, and no check stopped the pass.

The review found no fault in the code. One statement in the handoff is not true, under Context: Bobcat can show two commissions at the same instant in a spec, with `WhileActingOn`. A trial of it outside the repo passed, and it failed once `OnCommitFailed` was taken out. Whether the model gets that spec is for Erik to weigh. No new bug was found in a JasperFx product, but none of the JasperFx AI skills searched covers `OnCommitFailed`.

### Verified

`BASE` is `07faea6fe090b42f81bc91f0ebc95aeefdf99542`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `4185984`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

1. **The paths.** The 10 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only 07faea6fe090b42f81bc91f0ebc95aeefdf99542...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-1-pass-12-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CabNumbers.cs
tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

2. **The hashes.** All 6 are the handoff's.

```text
$ sha256sum src/CritterCabs.Fleet/Program.cs src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs src/CritterCabs.Fleet/Features/CabShift/StartShift.cs tests/CritterCabs.Fleet.Specs/CabNumbers.cs tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
7b779ba2fbe8f3510bd22f039dc47882e9573257aec779a33d3aad099f3b9a0b *src/CritterCabs.Fleet/Program.cs
5baf56a80b4c3c29914345ff33a77f3e808dc4eaa84814c965324608ca9e2f90 *src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
702ce8365548a3e4ffcc61eae0d9d6dbb9e510458ffe67db85e66d41fbced303 *src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
4be5e2cfabdfccb162388ae0177e51214d83e46107d2ad6e88cbc68673dcb085 *tests/CritterCabs.Fleet.Specs/CabNumbers.cs
b2273f7019d7c5b1837f31209dba96c89bbc531c4cbe775af1fecad39a4f11ce *tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
29114cb77cb76c69cffda4c14297676a8061df04b41a3ce2f2872b665411aec4 *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. **The edits.** The handoff's lines with 2026-12-23 as the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 07faea6fe090b42f81bc91f0ebc95aeefdf99542...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. The first slice, Start a shift, is built in Fleet, and its 14 specs pass. The chapter's other 28 are pending. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Two slices are built in Fleet, Start a shift and Commission a cab, and their 16 specs pass. The chapter's other 26 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which starts a cab's shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab and starts its shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-- **Numbers in use.** A unique index on the cab's inline snapshot refuses a second cab with the same number. On Marten 10.6.0 alone, one number sent 8 times at the same instant saved one cab in each of 25 rounds, and the others got a `DocumentAlreadyExistsException`. It was not tried with Wolverine. To refuse in the same call, the endpoint has to write `CabCommissioned` itself, and not send it to the cab's mailbox. The same goes for a driver.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver has the same shape. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-Box 1: seven sessions, five spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, six spent. Deliverable: chapter 1's first slice built, with its specs green.
+| 1 | 6 | 2026-12-23 | The second slice, Commission a cab, built with its 2 specs green |
-| Whether the unique indexes on a cab's number and on its terminal hold in Fleet as they did on Marten alone, and what the cab does when two installs of one terminal clash | The handoff for Commission a cab, and the one for Install a terminal |
+| Whether a unique index on a cab's terminal holds in Fleet as it did on Marten alone, and what the cab does when two installs of one terminal clash. The one on its number holds | The handoff for Install a terminal |
+| How the office learns a cab's id when the answer to its commission is lost. The same number sent again is refused, and no view shows a cab that has never been on shift | The handoff for Install a terminal, which needs the id |
-| 1, a cab's shift | Commission a cab | Handed off |
+| 1, a cab's shift | Commission a cab | Green |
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

Time Elapsed 00:00:01.78
$ echo $?
0
```

5. **The specs.** 47 in all, 21 passed, 26 skipped and none failed. The summary, and then the text of the slice's 2 specs from the first file:

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
Test run summary: Passed!
  total: 47
  failed: 0
  succeeded: 21
  skipped: 26
  duration: 8s 235ms
```

```text
  commissions a cab OK
  ───────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ When  CommissionCab(CabNumber: 12, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/cabs" (81ms)
          status: 201
    ✓ Then  the response is 201 (2ms)
        ✓ status: 201
    ✓ And   CabCommissioned is emitted on the Cab stream #Cab (7ms)
╭───┬─────────────────┬───────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event           │ values                                                                        │ Verdict │
├───┼─────────────────┼───────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00 │   OK    │
╰───┴─────────────────┴───────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 134ms (steps 90ms)


  refuses a number that is in use OK
  ─────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (16ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ When  CommissionCab(CabNumber: 12, SentAt: 2027-01-01T09:00:00.0000000+00:00) is posted to "/cabs" (3ms)
          status: 409
    ✓ Then  refused with "There is already a cab 12" (1ms)
        ✓ reason: There is already a cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 51ms (steps 20ms)
```

6. **All 16 as steps.** The lines are the handoff's. `diff --strip-trailing-cr` against them printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  starts a shift OK
  starts the next shift OK
```

7. **`handoff-lint`.** `same at` for each of the 6 files, and no findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-12.md --base 07faea6fe090b42f81bc91f0ebc95aeefdf99542 --against HEAD
docs/handoffs/box-1-pass-12.md at 07faea6, against docs/handoffs/template.md at 07faea6
docs/handoffs/box-1-pass-12.md:78: note: same at 4185984: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-1-pass-12.md:79: note: same at 4185984: src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
docs/handoffs/box-1-pass-12.md:80: note: same at 4185984: src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
docs/handoffs/box-1-pass-12.md:81: note: same at 4185984: tests/CritterCabs.Fleet.Specs/CabNumbers.cs
docs/handoffs/box-1-pass-12.md:82: note: same at 4185984: tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
docs/handoffs/box-1-pass-12.md:83: note: same at 4185984: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
No findings.
$ echo $?
0
```

8. **A clean tree.** The command printed nothing.

```text
$ git status --porcelain
```

9. **The CI workflow.** It passed at `4185984`, the last commit pushed before this Summary: [run 51470413646](https://github.com/erikshafer/CritterCabs/actions/runs/51470413646).

```text
$ gh pr checks 32
build-and-specs	pass	47s	https://github.com/erikshafer/CritterCabs/actions/runs/51470413646/job/159057856822
```

### Deviations

1. The branch was pushed and the pull request opened with a placeholder body after check 8 and before the review, so that CI ran in the meantime.
2. A copy of the repo in a temporary folder, outside the repo, was built and run during the review: once to print the endpoint's generated code, once to read the index and the look's SQL and plan, and twice with the spec on two commissions at the same instant, the second time without `OnCommitFailed`. Nothing from it is in the repo.
3. The handoff doesn't say how to make the edits in the three files. A throwaway Python script outside the repo made them from the handoff's own lines, and would have stopped if a line to be replaced was not there exactly once.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 5 to 10.
- **Compute:** As projected, with four more builds of a copy, three more PostgreSQL containers and four more short runs, for the review.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The ten skills took the largest part of it.
- **The record:** Two new files, seven edited ones and this report, as projected, in four commits, with one pull request.
- **Scope:** The 10 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
