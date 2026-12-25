# Box 2 · pass 7 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Apply the handoff's patch to the four files with its command in Git Bash, check their 4 hashes, and commit them.
3. Make the edits in the three docs files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
4. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on Marten's indexes, documents and projections, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 3 to 10 minutes. Box 2's pass 5, the last pass that changed Fleet's code, took about 3 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** One new file, this report, and 7 edited ones, in about four commits on one branch, with one pull request.
- **Scope:** The 8 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `6154b8b`.
- The patch was applied with the handoff's command in Git Bash. It printed nothing and exited 0. The four files were committed as `31119e6`. All 4 hashes matched.
- The three docs files were edited, with 2026-12-24 as the day, and committed as `7e1e8de`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 6 came out as written on the first run, and `handoff-lint`, which is check 7, had no findings. The CI workflow passed on its first run. Check 8 printed one line, which deviation 1 explains. Seven JasperFx AI skills then reviewed the placed code.

## Role

The patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line of the code or the edits looked wrong.

## Context

Nothing in it turned out to be untrue. **This handoff on Windows,** which it calls not tried, works as written. The suite ran once on Erik's PC and took 12.5 seconds.

The races between two starts were not run again. The handoff's numbers for them are from its own trials.

### What the skills found

None of these is a fault in the frozen code, and none changed a file. The first two are what the skill on migrations says. Neither was tried here.

- **An older copy of Fleet can take the index away again.** With Marten's default setting, a service that starts drops any index that its own code does not declare. So if a copy of Fleet from before this pass starts on a database that already has the index, the index goes, and the gap is open until a new copy starts. It matters once Fleet is updated one copy at a time.
- **"It changes nothing" holds when the index is the only change.** Marten makes its changes one statement at a time, and what ran before a failing one stays. The handoff's trial had only the index to add. A database that is further behind could get the other changes first, and then stop at the index.
- **Any number of cabs can have no driver.** Marten makes the index on `CAST(data ->> 'DriverId' as uuid)`, as its printed SQL shows. A cab off shift has no value there, and PostgreSQL never counts two empty values as the same.
- **The end of a shift frees the driver,** since `Apply(ShiftEnded)` empties the cab's `DriverId`.
- **The new spec can't pass on nothing.** It asks for `ThenHandled<StartShift>()` next to `ThenNothingCaused()`, so a start that never reached the cab would fail it.
- **The index adds a little work to each save of a cab.** An index on a field inside the document rules out PostgreSQL's cheapest kind of update. The cab already had two such indexes, so that was so before this pass.

### On JasperFx products

- No new bug or gap was found in the products, so there is no new draft.
- **The JasperFx AI skills don't cover the refusal this fix rests on.** The skill on concurrency errors does not name `DocumentAlreadyExistsException`, which Marten throws when a unique index refuses a save. Among the skills on Erik's PC, only `critterstack-troubleshooting-projections` names it, for rebuilds.
- **They still say nothing of Wolverine's actors.** A search for `UseActors`, `EventSourcedActor`, `[Actor`, `OnCommitFailed` and `WhileActingOn` found none, as in earlier passes. So no skill reviewed `OnCommitFailed`.

## Constraints

- Only the 8 paths of check 1 were touched. No pin moved, and the endpoints, the board file, the canvas, the glossary, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:06:18 | `handoff-lint` | This handoff at `569685c`, and the 4 files at `7e1e8de` | Nothing | No findings, exit 0 |
| 02:06:18 | `marten-advanced-indexes-and-query-optimization` | `Program.cs` | Nothing | The index is declared as it says. What such an index costs on each save |
| 02:06:18 | `critterstack-troubleshooting-concurrency` | `Cab.cs` | Nothing | It does not name the exception that `OnCommitFailed` takes |
| 02:06:18 | `marten-projections-single-stream` | `Cab.cs` | Nothing | The end of a shift empties the driver |
| 02:06:18 | `critterstack-sdd-bobcat-authoring` | `StartShiftSpecs.cs` | Nothing | The new spec also asks that the cab handled the start |
| 02:06:46 | `critterstack-troubleshooting-schema-and-migrations` | `Program.cs`, and the point on a database from before the index | Nothing | An older copy drops the index. Changes are made one statement at a time |
| 02:06:46 | `critterstack-sdd-specs-from-model` | `StartShiftSpecs.cs`, `CabShiftModel.cs` | Nothing | The spec's name in the model and its method agree |
| 02:06:46 | `critterstack-sdd-code-from-specs` | `Cab.cs`, `Program.cs`, against the new spec | Nothing | Nothing. It is for building a slice |

The times are those of the commands that ran beside the skills. These come close and were not used: `critterstack-troubleshooting-projections` and `critterstack-projection-troubleshooting`, which are for projections that fail or fall behind; `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-flat-table`, `marten-projections-event-enrichment` and `marten-projections-raise-side-effects`, which are for kinds of projection that this pass does not touch; and `critterstack-sdd-event-model-import`, since nothing was imported.

## Summary

**One driver can no longer be on shift in two cabs.** When two starts of one driver both pass the endpoint's check, a unique index on the driver lets one cab save its start, and the other ignores it. Start a shift has its 15th spec, which shows this. All 4 hashes match, the build has no warnings, 76 tests pass, none fail, and chapter 2's 134 specs are still pending. The handoff worked on Windows as written.

One check did not come out as written, and it is not about this pass's work: `git status` lists pass 6's saved test runs, which were left in place (deviation 1).

The review found one thing for later: a copy of Fleet from before this pass, started on the same database, would remove the index again. That is what the JasperFx skill on migrations says, and it was not tried.

### Verified

`BASE` is `569685c2eb74a78a671920e742daba70c2f0a3c4`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `7e1e8de`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 8 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-7-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

2. **The hashes.** All 4 match.

```text
$ sha256sum src/CritterCabs.Fleet/Features/CabShift/Cab.cs src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs src/CritterCabs.Fleet/Program.cs tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
7b72ac7ffa7941618390333e19e2a351a46360a73fcd2755c22b85d154af217a *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
94daf9d474d8f93044e245d412966e5368479d8ac80d2e6749352bea5a9ea453 *src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
9939d62b74efe72c82d12a2c04cb12e805fc144a4bc340c62cc84d7bc1bc38e2 *src/CritterCabs.Fleet/Program.cs
48309dcdf8c41ac967043b5d66b8e809bc0d9637bfd893d2e08587e33ca952ea *tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

3. **The edits.** The handoff's 19 lines, in its order, with the day in place of `DATE`. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 60 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 has built what it set out to, and closes next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 has built what it set out to, and closes next. [The state page](docs/state.md) says where it stands today.
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Twelve specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the other two were written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
-- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
+- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one. The index on the driver, below, relies on that, and a later unique index on the cab would be ignored in the same way.
-- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill.
+- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill. The cab ignores the second start when both are for it. When they are for two cabs, the next point holds.
+- **One driver, one cab, as built.** Two starts of one driver in two cabs can both pass the check. Until the fix, both cabs then recorded a shift: 40 of 40 drivers with one copy of Fleet, for starts sent at the same instant, and 23 of 40 with two. Now a unique index on the driver in the cab's inline snapshot stops the second, as the terminal's does, and that cab ignores its start. In 320 such races, on one copy and on two, no driver was on shift in two cabs. The loser was answered 202, so it learns nothing until it sends something: its first position is refused with "Cab 12 has no such shift", and its start sent again with "Driver 4 is on shift in cab 7". Each start that the index stops costs six errors in the log and an empty event in the store.
+- **A database from before that index.** When a driver is on shift in two cabs in it, the index can't be made, and Fleet stops at start with "could not create unique index". It changes nothing. The error doesn't name the driver, but this does: `select data->>'DriverId', count(*) from fleet.mt_doc_cab where data->>'DriverId' is not null group by 1 having count(*) > 1`. Run the code from before the index once more and end one of the two shifts. After that the new code starts, as it did in a trial.
-Box 2: seven sessions, five spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, six spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-A slice is counted as one session, and so is the ride's model. The two that are left could connect the two services.
+A slice is counted as one session, and so are the ride's model and the fix of one driver in two cabs. The one that is left could begin to connect the two services.
+| 2 | 6 | 2026-12-24 | One driver, one cab: a gap in Start a shift that the review of the decisions had found, closed with one more spec |
-| What a terminal does when a position is refused because the cab has not recorded its start yet. It has to send the position again, and it needs a limit. The refusal reads the same as one for a wrong shift, and as one for a start that was answered 202 and then ignored by the cab, where sending again never helps. After a copy of Fleet was killed, the wait was up to 54 seconds | The first program that starts a shift, such as a terminal or a simulator |
+| What a terminal does when a position is refused because the cab has not recorded its start yet. It has to send the position again, and it needs a limit. The refusal reads the same as one for a wrong shift, and as one for a start that was answered 202 and then ignored by the cab, where sending the position again never helps. Sending the start again tells: when another cab has the driver, it is refused with that cab's number, as it was in 134 of 134 tries. But it is a real start. Once the other cab's shift is over, it is taken. After a copy of Fleet was killed, the wait was up to 54 seconds | The first program that starts a shift, such as a terminal or a simulator |
-| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead. A database with shifts from before the office's board needs `projections rebuild` once, or the board leaves those cabs out | Fleet first runs outside its specs, as with Aspire |
+| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead. A database with shifts from before the office's board needs `projections rebuild` once, or the board leaves those cabs out. One in which a driver is on shift in two cabs stops Fleet at start, and `docs/event-model/README.md` says what to do then. Started with `--urls`, Fleet ends with exit code 0 even so, and whatever runs it takes that for a clean end | Fleet first runs outside its specs, as with Aspire |
```

4. **The build.** No warnings, no errors.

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

Time Elapsed 00:00:05.93
$ echo $?
0
```

5. **The tests.** 210 in all: 76 passed, 134 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+1/x0/?60] (660ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+75/x0/?74] (12s 260ms)

  total: 210
  failed: 0
  succeeded: 76
  skipped: 134
  duration: 12s 499ms
```

The new spec, under `StartShift` in `$S/specs.txt`:

```text
  ignores a driver who got past the check OK
  ─────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, TerminalInstalled (4ms)
╭───┬───────────────────┬────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                             │
├───┼───────────────────┼────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00      │
│ 2 │ TerminalInstalled │ CabId: #Cab, TerminalId: #Terminal, InstalledAt: 2027-01-01T09:05:00.0000000+00:00 │
╰───┴───────────────────┴────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the Driver stream has already recorded DriverOnboarded(DriverId: #Driver, DriverNumber: 4, OnboardedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   Cab #Cab2 has already recorded CabCommissioned, TerminalInstalled, ShiftStarted (3ms)
╭───┬───────────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event             │ values                                                                                                           │
├───┼───────────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned   │ CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                    │
│ 2 │ TerminalInstalled │ CabId: #Cab2, TerminalId: #Terminal2, InstalledAt: 2027-01-01T09:05:00.0000000+00:00                             │
│ 3 │ ShiftStarted      │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:     │
│   │                   │ 2027-01-04T06:00:00.0000000+00:00                                                                                │
╰───┴───────────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:00
    ✓ When  StartShift is received (8ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ StartShift │ CabId: #Cab, ShiftId: #Shift2, DriverId: #Driver, TerminalId: #Terminal, Zone: "Harbour", SentAt:                       │
│   │            │ 2027-01-04T07:00:00.0000000+00:00                                                                                       │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  StartShift is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 46ms (steps 19ms)
```

6. **The steps.** All 61 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ends a shift whose last position has a later time OK
  ends the shift OK
  ends the shift after the cab lost its ride OK
  ends the shift once the ride is over OK
  ends the shift while an offer is open OK
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an end that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  leaves out a cab released after its shift OK
  leaves out a cab whose shift ended OK
  leaves the next shift alone OK
  lets the office end a shift OK
  lists each cab on shift OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses an end while the cab has a ride OK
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
  takes an end whose time is too far ahead OK
```

7. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-7.md --base BASE --against HEAD
docs/handoffs/box-2-pass-7.md at 569685c, against docs/handoffs/template.md at 569685c
docs/handoffs/box-2-pass-7.md:159: note: same at 7e1e8de: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-2-pass-7.md:160: note: same at 7e1e8de: src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
docs/handoffs/box-2-pass-7.md:161: note: same at 7e1e8de: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-2-pass-7.md:162: note: same at 7e1e8de: tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
No findings.
$ echo $?
0
```

8. **The working tree.** One line, where the handoff has none. It is not this pass's work: deviation 1 says what it is. Without that folder, nothing is printed.

```text
$ git status --porcelain
?? .claude/skills/expert-review/
$ git status --porcelain -- . ':!.claude/skills/expert-review'
```

9. **CI.** [Run 51706710214](https://github.com/erikshafer/CritterCabs/actions/runs/51706710214) passed at `7e1e8de`, the last commit pushed before this Summary was written. It too had 76 passed, 134 skipped and none failed.

### Deviations

1. **`git status --porcelain` prints one line, not nothing.** Erik's checkout holds 76 saved test files of the `expert-review` skill, from pass 6. Only the `.gitignore` on pass 6's branch hides them, so they show on this one. They are needed, so they were not deleted, and git was not told to hide them. None is in a commit here, and all 76 are still there.
2. **The branch was pushed and the pull request opened while `handoff-lint` ran,** not after it, as the plan had it. The handoff leaves the order open. CI could start sooner that way.
3. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
4. **One command more than the handoff names.** `db-dump` printed the SQL that Marten would run, to see the new index as PostgreSQL gets it. It wrote to the temporary folder and used no database. The first try, without the name of one of Fleet's two databases, exited 1 and wrote nothing.

### Spent against projected

- **Wall-clock:** About 3 minutes, from the plan's commit to this report. Projected: 3 to 10.
- **Compute:** As projected, with the two short runs of deviation 4 more.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The seven JasperFx skills took the largest part of it.
- **The record:** One new file, this report, and 7 edited ones, in four commits, with one pull request, as projected.
- **Scope:** The 8 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
