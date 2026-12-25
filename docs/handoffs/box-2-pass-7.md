# Box 2 · pass 7 — one driver, one cab

*Drafted 2026-12-24 in a cloud thread, while pass 6 runs, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-7-one-driver-one-cab`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Close a gap in Start a shift: a driver can be on shift in two cabs at once. Two starts of one driver, in two cabs, can both pass the endpoint's check, and today both cabs then record a shift. After this pass only one of them can. It is one more unique index, and one more spec, the slice's 15th.

The 134 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-7-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then patch four files,** and commit them. The command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-7.md | git apply
```

| File | Change |
|---|---|
| `Program.cs` | The unique index on the driver |
| `Cab.cs` | The comment above `OnCommitFailed` names the driver beside the terminal. No code changes |
| `CabShiftModel.cs` | Start a shift gains a spec, as the import wrote it, with the outcome that the import loses |
| `StartShiftSpecs.cs` | The spec, as steps |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 05e2326..7d1c3ac 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -58,5 +58,6 @@ public class Cab : EventSourcedActor
 
-    // Two cabs can both be sent one terminal at the same instant, and both pass the endpoint's check. The unique index on
-    // the terminal, set in Program.cs, then lets only one of them save it. The other ends up here, and ignores its install.
-    // Wolverine calls this for any message to the cab, and the terminal is the only thing of the cab's that can clash
+    // Two cabs can both be sent one terminal at the same instant, and both pass the endpoint's check. So can two starts of
+    // one driver in two cabs. The unique indexes on the terminal and the driver, set in Program.cs, then let only one cab
+    // save its event. The other ends up here, and ignores its message. Wolverine calls this for any message to the cab, and
+    // nothing else of the cab's can clash
     public static void OnCommitFailed(DocumentAlreadyExistsException _)
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index 55f5370..4fe3c9d 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -348,2 +348,20 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("StartShift/ignores a driver who got past the check", new SpecificationBody
+            {
+                Note = "Cab 7 recorded its start after the check. The message reaches the cab itself. The cab handles it and records nothing",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("StartShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["terminalId"] = "01a2d07a-3680-7000-8000-000000000e12", ["zone"] = "Harbour", ["sentAt"] = "2027-01-04T07:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("StartShift/does nothing the second time", new SpecificationBody
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index 5b6df76..c4b0f12 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -30,2 +30,5 @@ builder.Services.AddMarten(marten =>
     marten.Schema.For<Cab>().UniqueIndex(cab => cab.TerminalId!);
+
+    // Nor a driver. A cab has one only while it is on shift
+    marten.Schema.For<Cab>().UniqueIndex(cab => cab.DriverId!);
 }).IntegrateWithWolverine();
diff --git a/tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs b/tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
index ab45599..d1b7945 100644
--- a/tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
@@ -196,2 +196,21 @@ public class StartShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
 
+    [Test]
+    public async Task ignores_a_driver_who_got_past_the_check()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
+        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
+        await GivenEventsOn<Cab>(Cab7,
+            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
+            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)),
+            new ShiftStarted(Cab7, 7, Shift3, Driver4, 4, "Harbour", Jan(4, 6, 0)));
+        GivenTheTimeIs(Jan(4, 7, 0));
+
+        await WhenReceived(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 7, 0)));
+
+        ThenHandled<StartShift>();
+        ThenNothingCaused();
+    }
+
     [Test]
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands" is replaced |
| `docs/event-model/README.md` | Three points are replaced: the finding on Bobcat's import, "Terminals, as built" and "The gap at the check". Two come in after the last |
| `docs/state.md` | Under "Box" and "Plan" a line each is replaced, the ledger gains a row at its end, and two open items are replaced |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 60 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 has built what it set out to, and closes next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 has built what it set out to, and closes next. [The state page](docs/state.md) says where it stands today.
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Twelve specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the other two were written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
-- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
+- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one. The index on the driver, below, relies on that, and a later unique index on the cab would be ignored in the same way.
-- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill.
+- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill. The cab ignores the second start when both are for it. When they are for two cabs, the next point holds.
+- **One driver, one cab, as built.** Two starts of one driver in two cabs can both pass the check. Until the fix, both cabs then recorded a shift: 40 of 40 drivers with one copy of Fleet, for starts sent at the same instant, and 23 of 40 with two. Now a unique index on the driver in the cab's inline snapshot stops the second, as the terminal's does, and that cab ignores its start. In 320 such races, on one copy and on two, no driver was on shift in two cabs. The loser was answered 202, so it learns nothing until it sends something: its first position is refused with "Cab 12 has no such shift", and its start sent again with "Driver 4 is on shift in cab 7". Each start that the index stops costs six errors in the log and an empty event in the store.
+- **A database from before that index.** When a driver is on shift in two cabs in it, the index can't be made, and Fleet stops at start with "could not create unique index". It changes nothing. The error doesn't name the driver, but this does: `select data->>'DriverId', count(*) from fleet.mt_doc_cab where data->>'DriverId' is not null group by 1 having count(*) > 1`. Run the code from before the index once more and end one of the two shifts. After that the new code starts, as it did in a trial.
-Box 2: seven sessions, five spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, six spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-A slice is counted as one session, and so is the ride's model. The two that are left could connect the two services.
+A slice is counted as one session, and so are the ride's model and the fix of one driver in two cabs. The one that is left could begin to connect the two services.
+| 2 | 6 | DATE | One driver, one cab: a gap in Start a shift that the review of the decisions had found, closed with one more spec |
-| What a terminal does when a position is refused because the cab has not recorded its start yet. It has to send the position again, and it needs a limit. The refusal reads the same as one for a wrong shift, and as one for a start that was answered 202 and then ignored by the cab, where sending again never helps. After a copy of Fleet was killed, the wait was up to 54 seconds | The first program that starts a shift, such as a terminal or a simulator |
+| What a terminal does when a position is refused because the cab has not recorded its start yet. It has to send the position again, and it needs a limit. The refusal reads the same as one for a wrong shift, and as one for a start that was answered 202 and then ignored by the cab, where sending the position again never helps. Sending the start again tells: when another cab has the driver, it is refused with that cab's number, as it was in 134 of 134 tries. But it is a real start. Once the other cab's shift is over, it is taken. After a copy of Fleet was killed, the wait was up to 54 seconds | The first program that starts a shift, such as a terminal or a simulator |
-| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead. A database with shifts from before the office's board needs `projections rebuild` once, or the board leaves those cabs out | Fleet first runs outside its specs, as with Aspire |
+| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead. A database with shifts from before the office's board needs `projections rebuild` once, or the board leaves those cabs out. One in which a driver is on shift in two cabs stops Fleet at start, and `docs/event-model/README.md` says what to do then. Started with `--urls`, Fleet ends with exit code 0 even so, and whatever runs it takes that for a clean end | Fleet first runs outside its specs, as with Aspire |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 8 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-7-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

2. `sha256sum` over the 4 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not what the patch makes of it; it is a stop, not a fix by hand.

```text
7b72ac7ffa7941618390333e19e2a351a46360a73fcd2755c22b85d154af217a  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
94daf9d474d8f93044e245d412966e5368479d8ac80d2e6749352bea5a9ea453  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
9939d62b74efe72c82d12a2c04cb12e805fc144a4bc340c62cc84d7bc1bc38e2  src/CritterCabs.Fleet/Program.cs
48309dcdf8c41ac967043b5d66b8e809bc0d9637bfd893d2e08587e33ca952ea  tests/CritterCabs.Fleet.Specs/StartShiftSpecs.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 210`, `failed: 0`, `succeeded: 76` and `skipped: 134`. The 76 are the 61 specs of the seven slices, the audits of Fleet and Dispatch, `CabNumbers`, and the three tests of `EveryEndpoint`, which run six times, four times and twice. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of "ignores a driver who got past the check" under `StartShift`, from the first file.
6. All 61 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ends a shift whose last position has a later time OK
  ends the shift OK
  ends the shift after the cab lost its ride OK
  ends the shift once the ride is over OK
  ends the shift while an offer is open OK
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an end that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  leaves out a cab released after its shift OK
  leaves out a cab whose shift ended OK
  leaves the next shift alone OK
  lets the office end a shift OK
  lists each cab on shift OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses an end while the cab has a ride OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
  shows a cab as waiting after a yes OK
  shows a cab with a ride OK
  shows a customer on board OK
  shows an offer no more once its time is over OK
  shows an open offer OK
  shows the newest zone OK
  starts a shift OK
  starts the next shift OK
  takes an end whose time is too far ahead OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-7.md --base BASE --against HEAD` exits 0. A line for each of the 4 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are closing a gap in a slice that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: the review of the decisions of 2026-12-23 found that nothing stands behind the endpoint's check that a driver has one cab. Pass 11 of box 1 had said so too, in its handoff's Context, as a gap. On 2026-12-24 the finding was still open, and Erik ruled on what was left: "These are all bugs. They are issues. We need to address all of them."
- Decided before this pass, on a card: a driver who is on shift in one cab is refused a start in another, at the endpoint's check, under "Modelling chapter 1" in `docs/rulings/box-1.md`. That stays. The entries under "One driver, one cab" in `docs/rulings/box-2.md` that are marked as proposed are ruled by this freeze.
- **How it goes wrong today.** The endpoint looks for the driver among the cabs that have recorded a shift, answers 202 and sends the start to the cab. Until that cab has recorded it, a start in another cab finds the driver free too. Then both cabs record a shift with one driver, both stand on the office's board, and both could be offered rides.
- **How the fix works.** The cab's saved snapshot has the driver only while the cab is on shift. With a unique index on it, PostgreSQL lets one of the two cabs save its start and refuses the other. The cab already ignores such a refusal, since Install a terminal: `OnCommitFailed` in `Cab.cs` takes it. So the fix is one line in `Program.cs`, and the rest is the spec and the words around it.

| Two starts of one driver, in two cabs | Before | After |
|---|---|---|
| The second is sent once the first is recorded | 409, "Driver 4 is on shift in cab 7" | The same |
| Both pass the check, and both are answered 202 | Both cabs record a shift | One cab records it, and the other ignores its start |

- **What is worth Erik's look.**
  - **How often it happens.** It takes no rare timing. With starts sent at the same instant, 40 of 40 drivers were on shift in two cabs on one copy of Fleet, and 23 of 40 on two. With two copies the starts need not be that close: sent up to 5 seconds apart, both still passed the check for 16 of 80 drivers.
  - **What the loser meets.** It was answered 202, and nothing tells it that its start did not count. Its first position is refused with "Cab 12 has no such shift". When it sends the start again, it is refused with "Driver 4 is on shift in cab 7", so that is how a terminal finds out. But a start sent again is a real one: once the other cab's shift was over, it was taken, in 67 of 67 tries. `docs/state.md` holds this for the first terminal or simulator.
  - **Which of the two cabs wins is chance.** It is the one that saves first, not the one that was sent first.
  - **A database that already has a driver in two cabs stops Fleet at start,** since the index can't be made. Tried: Fleet changes nothing and stops, the error does not name the driver, and once the code from before had ended one of the two shifts, the new code started. `docs/event-model/README.md` gets the query that finds such drivers. No such database is known, since Fleet has only run in its specs and in trials. A database with shifts open and no driver in two cabs started without trouble, and its index was made.
  - **The session.** This pass takes box 2's sixth, and leaves one. The cheaper way was to park the gap with a trigger, as with a cab's wrong number, and Erik asked for it to be addressed.
- **Not chosen:** a driver as an actor of its own, which gives itself to one cab. It would refuse the second start in so many words, but it adds a message and a wait to every start, for a case the index covers.

| Tried in real races, 40 drivers in each round | One copy of Fleet | Two copies |
|---|---|---|
| Drivers in two cabs before the fix, starts at the same instant | 40 of 40 | 23 of 40 |
| Drivers in two cabs after it, starts at the same instant | 0 of 80 | 0 of 80 |
| Drivers in two cabs after it, starts up to 5 seconds apart | 0 of 80 | 0 of 80 |
| Starts that got past the check and were then ignored | 80 | 54 |

- **What an ignored start costs.** Six errors in the log, which Marten writes itself, and one empty event in the store. No message was set aside as failed. Of the cabs that lost, 67 then took another driver at once, and the other 67 took the same driver after the first shift had ended. So a loser is not stuck.
- **A trap for later.** `OnCommitFailed` takes the refusal of any unique index on the cab. The next index on the cab would be ignored in the same silence.
- **The canvas and the board file** were changed with this handoff's pull request, before this pass: the spec, and one sentence in the answer to "May one driver have two cabs on shift at once?". The spec names on the canvas match the three board files, all 195.
- **Pass 6 may merge before this pass or after it.** Its handoff has it touch only the skill's own files and its report. This pass touches none of them.
- Not in this pass: correcting a cab's number and a driver leaving, which Erik parked on the cut list on 2026-12-24, any other slice, a terminal's retries, and the errors in the log. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The new spec fails without the index, with a `ShiftStarted` that should not be there, and passes with it.
  - The whole suite ran 10 times, two runs side by side. Every run gave 76 passed, 134 skipped and none failed, in 12.6 to 15.0 seconds.
  - Eight faults were put into the code one at a time, such as an index that is not unique, or a cab that keeps its driver after the shift. The specs caught all eight.
  - After the races, the events, the cabs' snapshots and the office's board agreed, for every cab.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **One new finding on JasperFx 3.38.1,** drafted outside the repo and not opened. `docs/state.md` holds it until Erik says whether to open it. With `--urls` among its arguments, `RunJasperFxCommands` skips the command line and does `return host.RunAsync().ContinueWith(_ => 0);`. That also runs when `RunAsync` has failed, so a service that could not start ends with exit code 0, and whatever started it takes that for a clean end. Without `--urls` it ends with 1. It shows in a repro of one file, and `await host.RunAsync(); return 0;` would fix it. The error itself is in the log either way.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 00:53 | `handoff-lint` | This handoff, as a draft, and the 4 files patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no change to an endpoint, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors, Marten's projections, documents or indexes, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-7-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 7 — report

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
