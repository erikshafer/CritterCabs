# Box 3 · pass 6 — See the terminal

*Drafted 2026-12-26 in a cloud thread, after pass 5's merge, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-6-see-the-terminal`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build one slice of the ride, See the terminal in Fleet, so that its 13 specs pass. After this pass a cab's screen shows its driver what to do: the offer with its zone, the wait after a yes, the address once Dispatch has confirmed, or why the ride is gone. The screen is an address to read over HTTP, and no page. The end-to-end test of the whole company then says yes with only what the screen gives, and no longer reads the offer's id from the database.

The other 42 specs of chapter 2 stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-6-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both files are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-6.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs` | The screen as the driver sees it, how it is kept, and the address it is read at |
| B | `tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs` | The 13 specs of See the terminal, as steps |

**Then patch four files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-6.md | git apply
```

| File | Change |
|---|---|
| `CabRideModel.cs` of Fleet | The five new specs, as the import wrote them, with the stream of `CabCommissioned` put back, and six fields that can be empty |
| `Program.cs` of Fleet | The screen is saved together with the cab's events |
| `WholeCompany.cs` | `A_ride_gets_a_cab` asks the cab's screen for the offer, and then for the address |
| `EveryEndpoint.cs` of Fleet | New test: the screen of a cab that Fleet doesn't know |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 1e77ca5..4efb55b 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -609,4 +609,20 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("TerminalScreen/shows the ride s zone wherever the cab is", new SpecificationBody
+            {
+                Note = "The clock says 08:00:05. The cab drove to Station before the offer, and to Old Town after it",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Station", ["enteredAt"] = "2027-01-04T07:40:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ZoneEntered") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["zone"] = "Old Town", ["enteredAt"] = "2027-01-04T08:00:03Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
+                ],
+            })
             .LinksToSpecification("TerminalScreen/shows an offer no more once its time is over", new SpecificationBody
             {
@@ -623,4 +639,33 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("TerminalScreen/shows an offer no more at the second its time is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
+                ],
+            })
+            .LinksToSpecification("TerminalScreen/shows an offer no more after a no", new SpecificationBody
+            {
+                Note = "The clock says 08:00:10",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferDeclined") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["declinedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Free" }),
+                ],
+            })
             .LinksToSpecification("TerminalScreen/asks the driver to wait after a yes", new SpecificationBody
             {
@@ -668,4 +713,22 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("TerminalScreen/shows the next offer with nothing of the last ride", new SpecificationBody
+            {
+                Note = "The clock says 08:05:05. The address and the notice were of the last ride",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z", ["offeredAt"] = "2027-01-04T08:05:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f2", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a2", ["zone"] = "Station", ["holdsUntil"] = "2027-01-04T08:05:30Z" }),
+                ],
+            })
             .LinksToSpecification("TerminalScreen/shows a customer on board", new SpecificationBody
             {
@@ -714,4 +777,15 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
+            .LinksToSpecification("TerminalScreen/shows a cab that had no shift yet as off shift", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Off shift" }),
+                ],
+            })
             .Describe("The driver sees what the cab is asked to do now.");
 
@@ -1513,10 +1587,10 @@ public class CabRideModel : EventModelDefinition
             .Field("CabId").OfType<Guid>().Identity()
             .Field("Status").OfType<string>()
-            .Field("OfferId").OfType<Guid>()
-            .Field("RideId").OfType<Guid>()
-            .Field("Zone").OfType<string>()
-            .Field("Address").OfType<string>()
-            .Field("HoldsUntil").OfType<DateTimeOffset>()
-            .Field("Notice").OfType<string>();
+            .Field("OfferId").OfType<Guid>().Optional()
+            .Field("RideId").OfType<Guid>().Optional()
+            .Field("Zone").OfType<string>().Optional()
+            .Field("Address").OfType<string>().Optional()
+            .Field("HoldsUntil").OfType<DateTimeOffset>().Optional()
+            .Field("Notice").OfType<string>().Optional();
     }
 }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index 1948a11..ee6d51d 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -37,4 +37,7 @@ builder.Services.AddMarten(marten =>
     marten.Projections.Add<FreeCabProjection>(ProjectionLifecycle.Inline);
 
+    // And what each cab's terminal shows, or a driver could see an offer that the cab no longer has
+    marten.Projections.Add<TerminalScreenProjection>(ProjectionLifecycle.Inline);
+
     // No two cabs share a number, and no two drivers do, even when both are saved at the same instant
     marten.Schema.For<Cab>().UniqueIndex(cab => cab.CabNumber);
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 75ca11a..57f6371 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -9,5 +9,4 @@ using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
 using Grpc.Net.Client;
-using Npgsql;
 using TUnit.Core.Interfaces;
 
@@ -69,15 +68,16 @@ public class WholeCompany(Company company)
         await dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"));
 
-        await Assert.That(async () => (await fleet.GetFromJsonAsync<CabOnShift[]>("/cabs/on-shift"))!.Single().Status)
+        // The driver has only what the cab's terminal shows. The offer can be for the ride of another test here
+        TerminalScreen screen = null!;
+        await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!).Status)
             .Eventually(status => status.IsEqualTo("Offer"), TimeSpan.FromSeconds(10));
-
-        // Nobody shows a driver their offer yet. See the terminal does, and then this can ask it
-        await using var database = NpgsqlDataSource.Create((await company.App.GetConnectionStringAsync("fleet-db"))!);
-        var ids = (string)(await database.CreateCommand("select data ->> 'OfferId' || ' ' || (data ->> 'OfferedRideId') from fleet.mt_doc_cab").ExecuteScalarAsync())!;
-        var (offer, ride) = (Guid.Parse(ids.Split(' ')[0]), ids.Split(' ')[1]);
+        var (offer, ride) = (screen.OfferId!.Value, screen.RideId);
         (await fleet.PostAsJsonAsync($"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
 
-        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
+        await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!).Status)
             .Eventually(status => status.IsEqualTo("On the way"), TimeSpan.FromSeconds(10));
+        var customer = (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!;
+        await Assert.That(customer.Status).IsEqualTo("On the way");
+        await Assert.That(screen).IsEqualTo(new TerminalScreen(cab, "On the way", RideId: ride, Zone: "Harbour", Address: customer.Address));
     }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index e0646ab..30a89a1 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -98,4 +98,14 @@ public class EveryEndpoint(FleetHost fleet)
     }
 
+    [Test]
+    public async Task The_screen_of_a_cab_that_Fleet_does_not_know_is_not_found()
+    {
+        using var http = fleet.Host.GetTestServer().CreateClient();
+        using var answer = await http.GetAsync($"/cabs/{Cab99}/screen");
+
+        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
+        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("There is no such cab");
+    }
+
     private async Task<HttpResponseMessage> SendAsync(string method, string address, object body)
     {
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-26`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line is replaced. Two new points come in right after "The customer's view, as built" |
| `docs/state.md` | The first line under "Box" and good state 5 are replaced, the ledger gains a row at its end, and one row of the slices is replaced |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Eleven of them are built, from the customer's request to the cab that is on its way, and their 102 specs pass. The other 50 are pending: a driver's no, the terminal's own screen, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next, and nothing shows a driver the offer yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Twelve of them are built, from the customer's request to the cab that is on its way, with what its driver sees of it, and their 115 specs pass. The other 42 are pending: a driver's no, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, takes a driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Eleven slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 7 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Twelve slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 6 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **The driver's screen, as built.** See the terminal follows the office's board. A projection keeps one row for each cab on shift, in the same transaction as the cab's events, and the read takes an offer off once its time is over. A cab with no row is off shift. The zone is the ride's, and not the cab's. Each offer, each release and each drop-off makes a new row, so nothing of one customer stays for the next. A release leaves its reason there until the next offer.
+- **What a driver sees, and when.** The terminal asks again and again, since nothing tells it of an offer. In a trial 24 terminals asked once a second, and their drivers had nothing else to go by. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
-Box 3: seven sessions, four spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, five spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-5. See the terminal.
+5. See the terminal. Met on DATE.
+| 3 | 5 | DATE | One more slice of the ride, See the terminal, built with its 13 specs green: good state 5 |
-| 2, a ride | See the terminal, in Fleet | Handed off, 13 specs |
+| 2, a ride | See the terminal, in Fleet | Green, 13 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 10 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-6-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
```

2. `sha256sum` over the 6 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
2770cf933a1a6adc705c96766e29e7edc85b49420d019e14a9fadb05fcc090a2  src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
bffb9466c154b888623db719cada564d9b03686af2facc82b94c9955f819bc3e  tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
d310ad7dcedeb6300e096fa833e708078618f9a2b8dcb9f7f8d52a484652fc8a  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
54264d0bca1b56baa3314a1b74293ea0ba24a0bfdb7adba1445dad911d558e06  src/CritterCabs.Fleet/Program.cs
5ceb4d33ed0915b4ae6387b3ae9f9f922cf56f41844966570e24e3ec4271c566  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
46d78f1c022f37b9db5e00699de87c7c3856c73d06ff3b84b2a7f64d0461c4f9  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 301`, `failed: 0`, `succeeded: 259` and `skipped: 42`. The 259 are the 61 specs of chapter 1, the 115 of the ride's twelve slices, and 83 tests, of which one is new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all specs under `TerminalScreen`, from the first file.
6. All 176 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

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
  says why a ride is gone OK
  sends a cab that can t come to the back OK
  sends a cab to the back after a no or a lapse OK
  shows a cab as free again after a no OK
  shows a cab as free again after the drop off OK
  shows a cab as free again when it lost its ride OK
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-6.md --base BASE --against HEAD` exits 0. A line for each of the 6 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the slice that shows a driver what the cab is asked to do, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 5. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided before this pass, on a card on 2026-12-26: the three doubts in pass 5's report become open items, and no code changes for them. They came into `docs/open-items.md` with this handoff's pull request. The other entries under "See the terminal" in `docs/rulings/box-3.md` are ruled by this freeze.
- **How it works.** A projection keeps one row for each cab on shift, saved together with the cab's events, as the office's board does. The endpoint reads the row and looks at Fleet's clock.

| What happened to the cab last | What `/cabs/{cabId}/screen` says |
|---|---|
| It was commissioned, or its shift ended | Off shift |
| Its shift started, or it dropped a customer off, or its driver said no | Free |
| It got an offer | Offer, with the offer's id, the ride's id and zone, and until when it holds |
| The offer's time is over, to the second | Free |
| Its driver said yes | Waiting, with the ride's id and zone |
| Dispatch confirmed the ride | On the way, with the address too |
| The customer got in | On board, with the same |
| Dispatch released it | Free, with the reason. It stays until the next offer or the end of the shift |
| Fleet doesn't know the cab | 404 |

- **What is worth Erik's look.**
  - **The terminal has to ask again and again.** Nothing tells it that an offer has come, and an offer holds for 30 seconds. Asked once a second, that was quick enough in the trial below.
  - **The screen can lag behind the driver's yes.** It shows what the cab has recorded. After both services were killed with yeses on their way, 6 of 24 drivers read "Free" though they had said yes, since the offer's time was over. Up to 33 seconds after the yes the screen told them how it ended. A terminal has to remember the yes. It is in `docs/open-items.md`.
  - **Whoever has a cab's id reads the customer's address.** Nothing in v1 has a sign-in. It is an open item, due when Fleet runs on anything but one's own PC.
  - **On a database that is kept, `projections rebuild` has to run once.** Until then the screen of a cab that is on shift says "Off shift". Tried with a shift started on pass 5's code: wrong before the rebuild, right after it. The AppHost keeps no database, so nothing here needs it yet.
  - **Five specs more than were modelled.** One is the second at which the offer is over, which `docs/open-items.md` asked for. The others hold what the eight didn't: that the zone is the ride's, what a no does, that the next offer shows nothing of the last customer, and a cab before its first shift.
- **Not chosen:**
  - **Reading the cab itself.** It knows the offer and the ride already, and would need the zone, the address and the reason besides. But its snapshot grows with every shift, and each look would load all of it.
  - **A push to the terminal,** by an open gRPC stream or another way. Nothing here has built or measured one, and asking every second was quick enough.
  - **`GET /cabs/{cabId}/terminal`.** The same address with a PUT says which device is installed, which is another thing.
  - **A 404 for a cab that is off shift.** The terminal could not tell it from a wrong id.
- **Tried with both services as programs of their own,** each with its own database, 24 cabs and 24 rides. A driver knew only the cab's screen, asked once a second, and said yes to 85 of 100 offers after up to 6 seconds:

| What was done | Rides with a cab | From the offer in the cab to the screen, median and most | The screen against the saved cab |
|---|---|---|---|
| One copy of each service | 23 when the trial ended | 0.61 and 1.01 seconds | 130 looks, no difference |
| Two copies of each | 23 when the trial ended | 0.51 and 1.03 seconds | 98 looks, no difference |
| Both killed after four yeses, and started again | 24 | 0.52 and 23.88 seconds, the time that Fleet was away | 250 looks, no difference |

- **In all three** each of the 96 offers was seen, no yes to an offer on the screen was refused, no ride had two cabs, no address was wrong and nothing went to the dead letters. The rides that had no cab yet were still looking, as rides that look at the same instant do (`docs/open-items.md`). A look took 3 to 5 milliseconds, as the median.
- **What the specs and tests don't catch.** Twenty-five faults were put into the code one at a time, and the specs and tests catch 23. The other two are harmless today. One keeps the last address for the next offer, which can't happen, since a release and a drop-off have cleared it by then. The other leaves out the line for a cab on shift that has no row, which only a database from before this pass has.
- **The canvas and Fleet's board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 218.
- Not in this pass: a driver's no, the cancel, the pick-up and the drop-off, a page for the terminal, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-26, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times, in two copies side by side, and once more from this handoff's own text: 259 passed, 42 pending and none failed, each time. That took 57 to 103 seconds side by side.
  - The changed board file was imported again: nine slices, with 92 specs.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- **No new gap in a JasperFx product** came up.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:43, on 2026-12-27 | `handoff-lint` | This handoff, as a draft, and the 6 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Marten's projections or its reads, Wolverine's HTTP endpoints, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs`

````csharp
using CritterCabs.Fleet.CabShift;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the read model of TerminalScreen.
/// </summary>
/// <remarks>
/// What the driver of one cab is asked to do now. The zone is the ride's, wherever the cab is. Only an open offer has an offer
/// id and a time it holds until, only a confirmed ride has an address, and only a cab that lost its ride has a notice. An offer
/// that nobody answers leaves no event, so whoever reads this asks for the screen as it stands now, with <see cref="At" />.
/// </remarks>
public record TerminalScreen(
    [property: Identity] Guid CabId, string Status, Guid? OfferId = null, Guid? RideId = null, string? Zone = null,
    string? Address = null, DateTimeOffset? HoldsUntil = null, string? Notice = null)
{
    /// <summary>The offer goes at the very second at which a yes to it is refused</summary>
    public TerminalScreen At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? new TerminalScreen(CabId, "Free") : this;
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. Each offer and each end of a ride makes a new row, so nothing
/// of a customer stays for the next one.
/// </summary>
public class TerminalScreenProjection : SingleStreamProjection<TerminalScreen, Guid>
{
    public override TerminalScreen? Evolve(TerminalScreen? screen, Guid id, IEvent e) => e.Data switch
    {
        ShiftStarted x => new TerminalScreen(x.CabId, "Free"),
        ShiftEnded => null,

        // A shift from before Fleet had this view has no row
        _ when screen is null => null,

        OfferReceived x => new TerminalScreen(x.CabId, "Offer", x.OfferId, x.RideId, x.Zone, HoldsUntil: x.HoldsUntil),
        OfferAccepted => screen with { Status = "Waiting", OfferId = null, HoldsUntil = null },
        RideConfirmed x => screen with { Status = "On the way", Address = x.Address },
        CustomerPickedUp => screen with { Status = "On board" },

        // The notice stays until the next offer, or the end of the shift
        CabReleased x => new TerminalScreen(x.CabId, "Free", Notice: x.Reason),
        OfferDeclined or CustomerDroppedOff => new TerminalScreen(screen.CabId, "Free"),
        _ => screen
    };
}

/// <summary>
/// What one cab's terminal shows, for whoever has the cab's id. The terminal asks again and again, since nothing tells it that an
/// offer has come.
/// </summary>
public static class TerminalScreenEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(Guid cabId, IQuerySession session, CancellationToken token) =>
        await session.CheckExistsAsync<Cab>(cabId, token)
            ? WolverineContinue.NoProblems
            : new ProblemDetails { Status = 404, Detail = "There is no such cab" };

    [WolverineGet("/cabs/{cabId}/screen")]
    public static async Task<TerminalScreen> Get(Guid cabId, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var screen = await session.LoadAsync<TerminalScreen>(cabId, token);
        return screen?.At(time.GetUtcNow()) ?? new TerminalScreen(cabId, "Off shift");
    }
}
````

## Appendix B — `tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the terminal. The driver sees what the cab is asked to do now.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TerminalScreen"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TerminalScreen), Chapter = "Cab ride")]
public class TerminalScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task shows_an_offer_by_its_zone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer1, Ride1, "Harbour", HoldsUntil: Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_the_ride_s_zone_wherever_the_cab_is()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 7, 40)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 8, 0, 3)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer1, Ride1, "Harbour", HoldsUntil: Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_an_offer_no_more_once_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_an_offer_no_more_at_the_second_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_an_offer_no_more_after_a_no()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task asks_the_driver_to_wait_after_a_yes()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Waiting", RideId: Ride1, Zone: "Harbour"));
    }

    [Test]
    public async Task shows_the_address_once_the_ride_is_confirmed()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "On the way", RideId: Ride1, Zone: "Harbour", Address: "1 Quay Street"));
    }

    [Test]
    public async Task says_why_a_ride_is_gone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
    }

    [Test]
    public async Task shows_the_next_offer_with_nothing_of_the_last_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)));
        GivenTheTimeIs(Jan(4, 8, 5, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer2, Ride2, "Station", HoldsUntil: Jan(4, 8, 5, 30)));
    }

    [Test]
    public async Task shows_a_customer_on_board()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "On board", RideId: Ride1, Zone: "Harbour", Address: "1 Quay Street"));
    }

    [Test]
    public async Task shows_the_cab_as_free_after_the_drop_off()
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

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_a_cab_that_is_off_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 7, 50));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Off shift"));
    }

    [Test]
    public async Task shows_a_cab_that_had_no_shift_yet_as_off_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Off shift"));
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-6-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 6 — report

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
