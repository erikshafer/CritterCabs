# Box 7 · pass 1, revised — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the two files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its two files with its command, check all four hashes, and commit the two.
4. Make the edits in the four docs files from the handoff's own lines, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 7 to 15 minutes. The first run of this pass took about 5 minutes and stopped at check 5. Box 6's pass 2, the last like pass that ran to its end, took about 7.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None in the pass, since Docker is running. The merge needs none either, if the look-over finds that the five conditions hold.
- **Context and tokens:** The same session as the first run and the rehearsal, inside one context window.
- **The record:** 3 new files, the two from the appendices and this report, and 6 edited ones, in five or six commits on one branch, with one pull request.
- **Scope:** The 9 paths of check 1.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `30b8389`.
- The two files were placed with the handoff's command in Git Bash and committed as `0939c01`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All four hashes matched, and its two files were committed as `7cbb29c`.
- The four docs files were edited, with 2026-12-29 as the day, and committed as `2a72672`. Every line to be replaced was there word for word, once.
- Checks 1 to 9 came out as written on the first run. The suite ran once.
- The placed code was reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The test that stopped the first run passes on Windows now,** and so does the new one beside it. The suite took 1 minute 34 seconds on Erik's PC.

Nothing in the handoff turned out not to be true. Its trials on Linux, the runs of the whole company with a copy that stood still and the planted faults were not repeated, and the numbers for them are its own. This session had also carried out the rehearsal on this PC that the handoff names. It ran in clones outside the repo, which are gone, and nothing of it is in this branch.

### The run by hand

It had 52 rides: 47 dropped off and 5 cancelled. No copy of Fleet hung or was killed in it, and all 20 terminals kept their first stream. Dispatch's log has no question or offer that failed to get through to Fleet.

### What the review found

No fault. One small thing for the look-over to weigh, from reading the code and not from a run: a call that goes out again carries the headers of the first, so also the time that gRPC allows it, counted from the start. Fleet may therefore count up to 5 seconds from when a later try arrives, and not from when the call began. The caller still gives up after its own 5 seconds and breaks off all its tries, so this matters only for a copy that doesn't notice that.

### On JasperFx products

No finding.

## Constraints

- Only the 9 paths of check 1 were touched. No pin moved, and the specs, Fleet, the simulator, the board files, the canvas, the glossary, the charter, the cut list, the rulings, the CI workflow, `spikes/`, `AGENTS.md` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Only the AppHost that the pass started was stopped. After it, the containers, volumes and networks were the same as before the suite, and none of the company's processes was left.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 20:52:45 | `handoff-lint` | This handoff at `eccf9f2`, and the 4 files at `2a72672` | Nothing | No findings, exit 0 |
| 20:53:02 | `wolverine-integrations-grpc` | `AsksAgain.cs`, `Calls.cs`, `Program.cs` of Dispatch, `HungFleet.cs` | Nothing | Kept privately |
| 20:53:03 | `wolverine-messaging-resiliency-policies` | `Calls.cs`, `Program.cs` of Dispatch | Nothing | Kept privately |
| 20:53:03 | `wolverine-messaging-logical-deduplication` | `AsksAgain.cs`, `fleet.proto` | Nothing | Kept privately |

The three JasperFx skills were read in the rehearsal, at 20:23 the same day, over the same bytes of code. The times above are when the pass checked that they had not changed since and went over the code with them again. `wolverine-messaging-logical-deduplication` was read in its part on gRPC. These come close and were not used: `critterstack-troubleshooting-concurrency`, `wolverine-messaging-handler-idempotency`, `wolverine-integrations-aspire` and `wolverine-testing-with-tunit`.

## Summary

**Dispatch's calls leave a copy of Fleet that hangs, and every check of this pass is green on Erik's PC.** All four hashes match, the build has no warnings, and all 420 tests pass, with none skipped. The test that stopped the first run on Windows passes there now. The simulator's day of 60 seconds ended with every ride over, and nothing stopped the pass. Box 7's good state 1 is met.

The review found no fault, and one small thing to weigh, under Context in the report: a call that goes out again tells Fleet the same time limit as the first try, counted from the start.

### Verified

`BASE` is `eccf9f201c7357ef6207cce5ccc7581193f07436`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `2a72672`. `$S` is a temporary folder outside the repo.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 9 the handoff names, and nothing else.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-7-pass-1-revised-report.md
docs/open-items.md
docs/state.md
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.ServiceDefaults/AsksAgain.cs
src/CritterCabs.ServiceDefaults/Calls.cs
tests/CritterCabs.Dispatch.Specs/HungFleet.cs
```

2. **The hashes.** All four match. `diff --strip-trailing-cr` against the handoff's list, with the `*` taken out, printed nothing.

```text
$ sha256sum <the 4 files>
9a2fb961aae32fee35d7976d6d4c0151cb03c37ac125aa2b06ff7876b0c9d41a *src/CritterCabs.ServiceDefaults/AsksAgain.cs
7670b4db37cc2dafaaf90f18fe532d0913b143dbd67491019dcb8ae6994fe865 *tests/CritterCabs.Dispatch.Specs/HungFleet.cs
5069904aa480eb0f847f09c78c18cb7f8bd56486bb9382336c630cfda17a2147 *src/CritterCabs.ServiceDefaults/Calls.cs
953f413823ae7310b4c23f85725f9258c5d60be583b23194e48dfc0d83d86803 *src/CritterCabs.Dispatch/Program.cs
```

3. **The edits.** The handoff's lines with the day in place of `DATE`, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-- **A further call between the services** follows this one. Its slice in the C# of the model keeps `TriggerKind.MessageHandler`, since a handler turns the `.proto` request into the slice's own command. `TriggerKind.Grpc` gave a disagreement in a trial on WolverineFx 7.4.2. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. `AddCallsTo` in `Calls.cs` registers the client. It has one registration more than Wolverine's docs show, or every call would carry the correlation id of the first. It also gives the client an `HttpClientHandler`. With the handler that it takes by itself, two first calls at the same instant can leave a service with a client that never connects until the service starts again (grpc/grpc-dotnet issue 2777). A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
+- **A further call between the services** follows this one. Its slice in the C# of the model keeps `TriggerKind.MessageHandler`, since a handler turns the `.proto` request into the slice's own command. `TriggerKind.Grpc` gave a disagreement in a trial on WolverineFx 7.4.2. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. `AddCallsTo` in `Calls.cs` registers the client. It has one registration more than Wolverine's docs show, or every call would carry the correlation id of the first. It also gives the client an `HttpClientHandler`, or `AsksAgain` when the other service runs in several copies. With the handler that it takes by itself, two first calls at the same instant can leave a service with a client that never connects until the service starts again (grpc/grpc-dotnet issue 2777). A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
-- **When a copy of Fleet stands still for more than 5 seconds,** as at a breakpoint, it counts as dead too. It can come back and handle a message for a cab that the other copy has by now. Marten lets only one of the two save, since each names the version of the cab that it read. `TryAgainAfterAClash` hands the other its message again, with the cab as it is by then. Without it the second clash in a row put the message with the dead letters. `docs/open-items.md` says what a copy that hangs means for the calls.
+- **When a copy of Fleet stands still for more than 5 seconds,** as at a breakpoint, it counts as dead too. It can come back and handle a message for a cab that the other copy has by now. Marten lets only one of the two save, since each names the version of the cab that it read. `TryAgainAfterAClash` hands the other its message again, with the cab as it is by then. Without it the second clash in a row put the message with the dead letters. `docs/open-items.md` says what is still open about a copy that hangs.
+- **When Dispatch's call meets a copy that hangs,** it goes out again after a second, over a new connection, while the first try goes on. The first answer counts, and later calls take its connection. `AsksAgain` in ServiceDefaults does that. So Fleet can get each of Dispatch's calls twice, also at the same moment in both copies, and a new call has to change nothing the second time. A slow Fleet gets the calls again too, 20 at once and then 2 a second at most.
-- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out. Dispatch keeps its connection to one copy, and it was that one, so no ride got an offer until the copy went on. [Spike 8](../spikes/08-leave-a-hung-copy/FINDINGS.md) found that a call which has no answer after a second should go out again over a new connection while the first try goes on: it lost none, and took 2 seconds at most. It costs a slow Fleet twice the work, and can keep an overloaded one down if that goes on working for calls that were broken off. It doesn't help the cabs of a leader that hangs, and whether `Calls.cs` changes is open, measured on 2026-12-28.
+- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). That doesn't help the cabs of a leader that hangs, as the next item says. The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. When no copy of Fleet runs, a call took 5 seconds to fail and still does, since Aspire's proxy takes the connection and says nothing. Only on Windows and without that proxy does it take longer than it did: 5 seconds, where it was 2 at `127.0.0.1` and 4 at `localhost`, since Windows is that slow to refuse a connection. 20 cabs make about 3 a second. Tried on 2026-12-29.
+| The end-to-end tests start the AppHost twice at the same time, once for the simulator's test and once for all others, and each time Aspire builds the company first. The two builds can clash over a file of the console, `rbcswa.dswa.cache.json`, which is then "being used by another process". The tests of one of the two fail before they start. It was seen once in eight runs of the suite on 2026-12-29, in a clone that had just been built for the first time, with a second suite beside it | The next handoff that adds a test which starts the AppHost, or the second time it is seen |
-| The `HttpClientHandler` in `AddCallsTo`, which is there only since two first calls at the same instant can leave a gRPC client unable to connect ([grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777)). No test holds it | A pin on a Grpc.Net.Client that fixes the issue: take it out |
+| The `HttpClientHandler` in `AddCallsTo`, for a service that runs in one copy, which is there only since two first calls at the same instant can leave a gRPC client unable to connect ([grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777)). No test holds it | A pin on a Grpc.Net.Client that fixes the issue: take it out |
-Box 7: two sessions at most, none spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
+Box 7: two sessions at most, one spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
-1. The calls: no question from Dispatch goes without an answer while a copy hangs.
+1. The calls: no question from Dispatch goes without an answer while a copy hangs. Met on 2026-12-29.
+| 7 | 1 | 2026-12-29 | The calls: a call from Dispatch that has no answer after a second goes out again over a new connection, and so leaves a copy of Fleet that hangs: good state 1 |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.AppHost -> C:\Code\CritterCabs\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.Console -> C:\Code\CritterCabs\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.Simulator -> C:\Code\CritterCabs\src\CritterCabs.Simulator\bin\Debug\net11.0\CritterCabs.Simulator.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:02.98
$ echo $?
0
```

5. **The tests.** 420 in all, and all passed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

Its summary:

```text
Test run summary: Passed!
  total: 420
  failed: 0
  succeeded: 420
  skipped: 0
  duration: 1m 34s 164ms
```

6. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-7-pass-1-revised.md --base BASE --against HEAD
docs/handoffs/box-7-pass-1-revised.md at eccf9f2, against docs/handoffs/template.md at eccf9f2
docs/handoffs/box-7-pass-1-revised.md:132: note: same at 2a72672: src/CritterCabs.ServiceDefaults/AsksAgain.cs
docs/handoffs/box-7-pass-1-revised.md:133: note: same at 2a72672: tests/CritterCabs.Dispatch.Specs/HungFleet.cs
docs/handoffs/box-7-pass-1-revised.md:134: note: same at 2a72672: src/CritterCabs.ServiceDefaults/Calls.cs
docs/handoffs/box-7-pass-1-revised.md:135: note: same at 2a72672: src/CritterCabs.Dispatch/Program.cs
No findings.
$ echo $?
0
```

7. **The working tree.** Clean, at `2a72672` and again after the report's commit.

```text
$ git status --porcelain
```

8. **The simulator.** It was started with the handoff's command, not with a press on the button. The verdict came 1 minute 51 seconds after the start. The log was read with `logs simulator`, which breaks its lines at the width of the console.

```text
$ dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo
Scanning for running AppHosts...
Starting resource 'simulator'...
✅ Resource 'simulator' started successfully.
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- logs simulator --non-interactive --nologo
...
[simulator] 00:01:51  == 52 rides: 0 looking for a cab, 0 on the way, 0 on board, 47 dropped off, 5 cancelled, 0 with no cab found. The drivers: 51 yes, 8 no, 7
no answer. 20 streams opened
[simulator] 00:01:51  == From the request to a cab: 3.4 seconds as the median, 84.1 at most
[simulator] 00:01:51  == From the yes to the address: 0.0 seconds as the median, 0.4 at most
[simulator] 00:01:51  == Refused 8 times: There is no such terminal
[simulator] 00:01:51  All is well: every ride has ended, and every driver is home
```

9. **CI.** Run [52611415495](https://github.com/erikshafer/CritterCabs/actions/runs/52611415495) at `2a72672`, the last commit pushed before this Summary was written, on Linux: its check `build-and-specs` passed in 3 minutes 27 seconds, with `total: 420` and `failed: 0`.
10. **The report** has this handoff's four headings, and then the Summary with its three.
11. **The pull request** is [erikshafer/CritterCabs#103](https://github.com/erikshafer/CritterCabs/pull/103), from the branch to `main`.

### Deviations

1. The AppHost was stopped with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`, not with Ctrl+C, which could not be sent to a run in the background. It ended with exit code 0. The handoff names both ways.
2. The simulator's log was read with Aspire's command line, not on the dashboard's page.
3. The suite ran with `BOBCAT_SPEC_CONSOLE_FILE` set, as in the last pass, so that the specs' steps went to a file outside the repo.
4. The pull request was opened while check 5 was running, so that CI could start. The JasperFx AI skills were gone over while check 8 ran, after checks 1 to 7.

### Spent against projected

- **Wall-clock:** About 6 minutes from the plan's commit to this report, against 7 to 15 minutes.
- **Compute:** As projected: one build, one run of the suite, one run of the script, one run of the AppHost of about 2 minutes, and short CI runs.
- **Erik's attention:** None so far, as projected.
- **Context and tokens:** The same session as the first run and the rehearsal, inside one context window, as projected.
- **The record:** 3 new files and 6 edited ones, in five commits on one branch, with one pull request, as projected.
- **Scope:** The 9 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
