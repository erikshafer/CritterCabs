# Box 1 · pass 13 — the third slice, Onboard a driver

*Drafted 2026-12-23 in a cloud thread, after Commission a cab was built and Erik picked this slice, on a card of the same day, as the next one, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-13-onboard-a-driver`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's slice Onboard a driver, so that its 2 specs pass. The office posts a driver's number, and Fleet saves the driver and answers with an id, or refuses the number in the same call because another driver has it. No two drivers share a number, even when both are onboarded at the same instant, and one test that is not a spec shows that. The other 24 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-1-pass-13-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place the files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Every folder is there already.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-13.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Program.cs` | The unique index on a driver's number |
| B | `src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs` | The endpoint. The command and the event stay as they are |
| C | `tests/CritterCabs.Fleet.Specs/DriverNumbers.cs` | New: one number, sent 8 times at once |
| D | `tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs` | One line more, for this endpoint |
| E | `tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs` | The 2 specs, as steps |

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | "Numbers in use" is replaced |
| `docs/state.md` | The line under "Box" is replaced, the ledger gains a row at its end, the open item on a lost answer is replaced by two, and Onboard a driver goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Two slices are built in Fleet, Start a shift and Commission a cab, and their 16 specs pass. The chapter's other 26 are pending. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Three slices are built in Fleet, Start a shift, Commission a cab and Onboard a driver, and their 18 specs pass. The chapter's other 24 are pending. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab and starts its shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver has the same shape. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-Box 1: seven sessions, six spent. Deliverable: chapter 1's first slice built, with its specs green.
+Box 1: seven sessions, seven spent. Deliverable: chapter 1's first slice built, with its specs green.
+| 1 | 7 | DATE | The third slice, Onboard a driver, built with its 2 specs green |
-| How the office learns a cab's id when the answer to its commission is lost. The same number sent again is refused, and no view shows a cab that has never been on shift | The handoff for Install a terminal, which needs the id |
+| How the office learns the id of a cab or a driver when the answer that carries it is lost. The same number sent again is refused, and no view shows a cab that has never been on shift, or any driver's id | The handoff for Install a terminal, which needs the cab's id |
+| How a cab's terminal learns the driver's id, which a start has to name. A driver has a number, and only the answer to the office's call holds the id | The first program that starts a shift, such as a terminal or a simulator |
-| 1, a cab's shift | Onboard a driver | Handed off |
+| 1, a cab's shift | Onboard a driver | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 9 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-1-pass-13-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/DriverNumbers.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
```

2. `sha256sum` over the 5 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
c51da92fbf97a0cd444292bd1bd44662d4e7cb028bfd0e25afcac425701b114d  src/CritterCabs.Fleet/Program.cs
0ef930c0562434b2442c6d132d463b0255e3337aef161ac6af1c7daf11217541  src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
3206334ed85545c2735254b99e4cc761e518ff5cf6fdd21370a3f33d2cc2838d  tests/CritterCabs.Fleet.Specs/DriverNumbers.cs
fa7e8641b823ce9c30f91621ad3a7c6c4330ed1b465a166a527387ddf0840e22  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
0d240510f95633791df7cb69cf629dca569e505c058604468a5131dc2fb93e26  tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 49`, `failed: 0`, `succeeded: 25` and `skipped: 24`. The 25 are the 18 specs of the three slices, the audit, `CabNumbers`, `DriverNumbers`, and the two tests of `EveryEndpoint`, one of which runs three times, once for each endpoint. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary and the text of `onboards a driver` and `refuses a number that is in use` under `OnboardDriver` from the first file.
6. All 18 specs ran as steps and came out right. `refuses a number that is in use` is there twice, once for a cab and once for a driver. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  onboards a driver OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-1-pass-13.md --base BASE --against HEAD` exits 0. A line for each of the 5 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the third slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: box 1's deliverable is done, and one of its seven sessions was left. Erik picked this slice for it. With it, only Install a terminal is left of the slices that set up cabs and drivers.
- Decided before this pass: "Fleet has to know a cab and its driver before a shift", "Fleet keeps a driver's number and no name", and "no two cabs or drivers share a number", under "Modelling chapter 1" in `docs/rulings/box-1.md`. The entries under "Proposed in the slice's handoff", in "The third slice, Onboard a driver" there, are ruled by this freeze.
- **How it works.** As Commission a cab does. The endpoint starts the driver's stream itself, and 201 says that the driver is saved. It looks for the number first, and refuses it with 409 if a driver has it. Two at the same instant can both pass that look. Then the unique index fails the second as it is saved, nothing of it is kept, and `OnCommitFailed` answers with the same 409.
- **What differs from a cab.** A driver is not an actor. Marten keeps the driver's snapshot, through the inline projection that Start a shift set up in `Program.cs`, and Wolverine keeps the cab's. So whether the index's refusal reaches `OnCommitFailed` in the same form had to be tried. It does.
- **What no spec shows, and is worth Erik's look.**
  - A start names the driver by id, and nothing in chapter 1 tells a cab's terminal that id. A driver has a number, and only the answer to the office's call holds the id. No view shows it. The edits make this an open item.
  - If that answer is lost, the office can't learn the driver's id either, as with a cab. The edits add drivers to that open item.
  - Any whole number is taken, 0 and -3 too, and a number typed wrong stays taken, as with a cab.
  - The time the office sent is not checked, as with a cab. The ruling on times too far ahead names starts and positions.
- **What no test sees.** Two of the thirteen faults tried below passed every test. A `Location` header with a wrong path is one, since no test reads that header, here or for a cab. A look that asks the wrong question is the other, since the index then refuses the number with the same answer. That one only costs three errors in the log for each refusal.
- **The tests that are not specs.** `DriverNumbers` sends one number 8 times at once, as `CabNumbers` does for a cab. `EveryEndpoint` gains one line, so that a field left out of `OnboardDriver` is refused too.
- **Still open with Erik when this was drafted:** whether the Event Model gets a spec, for a cab and for a driver, that shows the second of two at the same instant. This pass doesn't wait for that. It leaves the model as it is, and shows the rule with a plain test.
- Not in this pass: any other slice, Install a terminal and its index, a way to read a driver, Dispatch and gRPC, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-23, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times on the final code, two or more runs side by side, since the unique index changes the store the specs share. Every run gave 25 passed, 24 skipped and none failed, in 12.2 to 14.5 seconds. No spec failed on a repeat run.
  - With two copies of Fleet on one database, one number was sent 16 times at the same instant, half to each copy, in 25 rounds. Every round gave one 201 and fifteen 409s, and saved one driver and one event. The index stopped 260 of the 375 refused, and the look stopped the rest.
  - Thirteen faults were put into the code one at a time, such as an answer with another id or an index left out. The specs and the tests caught eleven, and the two they did not are named above.
  - With the index on a driver's number taken out, `DriverNumbers` failed in 8 of 8 runs. The slice's 2 specs still passed, so that test is the only one that sees the index.
  - A cab commissioned and a driver onboarded over HTTP, with a terminal given as an event, started a shift over HTTP.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- No new finding on a JasperFx product. The endpoint returns ASP.NET Core's `Created` and not Wolverine's `CreationResponse`, for the reason in pass 12's handoff.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 02:16 | `handoff-lint` | This handoff, as a draft, and the 5 files placed from it in a clean clone | Nothing | No findings |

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

    // No two cabs share a number, and no two drivers do, even when both are saved at the same instant
    marten.Schema.For<Cab>().UniqueIndex(cab => cab.CabNumber);
    marten.Schema.For<Driver>().UniqueIndex(driver => driver.DriverNumber);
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

## Appendix B — `src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs`

````csharp
using JasperFx;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of OnboardDriver.
/// </summary>
public record OnboardDriver(int DriverNumber, DateTimeOffset SentAt);

/// <summary>
/// emitted by OnboardDriver.
/// </summary>
public record DriverOnboarded(Guid DriverId, int DriverNumber, DateTimeOffset OnboardedAt);

/// <summary>
/// Starts the driver's stream itself. A driver is not an actor, so there is no mailbox to send the command to, and the
/// answer says that the driver is saved, and which id Fleet gave it.
/// </summary>
public static class OnboardDriverEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(OnboardDriver command, IQuerySession session, CancellationToken token) =>
        await session.Query<Driver>().AnyAsync(x => x.DriverNumber == command.DriverNumber, token) ? InUse(command) : WolverineContinue.NoProblems;

    [WolverinePost("/drivers")]
    public static (Created<Guid>, StartStream<Driver>) Post(OnboardDriver command)
    {
        var driverId = Guid.CreateVersion7();
        return (TypedResults.Created($"/drivers/{driverId}", driverId),
            MartenOps.StartStream<Driver>(driverId, new DriverOnboarded(driverId, command.DriverNumber, command.SentAt)));
    }

    // Two at the same instant can both pass the check. The unique index on the number, set in Program.cs, then lets only
    // one of them be saved
    public static ProblemDetails OnCommitFailed(DocumentAlreadyExistsException _, OnboardDriver command) => InUse(command);

    private static ProblemDetails InUse(OnboardDriver command) =>
        new() { Status = 409, Detail = $"There is already a driver {command.DriverNumber}" };
}
````

---

## Appendix C — `tests/CritterCabs.Fleet.Specs/DriverNumbers.cs`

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
/// No two drivers share a number, however close together they are onboarded. A spec has one act, so this is a test of its
/// own and not a spec of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class DriverNumbers(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task Of_eight_drivers_onboarded_at_once_with_one_number_one_is_saved()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        var answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => http.PostAsJsonAsync("/drivers", new OnboardDriver(4, Jan(1, 9, 0)))));

        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Created)).IsEqualTo(1);
        await Assert.That(answers.Count(x => x.StatusCode == HttpStatusCode.Conflict)).IsEqualTo(7);

        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        await Assert.That(await session.Query<Driver>().CountAsync(x => x.DriverNumber == 4)).IsEqualTo(1);
        await Assert.That(await session.Events.QueryRawEventDataOnly<DriverOnboarded>().CountAsync()).IsEqualTo(1);
    }
}
````

---

## Appendix D — `tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs`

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
        ("/drivers", new OnboardDriver(4, Jan(1, 9, 0))),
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

## Appendix E — `tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Onboard a driver. The office onboards a driver, by number and with no name.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("OnboardDriver"), BobcatScenario]
[BobcatSlice(SliceType = typeof(OnboardDriver), Chapter = "Cab shift")]
public class OnboardDriverSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task onboards_a_driver()
    {
        GivenTheTimeIs(Jan(1, 9, 0));

        // Fleet makes the driver's id, and answers with it
        var driverId = await WhenPosted<Guid>(new OnboardDriver(4, Jan(1, 9, 0)));

        ThenResponseIs(201);
        ThenEventsOn<Driver>(driverId, new DriverOnboarded(driverId, 4, Jan(1, 9, 0)));
    }

    [Test]
    public async Task refuses_a_number_that_is_in_use()
    {
        await GivenEvents<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 0));

        await WhenPosted(new OnboardDriver(4, Jan(1, 9, 0)));

        ThenRefusedWith("There is already a driver 4");
        ThenResponseIs(409);
        ThenNothingCaused();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-1-pass-13-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 1 · pass 13 — report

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
