# Box 2 · pass 4 — the sixth slice, See the cabs on shift

*Drafted 2026-12-24 in a cloud thread, after pass 3's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-4-cabs-on-shift`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's slice See the cabs on shift, so that its 12 specs pass. The office asks Fleet for every cab at work now, and gets a list by zone: which cab, which driver, since when, and whether the cab is free. It is the first slice that only reads.

The other 145 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-4.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs` | The view, the projection that keeps it, and the endpoint that lists it |
| B | `tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs` | The 12 specs, as steps |

**Then patch three files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-4.md | git apply
```

| File | Change |
|---|---|
| `CabShiftModel.cs` | The view reads three more events, has two fields that can be empty, and gains five specs. As the import wrote it |
| `Program.cs` | Marten keeps the view, in the transaction that saves the cab's events |
| `Known.cs` | The ids of a ride and an offer, and seconds in a time |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index dfbc417..e7b7ce5 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -532,3 +532,6 @@ public class CabShiftModel : EventModelDefinition
             .On<ZoneEntered>()
+            .On<OfferReceived>()
+            .On<OfferDeclined>()
             .On<OfferAccepted>()
+            .On<RideConfirmed>()
             .On<CustomerPickedUp>()
@@ -581,2 +584,80 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("CabOnShift/leaves out a cab released after its shift", new SpecificationBody
+            {
+                Note = "The shift ended while an offer was open, and then the customer cancelled",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T18:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows an open offer", new SpecificationBody
+            {
+                Note = "The clock says 08:00:05. The cab has no ride yet, so there is no ride id",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Offer", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows an offer no more once its time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:31. An offer that nobody answers leaves no event",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows a cab as free again after a no", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows a cab as waiting after a yes", new SpecificationBody
+            {
+                Note = "Dispatch has not decided yet, and the cab's own terminal says the same",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Waiting", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                ],
+            })
             .LinksToSpecification("CabOnShift/shows a cab with a ride", new SpecificationBody
@@ -591,2 +672,3 @@ public class CabShiftModel : EventModelDefinition
                     new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
                 ],
@@ -898,3 +980,4 @@ public class CabShiftModel : EventModelDefinition
             .Field("Status").OfType<string>()
-            .Field("RideId").OfType<Guid>();
+            .Field("RideId").OfType<Guid>().Optional()
+            .Field("HoldsUntil").OfType<DateTimeOffset>().Optional();
     }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index e39310d..5b6df76 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -21,2 +21,5 @@ builder.Services.AddMarten(marten =>
 
+    // The office's board is saved together with the cab's events, so it never lags behind the cab
+    marten.Projections.Add<CabOnShiftProjection>(ProjectionLifecycle.Inline);
+
     // No two cabs share a number, and no two drivers do, even when both are saved at the same instant
diff --git a/tests/CritterCabs.Fleet.Specs/Known.cs b/tests/CritterCabs.Fleet.Specs/Known.cs
index 9256525..bb720c1 100644
--- a/tests/CritterCabs.Fleet.Specs/Known.cs
+++ b/tests/CritterCabs.Fleet.Specs/Known.cs
@@ -16,2 +16,4 @@ public static class Known
     public static readonly Guid Shift3 = Guid.Parse("01a2df3f-5740-7000-8000-000000000003");
+    public static readonly Guid Ride1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a1");
+    public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
     public static readonly Guid TerminalE12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e12");
@@ -21,3 +23,4 @@ public static class Known
 
-    public static DateTimeOffset Jan(int day, int hour, int minute) => new(2027, 1, day, hour, minute, 0, TimeSpan.Zero);
+    public static DateTimeOffset Jan(int day, int hour, int minute, int second = 0) =>
+        new(2027, 1, day, hour, minute, second, TimeSpan.Zero);
 }
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | Three points come in after "A position right after its start" |
| `docs/state.md` | The first line under "Box" and good state 4 are replaced, the ledger gains a row at its end, and See the cabs on shift goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 18 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Six slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal, Enter a zone and See the cabs on shift, and their 47 specs pass. The chapter's other 11 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position and lists the cabs on shift over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+- **The office's board, as built.** See the cabs on shift is the first view. A projection keeps one row for each cab on shift, in the same transaction as the cab's events, so the board is never behind the cab. It can be behind a call that was answered 202 until the cab has recorded it: with two copies of Fleet, a start showed up to 3.75 seconds after its answer.
+- **An offer that nobody answers leaves no event.** So no projection can take it off the board. The row says until when the offer holds, and the read compares that with Fleet's clock. A list that filters on Free in the database would get this wrong.
+- **An event for a cab that is off shift.** A cab can be released after its shift, when the shift ended while an offer was open. In the first design, Marten then made an empty row, cab 0 in no zone. So the projection says itself what an event does when there is no row.
-Box 2: seven sessions, three spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, four spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-4. See the cabs on shift, green.
+4. See the cabs on shift, green. Met on DATE: the office sees every cab at work, and which are free.
+| 2 | 4 | DATE | The sixth slice, See the cabs on shift, built with its 12 specs green |
-| 1, a cab's shift | See the cabs on shift | Handed off |
+| 1, a cab's shift | See the cabs on shift | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 9 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-4-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/Known.cs
```

2. `sha256sum` over the 5 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
aa63d2b1b1aa36bc59c86f0b40b9bcf451a563aa9c1b17f3c53ce3fb66cd7803  src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
7bb7ddda49253f9de341aef4f62265363fb0181478c75ae63c71b8ebbde0e045  tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
35804ab335b3285347b61f8bad3acd1e782d4c268648675c7b18c8bc4c38b321  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
81093ba6575c2d6d774c1b57c0dda6f1dc771dffebda711a95e3462530cf75bd  src/CritterCabs.Fleet/Program.cs
41e7fc64e034f59f106d7761a38a7610f1b42b379f6d804f10fdc5144ad47830  tests/CritterCabs.Fleet.Specs/Known.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 204`, `failed: 0`, `succeeded: 59` and `skipped: 145`. The 59 are the 47 specs of the six slices, the audits of Fleet and Dispatch, `CabNumbers`, and the three tests of `EveryEndpoint`, which run five times, three times and once. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all 12 specs under `CabOnShift`, from the first file.
6. All 47 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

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
  leaves out a cab released after its shift OK
  leaves out a cab whose shift ended OK
  lists each cab on shift OK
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
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-4.md --base BASE --against HEAD` exits 0. A line for each of the 5 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the sixth slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 2's good state 4.
- Decided before this pass, on a card: the office's board uses the same words as the cab's terminal. The other entries under "The sixth slice, See the cabs on shift" in `docs/rulings/box-2.md` are ruled by this freeze. "Modelling the ride" there says why the board needs a status and a ride id.
- **How it works.** A projection keeps one row for each cab on shift, from the cab's own events, in the transaction that saves them. `GET /cabs/on-shift` answers with the rows, by zone and then by cab number. No message is sent, and the cab itself is not asked.

| The board says | After | Ride id | Holds until |
|---|---|---|---|
| Free | The start, a driver's no, an offer whose time is over, a drop-off or a release | Empty | Empty |
| Offer | An offer | Empty | The offer's time |
| Waiting | The driver's yes | The ride's | Empty |
| On the way | Dispatch's confirmation | The ride's | Empty |
| On board | The pick-up | The ride's | Empty |

- **Most of these events are not recorded by any slice yet.** The specs put them on the cab's stream themselves. So the board is ready for rides before the first one can be asked for.
- **What is worth Erik's look.**
  - **One spec more than the card said.** The card named four. The fifth, "Leaves out a cab released after its shift", came from the trial, as the next point tells.
  - **The ghost cab.** The first design let Marten's conventions build the row. A shift can end while an offer is open, and the release for that offer then comes after the end. Marten had no row to change, so it made an empty one: cab 0, in no zone, with no driver. When the next start came in the same save, the cab stayed cab 0. Marten's docs describe this, so it is a surprise and not a bug. Four of 13 trials failed on it, while every spec as modelled passed. Now the projection says itself what an event does when there is no row, and all 13 pass.
  - **An offer that nobody answers leaves no event.** So nothing can take it off the board. The row says until when the offer holds, and the read compares that with Fleet's clock.
  - **The board can still be behind an answer.** A start is answered 202 before the cab records it. With two copies of Fleet, it was on the board 3.21 seconds later in the middle case, and 3.75 at the most. A second run gave 0.98 and 2.32. The board was never behind the cab's own saved state, in 116 checks.
  - **The board does not show a cab's terminal.** The office can check an install by sending it again. When two cabs had been sent one terminal at the same instant, the one that lost was then refused with "This terminal is installed in cab N", in 16 of 16 rounds. A terminal is mostly installed while a cab is off shift, when it is not on this board anyway.
  - **A bare array matches in any order.** Bobcat's `ThenMatches` found nothing wrong when the board was sorted by number instead of zone. Bobcat's docs say that a bare collection means these items, in any order. The specs now use `Expect.Exactly`, which checks the order.
- Not in the specs, and found by putting faults into the code: that two cabs in one zone go by number, and what the board says at the very second an offer ends. `docs/state.md` has the second as an open item, for the slices that judge an offer.
- **The whole list comes back,** with no pages and no filter. Forty cabs took 1.4 milliseconds to read in the middle case. The company has one city's cabs, so pages can wait until a list is too long to read.
- **The canvas and the board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 192.
- **A database from before this pass** has cabs on shift with no row. Their messages still work, and `dotnet run -- projections rebuild` in Fleet's folder made the 40 rows that were missing in a trial. Nothing is deployed, so this pass does not need it.
- Not in this pass: End a shift, any slice of the ride, See the terminal, Dispatch and gRPC, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 10 times, two runs side by side. Every run gave 59 passed, 145 skipped and none failed, in 12.1 to 13.8 seconds.
  - Twenty-two faults were put into the code one at a time, such as a yes that lapses, or an ended shift that stays on the board. The specs caught 20. The two they did not are named above.
  - Two copies of Fleet ran on one database, with 40 cabs. Both gave the same board, in the right order, with each cab in its newest zone. No message was set aside as failed.
  - Wolverine's own description of the Event Model agreed with the C# on this view. Before the three events were added to the model it did not, so it compares the events a view reads with the code.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- No new finding on a JasperFx product. The ghost cab and the bare array both work as their docs say.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 19:40 | `handoff-lint` | This handoff, as a draft, and the 5 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no change to the cab, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Marten's projections or queries, Wolverine's HTTP endpoints, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs`

````csharp
using CritterCabs.Fleet.CabRide;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the read model of CabOnShift.
/// </summary>
/// <remarks>
/// One cab at work now. Only a cab that said yes has a ride, and only an open offer has a time it holds until. An offer that
/// nobody answers leaves no event, so whoever reads this asks for the cab as it stands now, with <see cref="At" />.
/// </remarks>
public record CabOnShift(
    [property: Identity] Guid CabId, int CabNumber, Guid ShiftId, int DriverNumber, string Zone, DateTimeOffset Since,
    string Status, Guid? RideId, DateTimeOffset? HoldsUntil)
{
    public CabOnShift Free() => this with { Status = "Free", RideId = null, HoldsUntil = null };

    /// <summary>A cab is free again once its offer's time is over</summary>
    public CabOnShift At(DateTimeOffset now) => HoldsUntil <= now ? Free() : this;
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. No row is left once it returns null.
/// </summary>
public class CabOnShiftProjection : SingleStreamProjection<CabOnShift, Guid>
{
    public override CabOnShift? Evolve(CabOnShift? cab, Guid id, IEvent e) => e.Data switch
    {
        ShiftStarted x => new CabOnShift(x.CabId, x.CabNumber, x.ShiftId, x.DriverNumber, x.Zone, x.StartedAt, "Free", null, null),
        ShiftEnded => null,

        // A cab can be released after its shift, when the shift ended while an offer was open
        _ when cab is null => null,

        ZoneEntered x => cab with { Zone = x.Zone },
        OfferReceived x => cab with { Status = "Offer", HoldsUntil = x.HoldsUntil },
        OfferAccepted x => cab with { Status = "Waiting", RideId = x.RideId, HoldsUntil = null },
        RideConfirmed => cab with { Status = "On the way" },
        CustomerPickedUp => cab with { Status = "On board" },
        OfferDeclined or CabReleased or CustomerDroppedOff => cab.Free(),
        _ => cab
    };
}

/// <summary>
/// The office's board: every cab at work now, by zone.
/// </summary>
public static class CabsOnShiftEndpoint
{
    [WolverineGet("/cabs/on-shift")]
    public static async Task<IEnumerable<CabOnShift>> Get(IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var cabs = await session.Query<CabOnShift>().OrderBy(cab => cab.Zone).ThenBy(cab => cab.CabNumber).ToListAsync(token);
        var now = time.GetUtcNow();

        return cabs.Select(cab => cab.At(now));
    }
}
````

---

## Appendix B — `tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the cabs on shift. The office sees every cab at work now, and which of them are free.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CabOnShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CabOnShift), Chapter = "Cab shift")]
public class CabOnShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task lists_each_cab_on_shift()
    {
        await GivenDriver4();
        await GivenEvents<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenEvents<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Station", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board,
            new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null),
            new CabOnShift(Cab7, 7, Shift3, 9, "Station", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_the_newest_zone()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
        GivenTheTimeIs(Jan(4, 6, 20));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Old Town", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task leaves_out_a_cab_whose_shift_ended()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board);
    }

    [Test]
    public async Task leaves_out_a_cab_released_after_its_shift()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 18, 0, 10)));
        GivenTheTimeIs(Jan(4, 18, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board);
    }

    [Test]
    public async Task shows_an_open_offer()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Offer", null, Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_an_offer_no_more_once_its_time_is_over()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_after_a_no()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_waiting_after_a_yes()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Waiting", Ride1, null));
    }

    [Test]
    public async Task shows_a_cab_with_a_ride()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "On the way", Ride1, null));
    }

    [Test]
    public async Task shows_a_customer_on_board()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "On board", Ride1, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_after_the_drop_off()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_when_it_lost_its_ride()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    private Task GivenDriver4() => GivenEvents<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));

    // A bare array would match its cabs in any order
    private void ThenTheBoardShows(CabOnShift[]? board, params CabOnShift[] cabs) => ThenMatches(board, Expect.Exactly(cabs));
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-4-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 4 — report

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
