# Box 5 · pass 1 — The live screen

*Drafted 2026-12-27 in a cloud thread, after spike 7 and Erik's cards on box 5, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-5/pass-1-the-live-screen`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Let a cab's terminal hold a gRPC stream open to Fleet, on which Fleet pushes the driver's screen whenever it changes. A new offer is then on the terminal about 0.02 seconds after Dispatch made it, and nobody has to ask. When a copy of Fleet dies, the terminal opens its stream again at the other copy, and gets the screen as it stands. The test that kills a copy of Fleet shows it, with twelve terminals that see nothing but their streams.

The slice is See the terminal, which is built. It gets four more specs, on when a screen comes. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-5-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place six files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. All six are new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-5-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Contracts/Protos/terminal.proto` | New: the contract of the stream, and what it asks of a terminal |
| B | `src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs` | New: rings when a cab's screen has changed, and wakes the streams of that cab |
| C | `src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs` | New: the stream itself |
| D | `tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs` | New: the four specs, as steps |
| E | `tests/CritterCabs.Fleet.Specs/OpenStreams.cs` | New: six tests of what goes wrong with a stream, and of what it leaves out |
| F | `tests/CritterCabs.EndToEnd.Specs/Terminal.cs` | New: a small terminal, for the end-to-end tests |

**Then patch six files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-5-pass-1.md | git apply
```

| File | Change |
|---|---|
| `CabRideModel.cs` | The four new specs, as the import wrote them, with the stream of `CabCommissioned` put back, and the slice's new description |
| `TerminalScreen.cs` | A cab's save rings when its screen can have changed, and the stream and the endpoint read the screen in one way |
| `Program.cs` of Fleet | `ScreenBell` starts with Fleet, and Fleet pings on every HTTP/2 connection |
| `WholeCompany.cs` | The test that kills a copy of Fleet: its drivers see only the stream, and each gets a second offer after the kill |
| `EveryCall.cs` | New test: a call with an id that can't be read is refused |
| `FleetHost.cs` | What the specs open a stream with |

```patch
diff --git a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
index 4890105..6e5b796 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
@@ -687,5 +687,5 @@ public class CabRideModel : EventModelDefinition
 
         // From chapter 'See the terminal', actor ''.
-        // The driver sees what the cab is asked to do now.
+        // The driver sees what the cab is asked to do now. The terminal holds a stream open, and gets the screen at once, and again whenever it changes.
         model.View<TerminalScreen>()
             .On<ShiftStarted>()
@@ -937,5 +937,61 @@ public class CabRideModel : EventModelDefinition
                 ],
             })
-            .Describe("The driver sees what the cab is asked to do now.");
+            .LinksToSpecification("TerminalScreen/sends the screen at once when a terminal starts to watch", new SpecificationBody
+            {
+                Note = "The clock says 08:00:05. The offer was there before the terminal began to watch, as when it calls again",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
+                ],
+            })
+            .LinksToSpecification("TerminalScreen/sends an offer as soon as the cab has it", new SpecificationBody
+            {
+                Note = "The clock says 08:00:00. The terminal has watched since before the offer, and does nothing to get it",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Offer", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z" }),
+                ],
+            })
+            .LinksToSpecification("TerminalScreen/sends the cab as free at the second its offer is over", new SpecificationBody
+            {
+                Note = "The clock says 08:00:30. The terminal has watched since 08:00:29, and nothing is recorded in between",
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
+            .LinksToSpecification("TerminalScreen/sends the end of the shift", new SpecificationBody
+            {
+                Note = "The clock says 07:50:00. The terminal has watched since before the end",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftEnded") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T07:50:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("TerminalScreen", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["status"] = "Off shift" }),
+                ],
+            })
+            .Describe("The driver sees what the cab is asked to do now. The terminal holds a stream open, and gets the screen at once, and again whenever it changes.");
 
         // From chapter 'Accept an offer', actor ''.
diff --git a/src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs b/src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
index c06e1a1..50d34f6 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
@@ -23,4 +23,8 @@ public record TerminalScreen(
     /// <summary>The offer goes at the very second at which a yes to it is refused</summary>
     public TerminalScreen At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? new TerminalScreen(CabId, "Free") : this;
+
+    /// <summary>The screen of one cab as it stands now. A cab with no row is off shift</summary>
+    public static async Task<TerminalScreen> OfAsync(Guid cabId, IQuerySession session, DateTimeOffset now, CancellationToken token) =>
+        (await session.LoadAsync<TerminalScreen>(cabId, token))?.At(now) ?? new TerminalScreen(cabId, "Off shift");
 }
 
@@ -49,9 +53,16 @@ public class TerminalScreenProjection : SingleStreamProjection<TerminalScreen, G
         _ => screen
     };
+
+    /// <summary>Rings for the open streams, though not for a position, which changes nothing here</summary>
+    public override ValueTask RaiseSideEffects(IDocumentOperations operations, Guid cabId, IEventSlice<TerminalScreen> slice)
+    {
+        if (slice.Events().Any(e => e.Data is not ZoneEntered)) ScreenBell.Ring(operations, cabId);
+        return default;
+    }
 }
 
 /// <summary>
-/// What one cab's terminal shows, for whoever has the cab's id. The terminal asks again and again, since nothing tells it that an
-/// offer has come.
+/// What one cab's terminal shows, for whoever has the cab's id and asks once. The terminal itself holds a stream open, which is
+/// <see cref="ScreenWantedHandler" />.
 /// </summary>
 public static class TerminalScreenEndpoint
@@ -63,8 +74,5 @@ public static class TerminalScreenEndpoint
 
     [WolverineGet("/cabs/{cabId}/screen")]
-    public static async Task<TerminalScreen> Get(Guid cabId, IQuerySession session, TimeProvider time, CancellationToken token)
-    {
-        var screen = await session.LoadAsync<TerminalScreen>(cabId, token);
-        return screen?.At(time.GetUtcNow()) ?? new TerminalScreen(cabId, "Off shift");
-    }
+    public static Task<TerminalScreen> Get(Guid cabId, IQuerySession session, TimeProvider time, CancellationToken token) =>
+        TerminalScreen.OfAsync(cabId, session, time.GetUtcNow(), token);
 }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index aa1187d..6cdb1d1 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -98,4 +98,11 @@ builder.Services.AddWolverineGrpc();
 builder.AddCallsTo<DispatchCalls.DispatchCallsClient>("Dispatch");
 
+// A terminal holds a stream open for as long as it is on. Without the pings, one that lost its network would keep its stream here
+// for ever, since nothing says that it is gone
+builder.Services.AddSingleton<ScreenBell>();
+builder.Services.AddHostedService(services => services.GetRequiredService<ScreenBell>());
+builder.WebHost.ConfigureKestrel(kestrel =>
+    (kestrel.Limits.Http2.KeepAlivePingDelay, kestrel.Limits.Http2.KeepAlivePingTimeout) = (TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5)));
+
 // A command that leaves a field out is refused, and not read as an empty id or the year 1
 builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 4c4bd50..29a9358 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -99,6 +99,7 @@ public class WholeCompany(Company company)
 
     /// <summary>
-    /// One of the two copies of Fleet dies while twelve cabs have a ride, and each ride goes on to its end. With twelve, both copies
-    /// hold some of the cabs, whichever dies. The last of the tests here, since a dead copy stays dead
+    /// One of the two copies of Fleet dies while twelve cabs have a ride, and each ride goes on to its end. Its driver sees only the
+    /// stream that the cab's terminal holds open, which breaks for some of them, and shows the next offer all the same. With twelve,
+    /// both copies hold some of the cabs, whichever dies. The last of the tests here, since a dead copy stays dead
     /// </summary>
     [Test]
@@ -110,6 +111,7 @@ public class WholeCompany(Company company)
         using var dispatch = company.App.CreateHttpClient("dispatch", "http");
         var cabs = await Task.WhenAll(Enumerable.Range(21, 12).Select(OnShiftAsync));
-        await Task.WhenAll(cabs.Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
-        var rides = await Task.WhenAll(cabs.Select(WithARideAsync));
+        var terminals = cabs.Select(cab => new Terminal(company.App.GetEndpoint("fleet", "grpc"), cab)).ToArray();
+        await AskForRidesAsync();
+        var rides = await Task.WhenAll(cabs.Zip(terminals, WithARideAsync));
 
         await company.KillACopyOfFleetAsync();
@@ -123,4 +125,12 @@ public class WholeCompany(Company company)
         }));
 
+        await AskForRidesAsync();
+        await Task.WhenAll(cabs.Zip(terminals, WithARideAsync));
+        await Assert.That(terminals.Sum(terminal => terminal.Streams)).IsGreaterThan(cabs.Length);
+        foreach (var terminal in terminals) await terminal.DisposeAsync();
+
+        Task AskForRidesAsync() =>
+            Task.WhenAll(cabs.Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
+
         async Task<Guid> OnShiftAsync(int number)
         {
@@ -134,17 +144,9 @@ public class WholeCompany(Company company)
 
         // Its driver says yes to the offer, and Dispatch confirms the ride
-        async Task<Guid> WithARideAsync(Guid cab)
+        async Task<Guid> WithARideAsync(Guid cab, Terminal terminal)
         {
-            var offer = (await ScreenAsync(cab, "Offer")).OfferId!.Value;
+            var offer = Guid.Parse((await terminal.UntilAsync("Offer", TimeSpan.FromSeconds(60))).OfferId);
             await SendAsync(HttpMethod.Post, $"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow));
-            return (await ScreenAsync(cab, "On the way")).RideId!.Value;
-        }
-
-        async Task<TerminalScreen> ScreenAsync(Guid cab, string status)
-        {
-            TerminalScreen? screen = null;
-            await Assert.That(async () => (screen = await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!.Status)
-                .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(60));
-            return screen!;
+            return Guid.Parse((await terminal.UntilAsync("On the way", TimeSpan.FromSeconds(60))).RideId);
         }
 
diff --git a/tests/CritterCabs.Fleet.Specs/EveryCall.cs b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
index 58ec318..4ba3b38 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
@@ -82,4 +82,17 @@ public class EveryCall(FleetHost fleet)
     }
 
+    [Test]
+    [Arguments("")]
+    [Arguments("12")]
+    public async Task A_terminal_whose_cab_s_id_can_t_be_read_is_refused(string cab)
+    {
+        using var stream = fleet.Watch(cab);
+
+        var refusal = await Assert.That(async () => { await stream.NextAsync(TimeSpan.FromSeconds(3)); }).Throws<RpcException>();
+
+        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+        await Assert.That(refusal.Status.Detail).IsEqualTo($"\"{cab}\" is not an id");
+    }
+
     // A time that no clock gives. A call from another program can hold one
     private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
diff --git a/tests/CritterCabs.Fleet.Specs/FleetHost.cs b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
index 5e8bc53..381aff7 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetHost.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
@@ -2,4 +2,5 @@ using Alba;
 using Bobcat.Runtime;
 using CritterCabs.Contracts;
+using Grpc.Core;
 using Grpc.Net.Client;
 using Marten;
@@ -31,5 +32,10 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
 
     /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
-    public FleetCalls.FleetCallsClient Calls() => new(GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() }));
+    public FleetCalls.FleetCallsClient Calls() => new(Channel());
+
+    /// <summary>The stream that a cab's terminal opens</summary>
+    public ScreenStream Watch(string cabId) => new(new TerminalCalls.TerminalCallsClient(Channel()).WatchScreen(new ScreenWanted { CabId = cabId }));
+
+    private GrpcChannel Channel() => GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() });
 
     public async Task InitializeAsync()
@@ -77,2 +83,23 @@ public class NextSave : DocumentSessionListenerBase
     }
 }
+
+/// <summary>
+/// What one terminal gets from Fleet, screen by screen.
+/// </summary>
+public sealed class ScreenStream(AsyncServerStreamingCall<ScreenShown> call) : IDisposable
+{
+    private Task<bool>? _next;
+
+    /// <summary>The next screen, or null when none comes in time. Then the next call waits on</summary>
+    public async Task<ScreenShown?> NextAsync(TimeSpan patience)
+    {
+        _next ??= call.ResponseStream.MoveNext(CancellationToken.None);
+        if (await Task.WhenAny(_next, Task.Delay(patience)) != _next) return null;
+
+        var came = await _next;
+        _next = null;
+        return came ? call.ResponseStream.Current : throw new InvalidOperationException("The stream has ended");
+    }
+
+    public void Dispose() => call.Dispose();
+}
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the rows for `src` and `tests` under "Where things are" are replaced |
| `docs/event-model/README.md` | "What a driver sees, and when" is replaced by three points |
| `docs/state.md` | The first line under "Box", good state 1 and the row of See the terminal are replaced, and the ledger gains a row at its end |

```diff
-- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gives a cab's terminal a gRPC stream on which Fleet pushes the driver's screen. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
-- **What a driver sees, and when.** The terminal asks again and again, since nothing tells it of an offer. In a trial 24 terminals asked once a second, and their drivers had nothing else to go by. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
+- **The live screen, as built.** The terminal calls `WatchScreen` in `terminal.proto` and holds the stream open. It gets the whole screen at once, and again whenever it differs. The cab's save rings through PostgreSQL's `NOTIFY`, in the same transaction, so the ring comes when the change can be read, or not at all. `ScreenBell` hears it in each copy of Fleet and wakes the streams of that cab, whichever copy has the cab. An offer whose time is over records nothing, so the stream itself waits for that second. A ring can get lost with the connection to PostgreSQL, so each stream also looks every 5 seconds, and once when Fleet listens again.
+- **When a stream ends.** The terminal calls again and gets the screen as it stands, so it has nothing to catch up on. A copy of Fleet that is told to stop ends its streams by itself, or it would wait for them. A killed copy breaks them, and one that hangs is noticed by the terminal's pings.
+- **What a driver sees, and when.** In a trial through Aspire's one address, with 12 cabs on two copies of Fleet, an offer was on the terminal 0.02 seconds after Dispatch had made it, as the median. The most was 0.25 seconds, 1 with every connection to PostgreSQL cut, and 5.3 with a copy of Fleet killed, since a cab of the dead copy is silent for that long. Before the stream, 24 terminals asked over HTTP once a second. An offer showed 0.6 seconds after the cab had it, as the median, and 1.03 at most, with one copy of Fleet and with two. In 478 looks at the database, also around a kill of both services, the saved screens never differed from the saved cabs. The screen can lag behind a yes that was answered 202, until the cab has recorded it. `docs/open-items.md` says what a terminal has to do about that.
-Box 5: two sessions at most, none spent, and the first after v1. **Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.** One session is planned. The second is spare, for what the reviews find.
+Box 5: two sessions at most, one spent, and the first after v1. **Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.** One session is planned. The second is spare, for what the reviews find.
-1. The live screen: Fleet pushes the driver's screen to the terminal over an open stream, and a test kills a copy of Fleet while twelve terminals watch.
+1. The live screen: Fleet pushes the driver's screen to the terminal over an open stream, and a test kills a copy of Fleet while twelve terminals watch. Met on DATE.
+| 5 | 1 | DATE | The live screen: Fleet pushes the driver's screen to the terminal over an open gRPC stream, also after a copy of Fleet dies, with four more specs green in See the terminal: good state 1 |
-| 2, a ride | See the terminal, in Fleet | Green, 16 specs. Four more are handed off |
+| 2, a ride | See the terminal, in Fleet | Green, 20 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 16 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-5-pass-1-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/terminal.proto
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/Terminal.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/OpenStreams.cs
tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs
```

2. `sha256sum` over the 12 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
71eece56c4c4eaf804980dadb1c817f66082c9dae34a111478e3bbe311184d5a  src/CritterCabs.Contracts/Protos/terminal.proto
3d39cac86ae479d882edcb1ccb50f0c8199dcd791680844ce97e6a88a02b5d9d  src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs
99e3aa10ef3b6fb56060354e1efa331e82db988d56e6c88d2b9c28eefc56c90f  src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs
70ef45344492780bcbe32fd9c433acee2de9453c46cc33a9f44860c9cd8f41fe  tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs
b76be60b4fb3300d1514d872fccf30aa81291789bb969af93ec43a5bca5bfa36  tests/CritterCabs.Fleet.Specs/OpenStreams.cs
5eac36062714c9c532eda4d718616adf6254e05a27ccbe5ae58539521e69986c  tests/CritterCabs.EndToEnd.Specs/Terminal.cs
22f198f3ab8fcf27b873dad3c3a3b4a3eab98f89d8eb5a8f2c622a25045274b5  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
4fa5a2f8eb377b486aa6f088d1e4d7ebe6bd16114cce5831402ef59587dde7d2  src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
a85b4f28a50b2dfe536c757990d7716267608140b3d6cd8ecf9d8441bf04018f  src/CritterCabs.Fleet/Program.cs
9e9d87ffca4a85debf536532c93b99d822ea6f74b05c74f278cda87da76769e0  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
15e0abb296f52beccff7437564da8fdc0ee9f369663c1fe4bc95f7cb36bc9446  tests/CritterCabs.Fleet.Specs/EveryCall.cs
926863afd62d3df3454918961f436ad6f711bbfe8966980ef88ee0fe49ab33d3  tests/CritterCabs.Fleet.Specs/FleetHost.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 383`, `failed: 0`, `succeeded: 383` and `skipped: 0`. The 383 are the 64 specs of chapter 1, the 191 of the ride's 18 slices, and 128 tests, of which eight are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary.
6. All 255 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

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
  sends an offer as soon as the cab has it OK
  sends the cab as free at the second its offer is over OK
  sends the end of the shift OK
  sends the screen at once when a terminal starts to watch OK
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-5-pass-1.md --base BASE --against HEAD` exits 0. A line for each of the 12 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the stream to a cab's terminal, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 5's one good state. Until now nothing tells a terminal that an offer has come, and the driver has 30 seconds to answer. Spike 7 measured that Fleet can push offers. This builds it, on gRPC and actors, which this project is about.
- Decided before this pass: the three rulings at the top of `docs/rulings/box-5.md`. Decided with this freeze: the entries under them.
- **How it works:**

| Step | Where | What happens |
|---|---|---|
| 1 | The terminal | It calls `WatchScreen` with its cab's id, at Fleet's one gRPC address, and gets a stream from whichever copy takes the call |
| 2 | That copy of Fleet | It listens for the cab, reads the saved screen and sends it |
| 3 | The cab, in either copy | It saves an event, the screen's row, and a `NOTIFY` with its id, in one transaction |
| 4 | PostgreSQL | It passes the ring to both copies once the save has gone through |
| 5 | The copy with the stream | It reads the screen again, and sends it if it differs |

- **What is worth Erik's look.**
  - **The stream sends the screen, and not each offer.** Spike 7 tried both. A terminal that was away for 40 seconds got offers that were over by then. The screen is right each time, and needs no place to go on from.
  - **Three duties are the terminal's.** It pings, it calls again after every end, and it gives up after 2 seconds without a first screen. `terminal.proto` says so, and `Terminal.cs` in the end-to-end tests is a small one that does all three.
  - **A frozen copy of Fleet still costs its terminals 10 to 17 seconds.** 10 of them are the pings. The goal asks for a copy that dies, and that costs a terminal less than a second.
  - **The address over HTTP stays,** as ruled. Both read the screen with one method, so they can't differ.
  - **The slice keeps its name and its place on the canvas.** Its description says that the terminal holds a stream open.
  - **Whoever has a cab's id can watch its screen,** and with it the customer's address, as with the address over HTTP. Nothing in CritterCabs has a sign-in. `docs/open-items.md` has it.
- **Not chosen:**
  - **To wait for WolverineFx 7.5.** None of the five issues from spike 7 gets in the way. A handler that is one iterator avoids [wolverine#7052](https://github.com/JasperFx/wolverine/issues/7052), and `notify` in place of a select avoids [marten#6502](https://github.com/JasperFx/marten/issues/6502). A terminal that closed its stream left no warning in Fleet's log ([wolverine#7054](https://github.com/JasperFx/wolverine/issues/7054)). That was so for 12 of 12, since the stream ends itself.
  - **To ask the cab.** An actor's answer that is a stream is saved as an event ([wolverine#7053](https://github.com/JasperFx/wolverine/issues/7053)), and the cab may be in the other copy.
  - **A look at the database every second, with no bell.** It is simpler, and an offer is then half a second late.
  - **The offers in a message to the stream.** In spike 7 that lost everything as soon as the cab and the stream were in different copies.
- **Tried with the AppHost,** two copies of Fleet, and terminals as a program of their own. The drivers saw only the stream, and answered over HTTP. The time is from when Dispatch made the offer until the terminal had it:

| What was done | Offers | Median and most |
|---|---|---|
| Nothing, 6 cabs | 63 rides ended | 0.020 and 0.245 seconds |
| A copy of Fleet killed, 12 cabs | 200 | 0.017 and 5.26 seconds. A dead copy's cabs are silent for that long |
| Every connection to PostgreSQL cut, 12 cabs | 190 | 0.021 and 0.967 seconds |
| PostgreSQL frozen for 12 seconds, 12 cabs | 242 | 0.016 and 0.269 seconds. No stream broke |
| PostgreSQL stopped, and started again after 9 seconds, 12 cabs | 82 | 0.014 and 0.485 seconds. Every stream broke, and each terminal had its screen again within a second of the start |

- **What it does to a terminal's stream:**

| What was done | Until the terminal had a screen again |
|---|---|
| A copy of Fleet killed | 0.2 to 0.8 seconds, for the 3 of 12 streams that it had |
| A copy told to stop, by Aspire | 0.2 seconds. The copy was gone after 0.9 seconds, and without the stream's own end after 18.6 |
| A copy frozen for 40 seconds | 10.3 to 16.9 seconds. Without the rule of 2 seconds, 10.5 to 40 |
| The terminals frozen | Fleet let go of their streams within 9 seconds, and they had new ones as soon as they went on |

- **What the specs and tests don't catch.** 19 faults were put in one at a time, and all are caught. Four things are held by no test. The pings in `Program.cs` were tried by freezing the terminals. A stream that begins to listen only after its first look would miss a change that falls between the two, until its next look 5 seconds later. One that is still listed after its end would only cost memory. And a position that rings would only cost a read.
- **Expected in the log.** Marten warns once at Fleet's start that `TerminalScreenProjection` has side effects and runs inline. That is meant so: the ring has to be in the cab's own transaction. A rebuild of the view doesn't ring.
- **No new finding** in a JasperFx product.
- **The canvas and Fleet's board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the board files, all 255. The slice's frame on the canvas grew to make room.
- Not in this pass: a page or an app for the driver, answers over the stream, a stream for the customer or the office, a sign-in, any change to `Cab.cs` or to Dispatch, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.3, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run 20 times on these files, 12 of them in two copies of the repo side by side: `total: 383`, `failed: 0`, `succeeded: 383` and `skipped: 0` each time, in 80 seconds at most. One more run does not count, since the folder it ran in was deleted while it ran.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.3 and Marten 10.7.0, the newest on NuGet on 2026-12-28 at 00:15 UTC.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-28 00:48 | `handoff-lint` | This handoff, as a draft, and the twelve files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC support, its actors or its hosted services, Marten's projections, or Bobcat's specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Contracts/Protos/terminal.proto`

````protobuf
syntax = "proto3";

package crittercabs;

import "google/protobuf/timestamp.proto";

option csharp_namespace = "CritterCabs.Contracts";

// What a cab's terminal asks of Fleet. An id is a GUID, written as text
service TerminalCalls {
  // The screen of one cab as it stands, at once, and again whenever it changes. Each is the whole screen, so a terminal that was
  // away has missed nothing it needs. The call ends when either side ends it, and the terminal then calls again, also when it
  // ended without an error. A cab that Fleet doesn't know is answered with NOT_FOUND.
  //
  // Nothing comes while nothing changes, so a dead connection looks the same as a quiet one. A terminal needs HTTP/2 pings to
  // tell. And since the first screen comes at once, one that has none after 2 seconds calls again, over a new connection
  rpc WatchScreen (ScreenWanted) returns (stream ScreenShown);
}

message ScreenWanted {
  string cab_id = 1;
}

message ScreenShown {
  // "Off shift", "Free", "Offer", "Waiting", "On the way" or "On board"
  string status = 1;

  // Set only while the driver can answer the offer
  optional string offer_id = 2;
  optional string ride_id = 3;

  // Where the ride starts, wherever the cab is
  optional string zone = 4;

  // Where the customer waits. Set only once the ride is the cab's
  optional string address = 5;

  // The offer is over at this very second, by Fleet's clock, and the next screen says so
  google.protobuf.Timestamp holds_until = 6;

  // Why the ride is gone, such as "Too late" or "Customer cancelled"
  optional string notice = 7;
}
````

## Appendix B — `src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs`

````csharp
using System.Collections.Concurrent;
using System.Threading.Channels;
using Marten;
using Npgsql;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Rings when a cab's screen has changed, for the open streams in this copy of Fleet. The change can be saved by the other copy,
/// so it is PostgreSQL that passes the ring on, to whoever listens at that moment.
/// </summary>
public class ScreenBell(IConfiguration configuration, ILogger<ScreenBell> log) : BackgroundService
{
    private readonly ConcurrentDictionary<Ear, Guid> _ears = [];

    /// <summary>
    /// Rings once these changes are saved, and not at all if they aren't. It is no "select pg_notify", since the row that a select
    /// gives back can hide that the save has failed (JasperFx/marten issue 6502)
    /// </summary>
    public static void Ring(IDocumentOperations changes, Guid cabId) => changes.QueueSqlCommand($"notify screens, '{cabId}'");

    /// <summary>An ear for the stream of one cab, until it is disposed</summary>
    public Ear Listen(Guid cabId)
    {
        var ear = new Ear(this);
        _ears[ear] = cabId;
        return ear;
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await ListenToPostgresAsync(stop);
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogWarning("Fleet can't hear which screens change, and tries again in a second: {Reason}", e.Message);
                await Task.Delay(TimeSpan.FromSeconds(1), stop);
            }
        }
    }

    private async Task ListenToPostgresAsync(CancellationToken stop)
    {
        // Not from the pool, since it stays open. PostgreSQL is asked every 5 seconds, or a dead connection would look like a quiet one
        var settings = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString("Fleet")) { Pooling = false, KeepAlive = 5 };
        await using var connection = new NpgsqlConnection(settings.ToString());
        connection.Notification += (_, ring) => Wake(Guid.Parse(ring.Payload));
        await connection.OpenAsync(stop);
        await using (var listen = new NpgsqlCommand("listen screens", connection)) await listen.ExecuteNonQueryAsync(stop);

        // What rang while nobody listened is lost, so every stream looks once
        Wake();
        while (true) await connection.WaitAsync(stop);
    }

    private void Wake(Guid? cabId = null)
    {
        foreach (var (ear, cab) in _ears)
            if (cabId is null || cabId == cab) ear.Wake();
    }

    /// <summary>Keeps what rings while its stream is busy, as one ring</summary>
    public sealed class Ear(ScreenBell bell) : IDisposable
    {
        private readonly Channel<bool> _rings = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

        /// <summary>Until it rings, or this much time has passed, or the stream ends</summary>
        public async Task WaitAsync(TimeSpan longest, TimeProvider time, CancellationToken end)
        {
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(end);
            await Task.WhenAny(_rings.Reader.ReadAsync(waiting.Token).AsTask(), Task.Delay(longest, time, waiting.Token));
            await waiting.CancelAsync();
        }

        public void Wake() => _rings.Writer.TryWrite(true);

        public void Dispose() => bell._ears.TryRemove(this, out _);
    }
}
````

## Appendix C — `src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs`

````csharp
using System.Runtime.CompilerServices;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine.Grpc;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Fleet's side of terminal.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request.
/// </summary>
[WolverineGrpcService]
public abstract class TerminalGrpcService : TerminalCalls.TerminalCallsBase;

/// <summary>
/// Sends the screen of one cab as it stands, and again whenever it changes. The stream can be open in the copy of Fleet that
/// doesn't have the cab, so it reads what the cab has saved, and doesn't ask the cab.
/// </summary>
public static class ScreenWantedHandler
{
    /// <summary>A stream looks this often by itself, since a ring can get lost with the connection to PostgreSQL</summary>
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    public static void Validate(ScreenWanted wanted) => Calls.CheckIds(wanted.CabId);

    // One method that yields, with every look at the database inside it. If this looked first and then returned a stream, a
    // database that is away would give the terminal an empty stream and no error (JasperFx/wolverine issue 7052)
    public static async IAsyncEnumerable<ScreenShown> Handle(ScreenWanted wanted, ScreenBell bell, IDocumentStore store,
        TimeProvider time, IHostApplicationLifetime fleet, [EnumeratorCancellation] CancellationToken terminal)
    {
        var cabId = Guid.Parse(wanted.CabId);

        // Before the first look, or a change between the two would be missed
        using var ear = bell.Listen(cabId);

        // A copy of Fleet that stops waits for its open calls, for half a minute. So a stream ends by itself, and its terminal calls
        // the other copy
        using var end = CancellationTokenSource.CreateLinkedTokenSource(terminal, fleet.ApplicationStopping);

        await using (var session = store.QuerySession())
        {
            if (!await session.CheckExistsAsync<Cab>(cabId, terminal)) throw new KeyNotFoundException("There is no such cab");
        }

        TerminalScreen? shown = null;
        while (!end.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            TerminalScreen screen;
            await using (var session = store.QuerySession()) screen = await TerminalScreen.OfAsync(cabId, session, now, terminal);
            if (screen != shown) yield return ToMessage(shown = screen);

            // Nothing rings when an offer's time is over
            var wait = screen.HoldsUntil - now is { } left && left < LongestWait ? left : LongestWait;
            await ear.WaitAsync(wait, time, end.Token);
        }
    }

    private static ScreenShown ToMessage(TerminalScreen screen)
    {
        var message = new ScreenShown { Status = screen.Status, HoldsUntil = screen.HoldsUntil?.ToTimestamp() };

        // A text field in a gRPC message can't be set to null
        if (screen.OfferId is { } offerId) message.OfferId = offerId.ToString();
        if (screen.RideId is { } rideId) message.RideId = rideId.ToString();
        if (screen.Zone is { } zone) message.Zone = zone;
        if (screen.Address is { } address) message.Address = address;
        if (screen.Notice is { } notice) message.Notice = notice;
        return message;
    }
}
````

## Appendix D — `tests/CritterCabs.Fleet.Specs/WatchScreenSpecs.cs`

````csharp
using Bobcat;
using Bobcat.Runtime;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the terminal, over the stream that the terminal holds open. What the screen shows is held by TerminalScreenSpecs. Here it is
// when it comes.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TerminalScreen"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TerminalScreen), Chapter = "Cab ride")]
public class WatchScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    // Shorter than the 5 seconds after which a stream looks by itself, so what comes in time was told
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);

    private readonly FleetHost _fleet = fleet;
    private ScreenStream? _stream;

    [After(Test)]
    public void Close() => _stream?.Dispose();

    [Test]
    public async Task sends_the_screen_at_once_when_a_terminal_starts_to_watch()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        WhenTheTerminalStartsToWatch();

        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });
    }

    [Test]
    public async Task sends_an_offer_as_soon_as_the_cab_has_it()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });

        await GivenEvents<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });
    }

    [Test]
    public async Task sends_the_cab_as_free_at_the_second_its_offer_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 29));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });

        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });
    }

    [Test]
    public async Task sends_the_end_of_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 7, 50));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });

        await GivenEvents<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));

        await ThenTheTerminalGets(new ScreenShown { Status = "Off shift" });
    }

    [StepText("the terminal of cab 12 starts to watch")]
    private void WhenTheTerminalStartsToWatch()
    {
        using var step = ScenarioRecorder.Step("When", "the terminal of cab 12 starts to watch");
        _stream = _fleet.Watch($"{Cab12}");
    }

    [StepText("the terminal gets a screen")]
    private async Task ThenTheTerminalGets(ScreenShown screen)
    {
        using var step = ScenarioRecorder.Step("Then", $"the terminal gets a screen: {screen.Status}");
        Check("screen", screen, await _stream!.NextAsync(Patience));
    }
}
````

## Appendix E — `tests/CritterCabs.Fleet.Specs/OpenStreams.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What a stream to a terminal does when something goes wrong, and what it leaves out. What it sends is held by the specs of See
/// the terminal.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class OpenStreams(FleetHost fleet) : FleetSpec(fleet)
{
    private readonly FleetHost _fleet = fleet;
    private IDocumentStore Store => _fleet.Host.Services.GetRequiredService<IDocumentStore>();

    [Before(Test)]
    public Task ACabOnShift() => SaveAsync(
        new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
        new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));

    [Test]
    public async Task A_cab_that_Fleet_does_not_know_is_not_found()
    {
        using var stream = _fleet.Watch($"{Cab99}");

        var refusal = await Assert.That(async () => { await stream.NextAsync(TimeSpan.FromSeconds(3)); }).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.NotFound);
        await Assert.That(refusal.Status.Detail).IsEqualTo("There is no such cab");
    }

    [Test]
    public async Task A_screen_that_has_not_changed_is_not_sent_again()
    {
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Free");

        await using var session = Store.LightweightSession();
        session.Events.Append(Cab12, new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 7, 40)));
        ScreenBell.Ring(session, Cab12); // Which a position doesn't do by itself
        await session.SaveChangesAsync();

        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(1))).IsNull();
    }

    // The specs send no screen with either
    [Test]
    public async Task The_address_and_the_notice_come_too()
    {
        await SaveAsync(Offer, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)), new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(3)))
            .IsEqualTo(new ScreenShown { Status = "On the way", RideId = $"{Ride1}", Zone = "Harbour", Address = "1 Quay Street" });

        await SaveAsync(new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(3))).IsEqualTo(new ScreenShown { Status = "Free", Notice = "Customer cancelled" });
    }

    // The offer is saved while nobody listens. Fleet listens again after a second, and then every stream looks
    [Test]
    public async Task An_offer_comes_though_the_connection_to_PostgreSQL_was_cut()
    {
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Free");

        await using var session = Store.QuerySession();
        var cut = await session.QueryAsync<bool>("select pg_terminate_backend(pid) from pg_stat_activity where query = 'listen screens'");
        await SaveAsync(Offer);

        await Assert.That(cut).IsEquivalentTo([true]);
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Offer");
    }

    // With a bell that listens to nothing
    [Test]
    public async Task An_offer_comes_within_5_seconds_though_its_ring_is_lost()
    {
        await using var screens = Screens(new Lifetime()).GetAsyncEnumerator();
        await Assert.That(await screens.MoveNextAsync()).IsTrue();

        await SaveAsync(Offer);

        await Assert.That(await screens.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(7))).IsTrue();
        await Assert.That(screens.Current.Status).IsEqualTo("Offer");
    }

    // Or a copy of Fleet that is told to stop would wait half a minute for the terminals
    [Test]
    public async Task A_stream_ends_when_Fleet_stops()
    {
        var fleet = new Lifetime();
        await using var screens = Screens(fleet).GetAsyncEnumerator();
        await Assert.That(await screens.MoveNextAsync()).IsTrue();

        fleet.StopApplication();

        await Assert.That(await screens.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(1))).IsFalse();
    }

    private static OfferReceived Offer => new(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0));

    private IAsyncEnumerable<ScreenShown> Screens(Lifetime fleet)
    {
        var bell = new ScreenBell(new ConfigurationBuilder().Build(), NullLogger<ScreenBell>.Instance);
        return ScreenWantedHandler.Handle(new ScreenWanted { CabId = $"{Cab12}" }, bell, Store, TimeProvider.System, fleet, CancellationToken.None);
    }

    private async Task SaveAsync(params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.Append(Cab12, events);
        await session.SaveChangesAsync();
    }

    private class Lifetime : IHostApplicationLifetime
    {
        private readonly CancellationTokenSource _stopping = new();

        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => _stopping.Token;
        public CancellationToken ApplicationStopped => CancellationToken.None;
        public void StopApplication() => _stopping.Cancel();
    }
}
````

## Appendix F — `tests/CritterCabs.EndToEnd.Specs/Terminal.cs`

````csharp
using CritterCabs.Contracts;
using Grpc.Core;
using Grpc.Net.Client;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A cab's terminal, as far as its screen goes. It holds a stream open to Fleet, and opens another whenever that one ends, breaks or
/// stays silent, as terminal.proto asks of it.
/// </summary>
public sealed class Terminal : IAsyncDisposable
{
    private readonly CancellationTokenSource _off = new();
    private readonly Task _watching;
    private volatile ScreenShown? _screen;

    public Terminal(Uri fleet, Guid cabId) => _watching = WatchAsync(fleet, new ScreenWanted { CabId = $"{cabId}" });

    /// <summary>How many streams have brought a screen</summary>
    public int Streams { get; private set; }

    /// <summary>The first screen from now on with this status. One that is there already counts</summary>
    public async Task<ScreenShown> UntilAsync(string status, TimeSpan patience)
    {
        await Assert.That(() => _screen?.Status).Eventually(now => now.IsEqualTo(status), patience);
        return _screen!;
    }

    private async Task WatchAsync(Uri fleet, ScreenWanted wanted)
    {
        while (!_off.IsCancellationRequested)
        {
            // The pings tell when the other end is gone
            using var channel = GrpcChannel.ForAddress(fleet, new()
            {
                HttpHandler = new SocketsHttpHandler { KeepAlivePingDelay = TimeSpan.FromSeconds(5), KeepAlivePingTimeout = TimeSpan.FromSeconds(5) }
            });
            using var silent = CancellationTokenSource.CreateLinkedTokenSource(_off.Token);
            silent.CancelAfter(TimeSpan.FromSeconds(2));
            try
            {
                using var call = new TerminalCalls.TerminalCallsClient(channel).WatchScreen(wanted, cancellationToken: silent.Token);
                for (var first = true; await call.ResponseStream.MoveNext(CancellationToken.None); first = false)
                {
                    silent.CancelAfter(Timeout.InfiniteTimeSpan);
                    if (first) Streams++;
                    _screen = call.ResponseStream.Current;
                }
            }
            catch (RpcException) { }

            await Task.Delay(TimeSpan.FromSeconds(0.2));
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _off.CancelAsync();
        await _watching;
        _off.Dispose();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-5-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 5 · pass 1 — report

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
