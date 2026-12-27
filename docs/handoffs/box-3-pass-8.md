# Box 3 · pass 8 — Drop the customer off, and Record the drop-off

*Drafted 2026-12-27 in a cloud thread, after pass 7's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-8-drop-the-customer-off`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build two slices of the ride, Drop the customer off in Fleet and Record the drop-off in Dispatch, so that their 15 specs pass. After this pass a driver says when the customer is out of the cab, the cab is free for its next ride, and the customer reads "Dropped off". The end-to-end test of the whole company then runs a shift and a ride from start to end, which is box 3's goal. Pick the customer up and See a ride get one more spec each.

The other 17 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-8-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place four files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. All four files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-8.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs` | The driver's word that the customer is out of the cab: its address, its checks, and the call that brings it to Dispatch |
| B | `src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs` | What Dispatch does with that call |
| C | `tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs` | The 9 specs of Drop the customer off, as steps |
| D | `tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs` | The 6 specs of Record the drop-off, as steps |

**Then patch 20 files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-8.md | git apply
```

| File | Change |
|---|---|
| `dispatch.proto` | A fourth call from Fleet, `TakeDropOff`, and its message |
| `CabRideModel.cs` of Dispatch | The new spec of See a ride, as the import wrote it, and the note of one spec |
| `RecordPickUp.cs`, `ConfirmRide.cs`, `ReceiveOffer.cs` and `ReleaseCab.cs` | The time in each call is checked by the one new method |
| `Ride.cs` | The ride remembers that it is over, and takes the drop-off |
| `CabRideModel.cs` of Fleet | The four new specs, as the import wrote them, with the stream of `CabCommissioned` and two missing outcomes put back, and the notes of two specs |
| `Cab.cs` | The cab takes the drop-off, or says why it can't, and remembers its last ride |
| `Calls.cs` | `CheckTime`, which refuses a time that is missing or can't be read |
| `EveryCall.cs`, in both services | A time that can't be read is refused in each call that has one. New test for the drop-off |
| `RideStatusSpecs.cs` and `PickUpCustomerSpecs.cs` | The new spec of each, as steps |
| `OfferingARide.cs` | New test: a drop-off completes the ride, over a real connection |
| `WholeCompany.cs` | `A_ride_gets_a_cab` goes on to the drop-off and the end of the shift, and is now `A_shift_and_a_ride_run_from_end_to_end` |
| `EveryEndpoint.cs` of Fleet | The new address joins the tests of every endpoint |
| `FakeDispatch.cs` and `FleetSpec.cs` | The stand-in for Dispatch takes the new call, and refuses any call without a deadline |
| `WithoutDispatch.cs` | A drop-off joins what is sent until Dispatch has answered |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/dispatch.proto b/src/CritterCabs.Contracts/Protos/dispatch.proto
index f264c95..82bd878 100644
--- a/src/CritterCabs.Contracts/Protos/dispatch.proto
+++ b/src/CritterCabs.Contracts/Protos/dispatch.proto
@@ -20,4 +20,8 @@ service DispatchCalls {
   // The customer is on board, so the ride has begun, also when a cancel crossed this. It is sent until it is answered too
   rpc TakePickUp (CabPickUp) returns (google.protobuf.Empty);
+
+  // The customer is out of the cab, so the ride is over, also when the pick-up has not come yet. It is sent until it is answered
+  // too
+  rpc TakeDropOff (CabDropOff) returns (google.protobuf.Empty);
 }
 
@@ -45,2 +49,10 @@ message CabPickUp {
   google.protobuf.Timestamp picked_up_at = 3;
 }
+
+message CabDropOff {
+  string ride_id = 1;
+  string cab_id = 2;
+
+  // When the customer got out, by the clock of the cab's terminal
+  google.protobuf.Timestamp dropped_off_at = 3;
+}
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 19c17f5..8ea6a2c 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -673,4 +673,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("RecordDropOff/completes the ride", new SpecificationBody
             {
+                Note = "The clock says 08:25:05",
                 GivenEvents =
                 [
@@ -990,4 +991,20 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("RideStatus/shows a completed ride whose cancel crossed the pick up", new SpecificationBody
+            {
+                Note = "The drop-off came before the pick-up, so the ride never began here. The reason goes too",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCompleted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["completedAt"] = "2027-01-04T08:25:00Z" }, Stream = "Ride" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Dropped off", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
+                ],
+            })
             .LinksToSpecification("RideStatus/shows that no cab was found", new SpecificationBody
             {
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs b/src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
index 213fd1c..c75d38f 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
@@ -26,5 +26,5 @@ public static class CabPickUpHandler
     {
         Calls.CheckIds(pickUp.RideId, pickUp.CabId);
-        if (pickUp.PickedUpAt is null) throw new ArgumentException("The time of the pick-up is missing");
+        Calls.CheckTime(pickUp.PickedUpAt, "The time of the pick-up");
     }
 
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
index eb95490..b20a683 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
@@ -47,4 +47,7 @@ public class Ride : EventSourcedSaga
     public bool Started { get; set; }
 
+    /// <summary>The customer is out again, so the ride is over</summary>
+    public bool Completed { get; set; }
+
     /// <summary>Why the ride was cancelled, if no cab had it yet</summary>
     public string? Cancelled { get; set; }
@@ -106,4 +109,8 @@ public class Ride : EventSourcedSaga
         CabId == command.CabId && !Started ? new RideStarted(Id, command.CabId, command.PickedUpAt) : null;
 
+    // It can come twice, and before the pick-up, since the two calls don't keep their order. It can cross a cancel too
+    public RideCompleted? Handle(RecordDropOff command) =>
+        CabId == command.CabId && !Completed ? new RideCompleted(Id, command.CabId, command.DroppedOffAt) : null;
+
     public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);
 
@@ -130,5 +137,5 @@ public class Ride : EventSourcedSaga
     public void Apply(RideStarted _) => Started = true;
 
-    public void Apply(RideCompleted _) => Started = true;
+    public void Apply(RideCompleted _) => (Started, Completed) = (true, true);
 
     // The reason is about the ride's own cab when there was one, such as "Cab can't come". Any other cab's yes is only too late
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index eff7384..d9ea256 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -1378,4 +1378,23 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("PickUpCustomer/does nothing when it comes again after the drop off", new SpecificationBody
+            {
+                Note = "The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("The customer gets in.");
 
@@ -1387,5 +1406,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("DropOffCustomer/drops the customer off", new SpecificationBody
             {
-                Note = "Dispatch is told",
+                Note = "The clock says 08:25:02. Dispatch is told",
                 GivenEvents =
                 [
@@ -1405,5 +1424,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("DropOffCustomer/lets the office record a drop off", new SpecificationBody
             {
-                Note = "The office takes the ride id from the board of cabs on shift",
+                Note = "The office takes the ride id from the board of cabs on shift. Dispatch is told",
                 GivenEvents =
                 [
@@ -1421,4 +1440,40 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DropOffCustomer/takes a drop off whose time is before the pick up", new SpecificationBody
+            {
+                Note = "The clock says 08:25:00. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T07:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T07:25:00Z" }) with { Stream = "Cab" },
+                ],
+            })
+            .LinksToSpecification("DropOffCustomer/takes a drop off whose time is too far ahead", new SpecificationBody
+            {
+                Note = "The clock says 08:25:00. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T15:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("CustomerDroppedOff", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T15:25:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("DropOffCustomer/refuses before the pick up", new SpecificationBody
             {
@@ -1458,4 +1513,27 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DropOffCustomer/leaves the next ride alone", new SpecificationBody
+            {
+                Note = "The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:26:30Z", ["offeredAt"] = "2027-01-04T08:26:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:26:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:26:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["pickedUpAt"] = "2027-01-04T08:30:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("DropOffCustomer/does nothing the second time", new SpecificationBody
             {
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs b/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
index 2d2bf54..9e402fb 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
@@ -28,5 +28,5 @@ public static class RideConfirmationHandler
         Calls.CheckIds(confirmation.CabId, confirmation.OfferId, confirmation.RideId);
         if (confirmation.Address.Length == 0) throw new ArgumentException("The ride's address is missing");
-        if (confirmation.SentAt is null) throw new ArgumentException("The sent time is missing");
+        Calls.CheckTime(confirmation.SentAt, "The sent time");
     }
 
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
index 9385136..9886027 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
@@ -28,5 +28,6 @@ public static class RideOfferHandler
         Calls.CheckIds(offer.CabId, offer.OfferId, offer.RideId);
         if (offer.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
-        if (offer.HoldsUntil is null || offer.SentAt is null) throw new ArgumentException("An offer needs both of its times");
+        Calls.CheckTime(offer.HoldsUntil, "The time until which the offer holds");
+        Calls.CheckTime(offer.SentAt, "The sent time");
     }
 
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs b/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
index d6a02fb..d92ce9d 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
@@ -28,5 +28,5 @@ public static class CabReleaseHandler
         Calls.CheckIds(release.CabId, release.OfferId, release.RideId);
         if (release.Reason.Length == 0) throw new ArgumentException("The reason is missing");
-        if (release.SentAt is null) throw new ArgumentException("The sent time is missing");
+        Calls.CheckTime(release.SentAt, "The sent time");
     }
 
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 07a249b..cb56c55 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -32,4 +32,7 @@ public class Cab : EventSourcedActor
     public bool OnBoard { get; set; }
 
+    /// <summary>The last ride that ended with a drop-off, to know its pick-up and its drop-off when they come again</summary>
+    public Guid? LastRideId { get; set; }
+
     /// <summary>The newest offer the cab has had. It stays after its answer, to know the offer when it comes again</summary>
     public Guid? OfferId { get; set; }
@@ -118,14 +121,31 @@ public class Cab : EventSourcedActor
     // The customer can cancel while the pick-up waits for the cab. So the cab looks again
     public (CustomerPickedUp?, OutgoingMessages) Handle(PickUpCustomer command) =>
-        WhyNot(command) is null && !OnBoard
+        RideId == command.RideId && WhyNot(command) is null && !OnBoard
             ? (new CustomerPickedUp(Id, command.RideId, command.SentAt), [new SendPickUp(command.RideId, Id, command.SentAt)])
             : (null, []);
 
-    /// <summary>Why the cab can't pick up the customer of that ride. One who is on board already is no refusal</summary>
+    /// <summary>
+    /// Why the cab can't pick up the customer of that ride. One who is on board already, or out again, is no refusal. So a driver
+    /// who never got the answer can send the pick-up again
+    /// </summary>
     public string? WhyNot(PickUpCustomer pickUp) =>
-        RideId != pickUp.RideId ? $"Cab {CabNumber} does not have this ride"
+        LastRideId == pickUp.RideId ? null
+        : RideId != pickUp.RideId ? $"Cab {CabNumber} does not have this ride"
         : !Confirmed ? "Dispatch has not confirmed this ride"
         : null;
 
+    // The driver and the office can both report it, or one of them twice. By then the cab can have its next customer on board
+    public (CustomerDroppedOff?, OutgoingMessages) Handle(DropOffCustomer command) =>
+        RideId == command.RideId && OnBoard
+            ? (new CustomerDroppedOff(Id, command.RideId, command.SentAt), [new SendDropOff(command.RideId, Id, command.SentAt)])
+            : (null, []);
+
+    /// <summary>Why the cab can't drop off the customer of that ride. One who is out already is no refusal</summary>
+    public string? WhyNot(DropOffCustomer dropOff) =>
+        LastRideId == dropOff.RideId ? null
+        : RideId != dropOff.RideId ? $"Cab {CabNumber} does not have this ride"
+        : !OnBoard ? "The customer is not on board"
+        : null;
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
         TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);
@@ -159,5 +179,9 @@ public class Cab : EventSourcedActor
     public void Apply(CabReleased _) => EndRide();
 
-    public void Apply(CustomerDroppedOff _) => EndRide();
+    public void Apply(CustomerDroppedOff e)
+    {
+        LastRideId = e.RideId;
+        EndRide();
+    }
 
     public void Apply(ShiftEnded e)
diff --git a/src/CritterCabs.ServiceDefaults/Calls.cs b/src/CritterCabs.ServiceDefaults/Calls.cs
index d8da146..7e7e398 100644
--- a/src/CritterCabs.ServiceDefaults/Calls.cs
+++ b/src/CritterCabs.ServiceDefaults/Calls.cs
@@ -1,2 +1,3 @@
+using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
 using Grpc.Net.ClientFactory;
@@ -57,3 +58,15 @@ public static class Calls
             if (!Guid.TryParse(id, out _)) throw new ArgumentException($"\"{id}\" is not an id");
     }
+
+    /// <summary>
+    /// Refuses a call with a time that is missing or can't be read. Without this, one that can't be read fails in the handler, and
+    /// its sender takes that for a failure that passes, and calls again for ever
+    /// </summary>
+    public static void CheckTime(Timestamp? time, string name)
+    {
+        if (time is null) throw new ArgumentException($"{name} is missing");
+
+        try { time.ToDateTimeOffset(); }
+        catch (InvalidOperationException) { throw new ArgumentException($"{name} can't be read"); }
+    }
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/EveryCall.cs b/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
index 7b23895..fe004ff 100644
--- a/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
@@ -29,10 +29,11 @@ public class EveryCall(DispatchHost dispatch)
 
     [Test]
-    [Arguments("", Id, true, "\"\" is not an id")]
-    [Arguments(Id, "12", true, "\"12\" is not an id")]
-    [Arguments(Id, Id, false, "The time of the pick-up is missing")]
-    public async Task A_pick_up_that_can_t_be_read_is_refused(string ride, string cab, bool timed, string reason)
+    [Arguments("", Id, "1970", "\"\" is not an id")]
+    [Arguments(Id, "12", "1970", "\"12\" is not an id")]
+    [Arguments(Id, Id, "", "The time of the pick-up is missing")]
+    [Arguments(Id, Id, "broken", "The time of the pick-up can't be read")]
+    public async Task A_pick_up_that_can_t_be_read_is_refused(string ride, string cab, string at, string reason)
     {
-        var pickUp = new CabPickUp { RideId = ride, CabId = cab, PickedUpAt = timed ? new Timestamp() : null };
+        var pickUp = new CabPickUp { RideId = ride, CabId = cab, PickedUpAt = Time(at) };
 
         var refusal = await Assert.That(async () => await dispatch.Calls().TakePickUpAsync(pickUp)).Throws<RpcException>();
@@ -41,3 +42,21 @@ public class EveryCall(DispatchHost dispatch)
         await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
     }
+
+    [Test]
+    [Arguments("", Id, "1970", "\"\" is not an id")]
+    [Arguments(Id, "12", "1970", "\"12\" is not an id")]
+    [Arguments(Id, Id, "", "The time of the drop-off is missing")]
+    [Arguments(Id, Id, "broken", "The time of the drop-off can't be read")]
+    public async Task A_drop_off_that_can_t_be_read_is_refused(string ride, string cab, string at, string reason)
+    {
+        var dropOff = new CabDropOff { RideId = ride, CabId = cab, DroppedOffAt = Time(at) };
+
+        var refusal = await Assert.That(async () => await dispatch.Calls().TakeDropOffAsync(dropOff)).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+    }
+
+    // A time that no clock gives. A call from another program can hold one
+    private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs b/tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
index cea4bdb..9690ae8 100644
--- a/tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
@@ -110,4 +110,20 @@ public class RideStatusSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    [Test]
+    public async Task shows_a_completed_ride_whose_cancel_crossed_the_pick_up()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
+            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
+            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
+            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
+        GivenTheTimeIs(Jan(4, 8, 25));
+
+        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");
+
+        ThenMatches(ride, new RideStatus(Ride1, "Dropped off", 12, "Harbour", "1 Quay Street", null));
+    }
+
     [Test]
     public async Task shows_that_no_cab_was_found()
diff --git a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
index d382dc7..9073f84 100644
--- a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
@@ -16,5 +16,5 @@ namespace CritterCabs.EndToEnd.Specs;
 /// <summary>
 /// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
-/// comes. So does the pick-up. What each side does with these is held by the specs of the slices. Here it is what crosses.
+/// comes. So do the pick-up and the drop-off. What each side does with these is held by the specs of the slices. Here it is what crosses.
 /// </summary>
 [ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
@@ -98,4 +98,27 @@ public class OfferingARide(BothServices services)
     [Test]
     public async Task A_pick_up_starts_the_ride()
+    {
+        var sentAt = await PickUpAsync();
+
+        var pickedUp = (await EventsAsync(Fleet, _cab)).Last();
+        await Assert.That(pickedUp.Data).IsEqualTo(new CustomerPickedUp(_cab, _ride, sentAt));
+        await Assert.That((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).IsEqualTo(pickedUp.CorrelationId);
+    }
+
+    [Test]
+    public async Task A_drop_off_completes_the_ride()
+    {
+        await PickUpAsync();
+        var sentAt = DateTimeOffset.UtcNow;
+        using var terminal = services.Terminal();
+
+        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/rides/{_ride}/drop-off", new DropOffCustomer(_cab, _ride, sentAt))).EnsureSuccessStatusCode();
+
+        await Assert.That(LastInDispatchAsync).Eventually(last => last.IsEqualTo(new RideCompleted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
+        await Assert.That((await EventsAsync(Fleet, _cab)).Last().Data).IsEqualTo(new CustomerDroppedOff(_cab, _ride, sentAt));
+    }
+
+    /// <summary>Goes on once Dispatch has it. Gives the time that the terminal sent</summary>
+    private async Task<DateTimeOffset> PickUpAsync()
     {
         await SayYesAsync();
@@ -103,13 +126,12 @@ public class OfferingARide(BothServices services)
         var sentAt = DateTimeOffset.UtcNow;
         using var terminal = services.Terminal();
-
         (await terminal.PostAsJsonAsync($"/cabs/{_cab}/rides/{_ride}/pick-up", new PickUpCustomer(_cab, _ride, sentAt))).EnsureSuccessStatusCode();
 
-        await Assert.That(async () => (await EventsAsync(Dispatch, _ride)).Last().Data).Eventually(last => last.IsEqualTo(new RideStarted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
-        var pickedUp = (await EventsAsync(Fleet, _cab)).Last();
-        await Assert.That(pickedUp.Data).IsEqualTo(new CustomerPickedUp(_cab, _ride, sentAt));
-        await Assert.That((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).IsEqualTo(pickedUp.CorrelationId);
+        await Assert.That(LastInDispatchAsync).Eventually(last => last.IsEqualTo(new RideStarted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
+        return sentAt;
     }
 
+    private async Task<object> LastInDispatchAsync() => (await EventsAsync(Dispatch, _ride)).Last().Data;
+
     private async Task SayYesAsync()
     {
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 125d1fd..b8a0985 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -43,11 +43,12 @@ public class WholeCompany(Company company)
 
     /// <summary>
-    /// The office puts a cab on shift, Dispatch finds it for a ride, and its driver says yes and picks the customer up. So each of
-    /// the two has the other's right address. The last of the tests here, since the others count on a company with no cab
+    /// A shift and a ride, from the start of the one to its end. The office puts a cab on shift, Dispatch finds it for a ride, and
+    /// its driver says yes, picks the customer up, drops them off and goes home. So each of the two has the other's right address.
+    /// The last of the tests here, since the others count on a company with no cab
     /// </summary>
     [Test]
     [DependsOn(nameof(Dispatch_takes_a_ride))]
     [DependsOn(nameof(Fleet_answers_over_both_its_ports))]
-    public async Task A_ride_gets_a_cab()
+    public async Task A_shift_and_a_ride_run_from_end_to_end()
     {
         using var fleet = company.App.CreateHttpClient("fleet", "http");
@@ -67,13 +68,15 @@ public class WholeCompany(Company company)
 
         await dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"));
+        Task<TerminalScreen?> Screen() => fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen");
+        async Task<string> StatusOf(Guid? asked) => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{asked}"))!.Status;
 
         // The driver has only what the cab's terminal shows. The offer can be for the ride of another test here
         TerminalScreen screen = null!;
-        await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!).Status)
+        await Assert.That(async () => (screen = (await Screen())!).Status)
             .Eventually(status => status.IsEqualTo("Offer"), TimeSpan.FromSeconds(10));
         var (offer, ride) = (screen.OfferId!.Value, screen.RideId);
         (await fleet.PostAsJsonAsync($"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
 
-        await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!).Status)
+        await Assert.That(async () => (screen = (await Screen())!).Status)
             .Eventually(status => status.IsEqualTo("On the way"), TimeSpan.FromSeconds(10));
         var customer = (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!;
@@ -83,6 +86,13 @@ public class WholeCompany(Company company)
         (await fleet.PostAsJsonAsync($"/cabs/{cab}/rides/{ride}/pick-up", new PickUpCustomer(cab, ride!.Value, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
 
-        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
-            .Eventually(status => status.IsEqualTo("On board"), TimeSpan.FromSeconds(10));
+        await Assert.That(() => StatusOf(ride)).Eventually(status => status.IsEqualTo("On board"), TimeSpan.FromSeconds(10));
+
+        (await fleet.PostAsJsonAsync($"/cabs/{cab}/rides/{ride}/drop-off", new DropOffCustomer(cab, ride.Value, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+
+        await Assert.That(() => StatusOf(ride)).Eventually(status => status.IsEqualTo("Dropped off"), TimeSpan.FromSeconds(10));
+
+        // The cab can have its next offer by now, for the other ride here. The end of the shift ends that too
+        (await fleet.PostAsJsonAsync($"/cabs/{cab}/shifts/{shift.ShiftId}/end", new EndShift(cab, shift.ShiftId, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+        await Assert.That(async () => (await Screen())!.Status).Eventually(status => status.IsEqualTo("Off shift"), TimeSpan.FromSeconds(10));
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryCall.cs b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
index d16f4ad..58ec318 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
@@ -30,13 +30,15 @@ public class EveryCall(FleetHost fleet)
 
     [Test]
-    [Arguments(Id, "", Id, "Harbour", true, "\"\" is not an id")]
-    [Arguments("f1", Id, Id, "Harbour", true, "\"f1\" is not an id")]
-    [Arguments(Id, Id, "a1", "Harbour", true, "\"a1\" is not an id")]
-    [Arguments(Id, Id, Id, "", true, "The ride's zone is missing")]
-    [Arguments(Id, Id, Id, "Harbour", false, "An offer needs both of its times")]
-    public async Task An_offer_that_can_t_be_read_is_refused(string offer, string cab, string ride, string zone, bool holds, string reason)
+    [Arguments(Id, "", Id, "Harbour", "1970", "1970", "\"\" is not an id")]
+    [Arguments("f1", Id, Id, "Harbour", "1970", "1970", "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Harbour", "1970", "1970", "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", "1970", "1970", "The ride's zone is missing")]
+    [Arguments(Id, Id, Id, "Harbour", "", "1970", "The time until which the offer holds is missing")]
+    [Arguments(Id, Id, Id, "Harbour", "broken", "1970", "The time until which the offer holds can't be read")]
+    [Arguments(Id, Id, Id, "Harbour", "1970", "", "The sent time is missing")]
+    [Arguments(Id, Id, Id, "Harbour", "1970", "broken", "The sent time can't be read")]
+    public async Task An_offer_that_can_t_be_read_is_refused(string offer, string cab, string ride, string zone, string holds, string sent, string reason)
     {
-        var now = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow);
-        var wanted = new RideOffer { OfferId = offer, CabId = cab, RideId = ride, Zone = zone, HoldsUntil = holds ? now : null, SentAt = now };
+        var wanted = new RideOffer { OfferId = offer, CabId = cab, RideId = ride, Zone = zone, HoldsUntil = Time(holds), SentAt = Time(sent) };
 
         var refusal = await Assert.That(async () => await fleet.Calls().OfferRideAsync(wanted)).Throws<RpcException>();
@@ -47,12 +49,13 @@ public class EveryCall(FleetHost fleet)
 
     [Test]
-    [Arguments("", Id, Id, "Pier 7", true, "\"\" is not an id")]
-    [Arguments(Id, "f1", Id, "Pier 7", true, "\"f1\" is not an id")]
-    [Arguments(Id, Id, "a1", "Pier 7", true, "\"a1\" is not an id")]
-    [Arguments(Id, Id, Id, "", true, "The ride's address is missing")]
-    [Arguments(Id, Id, Id, "Pier 7", false, "The sent time is missing")]
-    public async Task A_confirmation_that_can_t_be_read_is_refused(string cab, string offer, string ride, string address, bool sent, string reason)
+    [Arguments("", Id, Id, "Pier 7", "1970", "\"\" is not an id")]
+    [Arguments(Id, "f1", Id, "Pier 7", "1970", "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Pier 7", "1970", "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", "1970", "The ride's address is missing")]
+    [Arguments(Id, Id, Id, "Pier 7", "", "The sent time is missing")]
+    [Arguments(Id, Id, Id, "Pier 7", "broken", "The sent time can't be read")]
+    public async Task A_confirmation_that_can_t_be_read_is_refused(string cab, string offer, string ride, string address, string sent, string reason)
     {
-        var confirmation = new RideConfirmation { CabId = cab, OfferId = offer, RideId = ride, Address = address, SentAt = sent ? new Timestamp() : null };
+        var confirmation = new RideConfirmation { CabId = cab, OfferId = offer, RideId = ride, Address = address, SentAt = Time(sent) };
 
         var refusal = await Assert.That(async () => await fleet.Calls().ConfirmRideAsync(confirmation)).Throws<RpcException>();
@@ -63,12 +66,13 @@ public class EveryCall(FleetHost fleet)
 
     [Test]
-    [Arguments("", Id, Id, "Too late", true, "\"\" is not an id")]
-    [Arguments(Id, "f1", Id, "Too late", true, "\"f1\" is not an id")]
-    [Arguments(Id, Id, "a1", "Too late", true, "\"a1\" is not an id")]
-    [Arguments(Id, Id, Id, "", true, "The reason is missing")]
-    [Arguments(Id, Id, Id, "Too late", false, "The sent time is missing")]
-    public async Task A_release_that_can_t_be_read_is_refused(string cab, string offer, string ride, string why, bool sent, string reason)
+    [Arguments("", Id, Id, "Too late", "1970", "\"\" is not an id")]
+    [Arguments(Id, "f1", Id, "Too late", "1970", "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Too late", "1970", "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", "1970", "The reason is missing")]
+    [Arguments(Id, Id, Id, "Too late", "", "The sent time is missing")]
+    [Arguments(Id, Id, Id, "Too late", "broken", "The sent time can't be read")]
+    public async Task A_release_that_can_t_be_read_is_refused(string cab, string offer, string ride, string why, string sent, string reason)
     {
-        var release = new CabRelease { CabId = cab, OfferId = offer, RideId = ride, Reason = why, SentAt = sent ? new Timestamp() : null };
+        var release = new CabRelease { CabId = cab, OfferId = offer, RideId = ride, Reason = why, SentAt = Time(sent) };
 
         var refusal = await Assert.That(async () => await fleet.Calls().ReleaseCabAsync(release)).Throws<RpcException>();
@@ -77,3 +81,6 @@ public class EveryCall(FleetHost fleet)
         await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
     }
+
+    // A time that no clock gives. A call from another program can hold one
+    private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index f831727..d4201e2 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -47,4 +47,5 @@ public class EveryEndpoint(FleetHost fleet)
     [
         ("POST", $"/cabs/{cab}/rides/{address}/pick-up", new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10))),
+        ("POST", $"/cabs/{cab}/rides/{address}/drop-off", new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25))),
     ];
 
diff --git a/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs b/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
index e7eea9c..2d1e96a 100644
--- a/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
+++ b/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
@@ -14,4 +14,5 @@ public class FakeDispatch : DispatchCalls.DispatchCallsClient
     public List<CabNo> Nos { get; } = [];
     public List<CabPickUp> PickUps { get; } = [];
+    public List<CabDropOff> DropOffs { get; } = [];
 
     /// <summary>What the next call fails with. None, unless a test says so</summary>
@@ -23,15 +24,21 @@ public class FakeDispatch : DispatchCalls.DispatchCallsClient
         Nos.Clear();
         PickUps.Clear();
+        DropOffs.Clear();
         Fails = null;
     }
 
-    public override AsyncUnaryCall<Empty> TakeYesAsync(CabYes request, CallOptions options) => Take(request, Yeses);
+    public override AsyncUnaryCall<Empty> TakeYesAsync(CabYes request, CallOptions options) => Take(request, options, Yeses);
 
-    public override AsyncUnaryCall<Empty> TakeNoAsync(CabNo request, CallOptions options) => Take(request, Nos);
+    public override AsyncUnaryCall<Empty> TakeNoAsync(CabNo request, CallOptions options) => Take(request, options, Nos);
 
-    public override AsyncUnaryCall<Empty> TakePickUpAsync(CabPickUp request, CallOptions options) => Take(request, PickUps);
+    public override AsyncUnaryCall<Empty> TakePickUpAsync(CabPickUp request, CallOptions options) => Take(request, options, PickUps);
 
-    private AsyncUnaryCall<Empty> Take<T>(T request, List<T> heard)
+    public override AsyncUnaryCall<Empty> TakeDropOffAsync(CabDropOff request, CallOptions options) => Take(request, options, DropOffs);
+
+    private AsyncUnaryCall<Empty> Take<T>(T request, CallOptions options, List<T> heard)
     {
+        // Without one, a Dispatch that hangs would hold the message for a minute
+        if (options.Deadline is null) throw new InvalidOperationException("The call has no deadline");
+
         var answer = Task.FromResult(new Empty());
         if (Fails is { } failure) answer = Task.FromException<Empty>(failure);
diff --git a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
index 397d051..abc55d1 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
@@ -73,9 +73,17 @@ public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
     }
 
+    [StepText("Dispatch hears of the drop-off")]
+    protected void ThenDispatchHears(CabDropOff dropOff)
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch hears of the drop-off");
+        Check("drop-off", dropOff, Dispatch.DropOffs.Count == 1 ? Dispatch.DropOffs[0] : null);
+        Check("yeses, noes and pick-ups", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count);
+    }
+
     [StepText("Dispatch hears nothing")]
     protected void ThenDispatchHearsNothing()
     {
         using var step = ScenarioRecorder.Step("Then", "Dispatch hears nothing");
-        Check("yeses, noes and pick-ups", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count);
+        Check("yeses, noes, pick-ups and drop-offs", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count + Dispatch.DropOffs.Count);
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs b/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
index b9e7016..cf1516a 100644
--- a/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
@@ -221,3 +221,24 @@ public class PickUpCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenDispatchHearsNothing();
     }
+
+    [Test]
+    public async Task does_nothing_when_it_comes_again_after_the_drop_off()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
+            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
+            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
+            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
+            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
+        GivenTheTimeIs(Jan(4, 8, 25));
+
+        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));
+
+        ThenResponseIs(202);
+        ThenHandled<PickUpCustomer>();
+        ThenNothingCaused();
+        ThenDispatchHearsNothing();
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
index 5823368..44030a8 100644
--- a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
+++ b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
@@ -43,4 +43,5 @@ public class WithoutDispatch(FleetHost fleet) : FleetSpec(fleet)
     [Arguments(typeof(SendNo))]
     [Arguments(typeof(SendPickUp))]
+    [Arguments(typeof(SendDropOff))]
     public async Task What_a_cab_says_is_sent_until_Dispatch_has_answered(Type message)
     {
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line and the start of "What is sent until it arrives" are replaced. Two new points come in right after "How long a pick-up takes" |
| `docs/state.md` | The first line under "Box" and good state 7 are replaced, the ledger gains a row at its end, and three rows of the slices are replaced |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Fourteen of them are built, from the customer's request to the customer on board, with what the driver sees of it, and their 135 specs pass. The other 29 are pending: a driver's no, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board, and the customer reads that too. The ride stops there for now, since the drop-off comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Sixteen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 152 specs pass. The other 17 are pending: a driver's no and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Fourteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up and Release a cab in Fleet. The other 4 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Sixteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other 2 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **What is sent until it arrives.** A yes, a no, a pick-up, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **A drop-off, as built.** It takes the same way as a pick-up, with `CustomerDroppedOff` and `SendDropOff`. The cab is then free, and goes to the back of the line. It remembers the ride as its last one, so the drop-off or the pick-up of that ride sent again gets its 202 and records nothing. In Dispatch the ride is completed, also when its pick-up hasn't come yet, and the customer reads "Dropped off". A pick-up that comes after that changes nothing.
+- **How long a drop-off takes.** In a trial with 12 cabs and 24 rides a customer who looked once a second read "Dropped off" 0.7 seconds after the driver's 202, as the median, and 1.1 at most. With two copies of each service it took up to 4.5 seconds. Dispatch was killed, PostgreSQL was, and both services were, and each time all 24 rides were over in both services. The longest wait was 73 seconds, after both were killed.
+- **What is sent until it arrives.** A yes, a no, a pick-up, a drop-off, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
-Box 3: seven sessions, six spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, all spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-7. The drop-off, on both sides.
+7. The drop-off, on both sides. Met on DATE.
+| 3 | 7 | DATE | The last two slices of box 3, Drop the customer off and Record the drop-off, built with their 15 specs green, and one more each in Pick the customer up and See a ride. A ride runs from the request to the drop-off: good state 7 |
-| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 13 specs |
+| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 14 specs |
-| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 17 specs |
-| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Handed off, 15 specs, and one more each in Pick the customer up and See a ride |
+| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 18 specs |
+| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Green, 15 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 28 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-8-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.ServiceDefaults/Calls.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. `sha256sum` over the 24 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
bbefb735587ee1d461680933c79de65ba0d82cf78498dbcaa9a9adf72ab6b663  src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
abd957126531a9e34674da17f3dc83cde650233b66192f7c0ea7ab324c4c9936  src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
66cbb17282c3088b34c7b11f7e36be05de9ec0d9ee7030058ac1e22210aa6ef9  tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
b0b384b709bd7647b5e5a6540fb5cd4366f4bc9400c79f8f88f7f0b2c3eebf71  tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
0eb685440b7e31d538d96623b0de60da5a040cea3882c65e5960165c61b8e93d  src/CritterCabs.Contracts/Protos/dispatch.proto
7b7b5e27368c2dbde883552be8d3a56a5fa5539092fb5c70ee690d7f0aa3c87b  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
bdbd0ebad4a3b77fdb1767b45204d3baaf773ad42f474638eb13c61e0ac78ba6  src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
dcf4cea1cd02378fef7227a900ca1e01b02adacf5513ebb5a873e187eb5973ef  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
692e9d016e159da2da1e2c3bae983d1b38aaf35598c5813b0369de189a4455d9  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
f4e4684d7c5c44b5d5d1a9586385b26bc957cd2bdcd651f2473afabf79cc1406  src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
9732403889515327fe2c587e08251f8be726c9ff58d3288c8ec3df351b7ebdf3  src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
8f0a70fda325e3dc09ee232eb893f8297231e7d4ad5dc32dc692b6fddd53051d  src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
dfe475a1339e4d1a91eb1709bea0e513a260a106a27fccf8d5cd88aa791d162d  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
4a246fd27bc43330420cd7ec9a3499bc7a7c573a3dd0a3ffbd4366f14c427250  src/CritterCabs.ServiceDefaults/Calls.cs
91066923616e84a80ab0142d2c0871c32e17e5524c133438a17073cd692860f7  tests/CritterCabs.Dispatch.Specs/EveryCall.cs
3d7812b940000a50f4843044e22d895a92a44c105dfab42952e0d27d89e927f9  tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
c183e304455c61478366cc3c8fc29f832af66b4dd41e413408fb9656c8b0aefa  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
bff440724418f16e4119b19da842e1c8cbb4454e7c38679a3e0d98fb787f5c2e  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
7fd20525dba64347b981e8330e8ab6288f209f0aaa5de33ea4e8ac538cd74b09  tests/CritterCabs.Fleet.Specs/EveryCall.cs
b3877fa1b9c225bac8ee0476358b32046b7fa12224542f6b3e5697d9d737a93e  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
5dfd7022c456e508d9601bdceef194631e88fe78df8ba25f888f1d629eecd96b  tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
c1ad00b2891e72d6afc1118093e919bd04f8d99c44ddc6a2665bd8361d785f18  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
afdd729edc4098524f80b5ff8546861e859707e1351d8067d875db236cf6a532  tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
0b5869310bf1404bfe37a7a868190151b22b8ea31f9d871bc91202b9948736f6  tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 336`, `failed: 0`, `succeeded: 319` and `skipped: 17`. The 319 are the 61 specs of chapter 1, the 152 of the ride's sixteen slices, and 106 tests, of which 15 are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `DropOffCustomer` and `RecordDropOff`, from the first file.
6. All 213 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  commissions a cab OK
  completes a ride whose cancel crossed the pick up OK
  completes a ride whose pick up has not come yet OK
  completes the ride OK
  counts from a lapse when it then loses a ride OK
  counts waiting by fleet s own clock OK
  counts waiting from when the cab entered the zone OK
  does not start an ended shift again OK
  does nothing once a cab has the ride OK
  does nothing once the ride is assigned OK
  does nothing once the ride is cancelled OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing when it comes again after the drop off OK
  does nothing when it comes again after the yes OK
  does nothing while an offer is open OK
  drops the customer off OK
  ends a shift whose last position has a later time OK
  ends the shift OK
  ends the shift after the cab lost its ride OK
  ends the shift once the ride is over OK
  ends the shift while an offer is open OK
  finds a cab again after its drop off OK
  finds a cab at the second its offer s time is over OK
  finds a cab that was asked already when no other is free OK
  finds no cab OK
  finds no cab when the only free one said no OK
  finds the cab that has waited longest in the zone OK
  gives the cab the address OK
  gives up after 10 minutes OK
  goes on saying why in another zone OK
  goes on when a cancel crossed the pick up OK
  ignores a cab that does not have the ride OK
  ignores a cab that does not have the ride OK
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
  ignores a pick up that comes after the drop off OK
  ignores a pick up that got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a release once the customer is on board OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores a yes that comes after the lapse OK
  ignores a yes that got past the check OK
  ignores a yes to a cancelled ride OK
  ignores a yes to an earlier offer to the same cab OK
  ignores an end that got past the check OK
  ignores an offer at the second its time is over OK
  ignores an offer that got past the check OK
  ignores an offer whose time is over OK
  ignores an older position OK
  installs a cab s terminal OK
  keeps a cab s place after a no show in another zone OK
  keeps a cab s place after a no to a ride in another zone OK
  keeps a cab s place when it loses a ride OK
  keeps its place when it reports the same zone again OK
  leaves a second offer of the same ride alone OK
  leaves a second offer to the same cab alone OK
  leaves a second offer to the same cab alone OK
  leaves out a cab released after its shift OK
  leaves out a cab whose driver said no to this ride OK
  leaves out a cab whose shift ended OK
  leaves out a cab with a ride OK
  leaves out a cab with an open offer OK
  leaves the next cab s offer alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next shift alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
  lets the office record a drop off OK
  lets the office record a pick up OK
  lists each cab on shift OK
  looks again when no cab is free OK
  looks for a cab that was not asked yet first OK
  looks in the other zones when the zone is empty OK
  looks in the ride s own zone first OK
  moves on when fleet refuses the offer OK
  moves on when the driver declines OK
  offers it to the next cab after a lapse OK
  offers it to the next cab after a no OK
  offers it to the same cab again when no other is free OK
  offers the ride to the cab fleet finds OK
  onboards a driver OK
  picks the customer up OK
  puts a second offer of the same ride to the cab OK
  puts the offer to a free cab OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride the cab lost OK
  refuses a ride the cab never had OK
  refuses a ride the cab never had OK
  refuses a ride with no address OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a yes after the end of the shift OK
  refuses a yes at the second the time is over OK
  refuses a yes to an earlier offer of the same ride OK
  refuses a zone dispatch does not know OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses an end while the cab has a ride OK
  refuses an offer the cab does not have OK
  refuses an offer the driver declined OK
  refuses before dispatch has confirmed OK
  refuses before the pick up OK
  refuses once the time is over OK
  refuses the last ride once the cab has the next OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
  replaces a cab s terminal OK
  requests a ride OK
  says nothing of an offer OK
  says why a ride is gone OK
  says why an offer was taken back OK
  sends a cab that can t come to the back OK
  sends a cab to the back after a no or a lapse OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
  shows a cab as free once its shift has started OK
  shows a cab as waiting after a yes OK
  shows a cab that had no shift yet as off shift OK
  shows a cab that is off shift OK
  shows a cab with a ride OK
  shows a cancelled ride OK
  shows a completed ride OK
  shows a completed ride whose cancel crossed the pick up OK
  shows a customer on board OK
  shows a customer on board OK
  shows a ride that goes on after a cancel OK
  shows a ride under way OK
  shows an offer by its zone OK
  shows an offer no more after a no OK
  shows an offer no more at the second its time is over OK
  shows an offer no more once its time is over OK
  shows an offer no more once its time is over OK
  shows an open offer OK
  shows that dispatch is looking for a cab OK
  shows that no cab was found OK
  shows the address once the ride is confirmed OK
  shows the cab as free after the drop off OK
  shows the newest zone OK
  shows the next offer with nothing of the last ride OK
  shows the ride s zone wherever the cab is OK
  shows which cab is on its way OK
  starts a shift OK
  starts the next shift OK
  starts the ride OK
  stops looking when the ride is cancelled OK
  takes a drop off whose time is before the pick up OK
  takes a drop off whose time is too far ahead OK
  takes a pick up whose time is too far ahead OK
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  tells a late cab only that it is too late OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-8.md --base BASE --against HEAD` exits 0. A line for each of the 24 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the two slices with which a ride ends, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 7, the last. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided with this freeze: the entries under "Drop the customer off, and Record the drop-off" in `docs/rulings/box-3.md`. One of them Erik ruled on a card: the ride doesn't close as a saga for now.
- **How it works.** It takes the same way as a pick-up:

| Step | Where | What happens |
|---|---|---|
| 1 | Fleet, over HTTP | `POST /cabs/{cabId}/rides/{rideId}/drop-off` checks the saved cab, and answers 202 or a refusal |
| 2 | The cab | It checks again, records `CustomerDroppedOff`, and sends `SendDropOff` in the same save. It is free from then on, and remembers the ride as its last |
| 3 | Fleet, an ordinary handler | It calls Dispatch's `TakeDropOff`, every 5 seconds until Dispatch has answered |
| 4 | Dispatch, over gRPC | It checks the ids, the time and that it knows the ride, saves `RecordDropOff`, and answers |
| 5 | The ride | It records `RideCompleted`, if this cab has the ride and it isn't over. The customer reads "Dropped off" |

- **What a caller gets.**

| Case | Answer |
|---|---|
| The customer is on board of this cab | 202 |
| The same drop-off again, or its pick-up again, until the cab has dropped off its next customer | 202, and nothing is recorded or sent |
| The cab has the ride, and hasn't recorded the pick-up | 409, "The customer is not on board" |
| The cab doesn't have the ride | 409, "Cab 12 does not have this ride" |
| Fleet doesn't know the cab | 404, "There is no such cab" |
| The address and the command name two cabs, or two rides | 400 |

- **What is worth Erik's look.**
  - **The drop-off's time is the terminal's, and nothing checks it,** also when it is before the pick-up. A refusal would keep the cab from its next ride over a wrong clock. So a ride can end before it began. Nothing counts a ride's length yet, and it is in `docs/open-items.md`.
  - **The cab remembers one ride, its last.** The report on the pick-up showed that a driver whose answer got lost, and who sent the pick-up again after the drop-off, got a 409. Now that is a 202, and so is the drop-off sent again. Two rides later it is a 409 once more.
  - **A ride can be over without a time at which it began,** when the drop-off gets to Dispatch before the pick-up. That happened to 2 of 24 rides when Dispatch was away for 20 seconds. The customer read "On the way" and then "Dropped off". Fleet has both times.
  - **A time that can't be read is now refused for good, in all five calls that have one.** Until now its sender would have sent it again for ever. Fleet and Dispatch never make such a time.
  - **Five specs more than were modelled,** three of them in Drop the customer off. Two hold that its time is taken as it comes, and one that a late repeat doesn't end the cab's next ride.
- **Not chosen:**
  - **Closing the ride's saga with its drop-off.** Erik left it open on a card. It was tried and works, and `docs/open-items.md` says what it takes.
  - **The pick-up's time in the drop-off's call.** It would give Dispatch the time at which each ride began. Nothing there reads it, and a field can be added to the message later.
  - **A list of all the cab's rides,** to answer every repeat with 202. It would grow with each ride, and only help a repeat that comes two rides late.
- **Tried with both services as programs of their own,** each with its own database, 12 cabs and 24 rides, so that most cabs had more than one. A driver knew only the cab's screen, and a customer only what the ride's address gives. Both looked once a second. Three in ten pick-ups and drop-offs were sent twice at once, and four in ten again a while after the ride:

| What was done | Rides asked for, dropped off and over | From the 202 until the customer read "Dropped off", median and most |
|---|---|---|
| One copy of each service | 24, 24 and 24 | 0.74 and 1.08 seconds |
| Two copies of each | 24, 24 and 24 | 0.85 and 4.52 seconds |
| Dispatch killed after seven pick-ups, and started again after 20 seconds | 24, 24 and 24 | 0.48 and 24.3 seconds |
| Both killed after six drop-offs, and started again after 8 seconds | 24, 24 and 24 | 0.56 and 72.5 seconds |
| PostgreSQL killed after six pick-ups, and started again after 8 seconds | 24, 24 and 24 | 0.74 and 8.92 seconds |

- **In all of them** each ride was over once, with the time that the driver's terminal gave, in Fleet and in Dispatch. Every repeat got a 202 and recorded nothing. No cab was left with a ride, the screen never differed from the saved cab in 878 looks, and nothing went to the dead letters. In two more trials both were killed after six pick-ups. One ended the same way. In the other a cab was released after its driver's yes, and its ride was still looking for the next cab when the trial ended after 136 seconds. The other 23 rides were over by then.
- **What the specs and tests don't catch.** Thirty-six faults were put into the code one at a time, and the specs and tests catch 35. The other is harmless today: the cab itself no longer asks whether the customer is on board. The endpoint has asked by then, and nothing takes a customer off board but the drop-off. The 5-second deadline of the calls to Dispatch, which no test held until now, is one of the 35.
- **The canvas and both board files of the ride** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 230.
- Not in this pass: a driver's no, the cancel, the close of box 3, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run 11 times on these files, nine of them in three copies side by side: `total: 336`, `failed: 0`, `succeeded: 319` and `skipped: 17` each time, in 60 seconds alone and 100 at most side by side.
  - Both changed board files were imported again: nine slices with 103 specs, and nine with 66.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **No new gap in a JasperFx product** came up.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 07:36 | `handoff-lint` | This handoff, as a draft, and the 24 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors, its event-sourced sagas, its HTTP endpoints or its gRPC support, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DropOffCustomer.
/// </summary>
public record DropOffCustomer(Guid CabId, Guid RideId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DropOffCustomer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record CustomerDroppedOff(Guid CabId, Guid RideId, DateTimeOffset DroppedOffAt);

/// <summary>
/// Checks a drop-off against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The sent time is taken as it is, even one before the pick-up, or a wrong clock would keep the cab from its next
/// ride.
/// </summary>
public static class DropOffCustomerEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid rideId, DropOffCustomer command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/rides/{rideId}/drop-off")]
    public static (Accepted, DropOffCustomer) Post(DropOffCustomer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// Tells Dispatch that the ride is over. The cab hands it to an ordinary handler, as it does a pick-up.
/// </summary>
public record SendDropOff(Guid RideId, Guid CabId, DateTimeOffset DroppedOffAt);

public static class SendDropOffHandler
{
    // Nobody else tells Dispatch, and the customer would read "On board" for ever
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendDropOff dropOff, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakeDropOffAsync(new CabDropOff
        {
            RideId = dropOff.RideId.ToString(),
            CabId = dropOff.CabId.ToString(),
            DroppedOffAt = dropOff.DroppedOffAt.ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
````

## Appendix B — `src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RecordDropOff.
/// </summary>
public record RecordDropOff(Guid RideId, Guid CabId, DateTimeOffset DroppedOffAt);

/// <summary>
/// emitted by RecordDropOff.
/// consumed by RideStatus.
/// </summary>
public record RideCompleted(Guid RideId, Guid CabId, DateTimeOffset CompletedAt);

/// <summary>
/// Sends a cab's drop-off on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
/// ride.
/// </summary>
public static class CabDropOffHandler
{
    public static void Validate(CabDropOff dropOff)
    {
        Calls.CheckIds(dropOff.RideId, dropOff.CabId);
        Calls.CheckTime(dropOff.DroppedOffAt, "The time of the drop-off");
    }

    public static async Task<(Empty, RecordDropOff)> Handle(CabDropOff dropOff, IDocumentSession session, CancellationToken token)
    {
        var command = new RecordDropOff(Guid.Parse(dropOff.RideId), Guid.Parse(dropOff.CabId), dropOff.DroppedOffAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}
````

## Appendix C — `tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Drop the customer off. The customer gets out, and the cab is free again.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("DropOffCustomer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DropOffCustomer), Chapter = "Cab ride")]
public class DropOffCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task drops_the_customer_off()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25, 2));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 8, 25).ToTimestamp() });
    }

    [Test]
    public async Task lets_the_office_record_a_drop_off()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        // The terminal is dead, so the office takes the ride's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new DropOffCustomer(Cab12, board!.Single().RideId!.Value, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 8, 25).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_drop_off_whose_time_is_before_the_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 7, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 7, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 7, 25).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_drop_off_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 15, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 15, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 15, 25).ToTimestamp() });
    }

    [Test]
    public async Task refuses_before_the_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("The customer is not on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab99, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
    }

    [Test]
    public async Task leaves_the_next_ride_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 26, 30), Jan(4, 8, 26)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 26, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 26, 11)),
            new CustomerPickedUp(Cab12, Ride2, Jan(4, 8, 30)));
        GivenTheTimeIs(Jan(4, 8, 30));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenHandled<DropOffCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenHandled<DropOffCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
````

## Appendix D — `tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Record the drop-off. Dispatch hears that the ride is done.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RecordDropOff"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RecordDropOff), Chapter = "Cab ride")]
public class RecordDropOffSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task completes_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25, 5));

        await WhenReceived(DropOff(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
    }

    [Test]
    public async Task completes_a_ride_whose_pick_up_has_not_come_yet()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(DropOff(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
    }

    [Test]
    public async Task completes_a_ride_whose_cancel_crossed_the_pick_up()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(DropOff(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
    }

    [Test]
    public async Task ignores_a_cab_that_does_not_have_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(DropOff(Ride1));

        ThenHandled<RecordDropOff>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(DropOff(Ride1));

        ThenHandled<RecordDropOff>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakeDropOffAsync(DropOff(Ride99)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }

    // The request that a call of Fleet's brings. See ReceiveOfferSpecs in Fleet for why the act is not the call itself
    private static CabDropOff DropOff(Guid ride) => new() { RideId = $"{ride}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 8, 25).ToTimestamp() };
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-8-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 8 — report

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
