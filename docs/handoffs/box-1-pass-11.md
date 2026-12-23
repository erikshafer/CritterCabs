# Box 1 · pass 11 — the first slice, Start a shift

*Drafted 2026-12-23 in a cloud thread, after chapter 1 was declared in code and Erik picked, on cards of the same day, to draft it on the new versions and to have the specs share one host, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-11-start-a-shift`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's first slice, Start a shift, so that its 14 specs pass. Fleet becomes an app that runs: a terminal posts a start, Fleet checks it against what is saved and refuses it in the same call, or sends it to the cab, an actor, which records that the shift started. The other 28 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `10` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-1-pass-11-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place the files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Every folder is there already.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-11.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/CritterCabs.Fleet.csproj` | A web app now, with Wolverine beside Marten |
| B | `src/CritterCabs.Fleet/Program.cs` | New: how Fleet is put together |
| C | `src/CritterCabs.Fleet/Features/CabShift/Cab.cs` | The cab, as an actor |
| D | `src/CritterCabs.Fleet/Features/CabShift/Driver.cs` | The driver, with its number |
| E | `src/CritterCabs.Fleet/Features/CabShift/StartShift.cs` | The endpoint and its checks. The command and the event stay as they are |
| F | `src/CritterCabs.Fleet/Features/CabShift/Zones.cs` | New: the four zones |
| G | `tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj` | Alba, Testcontainers and the HTTP steps added |
| H | `tests/CritterCabs.Fleet.Specs/FleetHost.cs` | New: the host that the specs share |
| I | `tests/CritterCabs.Fleet.Specs/FleetSpec.cs` | New: the reset, and the hook that fails a spec whose steps found a wrong |
| J | `tests/CritterCabs.Fleet.Specs/Known.cs` | New: the ids of the model, by name |
| K | `tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs` | The 14 specs, as steps |

**Then give `ShiftEnded` its identity mark** in the model, which the import lost. The first command takes out Windows line endings, if there are any. The second changes the one line under `model.Shape<ShiftEnded>()`. Run each once, and commit the file with the edits below.

```sh
sed -i 's/\r$//' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
sed -i '/model\.Shape<ShiftEnded>()/{n;s/\.OfType<Guid>()$/.OfType<Guid>().Identity()/;}' src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `Directory.Packages.props` | The first line goes straight above the one for WolverineFx.Http |
| `README.md` | The stage badge, "Where it stands", and the rows for `src` and `tests` under "Where things are" are replaced |
| `docs/event-model/README.md` | The three lines from "A slice on the cab, as built" on go at the end of the file, after "Reminders" |
| `docs/state.md` | The line under "Box" and good state 5 are replaced, the ledger gains a row at its end, one open item goes, another is replaced and a third loses the end of its trigger, and Start a shift goes from Handed off to Green |

```diff
+    <PackageVersion Include="WolverineFx.Bobcat.Http" Version="7.4.2" />
-[![Stage: modelling](https://img.shields.io/badge/stage-modelling-orange.svg)](docs/state.md)
+[![Stage: building](https://img.shields.io/badge/stage-building-orange.svg)](docs/state.md)
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code, with its 42 specs pending. Building the first slice, Start a shift, is next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. The first slice, Start a shift, is built in Fleet, and its 14 specs pass. The chapter's other 28 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which holds chapter 1's commands, events and view, and its Event Model as C# |
-| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them, and needs no Docker yet |
+| [`src`](src) | The services, one project each: for now Fleet, which starts a cab's shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+- **A slice on the cab, as built.** Start a shift is the example. The endpoint checks the command against what is saved, and answers a refusal in the same call. Otherwise it sends the command to the cab, which decides for itself what to record, and answers 202.
+- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
+- **`scaffold` is not used for the cab.** On WolverineFx 7.4.2 it writes an endpoint that appends to the cab's stream beside its mailbox.
-Box 1: seven sessions, four spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, five spent. Deliverable: chapter 1's first slice built, with its specs green.
-5. Its first slice built from a frozen handoff, with its specs green.
+5. Its first slice built from a frozen handoff, with its specs green. Start a shift, done DATE.
+| 1 | 5 | DATE | The first slice, Start a shift, built with its 14 specs green: good state 5 |
-| Whether Wolverine's `scaffold` writes the first handler skeletons from the declared model | The first slice's handoff |
-| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them, and the first slice's handoff |
-| How a cab's specs are hosted: a host for each spec, in parallel, or, since WolverineFx 7.4.1, one shared host, one spec at a time with a reset before each. And which clock they move: the host's own, or, since 7.4.1, Bobcat's, which only one spec at a time can move. Spike 3's note has the times | The first slice's handoff |
+| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them |
+| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead | Fleet first runs outside its specs, as with Aspire |
-| 1, a cab's shift | Start a shift | Handed off |
+| 1, a cab's shift | Start a shift | Green |
```

**Then run the skill.** Once checks 1 to 7 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 8.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 17 paths, and nothing else:

```text
Directory.Packages.props
README.md
docs/event-model/README.md
docs/handoffs/box-1-pass-11-report.md
docs/state.md
src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/Driver.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
src/CritterCabs.Fleet/Features/CabShift/Zones.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/Known.cs
tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

2. `sha256sum` over the 12 files below prints exactly these hashes. The first 11 are the appendices, and the last is the model after its one edit. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not what this handoff gives; it is a stop, not a fix by hand.

```text
346b5df6f969884a5036adf0e42e659a83a0326af611f0049cf2fb73a3c52545  src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
59fc7ab502003a6e05c6d7767cc74b4e1eef2346b01b35cc8e354651c6b5c6c6  src/CritterCabs.Fleet/Program.cs
137b5fdabe712314ae8175b2de17b8d588738ea1770ab5aa0cad83bd36a08bac  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
741dbe3f2a50775e8ad3ae362f2165c2b3e7a0be07015433e792a49c51b7729d  src/CritterCabs.Fleet/Features/CabShift/Driver.cs
1c85f3b96578e20ac5a9882a51819451098757b141924f74eacd336e4ad770ea  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
ac2fdf67b4fa8c62bf50add81b90d8b556768e19d81df4d5223f1a3bececfca8  src/CritterCabs.Fleet/Features/CabShift/Zones.cs
46189d7361c0667a97f7a9814122e80206dfc2b5de9be65c326daee7a347cf96  tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj
d3a0438db9ae47798ef0cb41b007eb07e4b0260b17dba5dd9bd3a94dde4566bd  tests/CritterCabs.Fleet.Specs/FleetHost.cs
ac9ae928b18060d826c2e3cf66d86b36cc7d7a6ef1c38f8d8070e41c6d7c33ae  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
19c6b44d689c635a30dc69334ebfba736baf5909dba2c638717c3f39f0a7b4e5  tests/CritterCabs.Fleet.Specs/Known.cs
3563cbf64ac9653fa4df5c07715b10359b8378b45f73cf2dfedbb22c10f523b4  tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
9699299da979a1ebeeb7d7ca01a77e3442f99aca858e74510b9d2236c77fe636  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- Directory.Packages.props README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 43`, `failed: 0`, `succeeded: 15` and `skipped: 28`. The 15 are the slice's 14 and the audit. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary and the text of `starts a shift` from the first file.
6. All 14 specs ran as steps and came out right. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  does not start an ended shift again OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  starts a shift OK
  starts the next shift OK
```

7. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
8. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-11.md --base BASE --against HEAD` exits 0. A line for each of the 12 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
9. `git status --porcelain` prints nothing.
10. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
11. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
12. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the first slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices or the edits, and do not change a spec or the code to make a spec pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: good state 5 on `docs/state.md`, chapter 1's first slice built with its specs green. It is box 1's deliverable.
- Decided before this pass: the model and which slice is first, under "Modelling chapter 1" in `docs/rulings/box-1.md`, and one shared host for the specs, on Erik's card, under "The first slice, Start a shift" there. The entries under "Proposed in the slice's handoff" are ruled by this freeze.
- **How it works.** The endpoint loads the cab and the driver as they are saved and checks the start against them. If it passes, Wolverine saves the message to the cab with the request and then answers 202. The cab's slot takes the message, and the cab looks again at what it knows, since another start may have got in first, and records `ShiftStarted` or nothing. So 202 says that the start was taken, not that the shift has started.
- **What no spec shows, and is worth Erik's look.** A start with two faults is refused for the first one, in this order: cab, zone, sent time, driver, terminal, cab on shift, driver on shift. A start in which another cab's id stands beside the address is taken for the cab in the address. No spec has a sent time of exactly 5 minutes ahead, which passes. Two starts of one driver in two cabs at the same instant can both pass the check, as ruled when the chapter was modelled, and then nothing stops the second.
- **What the specs add to the board.** Each spec sets the clock, which the board does not state. Each refusal checks its status code beside its words. And each spec that expects nothing says `ThenNothingCaused()`, which would also see a message sent on.
- **The hook in `FleetSpec.cs`** is spike 3's. Without it Bobcat.TUnit 1.5.2 passes a test whose steps found a wrong. It goes when [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) is fixed in a release.
- Not in this pass: any other slice, a view, a reminder, the unique indexes, Dispatch and gRPC, a second node, telemetry, sign-in, and a way to run Fleet outside its specs, which is an open item now. No CI change: the workflow already runs the specs, and GitHub's Ubuntu runners have Docker.
- Checked before the freeze, in a cloud container on 2026-12-23, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times on the final code, 3 by itself and 17 in two runs side by side. Every run gave 15 passed, 28 skipped and none failed, in 10.4 to 12.6 seconds. No spec failed on a repeat run.
  - A host for each spec, the other way to do it, took 14.6 to 16.1 seconds in three runs.
  - Fourteen faults were put into the code one at a time, such as a cab that forgets its ended shifts or a message that is never sent. The specs caught all fourteen.
  - Twenty different starts for one cab at the same instant were all answered 202, and one shift started.
  - Fleet was killed once, when 15 starts had been answered. Seventeen answers had gone out by then, and 8 of those shifts were saved. After a restart all 17 were saved, each once, but the other 9 only came about 70 to 76 seconds later. That is the wait spike 5 measured after a kill.
  - With `ThenEvents` in place of `ThenEventsOn<Cab>`, `starts a shift` fails, since the endpoint itself records nothing.
  - This handoff was carried out as written, on Linux, in a clean clone of the branch that holds the move to WolverineFx 7.4.2, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows, and the CI workflow with Docker.
- Checked on NuGet on 2026-12-23: WolverineFx.Bobcat.Http 7.4.2 is the newest and is listed. Every other package this pass uses is at its newest too.
- This handoff was drafted while the move to WolverineFx 7.4.2 was still open, and was brought onto it once it had merged, as cd22205. The first step checks for those versions.
- **The cab's own check is in its handler on purpose.** On WolverineFx 7.4.2 an instance `Validate` on an actor runs after the handler and the commit, as `docs/research/wolverine-7.4.2.md` says, so it would stop nothing.
- Three findings about Wolverine's Event Model tools came up while drafting. `scaffold` writes an endpoint that goes round an actor's mailbox. `describe-event-model` says that a cab publishes the event it records. `help scaffold` stops with an exception. Each is drafted with a repro, outside the repo, and none is filed.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 22:23 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |
| 23:16 | `handoff-lint` | The same, on the merged `main` | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no second service, no pin but WolverineFx.Bobcat.Http, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors or sagas, Wolverine's HTTP endpoints, Marten's events and projections, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec fails, stop. A spec that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/CritterCabs.Fleet.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Marten" />
    <PackageReference Include="WolverineFx" />
    <PackageReference Include="WolverineFx.Actors" />
    <PackageReference Include="WolverineFx.Http" />
    <PackageReference Include="WolverineFx.Marten" />
    <PackageReference Include="WolverineFx.RuntimeCompilation" />
  </ItemGroup>

</Project>
````

---

## Appendix B — `src/CritterCabs.Fleet/Program.cs`

````csharp
using CritterCabs.Fleet.CabShift;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Postgresql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMarten(marten =>
{
    marten.Connection(builder.Configuration.GetConnectionString("Fleet")
                      ?? throw new InvalidOperationException("Fleet needs a PostgreSQL connection string named Fleet"));
    marten.DatabaseSchemaName = "fleet";

    // Wolverine keeps the cab's snapshot itself, since the cab is an actor
    marten.Projections.Snapshot<Driver>(SnapshotLifecycle.Inline);
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "Fleet"; // The name of its Event Model too

    // A cab lives in one of these slots, which one node owns at a time, and handles its messages one by one
    opts.UseActors(actors => actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("cabs", 4)));

    // An endpoint saves the message it sends to a cab before it answers
    opts.Policies.AutoApplyTransactions();
});

builder.Services.AddWolverineHttp();

// A command that leaves a field out is refused, and not read as an empty id or the year 1
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
return await app.RunJasperFxCommands(args);

public partial class Program;
````

---

## Appendix C — `src/CritterCabs.Fleet/Features/CabShift/Cab.cs`

````csharp
using Wolverine;
using Wolverine.Actors;
using Wolverine.Persistence;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// One of the company's cabs, for its whole life. It is an actor, so it handles its messages one at a time, and what it
/// decides is kept as events on its own stream.
/// </summary>
[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }
    public int CabNumber { get; set; }
    public Guid? TerminalId { get; set; }

    /// <summary>The shift that is open now, and who drives it</summary>
    public Guid? ShiftId { get; set; }

    public Guid? DriverId { get; set; }

    /// <summary>The shifts that are over, to tell a late message for one from a message for a shift the cab never had</summary>
    public HashSet<Guid> EndedShifts { get; set; } = [];

    public bool Had(Guid shiftId) => ShiftId == shiftId || EndedShifts.Contains(shiftId);

    // Two starts can both pass the endpoint's check while the first waits for the cab. So the cab looks again, and
    // ignores the second, as it ignores a start it has already had
    public ShiftStarted? Handle(StartShift command, [Entity(nameof(StartShift.DriverId))] Driver driver) =>
        ShiftId is not null || Had(command.ShiftId)
            ? null
            : new ShiftStarted(Id, CabNumber, command.ShiftId, driver.Id, driver.DriverNumber, command.Zone, command.SentAt);

    public void Apply(CabCommissioned e) => CabNumber = e.CabNumber;

    public void Apply(TerminalInstalled e) => TerminalId = e.TerminalId;

    public void Apply(ShiftStarted e) => (ShiftId, DriverId) = (e.ShiftId, e.DriverId);

    public void Apply(ShiftEnded e)
    {
        EndedShifts.Add(e.ShiftId);
        (ShiftId, DriverId) = (null, null);
    }
}
````

---

## Appendix D — `src/CritterCabs.Fleet/Features/CabShift/Driver.cs`

````csharp
namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// A person who takes the company's cabs out, known by a number and no name.
/// </summary>
public class Driver
{
    public Guid Id { get; set; }
    public int DriverNumber { get; set; }

    public void Apply(DriverOnboarded e) => DriverNumber = e.DriverNumber;
}
````

---

## Appendix E — `src/CritterCabs.Fleet/Features/CabShift/StartShift.cs`

````csharp
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of StartShift.
/// </summary>
public record StartShift(Guid CabId, Guid ShiftId, Guid DriverId, Guid TerminalId, string Zone, DateTimeOffset SentAt);

/// <summary>
/// emitted by StartShift.
/// consumed by CabOnShift.
/// </summary>
public record ShiftStarted(Guid CabId, int CabNumber, Guid ShiftId, Guid DriverId, int DriverNumber, string Zone, DateTimeOffset StartedAt);

/// <summary>
/// Checks a start against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class StartShiftEndpoint
{
    private static readonly TimeSpan FurthestAhead = TimeSpan.FromMinutes(5);

    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, StartShift command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A terminal that got no answer sends its start again. The cab has had it, and ignores it
        if (cab.Had(command.ShiftId)) return WolverineContinue.NoProblems;

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");
        if (command.SentAt > time.GetUtcNow() + FurthestAhead) return Refused(400, "The sent time is more than 5 minutes ahead");

        if (await session.LoadAsync<Driver>(command.DriverId, token) is not { } driver) return Refused(400, "There is no such driver");

        if (cab.TerminalId != command.TerminalId)
        {
            var owner = await session.Query<Cab>().FirstOrDefaultAsync(x => x.TerminalId == command.TerminalId, token);
            return owner is null
                ? Refused(400, "There is no such terminal")
                : Refused(409, $"This terminal is installed in cab {owner.CabNumber}");
        }

        if (cab.ShiftId is not null) return Refused(409, $"Cab {cab.CabNumber} is already on shift");

        var driven = await session.Query<Cab>().FirstOrDefaultAsync(x => x.DriverId == command.DriverId, token);
        return driven is null
            ? WolverineContinue.NoProblems
            : Refused(409, $"Driver {driver.DriverNumber} is on shift in cab {driven.CabNumber}");
    }

    // The address says which cab it is, whatever the command says
    [WolverinePost("/cabs/{cabId}/shifts")]
    public static (Accepted, StartShift) Post(Guid cabId, StartShift command) =>
        (TypedResults.Accepted((string?)null), command with { CabId = cabId });

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix F — `src/CritterCabs.Fleet/Features/CabShift/Zones.cs`

````csharp
namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// The parts of the city. A cab says where it is by naming one.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
````

---

## Appendix G — `tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Alba" />
    <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
    <PackageReference Include="Bobcat.TUnit" />
    <PackageReference Include="Testcontainers.PostgreSql" />
    <PackageReference Include="TUnit" />
    <PackageReference Include="WolverineFx.Bobcat" />
    <PackageReference Include="WolverineFx.Bobcat.Http" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
  </ItemGroup>

</Project>
````

---

## Appendix H — `tests/CritterCabs.Fleet.Specs/FleetHost.cs`

````csharp
using Alba;
using Bobcat.Runtime;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Fleet as it runs, on a PostgreSQL of its own, with the clock that the specs move. All specs share one.
/// </summary>
public class FleetHost : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private IAlbaHost? _host;

    public IAlbaHost Host => _host!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Fleet", _postgres.GetConnectionString())
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode(); // One node, which owns every slot from the start
                services.ShareClock();
            }));
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null) await _host.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
````

---

## Appendix I — `tests/CritterCabs.Fleet.Specs/FleetSpec.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Wolverine.Bobcat.Http;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every spec of Fleet shares. They run one at a time, since they have one host, and one clock, between them.
/// </summary>
[NotInParallel("Fleet")]
public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
{
    [Before(Test)]
    public Task ForgetTheSpecBefore() => ResetAsync();

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
````

---

## Appendix J — `tests/CritterCabs.Fleet.Specs/Known.cs`

````csharp
namespace CritterCabs.Fleet.Specs;

/// <summary>
/// The cabs, drivers, terminals and shifts of the specs, with the ids they have in the Event Model.
/// </summary>
public static class Known
{
    public static readonly Guid Cab12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c12");
    public static readonly Guid Cab7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000c7");
    public static readonly Guid Cab99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c99");
    public static readonly Guid Driver4 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000d4");
    public static readonly Guid Driver9 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000d9");
    public static readonly Guid Driver99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000d99");
    public static readonly Guid Shift1 = Guid.Parse("01a2df48-7f00-7000-8000-000000000001");
    public static readonly Guid Shift2 = Guid.Parse("01a2e46e-db00-7000-8000-000000000002");
    public static readonly Guid Shift3 = Guid.Parse("01a2df3f-5740-7000-8000-000000000003");
    public static readonly Guid TerminalE12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e12");
    public static readonly Guid TerminalE13 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e13");
    public static readonly Guid TerminalE7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000e7");
    public static readonly Guid TerminalE99 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e99");

    public static DateTimeOffset Jan(int day, int hour, int minute) => new(2027, 1, day, hour, minute, 0, TimeSpan.Zero);
}
````

---

## Appendix K — `tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Start a shift. A driver takes a cab out.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("StartShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StartShift), Chapter = "Cab shift")]
public class StartShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task starts_a_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task starts_the_next_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(5, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift2, Driver4, TerminalE12, "Harbour", Jan(5, 6, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
    }

    [Test]
    public async Task refuses_a_second_shift_while_one_is_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenContext<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenPosted(new StartShift(Cab12, Shift2, Driver9, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenRefusedWith("Cab 12 is already on shift");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_driver_who_is_on_shift_in_another_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)),
            new ShiftStarted(Cab7, 7, Shift3, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenRefusedWith("Driver 4 is on shift in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_that_belongs_to_another_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE7, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("This terminal is installed in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_that_was_replaced()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new TerminalInstalled(Cab12, TerminalE13, Jan(1, 9, 10)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such terminal");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE99, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such terminal");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab99, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_driver_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver99, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such driver");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Moon", Jan(4, 6, 0)));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_second_shift_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenContext<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenReceived(new StartShift(Cab12, Shift2, Driver9, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_not_start_an_ended_shift_again()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 18, 5));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_time_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 9, 0)));

        ThenRefusedWith("The sent time is more than 5 minutes ahead");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-11-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 11 — report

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
