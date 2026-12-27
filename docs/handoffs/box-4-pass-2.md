# Box 4 · pass 2 — Cancel a ride

*Drafted 2026-12-27 in a cloud thread, after box 4's pass 1, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-2-cancel-a-ride`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build the last slice of the ride, Cancel a ride in Dispatch, so that its 13 specs pass. After this pass the customer or the office can cancel a ride until the pick-up, and the cab that had it is free again. Three slices that are built in Fleet get four more specs between them. They hold rules about the end of a shift that no spec held.

After it no spec of either chapter is pending, and v1 meets its exit. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-4-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place three files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. The first is new. The other two are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Contracts/CancelReasons.cs` | New: the three reasons for a cancel, which both services use |
| B | `src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs` | The cancel: its address, its checks and its save |
| C | `tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs` | The 13 specs of Cancel a ride, as steps |

**Then patch 14 files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-4-pass-2.md | git apply
```

| File | Change |
|---|---|
| `fleet.proto` | A comment says which reasons a release brings, and what Cab can't come does |
| `CabRideModel.cs` of Dispatch | The four new specs of Cancel a ride, as the import wrote them |
| `Ride.cs` | The ride says why it can't be cancelled, and cancels itself |
| `CabRideModel.cs` of Fleet | Two new specs, as the import wrote them, with the stream of `CabCommissioned` and their outcomes put back |
| `FreeCab.cs` | The reason that sends a cab to the back comes from the contracts |
| `CabShiftModel.cs` | The two new specs of End a shift, with one outcome put back |
| `AssignRideSpecs.cs` and `DispatchSpec.cs` | Two steps move to the base class, since the new specs use them too |
| `EveryEndpoint.cs` of Dispatch | A cancel whose address names another ride is refused |
| `TwiceOrAtOnce.cs` | Four new tests: a cancel at the same instant as a yes, a pick-up, a lapse and another cancel |
| `OfferingARide.cs` | New test: a cancel frees the cab, over a real connection |
| `DeclineOfferSpecs.cs`, `EndShiftSpecs.cs` and `ReceiveOfferSpecs.cs` | The four new specs of Fleet, as steps |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/fleet.proto b/src/CritterCabs.Contracts/Protos/fleet.proto
index 72b4a59..2d33b59 100644
--- a/src/CritterCabs.Contracts/Protos/fleet.proto
+++ b/src/CritterCabs.Contracts/Protos/fleet.proto
@@ -81,5 +81,6 @@ message CabRelease {
   string ride_id = 3;
 
-  // Such as "Too late" or "Customer cancelled"
+  // "Too late", or why the ride was cancelled, by a name from CancelReasons.cs. The driver reads it. "Cab can't come" sends the cab to
+  // the back of the line, and after any other reason it keeps its place
   string reason = 4;
   google.protobuf.Timestamp sent_at = 5;
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 75539db..5fdf1b5 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -849,4 +849,18 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("CancelRide/refuses a no show before a cab has the ride", new SpecificationBody
+            {
+                Note = "The clock says 08:00:20. Cab can't come is refused in the same way",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("No cab has this ride yet"),
+                ],
+            })
             .LinksToSpecification("CancelRide/refuses once the customer is on board", new SpecificationBody
             {
@@ -864,4 +878,21 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("CancelRide/refuses a second cancel once the customer got in all the same", new SpecificationBody
+            {
+                Note = "The first cancel crossed the pick-up",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("The customer is on board"),
+                ],
+            })
             .LinksToSpecification("CancelRide/refuses a ride that is over", new SpecificationBody
             {
@@ -880,4 +911,17 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("CancelRide/refuses a ride that no cab was found for", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("NoCabFound") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["gaveUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("The ride is over"),
+                ],
+            })
             .LinksToSpecification("CancelRide/refuses a reason dispatch does not know", new SpecificationBody
             {
@@ -892,4 +936,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("CancelRide/refuses another reason once the ride is cancelled", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:04:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides/{rideId}/cancel", "CancelRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "No-show" }, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("This ride was already cancelled: Customer cancelled"),
+                ],
+            })
             .LinksToSpecification("CancelRide/does nothing the second time", new SpecificationBody
             {
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
index 401993f..244cdda 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
@@ -1,2 +1,3 @@
+using CritterCabs.Contracts;
 using Wolverine;
 
@@ -50,7 +51,10 @@ public class Ride : EventSourcedSaga
     public bool Completed { get; set; }
 
-    /// <summary>Why the ride was cancelled, if no cab had it yet</summary>
+    /// <summary>Why the ride was cancelled. The customer can have got in all the same</summary>
     public string? Cancelled { get; set; }
 
+    /// <summary>Dispatch looks no more, and no cab was found</summary>
+    public bool GaveUp { get; set; }
+
     /// <summary>The cabs that had an offer of this ride. They are asked again only when no other is free</summary>
     public HashSet<Guid> AskedAlready { get; set; } = [];
@@ -94,10 +98,11 @@ public class Ride : EventSourcedSaga
             : (null, []);
 
-    // Every yes is answered, or its cab would wait for ever. Only the ride's own cab is told nothing, when its yes comes again
+    // Every yes is answered, or its cab would wait for ever. Only the ride's own cab is told nothing, when its yes comes again.
+    // The reason of a cancel is about the ride's own cab when there was one, such as "Cab can't come". Any other cab is only too late
     public (RideAssigned?, OutgoingMessages) Handle(AssignRide command, TimeProvider time) =>
         Offer is { } offer && offer.OfferId == command.OfferId
             ? (new RideAssigned(Id, offer.CabId, offer.CabNumber, time.GetUtcNow()), [new SendConfirmation(Id, offer.OfferId, offer.CabId, Address)])
         : AssignedOffer == command.OfferId ? (null, [])
-        : (null, [new SendRelease(Id, command.OfferId, command.CabId, Cancelled ?? "Too late")]);
+        : (null, [new SendRelease(Id, command.OfferId, command.CabId, CabId is null && Cancelled is { } reason ? reason : "Too late")]);
 
     // A no can come after the lapse, or twice. Then its offer is no longer open
@@ -115,4 +120,25 @@ public class Ride : EventSourcedSaga
         CabId == command.CabId && !Completed ? new RideCompleted(Id, command.CabId, command.DroppedOffAt) : null;
 
+    /// <summary>
+    /// Why the ride can't be cancelled. The same cancel again is no refusal, so whoever never got the answer can send it again. It is
+    /// one once the customer has got in all the same, since the ride goes on then
+    /// </summary>
+    public string? WhyNot(CancelRide cancel) =>
+        Completed || GaveUp ? "The ride is over"
+        : Started ? "The customer is on board"
+        : Cancelled == cancel.Reason ? null
+        : Cancelled is not null ? $"This ride was already cancelled: {Cancelled}"
+        : CabId is null && cancel.Reason != CancelReasons.CustomerCancelled ? "No cab has this ride yet"
+        : null;
+
+    // The cab that has the ride is released, or the one that has an offer of it. An offer can still be on its way then, and get to
+    // the cab after this. A yes to it is answered with the reason
+    public (RideCancelled?, OutgoingMessages) Cancel(string reason, DateTimeOffset now) =>
+        Cancelled is not null ? (null, [])
+        : (new RideCancelled(Id, reason, now),
+            Offer is { } offer ? [new SendRelease(Id, offer.OfferId, offer.CabId, reason)]
+            : CabId is { } cab ? [new SendRelease(Id, AssignedOffer!.Value, cab, reason)]
+            : []);
+
     public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);
 
@@ -141,12 +167,15 @@ public class Ride : EventSourcedSaga
     public void Apply(RideCompleted _) => (Started, Completed) = (true, true);
 
-    // The reason is about the ride's own cab when there was one, such as "Cab can't come". Any other cab's yes is only too late
     public void Apply(RideCancelled e)
     {
-        if (AssignedOffer is null) Cancelled = e.Reason;
+        Cancelled = e.Reason;
         StopLooking();
     }
 
-    public void Apply(NoCabFound _) => StopLooking();
+    public void Apply(NoCabFound _)
+    {
+        GaveUp = true;
+        StopLooking();
+    }
 
     private void LookAgain() => (Looking, Offer) = (true, null);
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 5fa0646..4890105 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -638,4 +638,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("ReceiveOffer/says no to an offer that gets to the cab just after its shift", new SpecificationBody
+            {
+                Note = "The clock says 08:00:00. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal. Dispatch is told, and looks for the next cab at once",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("ReceiveOffer/does nothing the second time", new SpecificationBody
             {
@@ -1325,4 +1340,21 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DeclineOffer/does nothing when it comes again after the shift s end", new SpecificationBody
+            {
+                Note = "The clock says 08:00:14. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:12Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("The driver says no.");
 
diff --git a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
index 0c39177..e434719 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
@@ -63,5 +63,5 @@ public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
             // A driver may say no to a ride in another zone and keep the place in the line of this one
             OfferDeclined when cab.OfferIsElsewhere => cab.InItsPlace(),
-            OfferDeclined or CustomerDroppedOff or CabReleased { Reason: "Cab can't come" } => cab.Back(now),
+            OfferDeclined or CustomerDroppedOff or CabReleased { Reason: CancelReasons.CabCantCome } => cab.Back(now),
 
             // It lost the ride through no fault of its own
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index ddc5495..1391436 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -943,4 +943,36 @@ public class CabShiftModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("EndShift/goes by fleet s clock whether an offer is open", new SpecificationBody
+            {
+                Note = "The clock says 18:00:00, and the terminal's is 25 seconds ahead. Dispatch is told, and looks for the next cab at once",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:25Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:25Z" }) with { Stream = "Cab" },
+                ],
+            })
+            .LinksToSpecification("EndShift/leaves the next shift s offer alone", new SpecificationBody
+            {
+                Note = "The clock says 06:01:05. The cab handles it and records nothing, and Dispatch is told nothing",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-05T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-05T06:01:30Z", ["offeredAt"] = "2027-01-05T06:01:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("EndShift/ignores an end that got past the check", new SpecificationBody
             {
diff --git a/tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs b/tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
index 3d4fade..4edf0c2 100644
--- a/tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
@@ -167,21 +167,3 @@ public class AssignRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         Check("releases", 0, Fleet.Releases.Count);
     }
-
-    [StepText("Dispatch releases cab 12: {reason}")]
-    private void ThenDispatchReleasesCab12(string reason, DateTimeOffset sentAt)
-    {
-        using var step = ScenarioRecorder.Step("Then", $"Dispatch releases cab 12: {reason}");
-        Check("release", new CabRelease
-        {
-            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Reason = reason, SentAt = sentAt.ToTimestamp()
-        }, Fleet.Releases.Count == 1 ? Fleet.Releases[0] : null);
-        Check("confirmations", 0, Fleet.Confirmations.Count);
-    }
-
-    [StepText("Dispatch tells no cab anything")]
-    private void ThenDispatchTellsNoCab()
-    {
-        using var step = ScenarioRecorder.Step("Then", "Dispatch tells no cab anything");
-        Check("confirmations and releases", 0, Fleet.Confirmations.Count + Fleet.Releases.Count);
-    }
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
index 5d74fe6..369b3c3 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
@@ -3,6 +3,8 @@ using Bobcat.Engine;
 using Bobcat.Runtime;
 using CritterCabs.Contracts;
+using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
 using Wolverine.Bobcat.Http;
+using static CritterCabs.Dispatch.Specs.Known;
 
 namespace CritterCabs.Dispatch.Specs;
@@ -67,4 +69,22 @@ public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(di
     }
 
+    [StepText("Dispatch releases cab 12: {reason}")]
+    protected void ThenDispatchReleasesCab12(string reason, DateTimeOffset sentAt)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"Dispatch releases cab 12: {reason}");
+        Check("release", new CabRelease
+        {
+            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Reason = reason, SentAt = sentAt.ToTimestamp()
+        }, Fleet.Releases.Count == 1 ? Fleet.Releases[0] : null);
+        Check("confirmations", 0, Fleet.Confirmations.Count);
+    }
+
+    [StepText("Dispatch tells no cab anything")]
+    protected void ThenDispatchTellsNoCab()
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch tells no cab anything");
+        Check("confirmations and releases", 0, Fleet.Confirmations.Count + Fleet.Releases.Count);
+    }
+
     protected static void Check<T>(string name, T expected, object? actual) => ScenarioRecorder.RecordCell(
         new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });
diff --git a/tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs b/tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
index a898bd0..6e68da1 100644
--- a/tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
@@ -19,4 +19,5 @@ public class EveryEndpoint(DispatchHost dispatch)
     [
         ("POST", "/rides", new RequestRide(Ride1, "Harbour", "1 Quay Street")),
+        ("POST", $"/rides/{Ride1}/cancel", new CancelRide(Ride1, "Customer cancelled")),
     ];
 
@@ -41,3 +42,14 @@ public class EveryEndpoint(DispatchHost dispatch)
         }
     }
+
+    [Test]
+    public async Task A_cancel_that_names_another_ride_than_its_address_is_refused()
+    {
+        using var http = dispatch.Host.GetTestServer().CreateClient();
+
+        using var answer = await http.PostAsJsonAsync($"/rides/{Ride99}/cancel", new CancelRide(Ride1, "Customer cancelled"));
+
+        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
+        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two rides");
+    }
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs b/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
index bc582ab..01eb0ba 100644
--- a/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
+++ b/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
@@ -32,4 +32,75 @@ public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    // Only one of the two is saved here too, and the endpoint runs again. The cab would keep the ride otherwise
+    [Test]
+    public async Task A_cancel_that_loses_to_a_yes_frees_the_cab()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0, 11));
+        WhileActingOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
+
+        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));
+
+        ThenResponseIs(204);
+        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 11)));
+        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 11));
+    }
+
+    // The customer is on board, and hears it
+    [Test]
+    public async Task A_cancel_that_loses_to_a_pick_up_is_refused()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
+            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
+        GivenTheTimeIs(Jan(4, 8, 10));
+        WhileActingOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
+
+        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));
+
+        ThenRefusedWith("The customer is on board");
+        ThenResponseIs(409);
+        ThenNothingCaused();
+        ThenDispatchTellsNoCab();
+    }
+
+    // The offer is over by then, so there is no cab to tell
+    [Test]
+    public async Task A_cancel_that_loses_to_a_lapse_still_counts()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0, 36));
+        WhileActingOn<Ride>(Ride1, new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
+
+        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));
+
+        ThenResponseIs(204);
+        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 36)));
+        ThenDispatchTellsNoCab();
+    }
+
+    // The customer taps twice
+    [Test]
+    public async Task The_second_of_two_cancels_changes_nothing()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
+            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
+        GivenTheTimeIs(Jan(4, 8, 4));
+        WhileActingOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
+
+        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));
+
+        ThenResponseIs(204);
+        ThenNothingCaused();
+        ThenDispatchTellsNoCab();
+    }
+
     // It can lose to another message, be tried again and lose to the next. After four in a row it is tried again every
     // 5 seconds. In the dead letters, a yes would leave its cab claimed
diff --git a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
index bd1e20e..8a9ebe5 100644
--- a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
@@ -16,6 +16,6 @@ namespace CritterCabs.EndToEnd.Specs;
 /// <summary>
 /// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
-/// comes. So do the pick-up and the drop-off. A no sends the ride to the next cab. What each side does with these is held by the
-/// specs of the slices. Here it is what crosses.
+/// comes. So do the pick-up and the drop-off. A no sends the ride to the next cab, and a cancel frees the cab. What each side does
+/// with these is held by the specs of the slices. Here it is what crosses.
 /// </summary>
 [ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
@@ -117,4 +117,23 @@ public class OfferingARide(BothServices services)
     }
 
+    [Test]
+    [Arguments(false, "Customer cancelled")]
+    [Arguments(true, "Cab can't come")]
+    public async Task A_cancel_frees_the_cab(bool hasTheRide, string why)
+    {
+        if (hasTheRide)
+        {
+            await SayYesAsync();
+            await NextInFleetAsync();
+        }
+
+        using var customer = services.Dispatch.GetTestClient();
+        (await customer.PostAsJsonAsync($"/rides/{_ride}/cancel", new CancelRide(_ride, why))).EnsureSuccessStatusCode();
+
+        await Assert.That(async () => (await EventsAsync(Fleet, _cab)).Last().Data is CabReleased released ? released.Reason : "")
+            .Eventually(reason => reason.IsEqualTo(why), TimeSpan.FromSeconds(20));
+        await Assert.That(await LastInDispatchAsync()).IsTypeOf<RideCancelled>();
+    }
+
     [Test]
     public async Task A_pick_up_starts_the_ride()
diff --git a/tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs b/tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
index a6895ca..bf5a9a3 100644
--- a/tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
@@ -197,3 +197,22 @@ public class DeclineOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenDispatchHearsNothing();
     }
+
+    [Test]
+    public async Task does_nothing_when_it_comes_again_after_the_shift_s_end()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
+            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
+            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 12)));
+        GivenTheTimeIs(Jan(4, 8, 0, 14));
+
+        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));
+
+        ThenResponseIs(202);
+        ThenHandled<DeclineOffer>();
+        ThenNothingCaused();
+        ThenDispatchHearsNothing();
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
index dcd0f8b..e18310c 100644
--- a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
@@ -219,4 +219,39 @@ public class EndShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task goes_by_fleet_s_clock_whether_an_offer_is_open()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)));
+        GivenTheTimeIs(Jan(4, 18, 0));
+
+        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0, 25)));
+
+        ThenResponseIs(202);
+        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0, 25)));
+        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
+    }
+
+    [Test]
+    public async Task leaves_the_next_shift_s_offer_alone()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
+            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(5, 6, 1, 30), Jan(5, 6, 1)));
+        GivenTheTimeIs(Jan(5, 6, 1, 5));
+
+        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));
+
+        ThenResponseIs(202);
+        ThenHandled<EndShift>();
+        ThenNothingCaused();
+        ThenDispatchHearsNothing();
+    }
+
     [Test]
     public async Task ignores_an_end_that_got_past_the_check()
diff --git a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
index 4c3541c..3770879 100644
--- a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
@@ -207,4 +207,20 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task says_no_to_an_offer_that_gets_to_the_cab_just_after_its_shift()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        await WhenReceived(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
+
+        ThenHandled<ReceiveOffer>();
+        ThenNothingCaused();
+        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
+    }
+
     [Test]
     public async Task does_nothing_the_second_time()
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line is replaced. Three new points come in right before "What is sent until it arrives" |
| `docs/state.md` | The first line under "Box", the paragraph on the cap and good state 2 are replaced, the ledger gains a row at its end, and four rows of the slices are replaced |

```diff
-- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 62 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Seventeen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 172 specs pass. The last one, the cancel, is pending with its 9. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox runs two copies of Fleet. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Seventeen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other, Cancel a ride, is not, and what stands here about it comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+All 18 slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off, Cancel a ride and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off and Release a cab in Fleet. What stands here comes from the slices as built, the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **A cancel, as built.** The endpoint writes `RideCancelled` to the ride itself, as Request a ride does with its event, and saves the release for the cab with it. The ride gets no message, so a 204 says that the ride is cancelled. A yes, a pick-up or a lapse can be saved between the look and the save. Then the rule for two messages at the same instant, in `Program.cs`, runs the endpoint again, from its checks on. So a cancel that loses to a yes frees the cab that said it, and one that loses to a pick-up is refused.
+- **A pick-up beats a cancel only when the cab records it first.** The cab then ignores the release, and the ride goes on in Dispatch. After the release the cab refuses the pick-up. `docs/open-items.md` says what that means for the driver.
+- **How long a cancel takes.** In a trial with 24 cabs and 30 rides, about two in three of them cancelled at a random moment, the cab was released 0.01 seconds after the cancel, as the median, and 0.18 at most. With two copies of each service it took up to 4.9 seconds, and after Fleet was killed, alone or with Dispatch, up to 57. Every cancel that was answered 204 was recorded once, no cancelled ride was offered or given to a cab after that, and no cab was left with a ride.
-Box 4: three sessions, one spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
+Box 4: three sessions, two spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
-**V1 fits its cap of four boxes.** One of the ride's 18 slices is left, with 9 specs. V1's exit asks for every slice's specs green, so the second session below meets it.
+**V1 meets its exit, within its cap of four boxes.** All 25 slices of the two chapters are built, all their specs are green, and a shift and a ride run from start to end across both services.
-2. Cancel a ride: the customer or the office cancels, until the pick-up. All 18 slices are then green, and v1 meets its exit.
+2. Cancel a ride: the customer or the office cancels, until the pick-up. All 18 slices are then green, and v1 meets its exit. Met on DATE.
+| 4 | 2 | DATE | The last slice of the ride, Cancel a ride, built with its 13 specs green, and four more in three slices of Fleet, two of them in chapter 1. V1 meets its exit: good state 2 |
-| 1, a cab's shift | All seven | Green, 62 specs |
+| 1, a cab's shift | All seven | Green, 64 specs |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 33 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 34 specs |
-| 2, a ride | Decline an offer, in Fleet | Green, 11 specs |
-| 2, a ride | The last one, Cancel a ride, in Dispatch | Handed off, 13 specs, and four more in three slices of Fleet |
+| 2, a ride | Decline an offer, in Fleet | Green, 12 specs |
+| 2, a ride | Cancel a ride, in Dispatch | Green, 13 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 21 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-4-pass-2-report.md
docs/state.md
src/CritterCabs.Contracts/CancelReasons.cs
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

2. `sha256sum` over the 17 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
60be99c40b668a597f238d9123b049081de7ca9dc86adb691d021fdb789f4049  src/CritterCabs.Contracts/CancelReasons.cs
970116c9470dd4491c71919004f1bfdb10518a0a49142493ec2edefa1c6c8a0f  src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
d730fcb249345fb8978b105bd4dbd36d9c1873c6ebd550c0fa5ef026b8e38af1  tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
0de0898eb0f084f530e3d585d2138759a75027006bc900fbe7a0b7f7184a287f  src/CritterCabs.Contracts/Protos/fleet.proto
f70cd020ff783d612b7b4e8d1b8e517497ddc2d275c7b5a33863f0622268b6ab  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
95d30c1ac826cd3ea4009cd9403423ca977ed59158269b8e9fd04f6a089b05e4  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
31762f9642f44486440de70ecaa6fb5a6f4c8c1369c10da2e7b70e1ea0f5d68f  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
760d361fefcc7f2a54b8f6b9efaf2ec63cbebe9f5598cdf2a937b51f22156cb0  src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
500d91896c92b121c9c714278fd8d565a475db45400cd8e78cd360d0692c8c61  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
ff96b68e6d26bf5f99655b85b614a24a2bb1de7be6ce916e5331a7355aa0fb4e  tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
4c007607beb9318a796134d6311b86ba0ecdba2efbdde226e236290fba3962c5  tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
26153ef59919c0d2212ea6ad025a48458cdcd736c9f14d5d8547c427ecc5a5a1  tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
23c727c77b7f43003ddedf1cea73deb13953e637d678028f1ec83950d7068914  tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
0379be603966b2f661efad0a7b085f84bfc88a9124122a4de623a2342c925593  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
b96649064a839f856b6bb22867aefe583cb6797099dae03b52d495aace27fdb4  tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
1083cef8dfbabb9fe1a156435f0565c93e0a58bd3117662873e622786b0b315e  tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
335dd724c503051dfdbbd260398d2701e495606ad570f7e74a29ddedbb1045dc  tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 369`, `failed: 0`, `succeeded: 369` and `skipped: 0`. The 369 are the 64 specs of chapter 1, the 187 of the ride's 18 slices, and 118 tests, of which eight are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `CancelRide`, from the first file.
6. All 251 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  accepts the offer OK
  asks the driver to wait after a yes OK
  assigns the ride to the cab that says yes OK
  can ask a cab again after fleet refused OK
  cancels while dispatch looks for a cab OK
  commissions a cab OK
  completes a ride whose cancel crossed the pick up OK
  completes a ride whose pick up has not come yet OK
  completes the ride OK
  counts from a lapse when it then loses a ride OK
  counts waiting by fleet s own clock OK
  counts waiting by fleet s own clock after a drop off OK
  counts waiting by fleet s own clock after a move OK
  counts waiting from when the cab entered the zone OK
  declines the offer OK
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
  does nothing the second time OK
  does nothing the second time OK
  does nothing when it comes again after the drop off OK
  does nothing when it comes again after the shift s end OK
  does nothing when it comes again after the shift s end OK
  does nothing when it comes again after the shift s end OK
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
  frees the cab that is on its way OK
  gives the cab the address OK
  gives up after 10 minutes OK
  goes by fleet s clock whether an offer is open OK
  goes on saying why in another zone OK
  goes on when a cancel crossed the pick up OK
  ignores a cab that does not have the ride OK
  ignores a cab that does not have the ride OK
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
  ignores a no that got past the check OK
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
  ignores an answer that names a cab whose driver said no OK
  ignores an end that got past the check OK
  ignores an offer at the second its time is over OK
  ignores an offer that got past the check OK
  ignores an offer whose time is over OK
  ignores an older position OK
  installs a cab s terminal OK
  keeps a cab s place after a no show in another zone OK
  keeps a cab s place after a no to a ride in another zone OK
  keeps a cab s place after a no to a ride in another zone also when it got to the cab late OK
  keeps a cab s place after a yes that got to the cab late OK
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
  leaves the next offer alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next ride alone OK
  leaves the next shift alone OK
  leaves the next shift s offer alone OK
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
  records a no show OK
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
  refuses a cab fleet does not know OK
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a no at the second the time is over OK
  refuses a no show before a cab has the ride OK
  refuses a no to an earlier offer of the same ride OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a reason dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
  refuses a ride that is over OK
  refuses a ride that no cab was found for OK
  refuses a ride the cab lost OK
  refuses a ride the cab never had OK
  refuses a ride the cab never had OK
  refuses a ride with no address OK
  refuses a second cancel once the customer got in all the same OK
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
  refuses an offer the cab does not have OK
  refuses an offer the driver accepted OK
  refuses an offer the driver declined OK
  refuses another reason once the ride is cancelled OK
  refuses before dispatch has confirmed OK
  refuses before the pick up OK
  refuses once the customer is on board OK
  refuses once the time is over OK
  refuses once the time is over OK
  refuses the last ride once the cab has the next OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
  replaces a cab s terminal OK
  requests a ride OK
  says no to an offer that gets to the cab just after its shift OK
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
  still looks a second before the 10 minutes are over OK
  stops looking when the ride is cancelled OK
  takes a drop off whose time is before the pick up OK
  takes a drop off whose time is too far ahead OK
  takes a no that gets to the cab after the offer s time OK
  takes a pick up whose time is too far ahead OK
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  takes an open offer back OK
  takes the next offer right after a no OK
  tells a late cab only that it is too late OK
  tells dispatch nothing of an offer whose time is over OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-4-pass-2.md --base BASE --against HEAD` exits 0. A line for each of the 17 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the slice in which a ride is cancelled, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 4's good state 2, and the last slice of v1. Until now nothing ends a ride whose customer never gets in, and its cab can take no other.
- Decided with this freeze: the entries under "Cancel a ride" in `docs/rulings/box-4.md`. The first of them Erik ruled before the draft: the slice is built as modelled.
- **How it works:**

| Step | Where | What happens |
|---|---|---|
| 1 | Dispatch, over HTTP | `POST /rides/{rideId}/cancel` reads the ride, and refuses or goes on |
| 2 | The same call | It writes `RideCancelled` to the ride and saves the release for the cab, in one save, and answers 204 |
| 3 | Dispatch, an ordinary handler | It calls Fleet's `ReleaseCab`, every 5 seconds until Fleet has answered. That is built already, for a yes that comes too late |
| 4 | The cab | It records `CabReleased` with the reason, unless the customer is on board. The driver's screen shows the reason, and the cab is free |

- **Why it isn't built like a cab's calls.** They answer 202, and the cab acts later. A ride is a saga and not an actor, so nothing keeps the endpoint from writing to it. Request a ride does the same. So the caller knows that the ride is cancelled. Only one of two that save at the same instant can win. The rule in `Program.cs` that runs a ride's message again covers an endpoint too, since Wolverine 7.2.
- **What a caller gets.**

| Case | Answer |
|---|---|
| The ride can be cancelled | 204 |
| The same cancel again | 204, and nothing is recorded or sent |
| Another reason than the first time | 409, "This ride was already cancelled: Customer cancelled" |
| No-show or Cab can't come, before a cab has the ride | 409, "No cab has this ride yet" |
| The customer is in the cab | 409, "The customer is on board" |
| The ride ended with the drop-off, or since no cab was found | 409, "The ride is over" |
| Dispatch doesn't know the ride | 404, "There is no such ride" |
| A reason that Dispatch doesn't know | 400, "There is no reason called Rain" |
| The address and the command name two rides | 400 |

- **What is worth Erik's look.**
  - **A driver who picks up after the cancel is refused,** and the cab counts as free with the customer in it. That is as modelled, and Erik left it so. The numbers are below.
  - **A no-show needs a cab.** The model didn't say so. Without a cab nobody can have failed to come.
  - **The first reason stays.** The model didn't say what a second cancel with another reason gets. It is refused, so the office sees that the customer was first.
  - **A late yes hears two different things.** When no cab had the ride, it hears the reason of the cancel, as today. When another cab had it, it hears "Too late", since the reason isn't about this cab.
  - **Anyone who has the ride's id can cancel it,** with any reason. Nothing in v1 has a sign-in.
  - **Eight specs more than were modelled,** four of them in this slice. The other four hold rules that `Cab.cs` keeps already. They came due with the next handoff that changes that file. No planned one does, so they are here.
- **Not chosen:**
  - **A message to the ride, and a 202.** The caller would not know whether the cancel counted, and would have to read the ride again.
  - **To take a pick-up that comes after the release.** Erik chose on 2026-12-27 to build the slice as modelled.
  - **To hand the ride back when a cab can't come.** The same choice. It stays on the cut list, with a new trigger.
- **Tried with both services as programs of their own,** each with its own database, 24 cabs, and 20 to 30 rides, one asked for every 0.3 seconds. A driver knew only the cab's screen, and a customer only the ride's page. Most customers cancelled, at a random moment or a few seconds after reading "On the way". Some sent it twice at once, and some again 4 seconds later:

| What was done | Rides, and cancels that counted | From the cancel to the cab's release, median and most | Cancelled rides that went on, since the cab had recorded the pick-up first |
|---|---|---|---|
| One copy of each service | 30 and 20 | 0.01 and 0.18 seconds | none |
| Two copies of each | 30 and 20 | 1.35 and 4.91 seconds | 3 |
| The same again | 30 and 22 | 0.1 and 4.63 seconds | 3 |
| PostgreSQL killed after four cancels, and started again after 8 seconds | 24 and 11 | 0.02 and 0.22 seconds | none |
| Dispatch killed after four cancels, and started again after 8 seconds | 30 and 18 | 0.02 and 0.7 seconds | 4 |
| Fleet killed in the same way | 24 and 16 | 48 and 57 seconds | 5 |
| Both killed in the same way | 20 and 11 | 0.13 and 54 seconds | 5 |

- **In all of them** every cancel answered 204 was recorded, and once. No ride was offered or given to a cab after its cancel, no cab was left with a ride, no ride had two cabs, and nothing went to the dead letters. One of 24 rides was still looking for a cab when the trial with Fleet killed ended, after 117 seconds.
- **What a driver met.** The drivers in the trial picked up 1 to 6 seconds after reading the address, without a second look. So 36 of 129 pick-ups were refused, up to 6.9 seconds after the cancel, and 10 of those cabs were offered another ride within a minute. Four pick-ups were answered 202 and then ignored, since the release got to the cab first. Two offers got to their cab after the cancel, and one driver said yes to one. That cab was free again once Dispatch had answered.
- **What the specs and tests don't catch.** Thirty-four faults were put into the code one at a time, and the specs and tests catch 33. The other one can't do harm: the release of a cab with an open offer always said Customer cancelled, and no other reason can get there. Among the 33 are the four rules about the end of a shift.
- **The canvas and all three board files** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the board files, all 251. On the canvas two frames grew to make room.
- Not in this pass: two copies of Fleet, any change to `Cab.cs`, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run six times on these files, the last four in two copies side by side: `total: 369`, `failed: 0`, `succeeded: 369` and `skipped: 0` each time, in 53 seconds alone and 75 at most side by side.
  - All three board files were imported again: seven slices with 64 specs, nine with 115 and nine with 72.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **No new gap in a JasperFx product** came up.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 10:43 | `handoff-lint` | This handoff, as a draft, and the 17 files placed or patched from it in a clean clone | Nothing | No findings |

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

## Appendix A — `src/CritterCabs.Contracts/CancelReasons.cs`

````csharp
namespace CritterCabs.Contracts;

/// <summary>
/// Why a ride is cancelled. Dispatch takes no other reason, and a release brings the reason to Fleet word for word.
/// </summary>
public static class CancelReasons
{
    public const string CustomerCancelled = "Customer cancelled";
    public const string NoShow = "No-show";

    /// <summary>Fleet sends a cab that is released with this one to the back of the line. With any other the cab keeps its place</summary>
    public const string CabCantCome = "Cab can't come";

    public static bool Has(string reason) => reason is CustomerCancelled or NoShow or CabCantCome;
}
````

## Appendix B — `src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs`

````csharp
using CritterCabs.Contracts;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;
using Wolverine.Persistence.EventSourcing;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of CancelRide.
/// </summary>
public record CancelRide(Guid RideId, string Reason);

/// <summary>
/// emitted by CancelRide.
/// consumed by RideStatus.
/// </summary>
public record RideCancelled(Guid RideId, string Reason, DateTimeOffset CancelledAt);

/// <summary>
/// Writes the cancel to the ride itself, and sends the ride no message. So the answer says that the ride is cancelled, and not
/// that somebody will see to it. A message to the ride can be saved in between, such as a yes or a pick-up. Then this runs again
/// from the top, by the rule for two at once in Program.cs, and judges the ride as it is by then.
/// </summary>
public static class CancelRideEndpoint
{
    public static ProblemDetails Validate(Guid rideId, CancelRide command, Ride? ride)
    {
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (!CancelReasons.Has(command.Reason)) return Refused(400, $"There is no reason called {command.Reason}");
        if (ride is null) return Refused(404, "There is no such ride");

        return ride.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [EmptyResponse]
    [WolverinePost("/rides/{rideId}/cancel")]
    public static (RideCancelled?, OutgoingMessages) Post(CancelRide command, [WriteModel] Ride? ride, TimeProvider time) =>
        ride!.Cancel(command.Reason, time.GetUtcNow());

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

## Appendix C — `tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Cancel a ride. The customer or the office cancels, until the pick-up. The reason says why: Customer cancelled,
// No-show, or Cab can't come.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CancelRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CancelRide), Chapter = "Cab ride")]
public class CancelRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task cancels_while_dispatch_looks_for_a_cab()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task takes_an_open_offer_back()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 20));
    }

    [Test]
    public async Task frees_the_cab_that_is_on_its_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 4));
    }

    [Test]
    public async Task records_a_no_show()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 15));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "No-show", Jan(4, 8, 15)));
        ThenDispatchReleasesCab12("No-show", sentAt: Jan(4, 8, 15));
    }

    [Test]
    public async Task refuses_a_no_show_before_a_cab_has_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenRefusedWith("No cab has this ride yet");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_once_the_customer_is_on_board()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 12));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The customer is on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_second_cancel_once_the_customer_got_in_all_the_same()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10, 5));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The customer is on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_that_is_over()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 30));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The ride is over");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_that_no_cab_was_found_for()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new NoCabFound(Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 11));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The ride is over");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_reason_dispatch_does_not_know()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Rain"));

        ThenRefusedWith("There is no reason called Rain");
        ThenResponseIs(400);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_another_reason_once_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 5));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenRefusedWith("This ride was already cancelled: Customer cancelled");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4, 5));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride99, "Customer cancelled"));

        ThenRefusedWith("There is no such ride");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 2 — report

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
