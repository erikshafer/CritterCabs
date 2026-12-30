# Box 7 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the three files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its two files with its command, check all five hashes, and commit the two.
4. Make the edits in the four docs files from the handoff's own lines, with the day from PowerShell's Central Standard Time, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 20 minutes. Pass 1 of this box, revised, the last like pass, took about 6. This one's suite is about a minute longer, and this session is new to the code.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None in the pass, since Docker is running. The merge needs his yes, since this pass works around a gap in Wolverine.
- **Context and tokens:** One new session, inside one context window.
- **The record:** 4 new files, the three from the appendices and this report, and 6 edited ones, in five or six commits on one branch, with one pull request.
- **Scope:** The 10 paths of check 1.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `a9e3b39`.
- The three files were placed with the handoff's command in Git Bash and committed as `6de794d`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All five hashes matched, and its two files were committed as `7580163`.
- The four docs files were edited, with 2026-12-29 as the day, taken from PowerShell's Central Standard Time, and committed as `359d68b`. Every line to be replaced was there word for word, once.
- Checks 1 to 7 came out as written on the first run. The suite ran once.
- Check 8 came out as written on its second run. The first was stopped by a mistake of the pass, as deviation 1 says.
- The placed code was reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**Both new tests passed in the one run of the suite.** `The_cabs_go_on_within_15_seconds_when_the_leader_hangs` took 9.0 seconds, and `Only_a_leader_that_is_silent_for_5_seconds_loses_its_lock` 10.1. The test in which a copy dies, which now runs after the first of them in the same company, took 8.6.

Nothing in the handoff turned out not to be true. Its trials on Linux, the freeze by hand, the runs with PostgreSQL away and the planted faults were not repeated, and the numbers for them are its own.

### The run by hand

It had 57 rides: 51 dropped off and 6 cancelled. All 20 terminals kept their first stream. No copy of Fleet hung or was killed in it. In both copies' logs `LeaderWatch` said nothing, so it ended no connection. Dispatch's log has no question or offer that failed to get through to Fleet.

### What the review found

No fault. While the simulator's first run was under way, PostgreSQL was asked six times in about 12 seconds who has a connection with the name that `LeaderWatch` looks for:

| Database | Connections with that name | With the lock | Silent for, at most |
|---|---|---|---|
| Fleet's | 2, one for each copy | 1 | 0.9 seconds |
| Dispatch's | 1 | 1 | 9.9 seconds |
| The console's | 1 | 1 | 8.6 seconds |

So a leader of Fleet that is well is far from the 5 seconds, and only the check on the database's name spares the other two, as the handoff says. The connections on which Fleet's copies listen for messages are silent for much longer, and have another name.

### On JasperFx products

No new finding. The known one stays, that a leader which hangs keeps its lock, and this pass works around it on Erik's yes.

## Constraints

- Only the 10 paths of check 1 were touched. No pin moved, and the slices, the specs, the contracts, Dispatch, the simulator, the board files, the canvas, the glossary, the charter, the cut list, the rulings, the CI workflow, `spikes/`, `AGENTS.md` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Only the AppHosts that the pass started were stopped. After the second, the containers, volumes and networks were the same as before the pass, and none of the company's processes was left.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:46:32 | `handoff-lint` | This handoff at `881cc80`, and the 5 files at `359d68b` | Nothing | No findings, exit 0 |
| 02:47:08 | `marten-advanced-load-distribution` | `LeaderWatch.cs`, `Program.cs` of Fleet | Nothing | Kept privately |
| 02:47:08 | `wolverine-testing-with-aspire` | `WholeCompany.cs`, `HungCopy.cs` | Nothing | Kept privately |
| 02:47:08 | `wolverine-handlers-actors` | `LeaderWatch.cs`, `Program.cs` of Fleet | Nothing | Kept privately |

`wolverine-handlers-actors` was read only in its lines on nodes. These come close and were not used: `marten-advanced-async-daemon-deep-dive`, `wolverine-messaging-endpoint-modes`, `wolverine-integrations-aspire`, `wolverine-testing-integration` and `wolverine-testing-with-tunit`.

## Summary

**The cabs of a copy of Fleet that hangs go to the other copy, also when it is the leader, and every check of this pass is green on Erik's PC.** All five hashes match, the build has no warnings, and all 422 tests pass, with none skipped. In the box's own test the leader stands still while twelve cabs have a ride, and they go on within 15 seconds. The simulator's day of 60 seconds ended with every ride over. Box 7's good state 2 is met, and nothing stopped the pass.

This works around a gap in Wolverine, so it merges only on Erik's yes that names this pull request. The review found no fault.

### Verified

`BASE` is `881cc8094780a507743fc3005c6ea867b0494c3b`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `359d68b`. `$S` is a temporary folder outside the repo.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 10 the handoff names, and nothing else.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-7-pass-2-report.md
docs/open-items.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/HungCopy.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/SilentLeader.cs
```

2. **The hashes.** All five match. `diff --strip-trailing-cr` against the handoff's list, with the `*` taken out, printed nothing.

```text
$ sha256sum <the 5 files>
977109b20831a266a6eb1762a84a187bf7ab4dfdad492364e67fa6c1d879e006 *src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs
79bf532ed61391ffe0c0636f7c197f1dc640c75a0df951b888a942bf02121002 *tests/CritterCabs.Fleet.Specs/SilentLeader.cs
2dab807a2f589d9ae32d9bdf1a99a7c669d14bb76935d04ba5814f58dc317b31 *tests/CritterCabs.EndToEnd.Specs/HungCopy.cs
9a243bc73fe4b0f38bc7f59b41e285103b460f0d98c37d1bdb1af3257d090254 *src/CritterCabs.Fleet/Program.cs
f78a6410e628a7c4b99e9ce0908131f4d8f08b3ea5d828f3f53016f3be86ec15 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

3. **The edits.** The handoff's lines with the day in place of `DATE`, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two, and its cabs after about 5. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, lets the copy of Fleet that hands out the cabs hang there, and kills one while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+- **When it is the copy that hands out the cabs,** the leader, its cabs would wait until it goes on or ends. It holds a lock in PostgreSQL for as long as its process keeps the connection open, and nobody else can lead meanwhile. So each copy looks every second whether the leader has said something on that connection, as it does every second when it is well. After 5 seconds of silence it ends the connection, and the other copy leads and takes the cabs. `LeaderWatch` in Fleet does that, until Wolverine does it by itself. In the trials the cabs had moved after 4.5 to 5.4 seconds.
-- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). That doesn't help the cabs of a leader that hangs, as the next item says. The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. When no copy of Fleet runs, a call took 5 seconds to fail and still does, since Aspire's proxy takes the connection and says nothing. Only on Windows and without that proxy does it take longer than it did: 5 seconds, where it was 2 at `127.0.0.1` and 4 at `localhost`, since Windows is that slow to refuse a connection. 20 cabs make about 3 a second. Tried on 2026-12-29.
-- **The cabs of a copy that hangs move to the other after 5 seconds, unless it is the leader.** The leader keeps its lock in PostgreSQL for as long as its process is there, also while it stands still. The other copy counts it as dead, but only a leader hands out slots, so its cabs waited for all of the 20 seconds that it was stopped. Once such a process ends, the other copy takes over as after any kill. Tried on 2026-12-27, on WolverineFx 7.4.2.
+- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). Its cabs go to the other copy since pass 2, also when it is the leader (`LeaderWatch`). The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. When no copy of Fleet runs, a call took 5 seconds to fail and still does, since Aspire's proxy takes the connection and says nothing. Only on Windows and without that proxy does it take longer than it did: 5 seconds, where it was 2 at `127.0.0.1` and 4 at `localhost`, since Windows is that slow to refuse a connection. 20 cabs make about 3 a second. Tried on 2026-12-29.
+- **After PostgreSQL was away, the copy that hands out the cabs is replaced, though it doesn't hang.** Its connections are broken by then, so for more than 5 seconds it says nothing on the one that holds its lock, and `LeaderWatch` ends that. The next leader can be either copy. PostgreSQL was paused twice for 10 seconds in a run with 101 rides. All of them ended, no offer came twice, and there was no dead letter. So it was in two more such runs, with 175 rides, each with a rule that was to spare such a leader. Neither rule did, so the code has none. Tried on 2026-12-29.
-| The end-to-end tests start the AppHost twice at the same time, once for the simulator's test and once for all others, and each time Aspire builds the company first. The two builds can clash over a file of the console, `rbcswa.dswa.cache.json`, which is then "being used by another process". The tests of one of the two fail before they start. It was seen once in eight runs of the suite on 2026-12-29, in a clone that had just been built for the first time, with a second suite beside it | The next handoff that adds a test which starts the AppHost, or the second time it is seen |
+| `LeaderWatch.cs` in Fleet, which is there only since a leader that hangs keeps its lock. It knows the lock's connection by the name that Wolverine gives it, `wolverine-advisory-lock:`. With another name `The_cabs_go_on_within_15_seconds_when_the_leader_hangs` fails. Two of its rules have no test that fails when they break. It leaves the locks of other databases alone, as Dispatch's and the console's, whose holders are well and silent for about 10 seconds at a time. And it looks every second | A pin on a WolverineFx that ends the lock of a silent leader by itself: take it out |
+| WolverineFx 7.5, which is not out yet, gives each slot a lock of its own in PostgreSQL, by default. A copy that hangs keeps those, so none of its cabs would move, whether it is the leader or not. Its docs call that a deliberate trade, since no two copies then ever read one slot. Tried on 2026-12-29 with the same setting on 7.4.3: 21 of 33 offers made while a copy stood still never got to a cab, and the test of the row above fails | The move of the pin to 7.5 or later: Erik rules whether to turn it off, with `opts.Durability.FenceExclusiveDatabaseQueueListeners = false` in Fleet |
-Box 7: two sessions at most, one spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
+Box 7: two sessions at most, both spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
-2. The leader: the cabs of a copy that hangs take messages again within 15 seconds, also when it is the one that hands out the cabs. How is ruled when this session starts, by a mend in Wolverine or by a workaround in Fleet.
+2. The leader: the cabs of a copy that hangs take messages again within 15 seconds, also when it is the one that hands out the cabs. A small service in Fleet ends the lock of a leader that is silent, until Wolverine does. Met on 2026-12-29.
-There is no spare session, and the work can stop after the first. The run of 10 minutes comes at the box's close, with an expert review and a retrospective.
+Both sessions are spent, and there is no spare one. The run of 10 minutes comes at the box's close, with an expert review and a retrospective.
+| 7 | 2 | 2026-12-29 | The leader: the cabs of a copy of Fleet that hangs go to the other after about 5 seconds, also when it is the one that hands out the cabs, and a test shows it: good state 2 |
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
  CritterCabs.Simulator -> C:\Code\CritterCabs\src\CritterCabs.Simulator\bin\Debug\net11.0\CritterCabs.Simulator.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:03.29
$ echo $?
0
```

5. **The tests.** 422 in all, and all passed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

Its summary:

```text
Test run summary: Passed!
  total: 422
  failed: 0
  succeeded: 422
  skipped: 0
  duration: 2m 53s 606ms
```

6. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-7-pass-2.md --base BASE --against HEAD
docs/handoffs/box-7-pass-2.md at 881cc80, against docs/handoffs/template.md at 881cc80
docs/handoffs/box-7-pass-2.md:384: note: same at 359d68b: src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs
docs/handoffs/box-7-pass-2.md:385: note: same at 359d68b: tests/CritterCabs.Fleet.Specs/SilentLeader.cs
docs/handoffs/box-7-pass-2.md:386: note: same at 359d68b: tests/CritterCabs.EndToEnd.Specs/HungCopy.cs
docs/handoffs/box-7-pass-2.md:387: note: same at 359d68b: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-7-pass-2.md:388: note: same at 359d68b: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
No findings.
$ echo $?
0
```

7. **The working tree.** Clean, at `359d68b` and again after the report's commit.

```text
$ git status --porcelain
```

8. **The simulator.** This is its second run, as deviation 1 says. It was started with the handoff's command, not with a press on the button. The log was read with `logs simulator`, which breaks its lines at the width of the console.

```text
$ dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo
Scanning for running AppHosts...
Starting resource 'simulator'...
✅ Resource 'simulator' started successfully.
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- logs simulator --non-interactive --nologo
...
[simulator] 00:01:47  == 57 rides: 0 looking for a cab, 0 on the way, 0 on board, 51 dropped off, 6 cancelled, 0 with no cab found. The drivers: 55 yes, 20 no,
2 no answer. 20 streams opened
[simulator] 00:01:47  == From the request to a cab: 3.2 seconds as the median, 75.4 at most
[simulator] 00:01:47  == From the yes to the address: 0.0 seconds as the median, 0.4 at most
[simulator] 00:01:47  == Refused 6 times: There is no such terminal
[simulator] 00:01:47  All is well: every ride has ended, and every driver is home
```

9. **CI.** Run [52665155613](https://github.com/erikshafer/CritterCabs/actions/runs/52665155613) at `359d68b`, the last commit pushed before this Summary was written, on Linux: its check `build-and-specs` passed in 3 minutes 48 seconds, with `total: 422` and `failed: 0`.
10. **The report** has this handoff's four headings, and then the Summary with its three.
11. **The pull request** is [erikshafer/CritterCabs#105](https://github.com/erikshafer/CritterCabs/pull/105), from the branch to `main`.

### Deviations

1. Check 8 ran twice. In the first run the pass's own command took a line in the middle of the simulator's log for its last, and the AppHost was stopped after about 10 seconds of the simulator's day. That run had no verdict and shows nothing for the check. The second ran to its end, with nothing changed between them.
2. The AppHost was stopped with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`, not with Ctrl+C, which could not be sent to a run in the background. It ended with exit code 0. The handoff names both ways.
3. The simulator's log was read with Aspire's command line, not on the dashboard's page.
4. The suite ran with `BOBCAT_SPEC_CONSOLE_FILE` set, as in the last pass, so that the specs' steps went to a file outside the repo.
5. The pull request was opened while check 5 was running, so that CI could start. The JasperFx AI skills were read while check 8 ran, after checks 1 to 7.
6. The review also asked the PostgreSQL of the simulator's first run for its connections, which the handoff doesn't name. It only read.

### Spent against projected

- **Wall-clock:** About 9 minutes from the plan's commit to this report, against 10 to 20.
- **Compute:** One run of the AppHost more than projected, for deviation 1. Else as projected: one build, one run of the suite, one run of the script, and short CI runs.
- **Erik's attention:** None so far, as projected. The merge needs his yes.
- **Context and tokens:** One new session, inside one context window, as projected.
- **The record:** 4 new files and 6 edited ones, in five commits on one branch, with one pull request, as projected.
- **Scope:** The 10 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
