# Box 6 · pass 1 — The simulator

*Drafted 2026-12-27 in a cloud thread, after box 5's close and Erik's cards on box 6, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-6/pass-1-the-simulator`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Add a program that plays the drivers and the customers, so that the company runs by itself. Someone starts it with one button on Aspire's dashboard, and 20 cabs go on shift and drive 25 customers around, with noes, cancels and drivers who go home and come back. When a copy of Fleet is killed, they go on. Given a time, it sees every ride to its end and says whether all was well, and a test uses that.

It is a program from outside, and no slice. The Event Model stays as it is, and so do the projects of Fleet and Dispatch. What they share for the dashboard, `Defaults.cs`, changes in one rule. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-6-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place ten files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Make the folder `src/CritterCabs.Simulator` first. Place each file with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. All are new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-6-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Simulator/CritterCabs.Simulator.csproj` | New: the project. It references the contracts, and no service |
| B | `src/CritterCabs.Simulator/Program.cs` | New: its settings, and its exit code |
| C | `src/CritterCabs.Simulator/Day.cs` | New: a run from start to end, and the comparison at its end |
| D | `src/CritterCabs.Simulator/Driver.cs` | New: one driver, who goes by the screen |
| E | `src/CritterCabs.Simulator/Terminal.cs` | New: the cab's terminal, which holds the stream open |
| F | `src/CritterCabs.Simulator/Customer.cs` | New: one customer, with a phone |
| G | `src/CritterCabs.Simulator/Company.cs` | New: the calls over HTTP, sent until there is an answer |
| H | `src/CritterCabs.Simulator/Chance.cs` | New: what nobody plans |
| I | `src/CritterCabs.Simulator/Tally.cs` | New: what was seen, the lines in the log, and the verdict |
| J | `tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs` | New: the test: a short run, with a copy of Fleet killed |

**Then patch four files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-6-pass-1.md | git apply
```

| File | Change |
|---|---|
| `CritterCabs.slnx` | The new project |
| `Program.cs` of the AppHost | The simulator, which waits for someone to press Start |
| `Defaults.cs` | A request that only reads starts no trace |
| `WholeCompany.cs` | A test can give the AppHost settings |

```patch
diff --git a/CritterCabs.slnx b/CritterCabs.slnx
index bf54668..1c19ea7 100644
--- a/CritterCabs.slnx
+++ b/CritterCabs.slnx
@@ -7,4 +7,5 @@
     <Project Path="src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
     <Project Path="src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj" />
+    <Project Path="src/CritterCabs.Simulator/CritterCabs.Simulator.csproj" />
   </Folder>
   <Folder Name="/tests/">
diff --git a/src/CritterCabs.AppHost/Program.cs b/src/CritterCabs.AppHost/Program.cs
index b0fd2f3..a82fc0b 100644
--- a/src/CritterCabs.AppHost/Program.cs
+++ b/src/CritterCabs.AppHost/Program.cs
@@ -20,4 +20,13 @@ ReportsToConsole(fleet);
 ReportsToConsole(dispatch);
 
+// Drivers and customers that run the company by themselves, once someone starts them on the dashboard. They know of it what a
+// terminal and a customer's phone would. Simulator:Seconds, Simulator:Cabs and Simulator:Customers can be given to this program
+var simulator = builder.AddDotnetProject("simulator", "../CritterCabs.Simulator/CritterCabs.Simulator.csproj")
+    .WithEnvironment("Simulator__Fleet", fleet.GetEndpoint("http"))
+    .WithEnvironment("Simulator__Terminals", fleet.GetEndpoint("grpc"))
+    .WithEnvironment("Simulator__Dispatch", dispatch.GetEndpoint("http"))
+    .WithExplicitStart();
+foreach (var setting in builder.Configuration.GetSection("Simulator").GetChildren()) simulator.WithEnvironment($"Simulator__{setting.Key}", setting.Value);
+
 builder.Build().Run();
 
diff --git a/src/CritterCabs.ServiceDefaults/Defaults.cs b/src/CritterCabs.ServiceDefaults/Defaults.cs
index 88dbba8..c8256bd 100644
--- a/src/CritterCabs.ServiceDefaults/Defaults.cs
+++ b/src/CritterCabs.ServiceDefaults/Defaults.cs
@@ -71,6 +71,12 @@ public static class Defaults
             parameters.Kind == ActivityKind.Server && !IsHousekeeping(parameters.Tags) ? SamplingDecision.RecordAndSample : SamplingDecision.Drop);
 
+        // Nothing comes of a look, such as the one a customer's phone takes every second. The dashboard would soon hold little else
         private static bool IsHousekeeping(IEnumerable<KeyValuePair<string, object?>>? tags) =>
-            tags?.FirstOrDefault(tag => tag.Key == "url.path").Value is string path && (path == "/health" || path.StartsWith("/_wolverine"));
+            tags is not null && tags.Any(tag => tag switch
+            {
+                { Key: "http.request.method", Value: "GET" } => true,
+                { Key: "url.path", Value: string path } => path.StartsWith("/_wolverine"),
+                _ => false
+            });
     }
 }
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 29a9358..1112bc3 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -195,8 +195,11 @@ public class Company : IAsyncInitializer, IAsyncDisposable
     public DistributedApplication App => _app!;
 
+    /// <summary>What the AppHost is started with</summary>
+    protected virtual string[] Settings => [];
+
     public async Task InitializeAsync()
     {
         using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
-        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(patience.Token);
+        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(Settings, patience.Token);
         _app = await builder.BuildAsync(patience.Token);
         await _app.StartAsync(patience.Token);
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-28`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `AGENTS.md` | The row for `src/` under "Where things are" is replaced |
| `README.md` | "Where it stands", "What to expect", and the rows for `src` and `tests` under "Where things are" are replaced, and "Run the company" gains a point after "It is ready in about 10 seconds" |
| `docs/open-items.md` | "The first program that starts a shift" gains a paragraph under its heading, its point on 75 terminals gains three sentences, and the point on looks as traces goes, since it is settled |
| `docs/state.md` | The first line under "Box" and good state 1 are replaced, and the ledger gains a row at its end |

```diff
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
+1. The simulator, on the calls as they are: the drivers' screens over the gRPC stream, and all else over HTTP. A test starts it and kills a copy of Fleet. Met on DATE.
+| 6 | 1 | DATE | The simulator: 20 drivers and 25 customers run the company by themselves, started from the dashboard, and a test kills a copy of Fleet meanwhile: good state 1 |
```

**Then run the skill.** Once checks 1 to 5 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 6.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 19 paths, and nothing else:

```text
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

2. `sha256sum` over the 14 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
cf480a3faadf78f737baac78a91c8708fe60f412c25de130d6e970e310e1751d  src/CritterCabs.Simulator/CritterCabs.Simulator.csproj
9290ca2b04c42aea5b41812d82495f9b1d113592c2dfacc62bfc136fd0866392  src/CritterCabs.Simulator/Program.cs
86f78fec34b925e4a12c7cba1c015e775edeb20d197f7f86452c4d8e66a2a2ef  src/CritterCabs.Simulator/Day.cs
5bce983a73b4c8593fc22e13d6bcc2e21033415854632c8c2e83fadefb305b03  src/CritterCabs.Simulator/Driver.cs
e7066d809236ab83ca3c0e301bdcddcfccc012f451ad0125108de4a7ceb99cf0  src/CritterCabs.Simulator/Terminal.cs
a82029517f19fa50c547fda0aeb14513196c0e59c1e082876ada1a259775c7bf  src/CritterCabs.Simulator/Customer.cs
a706d371bcc837a7ad5c24107923bd17f890601b1b6fb6078d68cf43e35a4354  src/CritterCabs.Simulator/Company.cs
bad47df05b19c80899f60c8f46451a17fa53eb6fab0eb304920b4eb9eb197e33  src/CritterCabs.Simulator/Chance.cs
227f0c36df91cc58925c66d929f6956ced0507c52ce6aee9206ef1f670d3f60b  src/CritterCabs.Simulator/Tally.cs
311ccf4f8b39813c97bc3f0efe3a5632086c03e291d75cc09ed547df2b8a31b8  tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs
2f27c4e23a1e0b405ea1da25f44f7f9b5e7c6c0dde4e32d93624de290f014666  CritterCabs.slnx
fe20bb1e1e68984eb92e50050217e39dc68f3686cd9bda52b86b3caa375e0c93  src/CritterCabs.AppHost/Program.cs
b78af9ddc7947f251cb61322aef553c80affd38642e56d628020619ca66a720b  src/CritterCabs.ServiceDefaults/Defaults.cs
5ceb55ec2ce6ba9a790ddc2f538849ee2186eff106887024894ebe3efc005380  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 385`, `failed: 0`, `succeeded: 385` and `skipped: 0`. The 385 are the 255 specs, and 130 tests, of which one is new. Send its output to a file outside the repo. The report gives the summary.
6. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-6-pass-1.md --base BASE --against HEAD` exits 0. A line for each of the 14 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
7. `git status --porcelain` prints nothing.
8. The simulator starts from the dashboard on Erik's PC. Run `dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60`, open the dashboard's address, and press Start at `simulator`. If the pass can't press it, `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo` at the repo root does the same. That is no deviation, and the report says which it was. After about two minutes, in its log on the dashboard, the last line says `All is well: every ride has ended, and every driver is home`. The report gives the last lines, from the one with the number of rides on. Then stop the AppHost with Ctrl+C.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the simulator, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is good state 1 on `docs/state.md`. Until now only tests have used the company, a few cabs at a time. This gives gRPC and the actors real use, which this project is about, and it can be shown in a talk.
- Decided before this pass: the two rulings at the top of `docs/rulings/box-6.md`. Decided with this freeze: the entries under them.
- **What goes over what:**

| Who | Calls | Over |
|---|---|---|
| A driver | The screen, from a stream that stays open | gRPC |
| A driver | Seven: start and end a shift, a position, yes, no, pick-up, drop-off | HTTP, and gRPC too from session 2 on |
| A customer | Three: ask for a ride, see it, cancel it | HTTP |
| The office | Commission a cab, onboard a driver, install a terminal, the board. A no-show and a cab that can't come are its cancels, on the driver's word | HTTP |
| Dispatch and Fleet, for each ride | Six at least: find a free cab, the offer, the yes, its confirmation, the pick-up, the drop-off | gRPC |

- **What is worth Erik's look.**
  - **The driver knows only the screen.** No answer to a call tells a driver what comes next. That deals with nearly every wait in `docs/open-items.md` in one way: what doesn't show within 2 seconds is sent again. A second run takes over the cabs of the first in the same way, also in the middle of a ride.
  - **It judges the company itself.** At the end each ride has to have ended, no ride may have been in two cabs, and what Dispatch says of a ride has to be what its driver did. Its exit code says whether all of that holds.
  - **Every run is another one.** Nothing fixes the chances, so a run that goes wrong can't be played again. Its log and the services' own have to do.
  - **A look starts no trace any more.** A customer looks about every 1.5 seconds, and before, each look was a trace on the dashboard. That holds for every GET to both services, also the office's board. The dashboard showed none of them in a trial, and still showed each command and each call between the services.
- **Not chosen:**
  - **To start it with the company.** The tests count on a company with no cab, and so does whoever wants to try a call by hand.
  - **To play it inside the end-to-end tests only.** That can't be shown to anybody.
  - **The commands' own C# types,** from the two services. It would be shorter by a few lines, and the simulator would then no longer stand for a program that somebody else wrote.
- **Tried with the AppHost,** in a cloud container with 4 cores, two copies of Fleet, and one of them killed after 3 minutes and not started again:

| Run | Rides | Ended | From the request to a cab, median and most | From the yes to the address, median and most |
|---|---|---|---|---|
| 10 minutes, a first version of the simulator | 566 | 490 dropped off, 76 cancelled | 3.0 and 45.2 seconds | 0.0 and 4.7 seconds |
| 10 minutes, these files, started as the button does | 561 | 481 dropped off, 80 cancelled | 2.9 and 82.9 seconds | 0.0 and 4.8 seconds |

- **What the runs showed.**
  - **No ride was lost, and no connection to PostgreSQL was refused.** Six or seven terminals had to open their stream again after the kill.
  - **The longest waits for a cab come from offers that get no answer.** Each costs the ride up to 40 seconds. A ride that finds no free cab waits too: it looks again after 30 to 35 seconds, also when a cab comes free meanwhile. In the look-over's run of 10 minutes one ride met three offers without an answer, and waited 119 seconds.
  - **Stopped in the middle and started again,** the second run took over eight cabs with a customer on board and one on its way to one, and went on with them.
  - **50 drivers and 60 customers are too many at the start.** All 88 rides ended, but in the first second PostgreSQL refused 32 connections, though 50 streams that only stood open had none refused in box 5. `docs/open-items.md` has what may mend it. So the simulator plays 20 unless told otherwise.

- **What the test doesn't catch.** Two faults were put into the services, one at a time. With every eighth drop-off lost in Dispatch, the simulator named the rides, said `Not all is well` and ended with exit code 1. With every eighth yes lost in Fleet, it named the rides and said the same. That one ride is never in two cabs is checked too, but no fault was tried for it. What a run doesn't meet by chance, it doesn't see. And since it is patient, it says nothing when all is only slow: the waits are in its last lines, with no limit on them.
- **No new finding** in a JasperFx product.
- **The canvas and the board files** are not touched.
- Not in this pass: the drivers' calls over gRPC, which are session 2, a kill by the simulator itself, more than 20 cabs at a time, any other change to Fleet or Dispatch, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.3, Marten 10.7.0, Aspire 17.0.2 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run 20 times on these files, 19 of them in two copies of the repo side by side: `total: 385, failed: 0, succeeded: 385, skipped: 0` each time, in 3 minutes 38 seconds at most. Alone it took 1 minute 57 seconds.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - The look-over of this handoff then changed two time limits, in `Day.cs` and in `SimulatedDay.cs`. Before, a ride that needed more than 2 minutes at the end made the simulator say `Not all is well`, though nothing was wrong. In a small model of the searches that was about 1 run in 270 of the test. The numbers above are from before that change.
  - Not tried: this handoff on Windows.
- **Pins stay** as they are. WolverineFx 7.4.3, Marten 10.7.0 and Aspire 17.0.2 are the newest stable ones on NuGet on 2026-12-28 at 04:22 UTC.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-28 05:03 | `handoff-lint` | This handoff, as a draft, and the 14 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No slice, no spec, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the charter, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC support, Aspire, or OpenTelemetry, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Simulator/CritterCabs.Simulator.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <!-- Only the contracts. It is a program from outside, and knows of the services what a terminal and a customer's phone would -->
  <ItemGroup>
    <ProjectReference Include="../CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
  </ItemGroup>

</Project>
````

## Appendix B — `src/CritterCabs.Simulator/Program.cs`

````csharp
using System.Runtime.InteropServices;
using CritterCabs.Simulator;
using Microsoft.Extensions.Configuration;

// Plays the drivers and the customers, against services that run already. It knows of them only their addresses
var settings = new ConfigurationBuilder().AddEnvironmentVariables().AddCommandLine(args).Build().GetSection("Simulator");
Uri Address(string name) => new(settings[name] ?? throw new InvalidOperationException($"An address is missing. It is the setting Simulator:{name}"));

var company = new Company(Address("Fleet"), Address("Terminals"), Address("Dispatch"));

// Without a time it goes on until someone stops it. With one it sees every ride to its end, sends the drivers home, and says
// whether all was well
var time = settings.GetValue<double?>("Seconds") is { } seconds ? TimeSpan.FromSeconds(seconds) : Timeout.InfiniteTimeSpan;
var day = new Day(company, settings.GetValue<int?>("Cabs") ?? 20, settings.GetValue<int?>("Customers") ?? 25);

using var stop = new CancellationTokenSource();
using var interrupted = PosixSignalRegistration.Create(PosixSignal.SIGINT, Stop);
using var terminated = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Stop);

try
{
    return await day.RunAsync(time, stop.Token) ? 0 : 1;
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    return 0; // The rides that are open stay open. The next run takes the cabs over as they are
}

void Stop(PosixSignalContext signal)
{
    signal.Cancel = true;
    stop.Cancel();
}
````

## Appendix C — `src/CritterCabs.Simulator/Day.cs`

````csharp
namespace CritterCabs.Simulator;

/// <summary>
/// A working day: the drivers come, the customers ask, and at the end every ride is seen to its end and the drivers go home.
/// </summary>
public class Day(Company company, int cabs, int customers)
{
    /// <summary>
    /// How long the open rides have at the end, and then the drivers. A ride can need more than 2 minutes with nothing wrong, since
    /// each offer that gets no answer costs it up to 40 seconds. What takes longer than this is stuck
    /// </summary>
    private static readonly TimeSpan Patience = TimeSpan.FromMinutes(5);

    private readonly Tally _tally = new();

    /// <summary>Whether all was well</summary>
    public async Task<bool> RunAsync(TimeSpan time, CancellationToken stop)
    {
        using var over = CancellationTokenSource.CreateLinkedTokenSource(stop);
        using var closed = CancellationTokenSource.CreateLinkedTokenSource(over.Token);
        using var home = CancellationTokenSource.CreateLinkedTokenSource(over.Token);

        _tally.Say($"{cabs} drivers and {customers} customers");
        var drivers = AllAsync(cabs, number => new Driver(company, _tally, number).WorkAsync(home.Token, over.Token));
        var asking = AllAsync(customers, _ => new Customer(company, _tally).AskForRidesAsync(closed.Token, over.Token));
        var reporting = ReportAsync(over.Token);

        // Neither ends before its time, unless it fails
        await Task.WhenAny(drivers, asking, Task.Delay(time, stop));
        stop.ThrowIfCancellationRequested();

        _tally.Say("Nobody asks for a ride any more. The open ones go on to their end");
        await closed.CancelAsync();
        await EndsInTimeAsync(asking, "A ride");
        await home.CancelAsync();
        await EndsInTimeAsync(drivers, "A shift");
        await CompareAsync(stop);

        await over.CancelAsync();
        await reporting;
        return _tally.Verdict();

        // One that fails ends the day for all, and not only once the others are done
        async Task AllAsync(int count, Func<int, Task> work) => await Task.WhenAll(Enumerable.Range(1, count).Select(async number =>
        {
            try { await work(number); }
            catch (OperationCanceledException) when (over.IsCancellationRequested) { }
            catch (Exception e)
            {
                _tally.IsWrong($"{e}");
                await over.CancelAsync();
            }
        }));
    }

    private async Task EndsInTimeAsync(Task work, string what)
    {
        try { await work.WaitAsync(Patience); }
        catch (TimeoutException) { _tally.IsWrong($"{what} had not ended after {Patience.TotalMinutes} minutes"); }
    }

    /// <summary>
    /// What Dispatch says of each ride has to be what its driver did. A ride can have been driven after its cancel, when that crossed
    /// the pick-up, and the word of a drop-off can take a few seconds to get to Dispatch.
    /// </summary>
    private async Task CompareAsync(CancellationToken stop)
    {
        var until = DateTime.UtcNow + TimeSpan.FromSeconds(10);
        foreach (var rideId in _tally.Rides)
        {
            while (true)
            {
                var (status, driven) = (await company.StatusOfAsync(rideId, stop), _tally.WasDroppedOff(rideId));
                _tally.Saw(rideId, status);
                if (Tally.IsOver(status) && driven == (status == "Dropped off")) break;

                if (DateTime.UtcNow > until)
                {
                    _tally.IsWrong($"Dispatch says \"{status}\" of ride {rideId}, and {(driven ? "a" : "no")} driver has dropped its customer off");
                    break;
                }
                await Task.Delay(TimeSpan.FromSeconds(0.5), stop);
            }
        }
    }

    private async Task ReportAsync(CancellationToken over)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        try { while (await timer.WaitForNextTickAsync(over)) _tally.SayHowItGoes(); }
        catch (OperationCanceledException) { }
    }
}
````

## Appendix D — `src/CritterCabs.Simulator/Driver.cs`

````csharp
using CritterCabs.Contracts;

namespace CritterCabs.Simulator;

/// <summary>
/// One driver, who drives one cab. The driver goes by the terminal's screen alone, and does what it asks for. A 202 says only that a
/// message is saved, so what doesn't show on the screen within 2 seconds is sent again.
/// </summary>
public class Driver(Company company, Tally tally, int number)
{
    private static readonly TimeSpan BeforeItIsSentAgain = TimeSpan.FromSeconds(2);

    private readonly Guid _terminalId = Guid.CreateVersion7();
    private Guid _cabId, _driverId, _shiftId;
    private Terminal _terminal = null!;

    /// <summary>The driver goes home after this many rides, and comes back for another shift</summary>
    private int _ridesLeft;

    /// <summary>A start has been sent, and the screen doesn't show it yet. It can still count</summary>
    private bool _starting;

    /// <summary>What the driver has made up their mind to do about the screen as it is</summary>
    private int _mind;

    public async Task WorkAsync(CancellationToken home, CancellationToken stop)
    {
        // The office's part. An earlier run may have done it already, and the refusal then gives the id
        _cabId = await IdAsync("/cabs", new { cabNumber = number, sentAt = Now }, "cabId");
        _driverId = await IdAsync("/drivers", new { driverNumber = number, sentAt = Now }, "driverId");
        await company.FleetAsync(HttpMethod.Put, $"/cabs/{_cabId}/terminal", new { cabId = _cabId, terminalId = _terminalId, sentAt = Now }, stop);

        // It may also have left the cab on shift
        if (await company.ShiftOfAsync(_cabId, stop) is { } shiftId) TakeShift(shiftId);

        using var off = CancellationTokenSource.CreateLinkedTokenSource(stop);
        _terminal = new Terminal(company.Terminals, _cabId, tally);
        var watching = _terminal.WatchAsync(off.Token);

        ScreenShown? screen = null;
        while (screen is not { Status: "Off shift" } || _starting || !home.IsCancellationRequested)
        {
            var next = await _terminal.NextAsync(screen, BeforeItIsSentAgain, stop);
            var isNew = !Equals(next, screen);
            if (isNew && screen is { Status: "On board" }) tally.DroppedOff(number, screen);

            screen = next;
            if (screen is not null) await DoAsync(screen, isNew, home.IsCancellationRequested, stop);
        }

        await off.CancelAsync();
        await watching;

        async Task<Guid> IdAsync(string path, object command, string id)
        {
            var answer = await company.FleetAsync(HttpMethod.Post, path, command, stop);
            return (answer.IsYes ? answer.Body : answer.Body.GetProperty(id)).GetGuid();
        }
    }

    private async Task DoAsync(ScreenShown screen, bool isNew, bool home, CancellationToken stop)
    {
        var leaves = home || _ridesLeft <= 0;
        switch (screen.Status)
        {
            case "Off shift":
                if (isNew)
                {
                    _starting = false;
                    TakeShift(Guid.CreateVersion7());
                    await Task.Delay(Chance.Seconds(0, 5), stop);
                }
                if (home && !_starting) break;

                _starting = true;
                await SendAsync("shifts", new { cabId = _cabId, shiftId = _shiftId, driverId = _driverId, terminalId = _terminalId, zone = Chance.Zone(), sentAt = Now });
                break;

            case "Free":
                _starting = false;
                if (isNew && screen.HasNotice) tally.LostRide(number, screen);
                if (leaves) await SendAsync($"shifts/{_shiftId}/end", new { cabId = _cabId, shiftId = _shiftId, sentAt = Now });
                else if (isNew) await SendAsync($"shifts/{_shiftId}/zones", new { cabId = _cabId, shiftId = _shiftId, zone = Chance.Zone(), sentAt = Now });
                break;

            case "Offer":
                if (isNew)
                {
                    _mind = leaves ? 1 : Chance.Of(80, 15); // Yes, no, or no answer at all
                    await Task.Delay(Chance.Seconds(0.5, 3), stop);
                    if (!_terminal.Shows(screen)) break;
                    tally.Answered(number, screen, _mind);
                }
                if (_mind < 2)
                    await SendAsync($"offers/{screen.OfferId}/{(_mind == 0 ? "accept" : "decline")}", new { cabId = _cabId, offerId = screen.OfferId, sentAt = Now });
                break;

            case "On the way":
                if (isNew)
                {
                    tally.OnTheWay(number, screen);
                    _mind = Chance.Of(93, 4); // The customer is there, or isn't, or the cab breaks down
                    await _terminal.NextAsync(screen, Chance.Seconds(2, 8), stop);
                    if (!_terminal.Shows(screen)) break; // The customer has cancelled
                }
                if (_mind == 0) await SendAsync($"rides/{screen.RideId}/pick-up", new { cabId = _cabId, rideId = screen.RideId, sentAt = Now });
                else await CancelAsync(_mind == 1 ? CancelReasons.NoShow : CancelReasons.CabCantCome); // The driver calls the office
                break;

            case "On board":
                if (isNew)
                {
                    tally.OnBoard(number, screen);
                    await Task.Delay(Chance.Seconds(3, 12), stop);
                    _ridesLeft--;
                }
                await SendAsync($"rides/{screen.RideId}/drop-off", new { cabId = _cabId, rideId = screen.RideId, sentAt = Now });
                break;
        }

        async Task SendAsync(string path, object command)
        {
            var answer = await company.FleetAsync(HttpMethod.Post, $"/cabs/{_cabId}/{path}", command, stop);
            if (!answer.IsYes) tally.Refused(answer.Reason);
        }

        async Task CancelAsync(string reason)
        {
            var answer = await company.DispatchAsync(HttpMethod.Post, $"/rides/{screen.RideId}/cancel", new { rideId = screen.RideId, reason }, stop);
            if (!answer.IsYes) tally.Refused(answer.Reason);
        }
    }

    private void TakeShift(Guid shiftId) => (_shiftId, _ridesLeft) = (shiftId, Random.Shared.Next(3, 8));

    private static DateTimeOffset Now => DateTimeOffset.UtcNow;
}
````

## Appendix E — `src/CritterCabs.Simulator/Terminal.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;
using Grpc.Net.Client;

namespace CritterCabs.Simulator;

/// <summary>
/// The terminal of one cab. It holds a gRPC stream open to Fleet, and does what terminal.proto asks of it: it pings, calls again
/// after every end, and gives up on a call that brings no screen within 2 seconds.
/// </summary>
public class Terminal(Uri fleet, Guid cabId, Tally tally)
{
    private volatile ScreenShown? _screen;
    private volatile TaskCompletionSource _changed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Whether this is still what the terminal shows</summary>
    public bool Shows(ScreenShown screen) => screen.Equals(_screen);

    /// <summary>What the terminal shows, as soon as it differs from the last, and otherwise once the time is over</summary>
    public async Task<ScreenShown?> NextAsync(ScreenShown? last, TimeSpan patience, CancellationToken token)
    {
        var changed = _changed.Task;
        if (Equals(_screen, last))
        {
            try { await changed.WaitAsync(patience, token); }
            catch (TimeoutException) { }
        }
        return _screen;
    }

    public async Task WatchAsync(CancellationToken off)
    {
        while (!off.IsCancellationRequested)
        {
            using var channel = GrpcChannel.ForAddress(fleet, new()
            {
                HttpHandler = new SocketsHttpHandler { KeepAlivePingDelay = TimeSpan.FromSeconds(5), KeepAlivePingTimeout = TimeSpan.FromSeconds(5) }
            });
            using var silent = CancellationTokenSource.CreateLinkedTokenSource(off);
            silent.CancelAfter(TimeSpan.FromSeconds(2));
            try
            {
                using var call = new TerminalCalls.TerminalCallsClient(channel).WatchScreen(new() { CabId = $"{cabId}" }, cancellationToken: silent.Token);
                for (var first = true; await call.ResponseStream.MoveNext(CancellationToken.None); first = false)
                {
                    silent.CancelAfter(Timeout.InfiniteTimeSpan);
                    if (first) tally.StreamOpened();
                    _screen = call.ResponseStream.Current;
                    var changed = _changed;
                    _changed = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    changed.SetResult();
                }
            }
            catch (RpcException) { }

            await Task.Delay(TimeSpan.FromSeconds(0.2), CancellationToken.None);
        }
    }
}
````

## Appendix F — `src/CritterCabs.Simulator/Customer.cs`

````csharp
using CritterCabs.Contracts;

namespace CritterCabs.Simulator;

/// <summary>
/// A customer with a phone, who asks for one ride after another and looks how each one stands. A few cancel, some of them with the
/// cab on its way.
/// </summary>
public class Customer(Company company, Tally tally)
{
    public async Task AskForRidesAsync(CancellationToken closed, CancellationToken stop)
    {
        while (true)
        {
            try { await Task.Delay(Chance.Seconds(1, 20), closed); }
            catch (OperationCanceledException) { return; }

            await RideAsync(stop);
        }
    }

    private async Task RideAsync(CancellationToken stop)
    {
        // One id for the ride, however often the request is sent. A new id for each try would bring two cabs
        var (rideId, zone) = (Guid.CreateVersion7(), Chance.Zone());
        await company.DispatchAsync(HttpMethod.Post, "/rides", new { rideId, zone, address = $"{Random.Shared.Next(1, 100)} {zone} Street" }, stop);
        tally.Asked(rideId);

        var cancelsAt = Chance.Of(4, 6) switch { 0 => "Looking for a cab", 1 => "On the way", _ => null };
        while (true)
        {
            await Task.Delay(Chance.Seconds(1, 2), stop);
            var status = await company.StatusOfAsync(rideId, stop);
            tally.Saw(rideId, status);
            if (Tally.IsOver(status)) return;

            if (status == cancelsAt)
                await company.DispatchAsync(HttpMethod.Post, $"/rides/{rideId}/cancel", new { rideId, reason = CancelReasons.CustomerCancelled }, stop);
        }
    }
}
````

## Appendix G — `src/CritterCabs.Simulator/Company.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CritterCabs.Simulator;

/// <summary>What a service answered. A refusal has a reason</summary>
public record Answer(HttpStatusCode Status, JsonElement Body)
{
    public bool IsYes => (int)Status < 300;

    public string Reason => Body.ValueKind == JsonValueKind.Object && Body.TryGetProperty("detail", out var detail) ? $"{detail}" : $"{Status}";
}

/// <summary>
/// The company as seen from outside: Fleet and Dispatch over HTTP, and the address where Fleet takes the terminals' gRPC calls.
/// </summary>
public class Company(Uri fleet, Uri terminals, Uri dispatch)
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(5) };

    public Uri Terminals => terminals;

    public Task<Answer> FleetAsync(HttpMethod method, string path, object? command, CancellationToken token) =>
        SendAsync(method, new Uri(fleet, path), command, token);

    public Task<Answer> DispatchAsync(HttpMethod method, string path, object? command, CancellationToken token) =>
        SendAsync(method, new Uri(dispatch, path), command, token);

    /// <summary>How a ride stands, as its customer reads it</summary>
    public async Task<string> StatusOfAsync(Guid rideId, CancellationToken token) =>
        $"{(await DispatchAsync(HttpMethod.Get, $"/rides/{rideId}", null, token)).Body.GetProperty("status")}";

    /// <summary>The shift that a cab has on the office's board</summary>
    public async Task<Guid?> ShiftOfAsync(Guid cabId, CancellationToken token)
    {
        var board = await FleetAsync(HttpMethod.Get, "/cabs/on-shift", null, token);
        return board.Body.EnumerateArray()
            .Where(cab => cab.GetProperty("cabId").GetGuid() == cabId)
            .Select(cab => (Guid?)cab.GetProperty("shiftId").GetGuid())
            .FirstOrDefault();
    }

    /// <summary>
    /// Sends until there is an answer, since a copy of Fleet can die with the call, and PostgreSQL can be away. Whatever is sent here
    /// can be sent twice, and changes nothing the second time.
    /// </summary>
    private async Task<Answer> SendAsync(HttpMethod method, Uri address, object? command, CancellationToken token)
    {
        for (var tries = 1; ; tries++)
        {
            try
            {
                using var request = new HttpRequestMessage(method, address) { Content = command is null ? null : JsonContent.Create(command) };
                using var response = await _http.SendAsync(request, token);
                if ((int)response.StatusCode < 500)
                {
                    var body = await response.Content.ReadAsStringAsync(token);
                    return new Answer(response.StatusCode, body.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(body));
                }
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException && !token.IsCancellationRequested) { }

            if (tries % 20 == 0) Console.WriteLine($"No answer yet from {address}, after {tries} tries");
            await Task.Delay(TimeSpan.FromSeconds(0.5), token);
        }
    }
}
````

## Appendix H — `src/CritterCabs.Simulator/Chance.cs`

````csharp
namespace CritterCabs.Simulator;

/// <summary>What nobody plans: how long something takes, where somebody is, and what they feel like.</summary>
public static class Chance
{
    private static readonly string[] Zones = ["Harbour", "Old Town", "Station", "Airport"];

    public static TimeSpan Seconds(double from, double to) => TimeSpan.FromSeconds(from + Random.Shared.NextDouble() * (to - from));

    public static string Zone() => Zones[Random.Shared.Next(Zones.Length)];

    public static int Of(params ReadOnlySpan<int> percents)
    {
        var rest = Random.Shared.Next(100);
        for (var i = 0; i < percents.Length; i++)
            if ((rest -= percents[i]) < 0) return i;
        return percents.Length;
    }
}
````

## Appendix I — `src/CritterCabs.Simulator/Tally.cs`

````csharp
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.RegularExpressions;
using CritterCabs.Contracts;

namespace CritterCabs.Simulator;

/// <summary>What the drivers and the customers have seen, for the lines on the console and for the verdict at the end.</summary>
public partial class Tally
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ConcurrentDictionary<Guid, Ride> _rides = new();
    private readonly ConcurrentDictionary<string, int> _cabOf = new();
    private readonly ConcurrentDictionary<int, TimeSpan> _saidYes = new();
    private readonly ConcurrentQueue<TimeSpan> _untilConfirmed = new();
    private readonly ConcurrentDictionary<string, int> _refusals = new();
    private readonly ConcurrentQueue<string> _wrong = new();
    private readonly ConcurrentDictionary<string, byte> _droppedOff = new();
    private readonly int[] _answers = new int[3];
    private int _streams;

    /// <summary>A ride as its customer sees it, and how long they waited until a cab was on its way</summary>
    private record Ride(string Status, TimeSpan AskedAt, TimeSpan? Waited = null);

    public ICollection<Guid> Rides => _rides.Keys;

    public static bool IsOver(string status) => status is "Dropped off" or "Cancelled" or "No cab found";

    public bool WasDroppedOff(Guid rideId) => _droppedOff.ContainsKey($"{rideId}");

    public void Say(string line) => Console.WriteLine($"{_clock.Elapsed:hh\\:mm\\:ss}  {line}");

    public void IsWrong(string what) => _wrong.Enqueue(what);

    public void StreamOpened() => Interlocked.Increment(ref _streams);

    public void Asked(Guid rideId) => _rides[rideId] = new Ride("Looking for a cab", _clock.Elapsed);

    public void Saw(Guid rideId, string status)
    {
        var was = _rides[rideId];
        _rides[rideId] = was with { Status = status, Waited = was.Waited ?? (status is "On the way" or "On board" ? _clock.Elapsed - was.AskedAt : null) };
    }

    public void Answered(int cab, ScreenShown screen, int answer)
    {
        Interlocked.Increment(ref _answers[answer]);
        if (answer == 0) _saidYes[cab] = _clock.Elapsed;
        Say($"Cab {cab} {answer switch { 0 => "says yes", 1 => "says no", _ => "does not answer" }}: a ride from {screen.Zone}");
    }

    public void OnTheWay(int cab, ScreenShown screen)
    {
        if (_saidYes.TryRemove(cab, out var yes)) _untilConfirmed.Enqueue(_clock.Elapsed - yes);
        Say($"Cab {cab} is on the way to {screen.Address}");
    }

    public void OnBoard(int cab, ScreenShown screen)
    {
        if (_cabOf.GetOrAdd(screen.RideId, cab) is var other && other != cab) IsWrong($"Ride {screen.RideId} is in cab {other} and in cab {cab}");
        Say($"Cab {cab} has its customer on board");
    }

    public void DroppedOff(int cab, ScreenShown screen)
    {
        _droppedOff[screen.RideId] = 0;
        Say($"Cab {cab} has dropped its customer off");
    }

    public void LostRide(int cab, ScreenShown screen) => Say($"Cab {cab} is free again: {screen.Notice}");

    public void Refused(string reason) => _refusals.AddOrUpdate(Number().Replace(reason, "N"), 1, (_, times) => times + 1);

    public void SayHowItGoes()
    {
        var by = _rides.Values.CountBy(ride => ride.Status).ToDictionary();
        int Of(string status) => by.GetValueOrDefault(status);
        Say($"== {_rides.Count} rides: {Of("Looking for a cab")} looking for a cab, {Of("On the way")} on the way, {Of("On board")} on board, " +
            $"{Of("Dropped off")} dropped off, {Of("Cancelled")} cancelled, {Of("No cab found")} with no cab found. " +
            $"The drivers: {_answers[0]} yes, {_answers[1]} no, {_answers[2]} no answer. {_streams} streams opened");
    }

    /// <summary>The last lines, and whether all was well</summary>
    public bool Verdict()
    {
        SayHowItGoes();
        Say($"== From the request to a cab: {Times(_rides.Values.Select(ride => ride.Waited).OfType<TimeSpan>())}");
        Say($"== From the yes to the address: {Times(_untilConfirmed)}");
        foreach (var (reason, times) in _refusals) Say($"== Refused {times} times: {reason}");
        foreach (var wrong in _wrong) Say($"WRONG: {wrong}");
        Say(_wrong.IsEmpty ? "All is well: every ride has ended, and every driver is home" : "Not all is well");
        return _wrong.IsEmpty;

        static string Times(IEnumerable<TimeSpan> all) =>
            all.Select(time => time.TotalSeconds).Order().ToArray() is { Length: > 0 } sorted
                ? $"{sorted[sorted.Length / 2]:0.0} seconds as the median, {sorted[^1]:0.0} at most"
                : "never";
    }

    [GeneratedRegex(@"\d+")]
    private static partial Regex Number();
}
````

## Appendix J — `tests/CritterCabs.EndToEnd.Specs/SimulatedDay.cs`

````csharp
using Aspire.Hosting.ApplicationModel;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// The simulator plays the drivers and the customers for a short while, as when someone starts it on Aspire's dashboard. It says
/// itself whether every ride has ended as it should, and its exit code is 0 only then.
/// </summary>
[ClassDataSource<ShortDay>(Shared = SharedType.PerClass)]
public class SimulatedDay(ShortDay company)
{
    [Test]
    public async Task Every_ride_ends_though_a_copy_of_Fleet_dies()
    {
        var start = await company.App.ResourceCommands.ExecuteCommandAsync("simulator", KnownResourceCommands.StartCommand);
        await Assert.That(start.Success).IsTrue();
        await company.App.ResourceNotifications.WaitForResourceAsync("simulator", KnownResourceStates.Running).WaitAsync(TimeSpan.FromSeconds(30));

        // By then the first rides are on their way
        await Task.Delay(TimeSpan.FromSeconds(15));
        await company.KillACopyOfFleetAsync();

        var end = await company.App.ResourceNotifications.WaitForResourceAsync("simulator", now => now.Snapshot.ExitCode is not null)
            .WaitAsync(TimeSpan.FromMinutes(12)); // Longer than the simulator itself waits, so that it can say what is wrong
        await Assert.That(end.Snapshot.ExitCode).IsEqualTo(0);
    }
}

public class ShortDay : Company
{
    protected override string[] Settings => ["--Simulator:Seconds=25"];
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-6-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 6 · pass 1 — report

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
