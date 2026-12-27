# Box 3 · pass 5 — Accept an offer

*Drafted 2026-12-26 in a cloud thread, after pass 4's merge, mended the same day after a look-over, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-5-accept-an-offer`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build five slices of the ride, so that their 38 specs pass: Accept an offer, Confirm the ride to the cab and Release a cab in Fleet, and Assign the ride and Take a cab's no in Dispatch. After this pass a driver can say yes to an offer. Dispatch then gives the cab the ride and the customer's address, or releases the cab when the yes came too late. A cab that can't take an offer says so at once, and the ride looks on. Offer the ride to a cab gets one spec more. Fleet's messages wait when PostgreSQL is away, as Dispatch's do. In both services one that Wolverine stopped after a minute is tried again too, and a message in Dispatch that loses four times is tried again every 5 seconds.

The other 50 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-5-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place twelve files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Seven of them are new. The other five are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-5.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Contracts/Protos/dispatch.proto` | New. The two calls from Fleet to Dispatch: a cab's yes and a cab's no |
| B | `src/CritterCabs.ServiceDefaults/Calls.cs` | New. What each service does to call the other: its address, its client, and a message that is sent until it arrives |
| C | `src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs` | New. The class from which Wolverine makes the end that takes them |
| D | `tests/CritterCabs.Dispatch.Specs/EveryCall.cs` | New. A yes and a no that can't be read |
| E | `tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs` | The 9 specs of Assign the ride, as steps |
| F | `tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs` | The 6 specs of Take a cab's no, as steps |
| G | `tests/CritterCabs.Fleet.Specs/FakeDispatch.cs` | New. A stand-in for Dispatch, for the specs of Fleet |
| H | `tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs` | New. A yes when Dispatch doesn't answer, when it can't be saved, and when Fleet stops |
| I | `tests/CritterCabs.Fleet.Specs/NextRide.cs` | New. A cab that keeps nothing of its last ride |
| J | `tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs` | The 11 specs of Accept an offer, as steps |
| K | `tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs` | The 4 specs of Confirm the ride to the cab, as steps |
| L | `tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs` | The 8 specs of Release a cab, as steps |

**Then patch thirty-three files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-5.md | git apply
```

| File | Change |
|---|---|
| `Program.cs` of the AppHost | Each service has a port for gRPC, and gets the other's address |
| `fleet.proto` | The calls `ConfirmRide` and `ReleaseCab` |
| `CabRideModel.cs` of Dispatch and of Fleet | The five new specs, as the import wrote them, with what it loses put back, a field on `FindCab`, and a note |
| `Ride.cs` | The ride answers a yes and a no, and ignores a look that follows an older offer |
| `AssignRide.cs`, `TurnDownOffer.cs` | The ends in Dispatch that take a cab's yes and no. The first also tells the cab |
| `FindCab.cs`, `AskForCab.cs`, `SendOffer.cs` | The offer that a look follows, the shared wait, and a refusal in Fleet's answer that counts as a no |
| `Program.cs` of Dispatch | Later tries for two messages at once and for a message that was stopped, saved messages that nobody handles, and its own gRPC calls |
| `AcceptOffer.cs`, `ConfirmRide.cs`, `ReleaseCab.cs`, `ReceiveOffer.cs` | The endpoint for a yes, the ends in Fleet that take Dispatch's word, and the calls that bring a yes and a no to Dispatch |
| `Cab.cs` | The cab takes a yes, a confirmation and a release, and says no itself |
| `Program.cs` of Fleet | Saved messages, a database that is away, a message that was stopped, and the calls to Dispatch |
| `CritterCabs.ServiceDefaults.csproj` | `WolverineFx.Grpc`, which is pinned already, for `Calls.cs` |
| `DispatchHost.cs`, `DispatchSpec.cs`, `FakeFleet.cs`, `FleetHost.cs`, `FleetSpec.cs` | The stand-in for the other service, a save that loses or fails when a test says so, and steps for what the other service hears |
| `FindCabSpecs.cs`, `LapseOfferSpecs.cs`, `ReceiveOfferSpecs.cs` | The new spec, the offer that a look follows, and the no of the cab |
| `TwiceOrAtOnce.cs`, `WithoutFleet.cs` | New tests: a yes that loses four times, or once after PostgreSQL was away, a message that was stopped, a refusal that is a no, and what is sent until it arrives |
| `EveryCall.cs` and `EveryEndpoint.cs` of Fleet | New tests: calls and a yes that can't be read |
| `BothServices.cs`, `OfferingARide.cs`, `WholeCompany.cs` | Fleet reaches Dispatch too, and a yes is followed to the confirmed cab, also with the settings that the AppHost gives |

```patch
diff --git a/src/CritterCabs.AppHost/Program.cs b/src/CritterCabs.AppHost/Program.cs
index 5bd1890..467230f 100644
--- a/src/CritterCabs.AppHost/Program.cs
+++ b/src/CritterCabs.AppHost/Program.cs
@@ -9,13 +9,10 @@ var postgres = builder.AddPostgres("postgres").WithImageTag("19.0");
 var console = Service("critterwatch", "Console", "CritterWatch").AsCritterWatch();
 
-// Without TLS, a port takes gRPC only when it speaks nothing but HTTP/2. So Fleet has two, one for each
-var fleet = Service("fleet", "Fleet", "Fleet").WithHttpEndpoint(name: "grpc");
-fleet
-    .WithEnvironment("Kestrel__Endpoints__Http__Url", $"http://localhost:{fleet.GetEndpoint("http").Property(EndpointProperty.TargetPort)}")
-    .WithEnvironment("Kestrel__Endpoints__Grpc__Url", $"http://localhost:{fleet.GetEndpoint("grpc").Property(EndpointProperty.TargetPort)}")
-    .WithEnvironment("Kestrel__Endpoints__Grpc__Protocols", "Http2");
+// Each calls the other. The addresses are known before either runs, so neither waits for the other
+var fleet = Service("fleet", "Fleet", "Fleet").WithGrpcPort();
+var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithGrpcPort();
+fleet.WithEnvironment("Services__Dispatch", dispatch.GetEndpoint("grpc"));
+dispatch.WithEnvironment("Services__Fleet", fleet.GetEndpoint("grpc"));
 ReportsToConsole(fleet);
-
-var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithEnvironment("Services__Fleet", fleet.GetEndpoint("grpc"));
 ReportsToConsole(dispatch);
 
@@ -40,2 +37,12 @@ void ReportsToConsole(IResourceBuilder<DotnetProjectResource> service) => servic
     .WithEnvironment("CritterWatch__Console", console.GetEndpoint("http"))
     .WithEnvironment("CritterWatch__Service", service.GetEndpoint("http"));
+
+static class Ports
+{
+    // Without TLS, a port takes gRPC only when it speaks nothing but HTTP/2. So a service that is called has two, one for each
+    public static IResourceBuilder<DotnetProjectResource> WithGrpcPort(this IResourceBuilder<DotnetProjectResource> service) => service
+        .WithHttpEndpoint(name: "grpc")
+        .WithEnvironment("Kestrel__Endpoints__Http__Url", $"http://localhost:{service.GetEndpoint("http").Property(EndpointProperty.TargetPort)}")
+        .WithEnvironment("Kestrel__Endpoints__Grpc__Url", $"http://localhost:{service.GetEndpoint("grpc").Property(EndpointProperty.TargetPort)}")
+        .WithEnvironment("Kestrel__Endpoints__Grpc__Protocols", "Http2");
+}
diff --git a/src/CritterCabs.Contracts/Protos/fleet.proto b/src/CritterCabs.Contracts/Protos/fleet.proto
index 750c323..72b4a59 100644
--- a/src/CritterCabs.Contracts/Protos/fleet.proto
+++ b/src/CritterCabs.Contracts/Protos/fleet.proto
@@ -3,9 +3,10 @@ syntax = "proto3";
 package crittercabs;
 
+import "google/protobuf/empty.proto";
 import "google/protobuf/timestamp.proto";
 
 option csharp_namespace = "CritterCabs.Contracts";
 
-// What Dispatch asks of Fleet. An id is a GUID, written as text
+// What Dispatch asks of Fleet, and tells it. An id is a GUID, written as text
 service FleetCalls {
   // The free cab that comes first for one ride. It only reads, so it can be asked again at any time
@@ -14,4 +15,11 @@ service FleetCalls {
   // Offers one ride to one cab. The same offer sent again is still one offer, so it can be repeated until it is answered
   rpc OfferRide (RideOffer) returns (OfferAnswer);
+
+  // The ride is the cab's own, and this is where its customer waits. Each of these two is answered once it is saved, and changes
+  // nothing the second time, so it is sent until it is answered. A cab that Fleet doesn't know is answered with NOT_FOUND
+  rpc ConfirmRide (RideConfirmation) returns (google.protobuf.Empty);
+
+  // The ride is not the cab's, or no longer. An offer that is still open is taken back
+  rpc ReleaseCab (CabRelease) returns (google.protobuf.Empty);
 }
 
@@ -57,2 +65,22 @@ message OfferAnswer {
   optional string refusal = 1;
 }
+
+message RideConfirmation {
+  string cab_id = 1;
+  string offer_id = 2;
+  string ride_id = 3;
+  string address = 4;
+  google.protobuf.Timestamp sent_at = 5;
+}
+
+message CabRelease {
+  string cab_id = 1;
+
+  // Only this offer is over. A second one of the same ride to the same cab stays
+  string offer_id = 2;
+  string ride_id = 3;
+
+  // Such as "Too late" or "Customer cancelled"
+  string reason = 4;
+  google.protobuf.Timestamp sent_at = 5;
+}
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs b/src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
index ce34e1d..d2199ef 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
 
 namespace CritterCabs.Dispatch.CabRide;
@@ -20,7 +21,4 @@ public record CabFound(Guid CabId, int CabNumber);
 public static class AskForCabHandler
 {
-    // Fleet answers in milliseconds. The ride looks again after 30 seconds, so there is no point in a long wait
-    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);
-
     public static async Task<FleetAnswered> Handle(AskForCab ask, FleetCalls.FleetCallsClient fleet, ILogger logger, CancellationToken token)
     {
@@ -32,5 +30,5 @@ public static class AskForCabHandler
         try
         {
-            var answer = await fleet.FindFreeCabAsync(wanted, deadline: DateTime.UtcNow + LongestWait, cancellationToken: token);
+            var answer = await fleet.FindFreeCabAsync(wanted, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
             return new FleetAnswered(ask.RideId, answer.Cab is { } cab ? new CabFound(Guid.Parse(cab.CabId), cab.CabNumber) : null);
         }
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs b/src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
index 6fdaa18..a11d398 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
@@ -1,9 +1,7 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
+using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
+using Google.Protobuf.WellKnownTypes;
+using Marten;
+using Wolverine.Runtime.Handlers;
 
 namespace CritterCabs.Dispatch.CabRide;
@@ -19,2 +17,58 @@ public record AssignRide(Guid RideId, Guid OfferId, Guid CabId);
 /// </summary>
 public record RideAssigned(Guid RideId, Guid CabId, int CabNumber, DateTimeOffset AssignedAt);
+
+/// <summary>
+/// Sends a cab's yes on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
+/// ride.
+/// </summary>
+public static class CabYesHandler
+{
+    public static void Validate(CabYes yes) => Calls.CheckIds(yes.RideId, yes.OfferId, yes.CabId);
+
+    public static async Task<(Empty, AssignRide)> Handle(CabYes yes, IDocumentSession session, CancellationToken token)
+    {
+        var command = new AssignRide(Guid.Parse(yes.RideId), Guid.Parse(yes.OfferId), Guid.Parse(yes.CabId));
+
+        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
+        return (new Empty(), command);
+    }
+}
+
+/// <summary>
+/// Tells the cab that the ride is its own, and where the customer waits.
+/// </summary>
+public record SendConfirmation(Guid RideId, Guid OfferId, Guid CabId, string Address);
+
+/// <summary>
+/// Tells the cab that the ride is not its own, or no longer.
+/// </summary>
+public record SendRelease(Guid RideId, Guid OfferId, Guid CabId, string Reason);
+
+/// <summary>
+/// Brings Dispatch's word to Fleet. The ride hands it to an ordinary handler, as it does an offer.
+/// </summary>
+public static class TellCabHandler
+{
+    // The cab waits for this, and nobody sends it again. So it has no last second, as an offer has
+    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();
+
+    public static async Task Handle(SendConfirmation message, FleetCalls.FleetCallsClient fleet, TimeProvider time, CancellationToken token) =>
+        await fleet.ConfirmRideAsync(new RideConfirmation
+        {
+            CabId = message.CabId.ToString(),
+            OfferId = message.OfferId.ToString(),
+            RideId = message.RideId.ToString(),
+            Address = message.Address,
+            SentAt = time.GetUtcNow().ToTimestamp()
+        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
+
+    public static async Task Handle(SendRelease message, FleetCalls.FleetCallsClient fleet, TimeProvider time, CancellationToken token) =>
+        await fleet.ReleaseCabAsync(new CabRelease
+        {
+            CabId = message.CabId.ToString(),
+            OfferId = message.OfferId.ToString(),
+            RideId = message.RideId.ToString(),
+            Reason = message.Reason,
+            SentAt = time.GetUtcNow().ToTimestamp()
+        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
+}
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index ccb2ae4..437ba8b 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -109,5 +109,5 @@ public class CabRideModel : EventModelDefinition
                     new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Driver", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                 ],
-                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                 Outcomes =
                 [
@@ -124,5 +124,5 @@ public class CabRideModel : EventModelDefinition
                     new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                 ],
-                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                 Outcomes =
                 [
@@ -139,5 +139,5 @@ public class CabRideModel : EventModelDefinition
                     new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
                 ],
-                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                 Outcomes =
                 [
@@ -154,5 +154,5 @@ public class CabRideModel : EventModelDefinition
                     new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                 ],
-                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                 Outcomes =
                 [
@@ -209,5 +209,5 @@ public class CabRideModel : EventModelDefinition
                     new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
                 ],
-                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["after"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
                 Outcomes =
                 [
@@ -229,4 +229,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("FindCab/ignores a look planned before the last offer", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30. The ride handles it and records nothing, and it is no refusal. The look that follows the offer goes on with the ride",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("OfferTurnedDown") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["turnedDownBy"] = "Fleet", ["turnedDownAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("FindCab", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free it looks again in 30 seconds. After 10 minutes it looks no more.");
 
@@ -330,4 +345,22 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("AssignRide/tells a late cab only that it is too late", new SpecificationBody
+            {
+                Note = "The ride records nothing, and Dispatch releases cab 12: Too late. That the other cab can't come is not about cab 12",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("OfferLapsed") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["lapsedAt"] = "2027-01-04T08:00:36Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-e8a0-7000-8000-0000000000f7", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["holdsUntil"] = "2027-01-04T08:01:06Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["assignedAt"] = "2027-01-04T08:00:46Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Cab can't come", ["cancelledAt"] = "2027-01-04T08:02:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("AssignRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("AssignRide/does nothing the second time", new SpecificationBody
             {
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs b/src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
index 6ba8699..6f0a770 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
@@ -1,10 +1,2 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
-
 namespace CritterCabs.Dispatch.CabRide;
 
@@ -12,5 +4,9 @@ namespace CritterCabs.Dispatch.CabRide;
 /// the command of FindCab.
 /// </summary>
-public record FindCab(Guid RideId);
+/// <param name="After">
+/// The ride's last offer when this look was planned, or none before the first. Each look plans the next, so a look that is planned
+/// before an offer is out of date after it. Otherwise each no would leave the ride with one more row of looks
+/// </param>
+public record FindCab(Guid RideId, Guid? After = null);
 
 /// <summary>
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
index d7457a8..536484e 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
@@ -32,7 +32,16 @@ public class Ride : EventSourcedSaga
     public bool Looking { get; set; }
 
+    /// <summary>The newest offer, open or not</summary>
+    public Guid? LastOffer { get; set; }
+
     /// <summary>The offer that is open</summary>
     public RideOffered? Offer { get; set; }
 
+    /// <summary>The offer that the ride's cab said yes to</summary>
+    public Guid? AssignedOffer { get; set; }
+
+    /// <summary>Why the ride was cancelled, if no cab had it yet</summary>
+    public string? Cancelled { get; set; }
+
     /// <summary>The cabs that had an offer of this ride. They are asked again only when no other is free</summary>
     public HashSet<Guid> AskedAlready { get; set; } = [];
@@ -41,7 +50,7 @@ public class Ride : EventSourcedSaga
     public HashSet<Guid> SaidNo { get; set; } = [];
 
-    public (NoCabFound?, OutgoingMessages) Handle(FindCab _, TimeProvider time)
+    public (NoCabFound?, OutgoingMessages) Handle(FindCab command, TimeProvider time)
     {
-        if (!Looking) return (null, []);
+        if (!Looking || command.After != LastOffer) return (null, []);
 
         var now = time.GetUtcNow();
@@ -50,5 +59,5 @@ public class Ride : EventSourcedSaga
         // The next look is saved together with the question. The answer can get lost, and nobody else would look then
         var next = new OutgoingMessages { new AskForCab(Id, Zone, [.. SaidNo], [.. AskedAlready]) };
-        next.Schedule(new FindCab(Id), now + NextLook);
+        next.Schedule(new FindCab(Id, LastOffer), now + NextLook);
         return (null, next);
     }
@@ -71,5 +80,18 @@ public class Ride : EventSourcedSaga
     public (OfferLapsed?, OutgoingMessages) Handle(LapseOffer command, TimeProvider time) =>
         Offer is { } offer && offer.OfferId == command.OfferId
-            ? (new OfferLapsed(Id, offer.OfferId, offer.CabId, time.GetUtcNow()), [new FindCab(Id)])
+            ? (new OfferLapsed(Id, offer.OfferId, offer.CabId, time.GetUtcNow()), [new FindCab(Id, offer.OfferId)])
+            : (null, []);
+
+    // Every yes is answered, or its cab would wait for ever. Only the ride's own cab is told nothing, when its yes comes again
+    public (RideAssigned?, OutgoingMessages) Handle(AssignRide command, TimeProvider time) =>
+        Offer is { } offer && offer.OfferId == command.OfferId
+            ? (new RideAssigned(Id, offer.CabId, offer.CabNumber, time.GetUtcNow()), [new SendConfirmation(Id, offer.OfferId, offer.CabId, Address)])
+        : AssignedOffer == command.OfferId ? (null, [])
+        : (null, [new SendRelease(Id, command.OfferId, command.CabId, Cancelled ?? "Too late")]);
+
+    // A no can come after the lapse, or twice. Then its offer is no longer open
+    public (OfferTurnedDown?, OutgoingMessages) Handle(TurnDownOffer command, TimeProvider time) =>
+        Offer is { } offer && offer.OfferId == command.OfferId
+            ? (new OfferTurnedDown(Id, offer.OfferId, offer.CabId, command.TurnedDownBy, time.GetUtcNow()), [new FindCab(Id, offer.OfferId)])
             : (null, []);
 
@@ -79,5 +101,5 @@ public class Ride : EventSourcedSaga
     {
         AskedAlready.Add(e.CabId);
-        (Looking, Offer) = (false, e);
+        (Looking, Offer, LastOffer) = (false, e, e.OfferId);
     }
 
@@ -90,7 +112,16 @@ public class Ride : EventSourcedSaga
     }
 
-    public void Apply(RideAssigned _) => StopLooking();
+    public void Apply(RideAssigned _)
+    {
+        AssignedOffer = Offer?.OfferId;
+        StopLooking();
+    }
 
-    public void Apply(RideCancelled _) => StopLooking();
+    // The reason is about the ride's own cab when there was one, such as "Cab can't come". Any other cab's yes is only too late
+    public void Apply(RideCancelled e)
+    {
+        if (AssignedOffer is null) Cancelled = e.Reason;
+        StopLooking();
+    }
 
     public void Apply(NoCabFound _) => StopLooking();
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs b/src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
index 5198ae8..d641ec8 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
 using Google.Protobuf.WellKnownTypes;
 using Wolverine;
@@ -16,5 +17,5 @@ public static class SendOfferHandler
 
     // An offer is worth sending only until its time is over. Then the ride lets it lapse, and looks for a cab again. It does
-    // so too when Fleet refuses the offer, or when the cab ignores it
+    // so too when the cab ignores it
     public static async Task<OutgoingMessages> Handle(
         SendOffer offer, FleetCalls.FleetCallsClient fleet, TimeProvider time, ILogger logger, CancellationToken token)
@@ -34,7 +35,11 @@ public static class SendOfferHandler
                 HoldsUntil = offer.HoldsUntil.ToTimestamp(),
                 SentAt = now.ToTimestamp()
-            }, deadline: DateTime.UtcNow + AskForCabHandler.LongestWait, cancellationToken: token);
+            }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
 
-            if (answer.HasRefusal) logger.LogInformation("Fleet refused the offer of ride {RideId}: {Refusal}", offer.RideId, answer.Refusal);
+            if (answer.HasRefusal)
+            {
+                logger.LogInformation("Fleet refused the offer of ride {RideId}: {Refusal}", offer.RideId, answer.Refusal);
+                next.Add(new TurnDownOffer(offer.RideId, offer.OfferId, offer.CabId, "Fleet"));
+            }
         }
         catch (Exception e) when (!token.IsCancellationRequested)
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs b/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
index 256477c..c1bec98 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
@@ -1,9 +1,6 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
+using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
+using Google.Protobuf.WellKnownTypes;
+using Marten;
 
 namespace CritterCabs.Dispatch.CabRide;
@@ -18,2 +15,18 @@ public record TurnDownOffer(Guid RideId, Guid OfferId, Guid CabId, string Turned
 /// </summary>
 public record OfferTurnedDown(Guid RideId, Guid OfferId, Guid CabId, string TurnedDownBy, DateTimeOffset TurnedDownAt);
+
+/// <summary>
+/// Sends a cab's no on to the ride, as the yes in <see cref="CabYesHandler" />.
+/// </summary>
+public static class CabNoHandler
+{
+    public static void Validate(CabNo no) => Calls.CheckIds(no.RideId, no.OfferId, no.CabId);
+
+    public static async Task<(Empty, TurnDownOffer)> Handle(CabNo no, IDocumentSession session, CancellationToken token)
+    {
+        var command = new TurnDownOffer(Guid.Parse(no.RideId), Guid.Parse(no.OfferId), Guid.Parse(no.CabId), "Fleet");
+
+        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
+        return (new Empty(), command);
+    }
+}
diff --git a/src/CritterCabs.Dispatch/Program.cs b/src/CritterCabs.Dispatch/Program.cs
index 67faff5..dcbea6c 100644
--- a/src/CritterCabs.Dispatch/Program.cs
+++ b/src/CritterCabs.Dispatch/Program.cs
@@ -2,14 +2,12 @@ using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
 using CritterCabs.ServiceDefaults;
-using Grpc.Net.ClientFactory;
 using JasperFx;
 using JasperFx.Events.Projections;
 using JasperFx.Resources;
 using Marten;
-using Microsoft.Extensions.Options;
 using Npgsql;
 using Wolverine;
 using Wolverine.ErrorHandling;
-using Wolverine.Grpc.Client;
+using Wolverine.Grpc;
 using Wolverine.Http;
 using Wolverine.Marten;
@@ -40,15 +38,23 @@ builder.Host.UseWolverine(opts =>
     opts.Policies.UseDurableLocalQueues();
 
+    // PostgreSQL can stop between saving a message and saying so. Nobody handles that message then, until it is this old. The
+    // default is an hour. One that waits its turn, or takes long, is not touched
+    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);
+
     // A handler's work and the messages it sends are saved together
     opts.Policies.AutoApplyTransactions();
 
     // Two messages can reach a ride at the same instant, and only one is saved. The other is handled again, with the ride as it
-    // is then. Without this it would go to the dead letters, and the ride would wait for a cab that nobody looks for
+    // is then. Without this it would go to the dead letters, and the ride would wait for a cab that nobody looks for. In a crowd
+    // it can lose each of the first four tries, so it is tried again every 5 seconds. A try that failed for another reason counts too
     opts.OnException<ConcurrencyException>().RetryWithCooldown(
-        TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1));
+        TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1))
+        .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(5));
 
     // A message that fails since the database is away is handled once it is back, however long that takes. In the dead letters,
-    // the timer of an offer or of a search would leave its ride with no next step
+    // the timer of an offer or of a search would leave its ride with no next step. So is one that Wolverine stopped after a minute,
+    // as it does with a message that the PC slept through
     opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
+        .Or<OperationCanceledException>()
         .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));
 
@@ -56,20 +62,11 @@ builder.Host.UseWolverine(opts =>
 });
 
-// The client that asks Fleet. The address is read here and not with the first call, or Dispatch would start without one and
-// lose each ride's search to the dead letters
-var fleet = new Uri(builder.Configuration["Services:Fleet"]
-                    ?? throw new InvalidOperationException("Dispatch needs Fleet's address, named Services:Fleet"));
-builder.Services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(client => client.Address = fleet);
-
-// WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the first.
-// This one is made for each handler. It goes once Wolverine does that itself (spikes/06-proto-contracts/FINDINGS.md)
-var fleetCalls = typeof(FleetCalls.FleetCallsClient).FullName!;
-builder.Services.Configure<GrpcClientFactoryOptions>(fleetCalls, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
-    InterceptorScope.Client,
-    services => new WolverineGrpcClientPropagationInterceptor(
-        services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), fleetCalls))));
-
 builder.Services.AddWolverineHttp();
 
+// Dispatch and Fleet call each other by gRPC
+builder.Services.AddGrpc();
+builder.Services.AddWolverineGrpc();
+builder.AddCallsTo<FleetCalls.FleetCallsClient>("Fleet");
+
 // A command that leaves a field out is refused, and not read as an empty id
 builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);
@@ -80,4 +77,5 @@ var app = builder.Build();
 app.MapWolverineEndpoints();
 app.MapDefaultEndpoints();
+app.MapWolverineGrpcServices();
 return await app.RunJasperFxCommands(args);
 
diff --git a/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
index 2587d75..cf0cd14 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
@@ -1,9 +1,10 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
+using CritterCabs.Contracts;
+using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
+using Marten;
+using Microsoft.AspNetCore.Http.HttpResults;
+using Microsoft.AspNetCore.Mvc;
+using Wolverine.Http;
+using Wolverine.Runtime.Handlers;
 
 namespace CritterCabs.Fleet.CabRide;
@@ -19,2 +20,47 @@ public record AcceptOffer(Guid CabId, Guid OfferId, DateTimeOffset SentAt);
 /// </summary>
 public record OfferAccepted(Guid CabId, Guid OfferId, Guid RideId, DateTimeOffset AcceptedAt);
+
+/// <summary>
+/// Checks a yes against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab, which
+/// decides. Whether the yes is in time goes by Fleet's clock at this moment, and never by the time that the terminal gave.
+/// </summary>
+public static class AcceptOfferEndpoint
+{
+    public static async Task<ProblemDetails> ValidateAsync(
+        Guid cabId, Guid offerId, AcceptOffer command, IQuerySession session, TimeProvider time, CancellationToken token)
+    {
+        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
+        if (command.OfferId != offerId) return Refused(400, "The address and the command name two offers");
+        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");
+
+        // A yes that comes again is no refusal. The cab ignores it
+        return cab.HasRideBy(offerId) || cab.HasOpen(offerId) && !OfferTime.IsOver(cab.OfferHoldsUntil, time.GetUtcNow())
+            ? WolverineContinue.NoProblems
+            : Refused(409, $"This offer is not open to cab {cab.CabNumber}");
+    }
+
+    [WolverinePost("/cabs/{cabId}/offers/{offerId}/accept")]
+    public static (Accepted, AcceptOffer) Post(AcceptOffer command) => (TypedResults.Accepted((string?)null), command);
+
+    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
+}
+
+/// <summary>
+/// Tells Dispatch that a driver said yes. The cab hands it to an ordinary handler, so nothing waits for Dispatch with the cab in
+/// its hands.
+/// </summary>
+public record SendYes(Guid RideId, Guid OfferId, Guid CabId);
+
+public static class SendYesHandler
+{
+    // Dispatch answers every yes, and the cab has the ride until it does
+    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();
+
+    public static async Task Handle(SendYes yes, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
+        await dispatch.TakeYesAsync(new CabYes
+        {
+            RideId = yes.RideId.ToString(),
+            OfferId = yes.OfferId.ToString(),
+            CabId = yes.CabId.ToString()
+        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
+}
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 8c1ede2..1e77ca5 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -537,5 +537,5 @@ public class CabRideModel : EventModelDefinition
             .LinksToSpecification("ReceiveOffer/ignores an offer that got past the check", new SpecificationBody
             {
-                Note = "The clock says 08:00:00. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
+                Note = "The clock says 08:00:00. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal. Dispatch is told, and looks for the next cab at once",
                 GivenEvents =
                 [
@@ -736,4 +736,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("AcceptOffer/takes a yes that gets to the cab after the offer s time", new SpecificationBody
+            {
+                Note = "The clock says 08:00:33. Fleet took the call in time, and the message reaches the cab itself. Dispatch is told",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:28Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("OfferAccepted", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:33Z" }) with { Stream = "Cab" },
+                ],
+            })
             .LinksToSpecification("AcceptOffer/refuses once the time is over", new SpecificationBody
             {
@@ -751,4 +766,19 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("AcceptOffer/refuses a yes at the second the time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30. The sent time does not count",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
+                ],
+            })
             .LinksToSpecification("AcceptOffer/refuses an offer the cab does not have", new SpecificationBody
             {
@@ -780,4 +810,20 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("AcceptOffer/refuses a yes after the end of the shift", new SpecificationBody
+            {
+                Note = "The clock says 08:00:10",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T08:00:05Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/offers/{offerId}/accept", "AcceptOffer", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["sentAt"] = "2027-01-04T08:00:10Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("This offer is not open to cab 12"),
+                ],
+            })
             .LinksToSpecification("AcceptOffer/refuses a yes to an earlier offer of the same ride", new SpecificationBody
             {
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs b/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
index a1a2be2..2d2bf54 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
@@ -1,9 +1,7 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
+using CritterCabs.Contracts;
+using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
+using Google.Protobuf.WellKnownTypes;
+using Marten;
 
 namespace CritterCabs.Fleet.CabRide;
@@ -19,2 +17,25 @@ public record ConfirmRide(Guid CabId, Guid OfferId, Guid RideId, string Address,
 /// </summary>
 public record RideConfirmed(Guid CabId, Guid RideId, string Address, DateTimeOffset ConfirmedAt);
+
+/// <summary>
+/// Sends Dispatch's word on to the cab, which decides. The call is answered once that message is saved, and does not wait for
+/// the cab.
+/// </summary>
+public static class RideConfirmationHandler
+{
+    public static void Validate(RideConfirmation confirmation)
+    {
+        Calls.CheckIds(confirmation.CabId, confirmation.OfferId, confirmation.RideId);
+        if (confirmation.Address.Length == 0) throw new ArgumentException("The ride's address is missing");
+        if (confirmation.SentAt is null) throw new ArgumentException("The sent time is missing");
+    }
+
+    public static async Task<(Empty, ConfirmRide)> Handle(RideConfirmation confirmation, IDocumentSession session, CancellationToken token)
+    {
+        var command = new ConfirmRide(Guid.Parse(confirmation.CabId), Guid.Parse(confirmation.OfferId),
+            Guid.Parse(confirmation.RideId), confirmation.Address, confirmation.SentAt.ToDateTimeOffset());
+
+        if (!await session.CheckExistsAsync<Cab>(command.CabId, token)) throw new KeyNotFoundException("There is no such cab");
+        return (new Empty(), command);
+    }
+}
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
index 9a3641d..9385136 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
@@ -1,5 +1,7 @@
 using CritterCabs.Contracts;
 using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
 using Marten;
+using Wolverine.Runtime.Handlers;
 
 namespace CritterCabs.Fleet.CabRide;
@@ -24,7 +26,5 @@ public static class RideOfferHandler
     public static void Validate(RideOffer offer)
     {
-        if (new[] { offer.CabId, offer.OfferId, offer.RideId }.FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong)
-            throw new ArgumentException($"\"{wrong}\" is not an id");
-
+        Calls.CheckIds(offer.CabId, offer.OfferId, offer.RideId);
         if (offer.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
         if (offer.HoldsUntil is null || offer.SentAt is null) throw new ArgumentException("An offer needs both of its times");
@@ -46,2 +46,20 @@ public static class RideOfferHandler
     private static OfferAnswer Refused(string reason) => new() { Refusal = reason };
 }
+
+/// <summary>
+/// Tells Dispatch that a cab could not take an offer. No driver has seen it.
+/// </summary>
+public record SendNo(Guid RideId, Guid OfferId, Guid CabId);
+
+public static class SendNoHandler
+{
+    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();
+
+    public static async Task Handle(SendNo no, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
+        await dispatch.TakeNoAsync(new CabNo
+        {
+            RideId = no.RideId.ToString(),
+            OfferId = no.OfferId.ToString(),
+            CabId = no.CabId.ToString()
+        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
+}
diff --git a/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs b/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
index 8d96fd6..d6a02fb 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
@@ -1,9 +1,7 @@
-// Imported from an event model by `critterstack import-event-model`.
-//
-// A stub has only the fields the model names, typed from what it declares or from its
-// example values, plus an Id where the model names no identity. Add the rest as the
-// behaviour takes shape. Nothing regenerates this file, so your edits are safe.
-
-using System;
+using CritterCabs.Contracts;
+using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
+using Google.Protobuf.WellKnownTypes;
+using Marten;
 
 namespace CritterCabs.Fleet.CabRide;
@@ -19,2 +17,25 @@ public record ReleaseCab(Guid CabId, Guid OfferId, Guid RideId, string Reason, D
 /// </summary>
 public record CabReleased(Guid CabId, Guid RideId, string Reason, DateTimeOffset ReleasedAt);
+
+/// <summary>
+/// Sends Dispatch's word on to the cab, which decides. The call is answered once that message is saved, and does not wait for
+/// the cab.
+/// </summary>
+public static class CabReleaseHandler
+{
+    public static void Validate(CabRelease release)
+    {
+        Calls.CheckIds(release.CabId, release.OfferId, release.RideId);
+        if (release.Reason.Length == 0) throw new ArgumentException("The reason is missing");
+        if (release.SentAt is null) throw new ArgumentException("The sent time is missing");
+    }
+
+    public static async Task<(Empty, ReleaseCab)> Handle(CabRelease release, IDocumentSession session, CancellationToken token)
+    {
+        var command = new ReleaseCab(Guid.Parse(release.CabId), Guid.Parse(release.OfferId),
+            Guid.Parse(release.RideId), release.Reason, release.SentAt.ToDateTimeOffset());
+
+        if (!await session.CheckExistsAsync<Cab>(command.CabId, token)) throw new KeyNotFoundException("There is no such cab");
+        return (new Empty(), command);
+    }
+}
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 8f32a8d..0f03f59 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -26,7 +26,16 @@ public class Cab : EventSourcedActor
     public Guid? RideId { get; set; }
 
+    /// <summary>Dispatch has confirmed that ride. Until then the yes is only a claim</summary>
+    public bool Confirmed { get; set; }
+
+    /// <summary>The customer of that ride is in the cab</summary>
+    public bool OnBoard { get; set; }
+
     /// <summary>The newest offer the cab has had. It stays after its answer, to know the offer when it comes again</summary>
     public Guid? OfferId { get; set; }
 
+    /// <summary>The ride that offer is for. The cab has it only once its driver says yes</summary>
+    public Guid? OfferedRideId { get; set; }
+
     /// <summary>Until when that offer holds, as long as nobody has answered it</summary>
     public DateTimeOffset? OfferHoldsUntil { get; set; }
@@ -60,11 +69,12 @@ public class Cab : EventSourcedActor
             : null;
 
-    // Two offers can both pass the check while the first waits for the cab. So the cab looks again, and ignores the second
-    public OfferReceived? Handle(ReceiveOffer command, TimeProvider time)
+    // Two offers can both pass the check while the first waits for the cab. So the cab looks again, and says no to the second.
+    // Without that no, its ride would wait 36 seconds for the lapse
+    public (OfferReceived?, OutgoingMessages) Handle(ReceiveOffer command, TimeProvider time)
     {
         var now = time.GetUtcNow();
-        return Ignores(command, now) || WhyNot(command, now) is not null
-            ? null
-            : new OfferReceived(Id, command.OfferId, command.RideId, command.Zone, command.HoldsUntil, now);
+        return Ignores(command, now) ? (null, [])
+            : WhyNot(command, now) is not null ? (null, [new SendNo(command.RideId, command.OfferId, Id)])
+            : (new OfferReceived(Id, command.OfferId, command.RideId, command.Zone, command.HoldsUntil, now), []);
     }
 
@@ -82,4 +92,28 @@ public class Cab : EventSourcedActor
     private bool Ignores(ReceiveOffer offer, DateTimeOffset now) => OfferId == offer.OfferId || OfferTime.IsOver(offer.HoldsUntil, now);
 
+    // The endpoint has judged the time, by Fleet's clock, and the yes can take 5 seconds more to get here. So the cab looks only
+    // whether the offer is still open. It has told Dispatch once the yes is recorded, and not before
+    public (OfferAccepted?, OutgoingMessages) Handle(AcceptOffer command, TimeProvider time) =>
+        HasOpen(command.OfferId)
+            ? (new OfferAccepted(Id, command.OfferId, OfferedRideId!.Value, time.GetUtcNow()), [new SendYes(OfferedRideId.Value, command.OfferId, Id)])
+            : (null, []);
+
+    /// <summary>The offer is the cab's newest, and nobody has answered it. Its time can be over</summary>
+    public bool HasOpen(Guid offerId) => OfferId == offerId && OfferHoldsUntil is not null;
+
+    /// <summary>The cab has a ride by a yes to this offer</summary>
+    public bool HasRideBy(Guid offerId) => OfferId == offerId && RideId is not null;
+
+    public RideConfirmed? Handle(ConfirmRide command, TimeProvider time) =>
+        HasRideBy(command.OfferId) && !Confirmed
+            ? new RideConfirmed(Id, command.RideId, command.Address, time.GetUtcNow())
+            : null;
+
+    // A customer who is on board has a ride, whatever Dispatch thought when it sent this
+    public CabReleased? Handle(ReleaseCab command, TimeProvider time) =>
+        HasOpen(command.OfferId) || HasRideBy(command.OfferId) && !OnBoard
+            ? new CabReleased(Id, command.RideId, command.Reason, time.GetUtcNow())
+            : null;
+
     public TerminalInstalled? Handle(InstallTerminal command) =>
         TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);
@@ -101,5 +135,5 @@ public class Cab : EventSourcedActor
     public void Apply(ZoneEntered e) => NewestPositionAt = e.EnteredAt;
 
-    public void Apply(OfferReceived e) => (OfferId, OfferHoldsUntil) = (e.OfferId, e.HoldsUntil);
+    public void Apply(OfferReceived e) => (OfferId, OfferedRideId, OfferHoldsUntil) = (e.OfferId, e.RideId, e.HoldsUntil);
 
     public void Apply(OfferAccepted e) => (RideId, OfferHoldsUntil) = (e.RideId, null);
@@ -107,7 +141,11 @@ public class Cab : EventSourcedActor
     public void Apply(OfferDeclined _) => OfferHoldsUntil = null;
 
-    public void Apply(CabReleased _) => (RideId, OfferHoldsUntil) = (null, null);
+    public void Apply(RideConfirmed _) => Confirmed = true;
 
-    public void Apply(CustomerDroppedOff _) => RideId = null;
+    public void Apply(CustomerPickedUp _) => OnBoard = true;
+
+    public void Apply(CabReleased _) => EndRide();
+
+    public void Apply(CustomerDroppedOff _) => EndRide();
 
     public void Apply(ShiftEnded e)
@@ -116,3 +154,5 @@ public class Cab : EventSourcedActor
         (ShiftId, DriverId, OfferHoldsUntil) = (null, null, null); // An offer ends with its shift
     }
+
+    private void EndRide() => (RideId, OfferHoldsUntil, Confirmed, OnBoard) = (null, null, false, false);
 }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index ec50da1..1948a11 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -1,2 +1,3 @@
+using CritterCabs.Contracts;
 using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
@@ -6,5 +7,7 @@ using JasperFx.Events.Projections;
 using JasperFx.Resources;
 using Marten;
+using Npgsql;
 using Wolverine;
+using Wolverine.ErrorHandling;
 using Wolverine.Grpc;
 using Wolverine.Http;
@@ -55,4 +58,19 @@ builder.Host.UseWolverine(opts =>
     opts.Policies.AutoApplyTransactions();
 
+    // And what a cab has for Dispatch is saved until Dispatch has answered. In memory, it would end with the process
+    opts.Policies.UseDurableLocalQueues();
+
+    // PostgreSQL can stop between saving a message and saying so. Nobody handles that message then, until it is this old. The
+    // default is an hour. One that waits its turn, or takes long, is not touched
+    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);
+
+    // A message that fails since the database is away is handled once it is back. For the first 8 seconds it stays with its cab,
+    // and the cab's next messages wait behind it. After that they can pass it. Wolverine stops a message after a minute, also one
+    // that the PC slept through, and that one is handled again too
+    opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
+        .Or<OperationCanceledException>()
+        .RetryWithCooldown(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(1500), TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3))
+        .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));
+
     opts.ReportToCritterWatch(builder.Configuration);
 });
@@ -60,7 +78,8 @@ builder.Host.UseWolverine(opts =>
 builder.Services.AddWolverineHttp();
 
-// Dispatch calls by gRPC
+// Dispatch and Fleet call each other by gRPC
 builder.Services.AddGrpc();
 builder.Services.AddWolverineGrpc();
+builder.AddCallsTo<DispatchCalls.DispatchCallsClient>("Dispatch");
 
 // A command that leaves a field out is refused, and not read as an empty id or the year 1
diff --git a/src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj b/src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
index df097f8..bccec8d 100644
--- a/src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
+++ b/src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
@@ -15,4 +15,5 @@
     <PackageReference Include="OpenTelemetry.Extensions.Hosting" />
     <PackageReference Include="Wolverine.CritterWatch" />
+    <PackageReference Include="WolverineFx.Grpc" />
     <PackageReference Include="WolverineFx.Http" />
     <!-- Not used here. Without it, the one that Wolverine.CritterWatch brings would be older than Fleet's -->
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
index 5af16ed..2dd737e 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
@@ -2,6 +2,9 @@ using Alba;
 using Bobcat.Runtime;
 using CritterCabs.Contracts;
+using CritterCabs.Dispatch.CabRide;
+using Grpc.Net.Client;
 using Marten;
 using Microsoft.AspNetCore.Hosting;
+using Microsoft.AspNetCore.TestHost;
 using Microsoft.Extensions.DependencyInjection;
 using Microsoft.Extensions.Logging;
@@ -25,4 +28,7 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
     public FakeFleet Fleet { get; } = new();
 
+    /// <summary>Dispatch's gRPC calls, as Fleet makes them, but in memory</summary>
+    public DispatchCalls.DispatchCallsClient Calls() => new(GrpcChannel.ForAddress("http://dispatch", new() { HttpHandler = Host.GetTestServer().CreateHandler() }));
+
     /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
     public NextSave NextSave { get; } = new();
@@ -56,12 +62,23 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
 public class NextSave : DocumentSessionListenerBase
 {
+    /// <summary>How many saves of a ride still lose to another message's. That one saves its event just before</summary>
+    public int Losses { get; set; }
+
     /// <summary>What the next save fails with. None, unless a test says so</summary>
     public Exception? Fails { get; set; }
 
-    public override Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
+    public override async Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
     {
+        if (Losses > 0 && session.PendingChanges.Streams().FirstOrDefault() is { } ride && ride.Events.All(e => e.Data is not RideStarted))
+        {
+            Losses--;
+            await using var other = session.DocumentStore.LightweightSession();
+            other.Events.Append(ride.Id, new RideStarted(ride.Id, Guid.Empty, DateTimeOffset.UtcNow)); // It changes nothing here
+            await other.SaveChangesAsync(token);
+        }
+
         var failure = Fails;
         Fails = null;
-        return failure is null ? Task.CompletedTask : Task.FromException(failure);
+        if (failure is not null) throw failure;
     }
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
index e0ee9d4..5d74fe6 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
@@ -2,4 +2,6 @@ using Bobcat;
 using Bobcat.Engine;
 using Bobcat.Runtime;
+using CritterCabs.Contracts;
+using Grpc.Core;
 using Wolverine.Bobcat.Http;
 
@@ -18,9 +20,14 @@ public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(di
     protected NextSave NextSave { get; } = dispatch.NextSave;
 
+    /// <summary>Dispatch's gRPC calls, as Fleet makes them, but in memory</summary>
+    protected DispatchCalls.DispatchCallsClient Calls { get; } = dispatch.Calls();
+
+    private RpcException? _refusal;
+
     [Before(Test)]
     public Task ForgetTheSpecBefore()
     {
         Fleet.Forget();
-        NextSave.Fails = null;
+        (NextSave.Fails, NextSave.Losses) = (null, 0);
         return ResetAsync();
     }
@@ -38,4 +45,29 @@ public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(di
     }
 
+    /// <summary>A gRPC call that Dispatch is to refuse. One that it takes is handed in as a message instead, by its spec</summary>
+    protected Task WhenCalled(string description, Func<Task> call) => WhenTracked(description, async () =>
+    {
+        try { await call(); }
+        catch (RpcException e) { _refusal = e; }
+    });
+
+    [StepText("the call is refused: {reason}")]
+    protected void ThenTheCallIsRefused(StatusCode status, string reason)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"the call is refused: {reason}");
+        Check("status", status, _refusal?.StatusCode);
+        Check("reason", reason, _refusal?.Status.Detail);
+    }
+
+    [StepText("Dispatch asks Fleet {times} times")]
+    protected void ThenDispatchAsks(int times)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"Dispatch asks Fleet {times} times");
+        Check("times", times, Fleet.Searches.Count);
+    }
+
+    protected static void Check<T>(string name, T expected, object? actual) => ScenarioRecorder.RecordCell(
+        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });
+
     // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
     [After(Test)]
diff --git a/tests/CritterCabs.Dispatch.Specs/FakeFleet.cs b/tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
index e37231b..2fc364e 100644
--- a/tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
+++ b/tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
 
@@ -5,5 +6,5 @@ namespace CritterCabs.Dispatch.Specs;
 
 /// <summary>
-/// Fleet as Dispatch sees it: it says which cab is free, and takes each offer. The tests that run both services hold that the
+/// Fleet as Dispatch sees it: it says which cab is free, and takes each offer, confirmation and release. The tests that run both services hold that the
 /// real one hears the same calls.
 /// </summary>
@@ -15,10 +16,20 @@ public class FakeFleet : FleetCalls.FleetCallsClient
     public List<CabWanted> Searches { get; } = [];
     public List<RideOffer> Offers { get; } = [];
+    public List<RideConfirmation> Confirmations { get; } = [];
+    public List<CabRelease> Releases { get; } = [];
+
+    /// <summary>Why Fleet refuses each offer. It takes them, unless a spec says so</summary>
+    public string? Refuses { get; set; }
+
+    /// <summary>What the next confirmation or release fails with. None, unless a test says so</summary>
+    public Exception? Fails { get; set; }
 
     public void Forget()
     {
-        FreeCab = null;
+        (FreeCab, Refuses, Fails) = (null, null, null);
         Searches.Clear();
         Offers.Clear();
+        Confirmations.Clear();
+        Releases.Clear();
     }
 
@@ -32,8 +43,26 @@ public class FakeFleet : FleetCalls.FleetCallsClient
     {
         Offers.Add(request);
-        return Answer(new OfferAnswer());
+        return Answer(Refuses is null ? new OfferAnswer() : new OfferAnswer { Refusal = Refuses });
     }
 
-    private static AsyncUnaryCall<T> Answer<T>(T answer) =>
-        new(Task.FromResult(answer), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
+    public override AsyncUnaryCall<Empty> ConfirmRideAsync(RideConfirmation request, CallOptions options) => Take(request, Confirmations);
+
+    public override AsyncUnaryCall<Empty> ReleaseCabAsync(CabRelease request, CallOptions options) => Take(request, Releases);
+
+    private AsyncUnaryCall<Empty> Take<T>(T request, List<T> heard)
+    {
+        if (Fails is not { } failure)
+        {
+            heard.Add(request);
+            return Answer(new Empty());
+        }
+
+        Fails = null;
+        return Answer(Task.FromException<Empty>(failure));
+    }
+
+    private static AsyncUnaryCall<T> Answer<T>(T answer) => Answer(Task.FromResult(answer));
+
+    private static AsyncUnaryCall<T> Answer<T>(Task<T> answer) =>
+        new(answer, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs b/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
index e096dfc..d84123c 100644
--- a/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
@@ -27,5 +27,5 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         await WhenReceived(new FindCab(Ride1));
 
-        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 0, 30));
+        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 0, 30), after: null);
     }
 
@@ -40,8 +40,8 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenFleetFinds(Cab7, 7);
 
-        await WhenReceived(new FindCab(Ride1));
+        await WhenReceived(new FindCab(Ride1, Offer1));
 
         ThenDispatchNames(saidNo: [Cab12], askedAlready: [Cab12]);
-        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 0, 41));
+        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 0, 41), after: Offer1);
     }
 
@@ -56,8 +56,8 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenFleetFinds(Cab7, 7);
 
-        await WhenReceived(new FindCab(Ride1));
+        await WhenReceived(new FindCab(Ride1, Offer1));
 
         ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
-        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 1, 6));
+        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 1, 6), after: Offer1);
     }
 
@@ -72,8 +72,8 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenFleetFinds(Cab12, 12);
 
-        await WhenReceived(new FindCab(Ride1));
+        await WhenReceived(new FindCab(Ride1, Offer1));
 
         ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
-        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 6));
+        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 6), after: Offer1);
     }
 
@@ -88,8 +88,8 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenFleetFinds(Cab12, 12);
 
-        await WhenReceived(new FindCab(Ride1));
+        await WhenReceived(new FindCab(Ride1, Offer1));
 
         ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
-        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 11));
+        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 11), after: Offer1);
     }
 
@@ -146,5 +146,5 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenFleetFinds(Cab7, 7);
 
-        await WhenReceived(new FindCab(Ride1));
+        await WhenReceived(new FindCab(Ride1, Offer1));
 
         ThenHandled<FindCab>();
@@ -169,4 +169,23 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    // Each look plans the next one, and so does the look that follows the offer. Without this the ride would have two rows of looks
+    [Test]
+    public async Task ignores_a_look_planned_before_the_last_offer()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
+            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
+        GivenTheTimeIs(Jan(4, 8, 0, 30));
+        GivenFleetFinds(Cab7, 7);
+
+        await WhenReceived(new FindCab(Ride1));
+
+        ThenHandled<FindCab>();
+        ThenNothingCaused();
+        ThenNoMessageScheduled<FindCab>();
+        ThenDispatchAsks(0);
+    }
+
     [StepText("Fleet finds cab {number}")]
     private void GivenFleetFinds(Guid cab, int number)
@@ -176,11 +195,4 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
-    [StepText("Dispatch asks Fleet {times} times")]
-    private void ThenDispatchAsks(int times)
-    {
-        using var step = ScenarioRecorder.Step("Then", $"Dispatch asks Fleet {times} times");
-        Check("times", times, Fleet.Searches.Count);
-    }
-
     [StepText("Dispatch names the cabs that said no, and the ones it asked already")]
     private void ThenDispatchNames(Guid[] saidNo, Guid[] askedAlready)
@@ -192,5 +204,5 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
 
     // Dispatch makes the offer's id. So the spec takes it from the event, and looks for it in the offer and in its timer
-    private async Task ThenTheRideIsOffered(Guid cab, int number, DateTimeOffset until)
+    private async Task ThenTheRideIsOffered(Guid cab, int number, DateTimeOffset until, Guid? after)
     {
         ThenEventsOn<Ride>(Ride1, Expect.Value(new RideOffered(Ride1, Guid.Empty, cab, number, until)).Ignoring(offered => offered.OfferId));
@@ -199,5 +211,5 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         ThenMessageSent(new SendOffer(Ride1, offer, cab, "Harbour", until));
         ThenDue(new LapseOffer(Ride1, offer), until.AddSeconds(6));
-        ThenDue(new FindCab(Ride1), until); // It finds the offer open. Without one it is what goes on with the ride
+        ThenDue(new FindCab(Ride1, after), until); // Out of date once there is an offer. Without one it is what goes on with the ride
         ThenFleetGets(new RideOffer
         {
@@ -223,6 +235,3 @@ public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
         return id;
     }
-
-    private static void Check<T>(string name, T expected, T? actual) => ScenarioRecorder.RecordCell(
-        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs b/tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
index 705e704..d26054c 100644
--- a/tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
+++ b/tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
@@ -24,5 +24,5 @@ public class LapseOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
 
         ThenEventsOn<Ride>(Ride1, new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
-        ThenMessageSent(new FindCab(Ride1));
+        ThenMessageSent(new FindCab(Ride1, Offer1));
     }
 
diff --git a/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs b/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
index fabc4db..bc582ab 100644
--- a/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
+++ b/tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
@@ -32,4 +32,23 @@ public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
+    // It can lose to another message, be tried again and lose to the next. After four in a row it is tried again every
+    // 5 seconds. In the dead letters, a yes would leave its cab claimed
+    [Test]
+    public async Task A_yes_that_loses_four_times_is_taken_later()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
+        GivenTheTimeIs(Jan(4, 8, 0, 11));
+        NextSave.Losses = 4;
+
+        await PublishAsync(new AssignRide(Ride1, Offer1, Cab12));
+
+        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
+        GivenTheTimeIs(Jan(4, 8, 0, 16));
+        await Assert.That(() => Fleet.Confirmations.Count).Eventually(confirmations => confirmations.IsEqualTo(1), TimeSpan.FromSeconds(20));
+        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((0, 0)), TimeSpan.FromSeconds(5));
+    }
+
     // Or a second cab would come to the same door
     [Test]
@@ -47,9 +66,11 @@ public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
     }
 
-    // In the dead letters, the timer would leave its ride with an open offer for ever
+    // In the dead letters, the timer would leave its ride with an open offer for ever. A message is stopped after a minute, also
+    // one that the PC slept through
     [Test]
-    [Arguments(false)]
-    [Arguments(true)]
-    public async Task A_lapse_waits_for_a_database_that_is_away(bool marten)
+    [Arguments("PostgreSQL is away")]
+    [Arguments("PostgreSQL is away, says Marten")]
+    [Arguments("It took a minute")]
+    public async Task A_lapse_waits_for_as_long_as_it_can_t_be_saved(string why)
     {
         await GivenEvents<Ride>(Ride1,
@@ -58,17 +79,52 @@ public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
         GivenTheTimeIs(Jan(4, 8, 0, 36));
         var away = new NpgsqlException("Exception while reading from stream", new EndOfStreamException());
-        NextSave.Fails = marten ? new MartenCommandException(new NpgsqlCommand(), away) : away;
+        NextSave.Fails = why switch
+        {
+            "It took a minute" => new OperationCanceledException(),
+            "PostgreSQL is away, says Marten" => new MartenCommandException(new NpgsqlCommand(), away),
+            _ => away
+        };
 
-        // Not with a step: that would wait until the message is handled
-        var runtime = AlbaHost.Services.GetRequiredService<IWolverineRuntime>();
-        await new MessageBus(runtime).PublishAsync(new LapseOffer(Ride1, Offer1));
+        await PublishAsync(new LapseOffer(Ride1, Offer1));
 
-        await Assert.That(async () => await CountAsync()).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(5));
+        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(5));
+    }
 
-        async Task<(int Waiting, int Dead)> CountAsync()
+    // Each try counts, also one that failed since the database was away. In the dead letters, a yes would leave its cab claimed
+    [Test]
+    public async Task A_yes_that_waited_for_the_database_can_still_lose_and_is_taken_later()
+    {
+        await GivenEvents<Ride>(Ride1,
+            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
+            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
+        var now = Jan(4, 8, 0, 11);
+        GivenTheTimeIs(now);
+        NextSave.Fails = new NpgsqlException("away", new EndOfStreamException());
+        await PublishAsync(new AssignRide(Ride1, Offer1, Cab12));
+
+        for (var outage = 1; outage <= 5; outage++)
         {
-            var counts = await runtime.Storage.Admin.FetchCountsAsync();
-            return (counts.Scheduled, counts.DeadLetter);
+            await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
+            if (outage < 5) NextSave.Fails = new NpgsqlException("away", new EndOfStreamException());
+            else NextSave.Losses = 1;
+            GivenTheTimeIs(now = now.AddSeconds(6));
+            await Assert.That(() => NextSave is { Fails: null, Losses: 0 }).Eventually(tried => tried.IsTrue(), TimeSpan.FromSeconds(20));
         }
+
+        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
+        GivenTheTimeIs(now.AddSeconds(6));
+        await Assert.That(() => Fleet.Confirmations.Count).Eventually(confirmations => confirmations.IsEqualTo(1), TimeSpan.FromSeconds(20));
+        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((0, 0)), TimeSpan.FromSeconds(5));
+    }
+
+    private IWolverineRuntime Runtime => AlbaHost.Services.GetRequiredService<IWolverineRuntime>();
+
+    // Not with a step: that would wait until the message is handled
+    private Task PublishAsync(object message) => new MessageBus(Runtime).PublishAsync(message).AsTask();
+
+    private async Task<(int Waiting, int Dead)> CountAsync()
+    {
+        var counts = await Runtime.Storage.Admin.FetchCountsAsync();
+        return (counts.Scheduled, counts.DeadLetter);
     }
 }
diff --git a/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs b/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
index 46ec07c..f6492a8 100644
--- a/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
+++ b/tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
@@ -4,11 +4,15 @@ using Alba;
 using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
+using CritterCabs.ServiceDefaults;
+using Grpc.Core;
 using Grpc.Net.Client;
 using Microsoft.AspNetCore.Hosting;
 using Microsoft.Extensions.DependencyInjection;
 using Microsoft.Extensions.Logging.Abstractions;
+using Npgsql;
 using Wolverine;
 using Wolverine.Configuration;
 using Wolverine.Runtime;
+using Wolverine.Runtime.Handlers;
 using static CritterCabs.Dispatch.Specs.Known;
 
@@ -42,5 +46,5 @@ public class WithoutFleet(DispatchHost dispatch)
         port.Start(); // It takes the call and never answers
 
-        await Assert.That(await AskAsync(port.LocalEndpoint).WaitAsync(AskForCabHandler.LongestWait * 2)).IsEqualTo(new FleetAnswered(Ride1, null));
+        await Assert.That(await AskAsync(port.LocalEndpoint).WaitAsync(Calls.LongestWait * 2)).IsEqualTo(new FleetAnswered(Ride1, null));
     }
 
@@ -61,4 +65,35 @@ public class WithoutFleet(DispatchHost dispatch)
     }
 
+    // The ride looks for the next cab at once
+    [Test]
+    public async Task An_offer_that_Fleet_refuses_is_a_no()
+    {
+        var offer = new SendOffer(Ride1, Offer1, Cab12, "Harbour", Jan(4, 8, 0, 30));
+        var fleet = new FakeFleet { Refuses = "Cab 12 has another offer" };
+
+        var next = await SendOfferHandler.Handle(offer, fleet, new StoppedAt(Jan(4, 8, 0)), NullLogger.Instance, CancellationToken.None);
+
+        await Assert.That(next.Single()).IsEqualTo(new TurnDownOffer(Ride1, Offer1, Cab12, "Fleet"));
+    }
+
+    // The cab waits for either, and nobody else would send it again. The first two are what Fleet refuses, and would refuse for ever
+    [Test]
+    [Arguments(typeof(SendConfirmation))]
+    [Arguments(typeof(SendRelease))]
+    public async Task What_Dispatch_tells_a_cab_is_sent_until_Fleet_has_answered(Type message)
+    {
+        var handlers = dispatch.Host.Services.GetRequiredService<HandlerGraph>();
+        handlers.HandlerFor(message); // It gets its rules here, unless a message has come before
+        var chain = handlers.ChainFor(message)!;
+
+        await Assert.That(TriesAgain(chain, new KeyNotFoundException("There is no such cab"))).IsFalse();
+        await Assert.That(TriesAgain(chain, new ArgumentException("\"12\" is not an id"))).IsFalse();
+        foreach (var failure in new Exception[] { new RpcException(Status.DefaultCancelled), new TimeoutException(), new OperationCanceledException(), new NpgsqlException() })
+            await Assert.That(TriesAgain(chain, failure)).IsTrue().Because(failure.GetType().Name);
+
+        static bool TriesAgain(HandlerChain chain, Exception failure) =>
+            chain.Failures.Any(rule => rule.TryCreateContinuation(failure, new Envelope { Attempts = 10_000 }, out _));
+    }
+
     private class StoppedAt(DateTimeOffset now) : TimeProvider
     {
@@ -70,7 +105,7 @@ public class WithoutFleet(DispatchHost dispatch)
     public async Task Dispatch_without_Fleet_s_address_does_not_start() =>
         await Assert.That(async () => await AlbaHost.For<Program>(builder => builder.UseSetting("ConnectionStrings:Dispatch", "Host=nowhere")))
-            .Throws<InvalidOperationException>().WithMessage("Dispatch needs Fleet's address, named Services:Fleet");
+            .Throws<InvalidOperationException>().WithMessage("Fleet's address is missing. It is the setting Services:Fleet");
 
-    // In memory, it would end with the process
+    // In memory, it would end with the process. The second is for a save that PostgreSQL finished, and could not say so
     [Test]
     public async Task A_message_that_Dispatch_sends_itself_is_saved()
@@ -81,4 +116,5 @@ public class WithoutFleet(DispatchHost dispatch)
 
         await Assert.That(runtime.Endpoints.EndpointFor(queue)!.Mode).IsEqualTo(EndpointMode.Durable);
+        await Assert.That(runtime.Options.Durability.InboxStaleTime).IsEqualTo(TimeSpan.FromMinutes(1));
     }
 
diff --git a/tests/CritterCabs.EndToEnd.Specs/BothServices.cs b/tests/CritterCabs.EndToEnd.Specs/BothServices.cs
index d56cca3..3f2c561 100644
--- a/tests/CritterCabs.EndToEnd.Specs/BothServices.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/BothServices.cs
@@ -2,4 +2,5 @@ using System.Collections.Concurrent;
 using System.Net;
 using Alba;
+using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
 using CritterCabs.Fleet.CabShift;
@@ -12,4 +13,5 @@ using Microsoft.AspNetCore.Hosting.Server.Features;
 using Microsoft.AspNetCore.Mvc.Testing;
 using Microsoft.AspNetCore.Server.Kestrel.Core;
+using Microsoft.AspNetCore.TestHost;
 using Microsoft.Extensions.DependencyInjection;
 using Microsoft.Extensions.Hosting;
@@ -24,12 +26,15 @@ namespace CritterCabs.EndToEnd.Specs;
 /// <summary>
 /// Dispatch and Fleet as they run, each with a database of its own. Fleet listens on a real port, since an outage and a
-/// deadline look different in memory. All tests here share the two.
+/// deadline look different in memory. Dispatch starts after it, so Fleet's calls find Dispatch in memory. All tests here share
+/// the two.
 /// </summary>
 public class BothServices : IAsyncInitializer, IAsyncDisposable
 {
     private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
-    private readonly FleetOnAPort _fleet = new();
+    private readonly FleetOnAPort _fleet;
     private IAlbaHost? _dispatch;
 
+    public BothServices() => _fleet = new(() => _dispatch!.GetTestServer().CreateHandler());
+
     public IHost Dispatch => _dispatch!;
     public IHost Fleet => _fleet.Host!;
@@ -38,4 +43,12 @@ public class BothServices : IAsyncInitializer, IAsyncDisposable
     public ConcurrentQueue<string> CorrelationIds => _fleet.CorrelationIds;
 
+    /// <summary>What a cab's terminal calls</summary>
+    public HttpClient Terminal() => new()
+    {
+        BaseAddress = _fleet.Address,
+        DefaultRequestVersion = HttpVersion.Version20, // The port speaks nothing else, since it takes gRPC
+        DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
+    };
+
     public async Task InitializeAsync()
     {
@@ -46,9 +59,8 @@ public class BothServices : IAsyncInitializer, IAsyncDisposable
         await Task.Run(_fleet.StartServer);
 
-        var address = Fleet.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
         var database = await DatabaseAsync("dispatch");
         _dispatch = await AlbaHost.For<Ride>(builder => builder
             .UseSetting("ConnectionStrings:Dispatch", database)
-            .UseSetting("Services:Fleet", address)
+            .UseSetting("Services:Fleet", $"{_fleet.Address}")
             .ConfigureLogging(logging => logging.ClearProviders())
             .ConfigureServices(services => services.RunWolverineInSoloMode()));
@@ -70,16 +82,25 @@ public class BothServices : IAsyncInitializer, IAsyncDisposable
     private class FleetOnAPort : WebApplicationFactory<Cab>
     {
-        public FleetOnAPort() => UseKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port => port.Protocols = HttpProtocols.Http2));
+        private readonly Func<HttpMessageHandler> _toDispatch;
+
+        public FleetOnAPort(Func<HttpMessageHandler> toDispatch)
+        {
+            _toDispatch = toDispatch;
+            UseKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port => port.Protocols = HttpProtocols.Http2));
+        }
 
         public string? Database { get; set; }
         public IHost? Host { get; private set; }
+        public Uri Address => new(Host!.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
         public ConcurrentQueue<string> CorrelationIds { get; } = [];
 
         protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
             .UseSetting("ConnectionStrings:Fleet", Database)
+            .UseSetting("Services:Dispatch", "http://dispatch")
             .ConfigureLogging(logging => logging.ClearProviders())
             .ConfigureServices(services =>
             {
                 services.RunWolverineInSoloMode();
+                services.AddHttpClient(typeof(DispatchCalls.DispatchCallsClient).FullName!).ConfigurePrimaryHttpMessageHandler(_toDispatch);
                 services.AddSingleton(new NotesCorrelationIds(CorrelationIds));
                 services.AddGrpc(grpc => grpc.Interceptors.Add<NotesCorrelationIds>());
diff --git a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
index f7525c1..a834da1 100644
--- a/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
@@ -9,4 +9,5 @@ using Microsoft.AspNetCore.TestHost;
 using Microsoft.Extensions.DependencyInjection;
 using Microsoft.Extensions.Hosting;
+using Wolverine;
 using Wolverine.Runtime;
 
@@ -14,6 +15,6 @@ namespace CritterCabs.EndToEnd.Specs;
 
 /// <summary>
-/// A customer's request in Dispatch ends as an offer in a cab of Fleet. What each side does with it is held by the specs of the
-/// two slices. Here it is what crosses.
+/// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
+/// comes. What each side does with these is held by the specs of the slices. Here it is what crosses.
 /// </summary>
 [ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
@@ -70,4 +71,43 @@ public class OfferingARide(BothServices services)
     }
 
+    [Test]
+    public async Task A_yes_gets_the_ride_and_the_customer_s_address()
+    {
+        await SayYesAsync();
+
+        var confirmed = (RideConfirmed)await NextInFleetAsync();
+        var assigned = (RideAssigned)(await EventsAsync(Dispatch, _ride)).Last().Data;
+
+        await Assert.That(confirmed).IsEqualTo(new RideConfirmed(_cab, _ride, "1 Quay Street", confirmed.ConfirmedAt));
+        await Assert.That(assigned).IsEqualTo(new RideAssigned(_ride, _cab, 12, assigned.AssignedAt));
+        await Assert.That(_fleet[^2..].Select(e => e.CorrelationId).Append((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).Distinct().Count()).IsEqualTo(1);
+    }
+
+    [Test]
+    public async Task A_yes_that_comes_too_late_frees_the_cab()
+    {
+        var offer = (RideOffered)_dispatch.Last().Data;
+        await new MessageBus(services.Dispatch.Services.GetRequiredService<IWolverineRuntime>()).InvokeAsync(new LapseOffer(_ride, offer.OfferId));
+
+        await SayYesAsync();
+
+        var released = (CabReleased)await NextInFleetAsync();
+        await Assert.That(released).IsEqualTo(new CabReleased(_cab, _ride, "Too late", released.ReleasedAt));
+    }
+
+    private async Task SayYesAsync()
+    {
+        var offer = ((OfferReceived)_fleet.Last().Data).OfferId;
+        using var terminal = services.Terminal();
+        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/offers/{offer}/accept", new AcceptOffer(_cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+    }
+
+    /// <summary>What the cab has after its driver's yes</summary>
+    private async Task<object> NextInFleetAsync()
+    {
+        await Assert.That(async () => (_fleet = await EventsAsync(Fleet, _cab)).Length).Eventually(events => events.IsEqualTo(5), TimeSpan.FromSeconds(20));
+        return _fleet.Last().Data;
+    }
+
     private IDocumentStore Dispatch => services.Dispatch.Services.GetRequiredService<IDocumentStore>();
     private IDocumentStore Fleet => services.Fleet.Services.GetRequiredService<IDocumentStore>();
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 41ee77d..75ca11a 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -6,6 +6,8 @@ using Aspire.Hosting.Testing;
 using CritterCabs.Contracts;
 using CritterCabs.Dispatch.CabRide;
+using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
 using Grpc.Net.Client;
+using Npgsql;
 using TUnit.Core.Interfaces;
 
@@ -42,11 +44,11 @@ public class WholeCompany(Company company)
 
     /// <summary>
-    /// The office puts a cab on shift, and Dispatch finds it for a ride, so Dispatch has Fleet's right address. The last of the
-    /// tests here, since the others count on a company with no cab
+    /// The office puts a cab on shift, Dispatch finds it for a ride, and its driver says yes. So each of the two has the other's
+    /// right address. The last of the tests here, since the others count on a company with no cab
     /// </summary>
     [Test]
     [DependsOn(nameof(Dispatch_takes_a_ride))]
     [DependsOn(nameof(Fleet_answers_over_both_its_ports))]
-    public async Task A_ride_is_offered_to_a_cab()
+    public async Task A_ride_gets_a_cab()
     {
         using var fleet = company.App.CreateHttpClient("fleet", "http");
@@ -69,4 +71,13 @@ public class WholeCompany(Company company)
         await Assert.That(async () => (await fleet.GetFromJsonAsync<CabOnShift[]>("/cabs/on-shift"))!.Single().Status)
             .Eventually(status => status.IsEqualTo("Offer"), TimeSpan.FromSeconds(10));
+
+        // Nobody shows a driver their offer yet. See the terminal does, and then this can ask it
+        await using var database = NpgsqlDataSource.Create((await company.App.GetConnectionStringAsync("fleet-db"))!);
+        var ids = (string)(await database.CreateCommand("select data ->> 'OfferId' || ' ' || (data ->> 'OfferedRideId') from fleet.mt_doc_cab").ExecuteScalarAsync())!;
+        var (offer, ride) = (Guid.Parse(ids.Split(' ')[0]), ids.Split(' ')[1]);
+        (await fleet.PostAsJsonAsync($"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
+
+        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
+            .Eventually(status => status.IsEqualTo("On the way"), TimeSpan.FromSeconds(10));
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryCall.cs b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
index a7abd42..d16f4ad 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
@@ -45,3 +45,35 @@ public class EveryCall(FleetHost fleet)
         await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
     }
+
+    [Test]
+    [Arguments("", Id, Id, "Pier 7", true, "\"\" is not an id")]
+    [Arguments(Id, "f1", Id, "Pier 7", true, "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Pier 7", true, "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", true, "The ride's address is missing")]
+    [Arguments(Id, Id, Id, "Pier 7", false, "The sent time is missing")]
+    public async Task A_confirmation_that_can_t_be_read_is_refused(string cab, string offer, string ride, string address, bool sent, string reason)
+    {
+        var confirmation = new RideConfirmation { CabId = cab, OfferId = offer, RideId = ride, Address = address, SentAt = sent ? new Timestamp() : null };
+
+        var refusal = await Assert.That(async () => await fleet.Calls().ConfirmRideAsync(confirmation)).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+    }
+
+    [Test]
+    [Arguments("", Id, Id, "Too late", true, "\"\" is not an id")]
+    [Arguments(Id, "f1", Id, "Too late", true, "\"f1\" is not an id")]
+    [Arguments(Id, Id, "a1", "Too late", true, "\"a1\" is not an id")]
+    [Arguments(Id, Id, Id, "", true, "The reason is missing")]
+    [Arguments(Id, Id, Id, "Too late", false, "The sent time is missing")]
+    public async Task A_release_that_can_t_be_read_is_refused(string cab, string offer, string ride, string why, bool sent, string reason)
+    {
+        var release = new CabRelease { CabId = cab, OfferId = offer, RideId = ride, Reason = why, SentAt = sent ? new Timestamp() : null };
+
+        var refusal = await Assert.That(async () => await fleet.Calls().ReleaseCabAsync(release)).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index 22daf00..e0646ab 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -2,4 +2,5 @@ using System.Net;
 using System.Net.Http.Json;
 using System.Text.Json;
+using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
 using Microsoft.AspNetCore.TestHost;
@@ -28,4 +29,5 @@ public class EveryEndpoint(FleetHost fleet)
         ("POST", $"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
         .. CommandsToShift1(address, Shift1),
+        .. AnswersToOffer1(address, Offer1),
     ];
 
@@ -36,8 +38,15 @@ public class EveryEndpoint(FleetHost fleet)
     ];
 
+    public static IEnumerable<(string, string, object)> AnswersToOffer1(Guid cab, Guid address) =>
+    [
+        ("POST", $"/cabs/{cab}/offers/{address}/accept", new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10))),
+    ];
+
     public static IEnumerable<(string, string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);
 
     public static IEnumerable<(string, string, object)> CommandsSentToAnotherShift() => CommandsToShift1(Cab12, Shift2);
 
+    public static IEnumerable<(string, string, object)> AnswersSentToAnotherOffer() => AnswersToOffer1(Cab12, Offer2);
+
     // A field that is left out is not read as an empty id or the year 1
     [Test]
@@ -79,4 +88,14 @@ public class EveryEndpoint(FleetHost fleet)
     }
 
+    [Test]
+    [MethodDataSource(nameof(AnswersSentToAnotherOffer))]
+    public async Task An_answer_that_names_another_offer_than_its_address_is_refused(string method, string address, object command)
+    {
+        using var answer = await SendAsync(method, address, command);
+
+        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
+        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("The address and the command name two offers");
+    }
+
     private async Task<HttpResponseMessage> SendAsync(string method, string address, object body)
     {
diff --git a/tests/CritterCabs.Fleet.Specs/FleetHost.cs b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
index 1ddc20c..5e8bc53 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetHost.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
@@ -24,4 +24,10 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
     public IAlbaHost Host => _host!;
 
+    /// <summary>Stands in for Dispatch, which has specs of its own</summary>
+    public FakeDispatch Dispatch { get; } = new();
+
+    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
+    public NextSave NextSave { get; } = new();
+
     /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
     public FleetCalls.FleetCallsClient Calls() => new(GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() }));
@@ -32,4 +38,5 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
         _host = await AlbaHost.For<Program>(builder => builder
             .UseSetting("ConnectionStrings:Fleet", _postgres.GetConnectionString())
+            .UseSetting("Services:Dispatch", "http://dispatch")
             .ConfigureLogging(logging => logging.ClearProviders())
             .ConfigureServices(services =>
@@ -37,4 +44,6 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
                 services.RunWolverineInSoloMode(); // One node, which owns every slot from the start
                 services.ShareClock();
+                services.AddSingleton<DispatchCalls.DispatchCallsClient>(Dispatch);
+                services.ConfigureMarten(marten => marten.Listeners.Add(NextSave));
 
                 // Marten has a clock of its own for the time at which it records an event
@@ -49,2 +58,21 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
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
+    /// <summary>How many saves fail after that one</summary>
+    public int More { get; set; }
+
+    public override Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
+    {
+        var failure = Fails;
+        if (failure is null || More-- <= 0) (Fails, More) = (null, 0);
+        return failure is null ? Task.CompletedTask : Task.FromException(failure);
+    }
+}
diff --git a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
index d5f0be2..5f2d256 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
@@ -4,4 +4,5 @@ using Bobcat.Engine;
 using Bobcat.Runtime;
 using CritterCabs.Contracts;
+using Grpc.Core;
 using Wolverine.Bobcat.Http;
 
@@ -17,6 +18,60 @@ public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
     protected FleetCalls.FleetCallsClient Calls { get; } = fleet.Calls();
 
+    /// <summary>Stands in for Dispatch, which has specs of its own</summary>
+    protected FakeDispatch Dispatch { get; } = fleet.Dispatch;
+
+    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
+    protected NextSave NextSave { get; } = fleet.NextSave;
+
+    private RpcException? _refusal;
+
     [Before(Test)]
-    public Task ForgetTheSpecBefore() => ResetAsync();
+    public Task ForgetTheSpecBefore()
+    {
+        Dispatch.Forget();
+        (NextSave.Fails, NextSave.More) = (null, 0);
+        return ResetAsync();
+    }
+
+    /// <summary>A gRPC call that Fleet is to refuse. One that it takes is handed in as a message instead, by its spec</summary>
+    protected Task WhenCalled(string description, Func<Task> call) => WhenTracked(description, async () =>
+    {
+        try { await call(); }
+        catch (RpcException e) { _refusal = e; }
+    });
+
+    [StepText("the call is refused: {reason}")]
+    protected void ThenTheCallIsRefused(StatusCode status, string reason)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"the call is refused: {reason}");
+        Check("status", status, _refusal?.StatusCode);
+        Check("reason", reason, _refusal?.Status.Detail);
+    }
+
+    [StepText("Dispatch hears yes")]
+    protected void ThenDispatchHears(CabYes yes)
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch hears yes");
+        Check("yes", yes, Dispatch.Yeses.Count == 1 ? Dispatch.Yeses[0] : null);
+        Check("noes", 0, Dispatch.Nos.Count);
+    }
+
+    [StepText("Dispatch hears no")]
+    protected void ThenDispatchHears(CabNo no)
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch hears no");
+        Check("no", no, Dispatch.Nos.Count == 1 ? Dispatch.Nos[0] : null);
+        Check("yeses", 0, Dispatch.Yeses.Count);
+    }
+
+    [StepText("Dispatch hears nothing")]
+    protected void ThenDispatchHearsNothing()
+    {
+        using var step = ScenarioRecorder.Step("Then", "Dispatch hears nothing");
+        Check("yeses and noes", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count);
+    }
+
+    protected static void Check<T>(string name, T expected, object? actual) => ScenarioRecorder.RecordCell(
+        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });
 
     /// <summary>A refusal that carries an id. The steps that come with Wolverine check only its reason and its status</summary>
diff --git a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
index dd00426..256f817 100644
--- a/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
@@ -158,4 +158,5 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenHandled<ReceiveOffer>();
         ThenNothingCaused();
+        ThenDispatchHearsNothing();
     }
 
@@ -172,4 +173,5 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenHandled<ReceiveOffer>();
         ThenNothingCaused();
+        ThenDispatchHearsNothing();
     }
 
@@ -187,4 +189,5 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenHandled<ReceiveOffer>();
         ThenNothingCaused();
+        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
     }
 
@@ -202,4 +205,5 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenHandled<ReceiveOffer>();
         ThenNothingCaused();
+        ThenDispatchHearsNothing();
     }
 
@@ -218,4 +222,5 @@ public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenHandled<ReceiveOffer>();
         ThenNothingCaused();
+        ThenDispatchHearsNothing();
     }
 
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-26`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line and four points are replaced. Two new points come in with "When PostgreSQL is away", one before it and one after, and four right after "The cab's end of an offer, as built" |
| `docs/state.md` | The first line under "Box" and good state 4 are replaced, the ledger gains a row at its end, and two rows of the slices are replaced |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Six of them are built, and their 63 specs pass: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 84 are pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. The driver can't say yes yet, so each offer lapses, and no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Eleven of them are built, from the customer's request to the cab that is on its way, and their 102 specs pass. The other 50 are pending: a driver's no, the terminal's own screen, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next, and nothing shows a driver the offer yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch and puts an offer to it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and looks for a cab until its time is over, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, takes a driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Six slices are built: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 12 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Eleven slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 7 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride.
+- **One row of looks.** A ride looks again at once when Fleet or a driver says no, or the offer lapses, and that look saves a next one too. So a `FindCab` names the offer it follows, in `After`, and the ride ignores one that follows an older offer. Without that, 25 rides ended a trial with 157 looks still planned, and with it with one.
+- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride. Fleet has the rule too, but tries for the first 8 seconds on the spot, so that the cab's next messages wait behind the first. If a yes had to wait for a later try, an end of the shift could pass it, and the yes would be ignored. After 8 seconds that can still happen. The offer then lapses, and the ride goes to another cab. Wolverine also stops a message that has run for a minute, as one has when the PC slept or a copy of the service stood still in the middle of it. Both services try that one again in the same way.
+- **When PostgreSQL stops in the middle of a save,** it can have saved a handler's work, and the message that goes on from it, without being able to say so. Nobody handles that message then. Wolverine finds it once it is as old as `InboxStaleTime`, which is an hour unless it is set, and here a minute. In a trial one ride of 30 was stuck that way, and none since.
-- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times within 1.3 seconds, and then every 5 seconds until it works. A fixed number would not do, since Wolverine counts the tries that failed for another reason too. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **A no from the cab itself.** Offers of the same instant all pass the check in the call, since none of them is recorded yet. So the cab says no to all but the first, in a call of its own to Dispatch, `TakeNo`, and each of those rides looks for the next cab at once. Without that call each waited 36 seconds for the lapse. In a trial with 25 rides and 25 cabs that came one by one, 13 rides then had a cab after 107 seconds, and with it all 25 after 72.
+- **A yes, as built.** The endpoint judges it by Fleet's clock, answers 202 or refuses with 409, and sends `AcceptOffer` to the cab. The cab takes it as long as the offer is still open there, also when its time has passed on the way. It records `OfferAccepted` and sends `SendYes` in the same save. An ordinary handler brings that to Dispatch, where the ride gives itself to the cab or sends a release. Between the yes and the confirmation lay 0.02 seconds, as the median.
+- **What is sent until it arrives.** A yes, a no, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **Every service that calls has the other's address,** and does not start without it: `Services:Fleet` for Dispatch and `Services:Dispatch` for Fleet. That goes for `codegen write` too.
-- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. `docs/open-items.md` has the numbers, under Take a cab's no.
+- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. The cab says no to all but the first, and they look on.
-- **A further call between the services** follows this one. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. The client's extra registration in `Program.cs` is needed for each client, or every call carries the correlation id of the first. A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
+- **A further call between the services** follows this one. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. `AddCallsTo` in `Calls.cs` registers the client. It has one registration more than Wolverine's docs show, or every call would carry the correlation id of the first. It also gives the client an `HttpClientHandler`. With the handler that it takes by itself, two first calls at the same instant can leave a service with a client that never connects until the service starts again (grpc/grpc-dotnet issue 2777). A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
-Box 3: seven sessions, three spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, four spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-4. Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab, and Take a cab's no.
+4. Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab, and Take a cab's no. Met on DATE.
+| 3 | 4 | DATE | Five more slices of the ride, Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab and Take a cab's no, built with their 38 specs green, and one more in Offer the ride to a cab: good state 4 |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 29 specs, and one more handed off |
-| 2, a ride | Assign the ride and Take a cab's no, in Dispatch, and Accept an offer, Confirm the ride to the cab and Release a cab, in Fleet | Handed off, 38 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 30 specs |
+| 2, a ride | Assign the ride and Take a cab's no, in Dispatch, and Accept an offer, Confirm the ride to the cab and Release a cab, in Fleet | Green, 38 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 49 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-5-report.md
docs/state.md
src/CritterCabs.AppHost/Program.cs
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs
src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Program.cs
src/CritterCabs.ServiceDefaults/Calls.cs
src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
tests/CritterCabs.EndToEnd.Specs/BothServices.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/NextRide.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. `sha256sum` over the 45 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
cd7ff4ba2b1f82a5c5001c849f8e3bdb17c7e8ba236754c9f9d61800530adf01  src/CritterCabs.Contracts/Protos/dispatch.proto
f8b0d643de35dec78345f25ca96314fa453fa31f7f6e77f55842d34f0bb8e80e  src/CritterCabs.ServiceDefaults/Calls.cs
2f1ba01b2657c679b4b8d222bc4a523ad6be82b241b6f2673a79a840c9c61069  src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs
323755fda8c083f1f0d7413902b704a64acca166066e7c2c4e88e6e79322331f  tests/CritterCabs.Dispatch.Specs/EveryCall.cs
b983bef538f896a57720289a0d5227465cf576dd3773d132487122b85ef80646  tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
e00bf7078662c57e228da45036fd64b0cb067493cbc2231b6c1c81501bf8d9c6  tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
856574bd2bbca642555abcaa153cb2aa47d81fbc0f621a29bcb2d5f101de9a85  tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
fdbc5808ba293639f5b6fa28ec00551985680cd2abd03bae2d999bef3304c725  tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
e5e108d5a04f973fa837cde1bb4727a4f5ec76e6c64008c2421c47eb190cf38d  tests/CritterCabs.Fleet.Specs/NextRide.cs
35c3bf69a20328ac942e712c54ae2012a13f4eba8f38ab45d70be3c9031a9ed2  tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
37b6d8a9620ba4cabaf33389af233de73dc63fa6fdaed89327756eab54c76c46  tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
ba62a2113828559491a01b1781bc71c696f2c0303656916df1cf6fad50f302cd  tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
189665bc79930435f6fb47ae6c76c99e0e728f6919314f4a2ddcb9cfeff7d7bd  src/CritterCabs.AppHost/Program.cs
e239ff44ad409f0074caadd57bd661aa4b388792c0dd064bbe674e6db8663319  src/CritterCabs.Contracts/Protos/fleet.proto
9f51a36fb5e1f610e5c87ec5593cc16b61187de0569bdf62fad0cb562cdf35c6  src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
d4944d12cd8570987aab71f4c2e492e9be22cce5fe93f4879be2e47365bf4ed1  src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
f6d9d6f9152c667b2596239911972ffaad7d8b1831285ad193bcb9af03006b9b  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
f9f85bf9221dd4183478caf1547e51bea92a8d49a7599b967296fedefc545367  src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
94cbc32c8721cbb7c27ef8de46586280a8c1913b8e8dfa3f5f7d079208e4a4f7  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
2657cf3b013de35654d923bc3972dfc53e5f7ed11b40bb81170359100cd4047c  src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
dc184650b4f335c87c1fc628a11917ba58916e506012339fc273ab2ef9788b41  src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
baeb9c5e88b438afb6b6a0d16b79c24aba4345d668d153812e704b4f60d22f07  src/CritterCabs.Dispatch/Program.cs
bd4bde44472a9829104efeb650c0ab03846d1f0e4d8b2b27905b3963d7b28623  src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
86fc4c2903cb7cb40260aadcaabbbd08f7470f60087ea4264f3a49f57edf91e3  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
b556fcb21e011c094e1649d130c92f038a8a2bad2cac1e971024d1ec6220bc21  src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
01aef894d9c3ea646f359579b2fbd0c016fa49f1712ddc6312d3c26e6bec1168  src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
73a01af3982e7544e1fc69f1572b227a95797a9dab461abb5eb16096258c9b63  src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
5512523b447ebaeddc58f410c77d7f28686c5f8332b8fec08643258dff909d7c  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
ec30b93d35cfbf68b6b44df3e4b4dc20c1b89c96630cf8ce61a23cd0a28722a0  src/CritterCabs.Fleet/Program.cs
aeaecbce9c4ab0c0277b08a62cc28474901b3abd9c6a4f375928a4c5c289da9d  src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
cfa33b8dfdae9c028b26e4b71506779694e2e6708b6cc1d66ae6d66866d10b21  tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
52ccaaee3a79c13eeb8788f74e1ab45a7b12c1f5f8f9c8bd3fc442191fd2da41  tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
21458e1767f57634e190bc36817fda021c7c83083068acab7358f3f9a98d766f  tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
84a565ec40fa038601917d7dbaf6394925f1fa29ed59030060e9dd43c4b1e270  tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
865b5ab82b130fe07de869c83b6978cf3050456638465d8b3bfb90fadcdbdc65  tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
3a48558717c2f8a5214e1a8f0e60ac617aa0586d7f372a1aff8b22c8ef196576  tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
40a28b8236ec0afcdde57f19d37f7938fac0d69e63ec8707ace51165fa7bb158  tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
5d14d4426221a7792263eb766a55d452979536b8f5e3e3f833baa45e71832f77  tests/CritterCabs.EndToEnd.Specs/BothServices.cs
7c0a33a27362b127338ecdbc8136a2f74c12ac5456141ecba98565054b0ea864  tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
f008e69e73ff47389d0209515505190b758efab1bc872dde37efb562398f8c21  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
103d72e98b834e4bd957eb9ca1c0286a79536ab180ef8f89a2504e5d56c115a4  tests/CritterCabs.Fleet.Specs/EveryCall.cs
b606dbad71270c42ade8fc3e77d518bc5415a7037b83c0f91f3c54fa1aeea04f  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
8c70cbb8764d23810882ee705629350fe1a89c9d9d6df4a56607a1e6fd1eeb53  tests/CritterCabs.Fleet.Specs/FleetHost.cs
a5b2dd971bb48505302c83999ec75bc37a7c9e944cb43859f61a4557310a27d0  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
47bb5bd55fe3f3385a05d0f843992c804e44766379e2e57d3a504bac6734a464  tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 295`, `failed: 0`, `succeeded: 245` and `skipped: 50`. The 245 are the 61 specs of chapter 1, the 102 of the ride's eleven slices, and 82 tests. Thirty-three of the tests are new: ten in `EveryCall` and three in `EveryEndpoint` of Fleet, eight in `WithoutDispatch`, one in `NextRide`, three in `EveryCall` and three in `WithoutFleet` of Dispatch, three in `TwiceOrAtOnce`, and two in `OfferingARide`. `A_ride_is_offered_to_a_cab` in `WholeCompany` goes on to the yes, and is now `A_ride_gets_a_cab`. `A_lapse_waits_for_a_database_that_is_away` is now `A_lapse_waits_for_as_long_as_it_can_t_be_saved`. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `AcceptOffer`, `ConfirmRide`, `ReleaseCab`, `AssignRide` and `TurnDownOffer`, from the first file.
6. All 163 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  accepts the offer OK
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
  ignores a confirmation that comes after the release OK
  ignores a driver who got past the check OK
  ignores a look planned before the last offer OK
  ignores a no that comes after the lapse OK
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
  leaves the next shift alone OK
  leaves the ride with the cab that has it OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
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
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a ride dispatch does not know OK
  refuses a ride dispatch does not know OK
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
  refuses once the time is over OK
  refuses the same ride from another address OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  releases a cab that is on its way OK
  releases a cab whose yes came too late OK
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
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  tells a late cab only that it is too late OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-5.md --base BASE --against HEAD` exits 0. A line for each of the 45 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the slices in which a driver says yes and gets the ride, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 4. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided before this pass, on cards on 2026-12-25: this session has these five slices, and a message in Dispatch that loses to others four times is tried again later. On a card on 2026-12-26, after the look-over: that later try comes every 5 seconds until it works, and not once, and this handoff was mended before its merge. The other entries under "Accept an offer, and Assign the ride" in `docs/rulings/box-3.md` are ruled by this freeze.
- **How it works.** The driver's yes is a call to Fleet, which judges the time and hands it to the cab. The cab records it and has a claim on the ride. An ordinary handler brings the yes to Dispatch, where the ride decides. Dispatch's word goes back the same way.

| The driver's yes | Fleet's answer, and what the cab does |
|---|---|
| Comes while the offer is open | 202. The cab records it, and Dispatch is told |
| Came in time, and gets to the cab after the offer's end | 202. The cab records it all the same |
| Comes again, after the first counted | 202. Nothing more happens |
| Comes at the second the offer's time is over, or later | 409, "This offer is not open to cab 12" |
| Is for an older offer, or one of a shift that has ended | 409, the same |
| Names a cab that Fleet doesn't know | 404 |

| The yes reaches a ride that | What Dispatch does |
|---|---|
| Has this very offer open | Gives the cab the ride, and confirms it with the customer's address |
| Has given itself to this cab by this yes | Nothing |
| Has let the offer lapse, or has another cab | Releases the cab: "Too late" |
| Was cancelled before a cab had it | Releases the cab, with the reason of the cancel |

| A cab that gets an offer and | What happens |
|---|---|
| Is off shift, has a ride or another offer, by what Fleet has saved | Fleet refuses in the same call, and the ride looks on at once |
| Passed that check, and got another offer first | The cab says no to Dispatch by itself, and the ride looks on at once |

| When this is down | What happens to a yes, a no, a confirmation or a release |
|---|---|
| The other service | Sent again every 5 seconds until it has answered |
| The service that sends it | Sent when it is back, since it is saved |
| PostgreSQL | Tried for 8 seconds on the spot in Fleet, and then every 5 seconds until it is back |
| Nothing, but the PC sleeps or a service stands still for over a minute | Wolverine stops it, and it is tried again in the same way |

- **Mended after the look-over.** It found three rare ways to lose a yes or a confirmation for good, so that a cab stayed claimed or its driver never got the address:
  - **A client that never connects.** When a service makes its first two gRPC calls at the same instant, its client can be left in a state in which every call fails until the service starts again. That is [grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777), still open, and not Wolverine's. It came up once, by chance: all 96 searches of a Dispatch failed. In 41 starts aimed at it, it did not come up again, so no trial of the services shows that the mend ends it. The mend rests on reading the code: `AddCallsTo` now gives the client an `HttpClientHandler`, for which `Grpc.Net.Client` makes nothing that two calls could share. The second look-over then forced the state by hand, in a small program with Grpc.Net.Client 2.76.0. Every call of such a client failed with the same error, and with an `HttpClientHandler` there was no such state to force.
  - **A message that takes more than a minute.** Wolverine stops it, and nothing tried it again. One of two copies of Fleet was frozen for 85 seconds, and a yes and a confirmation went to the dead letters. A second freeze lost nothing. Both services now try such a message again, as they do when PostgreSQL is away.
  - **A yes that loses after PostgreSQL was away.** Wolverine counts the tries of all its rules together, so the one later try could be used up before the first clash. It was shown with the spec host only. The later try now comes every 5 seconds until it works.
- **What is worth Erik's look.**
  - **A cab that has a ride keeps it.** The pick-up, the drop-off and the cancel come later. Until then its driver can't end the shift, and the ride stays at "On the way".
  - **Nothing shows a driver the offer yet.** See the terminal is the next session. The end-to-end test takes the offer's id from the database.
  - **Every start of Fleet now needs an address of Dispatch,** as Dispatch needs Fleet's, and `codegen write` does too. The AppHost gives both.
  - **A cab that comes free can stand for half a minute** when more customers wait than cabs are free, since each ride looks only every 30 seconds. It was 23 seconds as the median, and up to 47. It is in `docs/open-items.md`.
  - **A minute instead of an hour.** PostgreSQL can stop after it has saved a message and before it says so. Wolverine looks for such a message only once it is an hour old. In a trial one ride of 30 stood still that way, so both services now look after a minute.
  - **An end of the shift can pass a yes,** when PostgreSQL is away for more than 8 seconds between the two. The yes is then ignored, the offer lapses, and the ride goes to another cab. The driver has gone home by then.
  - **Five specs more than were modelled.** Three hold what the yes is judged by: the very second, the end of the shift, and a yes that was in time and got to the cab late. One holds what a late cab is told, and one that a ride has one row of looks.
- **Not chosen:**
  - **Asking Dispatch in the driver's own call.** The driver would have the address in one step. But the cab, or the call, would wait for Dispatch, and with Dispatch down no yes would count.
  - **Judging the time again at the cab.** A yes that was in time could still be lost on the way between two copies of Fleet.
  - **Only the check in the call, and no no from the cab.** Offers of the same instant all pass that check. With 25 rides and 25 cabs that came one by one, 13 rides had a cab after 107 seconds.
  - **Letting every look go on.** Each no would add a row of looks. The 25 rides then had their cabs after 42 seconds and not 72, but 157 looks were left over at the end. With 90 rides and 30 cabs it was no quicker, and 5 of Dispatch's messages clashed.
  - **Making the client when the service starts,** before any call. That keeps two first calls apart too, but the specs that run both services set the other one's address only later, and 8 of them failed.
  - **Dispatch's rule for PostgreSQL in Fleet.** It puts a failed message aside at once, so an end of the shift could pass a yes after a failure of a tenth of a second.
- **Tried with both services as programs of their own, before the mend,** each with its own database, and drivers who say yes to 85 of 100 offers after up to 6 seconds:

| What was done | Rides with a cab |
|---|---|
| 25 rides wait, and 25 cabs come one by one | 25, after 72 seconds |
| The same with two copies of each service | 25, after 67 seconds |
| 90 rides wait, and 30 cabs come one by one | 30, after 64 seconds |
| 30 rides and 30 cabs. Dispatch is killed while yeses are on their way, and started again | 29 when the trial ended after 65 seconds. The last waited for a message of the killed Dispatch, which is handed on after a minute |
| The same with Fleet | 30, after 94 seconds |
| The same with both | 30, after 98 seconds |
| Two copies of each, and one of each is killed for good | 30, after 67 seconds |
| PostgreSQL is killed, and started again 8 seconds later, twice | 30, after 49 seconds, and 30, after 48 |

- **In all of them** every cab that said yes was confirmed or released, no ride had two cabs, no cab had a ride that Dispatch gave to another, and nothing went to the dead letters. Without a kill, the cab was confirmed 0.02 seconds after its driver's yes, as the median.
- **Tried again after the mend,** with 24 rides and 24 cabs:

| What was done | Rides with a cab |
|---|---|
| One of two copies of Fleet stands still for 85 seconds | 23 when the trial ended. The last was still looking |
| One of two copies of each service stands still for 85 seconds | 24 |
| Both services and PostgreSQL stand still for 66 seconds, as when the PC sleeps | 24, after 138 seconds |
| PostgreSQL is killed, and started again 8 seconds later, twice | 24, after 67 seconds |
| Both services are killed, and started again | 24, after 100 seconds |

- **In these too** every cab that said yes was confirmed or released, and no ride had two cabs. One message went to the dead letters, an offer that was on its way when the PC slept. Its time was over by then, and the ride went to another cab.
- **The cab's side was reviewed** on Erik's PC on 2026-12-26 with the skill `wolverine-handlers-actors`, over pass 4's code and what was planned here. Its three findings are in this handoff: Fleet tries on the spot before it puts a message aside, the cab returns its messages in `OutgoingMessages`, and the cab keeps the ride's id of its offer.
- **What the specs and tests don't catch.** A hundred and fifteen faults were put into the code one at a time, and the specs and tests catch 110. Two of those got past the first draft: a cab whose next ride was never confirmed, and a ride that looked on once it had a cab. The 22 in files that the mend changed were tried on the mended files, and the others only before it. These five are not caught. The code handles the first four: a search that comes after "No cab found" and records it a second time, an offer that waits longer than 5 seconds for a silent Fleet, a yes that waits as long for a silent Dispatch, and a mark in a cab's row that stays too long and then changes nothing. The fifth is a client without the `HttpClientHandler`, since what it prevents comes up too rarely for a test.
- **The canvas and the board files** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 213.
- Not in this pass: a driver's no, the cancel, the pick-up and the drop-off, a view for the terminal, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-26, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - On the mended files the whole suite ran 8 times, two runs side by side, since the hosts of the specs change. Every run gave 245 passed, 50 skipped and none failed, in 70 to 87 seconds. Before the mend it ran 20 times, also without a failure.
  - The changed board files were imported again: nine slices each, with 65 specs and 87.
  - The import was not run again after the mend, which leaves the board files as they were.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **One new gap in a JasperFx product** came up in the look-over. An actor tries a message again once when it clashes with another one for the same actor, by a rule that Wolverine gives it. That rule wins over the ones in `Program.cs`, so a clash on the second try or a later one is a dead letter, whatever the service asks for. The second look-over saw that also after one try that failed since PostgreSQL was away, and after one that was stopped. So a yes can still be lost that way. As far as the code shows, a cab can clash like that only while two copies of Fleet hold it. It was seen in Fleet's spec host, with a save made to clash, and has no repro of its own yet. The draft is with the others that wait for Erik's word. The hour before a saved message is looked for is a documented setting, and no gap.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run in the cloud, since they are not there. The review above ran on Erik's PC.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 05:19, on 2026-12-26 | `wolverine-handlers-actors` | The cab's side of pass 4, and the plan for a yes, on Erik's PC | Nothing | The three points above |
| 06:26, on 2026-12-26 | `handoff-lint` | This handoff, as a draft, and the 45 files placed or patched from it in a clean clone | Nothing | No findings |
| 03:05, on 2026-12-27 | `handoff-lint` | The same, after the mend | Nothing | No findings |
| 03:15, on 2026-12-27 | `handoff-lint` | The same, after three sentences here were put right by the second look-over | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors, its sagas, its scheduled messages, its error handling, its durable messages, its gRPC support or its HTTP endpoints, Marten's concurrency, or Bobcat specs, only to review the frozen code once it is placed and checked. `wolverine-handlers-actors` is one of them. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Contracts/Protos/dispatch.proto`

````protobuf
syntax = "proto3";

package crittercabs;

import "google/protobuf/empty.proto";

option csharp_namespace = "CritterCabs.Contracts";

// What Fleet tells Dispatch. An id is a GUID, written as text
service DispatchCalls {
  // A driver said yes. The answer says only that the yes is saved. Dispatch then decides who has the ride, and calls Fleet to
  // confirm it to the cab or to release the cab. The same yes changes nothing the second time, so it is sent until it is answered
  rpc TakeYes (CabYes) returns (google.protobuf.Empty);

  // A cab could not take an offer that Fleet had passed on to it, since another offer got there first. Dispatch looks for the next
  // cab at once. It is sent until it is answered too
  rpc TakeNo (CabNo) returns (google.protobuf.Empty);
}

message CabYes {
  // A ride that Dispatch doesn't know is answered with NOT_FOUND
  string ride_id = 1;

  // The offer that the driver said yes to. The same cab can have had an earlier offer of the ride
  string offer_id = 2;
  string cab_id = 3;
}

message CabNo {
  string ride_id = 1;
  string offer_id = 2;
  string cab_id = 3;
}
````

## Appendix B — `src/CritterCabs.ServiceDefaults/Calls.cs`

````csharp
using Grpc.Core;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Wolverine.ErrorHandling;
using Wolverine.Grpc.Client;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// What each service does to call the other, by gRPC.
/// </summary>
public static class Calls
{
    /// <summary>The other service answers in milliseconds, and each call is made again later, so there is no point in a long wait</summary>
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    /// <summary>
    /// A client of the other service. Its address is read here and not with the first call, or this service would start without
    /// one and lose each message for the other to the dead letters.
    /// </summary>
    public static void AddCallsTo<TClient>(this IHostApplicationBuilder builder, string service) where TClient : ClientBase
    {
        var address = new Uri(builder.Configuration[$"Services:{service}"]
                              ?? throw new InvalidOperationException($"{service}'s address is missing. It is the setting Services:{service}"));

        // With the handler that Grpc.Net.Client takes by itself, two first calls at the same instant can leave this service with a
        // client that never connects, until it starts again (grpc/grpc-dotnet issue 2777). An HttpClientHandler has nothing that the
        // two could share
        builder.Services.AddWolverineGrpcClient<TClient>(client => client.Address = address)
            .HttpClientBuilder!.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler());

        // WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the
        // first. This one is made for each handler. It goes once Wolverine does that itself (spikes/06-proto-contracts/FINDINGS.md)
        var name = typeof(TClient).FullName!;
        builder.Services.Configure<GrpcClientFactoryOptions>(name, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
            InterceptorScope.Client,
            services => new WolverineGrpcClientPropagationInterceptor(
                services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
    }

    /// <summary>
    /// For the handler of a message that somebody waits for: it makes its call again until the other service has answered, however
    /// long that takes. What the other refuses goes to the dead letters, since the same call would be refused again.
    /// </summary>
    public static void SendUntilItArrives(this HandlerChain chain) =>
        chain.OnException<Exception>(e => e is not (KeyNotFoundException or ArgumentException))
            .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));

    /// <summary>Refuses a call with an id that can't be read</summary>
    public static void CheckIds(params ReadOnlySpan<string> ids)
    {
        foreach (var id in ids)
            if (!Guid.TryParse(id, out _)) throw new ArgumentException($"\"{id}\" is not an id");
    }
}
````

## Appendix C — `src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs`

````csharp
using CritterCabs.Contracts;
using Wolverine.Grpc;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Dispatch's side of dispatch.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request. The checks of a call are beside its handler, as in Fleet.
/// </summary>
[WolverineGrpcService]
public abstract class DispatchGrpcService : DispatchCalls.DispatchCallsBase;
````

## Appendix D — `tests/CritterCabs.Dispatch.Specs/EveryCall.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every gRPC call refuses, whichever slice it belongs to: a request that no handler could read. A new call adds a
/// test here.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class EveryCall(DispatchHost dispatch)
{
    private const string Id = "01a2dfb6-5c00-7000-8000-0000000000a1";

    [Test]
    [Arguments("", Id, Id, "")]
    [Arguments(Id, "f1", Id, "f1")]
    [Arguments(Id, Id, "12", "12")]
    public async Task An_answer_to_an_offer_that_can_t_be_read_is_refused(string ride, string offer, string cab, string wrong)
    {
        var yes = await Assert.That(async () => await dispatch.Calls().TakeYesAsync(new CabYes { RideId = ride, OfferId = offer, CabId = cab })).Throws<RpcException>();
        var no = await Assert.That(async () => await dispatch.Calls().TakeNoAsync(new CabNo { RideId = ride, OfferId = offer, CabId = cab })).Throws<RpcException>();

        await Assert.That(new[] { yes!.Status, no!.Status }.Select(status => (status.StatusCode, status.Detail)))
            .IsEquivalentTo(Enumerable.Repeat((StatusCode.InvalidArgument, $"\"{wrong}\" is not an id"), 2));
    }
}
````

## Appendix E — `tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Assign the ride. A cab's yes reaches Dispatch, which alone decides who has the ride.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("AssignRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(AssignRide), Chapter = "Cab ride")]
public class AssignRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task assigns_the_ride_to_the_cab_that_says_yes()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenEventsOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        ThenDispatchConfirms(sentAt: Jan(4, 8, 0, 11));
    }

    [Test]
    public async Task takes_a_yes_that_was_on_its_way_for_5_seconds()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 34));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenEventsOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 34)));
        ThenDispatchConfirms(sentAt: Jan(4, 8, 0, 34));
    }

    [Test]
    public async Task ignores_a_yes_that_comes_after_the_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 38));
    }

    [Test]
    public async Task leaves_the_ride_with_the_cab_that_has_it()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 46)));
        GivenTheTimeIs(Jan(4, 8, 0, 48));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 48));
    }

    [Test]
    public async Task ignores_a_yes_to_an_earlier_offer_to_the_same_cab()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 38));
    }

    [Test]
    public async Task ignores_a_yes_to_a_cancelled_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 8)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 10));
    }

    [Test]
    public async Task tells_a_late_cab_only_that_it_is_too_late()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 46)),
            new RideCancelled(Ride1, "Cab can't come", Jan(4, 8, 2)));
        GivenTheTimeIs(Jan(4, 8, 2, 2));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 2, 2));
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 13));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakeYesAsync(Yes(Ride99, Offer1, Cab12)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }

    // The request that a call of Fleet's brings. See ReceiveOfferSpecs in Fleet for why the act is not the call itself
    private static CabYes Yes(Guid ride, Guid offer, Guid cab) => new() { RideId = $"{ride}", OfferId = $"{offer}", CabId = $"{cab}" };

    [StepText("Dispatch confirms the ride to cab 12")]
    private void ThenDispatchConfirms(DateTimeOffset sentAt)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch confirms the ride to cab 12");
        Check("confirmation", new RideConfirmation
        {
            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Address = "1 Quay Street", SentAt = sentAt.ToTimestamp()
        }, Fleet.Confirmations.Count == 1 ? Fleet.Confirmations[0] : null);
        Check("releases", 0, Fleet.Releases.Count);
    }

    [StepText("Dispatch releases cab 12: {reason}")]
    private void ThenDispatchReleasesCab12(string reason, DateTimeOffset sentAt)
    {
        using var step = ScenarioRecorder.Step("Then", $"Dispatch releases cab 12: {reason}");
        Check("release", new CabRelease
        {
            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Reason = reason, SentAt = sentAt.ToTimestamp()
        }, Fleet.Releases.Count == 1 ? Fleet.Releases[0] : null);
        Check("confirmations", 0, Fleet.Confirmations.Count);
    }

    [StepText("Dispatch tells no cab anything")]
    private void ThenDispatchTellsNoCab()
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch tells no cab anything");
        Check("confirmations and releases", 0, Fleet.Confirmations.Count + Fleet.Releases.Count);
    }
}
````

## Appendix F — `tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Take a cab's no. The driver declined, or Fleet refused the offer. Dispatch looks for the next cab at once.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TurnDownOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TurnDownOffer), Chapter = "Cab ride")]
public class TurnDownOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task moves_on_when_the_driver_declines()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenEventsOn<Ride>(Ride1, new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        ThenMessageSent(new FindCab(Ride1, Offer1));
        ThenDispatchAsks(1);
    }

    [Test]
    public async Task moves_on_when_fleet_refuses_the_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });

        ThenEventsOn<Ride>(Ride1, new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
        ThenMessageSent(new FindCab(Ride1, Offer1));
        ThenDispatchAsks(1);
    }

    [Test]
    public async Task ignores_a_no_that_comes_after_the_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task leaves_a_second_offer_to_the_same_cab_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 13));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakeNoAsync(new CabNo { RideId = $"{Ride99}", OfferId = $"{Offer1}", CabId = $"{Cab12}" }));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }
}
````

## Appendix G — `tests/CritterCabs.Fleet.Specs/FakeDispatch.cs`

````csharp
using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Dispatch as Fleet sees it: it takes what a cab says. The tests that run both services hold that the real one hears the same
/// calls.
/// </summary>
public class FakeDispatch : DispatchCalls.DispatchCallsClient
{
    public List<CabYes> Yeses { get; } = [];
    public List<CabNo> Nos { get; } = [];

    /// <summary>What the next call fails with. None, unless a test says so</summary>
    public Exception? Fails { get; set; }

    public void Forget()
    {
        Yeses.Clear();
        Nos.Clear();
        Fails = null;
    }

    public override AsyncUnaryCall<Empty> TakeYesAsync(CabYes request, CallOptions options) => Take(request, Yeses);

    public override AsyncUnaryCall<Empty> TakeNoAsync(CabNo request, CallOptions options) => Take(request, Nos);

    private AsyncUnaryCall<Empty> Take<T>(T request, List<T> heard)
    {
        var answer = Task.FromResult(new Empty());
        if (Fails is { } failure) answer = Task.FromException<Empty>(failure);
        else heard.Add(request);

        Fails = null;
        return new(answer, Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
    }
}
````

## Appendix H — `tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs`

````csharp
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using JasperFx.Core;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine;
using Wolverine.Configuration;
using Wolverine.Runtime;
using Wolverine.Runtime.Handlers;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// A driver's yes is not lost when Dispatch does not answer, when PostgreSQL is away, or when Fleet itself stops. No slice says
/// so, so these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class WithoutDispatch(FleetHost fleet) : FleetSpec(fleet)
{
    private static readonly NpgsqlException Away = new("Exception while reading from stream", new EndOfStreamException());

    // In the dead letters, the cab would have the ride until the office cancels it
    [Test]
    public async Task A_yes_that_does_not_reach_Dispatch_is_sent_again()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));
        Dispatch.Fails = new RpcException(new Status(StatusCode.Unavailable, "Dispatch is down"));

        await PublishAsync(new SendYes(Ride1, Offer1, Cab12));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), 5.Seconds());
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        await Assert.That(() => Dispatch.Yeses.Count).Eventually(yeses => yeses.IsEqualTo(1), 20.Seconds());
    }

    // The first answer is the one to a wrong call. The same call would be refused for ever
    [Test]
    [Arguments(typeof(SendYes))]
    [Arguments(typeof(SendNo))]
    public async Task What_a_cab_says_is_sent_until_Dispatch_has_answered(Type message)
    {
        var handlers = AlbaHost.Services.GetRequiredService<HandlerGraph>();
        handlers.HandlerFor(message); // It gets its rules here, unless a message has come before
        var chain = handlers.ChainFor(message)!;

        await Assert.That(TriesAgain(chain, new KeyNotFoundException("There is no such ride"))).IsFalse();
        await Assert.That(TriesAgain(chain, new ArgumentException("\"f1\" is not an id"))).IsFalse();
        foreach (var failure in new Exception[] { new RpcException(Status.DefaultCancelled), new TimeoutException(), new OperationCanceledException(), Away })
            await Assert.That(TriesAgain(chain, failure)).IsTrue().Because(failure.GetType().Name);

        static bool TriesAgain(HandlerChain chain, Exception failure) =>
            chain.Failures.Any(rule => rule.TryCreateContinuation(failure, new Envelope { Attempts = 10_000 }, out _));
    }

    // The driver says yes and ends the shift 2 seconds later. If the yes had to wait for a later try, the end would pass it, and
    // the yes would be ignored
    [Test]
    public async Task A_yes_keeps_its_turn_while_the_database_is_away()
    {
        await GivenAnOfferAsync();
        (NextSave.Fails, NextSave.More) = (Away, 2);

        await PublishAsync(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));
        await PublishAsync(new EndShift(Cab12, Shift1, Jan(4, 8, 0, 12)));
        await PublishAsync(new EnterZone(Cab12, Shift1, "Station", Jan(4, 8, 0, 14)));

        await Assert.That(LastEventsAsync).Eventually(events => events.IsEqualTo("OfferAccepted, ZoneEntered"), 20.Seconds());
    }

    // A message is stopped after a minute, also one that the PC slept through
    [Test]
    [Arguments("PostgreSQL is away")]
    [Arguments("It took a minute")]
    public async Task A_yes_waits_for_as_long_as_it_can_t_be_saved(string why)
    {
        await GivenAnOfferAsync();
        (NextSave.Fails, NextSave.More) = (why == "It took a minute" ? new OperationCanceledException() : Away, 5);

        await PublishAsync(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), 20.Seconds());
    }

    // In memory, it would end with the process. The second is for a save that PostgreSQL finished, and could not say so
    [Test]
    public async Task What_a_cab_says_is_saved()
    {
        var queue = new MessageBus(Runtime).PreviewSubscriptions(new SendYes(Ride1, Offer1, Cab12)).Single().Destination!;

        await Assert.That(Runtime.Endpoints.EndpointFor(queue)!.Mode).IsEqualTo(EndpointMode.Durable);
        await Assert.That(Runtime.Options.Durability.InboxStaleTime).IsEqualTo(1.Minutes());
    }

    [Test]
    public async Task Fleet_without_Dispatch_s_address_does_not_start() =>
        await Assert.That(async () => await Alba.AlbaHost.For<Program>(builder => builder.UseSetting("ConnectionStrings:Fleet", "Host=nowhere")))
            .Throws<InvalidOperationException>().WithMessage("Dispatch's address is missing. It is the setting Services:Dispatch");

    private IWolverineRuntime Runtime => AlbaHost.Services.GetRequiredService<IWolverineRuntime>();

    private async Task GivenAnOfferAsync()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));
    }

    private async Task<string> LastEventsAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        return string.Join(", ", (await session.Events.FetchStreamAsync(Cab12)).Skip(3).Select(e => e.EventType.Name));
    }

    // Not with a step: that would wait until the message is handled
    private Task PublishAsync(object message) => new MessageBus(Runtime).PublishAsync(message).AsTask();

    private async Task<(int Waiting, int Dead)> CountAsync()
    {
        var counts = await Runtime.Storage.Admin.FetchCountsAsync();
        return (counts.Scheduled, counts.DeadLetter);
    }
}
````

## Appendix I — `tests/CritterCabs.Fleet.Specs/NextRide.cs`

````csharp
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using JasperFx.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Runtime;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// A cab keeps nothing of its last ride for the next one. Otherwise the next driver would get no address, or could not be
/// released. No slice says so, since each is about one ride, so this is a test and not a spec of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class NextRide(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task A_cab_s_next_ride_is_confirmed_and_released_as_the_first_was()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 5)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 20)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 30, 30), Jan(4, 8, 30)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 30, 10)));
        GivenTheTimeIs(Jan(4, 8, 30, 11));

        var bus = new MessageBus(AlbaHost.Services.GetRequiredService<IWolverineRuntime>());
        await bus.PublishAsync(new ConfirmRide(Cab12, Offer2, Ride2, "2 Quay Street", Jan(4, 8, 30, 11)));
        await bus.PublishAsync(new ReleaseCab(Cab12, Offer2, Ride2, "Customer cancelled", Jan(4, 8, 30, 11)));

        await Assert.That(LastEventsAsync).Eventually(events => events.IsEqualTo("RideConfirmed, CabReleased"), 10.Seconds());
    }

    private async Task<string> LastEventsAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        return string.Join(", ", (await session.Events.FetchStreamAsync(Cab12)).Skip(9).Select(e => e.EventType.Name));
    }
}
````

## Appendix J — `tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Accept an offer. The driver says yes. The cab is taken from here on, and the ride is its own once Dispatch confirms
// it.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("AcceptOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(AcceptOffer), Chapter = "Cab ride")]
public class AcceptOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task accepts_the_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        ThenDispatchHears(new CabYes { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task takes_a_yes_that_gets_to_the_cab_after_the_offer_s_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 33));

        await WhenReceived(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 28)));

        ThenEventsOn<Cab>(Cab12, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 33)));
        ThenDispatchHears(new CabYes { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task refuses_once_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_at_the_second_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_cab_does_not_have()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_driver_declined()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 5)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_after_the_end_of_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 5)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_to_an_earlier_offer_of_the_same_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab99, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task ignores_a_yes_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 9)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenHandled<AcceptOffer>();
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
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 15));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<AcceptOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
````

## Appendix K — `tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Confirm the ride to the cab. The cab learns that the ride is its own, and where to go.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ConfirmRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ConfirmRide), Chapter = "Cab ride")]
public class ConfirmRideSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task gives_the_cab_the_address()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenEventsOn<Cab>(Cab12, new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
    }

    [Test]
    public async Task ignores_a_confirmation_that_comes_after_the_release()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenHandled<ConfirmRide>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenHandled<ConfirmRide>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await WhenCalled(new ConfirmRide(Cab99, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such cab");
        ThenNothingCaused();
    }

    // The request that a call of Dispatch's brings. See ReceiveOfferSpecs for why the act is not the call itself
    private Task WhenTold(ConfirmRide command) => WhenReceived(Request(command));

    private Task WhenCalled(ConfirmRide command) => WhenCalled("Dispatch calls Fleet", async () => await Calls.ConfirmRideAsync(Request(command)));

    private static RideConfirmation Request(ConfirmRide command) => new()
    {
        CabId = command.CabId.ToString(), OfferId = command.OfferId.ToString(), RideId = command.RideId.ToString(),
        Address = command.Address, SentAt = command.SentAt.ToTimestamp()
    };
}
````

## Appendix L — `tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Release a cab. The ride is not this cab's, or no longer: its yes came too late, or the ride was cancelled. The cab
// keeps its place in the zone, unless it can't come.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ReleaseCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReleaseCab), Chapter = "Cab ride")]
public class ReleaseCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task releases_a_cab_whose_yes_came_too_late()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 32));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Too late", Jan(4, 8, 0, 32)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Too late", Jan(4, 8, 0, 32)));
    }

    [Test]
    public async Task releases_a_cab_that_is_on_its_way()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
    }

    [Test]
    public async Task takes_an_open_offer_back()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
    }

    [Test]
    public async Task ignores_a_release_once_the_customer_is_on_board()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_a_second_offer_of_the_same_ride_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Too late", Jan(4, 8, 0, 37)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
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
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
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
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await WhenCalled(new ReleaseCab(Cab99, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such cab");
        ThenNothingCaused();
    }

    // The request that a call of Dispatch's brings. See ReceiveOfferSpecs for why the act is not the call itself
    private Task WhenTold(ReleaseCab command) => WhenReceived(Request(command));

    private Task WhenCalled(ReleaseCab command) => WhenCalled("Dispatch calls Fleet", async () => await Calls.ReleaseCabAsync(Request(command)));

    private static CabRelease Request(ReleaseCab command) => new()
    {
        CabId = command.CabId.ToString(), OfferId = command.OfferId.ToString(), RideId = command.RideId.ToString(),
        Reason = command.Reason, SentAt = command.SentAt.ToTimestamp()
    };
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-5-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 5 — report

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
