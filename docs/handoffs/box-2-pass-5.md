# Box 2 · pass 5 — the seventh slice, End a shift

*Drafted 2026-12-24 in a cloud thread, after pass 4's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-5-end-a-shift`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's last slice, End a shift, so that its 13 specs pass. The driver ends the shift, or the office does it for them. A cab that has a ride is refused, until the ride is over. With this slice, chapter 1 is finished, and so is everything that box 2 set out to build.

The 134 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-5-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-5.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/EndShift.cs` | The command, its event, and the endpoint that checks an end and sends it to the cab |
| B | `tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs` | The 13 specs, as steps |

**Then patch three files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-5.md | git apply
```

| File | Change |
|---|---|
| `Cab.cs` | The cab knows its ride, and ends its shift when it has none |
| `CabShiftModel.cs` | End a shift gains two specs, as the import wrote them |
| `EveryEndpoint.cs` | The three tests that cover every endpoint take the end too |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 7d6d837..05e2326 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -1 +1,2 @@
+using CritterCabs.Fleet.CabRide;
 using JasperFx;
@@ -23,2 +24,5 @@ public class Cab : EventSourcedActor
 
+    /// <summary>The ride the cab has, from its driver's yes until the drop-off or a release</summary>
+    public Guid? RideId { get; set; }
+
     /// <summary>When the newest position of the open shift was sent. The start gives the first one</summary>
@@ -45,2 +49,8 @@ public class Cab : EventSourcedActor
 
+    // The driver can say yes to a ride while the end waits for the cab. So the cab looks again, and stays on shift for the ride
+    public ShiftEnded? Handle(EndShift command) =>
+        ShiftId == command.ShiftId && RideId is null
+            ? new ShiftEnded(Id, command.ShiftId, command.SentAt)
+            : null;
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
@@ -63,2 +73,8 @@ public class Cab : EventSourcedActor
 
+    public void Apply(OfferAccepted e) => RideId = e.RideId;
+
+    public void Apply(CabReleased _) => RideId = null;
+
+    public void Apply(CustomerDroppedOff _) => RideId = null;
+
     public void Apply(ShiftEnded e)
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index e7b7ce5..55f5370 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -779,2 +779,16 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("EndShift/takes an end whose time is too far ahead", new SpecificationBody
+            {
+                Note = "The clock says 15:00. A wrong clock can't keep a shift open",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("EndShift/refuses a shift the cab never had", new SpecificationBody
@@ -864,2 +878,20 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("EndShift/ends the shift after the cab lost its ride", new SpecificationBody
+            {
+                Note = "The customer cancelled",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("EndShift/ends the shift while an offer is open", new SpecificationBody
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index 073087c..22daf00 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -34,2 +34,3 @@ public class EveryEndpoint(FleetHost fleet)
         ("POST", $"/cabs/{cab}/shifts/{address}/zones", new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20))),
+        ("POST", $"/cabs/{cab}/shifts/{address}/end", new EndShift(Cab12, Shift1, Jan(4, 18, 0))),
     ];
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | Four points come in after "An event for a cab that is off shift" |
| `docs/state.md` | The first line under "Box" and good state 5 are replaced, the ledger gains a row at its end, and End a shift goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Six slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal, Enter a zone and See the cabs on shift, and their 47 specs pass. The chapter's other 11 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 60 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 has built what it set out to, and closes next. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position and lists the cabs on shift over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+- **An end, as built.** End a shift follows Enter a zone: the endpoint checks and answers 202, and the cab records. The cab knows its ride from the driver's yes until the drop-off or a release, and refuses to end its shift meanwhile. A slice that gives a cab a ride, or takes it away, only has to record its event, since the cab reads them all already.
+- **What a driver meets around an end.** An answer of 202 says that the message is saved, not that the cab has acted on it. Until it has, an end right after a start or a drop-off is refused, and so is a new start right after an end, in the same cab or in another. With one copy of Fleet that took up to 0.23 seconds. With two it took up to 5.08 for about half the cabs, those whose cab lives in the other copy. After a copy was killed, a new start was refused for up to 60. The sender sends it again.
+- **An end can be answered 202 and not count.** When the driver's yes to a ride gets to the cab first, the cab stays on shift for the ride. With both sent at the same instant, that was 27 of 72. Nothing tells the driver, but the office's board still shows the cab.
+- **What a cab remembers.** Each ended shift adds 40 bytes to the cab's snapshot, which is saved again with each of its events. At two shifts a day that is about 29 KB in a year. In a trial of 300 shifts the cab did not get slower.
-Box 2: seven sessions, four spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, five spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-5. End a shift, green.
+5. End a shift, green. Met on DATE: a driver or the office ends a shift, but not during a ride. All seven slices of chapter 1 are built.
+| 2 | 5 | DATE | The seventh slice, End a shift, built with its 13 specs green, and chapter 1 finished |
-| 1, a cab's shift | End a shift | Handed off |
+| 1, a cab's shift | End a shift | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 9 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-5-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

2. `sha256sum` over the 5 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
a3f2fc84486018f942234c5261874ea1672de1e0d53086a9a03e1c0e014219a2  src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
ee380b74d4d3ed27f94ef7cf79e1215c5d9de95e611a0e3eeebd01caf91fea75  tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
1dd70f382c0239a60a3fbe3b5325ae1129eb694bf9ac267dae73ed615df4ca32  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
fbe121e3097f40a8a04d77466257379d202954e000fd4465ba970303cd82f9a3  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
c895c41a01b6b64693fb95d9b9ea350e8fc1cc540e4571dc868d741550c98c74  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 209`, `failed: 0`, `succeeded: 75` and `skipped: 134`. The 75 are the 60 specs of the seven slices, the audits of Fleet and Dispatch, `CabNumbers`, and the three tests of `EveryEndpoint`, which run six times, four times and twice. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all 13 specs under `EndShift`, from the first file.
6. All 60 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-5.md --base BASE --against HEAD` exits 0. A line for each of the 5 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the seventh slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 2's good state 5, the last one.
- Decided before this pass, on cards: a cab that has a ride is refused an end, with "Cab 12 has a ride", under "Modelling the ride" in `docs/rulings/box-2.md`. The office can end a shift, under "Modelling chapter 1" in `docs/rulings/box-1.md`. An end's time is not checked, so that a wrong clock can't keep a shift open, under the same heading. The entries under "The seventh slice, End a shift" in `box-2.md` are ruled by this freeze.
- **How it works.** As Enter a zone does. The endpoint checks what is saved, answers a refusal in the same call, and otherwise sends the command to the cab and answers 202. The cab records `ShiftEnded` when the shift is the open one and it has no ride. Otherwise it records nothing.

| The end is for | The answer | What the cab records |
|---|---|---|
| The open shift, and the cab has no ride | 202 | The end |
| The open shift, and an offer is open | 202 | The end. The offer lapses in Dispatch |
| The open shift, and the cab has a ride | 409, "Cab 12 has a ride" | Nothing |
| The open shift, and the driver says yes to a ride after the check | 202 | Nothing. The shift goes on for the ride |
| A shift that is over | 202 | Nothing |
| A shift the cab never had | 404, "Cab 12 has no such shift" | Nothing |

- **The cab learns about rides before there are any.** Its ride comes from `OfferAccepted`, and goes with `CustomerDroppedOff` or `CabReleased`. No slice records these yet, so the specs put them on the cab's stream themselves.
- **The office's board needs no change.** It takes a cab off when the end is recorded, since pass 4.
- **What is worth Erik's look.**
  - **What a driver meets.** An answer of 202 says that the message is saved, not that the cab has acted on it. So a driver who ends a shift right after a drop-off, or right after its start, can be refused, and so can one who starts again right after an end. The table below has the waits. The sender sends it again. `docs/state.md` holds this for the first terminal or simulator.
  - **An end can be answered 202 and not count.** That is the fourth row above, as ruled. With the yes and the end sent at the same instant, it was 27 of 72. The driver believes the shift is over, and has a ride. The office's board still shows the cab.
  - **Two specs more than were modelled.** Each came from a fault that the 11 would not catch. If the cab kept its ride after a release, it could never end its shift again. If an end's time were checked, as a start's is, a wrong clock would keep the shift open. The second was ruled on 2026-12-23, and no spec said it.
  - **A yes after the end** is a gap in the model of the ride, not in this slice. A shift can end while an offer is open, and no spec of Accept an offer has a cab whose shift is over. It is an open item in `docs/state.md` for that slice's handoff.
  - **A wrong clock's time is recorded as it is.** An end sent by a clock that is 3 hours ahead is recorded 3 hours ahead. Nothing in v1 counts a driver's hours. What does so later can't trust that time.

| Tried once Fleet had answered 202 | One copy of Fleet, longest | Two copies, longest | Refused meanwhile with |
|---|---|---|---|
| An end right after its start | 0.23 s | 5.04 s | "Cab 12 has no such shift" |
| An end right after a drop-off | 0.12 s | 4.91 s | "Cab 12 has a ride" |
| The cab's next start right after an end | 0.15 s | 5.08 s | "Cab 12 is already on shift" |
| The driver's start in another cab right after an end | 0.08 s | 5.06 s | "Driver 4 is on shift in cab 12" |
| The office's board after an end | 0.09 s | 5.07 s | The cab is still on it |

- **Where the 5 seconds come from.** Each cab lives in one copy of Fleet, and the other copy's messages to it wait until it looks into its queue, every 5 seconds. So with two copies about half the cabs meet the wait, and the others are as quick as with one. After one of two copies was killed, a next start was refused for up to 60 seconds. Pass 2's handoff has two settings that cut the 5 seconds to about half a second. `docs/state.md` has them under the nodes' timings, for the first run with two nodes.
- **Drop-offs and yeses were tried with a stand-in.** Their slices are not built, so the trial had two plain handlers on the cab and two endpoints of its own. They are not in this pass.
- Not in the specs, and found by putting faults into the code: that an end for an earlier shift is no refusal while the cab has a ride in its next shift. A fault there would refuse a late repeat until that ride is over, and lose nothing.
- **What the cab remembers grows.** Each ended shift adds 40 bytes to the cab's snapshot, which is saved with each of its events. At two shifts a day that is about 29 KB in a year. One cab ran 300 shifts in a row in a trial and did not get slower.
- **The canvas and the board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 194.
- **One line of an earlier record is put right.** `docs/event-model/README.md` said that a start showed on the office's board within 3.75 seconds. That was one trial's longest. Later ones gave 5.02, and the bound is the 5 seconds above. This handoff's pull request corrects it.
- Not in this pass: any slice of the ride, See the terminal, Dispatch and gRPC, a terminal's retries, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 10 times, two runs side by side. Every run gave 75 passed, 134 skipped and none failed, in 15.6 to 18.6 seconds.
  - Twenty-one faults were put into the code one at a time, such as a drop-off that leaves the cab its ride, or an end that is never sent to the cab. The specs and the tests caught 20. The one they did not is named above.
  - The waits were tried with 24 cabs in each run: one run on one copy of Fleet, two runs on two copies, and one in which a copy was killed. Every one of the 216 shifts in the first three was ended once, although a third of them got eight ends at the same instant. The office's board never differed from the cabs, in 803 checks. No message was set aside as failed.
  - Wolverine's own description of the Event Model has the slice as it is modelled, from the endpoint to the event.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- No new finding on a JasperFx product.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 22:22 | `handoff-lint` | This handoff, as a draft, and the 5 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no change to the office's board, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors or HTTP endpoints, Marten's event streams, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/EndShift.cs`

````csharp
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of EndShift.
/// </summary>
public record EndShift(Guid CabId, Guid ShiftId, DateTimeOffset SentAt);

/// <summary>
/// emitted by EndShift.
/// consumed by CabOnShift.
/// </summary>
public record ShiftEnded(Guid CabId, Guid ShiftId, DateTimeOffset EndedAt);

/// <summary>
/// Checks an end against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides. The sent time is not checked, so that a wrong clock can't keep a shift open.
/// </summary>
public static class EndShiftEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid shiftId, EndShift command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.ShiftId != shiftId) return Refused(400, "The address and the command name two shifts");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");
        if (!cab.Had(shiftId)) return Refused(404, $"Cab {cab.CabNumber} has no such shift");

        // An end that comes again is no refusal, even when the cab has a ride in its next shift. The cab ignores it
        return cab.ShiftId == shiftId && cab.RideId is not null
            ? Refused(409, $"Cab {cab.CabNumber} has a ride")
            : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/shifts/{shiftId}/end")]
    public static (Accepted, EndShift) Post(EndShift command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix B — `tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// End a shift. The driver brings the cab back.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("EndShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(EndShift), Chapter = "Cab shift")]
public class EndShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task ends_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task lets_the_office_end_a_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        // The office takes the shift's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new EndShift(Cab12, board!.Single().ShiftId, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_a_shift_whose_last_position_has_a_later_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 18, 3)));
        GivenTheTimeIs(Jan(4, 18, 3));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task takes_an_end_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 15, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task refuses_a_shift_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift2, Jan(4, 18, 0)));

        ThenRefusedWith("Cab 12 has no such shift");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenHandled<EndShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_the_next_shift_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
        GivenTheTimeIs(Jan(5, 6, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenHandled<EndShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab99, Shift1, Jan(4, 18, 0)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_an_end_while_the_cab_has_a_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 30), Jan(4, 17, 59)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 17, 59, 10)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenRefusedWith("Cab 12 has a ride");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task ends_the_shift_once_the_ride_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_the_shift_after_the_cab_lost_its_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_the_shift_while_an_offer_is_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ignores_an_end_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 30), Jan(4, 17, 59)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 17, 59, 10)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenReceived(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenHandled<EndShift>();
        ThenNothingCaused();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-5-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 5 — report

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
