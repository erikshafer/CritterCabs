# Box 3 · pass 7 — Pick the customer up, and Record the pick-up

*Drafted 2026-12-26 in a cloud thread, after pass 6's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-7-pick-the-customer-up`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build two slices of the ride, Pick the customer up in Fleet and Record the pick-up in Dispatch, so that their 17 specs pass. After this pass a driver says when the customer is on board, the cab records it, and the customer reads "On board". The end-to-end test of the whole company then goes on to that point. See the terminal gets three more specs, for rules that its code keeps already.

The other 29 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-7-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place four files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. All four files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-7.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs` | The driver's word that the customer is on board: its address, its checks, and the call that brings it to Dispatch |
| B | `src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs` | What Dispatch does with that call |
| C | `tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs` | The 11 specs of Pick the customer up, as steps |
| D | `tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs` | The 6 specs of Record the pick-up, as steps |

**Then patch 13 files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-7.md | git apply
```

| File | Change |
|---|---|
| `dispatch.proto` | A third call from Fleet, `TakePickUp`, and its message |
| `CabRideModel.cs` of Dispatch | The clock's time in the note of one spec |
| `Ride.cs` | The ride remembers its cab and that it has begun, and takes the pick-up |
| `CabRideModel.cs` of Fleet | The seven new specs, as the import wrote them, with the stream of `CabCommissioned` and one missing outcome put back, and the note of one spec |
| `Cab.cs` | The cab takes the pick-up, or says why it can't |
| `EveryCall.cs` | New test: a pick-up that can't be read is refused |
| `OfferingARide.cs` | New test: a pick-up starts the ride, over a real connection |
| `WholeCompany.cs` | `A_ride_gets_a_cab` goes on to the pick-up, and to what the customer then reads |
| `EveryEndpoint.cs` of Fleet | The new address joins the tests of every endpoint, with a new one: the address and the command name two rides |
| `FakeDispatch.cs` and `FleetSpec.cs` | The stand-in for Dispatch takes the new call |
| `TerminalScreenSpecs.cs` | The three new specs of the screen, as steps |
| `WithoutDispatch.cs` | A pick-up joins what is sent until Dispatch has answered |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/dispatch.proto b/src/CritterCabs.Contracts/Protos/dispatch.proto
index db0b01d..f264c95 100644
--- a/src/CritterCabs.Contracts/Protos/dispatch.proto
+++ b/src/CritterCabs.Contracts/Protos/dispatch.proto
@@ -4,4 +4,5 @@ package crittercabs;
 
 import "google/protobuf/empty.proto";
+import "google/protobuf/timestamp.proto";
 
 option csharp_namespace = "CritterCabs.Contracts";
@@ -16,4 +17,7 @@ service DispatchCalls {
   // cab at once. It is sent until it is answered too
   rpc TakeNo (CabNo) returns (google.protobuf.Empty);
+
+  // The customer is on board, so the ride has begun, also when a cancel crossed this. It is sent until it is answered too
+  rpc TakePickUp (CabPickUp) returns (google.protobuf.Empty);
 }
 
@@ -32,2 +36,11 @@ message CabNo {
   string cab_id = 3;
 }
+
+message CabPickUp {
+  // A ride is given to a cab once, so this needs no offer
+  string ride_id = 1;
+  string cab_id = 2;
+
+  // When the customer got in, by the clock of the cab's terminal
+  google.protobuf.Timestamp picked_up_at = 3;
+}
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 437ba8b..19c17f5 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -577,4 +577,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("RecordPickUp/starts the ride", new SpecificationBody
             {
+                Note = "The clock says 08:10:05",
                 GivenEvents =
                 [
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
index 536484e..eb95490 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
@@ -41,4 +41,10 @@ public class Ride : EventSourcedSaga
     public Guid? AssignedOffer { get; set; }
 
+    /// <summary>The cab that has the ride. A cancel leaves it here, since the customer can have got in just before</summary>
+    public Guid? CabId { get; set; }
+
+    /// <summary>The customer has got in, and perhaps out again</summary>
+    public bool Started { get; set; }
+
     /// <summary>Why the ride was cancelled, if no cab had it yet</summary>
     public string? Cancelled { get; set; }
@@ -96,4 +102,8 @@ public class Ride : EventSourcedSaga
             : (null, []);
 
+    // It can come twice, and after the drop-off. It can cross a cancel too, and then the ride goes on, with the customer on board
+    public RideStarted? Handle(RecordPickUp command) =>
+        CabId == command.CabId && !Started ? new RideStarted(Id, command.CabId, command.PickedUpAt) : null;
+
     public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);
 
@@ -112,10 +122,14 @@ public class Ride : EventSourcedSaga
     }
 
-    public void Apply(RideAssigned _)
+    public void Apply(RideAssigned e)
     {
-        AssignedOffer = Offer?.OfferId;
+        (AssignedOffer, CabId) = (Offer?.OfferId, e.CabId);
         StopLooking();
     }
 
+    public void Apply(RideStarted _) => Started = true;
+
+    public void Apply(RideCompleted _) => Started = true;
+
     // The reason is about the ride's own cab when there was one, such as "Cab can't come". Any other cab's yes is only too late
     public void Apply(RideCancelled e)
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 4efb55b..eff7384 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -595,4 +595,17 @@ public class CabRideModel : EventModelDefinition
             .On<CustomerDroppedOff>()
             .On<ShiftEnded>()
+            .LinksToSpecification("TerminalScreen/shows a cab as free once its shift has started", new SpecificationBody
+            {
+                Note = "The clock says 06:00:00",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
+                ],
+            })
             .LinksToSpecification("TerminalScreen/shows an offer by its zone", new SpecificationBody
             {
@@ -713,4 +726,37 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("TerminalScreen/says why an offer was taken back", new SpecificationBody
+            {
+                Note = "The clock says 08:00:10. The driver had not answered yet",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:00:09Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free", ["notice"] = "Customer cancelled" }),
+                ],
+            })
+            .LinksToSpecification("TerminalScreen/goes on saying why in another zone", new SpecificationBody
+            {
+                Note = "The clock says 08:06:00",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["enteredAt"] = "2027-01-04T08:06:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free", ["notice"] = "Customer cancelled" }),
+                ],
+            })
             .LinksToSpecification("TerminalScreen/shows the next offer with nothing of the last ride", new SpecificationBody
             {
@@ -1153,5 +1199,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("PickUpCustomer/picks the customer up", new SpecificationBody
             {
-                Note = "Dispatch is told",
+                Note = "The clock says 08:10:02. Dispatch is told",
                 GivenEvents =
                 [
@@ -1168,4 +1214,38 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("PickUpCustomer/lets the office record a pick up", new SpecificationBody
+            {
+                Note = "The office takes the ride id from the board of cabs on shift. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("CustomerPickedUp", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }) with { Stream = "Cab" },
+                ],
+            })
+            .LinksToSpecification("PickUpCustomer/takes a pick up whose time is too far ahead", new SpecificationBody
+            {
+                Note = "The clock says 08:10:00. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T15:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("CustomerPickedUp", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T15:10:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("PickUpCustomer/refuses before dispatch has confirmed", new SpecificationBody
             {
@@ -1200,4 +1280,24 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("PickUpCustomer/refuses the last ride once the cab has the next", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:05:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:05:11Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("Cab 12 does not have this ride"),
+                ],
+            })
             .LinksToSpecification("PickUpCustomer/refuses a ride the cab never had", new SpecificationBody
             {
@@ -1239,4 +1339,25 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("PickUpCustomer/leaves the next ride alone", new SpecificationBody
+            {
+                Note = "The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T08:05:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["address"] = "2 Station Road", ["confirmedAt"] = "2027-01-04T08:05:11Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("PickUpCustomer/does nothing the second time", new SpecificationBody
             {
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 0f03f59..07a249b 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -116,4 +116,16 @@ public class Cab : EventSourcedActor
             : null;
 
+    // The customer can cancel while the pick-up waits for the cab. So the cab looks again
+    public (CustomerPickedUp?, OutgoingMessages) Handle(PickUpCustomer command) =>
+        WhyNot(command) is null && !OnBoard
+            ? (new CustomerPickedUp(Id, command.RideId, command.SentAt), [new SendPickUp(command.RideId, Id, command.SentAt)])
+            : (null, []);
+
+    /// <summary>Why the cab can't pick up the customer of that ride. One who is on board already is no refusal</summary>
+    public string? WhyNot(PickUpCustomer pickUp) =>
+        RideId != pickUp.RideId ? $"Cab {CabNumber} does not have this ride"
+        : !Confirmed ? "Dispatch has not confirmed this ride"
+        : null;
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
         TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);
diff --git a/tests/CritterCabs.Dispatch.Specs/EveryCall.cs b/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
index 40fa1a5..7b23895 100644
--- a/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Dispatch.Specs/EveryCall.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
 
@@ -26,3 +27,17 @@ public class EveryCall(DispatchHost dispatch)
             .IsEquivalentTo(Enumerable.Repeat((StatusCode.InvalidArgument, $"\"{wrong}\" is not an id"), 2));
     }
+
+    [Test]
+    [Arguments("", Id, true, "\"\" is not an id")]
+    [Arguments(Id, "12", true, "\"12\" is not an id")]
+    [Arguments(Id, Id, false, "The time of the pick-up is missing")]
+    public async Task A_pick_up_that_can_t_be_read_is_refused(string ride, string cab, bool timed, string reason)
+    {
+        var pickUp = new CabPickUp { RideId = ride, CabId = cab, PickedUpAt = timed ? new Timestamp() : null };
+
+        var refusal = await Assert.That(async () => await dispatch.Calls().TakePickUpAsync(pickUp)).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+    }
 }
diff --git a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
index a834da1..d382dc7 100644
--- a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
@@ -16,5 +16,5 @@ namespace CritterCabs.EndToEnd.Specs;
 /// <summary>
 /// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
-/// comes. What each side does with these is held by the specs of the slices. Here it is what crosses.
+/// comes. So does the pick-up. What each side does with these is held by the specs of the slices. Here it is what crosses.
 /// </summary>
 [ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
@@ -96,4 +96,20 @@ public class OfferingARide(BothServices services)
     }
 
+    [Test]
+    public async Task A_pick_up_starts_the_ride()
+    {
+        await SayYesAsync();
+        await NextInFleetAsync();
+        var sentAt = DateTimeOffset.UtcNow;
+        using var terminal = services.Terminal();
+
+        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/rides/{_ride}/pick-up", new PickUpCustomer(_cab, _ride, sentAt))).EnsureSuccessStatusCode();
+
+        await Assert.That(async () => (await EventsAsync(Dispatch, _ride)).Last().Data).Eventually(last => last.IsEqualTo(new RideStarted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
+        var pickedUp = (await EventsAsync(Fleet, _cab)).Last();
+        await Assert.That(pickedUp.Data).IsEqualTo(new CustomerPickedUp(_cab, _ride, sentAt));
+        await Assert.That((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).IsEqualTo(pickedUp.CorrelationId);
+    }
+
     private async Task SayYesAsync()
     {
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 57f6371..125d1fd 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -43,6 +43,6 @@ public class WholeCompany(Company company)
 
     /// <summary>
-    /// The office puts a cab on shift, Dispatch finds it for a ride, and its driver says yes. So each of the two has the other's
-    /// right address. The last of the tests here, since the others count on a company with no cab
+    /// The office puts a cab on shift, Dispatch finds it for a ride, and its driver says yes and picks the customer up. So each of
+    /// the two has the other's right address. The last of the tests here, since the others count on a company with no cab
     /// </summary>
     [Test]
@@ -80,4 +80,9 @@ public class WholeCompany(Company company)
         await Assert.That(customer.Status).IsEqualTo("On the way");
         await Assert.That(screen).IsEqualTo(new TerminalScreen(cab, "On the way", RideId: ride, Zone: "Harbour", Address: customer.Address));
+
+        (await fleet.PostAsJsonAsync($"/cabs/{cab}/rides/{ride}/pick-up", new PickUpCustomer(cab, ride!.Value, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+
+        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
+            .Eventually(status => status.IsEqualTo("On board"), TimeSpan.FromSeconds(10));
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index 30a89a1..f831727 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -30,4 +30,5 @@ public class EveryEndpoint(FleetHost fleet)
         .. CommandsToShift1(address, Shift1),
         .. AnswersToOffer1(address, Offer1),
+        .. CommandsToRide1(address, Ride1),
     ];
 
@@ -43,4 +44,9 @@ public class EveryEndpoint(FleetHost fleet)
     ];
 
+    public static IEnumerable<(string, string, object)> CommandsToRide1(Guid cab, Guid address) =>
+    [
+        ("POST", $"/cabs/{cab}/rides/{address}/pick-up", new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10))),
+    ];
+
     public static IEnumerable<(string, string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);
 
@@ -49,4 +55,6 @@ public class EveryEndpoint(FleetHost fleet)
     public static IEnumerable<(string, string, object)> AnswersSentToAnotherOffer() => AnswersToOffer1(Cab12, Offer2);
 
+    public static IEnumerable<(string, string, object)> CommandsSentToAnotherRide() => CommandsToRide1(Cab12, Ride2);
+
     // A field that is left out is not read as an empty id or the year 1
     [Test]
@@ -98,4 +106,14 @@ public class EveryEndpoint(FleetHost fleet)
     }
 
+    [Test]
+    [MethodDataSource(nameof(CommandsSentToAnotherRide))]
+    public async Task A_command_that_names_another_ride_than_its_address_is_refused(string method, string address, object command)
+    {
+        using var answer = await SendAsync(method, address, command);
+
+        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
+        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two rides");
+    }
+
     [Test]
     public async Task The_screen_of_a_cab_that_Fleet_does_not_know_is_not_found()
diff --git a/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs b/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
index 848e6d4..e7eea9c 100644
--- a/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
+++ b/tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
@@ -13,4 +13,5 @@ public class FakeDispatch : DispatchCalls.DispatchCallsClient
     public List<CabYes> Yeses { get; } = [];
     public List<CabNo> Nos { get; } = [];
+    public List<CabPickUp> PickUps { get; } = [];
 
     /// <summary>What the next call fails with. None, unless a test says so</summary>
@@ -21,4 +22,5 @@ public class FakeDispatch : DispatchCalls.DispatchCallsClient
         Yeses.Clear();
         Nos.Clear();
+        PickUps.Clear();
         Fails = null;
     }
@@ -28,4 +30,6 @@ public class FakeDispatch : DispatchCalls.DispatchCallsClient
     public override AsyncUnaryCall<Empty> TakeNoAsync(CabNo request, CallOptions options) => Take(request, Nos);
 
+    public override AsyncUnaryCall<Empty> TakePickUpAsync(CabPickUp request, CallOptions options) => Take(request, PickUps);
+
     private AsyncUnaryCall<Empty> Take<T>(T request, List<T> heard)
     {
diff --git a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
index 5f2d256..397d051 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
@@ -65,9 +65,17 @@ public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
     }
 
+    [StepText("Dispatch hears of the pick-up")]
+    protected void ThenDispatchHears(CabPickUp pickUp)
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch hears of the pick-up");
+        Check("pick-up", pickUp, Dispatch.PickUps.Count == 1 ? Dispatch.PickUps[0] : null);
+        Check("yeses and noes", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count);
+    }
+
     [StepText("Dispatch hears nothing")]
     protected void ThenDispatchHearsNothing()
     {
         using var step = ScenarioRecorder.Step("Then", "Dispatch hears nothing");
-        Check("yeses and noes", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count);
+        Check("yeses, noes and pick-ups", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count);
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs b/tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
index e223cf8..205f982 100644
--- a/tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
@@ -13,4 +13,17 @@ namespace CritterCabs.Fleet.Specs;
 public class TerminalScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
 {
+    [Test]
+    public async Task shows_a_cab_as_free_once_its_shift_has_started()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
+        GivenTheTimeIs(Jan(4, 6, 0));
+
+        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");
+
+        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
+    }
+
     [Test]
     public async Task shows_an_offer_by_its_zone()
@@ -134,4 +147,37 @@ public class TerminalScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task says_why_an_offer_was_taken_back()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
+            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 9)));
+        GivenTheTimeIs(Jan(4, 8, 0, 10));
+
+        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");
+
+        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
+    }
+
+    [Test]
+    public async Task goes_on_saying_why_in_another_zone()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
+            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
+            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
+            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
+            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 8, 6)));
+        GivenTheTimeIs(Jan(4, 8, 6));
+
+        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");
+
+        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
+    }
+
     [Test]
     public async Task shows_the_next_offer_with_nothing_of_the_last_ride()
diff --git a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
index fffd053..5823368 100644
--- a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
+++ b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
@@ -42,4 +42,5 @@ public class WithoutDispatch(FleetHost fleet) : FleetSpec(fleet)
     [Arguments(typeof(SendYes))]
     [Arguments(typeof(SendNo))]
+    [Arguments(typeof(SendPickUp))]
     public async Task What_a_cab_says_is_sent_until_Dispatch_has_answered(Type message)
     {
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line and the start of "What is sent until it arrives" are replaced. Two new points come in right after "A yes, as built" |
| `docs/state.md` | The first line under "Box" and good state 6 are replaced, the ledger gains a row at its end, and two rows of the slices are replaced |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Twelve of them are built, from the customer's request to the cab that is on its way, with what its driver sees of it, and their 115 specs pass. The other 42 are pending: a driver's no, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Fourteen of them are built, from the customer's request to the customer on board, with what the driver sees of it, and their 135 specs pass. The other 29 are pending: a driver's no, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board, and the customer reads that too. The ride stops there for now, since the drop-off comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Twelve slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 6 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Fourteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up and Release a cab in Fleet. The other 4 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **What is sent until it arrives.** A yes, a no, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **A pick-up, as built.** It takes the same way as a yes: the endpoint checks the saved cab, the cab checks again with the same method and records `CustomerPickedUp`, and `SendPickUp`, from the same save, brings it to Dispatch. There the ride begins, and the customer reads "On board". The time is the terminal's, from end to end, and nothing checks it. The ride remembers its cab after a cancel too, so a pick-up that crossed one still begins it, and a pick-up from any other cab changes nothing.
+- **How long a pick-up takes.** In a trial a customer who looked once a second read "On board" 0.4 seconds after the driver's 202, as the median, and 0.9 at most. With two copies of each service it took up to 5 seconds. Dispatch was killed, PostgreSQL was, and both services were, and all of the 79 pick-ups that were answered 202 began their ride. The longest wait was 73 seconds, after both were killed.
+- **What is sent until it arrives.** A yes, a no, a pick-up, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
-Box 3: seven sessions, five spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, six spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-6. The pick-up, on both sides.
+6. The pick-up, on both sides. Met on DATE.
+| 3 | 6 | DATE | Two more slices of the ride, Pick the customer up and Record the pick-up, built with their 17 specs green, and three more in See the terminal: good state 6 |
-| 2, a ride | See the terminal, in Fleet | Green, 13 specs |
-| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Handed off, 17 specs, and 3 more in See the terminal |
+| 2, a ride | See the terminal, in Fleet | Green, 16 specs |
+| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 17 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 21 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-7-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. `sha256sum` over the 17 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
0b7f5f4b70dcd9e49f485e6226cfe41e14d623d346f0e07155f13d12bd62eb8e  src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
fb8778cadacf90d9ca8e0ba795c1389d287d7ba3b9fa44b4751a5418f32918dd  src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
0b83bc89104686c57954a5b9848a3da3e6290ee0cb858ebcb1c7c5a45e2d4491  tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
5164f37583d8ff2ac88b1882b6a56936289b607f9501a0fce2adf538609d150a  tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
a6885ac229f32becfc0baeed6088b572f642dca33c6ea5c9569aae8741cc1531  src/CritterCabs.Contracts/Protos/dispatch.proto
c850919a33a9d28adedd202f390e6686c24ba7700e539831ac25e023c1c9cfb3  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
1299b7995525459c4accc1f85c7f49ffaf8115b46fbab9ce5a85da763a522e99  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
55f151ca4442953dcf78a2ed46aebfc25fdff135c437b2a592db26350a16aaca  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
54c246a43655c76eb34e330e7dba9341890b003bb9edd541402431b06d74fa67  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
6eeada8ef83cbe23dca70d5bb74fc2d7e7825b79460b9158322d30441ea18d3e  tests/CritterCabs.Dispatch.Specs/EveryCall.cs
7d290a5110d9395fecbeef42fe65750896e049d604bf1f6f43a7c9229b60697f  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
355c6c9e871d7e136c4ff4351aa8fc5648f3c5d4fb25cf34eb1732971cf58996  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
f8869c4a7318f3f79bea7b4a8b45fa598a1b6b3ca70820b3b3f717064424722f  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
77fd6e13306ef7279f64266c57d6367a3d3b646a1d204d32a663a4a0e433383e  tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
aacf256ac9e88d54d8e411a6b4d47b2983796df6be1884623311958020ca3a05  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
36f7af582198a652e0dacec34cfb5ee2c57b637ce0dc061cf9b4ffc44a239792  tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
06553cc163a053c145ccf37a61a8595949009756ad434cb67d6103810d7079ce  tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 316`, `failed: 0`, `succeeded: 287` and `skipped: 29`. The 287 are the 61 specs of chapter 1, the 135 of the ride's fourteen slices, and 91 tests, of which eight are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `PickUpCustomer` and `RecordPickUp`, from the first file.
6. All 196 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  commissions a cab OK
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
  does nothing when it comes again after the yes OK
  does nothing while an offer is open OK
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
  leaves the next shift alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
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
  refuses a ride the cab lost OK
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-7.md --base BASE --against HEAD` exits 0. A line for each of the 17 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the two slices with which a ride begins, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 6. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided with this freeze: the entries under "Pick the customer up, and Record the pick-up" in `docs/rulings/box-3.md`. The three specs of the driver's screen settle a note that came into `docs/open-items.md` with pull request 65, on Erik's pick of a card.
- **How it works.** It takes the same way as a driver's yes:

| Step | Where | What happens |
|---|---|---|
| 1 | Fleet, over HTTP | `POST /cabs/{cabId}/rides/{rideId}/pick-up` checks the saved cab, and answers 202 or a refusal |
| 2 | The cab | It checks again with the same method, records `CustomerPickedUp`, and sends `SendPickUp` in the same save |
| 3 | Fleet, an ordinary handler | It calls Dispatch's `TakePickUp`, every 5 seconds until Dispatch has answered |
| 4 | Dispatch, over gRPC | It checks the ids and that it knows the ride, saves `RecordPickUp`, and answers |
| 5 | The ride | It records `RideStarted`, if this cab has the ride and it hasn't begun. The customer reads "On board" |

- **What a caller gets.**

| Case | Answer |
|---|---|
| The cab has the ride, and Dispatch has confirmed it | 202 |
| The same pick-up again | 202, and nothing is recorded or sent |
| Dispatch has not confirmed the ride yet | 409, "Dispatch has not confirmed this ride" |
| The cab doesn't have the ride, or no longer | 409, "Cab 12 does not have this ride" |
| Fleet doesn't know the cab | 404, "There is no such cab" |
| The address and the command name two cabs, or two rides | 400 |

- **What is worth Erik's look.**
  - **The pick-up's time is the terminal's, and nothing checks it.** A start or a position more than 5 minutes ahead is refused. Here a refusal would leave a customer on board without a ride, over a wrong clock. Nothing reads the time yet. It is in `docs/open-items.md`.
  - **A pick-up can't be taken back.** A driver who reports it by mistake has to report a drop-off too. That is as modelled, and in `docs/open-items.md` under "Drop the customer off".
  - **A release that gets to the cab before the pick-up** still leaves a customer on board of a cab that counts as free. It can't happen yet, since nothing cancels a ride that a cab has. It is now an item of Cancel a ride.
  - **A ride that got its cab before this pass never begins for its customer,** on a database that is kept. Tried: the cab's screen said "On board", and the customer went on reading "On the way". The AppHost keeps no database, so nothing here needs a remedy yet.
  - **Four specs more than were modelled** in Pick the customer up. The office records one from its board, a time that is too far ahead is taken, and two hold that a late pick-up doesn't touch the cab's next ride.
- **Not chosen:**
  - **A refusal for a time that is too far off,** for the reason above. Taking Fleet's own time instead would hide how late a pick-up came.
  - **The offer's id in the call,** as a yes has it. A ride is given to a cab once, so the ride's id says enough, and the office's board shows no offer by then.
  - **An address for the office of its own.** It would do the same, and nothing in v1 tells who calls.
- **Tried with both services as programs of their own,** each with its own database, 16 cabs and 16 rides. A driver knew only the cab's screen, and a customer only what the ride's address gives. Both looked once a second:

| What was done | Pick-ups answered 202, and begun in Dispatch | From the 202 until the customer read "On board", median and most |
|---|---|---|
| One copy of each service | 16 and 16 | 0.44 and 0.85 seconds |
| Two copies of each | 15 and 15 | 0.72 and 4.92 seconds |
| Dispatch killed after five pick-ups, and started again | 16 and 16 | 12.95 and 16.14 seconds |
| Both killed after seven, and started again | 16 and 16 | 13.89 and 72.65 seconds |
| PostgreSQL killed, and started again | 16 and 16 | 0.89 and 9.88 seconds |

- **In all five** each ride began once, with the time that the driver's terminal gave, in Fleet and in Dispatch. No ride had two cabs, the screen never differed from the saved cab in 775 looks, and nothing went to the dead letters. With two copies one ride of the 16 had no cab yet when the trial ended after 78 seconds, and was still looking (`docs/open-items.md`).
- **What the specs and tests don't catch.** Thirty-one faults were put into the code one at a time, and the specs and tests catch 29. The other two are harmless today. In one the cab itself no longer asks whether Dispatch has confirmed the ride. The endpoint has asked by then, and a confirmed ride does not become unconfirmed. In the other a ride that was cancelled before any cab had it can't begin, and no cab has such a ride.
- **The canvas and both board files of the ride** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 225.
- Not in this pass: a driver's no, the cancel, the drop-off, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-26 and 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run 11 times on these files, nine of them in three copies side by side: `total: 316`, `failed: 0`, `succeeded: 287` and `skipped: 29` each time, in 50 seconds alone and 99 at most side by side.
  - Both changed board files were imported again: nine slices with 99 specs, and nine with 65.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **No new gap in a JasperFx product** came up.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 06:02 | `handoff-lint` | This handoff, as a draft, and the 17 files placed or patched from it in a clean clone | Nothing | No findings |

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

## Appendix A — `src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs`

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
/// the command of PickUpCustomer.
/// </summary>
public record PickUpCustomer(Guid CabId, Guid RideId, DateTimeOffset SentAt);

/// <summary>
/// emitted by PickUpCustomer.
/// consumed by TerminalScreen.
/// </summary>
public record CustomerPickedUp(Guid CabId, Guid RideId, DateTimeOffset PickedUpAt);

/// <summary>
/// Checks a pick-up against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The sent time is taken as it is, since a customer who is on board has a ride, whatever the terminal's clock says.
/// </summary>
public static class PickUpCustomerEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid rideId, PickUpCustomer command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/rides/{rideId}/pick-up")]
    public static (Accepted, PickUpCustomer) Post(PickUpCustomer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// Tells Dispatch that the customer is on board. The cab hands it to an ordinary handler, as it does a yes.
/// </summary>
public record SendPickUp(Guid RideId, Guid CabId, DateTimeOffset PickedUpAt);

public static class SendPickUpHandler
{
    // Nobody else tells Dispatch, and the customer would read "On the way" for the whole ride
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendPickUp pickUp, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakePickUpAsync(new CabPickUp
        {
            RideId = pickUp.RideId.ToString(),
            CabId = pickUp.CabId.ToString(),
            PickedUpAt = pickUp.PickedUpAt.ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
````

## Appendix B — `src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RecordPickUp.
/// </summary>
public record RecordPickUp(Guid RideId, Guid CabId, DateTimeOffset PickedUpAt);

/// <summary>
/// emitted by RecordPickUp.
/// consumed by RideStatus.
/// </summary>
public record RideStarted(Guid RideId, Guid CabId, DateTimeOffset StartedAt);

/// <summary>
/// Sends a cab's pick-up on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
/// ride.
/// </summary>
public static class CabPickUpHandler
{
    public static void Validate(CabPickUp pickUp)
    {
        Calls.CheckIds(pickUp.RideId, pickUp.CabId);
        if (pickUp.PickedUpAt is null) throw new ArgumentException("The time of the pick-up is missing");
    }

    public static async Task<(Empty, RecordPickUp)> Handle(CabPickUp pickUp, IDocumentSession session, CancellationToken token)
    {
        var command = new RecordPickUp(Guid.Parse(pickUp.RideId), Guid.Parse(pickUp.CabId), pickUp.PickedUpAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}
````

## Appendix C — `tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Pick the customer up. The customer gets in.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("PickUpCustomer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(PickUpCustomer), Chapter = "Cab ride")]
public class PickUpCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task picks_the_customer_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() });
    }

    [Test]
    public async Task lets_the_office_record_a_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        // The terminal is dead, so the office takes the ride's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new PickUpCustomer(Cab12, board!.Single().RideId!.Value, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_pick_up_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 15, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 15, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 15, 10).ToTimestamp() });
    }

    [Test]
    public async Task refuses_before_dispatch_has_confirmed()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Dispatch has not confirmed this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_lost()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_the_last_ride_once_the_cab_has_the_next()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 5, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab99, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task ignores_a_pick_up_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenHandled<PickUpCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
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
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 5, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenHandled<PickUpCustomer>();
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
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenHandled<PickUpCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
````

## Appendix D — `tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Record the pick-up. Dispatch hears that the customer is on board.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RecordPickUp"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RecordPickUp), Chapter = "Cab ride")]
public class RecordPickUpSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task starts_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10, 5));

        await WhenReceived(PickUp(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
    }

    [Test]
    public async Task goes_on_when_a_cancel_crossed_the_pick_up()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        await WhenReceived(PickUp(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
    }

    [Test]
    public async Task ignores_a_pick_up_that_comes_after_the_drop_off()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_cab_that_does_not_have_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakePickUpAsync(PickUp(Ride99)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }

    // The request that a call of Fleet's brings. See ReceiveOfferSpecs in Fleet for why the act is not the call itself
    private static CabPickUp PickUp(Guid ride) => new() { RideId = $"{ride}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() };
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-7-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 7 — report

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
