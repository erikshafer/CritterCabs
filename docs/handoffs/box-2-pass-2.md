# Box 2 · pass 2 — the fifth slice, Enter a zone

*Drafted 2026-12-24 in a cloud thread, after pass 1's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-2-enter-a-zone`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's slice Enter a zone, so that its 9 specs pass. A cab on shift says which zone it has driven into. Fleet refuses an unknown cab, a shift the cab never had, an unknown zone and a time too far ahead, in the same call. Otherwise it answers 202, and the cab decides. It records the position when it is the newest of the open shift, and ignores it when it is late, a repeat, or for a shift that is over.

The other 10 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place three files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Every folder is there already.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs` | The endpoint. The command and the event stay as they are |
| B | `src/CritterCabs.Fleet/Features/CabShift/SentTime.cs` | New. The rule on a time too far ahead, which Start a shift had to itself until now |
| C | `tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs` | The 9 specs, as steps |

**Then patch three files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-2.md | git apply
```

| File | Change |
|---|---|
| `Cab.cs` | The cab records a position or ignores it, and keeps the newest one's sent time |
| `StartShift.cs` | It takes the rule on a time too far ahead from `SentTime.cs`. What it does is the same |
| `EveryEndpoint.cs` | One line more, for this endpoint, and a test for a command that names another shift than its address |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index c1d8f4d..7d6d837 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -23,2 +23,5 @@ public class Cab : EventSourcedActor
 
+    /// <summary>When the newest position of the open shift was sent. The start gives the first one</summary>
+    public DateTimeOffset NewestPositionAt { get; set; }
+
     /// <summary>The shifts that are over, to tell a late message for one from a message for a shift the cab never had</summary>
@@ -35,2 +38,9 @@ public class Cab : EventSourcedActor
 
+    // Positions can arrive in another order than they were sent, or twice. One that is no newer is ignored. A newer one is
+    // recorded even when the zone is the same, or an older one that comes after it would be taken for a move
+    public ZoneEntered? Handle(EnterZone command) =>
+        ShiftId == command.ShiftId && command.SentAt > NewestPositionAt
+            ? new ZoneEntered(Id, command.ShiftId, command.Zone, command.SentAt)
+            : null;
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
@@ -49,3 +59,5 @@ public class Cab : EventSourcedActor
 
-    public void Apply(ShiftStarted e) => (ShiftId, DriverId) = (e.ShiftId, e.DriverId);
+    public void Apply(ShiftStarted e) => (ShiftId, DriverId, NewestPositionAt) = (e.ShiftId, e.DriverId, e.StartedAt);
+
+    public void Apply(ZoneEntered e) => NewestPositionAt = e.EnteredAt;
 
diff --git a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
index 21e6cb5..492a6d1 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
@@ -24,4 +24,2 @@ public static class StartShiftEndpoint
 {
-    private static readonly TimeSpan FurthestAhead = TimeSpan.FromMinutes(5);
-
     public static async Task<ProblemDetails> ValidateAsync(
@@ -36,3 +34,3 @@ public static class StartShiftEndpoint
         if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");
-        if (command.SentAt > time.GetUtcNow() + FurthestAhead) return Refused(400, "The sent time is more than 5 minutes ahead");
+        if (SentTime.IsTooFarAhead(command.SentAt, time)) return Refused(400, SentTime.TooFarAhead);
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index 5349eae..073087c 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -28,2 +28,8 @@ public class EveryEndpoint(FleetHost fleet)
         ("POST", $"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
+        .. CommandsToShift1(address, Shift1),
+    ];
+
+    public static IEnumerable<(string, string, object)> CommandsToShift1(Guid cab, Guid address) =>
+    [
+        ("POST", $"/cabs/{cab}/shifts/{address}/zones", new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20))),
     ];
@@ -32,2 +38,4 @@ public class EveryEndpoint(FleetHost fleet)
 
+    public static IEnumerable<(string, string, object)> CommandsSentToAnotherShift() => CommandsToShift1(Cab12, Shift2);
+
     // A field that is left out is not read as an empty id or the year 1
@@ -61,2 +69,12 @@ public class EveryEndpoint(FleetHost fleet)
 
+    [Test]
+    [MethodDataSource(nameof(CommandsSentToAnotherShift))]
+    public async Task A_command_that_names_another_shift_than_its_address_is_refused(string method, string address, object command)
+    {
+        using var answer = await SendAsync(method, address, command);
+
+        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
+        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two shifts");
+    }
+
     private async Task<HttpResponseMessage> SendAsync(string method, string address, object body)
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | The finding under "The import" says 11 specs, and two points come in after "Terminals, as built" |
| `docs/state.md` | The first line under "Box" and good state 2 are replaced, the ledger gains a row at its end, and Enter a zone goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Four slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver and Install a terminal, and their 26 specs pass. The chapter's other 19 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 10 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Ten specs are like this. Each says so in its note, and pass 10 added the outcome to each.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it.
+- **Positions, as built.** Enter a zone follows Start a shift: the endpoint checks and answers 202, and the cab records. The cab keeps the sent time of its shift's newest position, which the start sets first, and ignores a position that is no newer. With two copies of Fleet on one database, eight positions of one cab were sent at the same instant in a mixed order, for each of 25 cabs. Each cab ended on the newest, and none went back. A newer position in the same zone is recorded too, or an older one that comes after it would be taken for a move.
+- **A position right after its start.** The endpoint refuses it with "Cab 12 has no such shift" until the cab has recorded the start. With one copy of Fleet that took up to 0.14 seconds. With two it took up to 5, since a copy looks into its queue for the other's messages every 5 seconds, and up to 54 after one of the two was killed. The sender sends it again. That never helps when the cab ignored the start, as it does the second of two at the same instant: both are answered 202, and one of the two shifts stays unknown. To let such a position through to the cab is no way round: messages from two copies can overtake each other, and 10 of 50 first positions got ahead of their start and were lost.
-Box 2: seven sessions, one spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, two spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-2. Enter a zone, green.
+2. Enter a zone, green. Met on DATE: a cab on shift says where it is.
+| 2 | 2 | DATE | The fifth slice, Enter a zone, built with its 9 specs green |
-| 1, a cab's shift | Enter a zone | Handed off |
+| 1, a cab's shift | Enter a zone | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 10 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-2-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
src/CritterCabs.Fleet/Features/CabShift/SentTime.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

2. `sha256sum` over the 6 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
7415baa82a73b0630494d472d17843d9a911ee1f80a40b707578bceba3b65199  src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
606ccb3f0a78527a6da59cb24e255168b298f1e06416cf757d3f17c678cdf8e5  src/CritterCabs.Fleet/Features/CabShift/SentTime.cs
323e621cecd327caa51a8f6768a8c1ec551976ade66b26f0ab4f6168a6ebc548  tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs
25f8ae28ad5227d9226acd43b305437a844225fe4217a1d26b4e1ae61c1d78b3  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
5471eb5a6c7b73ddd67900734f666872e6e92f1d2e6e15924bb549da9dab239f  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
5a10f9f0dda232a22820089c12e2b8c30a7a01fd7461dae6ba488347ad26d08d  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 56`, `failed: 0`, `succeeded: 46` and `skipped: 10`. The 46 are the 35 specs of the five slices, the audit, `CabNumbers`, and the three tests of `EveryEndpoint`, which run five times, three times and once. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all 9 specs under `EnterZone`, from the first file.
6. All 35 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  starts a shift OK
  starts the next shift OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-2.md --base BASE --against HEAD` exits 0. A line for each of the 6 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the fifth slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 2's good state 2.
- Decided before this pass: "All six points of the review of the model are taken" and "A time is too far ahead when it is more than 5 minutes ahead of Fleet's clock", under "Modelling chapter 1" in `docs/rulings/box-1.md`, and the rules for an endpoint on the cab, under "The first slice, Start a shift" there. The entries in `docs/rulings/box-2.md` under "The fifth slice, Enter a zone" are ruled by this freeze.
- **How it works.** As Start a shift does. The endpoint checks what is saved, answers a refusal in the same call, and otherwise sends the command to the cab and answers 202. The cab records `ZoneEntered` when the shift is the open one and the sent time is newer than its newest position's. Otherwise it records nothing.
- **What is worth Erik's look.**
  - **A position right after its start can be refused.** The start is answered 202 before the cab has recorded it, and until then the shift is unknown. With one copy of Fleet that lasted up to 0.14 seconds, and with two up to 5. The terminal has to send the position again, and the refusal reads the same as one for a wrong shift. Letting it through to the cab is worse: 10 of 50 first positions got ahead of their start there and were lost, with no refusal. It is an open item in `docs/state.md` for the first terminal or simulator, and another for End a shift, where the same wait returns.
  - **Sending again does not always help.** Two starts of one cab at the same instant were both answered 202, and the cab ignored one, as ruled. Positions of the ignored shift are refused for good, in 8 of 8 rounds. After one of two copies of Fleet was killed, the wait for a first position was up to 54 seconds. So a terminal needs a limit, and the open item says so.
  - **Those 5 seconds are a setting.** A copy of Fleet looks into its queue for the other copy's messages every 5 seconds, which is Wolverine's default. Looking every 250 milliseconds, or turning on Wolverine's queue notifications, cut the wait to about half a second. Neither is in this pass, since Fleet has run as two copies only in trials. The open item on the nodes' timings in `docs/state.md` holds the numbers. In `Program.cs`, the first is `slots.UseShardedPostgresqlQueues("cabs", 4, q => q.ConfigureListening(l => l.PollingInterval(TimeSpan.FromMilliseconds(250))))`, and the second is `opts.Transports.GetOrCreate<PostgresqlTransport>().EnableQueueNotifications = true`, with `using Wolverine.Postgresql.Transport`.
  - **A newer position in the same zone is recorded.** The model says so only through the example in "Ignores an older position". No spec states it by itself.
- Not in the specs: that a start sets the first position's time. A fault there was the only one of 18 that nothing caught. It would show only when the shift before had a position with a later time than the new shift's, as from a clock that ran ahead.
- **The canvas** is not changed. The slice's 9 specs are built as they were modelled.
- Not in this pass: any other slice, a view of the cabs, Dispatch and gRPC, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 10 times, two runs side by side. Every run gave 46 passed, 10 skipped and none failed, in 12.3 to 14.0 seconds.
  - Eighteen faults were put into the code one at a time, such as an older position recorded, or a shift that is over refused. The specs and the tests caught 17. The one they did not is named above.
  - With two copies of Fleet on one database, eight positions of one cab were sent at the same instant, in a mixed order over both copies, for each of 25 cabs. All 200 calls were answered 202. Each cab ended on the newest position, and the times it recorded only go up. One position sent eight times at once was recorded once. The same came out with one copy. No message was set aside as failed.
  - For the first position after a start, 50 shifts were started over 15 seconds, and each position was sent as soon as its start was answered. The same trial ran on one copy, on two, on two with the endpoint's check of the shift taken out, and on two with each of the two settings.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **A gap in Wolverine's docs, drafted outside the repo and not filed.** The page on actors says that an actor handles its messages "one at a time, in order". That holds on the node that has the actor. A message sent from another node waits in the queue, and one sent later on the actor's own node is handled before it.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 15:35 | `handoff-lint` | This handoff, as a draft, and the 6 files placed or patched from it in a clean clone | Nothing | No findings |
| 15:46 | `handoff-lint` | This handoff, as the look-over left it, and the same 6 files | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors or HTTP endpoints, Marten's event streams, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs`

````csharp
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of EnterZone.
/// </summary>
public record EnterZone(Guid CabId, Guid ShiftId, string Zone, DateTimeOffset SentAt);

/// <summary>
/// emitted by EnterZone.
/// consumed by CabOnShift.
/// </summary>
public record ZoneEntered(Guid CabId, Guid ShiftId, string Zone, DateTimeOffset EnteredAt);

/// <summary>
/// Checks a position against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class EnterZoneEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid shiftId, EnterZone command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.ShiftId != shiftId) return Refused(400, "The address and the command name two shifts");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A shift that is over is no refusal. A position can come late, and the cab ignores it
        if (!cab.Had(shiftId)) return Refused(404, $"Cab {cab.CabNumber} has no such shift");

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");

        return SentTime.IsTooFarAhead(command.SentAt, time)
            ? Refused(400, SentTime.TooFarAhead)
            : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/shifts/{shiftId}/zones")]
    public static (Accepted, EnterZone) Post(EnterZone command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix B — `src/CritterCabs.Fleet/Features/CabShift/SentTime.cs`

````csharp
namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// The time a sender puts on its message. One too far ahead of Fleet's clock comes from a clock that is wrong. A position
/// with such a time would have the cab ignore every one after it, until that time came.
/// </summary>
public static class SentTime
{
    public const string TooFarAhead = "The sent time is more than 5 minutes ahead";

    private static readonly TimeSpan FurthestAhead = TimeSpan.FromMinutes(5);

    public static bool IsTooFarAhead(DateTimeOffset sentAt, TimeProvider time) => sentAt > time.GetUtcNow() + FurthestAhead;
}
````

---

## Appendix C — `tests/CritterCabs.Fleet.Specs/EnterZoneSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Enter a zone. The cab says which zone it has driven into.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("EnterZone"), BobcatScenario]
[BobcatSlice(SliceType = typeof(EnterZone), Chapter = "Cab shift")]
public class EnterZoneSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task records_a_new_zone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
    }

    [Test]
    public async Task ignores_an_older_position()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 6, 30));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_position_after_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 5));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Station", Jan(4, 18, 5)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_position_from_an_earlier_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
        GivenTheTimeIs(Jan(5, 6, 10));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Station", Jan(5, 6, 10)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab99, Shift1, "Station", Jan(4, 6, 20)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Moon", Jan(4, 6, 20)));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_shift_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift2, "Station", Jan(4, 6, 20)));

        ThenRefusedWith("Cab 12 has no such shift");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_time_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 9, 20)));

        ThenRefusedWith("The sent time is more than 5 minutes ahead");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 2 — report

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
