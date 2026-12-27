# Box 4 · pass 1 — Decline an offer

*Drafted 2026-12-27 in a cloud thread, after box 3's close, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-1-decline-an-offer`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build one slice of the ride, Decline an offer in Fleet, so that its 11 specs pass. After this pass a driver can say no to an offer, and the ride goes to the next cab at once. A driver who goes home with an offer open no longer keeps the customer waiting either. Six slices that are built get ten more specs between them. They hold rules that no spec held, most of them found by the review of box 3.

The other 9 specs of chapter 2, those of Cancel a ride, stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-4-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs` | The driver's no: its address and its checks |
| B | `tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs` | The 11 specs of Decline an offer, as steps |

**Then patch 18 files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-4-pass-1.md | git apply
```

| File | Change |
|---|---|
| `dispatch.proto` | A cab's no says whether its driver said it |
| `CabRideModel.cs` of Dispatch | The two new specs of Offer the ride to a cab, as the import wrote them, with their outcome put back |
| `Ride.cs` | The ride takes no answer that names a cab whose driver has said no |
| `TurnDownOffer.cs` | Dispatch records the no as the driver's or as Fleet's |
| `CabRideModel.cs` of Fleet | The ten new specs, as the import wrote them, with the stream of `CabCommissioned` and three missing outcomes put back, and the note of one spec |
| `FreeCab.cs` | A no that got to the cab late is no lapse, as with a yes |
| `ReceiveOffer.cs` | `SendNo` and its call say who said no |
| `Cab.cs` | The cab takes the no, or says why it can't, and remembers it. The end of a shift says no to an open offer |
| `CabShiftModel.cs` | The new spec of End a shift, and the note of another |
| `FindCabSpecs.cs`, `DropOffCustomerSpecs.cs`, `EndShiftSpecs.cs`, `FreeCabSpecs.cs`, `PickUpCustomerSpecs.cs` and `ReceiveOfferSpecs.cs` | The other ten new specs, as steps |
| `TurnDownOfferSpecs.cs` | The spec of a driver's no now starts from the call, and not from the command that the call makes |
| `OfferingARide.cs` | New test: a no sends the ride to the next cab, over a real connection |
| `EveryEndpoint.cs` of Fleet | The new address joins the tests of every endpoint |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/dispatch.proto b/src/CritterCabs.Contracts/Protos/dispatch.proto
index 82bd878..c18ee47 100644
--- a/src/CritterCabs.Contracts/Protos/dispatch.proto
+++ b/src/CritterCabs.Contracts/Protos/dispatch.proto
@@ -14,6 +14,6 @@ service DispatchCalls {
   rpc TakeYes (CabYes) returns (google.protobuf.Empty);
 
-  // A cab could not take an offer that Fleet had passed on to it, since another offer got there first. Dispatch looks for the next
-  // cab at once. It is sent until it is answered too
+  // A cab does not take an offer that Fleet had passed on to it. Its driver said no, or another offer got there first, or the shift
+  // ended. Dispatch looks for the next cab at once. It is sent until it is answered too
   rpc TakeNo (CabNo) returns (google.protobuf.Empty);
 
@@ -39,4 +39,7 @@ message CabNo {
   string offer_id = 2;
   string cab_id = 3;
+
+  // The driver said no, so Dispatch does not ask this cab again for the ride. Without it the cab can be asked again
+  bool driver_said_no = 4;
 }
 
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 8ea6a2c..75539db 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -173,4 +173,17 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FindCab/still looks a second before the 10 minutes are over", new SpecificationBody
+            {
+                Note = "The clock says 08:09:59. Fleet finds no cab. Nothing is recorded, and FindCab is due again at 08:10:29",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("FindCab/gives up after 10 minutes", new SpecificationBody
             {
@@ -244,4 +257,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FindCab/ignores an answer that names a cab whose driver said no", new SpecificationBody
+            {
+                Note = "The clock says 08:00:12. The answer was held up, and names cab 12. The ride records nothing, and FindCab is due again at 08:00:42",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free it looks again in 30 seconds. After 10 minutes it looks no more.");
 
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
index b20a683..401993f 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
@@ -78,5 +78,7 @@ public class Ride : EventSourcedSaga
 
         var now = time.GetUtcNow();
-        if (answer.Cab is not { } cab) return (null, next);
+
+        // An answer that was held up can name a cab whose driver has said no since. The look that came after that no has an answer of its own
+        if (answer.Cab is not { } cab || SaidNo.Contains(cab.CabId)) return (null, next);
 
         var offer = new RideOffered(Id, Guid.CreateVersion7(), cab.CabId, cab.CabNumber, now + OfferHolds);
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs b/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
index c1bec98..5899cbf 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
@@ -25,5 +25,6 @@ public static class CabNoHandler
     public static async Task<(Empty, TurnDownOffer)> Handle(CabNo no, IDocumentSession session, CancellationToken token)
     {
-        var command = new TurnDownOffer(Guid.Parse(no.RideId), Guid.Parse(no.OfferId), Guid.Parse(no.CabId), "Fleet");
+        var command = new TurnDownOffer(Guid.Parse(no.RideId), Guid.Parse(no.OfferId), Guid.Parse(no.CabId),
+            no.DriverSaidNo ? "Driver" : "Fleet");
 
         if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index d9ea256..5fa0646 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -91,4 +91,20 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock after a move", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's move at 07:00:00, though its terminal says 06:10:00, and each other event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Station", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T06:10:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/keeps its place when it reports the same zone again", new SpecificationBody
             {
@@ -263,4 +279,24 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock after a drop off", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's drop-off at 07:50:00, though its terminal says 06:20:00, and each other event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["acceptedAt"] = "2027-01-04T07:30:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T07:30:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["pickedUpAt"] = "2027-01-04T07:35:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["droppedOffAt"] = "2027-01-04T06:20:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/keeps a cab s place when it loses a ride", new SpecificationBody
             {
@@ -281,4 +317,22 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FreeCab/keeps a cab s place after a yes that got to the cab late", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. The yes got to the cab after the offer's time",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:33Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Too late", ["releasedAt"] = "2027-01-04T07:58:37Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/counts from a lapse when it then loses a ride", new SpecificationBody
             {
@@ -337,4 +391,22 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FreeCab/keeps a cab s place after a no to a ride in another zone also when it got to the cab late", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. The no got to the cab after the offer's time",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:58:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:58:33Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/sends a cab that can t come to the back", new SpecificationBody
             {
@@ -423,4 +495,20 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("ReceiveOffer/takes the next offer right after a no", new SpecificationBody
+            {
+                Note = "The clock says 08:00:00. The last offer would have held until 08:00:20",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:59:59Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("ReceiveOffer/puts a second offer of the same ride to the cab", new SpecificationBody
             {
@@ -1091,4 +1179,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DeclineOffer/takes a no that gets to the cab after the offer s time", new SpecificationBody
+            {
+                Note = "The clock says 08:00:33. The message reaches the cab itself. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:28Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("OfferDeclined", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:33Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("DeclineOffer/refuses once the time is over", new SpecificationBody
             {
@@ -1106,4 +1209,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DeclineOffer/refuses a no at the second the time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
+                ],
+            })
             .LinksToSpecification("DeclineOffer/refuses an offer the driver accepted", new SpecificationBody
             {
@@ -1158,4 +1276,21 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DeclineOffer/leaves the next offer alone", new SpecificationBody
+            {
+                Note = "The clock says 08:00:12. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:41Z", ["offeredAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/decline", "DeclineOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("DeclineOffer/ignores a no that got past the check", new SpecificationBody
             {
@@ -1176,5 +1311,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("DeclineOffer/does nothing the second time", new SpecificationBody
             {
-                Note = "The cab handles it and records nothing, and it is no refusal",
+                Note = "The clock says 08:00:31. The cab handles it and records nothing, and it is no refusal",
                 GivenEvents =
                 [
@@ -1397,4 +1532,24 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("PickUpCustomer/does nothing when it comes again after the shift s end", new SpecificationBody
+            {
+                Note = "The clock says 14:05:00. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T14:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/pick-up", "PickUpCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:10:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("The customer gets in.");
 
@@ -1555,4 +1710,24 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("DropOffCustomer/does nothing when it comes again after the shift s end", new SpecificationBody
+            {
+                Note = "The clock says 14:05:00. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T14:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/rides/{rideId}/drop-off", "DropOffCustomer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["sentAt"] = "2027-01-04T08:25:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("The customer gets out, and the cab is free again.");
 
diff --git a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
index 9cca3b2..0c39177 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
@@ -41,7 +41,7 @@ public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
         var now = e.Timestamp;
 
-        // An offer can have passed unanswered since the event before this one. A yes is itself the answer, even one that the
-        // cab got to late
-        if (e.Data is not OfferAccepted) cab = cab?.At(now);
+        // An offer can have passed unanswered since the event before this one. A yes or a no is itself the answer, even one that
+        // the cab got to late
+        if (e.Data is not (OfferAccepted or OfferDeclined)) cab = cab?.At(now);
 
         return e.Data switch
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
index 9886027..e4509ea 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
@@ -49,7 +49,8 @@ public static class RideOfferHandler
 
 /// <summary>
-/// Tells Dispatch that a cab could not take an offer. No driver has seen it.
+/// Tells Dispatch that a cab does not take an offer.
 /// </summary>
-public record SendNo(Guid RideId, Guid OfferId, Guid CabId);
+/// <param name="DriverSaidNo">Not set when another offer was there first, or when the shift ended. Then the cab can be asked again</param>
+public record SendNo(Guid RideId, Guid OfferId, Guid CabId, bool DriverSaidNo = false);
 
 public static class SendNoHandler
@@ -62,5 +63,6 @@ public static class SendNoHandler
             RideId = no.RideId.ToString(),
             OfferId = no.OfferId.ToString(),
-            CabId = no.CabId.ToString()
+            CabId = no.CabId.ToString(),
+            DriverSaidNo = no.DriverSaidNo
         }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
 }
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index cb56c55..4b82143 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -44,4 +44,7 @@ public class Cab : EventSourcedActor
     public DateTimeOffset? OfferHoldsUntil { get; set; }
 
+    /// <summary>The last offer that a driver said no to, to know that no when it comes again</summary>
+    public Guid? DeclinedOfferId { get; set; }
+
     /// <summary>When the newest position of the open shift was sent. The start gives the first one</summary>
     public DateTimeOffset NewestPositionAt { get; set; }
@@ -66,9 +69,11 @@ public class Cab : EventSourcedActor
             : null;
 
-    // The driver can say yes to a ride while the end waits for the cab. So the cab looks again, and stays on shift for the ride
-    public ShiftEnded? Handle(EndShift command) =>
+    // The driver can say yes to a ride while the end waits for the cab. So the cab looks again, and stays on shift for the ride.
+    // An offer that is open ends with the shift. Without the no, its ride would wait for the lapse
+    public (ShiftEnded?, OutgoingMessages) Handle(EndShift command, TimeProvider time) =>
         ShiftId == command.ShiftId && RideId is null
-            ? new ShiftEnded(Id, command.ShiftId, command.SentAt)
-            : null;
+            ? (new ShiftEnded(Id, command.ShiftId, command.SentAt),
+                HasOffer(time.GetUtcNow()) ? [new SendNo(OfferedRideId!.Value, OfferId!.Value, Id)] : [])
+            : (null, []);
 
     // Two offers can both pass the check while the first waits for the cab. So the cab looks again, and says no to the second.
@@ -90,9 +95,12 @@ public class Cab : EventSourcedActor
         : ShiftId is null ? $"Cab {CabNumber} is not on shift"
         : RideId is not null ? $"Cab {CabNumber} has a ride"
-        : OfferHoldsUntil is not null && !OfferTime.IsOver(OfferHoldsUntil, now) ? $"Cab {CabNumber} has another offer"
+        : HasOffer(now) ? $"Cab {CabNumber} has another offer"
         : null;
 
     private bool Ignores(ReceiveOffer offer, DateTimeOffset now) => OfferId == offer.OfferId || OfferTime.IsOver(offer.HoldsUntil, now);
 
+    /// <summary>An offer is open, and its time is not over</summary>
+    private bool HasOffer(DateTimeOffset now) => OfferHoldsUntil is not null && !OfferTime.IsOver(OfferHoldsUntil, now);
+
     // The endpoint has judged the time, by Fleet's clock, and the yes can take 5 seconds more to get here. So the cab looks only
     // whether the offer is still open. It has told Dispatch once the yes is recorded, and not before
@@ -108,4 +116,21 @@ public class Cab : EventSourcedActor
     public bool HasRideBy(Guid offerId) => OfferId == offerId && RideId is not null;
 
+    // As with a yes, the endpoint has judged the time, and the cab looks only whether the offer is still open
+    public (OfferDeclined?, OutgoingMessages) Handle(DeclineOffer command, TimeProvider time) =>
+        HasOpen(command.OfferId)
+            ? (new OfferDeclined(Id, command.OfferId, OfferedRideId!.Value, time.GetUtcNow()),
+                [new SendNo(OfferedRideId.Value, command.OfferId, Id, DriverSaidNo: true)])
+            : (null, []);
+
+    /// <summary>
+    /// Why the driver can't say no to that offer. One who has said it already is no refusal. So a driver who never got the answer
+    /// can send the no again, also when the cab has its next offer by then
+    /// </summary>
+    public string? WhyNot(DeclineOffer no, DateTimeOffset now) =>
+        DeclinedOfferId == no.OfferId ? null
+        : HasRideBy(no.OfferId) ? $"Cab {CabNumber} has accepted this ride"
+        : HasOpen(no.OfferId) && HasOffer(now) ? null
+        : $"This offer is not open to cab {CabNumber}";
+
     public RideConfirmed? Handle(ConfirmRide command, TimeProvider time) =>
         HasRideBy(command.OfferId) && !Confirmed
@@ -171,5 +196,5 @@ public class Cab : EventSourcedActor
     public void Apply(OfferAccepted e) => (RideId, OfferHoldsUntil) = (e.RideId, null);
 
-    public void Apply(OfferDeclined _) => OfferHoldsUntil = null;
+    public void Apply(OfferDeclined e) => (DeclinedOfferId, OfferHoldsUntil) = (e.OfferId, null);
 
     public void Apply(RideConfirmed _) => Confirmed = true;
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index 4fe3c9d..ddc5495 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -915,5 +915,5 @@ public class CabShiftModel : EventModelDefinition
             .LinksToSpecification("EndShift/ends the shift while an offer is open", new SpecificationBody
             {
-                Note = "The offer lapses in Dispatch",
+                Note = "The clock says 18:00:00. Dispatch is told, and looks for the next cab at once",
                 GivenEvents =
                 [
@@ -928,4 +928,19 @@ public class CabShiftModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("EndShift/tells dispatch nothing of an offer whose time is over", new SpecificationBody
+            {
+                Note = "The clock says 18:00:00. The offer lapses in Dispatch, or has already",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:55Z", ["offeredAt"] = "2027-01-04T17:59:25Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("EndShift/ignores an end that got past the check", new SpecificationBody
             {
diff --git a/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs b/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
index d84123c..3c97586 100644
--- a/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
@@ -107,4 +107,17 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    [Test]
+    public async Task still_looks_a_second_before_the_10_minutes_are_over()
+    {
+        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
+        GivenTheTimeIs(Jan(4, 8, 9, 59));
+
+        await WhenReceived(new FindCab(Ride1));
+
+        ThenNothingCaused();
+        ThenDispatchAsks(1);
+        ThenDue(new FindCab(Ride1), Jan(4, 8, 10, 29));
+    }
+
     [Test]
     public async Task gives_up_after_10_minutes()
@@ -188,4 +201,23 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    // Fleet leaves such a cab out. But an answer from before the no can be held up, and come after it
+    [Test]
+    public async Task ignores_an_answer_that_names_a_cab_whose_driver_said_no()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
+            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
+        GivenTheTimeIs(Jan(4, 8, 0, 12));
+        GivenFleetFinds(Cab12, 12);
+
+        await WhenReceived(new FindCab(Ride1, Offer1));
+
+        ThenHandled<FleetAnswered>();
+        ThenNothingCaused();
+        ThenNoMessageSent<SendOffer>();
+        ThenDue(new FindCab(Ride1, Offer1), Jan(4, 8, 0, 42));
+    }
+
     [StepText("Fleet finds cab {number}")]
     private void GivenFleetFinds(Guid cab, int number)
diff --git a/tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs b/tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
index d517c01..804f18f 100644
--- a/tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
@@ -22,5 +22,5 @@ public class TurnDownOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenTheTimeIs(Jan(4, 8, 0, 11));
 
-        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));
+        await WhenReceived(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });
 
         ThenEventsOn<Ride>(Ride1, new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
diff --git a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
index 9073f84..bd1e20e 100644
--- a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
@@ -16,5 +16,6 @@ namespace CritterCabs.EndToEnd.Specs;
 /// <summary>
 /// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
-/// comes. So do the pick-up and the drop-off. What each side does with these is held by the specs of the slices. Here it is what crosses.
+/// comes. So do the pick-up and the drop-off. A no sends the ride to the next cab. What each side does with these is held by the
+/// specs of the slices. Here it is what crosses.
 /// </summary>
 [ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
@@ -96,4 +97,24 @@ public class OfferingARide(BothServices services)
     }
 
+    [Test]
+    public async Task A_no_sends_the_ride_to_the_next_cab()
+    {
+        var next = Guid.CreateVersion7();
+        await using var session = Fleet.LightweightSession();
+        session.Events.StartStream<Cab>(next,
+            new CabCommissioned(next, 7, DateTimeOffset.UtcNow),
+            new ShiftStarted(next, 7, Guid.CreateVersion7(), Guid.CreateVersion7(), 9, "Harbour", DateTimeOffset.UtcNow));
+        await session.SaveChangesAsync();
+        var offer = ((OfferReceived)_fleet.Last().Data).OfferId;
+        using var terminal = services.Terminal();
+
+        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/offers/{offer}/decline", new DeclineOffer(_cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+
+        await Assert.That(async () => (await EventsAsync(Fleet, next)).Last().Data is OfferReceived received ? received.RideId : Guid.Empty)
+            .Eventually(ride => ride.IsEqualTo(_ride), TimeSpan.FromSeconds(20));
+        var turnedDown = (await EventsAsync(Dispatch, _ride)).Select(e => e.Data).OfType<OfferTurnedDown>().Single();
+        await Assert.That(turnedDown).IsEqualTo(new OfferTurnedDown(_ride, offer, _cab, "Driver", turnedDown.TurnedDownAt));
+    }
+
     [Test]
     public async Task A_pick_up_starts_the_ride()
diff --git a/tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs b/tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
index f29de71..6176c71 100644
--- a/tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
@@ -186,3 +186,25 @@ public class DropOffCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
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
+            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
+            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
+            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
+            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)),
+            new ShiftEnded(Cab12, Shift1, Jan(4, 14, 0)));
+        GivenTheTimeIs(Jan(4, 14, 5));
+
+        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));
+
+        ThenResponseIs(202);
+        ThenHandled<DropOffCustomer>();
+        ThenNothingCaused();
+        ThenDispatchHearsNothing();
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
index 25f60a6..dcd0f8b 100644
--- a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
@@ -1,4 +1,5 @@
 using Bobcat;
 using Bobcat.TUnit;
+using CritterCabs.Contracts;
 using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
@@ -199,4 +200,21 @@ public class EndShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenResponseIs(202);
         ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
+        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
+    }
+
+    [Test]
+    public async Task tells_dispatch_nothing_of_an_offer_whose_time_is_over()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 55), Jan(4, 17, 59, 25)));
+        GivenTheTimeIs(Jan(4, 18, 0));
+
+        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));
+
+        ThenResponseIs(202);
+        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
+        ThenDispatchHearsNothing();
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index d4201e2..e6eb698 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -42,4 +42,5 @@ public class EveryEndpoint(FleetHost fleet)
     [
         ("POST", $"/cabs/{cab}/offers/{address}/accept", new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10))),
+        ("POST", $"/cabs/{cab}/offers/{address}/decline", new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10))),
     ];
 
diff --git a/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs b/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
index 5752c8d..b348c3f 100644
--- a/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
@@ -81,4 +81,22 @@ public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task counts_waiting_by_fleet_s_own_clock_after_a_move()
+    {
+        // Cab 12's terminal says that it came to Harbour first. Fleet recorded that half an hour after cab 7's start
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)));
+        await GivenRecorded(Cab12, Jan(4, 7, 0), new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 6, 10)));
+        await GivenCab(Cab7,
+            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
+            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        var cab = await WhenDispatchAsks("Harbour");
+
+        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
+    }
+
     [Test]
     public async Task keeps_its_place_when_it_reports_the_same_zone_again()
@@ -260,4 +278,26 @@ public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task counts_waiting_by_fleet_s_own_clock_after_a_drop_off()
+    {
+        // Cab 12's terminal says that it was free before cab 7 was there. Fleet recorded the drop-off at 7:50
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
+            new OfferAccepted(Cab12, Offer3, Ride3, Jan(4, 7, 30, 10)),
+            new RideConfirmed(Cab12, Ride3, "1 Quay Street", Jan(4, 7, 30, 11)),
+            new CustomerPickedUp(Cab12, Ride3, Jan(4, 7, 35)));
+        await GivenRecorded(Cab12, Jan(4, 7, 50), new CustomerDroppedOff(Cab12, Ride3, Jan(4, 6, 20)));
+        await GivenCab(Cab7,
+            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
+            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        var cab = await WhenDispatchAsks("Harbour");
+
+        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
+    }
+
     [Test]
     public async Task keeps_a_cab_s_place_when_it_loses_a_ride()
@@ -279,4 +319,23 @@ public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task keeps_a_cab_s_place_after_a_yes_that_got_to_the_cab_late()
+    {
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
+            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 33)),
+            new CabReleased(Cab12, Ride2, "Too late", Jan(4, 7, 58, 37)));
+        await GivenCab(Cab7,
+            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
+            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        var cab = await WhenDispatchAsks("Harbour");
+
+        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
+    }
+
     [Test]
     public async Task counts_from_a_lapse_when_it_then_loses_a_ride()
@@ -357,4 +416,23 @@ public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task keeps_a_cab_s_place_after_a_no_to_a_ride_in_another_zone_also_when_it_got_to_the_cab_late()
+    {
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
+            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 58, 10)),
+            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 58, 33)));
+        await GivenCab(Cab7,
+            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
+            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        var cab = await WhenDispatchAsks("Harbour");
+
+        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
+    }
+
     [Test]
     public async Task finds_no_cab()
diff --git a/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs b/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
index cf1516a..5f06852 100644
--- a/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
@@ -242,3 +242,25 @@ public class PickUpCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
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
+            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
+            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
+            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
+            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)),
+            new ShiftEnded(Cab12, Shift1, Jan(4, 14, 0)));
+        GivenTheTimeIs(Jan(4, 14, 5));
+
+        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));
+
+        ThenResponseIs(202);
+        ThenHandled<PickUpCustomer>();
+        ThenNothingCaused();
+        ThenDispatchHearsNothing();
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
index 256f817..4c3541c 100644
--- a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
@@ -59,4 +59,19 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task takes_the_next_offer_right_after_a_no()
+    {
+        await GivenEvents<Cab>(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)),
+            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 59, 59)));
+        GivenTheTimeIs(Jan(4, 8, 0));
+
+        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
+
+        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
+    }
+
     [Test]
     public async Task puts_a_second_offer_of_the_same_ride_to_the_cab()
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line is replaced. Three new points come in right after "A yes, as built" |
| `docs/state.md` | The first line under "Box", the paragraph on the cap and good state 1 are replaced, the ledger gains a row at its end, and six rows of the slices are replaced |

```diff
-- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Sixteen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 152 specs pass. The other 17 are pending: a driver's no and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 62 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Seventeen of them are built, from the customer's request to the drop-off, with what the driver sees of it, and their 172 specs pass. The last one, the cancel, is pending with its 9. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. The cab is then free for its next ride. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Sixteen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other 2 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Seventeen slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off and Release a cab in Fleet. The other, Cancel a ride, is not, and what stands here about it comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **A driver's no, as built.** It takes the same way as a yes, with `OfferDeclined` and `SendNo`, and Dispatch looks for the next cab at once. The call is the one that the cab's own no takes, with a field that says that the driver said it. Only then does Dispatch leave the cab out for that ride. The cab remembers the last offer that its driver said no to, so that no sent again gets its 202 and records nothing. It is free at once for an offer of another ride.
+- **An end of the shift with an offer open** sends a no too, in the same save as `ShiftEnded`, and not as the driver's. Before that the ride waited for the lapse.
+- **How long a no takes.** In a trial with 30 cabs and 16 rides asked for at once, the ride had its next offer 0.04 seconds after the driver's 202, as the median, and 0.09 at most. With two copies of each service it took up to 4.3 seconds. Dispatch was killed, PostgreSQL was, and both services were, and every no that was answered 202 was recorded in Fleet. In Dispatch all of them counted, except after both were killed. There 8 of 56 came after their offer's lapse, in two trials. No ride was offered again to a cab whose driver had said no to it. When a driver went home with an offer open, the ride had its next one after 0.04 seconds. Before, it was 36.
-Box 4: three sessions, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
+Box 4: three sessions, one spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
-**V1 fits its cap of four boxes.** Two of the ride's 18 slices are left, with 17 specs, and box 3 built about 22 a session. V1's exit asks for every slice's specs green, so the second session below meets it.
+**V1 fits its cap of four boxes.** One of the ride's 18 slices is left, with 9 specs. V1's exit asks for every slice's specs green, so the second session below meets it.
-1. Decline an offer: a driver says no, and the ride goes to the next cab.
+1. Decline an offer: a driver says no, and the ride goes to the next cab. Met on DATE.
+| 4 | 1 | DATE | One more slice of the ride, Decline an offer, built with its 11 specs green, and ten more in six other slices, one of them in chapter 1: good state 1 |
-| 1, a cab's shift | All seven | Green, 61 specs |
+| 1, a cab's shift | All seven | Green, 62 specs |
-| 2, a ride | Find a free cab, in Fleet | Green, 21 specs |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 30 specs |
+| 2, a ride | Find a free cab, in Fleet | Green, 25 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 33 specs |
-| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 18 specs |
-| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Green, 15 specs |
-| 2, a ride | Decline an offer, in Fleet | Handed off, 11 specs, and ten more in six other slices |
+| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 19 specs |
+| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Green, 16 specs |
+| 2, a ride | Decline an offer, in Fleet | Green, 11 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 24 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-4-pass-1-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

2. `sha256sum` over the 20 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
fe124caf3bb71d9a9727ef183778aed524136de5dd6121255d60085532da2c0a  src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
32ce2dbe56abe130c4007182b21dd6fd95287b7efd42801795894c7fd05d17df  tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
ba0940cfb19a094b1b1bbc2f279af61e40ac2f37cde7814f29aaf1fcf5adaf51  src/CritterCabs.Contracts/Protos/dispatch.proto
3201bcbf298cddfe23839882e98ac89d8bded73437e9625f15641b37afba5bbd  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
8ef09901e0c08ae11c511e0b829b5ca191286bfa767255b90b5bb3f0417431a1  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
d4ec97bdf40ac63d31d91d0d5477a99693720375d84acb7e2069e3dd624845ab  src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
f5afb5ac3e874eba909834e9f9cb03dee7b745fcd04280e496702b0d59fd2b55  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
9e4d435fb03c5c63e2a9b22c59dfa95efe2202cf4ca6dbd251e7336412cbf405  src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
9f906ecfc3d011584600ce6716d11427fe1d73f5a373f6fc2ae20c2a10262031  src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
89966209a38c524d073d97355c0baf73fc46cdd9aadddcdc2dc23d5e6055e48e  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
f69c0602631853ac618388db2b5f302c5fdd724961fecab856bfa080c113b5ba  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
5bb262ed73c2c0159a7381236b53339afbbe393ee3ee3e5eb0fdc20f5d1d6095  tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
edf950634f1abcf3fefef4241302ad75bdc2cefa1e127c5a6d1ba56f47836588  tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
f355cd4693885532f440d2aebed71d9fb3759d1d1beb5a76ecb909c9dc410d94  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
ca8cfb6c2dca08bc6f789dfb8d169c9c0c26ae524889e6f51eb24b6d9e0e3ab7  tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
f1be0edf12694db899bc2f5424ff0d2640462b130a993b6dd8d4887d23507b34  tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
380fa9625f311acba24c7e6cbc1e99ce4c064867c787fa9edf2ed8c43d91de91  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
8dc9ee329f985f525c5173d3033db873b37dea247fd06cac9a92d8f9b306520c  tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
f033442143aeefaedcae0e1ca083e9d1586f3fe1ffe7461fc0ab7ace0b366723  tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
ecdb370d3362e79dc3db33a062c3ef2760f1b563dad676014d3b116b76b3ba08  tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 353`, `failed: 0`, `succeeded: 344` and `skipped: 9`. The 344 are the 62 specs of chapter 1, the 172 of the ride's seventeen slices, and 110 tests, of which four are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `DeclineOffer`, from the first file.
6. All 234 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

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
  does nothing when it comes again after the drop off OK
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
  refuses a cab fleet does not know OK
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a no at the second the time is over OK
  refuses a no to an earlier offer of the same ride OK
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
  refuses an offer the cab does not have OK
  refuses an offer the driver accepted OK
  refuses an offer the driver declined OK
  refuses before dispatch has confirmed OK
  refuses before the pick up OK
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
  takes the next offer right after a no OK
  tells a late cab only that it is too late OK
  tells dispatch nothing of an offer whose time is over OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-4-pass-1.md --base BASE --against HEAD` exits 0. A line for each of the 20 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the slice in which a driver says no, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 4's good state 1. Until now an offer that a driver doesn't want has to lapse, and the customer waits up to 41 seconds for the next cab.
- Decided with this freeze: the entries under "Decline an offer" in `docs/rulings/box-4.md`.
- **How it works.** It takes the same way as a yes:

| Step | Where | What happens |
|---|---|---|
| 1 | Fleet, over HTTP | `POST /cabs/{cabId}/offers/{offerId}/decline` checks the saved cab and the offer's time, and answers 202 or a refusal |
| 2 | The cab | It checks that the offer is still open, records `OfferDeclined`, and sends `SendNo` in the same save. It is free from then on, and remembers the offer as the last one it declined |
| 3 | Fleet, an ordinary handler | It calls Dispatch's `TakeNo`, every 5 seconds until Dispatch has answered. A new field says that the driver said no |
| 4 | Dispatch, over gRPC | It checks the ids and that it knows the ride, saves `TurnDownOffer`, and answers |
| 5 | The ride | It records `OfferTurnedDown`, by "Driver", looks for the next cab at once, and leaves this one out |

- **What a caller gets.**

| Case | Answer |
|---|---|
| The offer is open to this cab, and its time is not over | 202 |
| The same no again, until the driver says no to another offer | 202, and nothing is recorded or sent. If the offer's time is over and the cab has not recorded the first no yet, it is a 409, "This offer is not open to cab 12" |
| The driver has accepted the offer | 409, "Cab 12 has accepted this ride" |
| The offer's time is over, or it is an earlier one, or one that the cab never had | 409, "This offer is not open to cab 12" |
| Fleet doesn't know the cab | 404, "There is no such cab" |
| The address and the command name two cabs, or two offers | 400 |

- **What is worth Erik's look.**
  - **An end of the shift now says no to an open offer,** as Fleet's no and not the driver's. Box 2's pass 5 let the offer lapse, when a cab had no way yet to tell Dispatch. If the driver starts again, the cab can be asked for the same ride.
  - **A late no no longer costs the driver the place in the line.** The review didn't have this one. A driver says no in time to a ride in another zone, the no takes a few seconds to the cab, and Fleet counted that as an offer that nobody answered. So the cab went to the back. A yes had its own exception already.
  - **A no can still come too late in Dispatch,** when a service was away. It then has no effect, as modelled, and the driver may be asked again. That was 8 of 56 noes in the two trials in which both services were killed.
  - **An old answer of Fleet's that names a cab whose driver said no is dropped.** The ride doesn't look again because of it, since the look that followed the no is on its way already.
  - **Thirteen specs more than were modelled,** three of them in this slice and ten in six slices that are built. The ten hold seven rules that the code keeps already, and three that it keeps since this pass.
- **Not chosen:**
  - **An end of the shift that counts as the driver's no.** It would rule the cab out for that ride, also for the next driver in it.
  - **A call of its own for the driver's no.** `TakeNo` does the same with one more field, and an old Fleet that doesn't send it is understood as before.
  - **A list of all the offers that the cab declined,** to answer every repeat with 202. It would grow with each no, and only help a repeat that comes two noes late.
- **Tried with both services as programs of their own,** each with its own database, 30 cabs and 16 rides asked for at once. A driver knew only the cab's screen, looked at it once a second, and said yes, said no or went home. Three in ten noes were sent twice at once, and four in ten again 3 seconds later:

| What was done | Noes answered 202, recorded in Fleet, and taken in Dispatch as the driver's | From the 202 to the ride's next offer, median and most | Shifts that ended with an offer open, and of these the ones that Dispatch heard of in time |
|---|---|---|---|
| One copy of each service | 11, 11 and 11 | 0.04 and 0.09 seconds | 3 and 3 |
| Two copies of each | 18, 18 and 18 | 0.07 and 4.31 seconds | none |
| PostgreSQL killed after three noes, and started again after 8 seconds | 6, 6 and 6 | 0.03 and 0.18 seconds | 1 and 1 |
| Dispatch killed after three noes, and started again after 8 seconds | 10, 10 and 10 | 0.05 and 15.2 seconds | 2 and 2 |
| Both killed after three noes, and started again after 8 seconds | 18, 18 and 16. The other two came after the lapse | 0.03 and 22.6 seconds | 5 and 5 |
| The same again, and longer | 38, 38 and 32. The other six came after the lapse | 0.02 and 24.7 seconds | 10 and 7. The other three came after the lapse |

- **In all of them** no ride was offered again to a cab whose driver had said no to it, every no sent again got a 202 and recorded nothing, no cab was left with a ride that wasn't its own, and nothing went to the dead letters. Some rides were still looking for a cab when their trial ended: 1 of 16 with PostgreSQL killed, 1 with Dispatch killed, and 11 with both killed, after 98 seconds. The last trial ran longer for that reason, and all 16 had a cab after about 190 seconds.
- **On `main`, before this change,** 12 drivers went home with an offer open. Each of the 12 rides waited for the lapse: 35.7 seconds until its next offer, as the median, and 39.7 at most.
- **What the specs and tests don't catch.** Thirty-two faults were put into the code one at a time, and the specs and tests catch all of them. Among them are the four rules about time that the review broke without a red spec. The look-over put in three more, all about the end of a shift, and nothing caught those. The code is right in all three, and they are in `docs/open-items.md`.
- **Tried again by the look-over,** with both services killed, in two trials of 146 seconds: all 53 noes that were answered 202 were recorded in Fleet, the last ones 72 seconds after their 202, and 13 of them came to Dispatch after the lapse. So the share in the table above can be larger.
- **The canvas and all three board files** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the board files, all 243. On the canvas two frames grew, and the row of questions moved down, to make room.
- Not in this pass: the cancel, two copies of Fleet, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run seven times on these files, the last two in two copies side by side: `total: 353`, `failed: 0`, `succeeded: 344` and `skipped: 9` each time, in 49 seconds alone and 69 at most side by side.
  - All three board files were imported again: seven slices with 62 specs, nine with 113 and nine with 68.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **No new gap in a JasperFx product** came up.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 09:13 | `handoff-lint` | This handoff, as a draft, and the 20 files placed or patched from it in a clean clone | Nothing | No findings |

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

## Appendix A — `src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs`

````csharp
using CritterCabs.Fleet.CabShift;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DeclineOffer.
/// </summary>
public record DeclineOffer(Guid CabId, Guid OfferId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DeclineOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferDeclined(Guid CabId, Guid OfferId, Guid RideId, DateTimeOffset DeclinedAt);

/// <summary>
/// Checks a no against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab, which
/// decides. Whether the no is in time goes by Fleet's clock at this moment, as it does for a yes.
/// </summary>
public static class DeclineOfferEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid offerId, DeclineOffer command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.OfferId != offerId) return Refused(400, "The address and the command name two offers");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command, time.GetUtcNow()) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/offers/{offerId}/decline")]
    public static (Accepted, DeclineOffer) Post(DeclineOffer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

## Appendix B — `tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Decline an offer. The driver says no.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("DeclineOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DeclineOffer), Chapter = "Cab ride")]
public class DeclineOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task declines_the_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });
    }

    [Test]
    public async Task takes_a_no_that_gets_to_the_cab_after_the_offer_s_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 33));

        await WhenReceived(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 28)));

        ThenEventsOn<Cab>(Cab12, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 33)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });
    }

    [Test]
    public async Task refuses_once_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_no_at_the_second_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_driver_accepted()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("Cab 12 has accepted this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_cab_does_not_have()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_no_to_an_earlier_offer_of_the_same_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab99, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task leaves_the_next_offer_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 41), Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 12));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task ignores_a_no_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenHandled<DeclineOffer>();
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
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 1 — report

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
