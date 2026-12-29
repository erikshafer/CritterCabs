# Box 7 · pass 1 — report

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

- **Wall-clock:** 7 to 20 minutes. Box 6's pass 2, the last like pass, took about 7 minutes, with a suite of 1 minute 49 seconds.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None in the pass, since Docker is running. The merge needs none either, if the look-over finds that the five conditions hold.
- **Context and tokens:** One session, inside one context window.
- **The record:** 3 new files, the two from the appendices and this report, and 6 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 9 paths of check 1.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `968cc63`.
- The two files were placed with the handoff's command in Git Bash and committed as `250aec7`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All four hashes matched, and its two files were committed as `77285b4`.
- The four docs files were edited, with 2026-12-29 as the day, and committed as `4ac1395`. Every line to be replaced was there word for word, once.
- Checks 1 to 4 came out as written. **Check 5 did not: one of the five new tests failed, and that is a stop.** It failed again when the five were run by themselves.
- Because of the stop, `handoff-lint`, the simulator and the review with the JasperFx AI skills were not run. Nothing was changed to make the test pass.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed.

## Context

**On Windows the handoff can be placed as written, and its suite does not pass there.** The freeze had not tried Windows.

### Why the test fails

`A_call_that_fails_is_not_sent_again` calls a port on which nobody listens, and expects `UNAVAILABLE`. On Erik's PC it gets `DEADLINE_EXCEEDED` after 5 seconds.

Windows takes about 2 seconds to say that a connection is refused. The handler waits 1 second before it sends a call again. So the first try fails at 2 seconds, when the second has been under way for one, and the call goes on. The same happens to each later try, so one is always open until the time is over. A small program outside the repo, with this very `AsksAgain.cs` in it, measured that on Erik's PC:

```text
TCP connect to a closed port: 2.13 s, SocketException: No connection could be made because the target machine actively refused it.
TCP connect to a closed port: 2.05 s, SocketException: No connection could be made because the target machine actively refused it.
TCP connect to a closed port: 2.04 s, SocketException: No connection could be made because the target machine actively refused it.
HttpClientHandler, 5 s allowed: 2.05 s, HttpRequestException: No connection could be made because the target machine actively refused it. (127.0.0.1:62436)
HttpClientHandler, 5 s allowed: 2.04 s, HttpRequestException: No connection could be made because the target machine actively refused it. (127.0.0.1:62436)
AsksAgain, 5 s allowed: 5.01 s, OperationCanceledException: The operation was canceled.
AsksAgain, 5 s allowed: 5.00 s, OperationCanceledException: The operation was canceled.
AsksAgain, 15 s allowed: 15.01 s, OperationCanceledException: The operation was canceled.
```

With 15 seconds allowed it took all 15, so the call would not end by itself.

**The handler keeps to the handoff's own table.** The caller hears of a failure at once "while no other try is under way", and here another one is. What doesn't hold on Windows is what the test takes for granted, that a refusal comes within the second.

### What it would mean for the company

This comes from reading the code, and was not tried:

- When no copy of Fleet listens and Dispatch connects to it directly on Windows, each call takes 5 seconds to fail, and not 2 as it does today. It also uses up to four of the tries that the limit allows.
- Nothing in Dispatch looks at which of the two statuses it gets. `AskForCab` catches every failure and looks again, and the calls that go out by `SendUntilItArrives` are made again after any failure of this kind.
- In the company as the AppHost starts it, Dispatch gets Fleet's address from Aspire. How long a refusal takes there was not measured.

### What held

On Linux, in CI, all 419 tests pass, this one among them.

The other four new tests pass on Windows, `A_call_leaves_a_copy_that_hangs` among them, which uses the client as Dispatch sets it up. So do all 255 specs and the other 159 tests.

### On JasperFx products

No finding.

## Constraints

- Only the 9 paths of check 1 were touched. No pin moved, and the specs, Fleet, the simulator, the board files, the canvas, the glossary, the charter, the cut list, the rulings, the CI workflow, `spikes/`, `AGENTS.md` and `.claude/` were left alone.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- After the two test runs the containers, volumes and networks were the same as before them. Nothing that the pass did not start was stopped.
- No skill was run. The handoff has `handoff-lint` run once checks 1 to 5 have come out, and the JasperFx AI skills once the code is placed and checked. So the skills log is empty.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | None | None | None | None |

## Summary

**This pass ended in a stop: one of the five new tests fails on Erik's PC, each time.** `A_call_that_fails_is_not_sent_again` expects a refused connection to come back as `UNAVAILABLE`, and gets `DEADLINE_EXCEEDED` after 5 seconds. Windows takes about 2 seconds to refuse a connection, and the handler sends the call again after 1, so there is always another try under way. The cause was measured, and nothing was changed for it.

On Linux, in CI, all 419 pass. Everything was placed as frozen: all four hashes match, and the build has no warnings. The other 418 of the 419 tests pass, with the four that show a call leaving a copy that hangs among them. `handoff-lint`, the simulator and the skills' review were not run, because of the stop. Either the handler or the test has to change, and that takes a ruling.

### Verified

`BASE` is `68b88a6014487fb9149c65ead25a498bafa848fc`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `4ac1395`. `$S` is a temporary folder outside the repo.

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
docs/handoffs/box-7-pass-1-report.md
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
ff1311bfc9c6f0da9d5c734e77994830899d31c2f918f692e15429c470d1bd30 *tests/CritterCabs.Dispatch.Specs/HungFleet.cs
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
+- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). That doesn't help the cabs of a leader that hangs, as the next item says. The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. 20 cabs make about 3 a second. Tried on 2026-12-29.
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

Time Elapsed 00:00:07.87
$ echo $?
0
```

5. **The tests. Not as written, and a stop.** 419 in all, 418 passed and one failed.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
2
```

The failure and the summary:

```text
failed A_call_that_fails_is_not_sent_again (5s 034ms)
  [Test Failure] AssertionException: Expected to be equal to Unavailable
but received DeadlineExceeded
...
Test run summary: Failed!
  total: 419
  failed: 1
  succeeded: 418
  skipped: 0
  duration: 1m 38s 881ms
```

The five new tests by themselves, to see whether it fails each time:

```text
$ dotnet test --project tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj --no-build --treenode-filter "/*/*/HungFleet/*" --output Detailed
passed A_call_leaves_a_copy_that_hangs (1s 157ms)
passed A_call_goes_on_until_a_copy_answers (3s 037ms)
passed A_slow_Fleet_answers_the_first_try (3s 036ms)
passed The_calls_that_go_out_again_have_a_limit (5s 034ms)
failed A_call_that_fails_is_not_sent_again (5s 025ms)
...
  total: 5
  failed: 1
  succeeded: 4
  skipped: 0
$ echo $?
2
```

6. **`handoff-lint`.** Not run, because of the stop.
7. **The working tree.** Clean, at `4ac1395` and again after the report's commit.

```text
$ git status --porcelain
```

8. **The simulator.** Not run, because of the stop.
9. **CI.** Run [52603962428](https://github.com/erikshafer/CritterCabs/actions/runs/52603962428) at `4ac1395`, the last commit pushed before this Summary was written, on Linux: its check `build-and-specs` passed in 3 minutes 18 seconds, with `total: 419` and `failed: 0`. The result was added in a commit of its own, once the run had ended.
10. **The report** has this handoff's four headings, and then the Summary with its three.
11. **The pull request** is [erikshafer/CritterCabs#101](https://github.com/erikshafer/CritterCabs/pull/101), from the branch to `main`.

### Deviations

1. **The stop.** Check 5 failed on `A_call_that_fails_is_not_sent_again`. Checks 6 and 8 and the review with the JasperFx AI skills were therefore not run.
2. The five new tests were run once more by themselves, and a small program outside the repo timed a refused connection, to say why the test fails. The handoff names neither.
3. The suite ran with `BOBCAT_SPEC_CONSOLE_FILE` set, as in the last pass, so that the specs' steps went to a file outside the repo.
4. The edits in `docs/state.md` say that good state 1 is met. They were placed as written, before the tests ran. With the stop it is not met yet.

### Spent against projected

- **Wall-clock:** About 5 minutes from the plan's commit to this report, and the wait for CI after it, against 7 to 20 minutes.
- **Compute:** One build, one run of the suite, one of the five new tests and one of a small program, with CI on the pull request. No run of `handoff-lint` or the AppHost, which were projected.
- **Erik's attention:** None so far. The stop needs a ruling, which was not projected.
- **Context and tokens:** One session, inside one context window, as projected.
- **The record:** 3 new files and 6 edited ones as projected, in six commits on one branch, one more than projected, with one pull request.
- **Scope:** The 9 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
