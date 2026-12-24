# Box 1 · pass 12 — the second slice, Commission a cab

*Drafted 2026-12-23 in a cloud thread, after Start a shift was built and Erik picked, on cards of the same day, this slice as the next one and a change to the endpoint of the first, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-12-commission-a-cab`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's slice Commission a cab, so that its 2 specs pass. The office posts a cab's number, and Fleet saves the cab and answers with its id, or refuses the number in the same call because another cab has it. No two cabs share a number, even when both are commissioned at the same instant. The pass also carries a ruling on Start a shift: a start that names two different cabs is refused. Three tests that are not specs come with it. The other 26 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-1-pass-12-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place the files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Every folder is there already.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-12.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Program.cs` | The unique index on a cab's number |
| B | `src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs` | The endpoint. The command and the event stay as they are |
| C | `src/CritterCabs.Fleet/Features/CabShift/StartShift.cs` | A start that names two different cabs is refused |
| D | `tests/CritterCabs.Fleet.Specs/CabNumbers.cs` | New: one number, sent 8 times at once |
| E | `tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs` | The 2 specs, as steps |
| F | `tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs` | New: what every endpoint refuses |

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | "Numbers in use" is replaced |
| `docs/state.md` | The line under "Box" is replaced, the ledger gains a row at its end, the open item on the unique indexes is replaced by two, and Commission a cab goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. The first slice, Start a shift, is built in Fleet, and its 14 specs pass. The chapter's other 28 are pending. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Two slices are built in Fleet, Start a shift and Commission a cab, and their 16 specs pass. The chapter's other 26 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which starts a cab's shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab and starts its shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-- **Numbers in use.** A unique index on the cab's inline snapshot refuses a second cab with the same number. On Marten 10.6.0 alone, one number sent 8 times at the same instant saved one cab in each of 25 rounds, and the others got a `DocumentAlreadyExistsException`. It was not tried with Wolverine. To refuse in the same call, the endpoint has to write `CabCommissioned` itself, and not send it to the cab's mailbox. The same goes for a driver.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver has the same shape. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-Box 1: seven sessions, five spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, six spent. Deliverable: chapter 1's first slice built, with its specs green.
+| 1 | 6 | DATE | The second slice, Commission a cab, built with its 2 specs green |
-| Whether the unique indexes on a cab's number and on its terminal hold in Fleet as they did on Marten alone, and what the cab does when two installs of one terminal clash | The handoff for Commission a cab, and the one for Install a terminal |
+| Whether a unique index on a cab's terminal holds in Fleet as it did on Marten alone, and what the cab does when two installs of one terminal clash. The one on its number holds | The handoff for Install a terminal |
+| How the office learns a cab's id when the answer to its commission is lost. The same number sent again is refused, and no view shows a cab that has never been on shift | The handoff for Install a terminal, which needs the id |
-| 1, a cab's shift | Commission a cab | Handed off |
+| 1, a cab's shift | Commission a cab | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 10 paths, and nothing else:

```text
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

2. `sha256sum` over the 6 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
7b779ba2fbe8f3510bd22f039dc47882e9573257aec779a33d3aad099f3b9a0b  src/CritterCabs.Fleet/Program.cs
5baf56a80b4c3c29914345ff33a77f3e808dc4eaa84814c965324608ca9e2f90  src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
702ce8365548a3e4ffcc61eae0d9d6dbb9e510458ffe67db85e66d41fbced303  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
4be5e2cfabdfccb162388ae0177e51214d83e46107d2ad6e88cbc68673dcb085  tests/CritterCabs.Fleet.Specs/CabNumbers.cs
b2273f7019d7c5b1837f31209dba96c89bbc531c4cbe775af1fecad39a4f11ce  tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
29114cb77cb76c69cffda4c14297676a8061df04b41a3ce2f2872b665411aec4  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 47`, `failed: 0`, `succeeded: 21` and `skipped: 26`. The 21 are the 16 specs of the two slices, the audit, and the tests in Appendices D and F, one of which runs twice, once for each endpoint. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary and the text of `commissions a cab` and `refuses a number that is in use` under `CommissionCab` from the first file.
6. All 16 specs ran as steps and came out right. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-12.md --base BASE --against HEAD` exits 0. A line for each of the 6 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the second slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 1's deliverable is done, and two of its seven sessions were left. Erik picked this slice for the next one. It is the first try of the unique index on a cab's number inside Fleet, an open item on `docs/state.md`.
- Decided before this pass: "A second cab with a number in use is refused at once", under "Modelling chapter 1" in `docs/rulings/box-1.md`, and the two cards under "The second slice, Commission a cab" there. The entries under "Proposed in the slice's handoff" are ruled by this freeze.
- **How it works.** There is no cab yet to send a message to, so the endpoint starts the cab's stream itself, and 201 says that the cab is saved. It looks for the number first, and refuses it with 409 if a cab has it. Two at the same instant can both pass that look. Then the unique index fails the second as it is saved, nothing of it is kept, and `OnCommitFailed` answers with the same 409.
- **Why it looks first, when the index would do.** A number in use is an ordinary refusal. Each save that the index stops costs three errors with stack traces in the log, and Marten puts an empty `tombstone` event in the store to fill the gap in its numbering. The look costs one query.
- **What no spec shows, and is worth Erik's look.**
  - If the answer to a commission is lost, the office can't learn the cab's id. Sending it again is refused, since the number is in use, and no view shows a cab that has never been on shift. Install a terminal needs that id. The edits make it an open item for that slice's handoff.
  - Any whole number is taken, 0 and -3 too. A number typed wrong stays taken, since no slice corrects a cab or takes one out of use.
  - A commission's sent time is not checked. The ruling on times too far ahead names starts and positions.
  - A start with an address that names a cab Fleet doesn't know, and a command that names another cab, gets the 400 for two cabs and not the 404.
- **The tests that are not specs.** The audit fails for a spec that the model doesn't have, so three rules get plain TUnit tests. `CabNumbers` sends one number 8 times at once, which a spec, with its one act, can't do. `EveryEndpoint` holds what every endpoint refuses. A new endpoint adds its command there, in one line: to `Commands`, or to `CommandsToCab12` when the cab's id is in its address. Both tests post, so the first endpoint that takes a PUT, Install a terminal, has to add the method too.
- Not in this pass: any other slice, Onboard a driver and its index on a driver's number, the index on a terminal, a way to read a cab, Dispatch and gRPC, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-23, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times on the final code, in two runs side by side, since the unique index changes the store the specs share. Every run gave 21 passed, 26 skipped and none failed, in 9.5 to 10.5 seconds. No spec failed on a repeat run.
  - With two copies of Fleet on one database, one number was sent 16 times at the same instant, half to each copy, in 25 rounds. Every round gave one 201 and fifteen 409s, and saved one cab and one event. The index stopped 259 of the 375 refused, and the look stopped the rest.
  - Ten faults were put into the code one at a time, such as an answer with another id or a start for another cab let through. The specs and the tests caught all ten.
  - With the index taken out, `CabNumbers` failed in 10 of 10 runs, and all 8 cabs were saved each time. The specs still passed, so that test is the only one that sees the index.
  - A cab commissioned over HTTP, then given a terminal and a driver as events, started a shift over HTTP. So the actor picks up a cab that it did not make itself.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows. The CI workflow runs the same suite with Docker since pass 11.
- **A finding on Wolverine, drafted with a repro, outside the repo, and not filed.** An endpoint that returns Wolverine's own `CreationResponse` sets its `Location` header before the save. When the save then fails and `OnCommitFailed` answers 409, the answer still carries the `Location` of the thing that was not saved. So this endpoint returns ASP.NET Core's `Created`, which is written only after the save, as Start a shift returns its `Accepted`.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 23:59 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |
| 23:59 | `handoff-lint` | The same after three wording changes, and the 6 files placed from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's HTTP endpoints, Marten's event streams, projections or indexes, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Program.cs`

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

    // No two cabs share a number, even when both are commissioned at the same instant
    marten.Schema.For<Cab>().UniqueIndex(cab => cab.CabNumber);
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

## Appendix B — `src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs`

````csharp
using JasperFx;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of CommissionCab.
/// </summary>
public record CommissionCab(int CabNumber, DateTimeOffset SentAt);

/// <summary>
/// emitted by CommissionCab.
/// </summary>
public record CabCommissioned(Guid CabId, int CabNumber, DateTimeOffset CommissionedAt);

/// <summary>
/// Starts the cab's stream itself, and does not send the command on, since there is no cab yet to send it to. So the
/// answer says that the cab is saved, and which id Fleet gave it.
/// </summary>
public static class CommissionCabEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(CommissionCab command, IQuerySession session, CancellationToken token) =>
        await session.Query<Cab>().AnyAsync(x => x.CabNumber == command.CabNumber, token) ? InUse(command) : WolverineContinue.NoProblems;

    [WolverinePost("/cabs")]
    public static (Created<Guid>, StartStream<Cab>) Post(CommissionCab command)
    {
        var cabId = Guid.CreateVersion7();
        return (TypedResults.Created($"/cabs/{cabId}", cabId),
            MartenOps.StartStream<Cab>(cabId, new CabCommissioned(cabId, command.CabNumber, command.SentAt)));
    }

    // Two at the same instant can both pass the check. The unique index on the number, set in Program.cs, then lets only
    // one of them be saved
    public static ProblemDetails OnCommitFailed(DocumentAlreadyExistsException _, CommissionCab command) => InUse(command);

    private static ProblemDetails InUse(CommissionCab command) =>
        new() { Status = 409, Detail = $"There is already a cab {command.CabNumber}" };
}
````

---

## Appendix C — `src/CritterCabs.Fleet/Features/CabShift/StartShift.cs`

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
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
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

    [WolverinePost("/cabs/{cabId}/shifts")]
    public static (Accepted, StartShift) Post(StartShift command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix D — `tests/CritterCabs.Fleet.Specs/CabNumbers.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using CritterCabs.Fleet.CabShift;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// No two cabs share a number, however close together they are commissioned. A spec has one act, so this is a test of its
/// own and not a spec of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class CabNumbers(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task Of_eight_cabs_commissioned_at_once_with_one_number_one_is_saved()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        var answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => http.PostAsJsonAsync("/cabs", new CommissionCab(12, Jan(1, 9, 0)))));

        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Created)).IsEqualTo(1);
        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Conflict)).IsEqualTo(7);

        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        await Assert.That(await session.Query<Cab>().CountAsync(x => x.CabNumber == 12)).IsEqualTo(1);
        await Assert.That(await session.Events.QueryRawEventDataOnly<CabCommissioned>().CountAsync()).IsEqualTo(1);
    }
}
````

---

## Appendix E — `tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Commission a cab. The office commissions one of the company's cabs.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CommissionCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CommissionCab), Chapter = "Cab shift")]
public class CommissionCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task commissions_a_cab()
    {
        GivenTheTimeIs(Jan(1, 9, 0));

        // Fleet makes the cab's id, and answers with it
        var cabId = await WhenPosted<Guid>(new CommissionCab(12, Jan(1, 9, 0)));

        ThenResponseIs(201);
        ThenEventsOn<Cab>(cabId, new CabCommissioned(cabId, 12, Jan(1, 9, 0)));
    }

    [Test]
    public async Task refuses_a_number_that_is_in_use()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 0));

        await WhenPosted(new CommissionCab(12, Jan(1, 9, 0)));

        ThenRefusedWith("There is already a cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
    }
}
````

---

## Appendix F — `tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CritterCabs.Fleet.CabShift;
using Microsoft.AspNetCore.TestHost;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every endpoint refuses, whichever slice it belongs to. The rules are no slice's own, so these are tests and not
/// specs of the Event Model. A new endpoint adds its command here.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Fleet")]
public class EveryEndpoint(FleetHost fleet)
{
    public static IEnumerable<(string, object)> Commands() =>
    [
        ("/cabs", new CommissionCab(12, Jan(1, 9, 0))),
        .. CommandsToCab12(Cab12),
    ];

    public static IEnumerable<(string, object)> CommandsToCab12(Guid address) =>
    [
        ($"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
    ];

    public static IEnumerable<(string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);

    // A field that is left out is not read as an empty id or the year 1
    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_command_that_leaves_a_field_out_is_refused(string address, object command)
    {
        using var http = fleet.Host.GetTestServer().CreateClient();
        var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();

        foreach (var field in whole.Select(x => x.Key).ToArray())
        {
            var body = whole.DeepClone().AsObject();
            body.Remove(field);

            var answer = await http.PostAsJsonAsync(address, body);

            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.UnprocessableEntity).Because($"{field} is left out");
            await Assert.That(await answer.Content.ReadAsStringAsync()).Contains(field);
        }
    }

    [Test]
    [MethodDataSource(nameof(CommandsSentToAnotherCab))]
    public async Task A_command_that_names_another_cab_than_its_address_is_refused(string address, object command)
    {
        using var http = fleet.Host.GetTestServer().CreateClient();

        var answer = await http.PostAsJsonAsync(address, command);

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two cabs");
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-12-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 12 — report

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
