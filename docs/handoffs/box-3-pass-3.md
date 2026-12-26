# Box 3 · pass 3 — Aspire and CritterWatch

*Drafted 2026-12-25 in a cloud thread, after pass 2's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-3-aspire-and-critterwatch`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Make one command start the whole company on one PC: PostgreSQL, Fleet, Dispatch and the CritterWatch console. Aspire starts them and shows each with its logs and traces. Both services report to CritterWatch. Three new tests start the company the same way.

No slice is built, and the 109 pending specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the commands below print `11`, `2` and `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
grep -c 'CritterWatch" Version="2.1.0"' Directory.Packages.props
```

**Then place eight files,** all new, and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the second command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Make the folders first.

```sh
mkdir -p src/CritterCabs.ServiceDefaults src/CritterCabs.Console src/CritterCabs.AppHost/Properties
```

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj` | New. The project that both services use so that they can be watched |
| B | `src/CritterCabs.ServiceDefaults/Defaults.cs` | New. A health check, logs and traces for the dashboard, and the reports to CritterWatch |
| C | `src/CritterCabs.Console/CritterCabs.Console.csproj` | New. The CritterWatch console, a project of its own |
| D | `src/CritterCabs.Console/Program.cs` | New. The console |
| E | `src/CritterCabs.AppHost/CritterCabs.AppHost.csproj` | New. The AppHost |
| F | `src/CritterCabs.AppHost/Program.cs` | New. What is started, and with which settings |
| G | `src/CritterCabs.AppHost/Properties/launchSettings.json` | New. The dashboard's ports, without HTTPS |
| H | `tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs` | New. Three tests of the company as the AppHost starts it |

**Then patch seven files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-3.md | git apply
```

| File | Change |
|---|---|
| `CritterCabs.slnx` | The three new projects |
| `Directory.Packages.props` | Eight new pins. None that is there moves |
| `CritterCabs.Dispatch.csproj` and `Program.cs` of Dispatch | The service defaults, in three lines |
| `CritterCabs.Fleet.csproj` and `Program.cs` of Fleet | The same |
| `CritterCabs.EndToEnd.Specs.csproj` | Aspire's testing package, and the AppHost |

```patch
diff --git a/CritterCabs.slnx b/CritterCabs.slnx
index 5b5fb55..bf54668 100644
--- a/CritterCabs.slnx
+++ b/CritterCabs.slnx
@@ -1,7 +1,10 @@
 <Solution>
   <Folder Name="/src/">
+    <Project Path="src/CritterCabs.AppHost/CritterCabs.AppHost.csproj" />
+    <Project Path="src/CritterCabs.Console/CritterCabs.Console.csproj" />
     <Project Path="src/CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
     <Project Path="src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
     <Project Path="src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
+    <Project Path="src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj" />
   </Folder>
   <Folder Name="/tests/">
diff --git a/Directory.Packages.props b/Directory.Packages.props
index caf68f7..8b8675a 100644
--- a/Directory.Packages.props
+++ b/Directory.Packages.props
@@ -5,4 +5,5 @@
   <ItemGroup>
     <PackageVersion Include="CritterWatch" Version="2.1.0" />
+    <PackageVersion Include="CritterWatch.Aspire" Version="2.1.0" />
     <PackageVersion Include="Wolverine.CritterWatch" Version="2.1.0" />
     <PackageVersion Include="WolverineFx" Version="7.4.2" />
@@ -22,7 +23,14 @@
     <PackageVersion Include="Bobcat.Generators" Version="1.5.2" />
     <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
+    <PackageVersion Include="Aspire.Hosting.AppHost" Version="17.0.2" />
+    <PackageVersion Include="Aspire.Hosting.Dotnet" Version="17.0.2" />
+    <PackageVersion Include="Aspire.Hosting.PostgreSQL" Version="17.0.2" />
+    <PackageVersion Include="Aspire.Hosting.Testing" Version="17.0.2" />
+    <PackageVersion Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" Version="1.22.0" />
+    <PackageVersion Include="OpenTelemetry.Extensions.Hosting" Version="1.22.0" />
     <PackageVersion Include="Alba" Version="9.0.1" />
     <PackageVersion Include="TUnit" Version="1.95.10" />
     <PackageVersion Include="Grpc.Tools" Version="2.86.0" />
+    <PackageVersion Include="YamlDotNet" Version="18.1.2" />
     <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
   </ItemGroup>
diff --git a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
index 863636f..5bb3747 100644
--- a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
+++ b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
@@ -9,4 +9,5 @@
   <ItemGroup>
     <ProjectReference Include="../CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
+    <ProjectReference Include="../CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj" />
   </ItemGroup>
 
diff --git a/src/CritterCabs.Dispatch/Program.cs b/src/CritterCabs.Dispatch/Program.cs
index fa84a09..efe13e3 100644
--- a/src/CritterCabs.Dispatch/Program.cs
+++ b/src/CritterCabs.Dispatch/Program.cs
@@ -1,4 +1,5 @@
 using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
+using CritterCabs.ServiceDefaults;
 using Grpc.Net.ClientFactory;
 using JasperFx;
@@ -13,4 +14,5 @@ using Wolverine.Marten;
 
 var builder = WebApplication.CreateBuilder(args);
+builder.AddServiceDefaults();
 
 builder.Services.AddMarten(marten =>
@@ -37,4 +39,6 @@ builder.Host.UseWolverine(opts =>
     // A handler's work and the messages it sends are saved together
     opts.Policies.AutoApplyTransactions();
+
+    opts.ReportToCritterWatch(builder.Configuration);
 });
 
@@ -62,4 +66,5 @@ builder.Services.AddResourceSetupOnStartup();
 var app = builder.Build();
 app.MapWolverineEndpoints();
+app.MapDefaultEndpoints();
 return await app.RunJasperFxCommands(args);
 
diff --git a/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj b/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
index b13e5b0..ba32b20 100644
--- a/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
+++ b/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
@@ -9,4 +9,5 @@
   <ItemGroup>
     <ProjectReference Include="../CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
+    <ProjectReference Include="../CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj" />
   </ItemGroup>
 
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index 02ba0d3..e029391 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -1,4 +1,5 @@
 using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
 using JasperFx;
 using JasperFx.Events.Projections;
@@ -12,4 +13,5 @@ using Wolverine.Postgresql;
 
 var builder = WebApplication.CreateBuilder(args);
+builder.AddServiceDefaults();
 
 builder.Services.AddMarten(marten =>
@@ -48,4 +50,6 @@ builder.Host.UseWolverine(opts =>
     // An endpoint saves the message it sends to a cab before it answers
     opts.Policies.AutoApplyTransactions();
+
+    opts.ReportToCritterWatch(builder.Configuration);
 });
 
@@ -63,4 +67,5 @@ builder.Services.AddResourceSetupOnStartup();
 var app = builder.Build();
 app.MapWolverineEndpoints();
+app.MapDefaultEndpoints();
 app.MapWolverineGrpcServices();
 return await app.RunJasperFxCommands(args);
diff --git a/tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj b/tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
index af9fe92..7b1ebbf 100644
--- a/tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
+++ b/tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
@@ -10,4 +10,5 @@
   <ItemGroup>
     <PackageReference Include="Alba" />
+    <PackageReference Include="Aspire.Hosting.Testing" />
     <PackageReference Include="Testcontainers.PostgreSql" />
     <PackageReference Include="TUnit" />
@@ -15,4 +16,5 @@
 
   <ItemGroup>
+    <ProjectReference Include="../../src/CritterCabs.AppHost/CritterCabs.AppHost.csproj" />
     <ProjectReference Include="../../src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
     <ProjectReference Include="../../src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-25`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `AGENTS.md` | The rows for `src/` and `tests/` under "Where things are" are replaced |
| `README.md` | "What to expect", "Built on", and the rows for `src` and `tests` under "Where things are" are replaced. The section "Run the company" comes in before "How it is built" |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the last point is replaced by two |
| `docs/state.md` | The line on Aspire and CritterWatch under "Plan" is replaced |

```diff
-| `src/` | The services, one project each, and one for what they have to agree on |
-| `tests/` | Their specs, one project for each service, and one that runs both together |
+| `src/` | The services, one project each, and four more: what they have to agree on, what lets them be watched, the CritterWatch console, and the AppHost that starts them all |
+| `tests/` | Their specs, one project for each service, and one that runs both together, also as the AppHost starts them |
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. A customer can ask for a ride and see how it stands. Dispatch can ask Fleet for a free cab by gRPC, but no ride does so yet, so no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-- **Built on:** .NET 11, Wolverine 7 with WolverineFx.Actors and WolverineFx.Grpc, Marten 10, [Bobcat](https://github.com/JasperFx/bobcat), [Alba](https://jasperfx.github.io/alba/) 9 and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch can ask Fleet for a free cab by gRPC, but no ride does so yet, so no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Built on:** .NET 11, Wolverine 7 with WolverineFx.Actors and WolverineFx.Grpc, Marten 10, CritterWatch 2, [Aspire](https://aspire.dev) 17, [Bobcat](https://github.com/JasperFx/bobcat), [Alba](https://jasperfx.github.io/alba/) 9 and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).
+## Run the company
+
+You need the same .NET SDK, and Docker running. Then, from the repo root:
+
+```sh
+dotnet run --project src/CritterCabs.AppHost
+```
+
+It starts PostgreSQL, Fleet, Dispatch and [CritterWatch](https://critterwatch.jasperfx.net), and prints the address of Aspire's dashboard. The dashboard shows each of them with its address, its logs and, once a request comes in, the trace of all that the request caused. CritterWatch's address is there too. CritterWatch shows both services, their messages and the cabs, and the Event Model as the code has it. Ctrl+C stops it all.
+
+- **It is ready in about 10 seconds,** after a first build that downloads several hundred MB for Aspire. A cab can start a shift about 13 seconds after that.
+- **Nothing is kept.** Each start has empty databases.
+- **Aspire sends usage data to Microsoft.** Its command line does, which the first build runs once, and its dashboard does at each start. To turn both off, set `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` before the first build.
+
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use |
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, and starts the whole company from the AppHost. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
-- **Aspire and CritterWatch** are not in yet. They come in with a pass of their own, right after Find a free cab, as `docs/rulings/box-3.md` says.
+- **Aspire and CritterWatch.** `dotnet run --project src/CritterCabs.AppHost` starts both services, each with a database of its own, and the CritterWatch console. CritterWatch shows both chapters of the Event Model from the running code. With the console stopped, both services go on taking work. A service that the AppHost starts meanwhile waits until the console is back.
+- **After a start of Fleet** it takes about 13 seconds until a cab takes its first message, though Fleet answers calls after 4. Wolverine first hands out the cabs' slots. CritterWatch does not change that. `docs/open-items.md` says what it means for a program that starts a shift.
-Aspire and CritterWatch come in between the second and the third, with a pass of their own. It is handed off, in `docs/handoffs/box-3-pass-3.md`, and spends none of the seven sessions.
+Aspire and CritterWatch came in between the second and the third, on DATE, with a pass of their own that spent none of the seven sessions. One command starts the whole company.
```

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 6's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 20 paths, and nothing else:

```text
AGENTS.md
CritterCabs.slnx
Directory.Packages.props
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-3-report.md
docs/state.md
src/CritterCabs.AppHost/CritterCabs.AppHost.csproj
src/CritterCabs.AppHost/Program.cs
src/CritterCabs.AppHost/Properties/launchSettings.json
src/CritterCabs.Console/CritterCabs.Console.csproj
src/CritterCabs.Console/Program.cs
src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
src/CritterCabs.Fleet/Program.cs
src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
src/CritterCabs.ServiceDefaults/Defaults.cs
tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

2. `sha256sum` over the 15 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
04773445dbb684ee9a7a4ed036f7c4d60cc8017bfb6ff35f503ad6dc9b720a9b  src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
9c9dfdb0a2b02416b865382593f2c00097ed890a26ab4fe7fedcc5f06795b533  src/CritterCabs.ServiceDefaults/Defaults.cs
9c212d72d98a877a14cb0ec44e7fcee381f06f0436e71e5f468f7cb244532307  src/CritterCabs.Console/CritterCabs.Console.csproj
238f8593dea1d6e75bc7bd022c48b57e2a1a41cc441573f446fcebfb959bce08  src/CritterCabs.Console/Program.cs
17335e083a42512040c4261c02dcb1059b8be630e17557174d54fa60f8686fdc  src/CritterCabs.AppHost/CritterCabs.AppHost.csproj
f03038fbfcf5bd9b0b55451b75948ded40bb5d3e25342a04ecd2dff55ab3f8d2  src/CritterCabs.AppHost/Program.cs
3e259aa2326ca7c537db6834cb4e569efda76dc63a946777fa48a18693754051  src/CritterCabs.AppHost/Properties/launchSettings.json
957a6f380d2e98f26fe9445a030d22495c16a73e31e24726cc9b7b0b766f420d  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
9f2606697018bd1428624c3f92a58b0b6c404b522f0385663653edf42f331a55  CritterCabs.slnx
6536c1f6bf4ea76d38af7ade35f5f9aa8d972e1c6678f296d74177797ab26c31  Directory.Packages.props
4e4449390169709a56aa48a600aa1889b7cbcb4bc1c1eb780232e28acafd925f  src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
bef482b745918d6819a2db99fc226b21223b941fd09ff518c29047e3933433d2  src/CritterCabs.Dispatch/Program.cs
adbe19d30ffea2865b14ce77732aa7dbeb586bdf6ba8bcb6c3b5014d9fc3eb07  src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
1f9623cc694df7e1bcad87eab02599f457665381a2af26d48f03130e21884836  src/CritterCabs.Fleet/Program.cs
98c0f947eb21446a1b0adf6816b239f5f7331a40d80a39a3b044cbc88c659dd0  tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
5. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`. The first build downloads several hundred MB for Aspire.
6. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 236`, `failed: 0`, `succeeded: 127` and `skipped: 109`. The three more than before are those of `WholeCompany`. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary.
7. All 93 specs ran as steps and came out right. With `SPECS` that first file, the command below prints `93`. Their names did not change, and check 6 of `docs/handoffs/box-3-pass-2.md` lists them.

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -cE ' OK *$'
```

8. The company starts with the command that the README gives, and stops. Run the lines below at the repo root in one shell, with `FILE` the full path of a file outside the repo. Both `wait` lines say that the service is healthy. The table of `describe` has seven rows, each `Running` and `Healthy`: `critterwatch`, `critterwatch-db`, `dispatch`, `dispatch-db`, `fleet`, `fleet-db` and `postgres`. Its addresses differ at each start. The last line says that the AppHost was stopped. `launchSettings.json` opens the dashboard only from an IDE, so no browser has to open. If the pass needs Erik's click on a Windows dialog, name it as a finding.

```sh
LOG=FILE
export ASPIRE_CLI_TELEMETRY_OPTOUT=true ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true
aspire() { dotnet dnx --yes aspire.cli@17.0.2 -- "$@" --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo; }
dotnet run --project src/CritterCabs.AppHost > "$LOG" 2>&1 &
for i in $(seq 180); do grep -q 'Distributed application started' "$LOG" && break; sleep 1; done
aspire wait fleet --timeout 120
aspire wait dispatch --timeout 120
aspire describe
aspire stop
```

9. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-3.md --base BASE --against HEAD` exits 0. A line for each of the 15 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
10. `git status --porcelain` prints nothing, after check 8 too.
11. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
12. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
13. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the command that starts the whole company, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: Erik ruled it on a card on 2026-12-25, a pass of its own right after Find a free cab. The charter has it so too. The slices that follow cross between them, and here is where to see it happen.
- Decided before this pass: that card. The other entries under "Aspire and CritterWatch" in `docs/rulings/box-3.md` are ruled by this freeze.
- **How it works.** The AppHost lists what to start. Aspire runs PostgreSQL in Docker, and the console and the two services as programs of their own, each with the settings from the AppHost.

| What | How the services get it | Without it |
|---|---|---|
| The database | A connection string named Fleet, Dispatch or CritterWatch | The program does not start, as before |
| Fleet's two ports, one for HTTP and one for gRPC | Three settings of Kestrel | Fleet has one port, and no gRPC |
| Fleet's address, for Dispatch | `Services:Fleet` | Dispatch does not start, as before |
| CritterWatch | `CritterWatch:Console`, and the service's own address in `CritterWatch:Service` | The service runs, and reports to nobody |
| The dashboard | The address that Aspire gives every program | The service runs, and sends no logs or traces |

- **What is worth Erik's look.**
  - **One command, and two pages to look at.** Aspire's dashboard has each part with its logs, and the trace of all that a request caused, over both services. CritterWatch has both services, the cabs' slots and the Event Model as the code has it, with both chapters.
  - **The services report over HTTP,** with Wolverine's HTTP transport. Spike 5 used PostgreSQL queues, but its services and its console shared one database, and here each has its own. The cost: reports sent while the console is down are lost.
  - **That transport is an open door.** It adds two addresses to each service, and anyone who reaches the port can send messages there. That is fine on one's own PC and not beyond it, so it is in `docs/open-items.md`. The addresses are there only when CritterWatch is configured.
  - **Nothing is kept.** Each start has empty databases. So no item on old databases comes due yet.
  - **This pass spends no session of box 3,** as the pass that brought in the expert review spent none of box 2.
- **Not chosen:**
  - **Aspire 13.6,** which `CritterWatch.Aspire` 2.1.0 is built on. That package worked with 17.0.2 in the trial, all but `AddCritterWatch<TProject>`, which this pass doesn't use.
  - **CritterWatch 2.2.0,** out since 2026-12-24. It needs WolverineFx 7.4.3, and that move was put off.
  - **A database that is kept.** It would bring every item on old databases with it, for a program with nothing to keep yet.
  - **Aspire's own command line, `aspire run`,** which `dotnet run` calls by default. It asks to trust a certificate for HTTPS that nothing here uses. One line in the AppHost's project keeps `dotnet run` from calling it. The first build still runs it once, to unpack the dashboard. On Linux that asked for nothing.
- **Tried by hand, with everything started from the AppHost:**

| What was done | What happened |
|---|---|
| CritterWatch stopped, then a cab put on shift and a ride asked for | Both went through. Neither service logged a new error or warning in the first seconds |
| CritterWatch started again | It had both services back within 30 seconds |
| CritterWatch stopped, then Fleet stopped and started again | Fleet waited, and started once CritterWatch was back. The AppHost starts the services after the console |
| Fleet stopped, a ride asked for, Fleet started again | Dispatch took the ride with a 201. The office's board still had its cab |
| A question by gRPC from Dispatch to Fleet, sent by an endpoint made for the trial | One trace, from the request in Dispatch through the call to Fleet's handler |

- **A cab's first message waits about 13 seconds after a start of Fleet.** Wolverine first hands out the cabs' slots. It was so before this pass, and CritterWatch makes no difference: 12 starts, with it and without, took 12.5 to 13.3 seconds. A person who starts the company and at once starts a shift will see "There is no such terminal" until then. It is in `docs/open-items.md`.
- **Without the line on traces,** about 150 of 180 were CritterWatch's reports and Wolverine's own housekeeping. So a trace starts only with a request from outside.
- **Aspire sends usage data to Microsoft by default,** as its docs say: the command line, which the first build runs, and since 17.0 the dashboard too, however it is started. The look-over of this handoff saw both connect, and neither with the two settings that the README names. The AppHost doesn't turn it off itself. That is in `docs/open-items.md`.
- **YamlDotNet** is pinned and referenced, though nothing here uses it. Aspire 17.0.2 brings 18.1.0, which has a known security flaw rated high (GHSA-r5w3-c3gf-w53h), and the build warns of it. With 18.1.2 it doesn't.
- **What the tests don't catch.** Twenty faults were put in one at a time, and the tests catch 14. These six they do not:
  - Dispatch gets Fleet's HTTP port in place of the gRPC one. No ride asks Fleet yet, so nothing shows it. It is in `docs/open-items.md`, for Offer the ride to a cab.
  - Neither service sends logs or traces.
  - No trace starts.
  - The AppHost asks for no health check.
  - The addresses for CritterWatch's messages are there without CritterWatch too.
  - Both services share one database. Each has a schema of its own in it, so they still work.
- Not in this pass: a slice, a change to the ride, a volume, HTTPS, sign-in, a page for the customer, a CI change, and any move of a pin that is there.
- Checked before the freeze, in a cloud container on 2026-12-25, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, CritterWatch 2.1.0, Aspire 17.0.2 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times on these files, two runs side by side, since both services' hosts change. Every run gave 127 passed, 109 skipped and none failed, in 40.6 to 53.1 seconds. By itself a run takes about 35 seconds, where it took about 23 before this pass.
  - On a machine with an empty package cache and no Aspire, it built, passed its tests, and started with the command above.
  - Every pin was on NuGet and listed. The newest listed versions were 7.4.3 for WolverineFx and its packages, and 2.2.0 for the three of CritterWatch. All others are pinned at the newest.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows, and with it Aspire on Windows.
- A gap in a JasperFx product: `CritterWatch.Aspire` 2.1.0 is built on Aspire 13.6, whose `AddProject` is obsolete in 17. Its `AddCritterWatch<TProject>` rests on that. A draft for JasperFx is with the others that wait, and nothing is opened.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:32 | `handoff-lint` | This handoff, as a draft, and the 15 files placed or patched from it in a clean clone | Nothing | No findings |
| 02:57, on 2026-12-26 | `handoff-lint` | The same, after the look-over's changes to the text | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No slice, no other spec file, no move of a pin that is there, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Aspire, CritterWatch, Wolverine's HTTP transport, or OpenTelemetry, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. One that says to stay on Aspire 13.6 is known. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, if a spec or a test fails, or if the company does not start in check 8, stop. A test that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="OpenTelemetry.Exporter.OpenTelemetryProtocol" />
    <PackageReference Include="OpenTelemetry.Extensions.Hosting" />
    <PackageReference Include="Wolverine.CritterWatch" />
    <PackageReference Include="WolverineFx.Http" />
    <!-- Not used here. Without it, the one that Wolverine.CritterWatch brings would be older than Fleet's -->
    <PackageReference Include="WolverineFx.Actors" />
  </ItemGroup>

</Project>
````

## Appendix B — `src/CritterCabs.ServiceDefaults/Defaults.cs`

````csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Wolverine;
using Wolverine.CritterWatch;
using Wolverine.Http.Transport;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// What each service does so that it can be watched. It reports only where its settings name an address, which the AppHost
/// gives. Without one, as in the specs, a service runs as it would without this.
/// </summary>
public static class Defaults
{
    private const string Console = "CritterWatch:Console";
    private const string Service = "CritterWatch:Service";

    /// <summary>Whether it answers, and its logs, traces and measurements for Aspire's dashboard</summary>
    public static void AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks();

        if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is null) return;

        builder.Logging.AddFilter("System.Net.Http.HttpClient.Wolverine", LogLevel.Warning); // Four lines for each report to CritterWatch
        builder.Logging.AddOpenTelemetry(logging => logging.IncludeFormattedMessage = true);
        builder.AddOpenTelemetry()
            .WithTracing(tracing => tracing
                .AddSource("Microsoft.AspNetCore", "System.Net.Http", "Wolverine")
                .SetSampler(new ParentBasedSampler(new StartsWithARequest())))
            .WithMetrics(metrics => metrics
                .AddMeter("Microsoft.AspNetCore.*", "System.Net.Http", "System.Runtime", "Wolverine*"))
            .UseOtlpExporter();
    }

    /// <summary>
    /// The service reports to CritterWatch over HTTP. It has a database of its own, and a queue there is one that the console
    /// can't reach.
    /// </summary>
    public static void ReportToCritterWatch(this WolverineOptions opts, IConfiguration configuration)
    {
        if (configuration[Console] is not { } console) return;

        var service = configuration[Service]
                      ?? throw new InvalidOperationException($"A service that reports to CritterWatch needs its own address, named {Service}");
        opts.UseHttpTransport();
        opts.AddCritterWatchMonitoring(
            new Uri(new Uri(console), "/_wolverine/batch/critterwatch"),
            new Uri(new Uri(service), "/_wolverine/batch/critterwatch-control"));
    }

    /// <summary>Where Aspire asks whether the service answers, and where CritterWatch's commands come in</summary>
    public static void MapDefaultEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health");
        if (app.Configuration[Console] is not null) app.MapWolverineHttpTransportEndpoints();
    }

    // A trace starts with a request from outside, and holds all that comes of it. Without this, most of them would be reports
    // to CritterWatch and Wolverine's own housekeeping
    private class StartsWithARequest : Sampler
    {
        public override SamplingResult ShouldSample(in SamplingParameters parameters) => new(
            parameters.Kind == ActivityKind.Server && !IsHousekeeping(parameters.Tags) ? SamplingDecision.RecordAndSample : SamplingDecision.Drop);

        private static bool IsHousekeeping(IEnumerable<KeyValuePair<string, object?>>? tags) =>
            tags?.FirstOrDefault(tag => tag.Key == "url.path").Value is string path && (path == "/health" || path.StartsWith("/_wolverine"));
    }
}
````

## Appendix C — `src/CritterCabs.Console/CritterCabs.Console.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="CritterWatch" />
    <!-- Not used here. Without them, what CritterWatch brings with it would be older than the services' -->
    <PackageReference Include="Marten.PgVector" />
    <PackageReference Include="WolverineFx.Actors" />
    <PackageReference Include="WolverineFx.AI" />
    <PackageReference Include="WolverineFx.Http" />
    <PackageReference Include="WolverineFx.Http.Marten" />
    <PackageReference Include="WolverineFx.SignalR" />
  </ItemGroup>

</Project>
````

## Appendix D — `src/CritterCabs.Console/Program.cs`

````csharp
using CritterWatch.Services.Hosting;
using Wolverine.Http.Transport;

// The CritterWatch console, which shows how Fleet and Dispatch are doing
var builder = WebApplication.CreateBuilder(args);
builder.AddCritterWatch(builder.Configuration.GetConnectionString("CritterWatch")
                        ?? throw new InvalidOperationException("The console needs a PostgreSQL connection string named CritterWatch"));

var app = builder.Build();
app.UseCritterWatch();
app.MapWolverineHttpTransportEndpoints(); // The services report here
app.Run();
````

## Appendix E — `src/CritterCabs.AppHost/CritterCabs.AppHost.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <!-- Starts this program itself, and not Aspire's command line, which would ask to trust a certificate that nothing here uses -->
    <ASPIRE_SUPPRESS_CLI_RUN_HOOK>true</ASPIRE_SUPPRESS_CLI_RUN_HOOK>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Aspire.Hosting.AppHost" />
    <PackageReference Include="Aspire.Hosting.Dotnet" />
    <PackageReference Include="Aspire.Hosting.PostgreSQL" />
    <PackageReference Include="CritterWatch.Aspire" />
    <!-- Not used here. The one that Aspire brings has a known security flaw, and the build warns of it -->
    <PackageReference Include="YamlDotNet" />
  </ItemGroup>

</Project>
````

## Appendix F — `src/CritterCabs.AppHost/Program.cs`

````csharp
using Aspire.Hosting.Dotnet;

// Starts the whole company on one PC: PostgreSQL, Fleet, Dispatch and the CritterWatch console. Nothing is kept, so each start
// begins with empty databases
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithImageTag("19.0");

var console = Service("critterwatch", "Console", "CritterWatch").AsCritterWatch();

// Without TLS, a port takes gRPC only when it speaks nothing but HTTP/2. So Fleet has two, one for each
var fleet = Service("fleet", "Fleet", "Fleet").WithHttpEndpoint(name: "grpc");
fleet
    .WithEnvironment("Kestrel__Endpoints__Http__Url", $"http://localhost:{fleet.GetEndpoint("http").Property(EndpointProperty.TargetPort)}")
    .WithEnvironment("Kestrel__Endpoints__Grpc__Url", $"http://localhost:{fleet.GetEndpoint("grpc").Property(EndpointProperty.TargetPort)}")
    .WithEnvironment("Kestrel__Endpoints__Grpc__Protocols", "Http2");
ReportsToConsole(fleet);

var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithEnvironment("Services__Fleet", fleet.GetEndpoint("grpc"));
ReportsToConsole(dispatch);

builder.Build().Run();

// A project, with a database of its own. In Production it would need code that is written ahead, and CritterWatch's actions a licence key
IResourceBuilder<DotnetProjectResource> Service(string name, string project, string database)
{
    var store = postgres.AddDatabase($"{name}-db", name);
    return builder.AddDotnetProject(name, $"../CritterCabs.{project}/CritterCabs.{project}.csproj")
        .WithHttpEndpoint()
        .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
        .WithEnvironment("OTEL_EXPORTER_OTLP_TIMEOUT", "1000") // Or it takes 10 seconds more to stop once the dashboard is gone
        .WithReference(store, connectionName: database)
        .WaitFor(store);
}

// WithCritterWatch draws the line on the dashboard and waits for the console. The two settings are what the service reads
void ReportsToConsole(IResourceBuilder<DotnetProjectResource> service) => service
    .WithHttpHealthCheck("/health")
    .WithCritterWatch(console)
    .WithEnvironment("CritterWatch__Console", console.GetEndpoint("http"))
    .WithEnvironment("CritterWatch__Service", service.GetEndpoint("http"));
````

## Appendix G — `src/CritterCabs.AppHost/Properties/launchSettings.json`

````json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:15080",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "DOTNET_ENVIRONMENT": "Development",
        "ASPIRE_ALLOW_UNSECURED_TRANSPORT": "true",
        "ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL": "http://localhost:19080",
        "ASPIRE_RESOURCE_SERVICE_ENDPOINT_URL": "http://localhost:20080"
      }
    }
  }
}
````

## Appendix H — `tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Net.Client;
using TUnit.Core.Interfaces;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// The whole company as Aspire starts it, with no service's settings given here. It is the settings in the AppHost that are
/// tested: what the services do is held by the other tests.
/// </summary>
[ClassDataSource<Company>(Shared = SharedType.PerTestSession)]
public class WholeCompany(Company company)
{
    [Test]
    public async Task Dispatch_takes_a_ride()
    {
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        var ride = Guid.CreateVersion7();

        var answer = await dispatch.PostAsJsonAsync("/rides", new RequestRide(ride, "Harbour", "Pier 7"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.Created);
        await Assert.That((await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status).IsEqualTo("Looking for a cab");
    }

    [Test]
    public async Task Fleet_answers_over_both_its_ports()
    {
        using var office = company.App.CreateHttpClient("fleet", "http");
        using var channel = GrpcChannel.ForAddress(company.App.GetEndpoint("fleet", "grpc"));

        await Assert.That(await office.GetStringAsync("/cabs/on-shift")).IsEqualTo("[]");
        await Assert.That((await new FleetCalls.FleetCallsClient(channel).FindFreeCabAsync(new CabWanted { Zone = "Harbour" })).Cab).IsNull();
    }

    /// <summary>
    /// The console asks each service about the messages it has given up on. It has to have heard from the service to ask, and the
    /// service has to hear the question
    /// </summary>
    [Test]
    public async Task CritterWatch_and_both_services_hear_each_other()
    {
        using var console = company.App.CreateHttpClient("critterwatch", "http");

        await Assert.That(async () => (await console.GetFromJsonAsync<Answers>("/api/critterwatch/dlq/groups"))!.Services
                .Where(service => service.DatabasesAnswered == 1).Select(service => service.ServiceName))
            .Eventually(services => services.IsEquivalentTo(["Dispatch", "Fleet"]), TimeSpan.FromSeconds(30));
    }

    private record Answers(Answer[] Services);

    private record Answer(string ServiceName, int DatabasesAnswered);
}

public class Company : IAsyncInitializer, IAsyncDisposable
{
    private DistributedApplication? _app;

    public DistributedApplication App => _app!;

    public async Task InitializeAsync()
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(patience.Token);
        _app = await builder.BuildAsync(patience.Token);
        await _app.StartAsync(patience.Token);
        await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 3 — report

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
