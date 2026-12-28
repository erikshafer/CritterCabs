# Box 6 · pass 1 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the ten files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its four files with its command, check all fourteen hashes, and commit the four.
4. Make the edits in the four docs files from the handoff's own lines, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye. While the tests run, watch the processes called `CritterCabs.Fleet` and `CritterCabs.Simulator` from outside, since two whole companies at once, each losing a copy of Fleet, were not tried on Windows.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
8. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 15 to 35 minutes. Box 5's pass 1, the last like pass, ran its suite in 54 seconds, and its plan projected 8 to 20 minutes. This one has a longer suite and a run of the simulator by hand.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and two whole companies side by side, one run of a single-file script, one run of the AppHost of a few minutes, a download of about 116 MB, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 11 new files, the ten from the appendices and this report, and 8 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 19 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `6b30581`.
- The ten files were placed with the handoff's command in Git Bash and committed as `9a99983`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. All fourteen hashes matched, and its four files were committed as `197e875`.
- The four docs files were edited, with 2026-12-27 as the day, and committed as `6d27c87`. Every line to be replaced was there word for word, once.
- Checks 1 to 8 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC as written. The suite took 2 minutes 10 seconds there.

Nothing in the handoff turned out not to be true. Its two runs of 10 minutes, the run with 50 drivers, the two faults and the 20 runs of the suite were not repeated, and the numbers for them are its own, from Linux.

### Two whole companies at once, on Windows

Both tests that kill a copy of Fleet passed. A throwaway script outside the repo listed the processes five times a second. The first company is the one with the twelve terminals, and the second is the simulator's:

| Time (UTC) | First company | Second company |
|---|---|---|
| 05:53:53.8 to 05:53:54.3 | Two copies of Fleet and Dispatch start | The same |
| 05:53:57.9 | | The simulator starts |
| 05:54:03.9 | One copy of Fleet is gone | |
| 05:54:13.1 | | One copy of Fleet is gone |
| 05:54:18.5 | All of it has ended | |
| 05:55:34.7 | | The simulator ends |
| 05:55:41.6 | | All of it has ended |

So there were four copies of Fleet at most, and each kill took one copy of its own company. The simulator ran for 97 seconds, 82 of them with one copy of Fleet.

### The run by hand

It had 52 rides: 47 dropped off and 5 cancelled. No copy of Fleet was killed in it. All 20 terminals kept their first stream. PostgreSQL's log showed no refused connection.

**A look starts no trace.** After 15 seconds Aspire's command line listed 141 traces, and none held a GET, though customers were looking at 17 rides by then. The commands were there, and so were 31 traces that run through both services.

### What the review found

No fault that stops the pass. This comes from reading the fourteen files, beside the runs above. Three things for the look-over to weigh:

1. **The test doesn't check that its kill hit anything of the simulator's.** It waits 15 seconds, kills a copy, and wants exit code 0. It would also pass if no ride was open then and no stream broke. The simulator counts the streams, and 20 drivers who opened more than 20 would show it, but the test doesn't look, and the simulator's log is not in its output. In the run by hand 9 rides were looking for a cab and 12 had one after 20 seconds, so the kill most likely lands among open rides.
2. **`Terminal.cs` never disposes its `SocketsHttpHandler`.** It gives each new channel one of its own, and the channel leaves it alone unless `DisposeHttpClient` is set, which is false by default, as Grpc.Net.Client's documentation says. So each new call of a terminal leaves a handler behind. With a stream or two for each terminal that is nothing. A terminal that calls every 2 seconds for as long as Fleet is away would pile them up. That was not tried.
3. **A GET that fails starts no trace either.** That follows from the new rule in `Defaults.cs`, which the handoff names for every GET. The services' logs still have it.

### On JasperFx products

No new finding.

## Constraints

- Only the 19 paths of check 1 were touched. No pin moved, and the specs, the slices, the board files, the canvas, the glossary, the charter, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Only the AppHost that the pass started was stopped. After the suite, and again after the AppHost, the containers, volumes and networks were the same as before, and none of the company's processes was left.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 05:57:00 | `handoff-lint` | This handoff at `1afcee8`, and the 14 files at `6d27c87` | Nothing | No findings, exit 0 |
| 05:57:14 | `wolverine-integrations-grpc` | `Terminal.cs`, `Driver.cs`, the simulator's project file | Nothing | Kept privately |
| 05:57:14 | `wolverine-integrations-aspire` | The AppHost's `Program.cs`, `Defaults.cs` | Nothing | Kept privately |
| 05:57:14 | `wolverine-observability-opentelemetry-setup` | `Defaults.cs` | Nothing | Kept privately |
| 05:57:14 | `wolverine-testing-with-aspire` | `SimulatedDay.cs`, `WholeCompany.cs` | Nothing | Kept privately |

The times are those of the commands that read the skills. `wolverine-integrations-aspire` was read up to its part on CritterWatch, which this pass doesn't touch. These come close and were not used: `wolverine-observability-grafana-dashboard-templates`, `wolverine-observability-metrics-and-auditing`, `wolverine-observability-command-line-diagnostics`, `wolverine-integrations-critterwatch-setup`, `critterwatch-install`, `wolverine-handlers-sagas`, `wolverine-messaging-logical-deduplication`, `wolverine-testing-with-tunit`, `fisher-setup-and-decision-guide` and `polecat-setup-and-decision-guide`.

## Summary

**The simulator runs the company on Erik's PC as in the cloud: 20 drivers and 25 customers, started with Aspire's command for the dashboard's button, and every ride came to its end.** All fourteen hashes match, the build has no warnings, and all 385 tests pass, with none skipped. The handoff worked on Windows as written, and nothing stopped the pass. Box 6's good state 1 is met.

**The new test passed on Windows on its first run,** while a second whole company ran beside it and lost a copy of Fleet too.

The review found no fault that stops the pass, and three things to weigh, under Context in the report. The first: the new test doesn't check that its kill broke a stream or met an open ride.

### Verified

`BASE` is `1afcee841c6ad575f73e2ad36709f3ec37147e07`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `6d27c87`. `$S` is a temporary folder outside the repo.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 19 the handoff names, and nothing else.

```text
$ git diff --name-only --no-renames BASE...HEAD
AGENTS.md
CritterCabs.slnx
README.md
docs/handoffs/box-6-pass-1-report.md
docs/open-items.md
docs/state.md
src/CritterCabs.AppHost/Program.cs
src/CritterCabs.ServiceDefaults/Defaults.cs
src/CritterCabs.Simulator/Chance.cs
src/CritterCabs.Simulator/Company.cs
src/CritterCabs.Simulator/CritterCabs.Simulator.csproj
src/CritterCabs.Simulator/Customer.cs
src/CritterCabs.Simulator/Day.cs
src/CritterCabs.Simulator/Driver.cs
src/CritterCabs.Simulator/Program.cs
src/CritterCabs.Simulator/Tally.cs
src/CritterCabs.Simulator/Terminal.cs
tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

2. **The hashes.** All fourteen match. `diff --strip-trailing-cr` against the handoff's list, with the `*` taken out, printed nothing.

```text
$ sha256sum <the 14 files>
cf480a3faadf78f737baac78a91c8708fe60f412c25de130d6e970e310e1751d *src/CritterCabs.Simulator/CritterCabs.Simulator.csproj
9290ca2b04c42aea5b41812d82495f9b1d113592c2dfacc62bfc136fd0866392 *src/CritterCabs.Simulator/Program.cs
86f78fec34b925e4a12c7cba1c015e775edeb20d197f7f86452c4d8e66a2a2ef *src/CritterCabs.Simulator/Day.cs
5bce983a73b4c8593fc22e13d6bcc2e21033415854632c8c2e83fadefb305b03 *src/CritterCabs.Simulator/Driver.cs
e7066d809236ab83ca3c0e301bdcddcfccc012f451ad0125108de4a7ceb99cf0 *src/CritterCabs.Simulator/Terminal.cs
a82029517f19fa50c547fda0aeb14513196c0e59c1e082876ada1a259775c7bf *src/CritterCabs.Simulator/Customer.cs
a706d371bcc837a7ad5c24107923bd17f890601b1b6fb6078d68cf43e35a4354 *src/CritterCabs.Simulator/Company.cs
bad47df05b19c80899f60c8f46451a17fa53eb6fab0eb304920b4eb9eb197e33 *src/CritterCabs.Simulator/Chance.cs
227f0c36df91cc58925c66d929f6956ced0507c52ce6aee9206ef1f670d3f60b *src/CritterCabs.Simulator/Tally.cs
311ccf4f8b39813c97bc3f0efe3a5632086c03e291d75cc09ed547df2b8a31b8 *tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs
2f27c4e23a1e0b405ea1da25f44f7f9b5e7c6c0dde4e32d93624de290f014666 *CritterCabs.slnx
fe20bb1e1e68984eb92e50050217e39dc68f3686cd9bda52b86b3caa375e0c93 *src/CritterCabs.AppHost/Program.cs
b78af9ddc7947f251cb61322aef553c80affd38642e56d628020619ca66a720b *src/CritterCabs.ServiceDefaults/Defaults.cs
5ceb55ec2ce6ba9a790ddc2f538849ee2186eff106887024894ebe3efc005380 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

3. **The edits.** The handoff's lines with the day in place of `DATE`, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-| `src/` | The services, one project each, and four more: what they have to agree on, what lets them be watched, the CritterWatch console, and the AppHost that starts them all |
+| `src/` | The services, one project each, and five more: what they have to agree on, what lets them be watched, the CritterWatch console, the simulator that plays the drivers and the customers, and the AppHost that starts them all |
-- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gave a cab's terminal a gRPC stream on which Fleet pushes the driver's screen, and has [its retrospective](docs/retros/box-5.md) too. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gave a cab's terminal a gRPC stream on which Fleet pushes the driver's screen, and has [its retrospective](docs/retros/box-5.md) too. The sixth adds a simulator, which plays the drivers and the customers. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **To see it at work,** press Start at `simulator` on the dashboard, and open its log there. It puts 20 cabs on shift and lets 25 customers ask for rides, until you press Stop. With `-- --Simulator:Seconds=60` after the command above, it asks for rides for a minute, sees them all to their end, and says whether all was well. `Simulator:Cabs` and `Simulator:Customers` change how many there are.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, Simulator plays the drivers and the customers from outside, and AppHost starts them all |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+The simulator of box 6 is the first such program, and copes with these by one rule: its driver goes by the screen alone, and sends again what doesn't show there within 2 seconds. A real terminal or a page still has to know them all.
+
-- **About 75 terminals that look at once use up PostgreSQL's 100 connections.** Each look takes one, the company holds almost 40 before the first terminal calls, and streams that were woken together go on looking together. On two copies of Fleet, 50 streams had no connection refused, 75 had 3, 100 had 34 in one trial and 166 in another, and 300 had about 800. No terminal got an error from that, and an offer still came after 0.04 seconds, as the median. But in one run a copy could not write its heartbeat, and after 5 seconds without one it counts as dead. Tried on 2026-12-27. A cap on each copy's pool (`Maximum Pool Size`), a higher limit in PostgreSQL, or looks spread out in time should mend it. None was tried.
+- **About 75 terminals that look at once use up PostgreSQL's 100 connections.** Each look takes one, the company holds almost 40 before the first terminal calls, and streams that were woken together go on looking together. On two copies of Fleet, 50 streams had no connection refused, 75 had 3, 100 had 34 in one trial and 166 in another, and 300 had about 800. No terminal got an error from that, and an offer still came after 0.04 seconds, as the median. But in one run a copy could not write its heartbeat, and after 5 seconds without one it counts as dead. Tried on 2026-12-27. A cap on each copy's pool (`Maximum Pool Size`), a higher limit in PostgreSQL, or looks spread out in time should mend it. None was tried. The simulator's drivers do more than look: when 50 of them came at the same instant, with 60 customers, PostgreSQL refused 32 connections in the first second. Every ride still ended. With 20 drivers none was refused in 10 minutes.
-- **Each look at a screen over HTTP is a trace in Aspire's dashboard,** which would soon hold little else. `Defaults.cs` can leave them out, as it leaves out the health check. That comes from reading the code, and was not tried.
-Box 6: three sessions at most, none spent. **Its goal: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard.** Its exit: in a run of 10 minutes, with a copy of Fleet killed on the way, every ride ends, with a drop-off, a cancel or no cab found, and a short version of that is a test.
+Box 6: three sessions at most, one spent. **Its goal: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard.** Its exit: in a run of 10 minutes, with a copy of Fleet killed on the way, every ride ends, with a drop-off, a cancel or no cab found, and a short version of that is a test.
-1. The simulator, on the calls as they are: the drivers' screens over the gRPC stream, and all else over HTTP. A test starts it and kills a copy of Fleet.
+1. The simulator, on the calls as they are: the drivers' screens over the gRPC stream, and all else over HTTP. A test starts it and kills a copy of Fleet. Met on 2026-12-27.
+| 6 | 1 | 2026-12-27 | The simulator: 20 drivers and 25 customers run the company by themselves, started from the dashboard, and a test kills a copy of Fleet meanwhile: good state 1 |
```

4. **The build.** No warnings and no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  Restored C:\Code\CritterCabs\src\CritterCabs.Simulator\CritterCabs.Simulator.csproj (in 54 ms).
  9 of 10 projects are up-to-date for restore.
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.Console -> C:\Code\CritterCabs\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.AppHost -> C:\Code\CritterCabs\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Simulator -> C:\Code\CritterCabs\src\CritterCabs.Simulator\bin\Debug\net11.0\CritterCabs.Simulator.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:04.02
$ echo $?
0
```

5. **The tests.** 385 in all, and all passed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

Its summary:

```text
Test run summary: Passed!
  total: 385
  failed: 0
  succeeded: 385
  skipped: 0
  duration: 2m 10s 007ms
```

6. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-6-pass-1.md --base BASE --against HEAD
docs/handoffs/box-6-pass-1.md at 1afcee8, against docs/handoffs/template.md at 1afcee8
docs/handoffs/box-6-pass-1.md:180: note: same at 6d27c87: src/CritterCabs.Simulator/CritterCabs.Simulator.csproj
docs/handoffs/box-6-pass-1.md:181: note: same at 6d27c87: src/CritterCabs.Simulator/Program.cs
docs/handoffs/box-6-pass-1.md:182: note: same at 6d27c87: src/CritterCabs.Simulator/Day.cs
docs/handoffs/box-6-pass-1.md:183: note: same at 6d27c87: src/CritterCabs.Simulator/Driver.cs
docs/handoffs/box-6-pass-1.md:184: note: same at 6d27c87: src/CritterCabs.Simulator/Terminal.cs
docs/handoffs/box-6-pass-1.md:185: note: same at 6d27c87: src/CritterCabs.Simulator/Customer.cs
docs/handoffs/box-6-pass-1.md:186: note: same at 6d27c87: src/CritterCabs.Simulator/Company.cs
docs/handoffs/box-6-pass-1.md:187: note: same at 6d27c87: src/CritterCabs.Simulator/Chance.cs
docs/handoffs/box-6-pass-1.md:188: note: same at 6d27c87: src/CritterCabs.Simulator/Tally.cs
docs/handoffs/box-6-pass-1.md:189: note: same at 6d27c87: tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs
docs/handoffs/box-6-pass-1.md:190: note: same at 6d27c87: CritterCabs.slnx
docs/handoffs/box-6-pass-1.md:191: note: same at 6d27c87: src/CritterCabs.AppHost/Program.cs
docs/handoffs/box-6-pass-1.md:192: note: same at 6d27c87: src/CritterCabs.ServiceDefaults/Defaults.cs
docs/handoffs/box-6-pass-1.md:193: note: same at 6d27c87: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
No findings.
$ echo $?
0
```

7. **The working tree.** Clean, at `6d27c87` and again after the report's commit.

```text
$ git status --porcelain
```

8. **The simulator from the dashboard.** It was started with the handoff's command, not with a press on the button. The verdict came 1 minute 47 seconds after the start. The log was read with `logs simulator`, which breaks its lines at the width of the console.

```text
$ dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo
Scanning for running AppHosts...
Starting resource 'simulator'...
✅ Resource 'simulator' started successfully.
$ dotnet tool exec Aspire.Cli@17.0.2 --yes -- logs simulator --non-interactive --nologo
...
[simulator] 00:01:47  == 52 rides: 0 looking for a cab, 0 on the way, 0 on board, 47 dropped off, 5 cancelled, 0 with no cab found. The drivers: 52 yes, 9 no, 7
no answer. 20 streams opened
[simulator] 00:01:47  == From the request to a cab: 3.2 seconds as the median, 81.7 at most
[simulator] 00:01:47  == From the yes to the address: 0.0 seconds as the median, 0.5 at most
[simulator] 00:01:47  == Refused 8 times: There is no such terminal
[simulator] 00:01:47  All is well: every ride has ended, and every driver is home
```

9. **CI.** Run [52235500717](https://github.com/erikshafer/CritterCabs/actions/runs/52235500717) at `6d27c87`, the last commit pushed before this Summary was written: its check `build-and-specs` passed in 3 minutes 37 seconds.
10. **The report** has this handoff's four headings, and then the Summary with its three.
11. **The pull request** is [erikshafer/CritterCabs#86](https://github.com/erikshafer/CritterCabs/pull/86), from the branch to `main`.

### Deviations

1. The AppHost was stopped with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`, not with Ctrl+C, which could not be sent to a run in the background. It ended with exit code 0.
2. The simulator's log was read with Aspire's command line, not on the dashboard's page.
3. `DATE` is 2026-12-27, the day in US Central when the pass began and the edits were made. The report was written just after midnight there.
4. The suite ran with `BOBCAT_SPEC_CONSOLE_FILE` set, as in the last pass, so that the specs' steps went to a file outside the repo.
5. `handoff-lint`, the push and check 8 ran at the same time. The pull request was opened before check 8 had its verdict, so that CI could start.

### Spent against projected

- **Wall-clock:** About 8 minutes from the plan's commit to this report, against 15 to 35 minutes.
- **Compute:** As projected: one build, one run of the suite, one run of the script, one run of the AppHost of about 2 and a half minutes, the one download, and short CI runs.
- **Erik's attention:** None so far, as projected. One read and one merge verdict are left.
- **Context and tokens:** One session, inside one context window, as projected.
- **The record:** 11 new files and 8 edited ones, as projected, in five commits on one branch, with one pull request.
- **Scope:** The 19 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
