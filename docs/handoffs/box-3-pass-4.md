# Box 3 · pass 4 — Offer the ride to a cab

*Drafted 2026-12-25 in a cloud thread, after pass 3's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-4-offer-the-ride-to-a-cab`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build three slices of the ride, so that their 29 specs pass: Offer the ride to a cab and Let an offer lapse in Dispatch, and Put the offer to the cab in Fleet. After this pass a customer's request makes Dispatch look for a cab and offer it the ride, and the offer reaches the cab. Find a free cab gets two specs more, for a driver's place in the line after a ride in another zone. Marten saves with each event which request and which message caused it.

The other 84 specs of chapter 2 stay pending. No driver can say yes yet, since that is the next session. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place nine files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Four of them are new. The other five are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-4.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Dispatch/Features/CabRide/Ride.cs` | The ride: when it looks for a cab, offers itself, and lets an offer lapse |
| B | `src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs` | New. The end in Dispatch that sends an offer to Fleet |
| C | `src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs` | The check of an offer in the call. The command and the event in it do not change |
| D | `tests/CritterCabs.Dispatch.Specs/FakeFleet.cs` | New. A stand-in for Fleet, for the specs of Dispatch |
| E | `tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs` | The 10 specs of Offer the ride to a cab, as steps |
| F | `tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs` | The 5 specs of Let an offer lapse, as steps |
| G | `tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs` | New. Two messages at once, one that comes twice, and one that can't be saved |
| H | `tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs` | The 14 specs of Put the offer to the cab, as steps |
| I | `tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs` | New. Two end-to-end tests: the offer that crosses, and the ids on events |

**Then patch eighteen files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-4.md | git apply
```

| File | Change |
|---|---|
| `fleet.proto` | The call `OfferRide`, its request and its answer |
| `CabRideModel.cs` of Dispatch and of Fleet | The six new specs, as the import wrote them, with what it loses put back, and two notes |
| `RequestRide.cs` | A request starts the first search, saved together with the ride |
| `Program.cs` of Dispatch | A second try for two messages at once and for a database that is away, the ids on events, and the ride's snapshot left to Wolverine |
| `FleetGrpcService.cs` | The check of a search moves out, and sits beside its handler |
| `FreeCab.cs` | The check of a search, and the place in the line that a ride in another zone no longer costs |
| `Cab.cs` | The cab judges an offer, and remembers its last one |
| `Program.cs` of Fleet | The ids on events |
| `DispatchHost.cs` and `DispatchSpec.cs` | A stand-in for Fleet, a save that fails when a test says so, and a step for the exact second at which a message is due |
| `RequestRideSpecs.cs` | The search that a request starts, and that a repeat of it does not |
| `WithoutFleet.cs` | Three more tests: an offer that doesn't reach Fleet |
| `WholeCompany.cs` | One more test: a ride is offered to a cab, with the settings that the AppHost gives |
| `EveryCall.cs` | Five more tests: an offer that can't be read |
| `FreeCabSpecs.cs` | The two new specs, as steps |
| `Known.cs` of both spec projects | The ids of more cabs and offers |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/fleet.proto b/src/CritterCabs.Contracts/Protos/fleet.proto
index d88eb20..750c323 100644
--- a/src/CritterCabs.Contracts/Protos/fleet.proto
+++ b/src/CritterCabs.Contracts/Protos/fleet.proto
@@ -11,4 +11,7 @@ service FleetCalls {
   // The free cab that comes first for one ride. It only reads, so it can be asked again at any time
   rpc FindFreeCab (CabWanted) returns (CabAnswer);
+
+  // Offers one ride to one cab. The same offer sent again is still one offer, so it can be repeated until it is answered
+  rpc OfferRide (RideOffer) returns (OfferAnswer);
 }
 
@@ -35,2 +38,21 @@ message FoundCab {
   google.protobuf.Timestamp waiting_since = 4;
 }
+
+message RideOffer {
+  // Made by Dispatch, a new one for each offer. It tells a repeat from a second offer of the same ride
+  string offer_id = 1;
+  string ride_id = 2;
+  string cab_id = 3;
+
+  // Where the ride starts. The address comes only once the cab has the ride
+  string zone = 4;
+
+  // The offer is over at this very second
+  google.protobuf.Timestamp holds_until = 5;
+  google.protobuf.Timestamp sent_at = 6;
+}
+
+message OfferAnswer {
+  // Why Fleet did not pass the offer on, such as "Cab 12 has a ride". Not set when it is on its way to the cab
+  optional string refusal = 1;
+}
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 7baa605..ccb2ae4 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -26,5 +26,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("RequestRide/requests a ride", new SpecificationBody
             {
-                Note = "The clock says 08:00:00",
+                Note = "The clock says 08:00:00. Dispatch starts to look for a cab",
                 Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                 Outcomes =
@@ -89,5 +89,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("FindCab/offers the ride to the cab fleet finds", new SpecificationBody
             {
-                Note = "The clock says 08:00:00. Fleet finds cab 12",
+                Note = "The clock says 08:00:00. Fleet finds cab 12. Unless it is answered, the offer lapses at 08:00:36",
                 GivenEvents =
                 [
@@ -200,4 +200,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FindCab/does nothing once a cab has the ride", new SpecificationBody
+            {
+                Note = "The ride handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("FindCab/stops looking when the ride is cancelled", new SpecificationBody
             {
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs b/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
index b791ab5..3fb0db8 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
@@ -22,6 +22,6 @@ public record RideRequested(Guid RideId, string Zone, string Address, DateTimeOf
 
 /// <summary>
-/// Starts the ride's stream itself, so the answer says that the ride is saved, and where to see it. Whoever asks makes the
-/// ride's id. So a request sent again is the same ride, and gets the same answer.
+/// Starts the ride's stream itself, so the answer says that the ride is saved, and where to see it. The search for a cab is
+/// saved with it. Whoever asks makes the ride's id. So a request sent again is the same ride, and gets the same answer.
 /// </summary>
 public static class RequestRideEndpoint
@@ -50,8 +50,12 @@ public static class RequestRideEndpoint
     [RetryNow(typeof(ExistingStreamIdCollisionException), 0)]
     [WolverinePost("/rides")]
-    public static (Created, StartStream<Ride>?) Post(RequestRide command, Ride? ride, TimeProvider time) =>
-        (TypedResults.Created($"/rides/{command.RideId}"), ride is null
-            ? MartenOps.StartStream<Ride>(command.RideId, new RideRequested(command.RideId, command.Zone, command.Address, time.GetUtcNow()))
-            : null);
+    public static (Created, StartStream<Ride>?, FindCab?) Post(RequestRide command, Ride? ride, TimeProvider time)
+    {
+        var created = TypedResults.Created($"/rides/{command.RideId}");
+        if (ride is not null) return (created, null, null);
+
+        var requested = new RideRequested(command.RideId, command.Zone, command.Address, time.GetUtcNow());
+        return (created, MartenOps.StartStream<Ride>(command.RideId, requested), new FindCab(command.RideId));
+    }
 
     private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
diff --git a/src/CritterCabs.Dispatch/Program.cs b/src/CritterCabs.Dispatch/Program.cs
index efe13e3..67faff5 100644
--- a/src/CritterCabs.Dispatch/Program.cs
+++ b/src/CritterCabs.Dispatch/Program.cs
@@ -8,5 +8,7 @@ using JasperFx.Resources;
 using Marten;
 using Microsoft.Extensions.Options;
+using Npgsql;
 using Wolverine;
+using Wolverine.ErrorHandling;
 using Wolverine.Grpc.Client;
 using Wolverine.Http;
@@ -22,9 +24,10 @@ builder.Services.AddMarten(marten =>
     marten.DatabaseSchemaName = "dispatch";
 
-    // Wolverine registers this by itself once the ride handles a message. Until then the endpoint needs it, to know a ride
-    // that was asked for already
-    marten.Projections.Snapshot<Ride>(SnapshotLifecycle.Inline);
+    // CritterWatch links a message to the events it caused by these two, and a request to all of its events, in both services
+    marten.Events.MetadataConfig.CorrelationIdEnabled = true;
+    marten.Events.MetadataConfig.CausationIdEnabled = true;
 
-    // The customer's view is saved together with the ride's events, so it never lags behind the ride
+    // Wolverine keeps the ride's snapshot itself, since the ride is a saga. The customer's view is saved together with the
+    // ride's events, so it never lags behind the ride
     marten.Projections.Add<RideStatusProjection>(ProjectionLifecycle.Inline);
 }).IntegrateWithWolverine();
@@ -40,4 +43,14 @@ builder.Host.UseWolverine(opts =>
     opts.Policies.AutoApplyTransactions();
 
+    // Two messages can reach a ride at the same instant, and only one is saved. The other is handled again, with the ride as it
+    // is then. Without this it would go to the dead letters, and the ride would wait for a cab that nobody looks for
+    opts.OnException<ConcurrencyException>().RetryWithCooldown(
+        TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1));
+
+    // A message that fails since the database is away is handled once it is back, however long that takes. In the dead letters,
+    // the timer of an offer or of a search would leave its ride with no next step
+    opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
+        .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));
+
     opts.ReportToCritterWatch(builder.Configuration);
 });
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index a669f6b..8c1ede2 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -300,4 +300,41 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FreeCab/keeps a cab s place after a no show in another zone", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:30:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:40:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "No-show", ["releasedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
+                ],
+            })
+            .LinksToSpecification("FreeCab/keeps a cab s place after a no to a ride in another zone", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Harbour", ["enteredAt"] = "2027-01-04T07:58:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["declinedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:00:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/sends a cab that can t come to the back", new SpecificationBody
             {
@@ -371,4 +408,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("ReceiveOffer/takes an offer at the second the last one s time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:00",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:00Z", ["offeredAt"] = "2027-01-04T07:59:30Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T07:59:59Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("ReceiveOffer/puts a second offer of the same ride to the cab", new SpecificationBody
             {
@@ -386,4 +438,21 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("ReceiveOffer/takes an offer on a new shift whatever the last one left open", new SpecificationBody
+            {
+                Note = "The clock says 08:00:00",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:20Z", ["offeredAt"] = "2027-01-04T07:59:50Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:59:55Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2e46e-db00-7000-8000-000000000002", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T07:59:58Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("OfferReceived", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("ReceiveOffer/refuses a cab that is not on shift", new SpecificationBody
             {
@@ -452,4 +521,18 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("ReceiveOffer/ignores an offer at the second its time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("ReceiveOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["sentAt"] = "2027-01-04T08:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("ReceiveOffer/ignores an offer that got past the check", new SpecificationBody
             {
diff --git a/src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs b/src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
index 58c6c65..34e5096 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
@@ -1,4 +1,3 @@
 using CritterCabs.Contracts;
-using Grpc.Core;
 using Wolverine.Grpc;
 
@@ -7,19 +6,11 @@ namespace CritterCabs.Fleet.CabRide;
 /// <summary>
 /// Fleet's side of fleet.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
-/// request. A <c>Validate</c> runs before that, and refuses what no handler could read.
+/// request.
 /// </summary>
+/// <remarks>
+/// What no handler could read is refused by a <c>Validate</c> beside the handler, with an <see cref="ArgumentException" />, which
+/// Wolverine answers as InvalidArgument. WolverineFx.Grpc 7.4.2 runs a <c>Validate</c> in this class before every call, whatever
+/// request it is for, so with two calls there can be none here.
+/// </remarks>
 [WolverineGrpcService]
-public abstract class FleetGrpcService : FleetCalls.FleetCallsBase
-{
-    // A zone that this Fleet doesn't know is no fault. No cab is in it, so one comes from another zone
-    public static Status? Validate(CabWanted wanted)
-    {
-        if (wanted.Zone.Length == 0) return Refused("The ride's zone is missing");
-
-        return wanted.SaidNo.Concat(wanted.AskedAlready).FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong
-            ? Refused($"\"{wrong}\" is not a cab's id")
-            : null;
-    }
-
-    private static Status? Refused(string reason) => new Status(StatusCode.InvalidArgument, reason);
-}
+public abstract class FleetGrpcService : FleetCalls.FleetCallsBase;
diff --git a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
index 8727d28..9cca3b2 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
@@ -19,5 +19,5 @@ namespace CritterCabs.Fleet.CabRide;
 public record FreeCab(
     [property: Identity] Guid CabId, int CabNumber, string Zone, DateTimeOffset WaitingSince,
-    bool HasRide = false, DateTimeOffset? HoldsUntil = null)
+    bool HasRide = false, DateTimeOffset? HoldsUntil = null, bool OfferIsElsewhere = false)
 {
     /// <summary>A driver who lets an offer pass goes to the back of the line, from the time the offer was over</summary>
@@ -25,5 +25,8 @@ public record FreeCab(
 
     /// <summary>Free, and at the back of the line</summary>
-    public FreeCab Back(DateTimeOffset now) => this with { WaitingSince = now, HasRide = false, HoldsUntil = null };
+    public FreeCab Back(DateTimeOffset now) => InItsPlace() with { WaitingSince = now };
+
+    /// <summary>Free, with the wait it had before the offer</summary>
+    public FreeCab InItsPlace() => this with { HasRide = false, HoldsUntil = null, OfferIsElsewhere = false };
 }
 
@@ -50,13 +53,18 @@ public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
             _ when cab is null => null,
 
-            // The same zone reported again is no move
-            ZoneEntered x when x.Zone != cab.Zone => cab with { Zone = x.Zone, WaitingSince = now },
+            // The same zone reported again is no move. A cab that drives for a ride does not lose its wait by it, or it would be
+            // last in line when the customer doesn't come
+            ZoneEntered x when x.Zone != cab.Zone =>
+                cab with { Zone = x.Zone, WaitingSince = cab.HasRide || cab.HoldsUntil is not null ? cab.WaitingSince : now },
 
-            OfferReceived x => cab with { HoldsUntil = x.HoldsUntil },
+            OfferReceived x => cab with { HoldsUntil = x.HoldsUntil, OfferIsElsewhere = x.Zone != cab.Zone },
             OfferAccepted => cab with { HasRide = true, HoldsUntil = null },
+
+            // A driver may say no to a ride in another zone and keep the place in the line of this one
+            OfferDeclined when cab.OfferIsElsewhere => cab.InItsPlace(),
             OfferDeclined or CustomerDroppedOff or CabReleased { Reason: "Cab can't come" } => cab.Back(now),
 
             // It lost the ride through no fault of its own
-            CabReleased => cab with { HasRide = false, HoldsUntil = null },
+            CabReleased => cab.InItsPlace(),
             _ => cab
         };
@@ -70,4 +78,13 @@ public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
 public static class CabWantedHandler
 {
+    // A zone that this Fleet doesn't know is no fault. No cab is in it, so one comes from another zone
+    public static void Validate(CabWanted wanted)
+    {
+        if (wanted.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
+
+        if (wanted.SaidNo.Concat(wanted.AskedAlready).FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong)
+            throw new ArgumentException($"\"{wrong}\" is not a cab's id");
+    }
+
     public static async Task<CabAnswer> Handle(CabWanted wanted, IQuerySession session, TimeProvider time, CancellationToken token)
     {
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 7d1c3ac..8f32a8d 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -26,4 +26,10 @@ public class Cab : EventSourcedActor
     public Guid? RideId { get; set; }
 
+    /// <summary>The newest offer the cab has had. It stays after its answer, to know the offer when it comes again</summary>
+    public Guid? OfferId { get; set; }
+
+    /// <summary>Until when that offer holds, as long as nobody has answered it</summary>
+    public DateTimeOffset? OfferHoldsUntil { get; set; }
+
     /// <summary>When the newest position of the open shift was sent. The start gives the first one</summary>
     public DateTimeOffset NewestPositionAt { get; set; }
@@ -54,4 +60,26 @@ public class Cab : EventSourcedActor
             : null;
 
+    // Two offers can both pass the check while the first waits for the cab. So the cab looks again, and ignores the second
+    public OfferReceived? Handle(ReceiveOffer command, TimeProvider time)
+    {
+        var now = time.GetUtcNow();
+        return Ignores(command, now) || WhyNot(command, now) is not null
+            ? null
+            : new OfferReceived(Id, command.OfferId, command.RideId, command.Zone, command.HoldsUntil, now);
+    }
+
+    /// <summary>
+    /// Why the cab can't take an offer now. An offer that it has had, or whose time is over, is no refusal. So the repeat of an
+    /// offer that the driver said yes to does not come back as "Cab 12 has a ride"
+    /// </summary>
+    public string? WhyNot(ReceiveOffer offer, DateTimeOffset now) =>
+        Ignores(offer, now) ? null
+        : ShiftId is null ? $"Cab {CabNumber} is not on shift"
+        : RideId is not null ? $"Cab {CabNumber} has a ride"
+        : OfferHoldsUntil is not null && !OfferTime.IsOver(OfferHoldsUntil, now) ? $"Cab {CabNumber} has another offer"
+        : null;
+
+    private bool Ignores(ReceiveOffer offer, DateTimeOffset now) => OfferId == offer.OfferId || OfferTime.IsOver(offer.HoldsUntil, now);
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
         TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);
@@ -73,7 +101,11 @@ public class Cab : EventSourcedActor
     public void Apply(ZoneEntered e) => NewestPositionAt = e.EnteredAt;
 
-    public void Apply(OfferAccepted e) => RideId = e.RideId;
+    public void Apply(OfferReceived e) => (OfferId, OfferHoldsUntil) = (e.OfferId, e.HoldsUntil);
+
+    public void Apply(OfferAccepted e) => (RideId, OfferHoldsUntil) = (e.RideId, null);
+
+    public void Apply(OfferDeclined _) => OfferHoldsUntil = null;
 
-    public void Apply(CabReleased _) => RideId = null;
+    public void Apply(CabReleased _) => (RideId, OfferHoldsUntil) = (null, null);
 
     public void Apply(CustomerDroppedOff _) => RideId = null;
@@ -82,5 +114,5 @@ public class Cab : EventSourcedActor
     {
         EndedShifts.Add(e.ShiftId);
-        (ShiftId, DriverId) = (null, null);
+        (ShiftId, DriverId, OfferHoldsUntil) = (null, null, null); // An offer ends with its shift
     }
 }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index e029391..ec50da1 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -21,4 +21,8 @@ builder.Services.AddMarten(marten =>
     marten.DatabaseSchemaName = "fleet";
 
+    // CritterWatch links a message to the events it caused by these two, and a request to all of its events, in both services
+    marten.Events.MetadataConfig.CorrelationIdEnabled = true;
+    marten.Events.MetadataConfig.CausationIdEnabled = true;
+
     // Wolverine keeps the cab's snapshot itself, since the cab is an actor
     marten.Projections.Snapshot<Driver>(SnapshotLifecycle.Inline);
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
index 82439de..5af16ed 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
@@ -1,5 +1,8 @@
 using Alba;
 using Bobcat.Runtime;
+using CritterCabs.Contracts;
+using Marten;
 using Microsoft.AspNetCore.Hosting;
+using Microsoft.Extensions.DependencyInjection;
 using Microsoft.Extensions.Logging;
 using Testcontainers.PostgreSql;
@@ -19,4 +22,10 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
     public IAlbaHost Host => _host!;
 
+    /// <summary>Stands in for Fleet, which has specs of its own</summary>
+    public FakeFleet Fleet { get; } = new();
+
+    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
+    public NextSave NextSave { get; } = new();
+
     public async Task InitializeAsync()
     {
@@ -30,4 +39,6 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
                 services.RunWolverineInSoloMode();
                 services.ShareClock();
+                services.AddSingleton<FleetCalls.FleetCallsClient>(Fleet);
+                services.ConfigureMarten(marten => marten.Listeners.Add(NextSave));
             }));
     }
@@ -39,2 +50,18 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
     }
 }
+
+/// <summary>
+/// Lets a save of Marten's fail, as it does when PostgreSQL stops.
+/// </summary>
+public class NextSave : DocumentSessionListenerBase
+{
+    /// <summary>What the next save fails with. None, unless a test says so</summary>
+    public Exception? Fails { get; set; }
+
+    public override Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
+    {
+        var failure = Fails;
+        Fails = null;
+        return failure is null ? Task.CompletedTask : Task.FromException(failure);
+    }
+}
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
index c14b1dd..e0ee9d4 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
@@ -12,6 +12,29 @@ namespace CritterCabs.Dispatch.Specs;
 public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(dispatch.Host)
 {
+    /// <summary>Stands in for Fleet, which has specs of its own</summary>
+    protected FakeFleet Fleet { get; } = dispatch.Fleet;
+
+    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
+    protected NextSave NextSave { get; } = dispatch.NextSave;
+
     [Before(Test)]
-    public Task ForgetTheSpecBefore() => ResetAsync();
+    public Task ForgetTheSpecBefore()
+    {
+        Fleet.Forget();
+        NextSave.Fails = null;
+        return ResetAsync();
+    }
+
+    /// <summary>When a message is due, to the second. The step that comes with Wolverine can't tell 30 seconds from 36</summary>
+    [StepText("{message} is due at {due}")]
+    protected void ThenDue(object message, DateTimeOffset due)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"{message.GetType().Name} is due at {due:HH:mm:ss}");
+        var found = LastAct.Session!.Scheduled.Envelopes().Where(scheduled => message.Equals(scheduled.Message)).ToArray();
+        ScenarioRecorder.RecordCell(new CellResult("due", found.Length == 1 && found[0].ScheduledTime == due ? ResultStatus.success : ResultStatus.failed)
+        {
+            Expected = $"{due:O}", Actual = found.Length == 0 ? "not scheduled" : string.Join(", ", found.Select(scheduled => $"{scheduled.ScheduledTime:O}"))
+        });
+    }
 
     // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
diff --git a/tests/CritterCabs.Dispatch.Specs/Known.cs b/tests/CritterCabs.Dispatch.Specs/Known.cs
index e63ad9f..b3afcc7 100644
--- a/tests/CritterCabs.Dispatch.Specs/Known.cs
+++ b/tests/CritterCabs.Dispatch.Specs/Known.cs
@@ -9,4 +9,7 @@ public static class Known
     public static readonly Guid Ride99 = Guid.Parse("01a2dfb6-5c00-7000-8000-000000000a99");
     public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
+    public static readonly Guid Offer4 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f4");
+    public static readonly Guid Offer7 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f7");
+    public static readonly Guid Cab7 = Guid.Parse("01a2d07a-3680-7000-8000-0000000000c7");
     public static readonly Guid Cab12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c12");
 
diff --git a/tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs b/tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
index d627dad..92cd630 100644
--- a/tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
@@ -21,4 +21,5 @@ public class RequestRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         ThenResponseIs(201);
         ThenEventsOn<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
+        ThenMessageSent(new FindCab(Ride1));
     }
 
@@ -33,4 +34,5 @@ public class RequestRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         ThenResponseIs(201);
         ThenNothingCaused();
+        ThenNoMessageSent<FindCab>();
     }
 
diff --git a/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs b/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
index 2d0ff45..46ec07c 100644
--- a/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
+++ b/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
@@ -45,4 +45,25 @@ public class WithoutFleet(DispatchHost dispatch)
     }
 
+    // It is worth sending only until its time is over. Then the ride lets it lapse
+    [Test]
+    [Arguments(29, true)]
+    [Arguments(30, false)]
+    [Arguments(31, false)]
+    public async Task An_offer_that_does_not_reach_Fleet_is_sent_again_until_its_time_is_over(int second, bool again)
+    {
+        var offer = new SendOffer(Ride1, Offer1, Cab12, "Harbour", Jan(4, 8, 0, 30));
+        using var channel = GrpcChannel.ForAddress("http://127.0.0.1:1"); // Nobody listens there
+
+        var next = await SendOfferHandler.Handle(offer, new FleetCalls.FleetCallsClient(channel), new StoppedAt(Jan(4, 8, 0, second)), NullLogger.Instance, CancellationToken.None);
+
+        await Assert.That(next.Select(message => message is DeliveryMessage<SendOffer> later ? (later.Message, later.Options.ScheduledTime) : default))
+            .IsEquivalentTo(again ? [(offer, Jan(4, 8, 0, second + 2))] : Array.Empty<(SendOffer, DateTimeOffset?)>());
+    }
+
+    private class StoppedAt(DateTimeOffset now) : TimeProvider
+    {
+        public override DateTimeOffset GetUtcNow() => now;
+    }
+
     // It would answer customers, and lose each ride's search to the dead letters
     [Test]
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 65a878a..41ee77d 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -6,4 +6,5 @@ using Aspire.Hosting.Testing;
 using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
+using CritterCabs.Fleet.CabShift;
 using Grpc.Net.Client;
 using TUnit.Core.Interfaces;
@@ -40,4 +41,36 @@ public class WholeCompany(Company company)
     }
 
+    /// <summary>
+    /// The office puts a cab on shift, and Dispatch finds it for a ride, so Dispatch has Fleet's right address. The last of the
+    /// tests here, since the others count on a company with no cab
+    /// </summary>
+    [Test]
+    [DependsOn(nameof(Dispatch_takes_a_ride))]
+    [DependsOn(nameof(Fleet_answers_over_both_its_ports))]
+    public async Task A_ride_is_offered_to_a_cab()
+    {
+        using var fleet = company.App.CreateHttpClient("fleet", "http");
+        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
+        var now = DateTimeOffset.UtcNow;
+        var terminal = Guid.CreateVersion7();
+        var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(12, now)));
+        var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(4, now)));
+        (await fleet.PutAsJsonAsync($"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now))).EnsureSuccessStatusCode();
+
+        // A cab takes its first message some 13 seconds after a start of Fleet. Until then it has no terminal to start a shift with
+        var shift = new StartShift(cab, Guid.CreateVersion7(), driver, terminal, "Harbour", now);
+        await Assert.That(async () => (await fleet.PostAsJsonAsync($"/cabs/{cab}/shifts", shift)).StatusCode)
+            .Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));
+        await Assert.That(async () => (await fleet.GetFromJsonAsync<CabOnShift[]>("/cabs/on-shift"))!.Length)
+            .Eventually(cabs => cabs.IsEqualTo(1), TimeSpan.FromSeconds(10));
+
+        await dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"));
+
+        await Assert.That(async () => (await fleet.GetFromJsonAsync<CabOnShift[]>("/cabs/on-shift"))!.Single().Status)
+            .Eventually(status => status.IsEqualTo("Offer"), TimeSpan.FromSeconds(10));
+    }
+
+    private static async Task<Guid> IdOf(Task<HttpResponseMessage> created) => await (await created).Content.ReadFromJsonAsync<Guid>();
+
     /// <summary>
     /// The console asks each service about the messages it has given up on. It has to have heard from the service to ask, and the
diff --git a/tests/CritterCabs.Fleet.Specs/EveryCall.cs b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
index a826d2a..a7abd42 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
 
@@ -12,8 +13,10 @@ namespace CritterCabs.Fleet.Specs;
 public class EveryCall(FleetHost fleet)
 {
+    private const string Id = "01a2d07a-3680-7000-8000-000000000c12";
+
     [Test]
-    [Arguments("", "01a2d07a-3680-7000-8000-000000000c12", "01a2d07a-3680-7000-8000-000000000c12", "The ride's zone is missing")]
-    [Arguments("Harbour", "12", "01a2d07a-3680-7000-8000-000000000c12", "\"12\" is not a cab's id")]
-    [Arguments("Harbour", "01a2d07a-3680-7000-8000-000000000c12", "", "\"\" is not a cab's id")]
+    [Arguments("", Id, Id, "The ride's zone is missing")]
+    [Arguments("Harbour", "12", Id, "\"12\" is not a cab's id")]
+    [Arguments("Harbour", Id, "", "\"\" is not a cab's id")]
     public async Task A_search_that_can_t_be_read_is_refused(string zone, string saidNo, string askedAlready, string reason)
     {
@@ -25,3 +28,20 @@ public class EveryCall(FleetHost fleet)
         await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
     }
+
+    [Test]
+    [Arguments(Id, "", Id, "Harbour", true, "\"\" is not an id")]
+    [Arguments("f1", Id, Id, "Harbour", true, "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Harbour", true, "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", true, "The ride's zone is missing")]
+    [Arguments(Id, Id, Id, "Harbour", false, "An offer needs both of its times")]
+    public async Task An_offer_that_can_t_be_read_is_refused(string offer, string cab, string ride, string zone, bool holds, string reason)
+    {
+        var now = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow);
+        var wanted = new RideOffer { OfferId = offer, CabId = cab, RideId = ride, Zone = zone, HoldsUntil = holds ? now : null, SentAt = now };
+
+        var refusal = await Assert.That(async () => await fleet.Calls().OfferRideAsync(wanted)).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs b/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
index e8232b1..5752c8d 100644
--- a/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
@@ -318,4 +318,43 @@ public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
     }
 
+    [Test]
+    public async Task keeps_a_cab_s_place_after_a_no_show_in_another_zone()
+    {
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
+            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 30, 10)),
+            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 40)),
+            new CabReleased(Cab12, Ride2, "No-show", Jan(4, 7, 50)));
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
+    [Test]
+    public async Task keeps_a_cab_s_place_after_a_no_to_a_ride_in_another_zone()
+    {
+        await GivenCab(Cab12,
+            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
+            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
+            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
+            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 58, 10)),
+            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)));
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
diff --git a/tests/CritterCabs.Fleet.Specs/Known.cs b/tests/CritterCabs.Fleet.Specs/Known.cs
index bc160d5..52f6bdf 100644
--- a/tests/CritterCabs.Fleet.Specs/Known.cs
+++ b/tests/CritterCabs.Fleet.Specs/Known.cs
@@ -21,4 +21,5 @@ public static class Known
     public static readonly Guid Offer2 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f2");
     public static readonly Guid Offer3 = Guid.Parse("01a2df9a-e4c0-7000-8000-0000000000f3");
+    public static readonly Guid Offer4 = Guid.Parse("01a2dfb6-e8a0-7000-8000-0000000000f4");
     public static readonly Guid TerminalE12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e12");
     public static readonly Guid TerminalE13 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e13");
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-25`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "For the handoffs", "What a spec sees" is replaced. Under "Chapter 2, a ride", the first line and "The ride's snapshot" are replaced, and nine points come in place of "The saga finds a ride that the endpoint started" |
| `docs/state.md` | The first line under "Box" and good state 3 are replaced, the ledger gains a row at its end, and two rows of the slices are replaced |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Three of them are built, Request a ride and See a ride in Dispatch and Find a free cab in Fleet, and their 32 specs pass. The other 109 are pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch can ask Fleet for a free cab by gRPC, but no ride does so yet, so no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Six of them are built, and their 63 specs pass: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 84 are pending. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. The driver can't say yes yet, so each offer lapses, and no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch and puts an offer to it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and looks for a cab until its time is over, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
-- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
+- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded, by the act or by what it led to. A message that records nothing goes unseen there. `ThenNoMessageSent<T>()` sees it. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
-Request a ride, See a ride and Find a free cab are built. The other 15 slices are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Six slices are built: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 12 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **The ride's snapshot.** The endpoint reads it to know a ride that was asked for already. Wolverine registers the snapshot of an event-sourced saga by itself, but only once the saga handles a message. The ride handles none yet, so `Program.cs` registers it. The line does no harm once the ride has a handler, as a trial showed.
-- **The saga finds a ride that the endpoint started.** In a trial the endpoint also sent a `FindCab`, and a handler for it on the ride recorded `NoCabFound`. It found the ride by the message's `RideId` for every one of 60 rides.
+- **The ride's snapshot.** The endpoint reads it to know a ride that was asked for already. Wolverine registers the snapshot of an event-sourced saga by itself, once the saga handles a message.
+- **An offer, as built.** The request saves a first `FindCab` together with the ride. The ride then asks Fleet, and the answer makes the offer. The event, the message to Fleet and the timer of the lapse are saved together. A handler on the ride returns its messages in `OutgoingMessages`, since Wolverine saves anything else that a saga returns as an event.
+- **A ride always has a next step that is saved.** Each search saves the next one, 30 seconds on, together with the question to Fleet. If the ride has an offer by then, that look finds it open and does nothing, and the lapse goes on with the ride. It can't wait for Fleet's answer: when PostgreSQL stops while the question is out, Wolverine 7.4.2 tries for 0.4 seconds to save the answer, then drops it and counts the question as handled. In a trial 13 to 20 of 60 rides were forgotten that way, and none since.
+- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride.
+- **What a ride ignores.** It looks for a cab only while `Looking` is true, which each event of the ride sets. So a second search, a second answer of Fleet's and the timer of an old offer all find that the ride has moved on.
+- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **The cab's end of an offer, as built.** An ordinary handler takes the call, checks the saved cab, and answers a refusal at once. Otherwise it sends `ReceiveOffer` to the cab, and answers when that message is saved, before the cab has acted. The cab then judges the offer again with the same method, `WhyNot`.
+- **A check of a gRPC call** goes beside its handler and throws an `ArgumentException`, which the caller gets as `InvalidArgument`. In the class for the `.proto` file, WolverineFx.Grpc 7.4.2 runs each check before every call. With two calls of different types that doesn't compile.
+- **Which request caused an event.** Marten saves two ids with each event, in both services. The correlation id is the same from the customer's request to the cab's `OfferReceived`. The causation id is the id of the message that made the event, and is empty for one that an endpoint saves itself.
+- **What a spec of a call can't see.** Wolverine 7.4.2 stamps a call with the machine's clock. When the spec's clock is ahead of it, a tracked call ignores all that it caused, so "nothing caused" passes whatever happened. The specs of Put the offer to the cab hand in the request as a message instead, and make the call itself only for the text of a refusal.
+- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. `docs/open-items.md` has the numbers, under Take a cab's no.
+- **When a spec says something is due.** `ThenMessageScheduled` finds a wrong only when the message is due more than a minute too early, so 30 seconds and 36 look the same. `ThenDue` in `DispatchSpec` asks for the exact second.
-Box 3: seven sessions, two spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 14 of the ride's 18 slices.
+Box 3: seven sessions, three spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 14 of the ride's 18 slices.
-3. Offer the ride to a cab, Put the offer to the cab, and Let an offer lapse.
+3. Offer the ride to a cab, Put the offer to the cab, and Let an offer lapse. Met on DATE.
+| 3 | 3 | DATE | Three more slices of the ride, Offer the ride to a cab, Put the offer to the cab and Let an offer lapse, built with their 29 specs green, and two more in Find a free cab: good state 3 |
-| 2, a ride | Find a free cab, in Fleet | Green, 19 specs, and two more handed off |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Handed off, 29 specs |
+| 2, a ride | Find a free cab, in Fleet | Green, 21 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 29 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 31 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-4-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/Known.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/Known.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

2. `sha256sum` over the 27 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
82b386e4f81cd71ec2f60ca8e07de2563217d2d304050fd27533fb721e08015e  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
7a46b600833502228f81c4d58929c5e8a3d1e62abd447de697b9a4144da8196f  src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
29adb758dd9b8b997df76324e57df44cc6a57e903d3c9921fd38ece1af26b464  src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
0c0250cecea60c029bb43d453f5a856e1aa83cd1fed7593623119cae24241039  tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
c69fc4e9037b0220c1d1c8efc3ecf8629e380c958358413c2180a26fa671bc9a  tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
2e3ed505ba075a41fa9ad813403719ccb4facd549855a11b9241a368e8b8eb23  tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
1c004c0ec7a1d94e24ea110217a9fb75052dcb32e0f5fb50b0ed6f0e30069830  tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
351840593348340171275004e62c81c382c2687bfba0ae9babb9ebd177b8aaf5  tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
2d22eb447e6a5be850a95fc64dec591c05092eed73b4cb0c9f58c557229d6a7d  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
16fac2a371a4bad0dad7b140cfd74437c607a14a026729353351ba4a1726544c  src/CritterCabs.Contracts/Protos/fleet.proto
ee7cc667ca3e4ccef06f32f2bfe4b27d2fe826b19960e6822405a169c2e5efcd  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
e85bf1051db48ebdc6257620959999dfd98363cf5f7c42ed0b95c5237a81de7e  src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
f9fa40332805f92ca2ebe126677aecd17d69ea84e7aae0c6aeff7b9eb44198f4  src/CritterCabs.Dispatch/Program.cs
d6c13b207d1c1862187bd5dbcf42231e3e965797fef26533fc0a2459749edfae  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
409edbfe16b004027359ca8af254000bf12f8aac87c4d7f5506439d325458112  src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
bb349c803938883307283c0ac00065332f5e3a72a874d6fc0ed4eedddb131e8e  src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
9b95fdab9cc153a95120bbbd7d99f982bb3b59283c2ec1f697fba455b5a67a23  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
9d12a54a3522ee7a7e8eed82ab45b7975028667b19477f0e92fec6835b269ac8  src/CritterCabs.Fleet/Program.cs
ea1f416662c220d3e2df6ce7bafb519114d935a64fd34c081d9ca696ac97ab52  tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
3e47e7c52b191e9ca18c943670c0227820a2ee13914b34a939fa68843ad87430  tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
4e9d1cd781f2fade61be3d7fb0ad2ee9e95dea23560c6033d0b5cd6daf4df083  tests/CritterCabs.Dispatch.Specs/Known.cs
81c6f7c05822c1a47f26fe44eb994cc0a26a6630dd4dd1d9affe282180f655d1  tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
ae15c8a185d3ba266ed69349b295a92330dbca7a5f31c501ef4f5b3018f7e52a  tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
a26cb16f65feeae635fefd3d662129ddce00cc852670fdefd6268e24a40e7ed0  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
e78f8be97ba51823e4c0ea65df07b1f4225dd8955ccfab810fca00f00a291222  tests/CritterCabs.Fleet.Specs/EveryCall.cs
c0bcf18fe7883676e75111734f61ed49fb866952287cf5dc66fd9cd4b835ecb6  tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
50841e89b798b9cb9b8a8222754db239ded671479e399e51549353adcae1f191  tests/CritterCabs.Fleet.Specs/Known.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 257`, `failed: 0`, `succeeded: 173` and `skipped: 84`. The 173 are the 61 specs of chapter 1, the 63 of the ride's six slices, and 49 tests. Fifteen of the tests are new: five in `EveryCall`, three in `WithoutFleet`, four in `TwiceOrAtOnce`, two in `OfferingARide` and one in `WholeCompany`. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `FindCab`, `LapseOffer` and `ReceiveOffer`, from the first file.
6. All 124 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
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
  gives up after 10 minutes OK
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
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
  leaves a second offer to the same cab alone OK
  leaves out a cab released after its shift OK
  leaves out a cab whose driver said no to this ride OK
  leaves out a cab whose shift ended OK
  leaves out a cab with a ride OK
  leaves out a cab with an open offer OK
  leaves the next cab s offer alone OK
  leaves the next shift alone OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
  lists each cab on shift OK
  looks again when no cab is free OK
  looks for a cab that was not asked yet first OK
  looks in the other zones when the zone is empty OK
  looks in the ride s own zone first OK
  offers it to the next cab after a lapse OK
  offers it to the next cab after a no OK
  offers it to the same cab again when no other is free OK
  offers the ride to the cab fleet finds OK
  onboards a driver OK
  puts a second offer of the same ride to the cab OK
  puts the offer to a free cab OK
  records a new zone OK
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
  refuses a zone dispatch does not know OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses an end while the cab has a ride OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  requests a ride OK
  says nothing of an offer OK
  sends a cab that can t come to the back OK
  sends a cab to the back after a no or a lapse OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
  shows a cab as waiting after a yes OK
  shows a cab with a ride OK
  shows a cancelled ride OK
  shows a completed ride OK
  shows a customer on board OK
  shows a ride that goes on after a cancel OK
  shows a ride under way OK
  shows an offer no more once its time is over OK
  shows an open offer OK
  shows that dispatch is looking for a cab OK
  shows that no cab was found OK
  shows the newest zone OK
  shows which cab is on its way OK
  starts a shift OK
  starts the next shift OK
  stops looking when the ride is cancelled OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-4.md --base BASE --against HEAD` exits 0. A line for each of the 27 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the first slices in which a ride asks for a cab, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 3. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided before this pass, on cards on 2026-12-25: a driver keeps the place in the line after a ride in another zone that came to nothing, events carry the ids of what caused them, the lapse is built now, v1 has no order among customers, and this handoff was mended before its merge so that a database that stops makes Dispatch forget no ride. The other entries under "Offer the ride to a cab, and Put the offer to the cab" in `docs/rulings/box-3.md` are ruled by this freeze.
- **How it works.** The request saves a first search with the ride. Dispatch asks Fleet for a free cab, as pass 2 built it, and saves the next search together with the question. The answer makes the offer, and with it the message to Fleet and the timer of the lapse. Fleet checks the offer against the saved cab, answers, and hands it to the cab, which checks again.

| What happens to the ride | What Dispatch does |
|---|---|
| It is asked for | Looks for a cab at once |
| Fleet finds a cab | Offers it the ride for 30 seconds, and sets the lapse for 36 |
| Fleet finds none, or doesn't answer | Looks again 30 seconds after the last look |
| PostgreSQL is away | Tries the message again every 5 seconds, until it is back |
| The offer doesn't reach Fleet | Sends it again every 2 seconds, until its time is over |
| Fleet refuses the offer | Writes it to the log, and waits for the lapse |
| Nobody answers | Lets the offer lapse, and looks again at once |
| 10 minutes are over | Records "No cab found", and looks no more |
| A search, an answer or a lapse comes twice or too late | Nothing |

| The offer reaches a cab that | Fleet's answer, and what the cab does |
|---|---|
| Is on shift, with no ride and no open offer | On its way. The cab records it |
| Has had this very offer, also after its driver's yes | On its way. The cab does nothing |
| Gets it when its time is over | On its way. The cab does nothing |
| Is off shift, has a ride, has another offer, or is unknown | Refused, with the reason |
| Passed the check, and then got another offer first | On its way. The cab does nothing, and Dispatch lets it lapse |

| What happened to a cab in the line | Its wait then counts from |
|---|---|
| It drove to another zone for a ride, and the customer didn't come | Where it was before. New |
| Its driver said no to a ride in another zone | Where it was before. New |
| It moved to another zone by itself | That moment, as before |
| Its driver said no to a ride in the cab's own zone, or didn't answer | That moment, or the second at which the offer was over, as before |

- **What is worth Erik's look.**
  - **Every ride still ends without a cab.** The cab gets the offer, but nothing lets the driver answer. So each offer lapses, and after 10 minutes the customer reads "No cab found". Accept an offer and Assign the ride are the next session.
  - **When more rides wait than cabs are free, most offers are wasted.** With 30 cabs and a ride every 0.7 seconds, 44 of the first 46 offers got to a cab. After that 18 of 119 did, and each of the others cost its ride 36 seconds. Rides whose time has come look at the same instant, find the same cab, and Fleet refuses all but one. Dispatch only logs that refusal, since Take a cab's no is for box 4. Its smaller half, a no from Fleet, is worth building with the next session. It is in `docs/open-items.md`.
  - **30 and 36 seconds are 5 longer at most.** Wolverine looks every 5 seconds for messages that are due.
  - **Dispatch's `Program.cs` loses a line.** Wolverine registers the ride's snapshot itself, now that the ride handles messages.
  - **A no can leave a ride with two rows of looks,** once a driver can say no. The ride then asks Fleet more often than every 30 seconds while no cab is free, and can still have only one offer. It is in `docs/open-items.md`, for the slices that bring a no.
  - **Six specs more than were modelled.** Two hold the ruling on the place in the line. Two hold the very second at which an offer is over, and one an offer that outlived its shift. The last holds that a ride with a cab looks for no other.
- **Not chosen:**
  - **Calling Fleet from the ride itself.** The ride would be held for as long as Fleet is silent.
  - **Fleet's answer once the cab has recorded the offer.** The call would wait for the cab, up to 5 seconds with two copies of Fleet and 54 after a kill. The lapse covers an offer that the cab then ignores.
  - **Marking the cab as taken when Fleet finds it.** Then a search would record something, and a Dispatch that stops in between would keep a cab from everyone.
  - **The ride as an actor.** A retry does what is needed for two messages at once, and the ride stays the saga that the charter asks for.
  - **Setting the next look only when Fleet found no cab.** This handoff's first text did. When PostgreSQL stops while the question to Fleet is out, Wolverine drops the answer and the ride has no next step. `[Transactional]` on the handler and a retry didn't mend it.
- **Tried with both services as programs of their own,** each with its own database, 30 cabs and 60 rides:

| What was done | Rides with a next step at the end | Dead letters | Offers made, and received by a cab |
|---|---|---|---|
| 60 rides asked for within two seconds | 60 | 0 | 120, 19 |
| A ride every 0.7 seconds | 60 | 0 | 165, 62 |
| Dispatch killed after 39 rides were saved, and started again | 60 | 0 | 163, 19 |
| Fleet down before the first ride, started, killed 20 seconds later and started again | 60 | 0 | 201, 12 |
| Two copies of each service | 60 | 0 | 121, 10 |

- **Tried with PostgreSQL killed as well,** and started again 3 or 10 seconds later: five times with 20 cabs and 60 rides, twice while the rides came in and three times at the first lapse. All 300 rides had a next step at the end. As this handoff first stood, 13 of 60 had none after the first kind of kill, and 23 after the second. Four offers went to the dead letters, three in Dispatch and one in Fleet. Each lapsed, and its ride looked on.
- **In all of them** no offer was recorded twice, for another cab, or while an earlier one was open. Without a kill, a ride got its first offer after 0.02 to 0.05 seconds, as the median, and after 35 at most, when it found no cab at first.
- **The ids on events.** The correlation id is the same from the customer's request to the cab's event in the other service. A test holds it, over a real port.
- **What the specs and tests don't catch.** Fifty-two faults were put into the code one at a time, and the specs and tests catch 47. Four of those got past the first draft of the specs, which was then sharpened. These five are not caught, and the code handles all of them: a search that comes after "No cab found" and records it a second time, an offer that waits longer than 5 seconds for a silent Fleet, a no that leaves the cab's offer open, a mark in a cab's row that stays too long and then changes nothing, and a message that is given up after two tries while PostgreSQL is away. The third is for Decline an offer to hold, and is in `docs/open-items.md`.
- **The canvas and the board files** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 208.
- Not in this pass: a driver's yes or no, a no from Fleet, the cancel, a view for the terminal, an order among customers, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-25, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times on these files, two runs side by side, since the host of Dispatch's specs changes. Every run gave 173 passed, 84 skipped and none failed, in 50.4 to 80.9 seconds.
  - Wolverine's own description of the Event Model has the slices as they are modelled, and as built. It lists more that no one modelled, since each is a handler: the two gRPC calls in Fleet, and `AskForCab`, `FleetAnswered` and `SendOffer` in Dispatch.
  - The changed board files were imported again: nine slices each, with 63 specs and 84.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **Five gaps in Wolverine 7.4.2,** none opened with JasperFx. The first four are drafted for the pile that waits for Erik:
  - A message that an ordinary handler returns is dropped when PostgreSQL is away for more than 0.4 seconds, and the message it handled counts as handled. A ride's next look no longer hangs on that.
  - Two `Validate` methods in one proto-first gRPC class don't compile, though its docs say that each is for its own request. Here they sit beside the handlers.
  - A tracked call is stamped with the machine's clock, and what it causes is ignored when the spec's clock is ahead. "Nothing caused" then passes whatever happened.
  - `ThenMessageScheduled` with a delay passes for 30 seconds in place of 36.
  - `ResetResourceState()` between two tests left the next message without a route. The cause is not known, and a small program doesn't show it. `OfferingARide` clears the messages in another way.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:56, on 2026-12-26 | `handoff-lint` | This handoff, as a draft, and the 27 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's sagas, its scheduled messages, its error handling, its gRPC support or its actors, Marten's projections or event metadata, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Dispatch/Features/CabRide/Ride.cs`

````csharp
using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// One ride, from the customer's request to its end. It is a saga whose state is its own stream of events.
/// </summary>
/// <remarks>
/// A message that comes twice, or too late, finds that the ride has moved on, and changes nothing. A handler returns its
/// messages in <see cref="OutgoingMessages" />, since Wolverine saves anything else as an event.
/// </remarks>
public class Ride : EventSourcedSaga
{
    /// <summary>How long a driver has to answer an offer</summary>
    public static readonly TimeSpan OfferHolds = TimeSpan.FromSeconds(30);

    /// <summary>How much longer Dispatch waits, for a yes that was given in time and is still on its way</summary>
    public static readonly TimeSpan LateYes = TimeSpan.FromSeconds(6);

    /// <summary>When Dispatch looks again, if the ride has no offer by then</summary>
    public static readonly TimeSpan NextLook = TimeSpan.FromSeconds(30);

    /// <summary>How long after the request Dispatch looks no more</summary>
    public static readonly TimeSpan LongestSearch = TimeSpan.FromMinutes(10);

    public Guid Id { get; set; }
    public string Zone { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTimeOffset RequestedAt { get; set; }

    /// <summary>The ride needs a cab, and no offer is open</summary>
    public bool Looking { get; set; }

    /// <summary>The offer that is open</summary>
    public RideOffered? Offer { get; set; }

    /// <summary>The cabs that had an offer of this ride. They are asked again only when no other is free</summary>
    public HashSet<Guid> AskedAlready { get; set; } = [];

    /// <summary>The cabs whose own driver said no. They are not asked again</summary>
    public HashSet<Guid> SaidNo { get; set; } = [];

    public (NoCabFound?, OutgoingMessages) Handle(FindCab _, TimeProvider time)
    {
        if (!Looking) return (null, []);

        var now = time.GetUtcNow();
        if (now - RequestedAt >= LongestSearch) return (new NoCabFound(Id, now), []);

        // The next look is saved together with the question. The answer can get lost, and nobody else would look then
        var next = new OutgoingMessages { new AskForCab(Id, Zone, [.. SaidNo], [.. AskedAlready]) };
        next.Schedule(new FindCab(Id), now + NextLook);
        return (null, next);
    }

    public (RideOffered?, OutgoingMessages) Handle(FleetAnswered answer, TimeProvider time)
    {
        var next = new OutgoingMessages();
        if (!Looking) return (null, next);

        var now = time.GetUtcNow();
        if (answer.Cab is not { } cab) return (null, next);

        var offer = new RideOffered(Id, Guid.CreateVersion7(), cab.CabId, cab.CabNumber, now + OfferHolds);
        next.Add(new SendOffer(Id, offer.OfferId, offer.CabId, Zone, offer.HoldsUntil));
        next.Schedule(new LapseOffer(Id, offer.OfferId), offer.HoldsUntil + LateYes);
        return (offer, next);
    }

    // The timer of an offer runs on after its answer. So it names its offer, and an answered one is no longer open
    public (OfferLapsed?, OutgoingMessages) Handle(LapseOffer command, TimeProvider time) =>
        Offer is { } offer && offer.OfferId == command.OfferId
            ? (new OfferLapsed(Id, offer.OfferId, offer.CabId, time.GetUtcNow()), [new FindCab(Id)])
            : (null, []);

    public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);

    public void Apply(RideOffered e)
    {
        AskedAlready.Add(e.CabId);
        (Looking, Offer) = (false, e);
    }

    public void Apply(OfferLapsed _) => LookAgain();

    public void Apply(OfferTurnedDown e)
    {
        if (e.TurnedDownBy == "Driver") SaidNo.Add(e.CabId);
        LookAgain();
    }

    public void Apply(RideAssigned _) => StopLooking();

    public void Apply(RideCancelled _) => StopLooking();

    public void Apply(NoCabFound _) => StopLooking();

    private void LookAgain() => (Looking, Offer) = (true, null);

    private void StopLooking() => (Looking, Offer) = (false, null);
}
````

## Appendix B — `src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs`

````csharp
using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Sends an offer to Fleet, which passes it on to the cab. The ride hands it to an ordinary handler, as it does a search.
/// </summary>
public record SendOffer(Guid RideId, Guid OfferId, Guid CabId, string Zone, DateTimeOffset HoldsUntil);

public static class SendOfferHandler
{
    /// <summary>When an offer that didn't reach Fleet is sent again</summary>
    public static readonly TimeSpan NextTry = TimeSpan.FromSeconds(2);

    // An offer is worth sending only until its time is over. Then the ride lets it lapse, and looks for a cab again. It does
    // so too when Fleet refuses the offer, or when the cab ignores it
    public static async Task<OutgoingMessages> Handle(
        SendOffer offer, FleetCalls.FleetCallsClient fleet, TimeProvider time, ILogger logger, CancellationToken token)
    {
        var next = new OutgoingMessages();
        var now = time.GetUtcNow();
        if (offer.HoldsUntil <= now) return next;

        try
        {
            var answer = await fleet.OfferRideAsync(new RideOffer
            {
                OfferId = offer.OfferId.ToString(),
                RideId = offer.RideId.ToString(),
                CabId = offer.CabId.ToString(),
                Zone = offer.Zone,
                HoldsUntil = offer.HoldsUntil.ToTimestamp(),
                SentAt = now.ToTimestamp()
            }, deadline: DateTime.UtcNow + AskForCabHandler.LongestWait, cancellationToken: token);

            if (answer.HasRefusal) logger.LogInformation("Fleet refused the offer of ride {RideId}: {Refusal}", offer.RideId, answer.Refusal);
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            // It may have got there all the same. Fleet knows a repeat by the offer's id
            logger.LogWarning(e, "The offer of ride {RideId} did not reach Fleet", offer.RideId);
            next.Schedule(offer, now + NextTry);
        }

        return next;
    }
}
````

## Appendix C — `src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using Marten;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ReceiveOffer.
/// </summary>
public record ReceiveOffer(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset SentAt);

/// <summary>
/// emitted by ReceiveOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferReceived(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset OfferedAt);

/// <summary>
/// Checks an offer against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The answer goes out once that message is saved, and does not wait for the cab.
/// </summary>
public static class RideOfferHandler
{
    public static void Validate(RideOffer offer)
    {
        if (new[] { offer.CabId, offer.OfferId, offer.RideId }.FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong)
            throw new ArgumentException($"\"{wrong}\" is not an id");

        if (offer.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
        if (offer.HoldsUntil is null || offer.SentAt is null) throw new ArgumentException("An offer needs both of its times");
    }

    public static async Task<(OfferAnswer, ReceiveOffer?)> Handle(RideOffer offer, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var command = new ReceiveOffer(Guid.Parse(offer.CabId), Guid.Parse(offer.OfferId), Guid.Parse(offer.RideId),
            offer.Zone, offer.HoldsUntil.ToDateTimeOffset(), offer.SentAt.ToDateTimeOffset());

        return await session.LoadAsync<Cab>(command.CabId, token) switch
        {
            null => (Refused("There is no such cab"), null),
            var cab when cab.WhyNot(command, time.GetUtcNow()) is { } reason => (Refused(reason), null),
            _ => (new OfferAnswer(), command)
        };
    }

    private static OfferAnswer Refused(string reason) => new() { Refusal = reason };
}
````

## Appendix D — `tests/CritterCabs.Dispatch.Specs/FakeFleet.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Fleet as Dispatch sees it: it says which cab is free, and takes each offer. The tests that run both services hold that the
/// real one hears the same calls.
/// </summary>
public class FakeFleet : FleetCalls.FleetCallsClient
{
    /// <summary>The cab that is free. None, unless a spec says so</summary>
    public FoundCab? FreeCab { get; set; }

    public List<CabWanted> Searches { get; } = [];
    public List<RideOffer> Offers { get; } = [];

    public void Forget()
    {
        FreeCab = null;
        Searches.Clear();
        Offers.Clear();
    }

    public override AsyncUnaryCall<CabAnswer> FindFreeCabAsync(CabWanted request, CallOptions options)
    {
        Searches.Add(request);
        return Answer(new CabAnswer { Cab = FreeCab });
    }

    public override AsyncUnaryCall<OfferAnswer> OfferRideAsync(RideOffer request, CallOptions options)
    {
        Offers.Add(request);
        return Answer(new OfferAnswer());
    }

    private static AsyncUnaryCall<T> Answer<T>(T answer) =>
        new(Task.FromResult(answer), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
}
````

## Appendix E — `tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Offer the ride to a cab. Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free
// it looks again in 30 seconds. After 10 minutes it looks no more.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("FindCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FindCab), Chapter = "Cab ride")]
public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task offers_the_ride_to_the_cab_fleet_finds()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 0, 30));
    }

    [Test]
    public async Task offers_it_to_the_next_cab_after_a_no()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenDispatchNames(saidNo: [Cab12], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 0, 41));
    }

    [Test]
    public async Task offers_it_to_the_next_cab_after_a_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 1, 6));
    }

    [Test]
    public async Task offers_it_to_the_same_cab_again_when_no_other_is_free()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 6));
    }

    [Test]
    public async Task can_ask_a_cab_again_after_fleet_refused()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 41));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 11));
    }

    // Fleet that does not answer has no cab free either. WithoutFleet holds that
    [Test]
    public async Task looks_again_when_no_cab_is_free()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenReceived(new FindCab(Ride1));

        ThenNothingCaused();
        ThenDue(new FindCab(Ride1), Jan(4, 8, 0, 30));
    }

    [Test]
    public async Task gives_up_after_10_minutes()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 10));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenEventsOn<Ride>(Ride1, new NoCabFound(Ride1, Jan(4, 8, 10)));
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_while_an_offer_is_open()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_once_a_cab_has_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 41));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task stops_looking_when_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [StepText("Fleet finds cab {number}")]
    private void GivenFleetFinds(Guid cab, int number)
    {
        using var step = ScenarioRecorder.Step("Given", $"Fleet finds cab {number}");
        Fleet.FreeCab = new FoundCab { CabId = cab.ToString(), CabNumber = number, Zone = "Harbour", WaitingSince = Jan(4, 6, 0).ToTimestamp() };
    }

    [StepText("Dispatch asks Fleet {times} times")]
    private void ThenDispatchAsks(int times)
    {
        using var step = ScenarioRecorder.Step("Then", $"Dispatch asks Fleet {times} times");
        Check("times", times, Fleet.Searches.Count);
    }

    [StepText("Dispatch names the cabs that said no, and the ones it asked already")]
    private void ThenDispatchNames(Guid[] saidNo, Guid[] askedAlready)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch names the cabs that said no, and the ones it asked already");
        Check("said no", string.Join(", ", saidNo), string.Join(", ", Fleet.Searches.Single().SaidNo));
        Check("asked already", string.Join(", ", askedAlready), string.Join(", ", Fleet.Searches.Single().AskedAlready));
    }

    // Dispatch makes the offer's id. So the spec takes it from the event, and looks for it in the offer and in its timer
    private async Task ThenTheRideIsOffered(Guid cab, int number, DateTimeOffset until)
    {
        ThenEventsOn<Ride>(Ride1, Expect.Value(new RideOffered(Ride1, Guid.Empty, cab, number, until)).Ignoring(offered => offered.OfferId));

        var offer = await NewOfferIdAsync();
        ThenMessageSent(new SendOffer(Ride1, offer, cab, "Harbour", until));
        ThenDue(new LapseOffer(Ride1, offer), until.AddSeconds(6));
        ThenDue(new FindCab(Ride1), until); // It finds the offer open. Without one it is what goes on with the ride
        ThenFleetGets(new RideOffer
        {
            OfferId = offer.ToString(), RideId = Ride1.ToString(), CabId = cab.ToString(), Zone = "Harbour",
            HoldsUntil = until.ToTimestamp(), SentAt = until.AddSeconds(-30).ToTimestamp()
        });
    }

    [StepText("Fleet gets the offer")]
    private void ThenFleetGets(RideOffer offer)
    {
        using var step = ScenarioRecorder.Step("Then", "Fleet gets the offer");
        Check("offer", offer, Fleet.Offers.Count == 1 ? Fleet.Offers[0] : null);
    }

    private async Task<Guid> NewOfferIdAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        var id = (await session.Events.FetchStreamAsync(Ride1)).Select(e => e.Data).OfType<RideOffered>().Last().OfferId;

        using var step = ScenarioRecorder.Step("Then", "the offer has an id of its own");
        Check("new id", true, id != Guid.Empty && id != Offer1 && id != Ride1);
        return id;
    }

    private static void Check<T>(string name, T expected, T? actual) => ScenarioRecorder.RecordCell(
        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });
}
````

## Appendix F — `tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Let an offer lapse. Nobody answered in 30 seconds. Dispatch waits 6 more, for a yes that is still on its way, and
// then looks for a cab again.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("LapseOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(LapseOffer), Chapter = "Cab ride")]
public class LapseOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task lets_the_offer_lapse_after_36_seconds()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenEventsOn<Ride>(Ride1, new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        ThenMessageSent(new FindCab(Ride1));
    }

    [Test]
    public async Task does_nothing_once_the_ride_is_assigned()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_the_next_cab_s_offer_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 0, 41)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_a_second_offer_to_the_same_cab_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 1)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 0, 32)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_once_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }
}
````

## Appendix G — `tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs`

````csharp
using CritterCabs.Dispatch.CabRide;
using Marten.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine.Runtime;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What a ride does with two messages at the same instant, with one message twice, and with one that can't be saved. No slice
/// says so, so these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    // Only one of the two is saved. The other is handled again, with the ride as it is then
    [Test]
    public async Task A_lapse_loses_to_a_cancellation()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        WhileActingOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 36)));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNotDeadLettered<LapseOffer>();
        ThenNothingCaused();
    }

    // Or a second cab would come to the same door
    [Test]
    public async Task An_answer_of_Fleet_s_that_comes_twice_makes_one_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 1));

        await WhenReceived(new FleetAnswered(Ride1, new CabFound(Cab7, 7)));

        ThenHandled<FleetAnswered>();
        ThenNothingCaused();
    }

    // In the dead letters, the timer would leave its ride with an open offer for ever
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task A_lapse_waits_for_a_database_that_is_away(bool marten)
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        var away = new NpgsqlException("Exception while reading from stream", new EndOfStreamException());
        NextSave.Fails = marten ? new MartenCommandException(new NpgsqlCommand(), away) : away;

        // Not with a step: that would wait until the message is handled
        var runtime = AlbaHost.Services.GetRequiredService<IWolverineRuntime>();
        await new MessageBus(runtime).PublishAsync(new LapseOffer(Ride1, Offer1));

        await Assert.That(async () => await CountAsync()).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(5));

        async Task<(int Waiting, int Dead)> CountAsync()
        {
            var counts = await runtime.Storage.Admin.FetchCountsAsync();
            return (counts.Scheduled, counts.DeadLetter);
        }
    }
}
````

## Appendix H — `tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Put the offer to the cab. Dispatch's offer reaches the cab, which holds it until its time is over.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ReceiveOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReceiveOffer), Chapter = "Cab ride")]
public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    private RideOffer? _request;

    [Test]
    public async Task puts_the_offer_to_a_free_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task takes_an_offer_once_the_last_one_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task takes_an_offer_at_the_second_the_last_one_s_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0), Jan(4, 7, 59, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 7, 59, 59)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task puts_a_second_offer_of_the_same_ride_to_the_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenOffered(new ReceiveOffer(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
    }

    [Test]
    public async Task takes_an_offer_on_a_new_shift_whatever_the_last_one_left_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 59, 55)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(4, 7, 59, 58)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task refuses_a_cab_that_is_not_on_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 is not on shift");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_that_has_a_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 59, 10)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 has a ride");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_that_has_another_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 has another offer");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab99, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("There is no such cab");
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_an_offer_whose_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 1));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_an_offer_at_the_second_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_an_offer_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 29), Jan(4, 7, 59, 59)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenReceived(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_when_it_comes_again_after_the_yes()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 15));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
    }

    // The request that a call of Dispatch's brings. The act is not the call itself, since Wolverine 7.4.2 stamps a call with the
    // machine's clock and not the spec's, and then takes all it causes for older than the act
    private Task WhenOffered(ReceiveOffer offer) => WhenReceived(_request = new RideOffer
    {
        OfferId = offer.OfferId.ToString(), RideId = offer.RideId.ToString(), CabId = offer.CabId.ToString(), Zone = offer.Zone,
        HoldsUntil = offer.HoldsUntil.ToTimestamp(), SentAt = offer.SentAt.ToTimestamp()
    });

    // The call itself, with the same offer. Only for a refusal, since an offer that is not refused goes on to the cab
    [StepText("Fleet refuses the offer: {reason}")]
    private async Task ThenFleetRefuses(string reason)
    {
        using var step = ScenarioRecorder.Step("Then", $"Fleet refuses the offer: {reason}");
        var actual = (await Calls.OfferRideAsync(_request)).Refusal;
        ScenarioRecorder.RecordCell(new CellResult("reason", actual == reason ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = reason, Actual = actual
        });
    }
}
````

## Appendix I — `tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs`

````csharp
using System.Net.Http.Json;
using Alba;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Runtime;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A customer's request in Dispatch ends as an offer in a cab of Fleet. What each side does with it is held by the specs of the
/// two slices. Here it is what crosses.
/// </summary>
[ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
[NotInParallel]
public class OfferingARide(BothServices services)
{
    private readonly Guid _ride = Guid.CreateVersion7();
    private readonly Guid _cab = Guid.CreateVersion7();
    private IEvent[] _dispatch = [];
    private IEvent[] _fleet = [];

    [Before(Test)]
    public async Task RequestARide()
    {
        await Fleet.Advanced.ResetAllData();
        await using var session = Fleet.LightweightSession();
        session.Events.StartStream<Cab>(_cab,
            new CabCommissioned(_cab, 12, DateTimeOffset.UtcNow),
            new ShiftStarted(_cab, 12, Guid.CreateVersion7(), Guid.CreateVersion7(), 4, "Harbour", DateTimeOffset.UtcNow));
        await session.SaveChangesAsync();

        using var dispatch = services.Dispatch.GetTestClient();
        (await dispatch.PostAsJsonAsync("/rides", new RequestRide(_ride, "Harbour", "1 Quay Street"))).EnsureSuccessStatusCode();

        await Assert.That(async () => (_fleet = await EventsAsync(Fleet, _cab)).Length).Eventually(events => events.IsEqualTo(3), TimeSpan.FromSeconds(20));
        _dispatch = await EventsAsync(Dispatch, _ride);
    }

    // Its messages, that is. Or the ride would look for a cab again while another test asks Fleet
    [After(Test)]
    public Task ForgetTheRide() => services.Dispatch.Services.GetRequiredService<IWolverineRuntime>().Storage.Admin.ClearAllAsync();

    [Test]
    public async Task The_cab_gets_the_offer_that_Dispatch_made()
    {
        var made = (RideOffered)_dispatch.Last().Data;
        var received = (OfferReceived)_fleet.Last().Data;

        await Assert.That(made).IsEqualTo(new RideOffered(_ride, made.OfferId, _cab, 12, made.HoldsUntil));
        await Assert.That(received).IsEqualTo(new OfferReceived(_cab, made.OfferId, _ride, "Harbour", received.HoldsUntil, received.OfferedAt));
        await Assert.That(received.HoldsUntil).IsEqualTo(made.HoldsUntil).Within(TimeSpan.FromMilliseconds(1));
    }

    [Test]
    public async Task Every_event_says_which_request_it_belongs_to_and_which_message_caused_it()
    {
        var offered = _dispatch.Last();
        var received = _fleet.Last();

        await Assert.That(offered.CorrelationId).IsNotNullOrEmpty();
        await Assert.That(new[] { _dispatch.First().CorrelationId, received.CorrelationId }).IsEquivalentTo([offered.CorrelationId, offered.CorrelationId]);
        await Assert.That(offered.CausationId).IsNotNullOrEmpty();
        await Assert.That(received.CausationId).IsNotNullOrEmpty().And.IsNotEqualTo(offered.CausationId);
    }

    private IDocumentStore Dispatch => services.Dispatch.Services.GetRequiredService<IDocumentStore>();
    private IDocumentStore Fleet => services.Fleet.Services.GetRequiredService<IDocumentStore>();

    private static async Task<IEvent[]> EventsAsync(IDocumentStore store, Guid stream)
    {
        await using var session = store.QuerySession();
        return [.. await session.Events.FetchStreamAsync(stream)];
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-4-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 4 — report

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
