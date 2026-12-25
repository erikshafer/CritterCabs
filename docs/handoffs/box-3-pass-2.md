# Box 3 · pass 2 — Find a free cab

*Drafted 2026-12-24 in a cloud thread, after pass 1's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-2-find-a-free-cab`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build Find a free cab, the third slice of the ride, so that its 19 specs pass. Dispatch asks Fleet for a free cab for one ride, and Fleet answers with the one that comes first. It is the first call between the two services, by gRPC.

The other 109 specs of chapter 2 stay pending. No ride asks yet, since the ride's own part is the next slice, so every ride stays at "Looking for a cab". This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place fifteen files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Eleven of them are new. The other four are there already, and the command writes over them. Make the two new folders first.

```sh
mkdir -p src/CritterCabs.Contracts/Protos tests/CritterCabs.EndToEnd.Specs
```

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Contracts/CritterCabs.Contracts.csproj` | New. The project that compiles the `.proto` file, once for both services |
| B | `src/CritterCabs.Contracts/Protos/fleet.proto` | New. What Dispatch asks of Fleet |
| C | `src/CritterCabs.Contracts/Zones.cs` | New. The one list of zones |
| D | `src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs` | The row for each cab on shift, the projection that keeps it, and the handler that answers a search |
| E | `src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs` | New. The proto stub, and what it refuses |
| F | `src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs` | New. When an offer is over, for all of Fleet |
| G | `src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs` | New. The end in Dispatch that asks |
| H | `src/CritterCabs.Dispatch/Program.cs` | Dispatch saves its own messages, gets its client for Fleet, and does not start without Fleet's address |
| I | `tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs` | The 19 specs, as steps |
| J | `tests/CritterCabs.Fleet.Specs/EveryCall.cs` | New. What every gRPC call refuses |
| K | `tests/CritterCabs.Fleet.Specs/FleetHost.cs` | The shared clock for Marten too, and a client for the calls |
| L | `tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs` | New. Fleet down, Fleet silent, Fleet's address missing, and the message that is saved |
| M | `tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj` | New. The project that runs both services |
| N | `tests/CritterCabs.EndToEnd.Specs/BothServices.cs` | New. Both services, with a real port between them |
| O | `tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs` | New. Four end-to-end tests |

**Then delete two files,** and commit that. They are the two copies of the list of zones, which is in the contracts project now.

```sh
git rm src/CritterCabs.Dispatch/Features/CabRide/Zones.cs src/CritterCabs.Fleet/Features/CabShift/Zones.cs
```

**Then patch twelve files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-2.md | git apply
```

| File | Change |
|---|---|
| `CritterCabs.slnx` | The two new projects |
| `CritterCabs.Dispatch.csproj` | The contracts project, and WolverineFx.Grpc |
| `RequestRide.cs` | The list of zones comes from the contracts project |
| `CritterCabs.Fleet.csproj` | The contracts project, and WolverineFx.Grpc |
| `CabRideModel.cs` | The five new specs, as the import wrote them, with the stream of `CabCommissioned` put back |
| `CabOnShift.cs` | The office's board asks `OfferTime` too |
| `EnterZone.cs` | The list of zones comes from the contracts project |
| `StartShift.cs` | The same |
| `Program.cs` of Fleet | The new projection, and gRPC |
| `DispatchHost.cs` | An address for Fleet |
| `FleetSpec.cs` | A client for the calls |
| `Known.cs` | The ids of two more rides and offers |

```patch
diff --git a/CritterCabs.slnx b/CritterCabs.slnx
index b53f2d5..5b5fb55 100644
--- a/CritterCabs.slnx
+++ b/CritterCabs.slnx
@@ -2,2 +2,3 @@
   <Folder Name="/src/">
+    <Project Path="src/CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
     <Project Path="src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
@@ -7,2 +8,3 @@
     <Project Path="tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj" />
+    <Project Path="tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj" />
     <Project Path="tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj" />
diff --git a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
index a6b1ac3..863636f 100644
--- a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
+++ b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
@@ -8,2 +8,6 @@
 
+  <ItemGroup>
+    <ProjectReference Include="../CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
+  </ItemGroup>
+
   <ItemGroup>
@@ -11,2 +15,3 @@
     <PackageReference Include="WolverineFx" />
+    <PackageReference Include="WolverineFx.Grpc" />
     <PackageReference Include="WolverineFx.Http" />
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs b/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
index 9fa1d1a..b791ab5 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
@@ -1 +1,2 @@
+using CritterCabs.Contracts;
 using JasperFx.Events;
diff --git a/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj b/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
index 9466a21..b13e5b0 100644
--- a/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
+++ b/src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
@@ -8,2 +8,6 @@
 
+  <ItemGroup>
+    <ProjectReference Include="../CritterCabs.Contracts/CritterCabs.Contracts.csproj" />
+  </ItemGroup>
+
   <ItemGroup>
@@ -12,2 +16,3 @@
     <PackageReference Include="WolverineFx.Actors" />
+    <PackageReference Include="WolverineFx.Grpc" />
     <PackageReference Include="WolverineFx.Http" />
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 74377c3..a669f6b 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -46,2 +46,17 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("FreeCab/looks in the ride s own zone first", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Airport", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/counts waiting from when the cab entered the zone", new SpecificationBody
@@ -62,2 +77,17 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("FreeCab/counts waiting by fleet s own clock", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded cab 12's start at 07:00:00, though its terminal says 06:00:00, and each other event at the time it carries",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/keeps its place when it reports the same zone again", new SpecificationBody
@@ -108,2 +138,17 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("FreeCab/finds no cab when the only free one said no", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:11. Fleet recorded each event at the time it carries. It names cab 12 as asked already, and as one that said no",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.None, SpecificationMatchMode.Exact),
+                ],
+            })
             .LinksToSpecification("FreeCab/looks for a cab that was not asked yet first", new SpecificationBody
@@ -137,2 +182,16 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("FreeCab/finds a cab at the second its offer s time is over", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:30. Fleet recorded each event at the time it carries. It names cab 12 as asked already",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T08:00:30Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/leaves out a cab with a ride", new SpecificationBody
@@ -223,2 +282,21 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("FreeCab/counts from a lapse when it then loses a ride", new SpecificationBody
+            {
+                Note = "Dispatch asks for a cab in Harbour at 08:00:00. Fleet recorded each event at the time it carries. Nobody answered the first offer",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d9", ["driverNumber"] = "9", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2df9a-e4c0-7000-8000-0000000000f3", ["rideId"] = "01a2df9a-e4c0-7000-8000-0000000000a3", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:30:30Z", ["offeredAt"] = "2027-01-04T07:30:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T07:58:30Z", ["offeredAt"] = "2027-01-04T07:58:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["acceptedAt"] = "2027-01-04T07:58:20Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T07:59:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("FreeCab", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["zone"] = "Harbour", ["waitingSince"] = "2027-01-04T06:30:00Z" }),
+                ],
+            })
             .LinksToSpecification("FreeCab/sends a cab that can t come to the back", new SpecificationBody
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs b/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
index d4de46c..5a38098 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
@@ -23,3 +23,3 @@ public record CabOnShift(
     /// <summary>A cab is free again once its offer's time is over</summary>
-    public CabOnShift At(DateTimeOffset now) => HoldsUntil <= now ? Free() : this;
+    public CabOnShift At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? Free() : this;
 }
diff --git a/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs b/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
index b3743c3..80ef563 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
@@ -1 +1,2 @@
+using CritterCabs.Contracts;
 using Marten;
diff --git a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
index 492a6d1..91d13f9 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
@@ -1 +1,2 @@
+using CritterCabs.Contracts;
 using Marten;
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index c4b0f12..02ba0d3 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -1 +1,2 @@
+using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
@@ -6,2 +7,3 @@ using Marten;
 using Wolverine;
+using Wolverine.Grpc;
 using Wolverine.Http;
@@ -24,2 +26,5 @@ builder.Services.AddMarten(marten =>
 
+    // So is which of them are free, or Dispatch could find a cab that has just taken an offer
+    marten.Projections.Add<FreeCabProjection>(ProjectionLifecycle.Inline);
+
     // No two cabs share a number, and no two drivers do, even when both are saved at the same instant
@@ -48,2 +53,6 @@ builder.Services.AddWolverineHttp();
 
+// Dispatch calls by gRPC
+builder.Services.AddGrpc();
+builder.Services.AddWolverineGrpc();
+
 // A command that leaves a field out is refused, and not read as an empty id or the year 1
@@ -55,2 +64,3 @@ var app = builder.Build();
 app.MapWolverineEndpoints();
+app.MapWolverineGrpcServices();
 return await app.RunJasperFxCommands(args);
diff --git a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
index e042822..82439de 100644
--- a/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
+++ b/tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
@@ -25,2 +25,3 @@ public class DispatchHost : IAsyncInitializer, IAsyncDisposable
             .UseSetting("ConnectionStrings:Dispatch", _postgres.GetConnectionString())
+            .UseSetting("Services:Fleet", "http://fleet")
             .ConfigureLogging(logging => logging.ClearProviders())
diff --git a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
index 1c1d133..d5f0be2 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
@@ -4,2 +4,3 @@ using Bobcat.Engine;
 using Bobcat.Runtime;
+using CritterCabs.Contracts;
 using Wolverine.Bobcat.Http;
@@ -14,2 +15,5 @@ public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
 {
+    /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
+    protected FleetCalls.FleetCallsClient Calls { get; } = fleet.Calls();
+
     [Before(Test)]
diff --git a/tests/CritterCabs.Fleet.Specs/Known.cs b/tests/CritterCabs.Fleet.Specs/Known.cs
index bb720c1..bc160d5 100644
--- a/tests/CritterCabs.Fleet.Specs/Known.cs
+++ b/tests/CritterCabs.Fleet.Specs/Known.cs
@@ -17,3 +17,7 @@ public static class Known
     public static readonly Guid Ride1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a1");
+    public static readonly Guid Ride2 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a2");
+    public static readonly Guid Ride3 = Guid.Parse("01a2df9a-e4c0-7000-8000-0000000000a3");
     public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
+    public static readonly Guid Offer2 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f2");
+    public static readonly Guid Offer3 = Guid.Parse("01a2df9a-e4c0-7000-8000-0000000000f3");
     public static readonly Guid TerminalE12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000e12");
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `AGENTS.md` | The rows for `src/` and `tests/` under "Where things are" are replaced |
| `README.md` | "Where it stands", "What to expect", and the rows for `src` and `tests` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line, "Zones" and "The first gRPC slice" are replaced, and six points come in before "Dispatch decides" |
| `docs/state.md` | The first line under "Box" and good state 2 are replaced, the ledger gains a row at its end, and the slice goes from Handed off to Green |

```diff
-| `src/` | The services, one project each |
-| `tests/` | Their specs, one project for each service |
+| `src/` | The services, one project each, and one for what they have to agree on |
+| `tests/` | Their specs, one project for each service, and one that runs both together |
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Two of them are built in Dispatch, Request a ride and See a ride, and their 13 specs pass. The other 123 are pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. A customer can ask for a ride and see how it stands, but no cab is found for it yet, since the two don't call each other. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Three of them are built, Request a ride and See a ride in Dispatch and Find a free cab in Fleet, and their 32 specs pass. The other 109 are pending. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. A customer can ask for a ride and see how it stands. Dispatch can ask Fleet for a free cab by gRPC, but no ride does so yet, so no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2 |
-| [`tests`](tests) | The specs, one project for each service. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
-Request a ride and See a ride are built. The other 16 slices are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Request a ride, See a ride and Find a free cab are built. The other 15 slices are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **A search, as built.** Fleet keeps one row for each cab on shift, `FreeCab`, in the same transaction as the cab's events. A search takes the cabs with no ride and no open offer, leaves out those whose driver said no, and puts them in order: not asked yet, in the ride's zone, waiting longest, lowest number. It records nothing, so it can be asked again at any time.
+- **An offer that nobody answers leaves no event.** So the row is brought up to date when it is read, and again before the cab's next event. Without the second, a cab that let an offer pass and then lost a ride had its old place back.
+- **Marten's clock.** A cab's wait goes by the time at which Marten saved the event. Marten has a clock of its own for that, and does not use the one that the app registers. So the specs' host gives Marten the shared clock, and each spec of a wait sets the clock before each event.
+- **When Fleet does not answer.** `AskForCab` goes to an ordinary handler in Dispatch, which waits 5 seconds at most and brings `FleetAnswered` back. Down, silent or refused, it all comes back as "no cab", with a warning in the log.
+- **Dispatch's own messages are saved.** Dispatch was killed while 100 rides waited for Fleet's answer. With `UseDurableLocalQueues` all 100 were given the cab, 81 seconds after the restart. Without it, none ever was. A kill in the 30 seconds before the next look lost none either way, since Wolverine saves a message that is due later.
+- **A further call between the services** follows this one. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. The client's extra registration in `Program.cs` is needed for each client, or every call carries the correlation id of the first. A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
-- **Zones.** Dispatch and Fleet need the same list, and each has its own copy so far. The one list could go in the `.proto` file.
-- **The first gRPC slice** needs spike 6's results, under "For the model" in `spikes/06-proto-contracts/FINDINGS.md`, and brings in Aspire and CritterWatch.
+- **Zones.** There is one list, in `CritterCabs.Contracts`, and both services use it. After a change to it, both have to be built and started again. Until Fleet is, a ride in a new zone gets a cab from another one.
+- **Aspire and CritterWatch** are not in yet. They come in with a pass of their own, right after Find a free cab, as `docs/rulings/box-3.md` says.
-Box 3: seven sessions, one spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 13 of the ride's 18 slices.
+Box 3: seven sessions, two spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 13 of the ride's 18 slices.
-2. Find a free cab: the first call between the services.
+2. Find a free cab: the first call between the services. Met on DATE.
+| 3 | 2 | DATE | The third slice of the ride, Find a free cab, built in Fleet with its 19 specs green, and the first call between the services: good state 2 |
-| 2, a ride | Find a free cab, in Fleet | Handed off, 19 specs |
+| 2, a ride | Find a free cab, in Fleet | Green, 19 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 34 paths, and nothing else:

```text
AGENTS.md
CritterCabs.slnx
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-2-report.md
docs/state.md
src/CritterCabs.Contracts/CritterCabs.Contracts.csproj
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Contracts/Zones.cs
src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Zones.cs
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
src/CritterCabs.Fleet/Features/CabShift/Zones.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs
tests/CritterCabs.EndToEnd.Specs/BothServices.cs
tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/Known.cs
```

2. `sha256sum` over the 27 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
f70e39bf0fd372f3d89acfff2371669d5eeaacae0648ffeb345bddb7343e2b92  src/CritterCabs.Contracts/CritterCabs.Contracts.csproj
0127c36ed118c053d24c1d5f89ccbfacf0b1a7fcd9393476bdfce53ffe203074  src/CritterCabs.Contracts/Protos/fleet.proto
2434d03002cd6c7276c3d35162b0b2f8df0cd8d369ebf8ad7eed6e1d5681516e  src/CritterCabs.Contracts/Zones.cs
648051d529e2f350d969302501d5c9633e1dd2281fca21a300ab227d1612547e  src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
47f987b50c839cf233c5657ad0ee47ccf9ec54fcd6240c1882c1e89bacf01ba2  src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
9b01f29983a33c97475e96b895327664c845ae6d9c7fe9ef66d09d1b7af6d386  src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs
025d21936dfc3885a766d3980f3b09c38c3a5677eb49ec3622d0fa6b1dd915b1  src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
033b5a6c4d1330eb739f865d309e3b1db9a3b1db32e3fcfa33896076156fbae8  src/CritterCabs.Dispatch/Program.cs
606649b0f70fe340d30d512a5c2730553eb2c4b53bedf9dad1282562e049b360  tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
cdb170149aaf86c9d315f006b6fdd353fd1769be0f527ecb676b467428aff6a7  tests/CritterCabs.Fleet.Specs/EveryCall.cs
a3b3652d2fa299b8305168bbe9d62df1abd75b0fe5efb6519539e969f2476c89  tests/CritterCabs.Fleet.Specs/FleetHost.cs
883a11b3381fa9d8f452703163d88c2364ae4ad74274c5ed61cebe08140ba838  tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
42671e14dc69792f2dd339c09c7e6f2235d77904286027a2e961d98c3369adc5  tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
7a347780ed9cd4f6f71d8c3516bdf6c634c84f047e11fd32dbad2f71be531901  tests/CritterCabs.EndToEnd.Specs/BothServices.cs
a372a49663bea509ed3a22daa47dd3cdd17c4d69b0f11ec1959e6b255a010d96  tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs
4dc13297b4dd6f2ce94102a77a8ae4d57055642970eb80e0e5bec9bb3ddecb8b  CritterCabs.slnx
469116bfe62c40b0415e89a27ec0a5fd406457e794e8db4907bdb7d78c81e3ad  src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
14167673be48cbf0782a0747b5068309f210de8028d98b679fd756b4c6fb50db  src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
7c082059c0fb275511868eb68a052e754efd30330b8516c7a3f208fa36b0cb79  src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
b26dbea158ac79447ed0d1617b75a8f58312a5706668e8736d269817007d4a0b  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
3137b45f8465af6696f353e090a5165cde9baabe75f4eb6f641830b4fdda7a11  src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
30d23a862cf3ad370922b9ba3956dfe371cd905d76e80b65418f2eabb9c89fb8  src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
78d39562b4d03b29bb389fb309da3712540cd8cd2f4c90a150b8d2aafd5c440d  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
7a030bf83ddb67a94513167dbe67812051aa38ed94ef8577077639df3cf2200a  src/CritterCabs.Fleet/Program.cs
946fdaad9f5cdb0a194869af17ac43d92e8d936a3f153adb243f4347d37cdc8b  tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
e996f9a80e93debb0d34bbe682727c947eb0019ba889ab1b4886eb620f68783a  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
0d3e3242b0d4b8c67702390e13730f0887b9bac20adb2ac4da4cfd02df59ffc5  tests/CritterCabs.Fleet.Specs/Known.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 233`, `failed: 0`, `succeeded: 124` and `skipped: 109`. The 124 are the 61 specs of chapter 1, the 32 of the ride's three slices, and 31 tests: the audits of Fleet and Dispatch, `CabNumbers`, the twelve of Fleet's `EveryEndpoint` and the one of Dispatch's, the four of `RideIds`, the three of `EveryCall`, the four of `WithoutFleet` and the four of `AskingFleet`. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all 19 specs under `FreeCab`, from the first file.
6. All 93 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  counts from a lapse when it then loses a ride OK
  counts waiting by fleet s own clock OK
  counts waiting from when the cab entered the zone OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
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
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an end that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  keeps a cab s place when it loses a ride OK
  keeps its place when it reports the same zone again OK
  leaves out a cab released after its shift OK
  leaves out a cab whose driver said no to this ride OK
  leaves out a cab whose shift ended OK
  leaves out a cab with a ride OK
  leaves out a cab with an open offer OK
  leaves the next shift alone OK
  lets the office end a shift OK
  lists each cab on shift OK
  looks for a cab that was not asked yet first OK
  looks in the other zones when the zone is empty OK
  looks in the ride s own zone first OK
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
  takes an end whose time is too far ahead OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-2.md --base BASE --against HEAD` exits 0. A line for each of the 27 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the third slice of the ride, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 2, the third of the ride's 18 slices. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided before this pass, with the ride's model: Dispatch asks Fleet each time, the longest-waiting cab in the zone comes first, and all calls go by gRPC. The other entries under "Find a free cab" in `docs/rulings/box-3.md` are ruled by this freeze. The first two, on Aspire and CritterWatch and on Fleet's address, were ruled on cards.
- **How it works.** Fleet keeps one row for each cab on shift, saved in the same transaction as the cab's events. Dispatch sends itself a message, `AskForCab`. An ordinary handler takes it, calls Fleet, and brings `FleetAnswered` back.

| The cab | In a search |
|---|---|
| It has a ride, or an offer that is still open | Not found |
| Its driver said no to this ride | Not found |
| It was asked for this ride already | Found, after all that were not |
| It is in another zone than the ride | Found, after all in the ride's zone |
| Two are left that are equal in all of this | The one that has waited longest, then the lowest number |

| What happened to the cab | Its wait then counts from |
|---|---|
| Its shift started | That moment |
| It entered another zone | That moment. The same zone reported again changes nothing |
| It said no, dropped a customer off, or could not come | That moment |
| It let an offer pass | The second at which the offer was over |
| It lost a ride for any other reason | Where it was before |

| What Dispatch asks, or meets | The answer |
|---|---|
| A search, and a cab is free | The cab's id, number and zone, and since when it has waited |
| A search, and none is | No cab. That is an answer and not an error |
| A search with no zone, or with a cab's id that is no GUID | Refused, with `InvalidArgument` and the reason |
| A zone that Fleet does not know | A cab from another zone |
| Fleet is down, says nothing for 5 seconds, or refuses | "No cab" for the ride, and a warning in the log |

- **What is worth Erik's look.**
  - **The ride does not ask yet.** Fleet's answer and the asking end in Dispatch are both here and tested together. What starts it is the ride's own `FindCab`, which is the next session's slice, Offer the ride to a cab, with nine specs of its own. So a customer still sees "Looking for a cab".
  - **Five specs more than were modelled.** Each holds something that was ruled already, and that wrong code got past: the ride's own zone comes first, a wait goes by Fleet's clock, a no leaves a cab out even when no other is free, an offer is over at its very second, and a lapse is not forgotten when the cab then loses a ride.
  - **One second, one answer.** An offer is over at the very second it holds until. The office's board had that rule since box 2. Now one method holds it for all of Fleet, and four later slices will use it.
  - **An outage looks like no cab.** If Fleet is down for 10 minutes, the customer will read "No cab found". It is in `docs/open-items.md`, under Offer the ride to a cab.
  - **Erik's open question on a driver's place in the line** touches this slice: does a driver keep it after a wasted drive to another zone? The code follows the rulings as they stand, so the wait starts again there. If the answer is yes, one class changes, `FreeCabProjection`.
- **Not chosen:** working the free cabs out from all the cabs' events at each question, which has no row to keep but gets slower with every shift. Also not chosen: calling Fleet from the ride itself. The ride would then be held for as long as Fleet is silent, and nothing else could reach it, such as a cancel.

| Killed on purpose, with a stand-in for the ride, 100 rides each time | With the saved queues of this pass | Without them |
|---|---|---|
| Dispatch killed while it waits for Fleet's answer | All 100 were given a cab, 81 s after the restart | None was, in the 157 s watched |
| Dispatch killed in the 30 seconds before the next look | All 100 looked again, 36 s after the first look | All 100, after 38 s |

- **Why the first row differs.** A message that is due later is saved by Wolverine in any case. One that is due now waits in memory, unless its queue is a saved one. Those 100 rides would have stayed at "Looking for a cab" for ever, with nothing in the log.
- **Both services ran as programs of their own** in that trial, each with its own database, with a real port between them. Fleet had one port for HTTP and one for gRPC, since without TLS a port takes gRPC only when it speaks nothing but HTTP/2. The settings are in `docs/open-items.md`, under "A service by itself".
- **How long a search takes.** Fleet reads every cab that has no ride, and sorts them in memory. From the question in Dispatch to its answer, it took 4 ms with 100 cabs on shift, 11 with 1,000 and 58 with 5,000, as the median of 100 searches. One cab company has hundreds.
- **The extra registration in Dispatch's `Program.cs`** is spike 6's way round a known bug in WolverineFx.Grpc, which is drafted and not opened. Without it every call carries the correlation id of the first. With it taken out, `Each_call_carries_the_correlation_id_of_its_own_message` fails.
- **What the specs don't catch.** Thirty-six faults were put into the code one at a time, 35 for the draft and one more in the look-over, and the specs and tests catch 31. These five they do not catch: a move to another zone counted by the terminal's time, a no that keeps the cab busy until the offer's time is over, a yes that came late counted as a lapse, two cabs equal in all else that do not go by the lowest number, and `AutoApplyTransactions` left out. The code handles all five. The first has no spec of its own, since the one on Fleet's clock has only a start of a shift. The last shows only once a handler of Dispatch takes a Marten session.
- **Dispatch reads Fleet's address when it starts.** The first draft read it with the first call. Without an address Dispatch then started, answered customers, and lost each search as a dead letter: 10 of 10, with the stand-in for the ride. The look-over of this handoff found it.
- **The 14 modelled specs did not change.** They keep their names, examples and order, and the five new ones stand between them.
- **The canvas and the board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 202.
- Not in this pass: a change to the ride, any other slice, Aspire, CritterWatch, a page for the customer and sign-in. No pin moves, since Grpc.Tools and WolverineFx.Grpc are pinned since the spikes, and no CI change. Aspire and CritterWatch come in with a pass of their own right after this one, as Erik ruled on a card on 2026-12-25.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, Grpc.Tools 2.86.0, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times, two runs side by side, since both shared hosts change and a third project starts both services. That was on the draft's files. Every run gave 123 passed, 109 skipped and none failed, in 21.3 to 24.9 seconds.
  - After that, the look-over changed Appendix H and Appendix L, so that Dispatch does not start without Fleet's address. On the changed files the whole suite ran 6 times, on 2026-12-25, two runs side by side: 124 passed, 109 skipped and none failed each time. The other faults were not all put in again.
  - Two copies of Fleet and two of Dispatch ran on shared databases, on one machine, in the look-over and on the draft's files. While 24 cabs worked over both copies of Fleet, their rows never differed from the office's board, in 311 checks. One Dispatch was killed for good while 100 rides waited for Fleet, and the other gave all 100 a cab within 69 seconds, each once.
  - Wolverine's own description of the Event Model has the slice as it is modelled, and as built. It lists two more that no one modelled, the gRPC call in Fleet and `AskForCab` in Dispatch, since both are handlers.
  - The changed board file was imported again: nine slices and 79 specs, with no line to check.
  - A Fleet database with a cab on shift from before this pass had no row for it. `projections rebuild` made it.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- No new bug found in a JasperFx product. One thing is easy to miss: a clock that the app registers is not the one Marten goes by when it saves an event. Without one line in `FleetHost`, the waits in the specs count from the day the specs run, and they fail.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud. What their release 1.20.0 says of this slice was read in a note that a thread on Erik's PC made on 2026-12-24.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 17:08 | `handoff-lint` | This handoff, as a draft, and the 27 files placed or patched from it in a clean clone | Nothing | No findings |
| 17:53 | `handoff-lint` | The same, in the look-over, after its change to Appendix H and Appendix L | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no change to the ride, no Aspire or CritterWatch, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC support, its message handlers or its local queues, Marten's projections, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Contracts/CritterCabs.Contracts.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <!-- Compiled once, as a client and as a base class for the service. Both services and their specs reference this project -->
  <ItemGroup>
    <Protobuf Include="Protos/*.proto" GrpcServices="Both" />
  </ItemGroup>

  <!-- WolverineFx.Grpc brings the libraries that the generated C# uses. Grpc.Tools turns the .proto file into it -->
  <ItemGroup>
    <PackageReference Include="Grpc.Tools" PrivateAssets="all" />
    <PackageReference Include="WolverineFx.Grpc" />
  </ItemGroup>

</Project>
````

---

## Appendix B — `src/CritterCabs.Contracts/Protos/fleet.proto`

````proto
syntax = "proto3";

package crittercabs;

import "google/protobuf/timestamp.proto";

option csharp_namespace = "CritterCabs.Contracts";

// What Dispatch asks of Fleet. An id is a GUID, written as text
service FleetCalls {
  // The free cab that comes first for one ride. It only reads, so it can be asked again at any time
  rpc FindFreeCab (CabWanted) returns (CabAnswer);
}

message CabWanted {
  // Where the ride starts, by a name from Zones.cs
  string zone = 1;

  // The cabs whose driver said no to this ride. They are left out
  repeated string said_no = 2;

  // The cabs that were asked for this ride already. They come last
  repeated string asked_already = 3;
}

message CabAnswer {
  // Not set when no cab is free
  FoundCab cab = 1;
}

message FoundCab {
  string cab_id = 1;
  int32 cab_number = 2;
  string zone = 3;
  google.protobuf.Timestamp waiting_since = 4;
}
````

---

## Appendix C — `src/CritterCabs.Contracts/Zones.cs`

````csharp
namespace CritterCabs.Contracts;

/// <summary>
/// The parts of the city. A cab says where it is by naming one, and a customer says where the ride starts. Dispatch and
/// Fleet have this one list between them.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
````

---

## Appendix D — `src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the read model of FreeCab.
/// </summary>
/// <remarks>
/// One cab on shift, with its place in the line of its zone. There is a row for a cab with an offer or a ride too, since it
/// keeps its place in case it loses them, but Dispatch is only told of one with neither. An offer that nobody answers leaves
/// no event, so whoever reads this asks for the cab as it stands now, with <see cref="At" />.
/// </remarks>
public record FreeCab(
    [property: Identity] Guid CabId, int CabNumber, string Zone, DateTimeOffset WaitingSince,
    bool HasRide = false, DateTimeOffset? HoldsUntil = null)
{
    /// <summary>A driver who lets an offer pass goes to the back of the line, from the time the offer was over</summary>
    public FreeCab At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? Back(HoldsUntil!.Value) : this;

    /// <summary>Free, and at the back of the line</summary>
    public FreeCab Back(DateTimeOffset now) => this with { WaitingSince = now, HasRide = false, HoldsUntil = null };
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. The wait goes by the time at which Fleet recorded an
/// event, and never by the time that its sender gave.
/// </summary>
public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
{
    public override FreeCab? Evolve(FreeCab? cab, Guid id, IEvent e)
    {
        var now = e.Timestamp;

        // An offer can have passed unanswered since the event before this one. A yes is itself the answer, even one that the
        // cab got to late
        if (e.Data is not OfferAccepted) cab = cab?.At(now);

        return e.Data switch
        {
            ShiftStarted x => new FreeCab(x.CabId, x.CabNumber, x.Zone, now),
            ShiftEnded => null,

            // A cab can be released after its shift, when the shift ended while an offer was open
            _ when cab is null => null,

            // The same zone reported again is no move
            ZoneEntered x when x.Zone != cab.Zone => cab with { Zone = x.Zone, WaitingSince = now },

            OfferReceived x => cab with { HoldsUntil = x.HoldsUntil },
            OfferAccepted => cab with { HasRide = true, HoldsUntil = null },
            OfferDeclined or CustomerDroppedOff or CabReleased { Reason: "Cab can't come" } => cab.Back(now),

            // It lost the ride through no fault of its own
            CabReleased => cab with { HasRide = false, HoldsUntil = null },
            _ => cab
        };
    }
}

/// <summary>
/// Answers Dispatch, which asks for one ride at a time. Two rides that ask at the same instant can get the same cab. The cab
/// then takes one of the two offers.
/// </summary>
public static class CabWantedHandler
{
    public static async Task<CabAnswer> Handle(CabWanted wanted, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var saidNo = wanted.SaidNo.Select(Guid.Parse).ToHashSet();
        var askedAlready = wanted.AskedAlready.Select(Guid.Parse).ToHashSet();
        var now = time.GetUtcNow();

        var cabs = await session.Query<FreeCab>().Where(cab => !cab.HasRide).ToListAsync(token);

        var first = cabs.Select(cab => cab.At(now))
            .Where(cab => cab.HoldsUntil is null && !saidNo.Contains(cab.CabId))
            .OrderBy(cab => askedAlready.Contains(cab.CabId))
            .ThenBy(cab => cab.Zone != wanted.Zone)
            .ThenBy(cab => cab.WaitingSince)
            .ThenBy(cab => cab.CabNumber)
            .FirstOrDefault();

        return first is null ? new CabAnswer() : new CabAnswer
        {
            Cab = new FoundCab
            {
                CabId = first.CabId.ToString(),
                CabNumber = first.CabNumber,
                Zone = first.Zone,
                WaitingSince = first.WaitingSince.ToTimestamp()
            }
        };
    }
}
````

---

## Appendix E — `src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;
using Wolverine.Grpc;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Fleet's side of fleet.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request. A <c>Validate</c> runs before that, and refuses what no handler could read.
/// </summary>
[WolverineGrpcService]
public abstract class FleetGrpcService : FleetCalls.FleetCallsBase
{
    // A zone that this Fleet doesn't know is no fault. No cab is in it, so one comes from another zone
    public static Status? Validate(CabWanted wanted)
    {
        if (wanted.Zone.Length == 0) return Refused("The ride's zone is missing");

        return wanted.SaidNo.Concat(wanted.AskedAlready).FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong
            ? Refused($"\"{wrong}\" is not a cab's id")
            : null;
    }

    private static Status? Refused(string reason) => new Status(StatusCode.InvalidArgument, reason);
}
````

---

## Appendix F — `src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs`

````csharp
namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// When an offer is over: at the very second it holds until. Whatever judges an offer in Fleet asks here, so that the
/// office's board, the search for a free cab and the cab itself agree on that second.
/// </summary>
public static class OfferTime
{
    public static bool IsOver(DateTimeOffset? holdsUntil, DateTimeOffset now) => holdsUntil <= now;
}
````

---

## Appendix G — `src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs`

````csharp
using CritterCabs.Contracts;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Asks Fleet for the free cab that comes first for one ride. The ride sends it to an ordinary handler, and does not call
/// Fleet itself, so nothing waits for Fleet with the ride in its hands.
/// </summary>
/// <param name="SaidNo">The cabs whose driver said no to this ride. Fleet leaves them out</param>
/// <param name="AskedAlready">The cabs that had an offer of this ride. Fleet puts them last</param>
public record AskForCab(Guid RideId, string Zone, Guid[] SaidNo, Guid[] AskedAlready);

/// <summary>
/// What Fleet said, for the ride. No cab means that none is free, or that Fleet did not answer: the ride looks again either way.
/// </summary>
public record FleetAnswered(Guid RideId, CabFound? Cab);

public record CabFound(Guid CabId, int CabNumber);

public static class AskForCabHandler
{
    // Fleet answers in milliseconds. The ride looks again after 30 seconds, so there is no point in a long wait
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    public static async Task<FleetAnswered> Handle(AskForCab ask, FleetCalls.FleetCallsClient fleet, ILogger logger, CancellationToken token)
    {
        // A record of our own goes on the queue, and the generated class only over the wire. On a queue it would lose its lists
        var wanted = new CabWanted { Zone = ask.Zone };
        wanted.SaidNo.Add(ask.SaidNo.Select(id => id.ToString()));
        wanted.AskedAlready.Add(ask.AskedAlready.Select(id => id.ToString()));

        try
        {
            var answer = await fleet.FindFreeCabAsync(wanted, deadline: DateTime.UtcNow + LongestWait, cancellationToken: token);
            return new FleetAnswered(ask.RideId, answer.Cab is { } cab ? new CabFound(Guid.Parse(cab.CabId), cab.CabNumber) : null);
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            logger.LogWarning(e, "Fleet did not say which cab is free for ride {RideId}", ask.RideId);
            return new FleetAnswered(ask.RideId, null);
        }
    }
}
````

---

## Appendix H — `src/CritterCabs.Dispatch/Program.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Net.ClientFactory;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Microsoft.Extensions.Options;
using Wolverine;
using Wolverine.Grpc.Client;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMarten(marten =>
{
    marten.Connection(builder.Configuration.GetConnectionString("Dispatch")
                      ?? throw new InvalidOperationException("Dispatch needs a PostgreSQL connection string named Dispatch"));
    marten.DatabaseSchemaName = "dispatch";

    // Wolverine registers this by itself once the ride handles a message. Until then the endpoint needs it, to know a ride
    // that was asked for already
    marten.Projections.Snapshot<Ride>(SnapshotLifecycle.Inline);

    // The customer's view is saved together with the ride's events, so it never lags behind the ride
    marten.Projections.Add<RideStatusProjection>(ProjectionLifecycle.Inline);
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "Dispatch"; // The name of its Event Model too

    // A message that Dispatch sends itself is saved until it is handled. In memory, a ride's search would end with the process
    opts.Policies.UseDurableLocalQueues();

    // A handler's work and the messages it sends are saved together
    opts.Policies.AutoApplyTransactions();
});

// The client that asks Fleet. The address is read here and not with the first call, or Dispatch would start without one and
// lose each ride's search to the dead letters
var fleet = new Uri(builder.Configuration["Services:Fleet"]
                    ?? throw new InvalidOperationException("Dispatch needs Fleet's address, named Services:Fleet"));
builder.Services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(client => client.Address = fleet);

// WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the first.
// This one is made for each handler. It goes once Wolverine does that itself (spikes/06-proto-contracts/FINDINGS.md)
var fleetCalls = typeof(FleetCalls.FleetCallsClient).FullName!;
builder.Services.Configure<GrpcClientFactoryOptions>(fleetCalls, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
    InterceptorScope.Client,
    services => new WolverineGrpcClientPropagationInterceptor(
        services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), fleetCalls))));

builder.Services.AddWolverineHttp();

// A command that leaves a field out is refused, and not read as an empty id
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
return await app.RunJasperFxCommands(args);

public partial class Program;
````

---

## Appendix I — `tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Find a free cab. Dispatch asks for the free cab that has waited longest in the ride's zone, or in any zone if that
// one is empty. A cab that was asked already comes last, and one whose driver said no is left out.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("FreeCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FreeCab), Chapter = "Cab ride")]
public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task finds_the_cab_that_has_waited_longest_in_the_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task looks_in_the_ride_s_own_zone_first()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task counts_waiting_from_when_the_cab_entered_the_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task counts_waiting_by_fleet_s_own_clock()
    {
        // Cab 12's terminal says that its shift began first. Fleet recorded it half an hour after cab 7's
        await GivenRecorded(Cab12, Jan(1, 9, 0), new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenRecorded(Cab12, Jan(4, 7, 0), new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task keeps_its_place_when_it_reports_the_same_zone_again()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task looks_in_the_other_zones_when_the_zone_is_empty()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Airport", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Station", Jan(4, 6, 0)));
    }

    [Test]
    public async Task leaves_out_a_cab_whose_driver_said_no_to_this_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour", saidNo: Cab12);

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_no_cab_when_the_only_free_one_said_no()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var cab = await WhenDispatchAsks("Harbour", saidNo: Cab12, askedAlready: Cab12);

        ThenNoCabIsFound(cab);
    }

    [Test]
    public async Task looks_for_a_cab_that_was_not_asked_yet_first()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Airport", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab7, 7, "Airport", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_a_cab_that_was_asked_already_when_no_other_is_free()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task finds_a_cab_at_the_second_its_offer_s_time_is_over()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task leaves_out_a_cab_with_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 59, 10)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task leaves_out_a_cab_with_an_open_offer()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task sends_a_cab_to_the_back_after_a_no_or_a_lapse()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 20), Jan(4, 7, 58, 50)),
            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_a_cab_again_after_its_drop_off()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferAccepted(Cab12, Offer3, Ride3, Jan(4, 7, 30, 10)),
            new RideConfirmed(Cab12, Ride3, "1 Quay Street", Jan(4, 7, 30, 11)),
            new CustomerPickedUp(Cab12, Ride3, Jan(4, 7, 35)),
            new CustomerDroppedOff(Cab12, Ride3, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 7, 50)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_when_it_loses_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Customer cancelled", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task counts_from_a_lapse_when_it_then_loses_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Customer cancelled", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task sends_a_cab_that_can_t_come_to_the_back()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Cab can't come", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_no_cab()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenNoCabIsFound(cab);
    }

    // Fleet recorded each event at the time it carries
    private async Task GivenCab(Guid cab, params object[] events)
    {
        foreach (var e in events) await GivenRecorded(cab, TimeIn(e), e);
    }

    // The wait goes by the time at which Fleet records an event, so the clock says that time first
    private Task GivenRecorded(Guid cab, DateTimeOffset at, object e)
    {
        GivenTheTimeIs(at);
        return GivenEventsOn<Cab>(cab, e);
    }

    private static DateTimeOffset TimeIn(object e) => e switch
    {
        CabCommissioned x => x.CommissionedAt,
        ShiftStarted x => x.StartedAt,
        ZoneEntered x => x.EnteredAt,
        OfferReceived x => x.OfferedAt,
        OfferAccepted x => x.AcceptedAt,
        OfferDeclined x => x.DeclinedAt,
        RideConfirmed x => x.ConfirmedAt,
        CustomerPickedUp x => x.PickedUpAt,
        CustomerDroppedOff x => x.DroppedOffAt,
        CabReleased x => x.ReleasedAt,
        ShiftEnded x => x.EndedAt,
        _ => throw new ArgumentOutOfRangeException(nameof(e), e, "This event carries no time")
    };

    [StepText("Dispatch asks for a cab in {zone}")]
    private async Task<FreeCab?> WhenDispatchAsks(string zone, Guid? saidNo = null, Guid? askedAlready = null)
    {
        using var step = ScenarioRecorder.Step("When", $"Dispatch asks for a cab in {zone}"
            + (saidNo is null ? "" : ", and names a cab that said no") + (askedAlready is null ? "" : ", and names a cab that was asked already"));
        var wanted = new CabWanted { Zone = zone };
        if (saidNo is { } no) wanted.SaidNo.Add(no.ToString());
        if (askedAlready is { } asked) wanted.AskedAlready.Add(asked.ToString());

        var cab = (await Calls.FindFreeCabAsync(wanted)).Cab;
        return cab is null ? null : new FreeCab(Guid.Parse(cab.CabId), cab.CabNumber, cab.Zone, cab.WaitingSince.ToDateTimeOffset());
    }

    [StepText("no cab is found")]
    private static void ThenNoCabIsFound(FreeCab? cab)
    {
        using var step = ScenarioRecorder.Step("Then", "no cab is found");
        ScenarioRecorder.RecordCell(new CellResult("cab", cab is null ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = "none", Actual = cab?.ToString() ?? "none"
        });
    }
}
````

---

## Appendix J — `tests/CritterCabs.Fleet.Specs/EveryCall.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every gRPC call refuses, whichever slice it belongs to: a request that no handler could read. A new call adds a
/// test here.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Fleet")]
public class EveryCall(FleetHost fleet)
{
    [Test]
    [Arguments("", "01a2d07a-3680-7000-8000-000000000c12", "01a2d07a-3680-7000-8000-000000000c12", "The ride's zone is missing")]
    [Arguments("Harbour", "12", "01a2d07a-3680-7000-8000-000000000c12", "\"12\" is not a cab's id")]
    [Arguments("Harbour", "01a2d07a-3680-7000-8000-000000000c12", "", "\"\" is not a cab's id")]
    public async Task A_search_that_can_t_be_read_is_refused(string zone, string saidNo, string askedAlready, string reason)
    {
        var wanted = new CabWanted { Zone = zone, SaidNo = { saidNo }, AskedAlready = { askedAlready } };

        var refusal = await Assert.That(async () => await fleet.Calls().FindFreeCabAsync(wanted)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }
}
````

---

## Appendix K — `tests/CritterCabs.Fleet.Specs/FleetHost.cs`

````csharp
using Alba;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Grpc.Net.Client;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Fleet as it runs, on a PostgreSQL of its own, with the clock that the specs move. All specs share one.
/// </summary>
public class FleetHost : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private IAlbaHost? _host;

    public IAlbaHost Host => _host!;

    /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
    public FleetCalls.FleetCallsClient Calls() => new(GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() }));

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Fleet", _postgres.GetConnectionString())
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode(); // One node, which owns every slot from the start
                services.ShareClock();

                // Marten has a clock of its own for the time at which it records an event
                services.ConfigureMarten((provider, marten) => marten.Events.TimeProvider = provider.GetRequiredService<TimeProvider>());
            }));
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null) await _host.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
````

---

## Appendix L — `tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs`

````csharp
using System.Net;
using System.Net.Sockets;
using Alba;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Wolverine;
using Wolverine.Configuration;
using Wolverine.Runtime;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// A ride goes on when Fleet does not answer, and when Dispatch itself stops. No slice says so, so these are tests and not
/// specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class WithoutFleet(DispatchHost dispatch)
{
    private static readonly AskForCab Ask = new(Ride1, "Harbour", [], []);

    [Test]
    public async Task Fleet_that_is_down_has_no_cab()
    {
        using var port = new TcpListener(IPAddress.Loopback, 0);
        port.Start();
        var address = port.LocalEndpoint;
        port.Stop(); // Nobody listens there now

        await Assert.That(await AskAsync(address)).IsEqualTo(new FleetAnswered(Ride1, null));
    }

    [Test]
    public async Task Fleet_that_says_nothing_has_no_cab()
    {
        using var port = new TcpListener(IPAddress.Loopback, 0);
        port.Start(); // It takes the call and never answers

        await Assert.That(await AskAsync(port.LocalEndpoint).WaitAsync(AskForCabHandler.LongestWait * 2)).IsEqualTo(new FleetAnswered(Ride1, null));
    }

    // It would answer customers, and lose each ride's search to the dead letters
    [Test]
    public async Task Dispatch_without_Fleet_s_address_does_not_start() =>
        await Assert.That(async () => await AlbaHost.For<Program>(builder => builder.UseSetting("ConnectionStrings:Dispatch", "Host=nowhere")))
            .Throws<InvalidOperationException>().WithMessage("Dispatch needs Fleet's address, named Services:Fleet");

    // In memory, it would end with the process
    [Test]
    public async Task A_message_that_Dispatch_sends_itself_is_saved()
    {
        var runtime = dispatch.Host.Services.GetRequiredService<IWolverineRuntime>();

        var queue = new MessageBus(runtime).PreviewSubscriptions(Ask).Single().Destination!;

        await Assert.That(runtime.Endpoints.EndpointFor(queue)!.Mode).IsEqualTo(EndpointMode.Durable);
    }

    private static async Task<FleetAnswered> AskAsync(EndPoint address)
    {
        using var channel = GrpcChannel.ForAddress($"http://{address}");
        return await AskForCabHandler.Handle(Ask, new FleetCalls.FleetCallsClient(channel), NullLogger.Instance, CancellationToken.None);
    }
}
````

---

## Appendix M — `tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Alba" />
    <PackageReference Include="Testcontainers.PostgreSql" />
    <PackageReference Include="TUnit" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
    <ProjectReference Include="../../src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
  </ItemGroup>

</Project>
````

---

## Appendix N — `tests/CritterCabs.EndToEnd.Specs/BothServices.cs`

````csharp
using System.Collections.Concurrent;
using System.Net;
using Alba;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using Grpc.Core.Interceptors;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// Dispatch and Fleet as they run, each with a database of its own. Fleet listens on a real port, since an outage and a
/// deadline look different in memory. All tests here share the two.
/// </summary>
public class BothServices : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private readonly FleetOnAPort _fleet = new();
    private IAlbaHost? _dispatch;

    public IHost Dispatch => _dispatch!;
    public IHost Fleet => _fleet.Host!;

    /// <summary>The correlation id of each call that came to Fleet, in order</summary>
    public ConcurrentQueue<string> CorrelationIds => _fleet.CorrelationIds;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        JasperFxEnvironment.AutoStartHost = true; // As Alba does, so that Fleet's commands start it

        _fleet.Database = await DatabaseAsync("fleet");
        await Task.Run(_fleet.StartServer);

        var address = Fleet.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        var database = await DatabaseAsync("dispatch");
        _dispatch = await AlbaHost.For<Ride>(builder => builder
            .UseSetting("ConnectionStrings:Dispatch", database)
            .UseSetting("Services:Fleet", address)
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services => services.RunWolverineInSoloMode()));
    }

    public async ValueTask DisposeAsync()
    {
        if (_dispatch is not null) await _dispatch.DisposeAsync();
        await _fleet.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    private async Task<string> DatabaseAsync(string name)
    {
        await _postgres.ExecScriptAsync($"create database {name}");
        return new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = name }.ToString();
    }

    private class FleetOnAPort : WebApplicationFactory<Cab>
    {
        public FleetOnAPort() => UseKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port => port.Protocols = HttpProtocols.Http2));

        public string? Database { get; set; }
        public IHost? Host { get; private set; }
        public ConcurrentQueue<string> CorrelationIds { get; } = [];

        protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
            .UseSetting("ConnectionStrings:Fleet", Database)
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode();
                services.AddSingleton(new NotesCorrelationIds(CorrelationIds));
                services.AddGrpc(grpc => grpc.Interceptors.Add<NotesCorrelationIds>());
            });

        protected override IHost CreateHost(IHostBuilder builder) => Host = base.CreateHost(builder);
    }

    private class NotesCorrelationIds(ConcurrentQueue<string> ids) : Interceptor
    {
        public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> next)
        {
            ids.Enqueue(context.RequestHeaders.GetValue("correlation-id") ?? "none");
            return next(request, context);
        }
    }
}
````

---

## Appendix O — `tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs`

````csharp
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabShift;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Runtime;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// Dispatch asks Fleet for a free cab, over a real connection. What Fleet answers is held by the specs of Find a free cab.
/// Here it is what crosses.
/// </summary>
[ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
[NotInParallel]
public class AskingFleet(BothServices services)
{
    private readonly Guid _ride = Guid.CreateVersion7();

    [Before(Test)]
    public async Task ForgetTheCabs()
    {
        await Store.Advanced.ResetAllData();
        services.CorrelationIds.Clear();
    }

    [Test]
    public async Task The_answer_names_the_cab()
    {
        var cab = await StartShiftAsync(12, "Harbour");

        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [], []))).IsEqualTo(new FleetAnswered(_ride, new CabFound(cab, 12)));
    }

    [Test]
    public async Task Both_lists_of_cabs_arrive()
    {
        var saidNo = await StartShiftAsync(12, "Harbour");
        var askedAlready = await StartShiftAsync(7, "Harbour");
        var other = await StartShiftAsync(9, "Airport");

        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [saidNo], [askedAlready])))
            .IsEqualTo(new FleetAnswered(_ride, new CabFound(other, 9)));
        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [saidNo, other], [askedAlready])))
            .IsEqualTo(new FleetAnswered(_ride, new CabFound(askedAlready, 7)));
    }

    [Test]
    public async Task No_free_cab_is_an_answer_too() =>
        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [], []))).IsEqualTo(new FleetAnswered(_ride, null));

    // One call can't show it, since the first id is right and then sticks (spike 6)
    [Test]
    public async Task Each_call_carries_the_correlation_id_of_its_own_message()
    {
        await AskAsync(new AskForCab(_ride, "Harbour", [], []), "one");
        await AskAsync(new AskForCab(_ride, "Harbour", [], []), "two");

        await Assert.That(services.CorrelationIds.ToArray()).IsEquivalentTo(["one", "two"]);
    }

    private IDocumentStore Store => services.Fleet.Services.GetRequiredService<IDocumentStore>();

    private Task<FleetAnswered> AskAsync(AskForCab ask, string? correlationId = null)
    {
        var bus = new MessageBus(services.Dispatch.Services.GetRequiredService<IWolverineRuntime>());
        if (correlationId is not null) bus.CorrelationId = correlationId;
        return bus.InvokeAsync<FleetAnswered>(ask)!;
    }

    private async Task<Guid> StartShiftAsync(int number, string zone)
    {
        var cab = Guid.CreateVersion7();
        await using var session = Store.LightweightSession();
        session.Events.StartStream<Cab>(cab,
            new CabCommissioned(cab, number, DateTimeOffset.UtcNow),
            new ShiftStarted(cab, number, Guid.CreateVersion7(), Guid.CreateVersion7(), number, zone, DateTimeOffset.UtcNow));
        await session.SaveChangesAsync();
        return cab;
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 2 — report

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
