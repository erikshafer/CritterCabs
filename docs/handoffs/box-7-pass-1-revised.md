# Box 7 · pass 1 — Calls that leave a hung copy

*Drafted 2026-12-29 in a cloud thread. It revises `docs/handoffs/box-7-pass-1.md`, which was frozen and run that same day and stopped on Windows, and replaces it. Only a test file and the texts about it differ. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-7/pass-1-revised`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Let Dispatch's calls leave a copy of Fleet that hangs. Today Dispatch keeps one connection to one of Fleet's two copies for as long as it lasts, and when that copy hangs, no ride gets a cab. After this pass a call that has no answer after a second goes out again over a new connection, which can end at the other copy, while the first try goes on. The first answer counts.

It is no slice. The commands, the events, the contracts and the specs stay as they are, and so does the Event Model. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-7-pass-1-revised-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both are new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-7-pass-1-revised.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.ServiceDefaults/AsksAgain.cs` | New: the handler below the client: a call without an answer after a second goes out again over a new connection, and the first answer counts |
| B | `tests/CritterCabs.Dispatch.Specs/HungFleet.cs` | New: the tests: six of them, against a stand-in for Fleet whose connections can hang or break |

**Then patch two files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-7-pass-1-revised.md | git apply
```

| File | Change |
|---|---|
| `Calls.cs` | Whoever sets up a client says whether the other service runs in several copies. If so, the client gets the new handler |
| `Program.cs` of Dispatch | Says so for Fleet |

```patch
diff --git a/src/CritterCabs.Dispatch/Program.cs b/src/CritterCabs.Dispatch/Program.cs
index dcbea6c..85a062a 100644
--- a/src/CritterCabs.Dispatch/Program.cs
+++ b/src/CritterCabs.Dispatch/Program.cs
@@ -64,8 +64,8 @@ builder.Host.UseWolverine(opts =>
 builder.Services.AddWolverineHttp();
 
-// Dispatch and Fleet call each other by gRPC
+// Dispatch and Fleet call each other by gRPC. Fleet runs in two copies, and one can hang
 builder.Services.AddGrpc();
 builder.Services.AddWolverineGrpc();
-builder.AddCallsTo<FleetCalls.FleetCallsClient>("Fleet");
+builder.AddCallsTo<FleetCalls.FleetCallsClient>("Fleet", inCopies: true);
 
 // A command that leaves a field out is refused, and not read as an empty id
diff --git a/src/CritterCabs.ServiceDefaults/Calls.cs b/src/CritterCabs.ServiceDefaults/Calls.cs
index 7e7e398..9c10c47 100644
--- a/src/CritterCabs.ServiceDefaults/Calls.cs
+++ b/src/CritterCabs.ServiceDefaults/Calls.cs
@@ -24,5 +24,6 @@ public static class Calls
     /// one and lose each message for the other to the dead letters.
     /// </summary>
-    public static void AddCallsTo<TClient>(this IHostApplicationBuilder builder, string service) where TClient : ClientBase
+    /// <param name="inCopies">Whether the other service runs in several copies. Then a call leaves one that hangs</param>
+    public static void AddCallsTo<TClient>(this IHostApplicationBuilder builder, string service, bool inCopies = false) where TClient : ClientBase
     {
         var address = new Uri(builder.Configuration[$"Services:{service}"]
@@ -30,8 +31,8 @@ public static class Calls
 
         // With the handler that Grpc.Net.Client takes by itself, two first calls at the same instant can leave this service with a
-        // client that never connects, until it starts again (grpc/grpc-dotnet issue 2777). An HttpClientHandler has nothing that the
-        // two could share
+        // client that never connects, until it starts again (grpc/grpc-dotnet issue 2777). Neither of these two has anything that
+        // both calls would change
         builder.Services.AddWolverineGrpcClient<TClient>(client => client.Address = address)
-            .HttpClientBuilder!.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler());
+            .HttpClientBuilder!.ConfigurePrimaryHttpMessageHandler(() => inCopies ? new AsksAgain() : new HttpClientHandler());
 
         // WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-29`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "What to expect" is replaced |
| `docs/event-model/README.md` | The point on a further call between the services is replaced, and so is the end of the one on a copy of Fleet that stands still, after which a new point comes in |
| `docs/open-items.md` | Under "A service on anything but one's own PC", the item on a copy of Fleet that hangs is replaced, and under "Tools, versions and process" the row on the `HttpClientHandler`. The same table gains a row on the end-to-end tests, right before the one on the `[After(Test)]` hook |
| `docs/state.md` | The first line under "Box" and good state 1 are replaced, and the ledger gains a row at its end |

```diff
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
+1. The calls: no question from Dispatch goes without an answer while a copy hangs. Met on DATE.
+| 7 | 1 | DATE | The calls: a call from Dispatch that has no answer after a second goes out again over a new connection, and so leaves a copy of Fleet that hangs: good state 1 |
```

**Then run the skill.** Once checks 1 to 5 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 6.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 9 paths, and nothing else:

```text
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

2. `sha256sum` over the 4 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
9a2fb961aae32fee35d7976d6d4c0151cb03c37ac125aa2b06ff7876b0c9d41a  src/CritterCabs.ServiceDefaults/AsksAgain.cs
7670b4db37cc2dafaaf90f18fe532d0913b143dbd67491019dcb8ae6994fe865  tests/CritterCabs.Dispatch.Specs/HungFleet.cs
5069904aa480eb0f847f09c78c18cb7f8bd56486bb9382336c630cfda17a2147  src/CritterCabs.ServiceDefaults/Calls.cs
953f413823ae7310b4c23f85725f9258c5d60be583b23194e48dfc0d83d86803  src/CritterCabs.Dispatch/Program.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 420`, `failed: 0`, `succeeded: 420` and `skipped: 0`. The 420 are the 255 specs, and 165 tests, of which 6 are new. Send its output to a file outside the repo. The report gives the summary.
6. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-7-pass-1-revised.md --base BASE --against HEAD` exits 0. A line for each of the 4 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
7. `git status --porcelain` prints nothing.
8. The simulator runs on Erik's PC. Run `dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60`. Once `simulator` stands on the dashboard, start it from a second shell at the repo root with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo`, or press Start there. After about two minutes the last line of its log, on the dashboard or by the same tool with `logs simulator`, says `All is well: every ride has ended, and every driver is home`. The report gives the last lines, from the one with the number of rides on, and says which of the two started it. Then stop the AppHost with Ctrl+C, or with that tool's `stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing one new handler and its tests, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- **What the first run found.** It placed everything as frozen, and 418 of 419 specs and tests passed on Erik's PC. `A_call_that_fails_is_not_sent_again` failed there both times. It called a port on which nobody listens, and took for granted that this fails within a second. Linux refuses such a connection at once, and Windows takes about 2 seconds, measured there. By then the call has gone out again. The handler kept to the table below, and the test was wrong. The first handoff had said that Windows was not tried. The run's report is `docs/handoffs/box-7-pass-1-report.md`, and its pull request 101 is closed without a merge.
- **What differs from the first handoff:**
  - In that test the stand-in for Fleet now breaks the connection itself, as when a copy is killed. That takes no time on any system.
  - A sixth test is new, `A_try_that_fails_leaves_the_others_open`. The first look-over had found that no test holds this rule, and on Windows it decides what a call does.
  - `AsksAgain.cs`, `Calls.cs` and `Program.cs` are the same, byte for byte. The edit of one open item says what a call costs when no copy of Fleet runs. The report has a new name, and so has the branch.
- **It is the same session of the box.** The first run stopped, and nothing of it was merged. So the box still has two sessions at most, and this pass ends the first.
- Why this pass: it is good state 1 on `docs/state.md`. Good state 2, the lock of a leader that hangs, is the next session's.
- Decided before this pass: the box and this session's scope, at the top of `docs/rulings/box-7.md`. Decided with this freeze: the entries below them there.
- **What a call does,** by what Fleet does with it:

| Fleet | What happens to the call |
|---|---|
| Answers within a second, as it does in milliseconds | As today: one connection, one try |
| Refuses it, or the connection breaks, while no other try is under way | As today: the caller hears of it at once, and Dispatch's own rules for a failed call go on from there |
| Refuses it after more than a second, as Windows does when nobody listens and no proxy stands between | The call has gone out again by then, and goes on with its other tries. If a copy comes up meanwhile, it answers. If none does, the 5 seconds run out, where the call failed after 2 at `127.0.0.1` and after 4 at `localhost` before |
| Has no answer after a second | It goes out again over a new connection, and the first try goes on. After each further second without an answer, once more |
| Has no answer after a second, and the limit is reached | It waits another second, and then asks again whether it may go out |
| One of the tries is answered | That answer counts, the other tries are broken off, and later calls take that connection. The others are closed |
| Nothing within 5 seconds | `DEADLINE_EXCEEDED`, as today |

- **What is worth Erik's look.**
  - **A try that fails doesn't end a call while another is open.** That was so in the first handoff, and the stop on Windows makes it a choice worth seeing. The other way, a refusal that ends the call, is under "Not chosen". Both were tried on Linux, with refusals that take 2 seconds as on Windows:

    | What the call meets | As it is here | When a refusal ends the call |
    |---|---|---|
    | No copy listens | fails after 5.0 seconds | fails after 2.0 seconds |
    | No copy listens, and one starts after 2.3 seconds | answered after 3.3 seconds | fails after 2.0 seconds |
    | The first try gets to a dead copy, and the second to one that takes 1.5 seconds | answered after 2.5 seconds | fails after 2.0 seconds |

    **In the company as the AppHost starts it, this costs nothing.** On Erik's PC both copies of Fleet were ended, and each question from Dispatch then failed after 5.0 to 5.1 seconds, with today's code and with this. Aspire's proxy takes the connection though no copy runs, and says nothing. Only a Dispatch that calls Fleet directly on Windows waits longer than today.

    Dispatch goes on in the same way after either failure: the ride looks again, and an offer, a confirmation or a release is sent again. `WithoutFleet.cs` holds that for the question, with a port that refuses and one that never answers, for an offer with one that refuses, and for the other two by their rule, which looks at no status. It passes on Windows too. That an offer goes on after a call without an answer is read: `SendOfferHandler` catches every failure in one place.
  - **Each call has to change nothing the second time.** All four of Dispatch's calls to Fleet do, as `fleet.proto` says of each: one only reads, and the others carry the id of their offer. One case is left: a cab knows only its newest offer for a repeat. An offer that comes again after the cab has had a later one, and within its own 30 seconds, would be recorded once more. The look-over sent 17 offers so, to a copy that stood still for 5 to 10 seconds, and none was. `docs/open-items.md` has it. New here is that both copies can get one at the same moment. Whichever gets it, the cab itself handles it, one message at a time, and in the trials below no offer was recorded twice. A fifth call has to keep to this, and the new line in `docs/event-model/README.md` says so.
  - **The limit is new since spike 8,** which found the one case where this way does harm: a Fleet that is only overloaded, and goes on working for calls that were broken off. With 20 tries at once and then 2 a second, that case lost no call.
  - **It is about 110 lines of our own,** where a package or a setting would be nicer. Below is why neither does it.
- **Not chosen:**
  - **A refusal that ends the call,** as above. It saves up to 3 seconds on Windows, only without Aspire's proxy and when no copy listens, and fails calls that would be answered.
  - **gRPC's own hedging,** with a small handler that gives each later try a new connection. It is about half the code. In a trial it lost 4 of 1,200 calls with the same kind of limit, and its slowest answer took about 4 seconds, not 2.
  - **Pings, or breaking the first try off.** Spike 8 measured both: pings leave late, or never when only the handlers hang, and a slow Fleet never answers a call that is broken off each second.
  - **The same for Fleet's calls to Dispatch.** Dispatch runs in one copy, so a new connection ends at the same place.
  - **Sending a failed call again at once.** Dispatch does that already, by its own rules, and they have specs.
- **What a small copy of the calls showed,** in spike 8's own lab, with 10 calls a second, a hang of 20 seconds and this handler in place of the spike's:

| What went wrong | Lost, today | Lost, with this pass | Slowest answer |
|---|---|---|---|
| One copy hangs, in each of the spike's three ways, 12 runs | 150 of 200 | 0 of 200 | 2.0 seconds |
| Both copies slow, 1.5 seconds each | 0 of 150 | 0 of 150, and 27 of them ran in both copies | 1.5 seconds |
| Their database away for 3 seconds, then busy, and it takes nothing back, 4 runs | 0 of 200 | 0 of 200. The spike's way without a limit lost 156 | 3.4 seconds |

  The numbers for today and for the way without a limit are the spike's, from Erik's PC. The others are from Linux.

- **What the whole company showed,** with these files, the simulator and one copy of Fleet that stood still for 25 seconds, twice in each of two runs:

| The copy that stood still | Dispatch was connected to it | Until Dispatch had a cab to offer the ride to, median | Longest time in which no cab got an offer | Its cabs moved |
|---|---|---|---|---|
| Not the leader | yes | 0.0 seconds | 8.7 seconds | after 6 seconds |
| Not the leader | yes | 0.0 seconds | 6.4 seconds | after 6 seconds |
| The leader | no | 0.0 seconds | 19.8 seconds | no, 14 of 15 offers went to 4 cabs that couldn't hear them |
| The leader | yes | 0.0 seconds | 11.8 seconds | no, 12 of 16 offers went to 2 such cabs |

  - **No question of Dispatch went without an answer.** With the calls as they are today, half of the rides asked for meanwhile waited over 30 seconds for that, in the spike's runs with Dispatch's connection at the copy that stood still.
  - **No offer came late or twice.** Of the 249 offers that cabs recorded, none was recorded after Dispatch had moved on from it. No message ended as a dead letter, and all 205 rides ended.
  - **A copy that stood still for 70 seconds,** longer than an offer holds, was tried once as the leader and once not, in one run of 289 rides. Again no question went without an answer, no offer came late or twice, there was no dead letter, and every ride ended. With the leader still, half of the rides asked for meanwhile waited over 38 seconds until a cab had the offer.
  - **The leader's cabs are why there is a second session.**
- **What it doesn't do:**
  - **The cabs of a leader that hangs still wait.** Dispatch gets its answers, and still offers rides to cabs that can't hear them, until the copy goes on. That is good state 2.
  - **The office's calls and the terminals' go another way.** They come from outside and get to a copy at random. A terminal finds a dead connection by its pings, and gives up a stream that has no first screen after 2 seconds. The office's calls time out as before.
  - **The limit has a price at many calls a second.** With one copy hung, 20 calls a second lost none, 30 a second lost 1 of 90, 50 a second 22 of 150, and 100 a second 71 of 300. A lost call ends after 5 seconds, as today, and Dispatch makes it again. By the events of the runs above, 20 cabs make about 3 a second. The open item says so, and the two numbers stand at the top of `AsksAgain.cs`.
- **Faults that were planted,** one at a time, and what the six new tests said: the call as it is today, the first try broken off, no limit, never a new connection, the connection that answered not kept, no third try, a failed call that goes on, connections left open, and a try that fails and ends the call. Each of the nine made at least one of the six fail, and the first of them made `A_call_leaves_a_copy_that_hangs` fail, which uses the client as Dispatch sets it up.
- **What no test holds:** that the connection which was the current one is closed by the call that replaces it, when that call never tried it. It takes two calls that find a new connection at the same moment. The line is `before.Calls.Dispose()`, and without it such a connection stays open until Dispatch stops. Nor does a test hold that this handler is safe from grpc-dotnet#2777, on which `Calls.cs` has a comment. In Grpc.Net.Client 2.76.0's `GrpcChannel.cs` only a handler that it knows gets changed, and it can't look into this one. That is read, and not run. **Two more rules of the handler have no test either,** as the look-over found. A call that has met the limit asks again a second later. And a call goes on when another call has just closed the connection that it took. The code is right in both, and `docs/open-items.md` has them. **And no test refuses a connection.** `A_try_that_fails_leaves_the_others_open` breaks one that was open. With the way under "Not chosen", in which only a refusal ends the call, all six stay green, as this handoff's look-over found. That is on the open item too.
- **Spike 8's program still runs.** Its company is built from an older commit, which it names, so the change to `Calls.cs` doesn't touch it.
- **No new finding** in a JasperFx product. The known one, that a leader which hangs keeps its lock, is not worked around here.
- **The canvas and the board files** are not touched.
- Not in this pass: the leader's lock, the box's own test and its run of 10 minutes, any change to a contract, a spec, Fleet or the simulator, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-29, with SDK 11.0.101, WolverineFx 7.4.3, Marten 10.7.0, Grpc.Net.Client 2.76.0, Aspire 17.0.2 and PostgreSQL 19.0, on Linux with 4 cores:
  - **With the first handoff's tests:** the whole suite eight times on Linux, always in two copies of the repo side by side: `total: 419, failed: 0, succeeded: 419, skipped: 0` seven times, in 5 minutes at most. Dispatch's specs and tests 14 times more by themselves, with 117 of 117 each time. On Erik's PC 418 of 419, as above.
  - **With the new tests, on Linux:** the whole suite once, `total: 420, failed: 0, succeeded: 420, skipped: 0` in 2 minutes 36 seconds. Dispatch's specs and tests four times more, always two side by side, with 118 of 118 each time, and the six new tests seven times more, with 6 of 6. This handoff was carried out as written in a clean clone. Checks 1 to 3, 6 and 7 came out as above there, and the files are byte for byte those of these runs.
  - **With the new tests, on Erik's PC,** in a rehearsal of this handoff on 2026-12-29, carried out from its own text: checks 1 to 8 came out as above. The whole suite once, 420 of 420 in 2 minutes 5 seconds. The six new tests ten times, with 6 of 6 each time, and Dispatch's specs and tests three times, with 118 of 118. `A_call_that_fails_is_not_sent_again` takes 7 milliseconds there. The simulator's run ended with "All is well", after 61 rides. A review of the placed code found no fault in it. After that only sentences changed here, on what a call costs when no copy of Fleet runs, one of them in the edits.
  - Not tried: the handler under more than 100 calls a second.
  - **One of the first eight failed, and not for these files.** The end-to-end tests start two AppHosts at the same time, and Aspire builds the company for each. The two builds clashed over a file of the console, `rbcswa.dswa.cache.json`, so three tests failed with `The coordinated .NET build failed`, and two were skipped. The same copy passed when it was run again. Nothing here changes that; it becomes an open item, and the stop clause says what to do when it comes up.
- **Pins stay** as they are. WolverineFx 7.4.3, Marten 10.7.0 and Aspire 17.0.2 are the newest stable ones on NuGet on 2026-12-29 at 19:00 UTC.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-29 20:31 | `handoff-lint` | This handoff, as a draft, and the 4 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No slice, no spec, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to `AGENTS.md`, the board files, the canvas, the glossary, the charter, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC support or its error handling, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. One thing is not: when the end-to-end tests fail with `The coordinated .NET build failed` and a file `being used by another process`, run the suite once more, name both runs in the report, and go on if the second one is green. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.ServiceDefaults/AsksAgain.cs`

````csharp
using System.Threading.RateLimiting;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// Calls a service that runs in several copies behind one address. By itself a gRPC client keeps one connection for as long as it
/// lasts, and so stays with a copy that hangs. Here a call that has no answer after a second goes out again over a new connection,
/// which can end at another copy, and the tries before it go on. The first answer counts, and later calls take its connection.
/// <para>
/// So the service can get a call twice, and each call through here has to change nothing the second time.
/// </para>
/// </summary>
public sealed class AsksAgain : HttpMessageHandler
{
    /// <summary>The service answers in milliseconds. One that needs longer is slow, or hangs</summary>
    public static readonly TimeSpan Patience = TimeSpan.FromSeconds(1);

    // Without a limit, more tries can keep a service down that is only overloaded (spikes/08-leave-a-hung-copy/FINDINGS.md). A copy
    // that hangs needs one for each call of its first second or two, and a few more
    private readonly TokenBucketRateLimiter _moreTries = new(new()
    {
        TokenLimit = 20, TokensPerPeriod = 2, ReplenishmentPeriod = TimeSpan.FromSeconds(1), AutoReplenishment = true
    });

    private readonly Lock _lock = new();
    private Connection _current = new(0);
    private int _opened;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        await call.Content!.LoadIntoBufferAsync(token); // Each try sends it once more

        using var over = CancellationTokenSource.CreateLinkedTokenSource(token);
        Dictionary<Task<HttpResponseMessage>, Connection> open = [];
        List<Connection> tried = [];
        try
        {
            while (true)
            {
                // Another call may have found a connection that answers. If not, this one opens its own
                var connection = tried.Contains(_current) ? new Connection(Interlocked.Increment(ref _opened)) : _current;
                tried.Add(connection);
                open.Add(SendOverAsync(connection), connection);

                var patience = Task.Delay(Patience, over.Token);
                while (true)
                {
                    var first = await Task.WhenAny([patience, .. open.Keys]);
                    token.ThrowIfCancellationRequested();

                    if (first is not Task<HttpResponseMessage> answer)
                    {
                        if (_moreTries.AttemptAcquire().IsAcquired) break;
                        patience = Task.Delay(Patience, over.Token);
                    }
                    else if (answer.IsCompletedSuccessfully)
                    {
                        KeepNewest(open[answer]);
                        return await answer;
                    }
                    else
                    {
                        // The call fails as it would without all this, unless another call has just given that connection up
                        open.Remove(answer);
                        if (open.Count > 0) continue;
                        if (tried.Contains(_current)) return await answer;
                        break;
                    }
                }
            }
        }
        finally
        {
            await over.CancelAsync();
            foreach (var connection in tried)
                if (connection != _current) connection.Calls.Dispose();
        }

        // Async, so that a connection that is given up at this instant fails in the task, as one that breaks does
        async Task<HttpResponseMessage> SendOverAsync(Connection connection)
        {
            var copy = new HttpRequestMessage(call.Method, call.RequestUri) { Version = call.Version, VersionPolicy = call.VersionPolicy, Content = call.Content };
            foreach (var (name, values) in call.Headers) copy.Headers.TryAddWithoutValidation(name, values);
            return await connection.Calls.SendAsync(copy, over.Token);
        }
    }

    private void KeepNewest(Connection answered)
    {
        Connection before;
        lock (_lock)
        {
            if (answered.Number <= _current.Number) return;
            (before, _current) = (_current, answered);
        }

        before.Calls.Dispose();
    }

    protected override void Dispose(bool disposing)
    {
        _current.Calls.Dispose();
        _moreTries.Dispose();
    }

    /// <summary>
    /// One connection to the service. Disposed of, it takes no new call, and closes once the calls on it have ended. Grpc.Net.Client
    /// doesn't see the handler in it, and so can't break it as in grpc/grpc-dotnet issue 2777
    /// </summary>
    private sealed record Connection(int Number)
    {
        public HttpMessageInvoker Calls { get; } = new(new SocketsHttpHandler());
    }
}
````

## Appendix B — `tests/CritterCabs.Dispatch.Specs/HungFleet.cs`

````csharp
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Dispatch's calls leave a copy of Fleet that hangs, and don't make it worse for a Fleet that is only slow. No slice says so, so
/// these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class HungFleet(DispatchHost dispatch)
{
    private static readonly TimeSpan Never = Timeout.InfiniteTimeSpan;

    /// <summary>No answer: the connection breaks as soon as the call is there, as when a copy is killed</summary>
    private static readonly TimeSpan Breaks = TimeSpan.MinValue;

    // With the client as Dispatch sets it up. The second call shows that it stays with the copy that answered
    [Test]
    public async Task A_call_leaves_a_copy_that_hangs()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection == 1 ? Never : TimeSpan.Zero);
        var handler = dispatch.Host.Services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(typeof(FleetCalls.FleetCallsClient).FullName!);
        using var channel = GrpcChannel.ForAddress(fleet.Address, new() { HttpHandler = handler });

        await Assert.That(await AskAsync(channel)).IsEqualTo(2);
        var clock = Stopwatch.StartNew();
        await Assert.That(await AskAsync(channel)).IsEqualTo(2);

        await Assert.That(clock.Elapsed).IsLessThan(AsksAgain.Patience);
    }

    // New connections go to a copy at random, so the second can hang too. Those that came to nothing are closed
    [Test]
    public async Task A_call_goes_on_until_a_copy_answers()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection < 4 ? Never : TimeSpan.Zero);
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(4);
        await Assert.That(() => fleet.Open).Eventually(open => open.IsEqualTo(1), TimeSpan.FromSeconds(5));
    }

    // The first try goes on, or a slow Fleet would never answer
    [Test]
    public async Task A_slow_Fleet_answers_the_first_try()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => TimeSpan.FromSeconds(1.5));
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(fleet.Tries).IsEqualTo(4);
    }

    // Else an overloaded Fleet gets all the more to do for each call that waits. Each of these would be sent five times
    [Test]
    public async Task The_calls_that_go_out_again_have_a_limit()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => Never);
        using var channel = To(fleet.Address);

        var calls = Enumerable.Range(0, 40).Select(_ => AskAsync(channel)).ToArray();

        foreach (var call in calls) await Assert.That(async () => await call).Throws<RpcException>().And.Member(e => e.StatusCode, code => code.IsEqualTo(StatusCode.DeadlineExceeded));
        await Assert.That(fleet.Tries).IsBetween(40 + 20, 40 + 20 + 2 * 5);
    }

    // What fails is no copy that hangs. The caller hears of it at once, as before
    [Test]
    public async Task A_call_that_fails_is_not_sent_again()
    {
        await using var fleet = await TwoCopies.StartAsync(_ => Breaks);
        using var channel = To(fleet.Address);

        await Assert.That(async () => await AskAsync(channel)).Throws<RpcException>().And.Member(e => e.StatusCode, code => code.IsEqualTo(StatusCode.Unavailable));
        await Assert.That(fleet.Tries).IsEqualTo(1);
    }

    // The try beside it can still be answered. Windows takes 2 seconds to refuse a connection, so there this comes up by itself
    [Test]
    public async Task A_try_that_fails_leaves_the_others_open()
    {
        await using var fleet = await TwoCopies.StartAsync(connection => connection == 1 ? TimeSpan.FromSeconds(1.5) : Breaks);
        using var channel = To(fleet.Address);

        await Assert.That(await AskAsync(channel)).IsEqualTo(1);
        await Assert.That(fleet.Tries).IsEqualTo(2);
    }

    private static GrpcChannel To(string address) => GrpcChannel.ForAddress(address, new() { HttpHandler = new AsksAgain(), DisposeHttpClient = true });

    /// <summary>Gives the number of the connection over which the answer came</summary>
    private static async Task<int> AskAsync(GrpcChannel channel) =>
        (await new FleetCalls.FleetCallsClient(channel).FindFreeCabAsync(new CabWanted { Zone = "Harbour" }, deadline: DateTime.UtcNow + Calls.LongestWait)).Cab.CabNumber;

    /// <summary>
    /// Fleet's copies behind one address. Which one a call gets to goes by its connection, and so does how long the answer takes
    /// </summary>
    private class TwoCopies(Func<int, TimeSpan> takes) : FleetCalls.FleetCallsBase, IAsyncDisposable
    {
        private readonly List<string> _connections = [];
        private readonly ConcurrentDictionary<string, Action> _breaks = [];
        private WebApplication? _app;
        private int _tries, _open;

        public string Address => _app!.Urls.Single();
        public int Tries => _tries;

        /// <summary>How many connections are open</summary>
        public int Open => _open;

        public static async Task<TwoCopies> StartAsync(Func<int, TimeSpan> takes)
        {
            var fleet = new TwoCopies(takes);
            var builder = WebApplication.CreateSlimBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port =>
            {
                port.Protocols = HttpProtocols.Http2;
                port.Use(next => async connection =>
                {
                    fleet._breaks[connection.ConnectionId] = connection.Abort;
                    Interlocked.Increment(ref fleet._open);
                    try { await next(connection); }
                    finally { Interlocked.Decrement(ref fleet._open); }
                });
            }));
            builder.Services.AddGrpc();
            builder.Services.AddSingleton(fleet);
            fleet._app = builder.Build();
            fleet._app.MapGrpcService<TwoCopies>();
            await fleet._app.StartAsync();
            return fleet;
        }

        public override async Task<CabAnswer> FindFreeCab(CabWanted wanted, ServerCallContext context)
        {
            Interlocked.Increment(ref _tries);
            var connection = context.GetHttpContext().Connection.Id;
            var number = NumberOf(connection);
            if (takes(number) == Breaks) _breaks[connection]();
            await Task.Delay(takes(number) == Breaks ? Never : takes(number), context.CancellationToken);
            return new CabAnswer { Cab = new FoundCab { CabNumber = number } };
        }

        private int NumberOf(string connection)
        {
            lock (_connections)
            {
                if (!_connections.Contains(connection)) _connections.Add(connection);
                return _connections.IndexOf(connection) + 1;
            }
        }

        public async ValueTask DisposeAsync() => await _app!.DisposeAsync();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-7-pass-1-revised-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 7 · pass 1 — report

## Plan

1. <Each step, in order.>

## Projected spend

- **Wall-clock:** <estimate, taken from the last like pass's actual, which it names>
- **Compute:** <estimate>
- **Erik's attention:** <estimate>
- **Context and tokens:** <estimate>
- **The record:** <files, commits, pull requests>
- **Scope:** <what the pass touches>
- **Account usage:** <estimate>

## Task

<What was done, with commits.>

## Role

<How the role was kept.>

## Context

<What the context held, and anything in it that turned out not to be true.>

## Constraints

<How each constraint was kept.>

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| <hh:mm:ss> | `<skill>` | <files> | Nothing | <finding> |

## Summary

### Verified

1. **<Check name>.** <One line on the result.>

```text
$ <command>
<full output>
$ echo $?
<its exit code, where the check names one>
```

### Deviations

1. <One departure, or one choice the handoff left open, and why.>

### Spent against projected

- **Wall-clock:** <actual, against projected>
- **Compute:** <actual, against projected>
- **Erik's attention:** <actual, against projected>
- **Context and tokens:** <actual, against projected>
- **The record:** <actual, against projected>
- **Scope:** <actual, against projected>
- **Account usage:** <actual, against projected>
````
