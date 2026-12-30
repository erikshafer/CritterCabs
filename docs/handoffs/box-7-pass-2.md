# Box 7 · pass 2 — The cabs of a leader that hangs

*Drafted 2026-12-29 in a cloud thread, after Erik's ruling on how a leader that hangs loses its cabs, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-7/pass-2-the-cabs-of-a-hung-leader`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Let the cabs of a copy of Fleet that hangs go to the other copy, also when it is the leader, the copy that hands out the cabs. Today the leader keeps its lock in PostgreSQL for as long as its process is there, so its cabs hear nothing until it goes on. After this pass each copy looks every second whether the leader is silent. After 5 seconds of silence it ends the connection that holds the lock, and the other copy leads.

It is no slice. The commands, the events, the contracts and the specs stay as they are, and so does the Event Model. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-7-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place three files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. All three are new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-7-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs` | New: the service: each copy looks every second whether the leader is silent, and ends its connection after 5 seconds |
| B | `tests/CritterCabs.Fleet.Specs/SilentLeader.cs` | New: the test of which connections it ends, and which it leaves alone |
| C | `tests/CritterCabs.EndToEnd.Specs/HungCopy.cs` | New: a copy of Fleet that stands still until the test lets it go on, on Windows, Linux and macOS |

**Then patch two files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-7-pass-2.md | git apply
```

| File | Change |
|---|---|
| `Program.cs` of Fleet | Starts the new service |
| `WholeCompany.cs` | One test more, the box's own. What it shares with the test in which a copy dies is now in methods that both use. The AppHosts of the tests start one after the other |

```patch
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index 6cdb1d1..99672ad 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -98,4 +98,7 @@ builder.Services.AddWolverineGrpc();
 builder.AddCallsTo<DispatchCalls.DispatchCallsClient>("Dispatch");
 
+// When the copy that hands out the cabs hangs, the other one takes that over
+builder.Services.AddHostedService<LeaderWatch>();
+
 // A terminal holds a stream open for as long as it is on. Without the pings, one that lost its network would keep its stream here
 // for ever, since nothing says that it is gone
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index 1112bc3..9a5611f 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -2,4 +2,5 @@ using System.Diagnostics;
 using System.Net;
 using System.Net.Http.Json;
+using System.Text;
 using Aspire.Hosting;
 using Aspire.Hosting.ApplicationModel;
@@ -10,4 +11,6 @@ using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
 using Grpc.Net.Client;
+using Microsoft.Extensions.DependencyInjection;
+using Npgsql;
 using TUnit.Core.Interfaces;
 
@@ -98,4 +101,41 @@ public class WholeCompany(Company company)
     }
 
+    /// <summary>
+    /// The copy of Fleet that hands out the cabs, the leader, stands still while twelve cabs have a ride. The other copy takes all of
+    /// the cabs over, so each driver gets on with the ride, and Dispatch finds them for twelve more. With twelve, some of the cabs live
+    /// in the copy that stands still. What a driver does goes straight to the other one here, since Aspire goes on sending calls to both
+    /// </summary>
+    [Test]
+    [DependsOn(nameof(A_shift_and_a_ride_run_from_end_to_end))]
+    [DependsOn(nameof(CritterWatch_and_both_services_hear_each_other))]
+    public async Task The_cabs_go_on_within_15_seconds_when_the_leader_hangs()
+    {
+        using var fleet = company.App.CreateHttpClient("fleet", "http");
+        var cabs = await Task.WhenAll(Enumerable.Range(41, 12).Select(number => OnShiftAsync(fleet, number)));
+        await AskForRidesAsync(cabs.Length);
+        var rides = await Task.WhenAll(cabs.Select(cab => WithARideAsync(fleet, cab)));
+
+        using (var hung = await company.StopTheLeaderAsync())
+        {
+            await Task.WhenAll(cabs.Zip(rides, (cab, ride) => PickUpAsync(hung.TheOther, cab, ride))).WaitAsync(TimeSpan.FromSeconds(15));
+            await Task.WhenAll(cabs.Zip(rides, (cab, ride) => DropOffAsync(hung.TheOther, cab, ride)));
+
+            await AskForRidesAsync(cabs.Length);
+            rides = await Task.WhenAll(cabs.Select(cab => WithARideAsync(hung.TheOther, cab)));
+        }
+
+        // The copy that stood still goes on, and these rides end too
+        await Task.WhenAll(cabs.Zip(rides, async (cab, ride) =>
+        {
+            await PickUpAsync(fleet, cab, ride);
+            await DropOffAsync(fleet, cab, ride);
+            await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/shifts/{cab.ShiftId}/end", new EndShift(cab.Id, cab.ShiftId, DateTimeOffset.UtcNow));
+        }));
+
+        // Dispatch notes each question and each offer that got no answer
+        var log = (await company.CopiesOfAsync("dispatch", 1)).Single().Log;
+        await Assert.That(log).Contains("Now listening on").And.DoesNotContain("Fleet did not say").And.DoesNotContain("did not reach Fleet");
+    }
+
     /// <summary>
     /// One of the two copies of Fleet dies while twelve cabs have a ride, and each ride goes on to its end. Its driver sees only the
@@ -104,14 +144,12 @@ public class WholeCompany(Company company)
     /// </summary>
     [Test]
-    [DependsOn(nameof(A_shift_and_a_ride_run_from_end_to_end))]
-    [DependsOn(nameof(CritterWatch_and_both_services_hear_each_other))]
+    [DependsOn(nameof(The_cabs_go_on_within_15_seconds_when_the_leader_hangs))]
     public async Task A_ride_goes_on_when_the_copy_of_Fleet_that_holds_its_cab_dies()
     {
         using var fleet = company.App.CreateHttpClient("fleet", "http");
-        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
-        var cabs = await Task.WhenAll(Enumerable.Range(21, 12).Select(OnShiftAsync));
-        var terminals = cabs.Select(cab => new Terminal(company.App.GetEndpoint("fleet", "grpc"), cab)).ToArray();
-        await AskForRidesAsync();
-        var rides = await Task.WhenAll(cabs.Zip(terminals, WithARideAsync));
+        var cabs = await Task.WhenAll(Enumerable.Range(21, 12).Select(number => OnShiftAsync(fleet, number)));
+        var terminals = cabs.Select(cab => new Terminal(company.App.GetEndpoint("fleet", "grpc"), cab.Id)).ToArray();
+        await AskForRidesAsync(cabs.Length);
+        var rides = await Task.WhenAll(cabs.Zip(terminals, SeesARideAsync));
 
         await company.KillACopyOfFleetAsync();
@@ -119,50 +157,86 @@ public class WholeCompany(Company company)
         await Task.WhenAll(cabs.Zip(rides, async (cab, ride) =>
         {
-            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/rides/{ride}/pick-up", new PickUpCustomer(cab, ride, DateTimeOffset.UtcNow));
-            await UntilAsync(ride, "On board");
-            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/rides/{ride}/drop-off", new DropOffCustomer(cab, ride, DateTimeOffset.UtcNow));
-            await UntilAsync(ride, "Dropped off");
+            await PickUpAsync(fleet, cab, ride);
+            await DropOffAsync(fleet, cab, ride);
         }));
 
-        await AskForRidesAsync();
-        await Task.WhenAll(cabs.Zip(terminals, WithARideAsync));
+        await AskForRidesAsync(cabs.Length);
+        await Task.WhenAll(cabs.Zip(terminals, SeesARideAsync));
         await Assert.That(terminals.Sum(terminal => terminal.Streams)).IsGreaterThan(cabs.Length);
         foreach (var terminal in terminals) await terminal.DisposeAsync();
 
-        Task AskForRidesAsync() =>
-            Task.WhenAll(cabs.Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
-
-        async Task<Guid> OnShiftAsync(int number)
+        // Its driver says yes to the offer, and Dispatch confirms the ride
+        async Task<Guid> SeesARideAsync(CabAtWork cab, Terminal terminal)
         {
-            var (now, terminal) = (DateTimeOffset.UtcNow, Guid.CreateVersion7());
-            var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(number, now)));
-            var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(number, now)));
-            await SendAsync(HttpMethod.Put, $"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now));
-            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/shifts", new StartShift(cab, Guid.CreateVersion7(), driver, terminal, "Harbour", now));
-            return cab;
+            await SayYesAsync(fleet, cab, Guid.Parse((await terminal.UntilAsync("Offer", TimeSpan.FromSeconds(60))).OfferId));
+            return Guid.Parse((await terminal.UntilAsync("On the way", TimeSpan.FromSeconds(60))).RideId);
         }
+    }
 
-        // Its driver says yes to the offer, and Dispatch confirms the ride
-        async Task<Guid> WithARideAsync(Guid cab, Terminal terminal)
+    private record CabAtWork(Guid Id, Guid ShiftId);
+
+    private static async Task<CabAtWork> OnShiftAsync(HttpClient fleet, int number)
+    {
+        var (now, terminal, shift) = (DateTimeOffset.UtcNow, Guid.CreateVersion7(), Guid.CreateVersion7());
+        var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(number, now)));
+        var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(number, now)));
+        await SendAsync(fleet, HttpMethod.Put, $"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now));
+        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab}/shifts", new StartShift(cab, shift, driver, terminal, "Harbour", now));
+        return new CabAtWork(cab, shift);
+    }
+
+    private async Task AskForRidesAsync(int count)
+    {
+        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
+        await Task.WhenAll(Enumerable.Range(1, count).Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
+    }
+
+    /// <summary>The driver says yes to the next offer, and Dispatch confirms the ride. The screen is read, and no stream brings it</summary>
+    private static async Task<Guid> WithARideAsync(HttpClient fleet, CabAtWork cab)
+    {
+        await SayYesAsync(fleet, cab, (await ScreenAsync("Offer")).OfferId!.Value);
+        return (await ScreenAsync("On the way")).RideId!.Value;
+
+        async Task<TerminalScreen> ScreenAsync(string status)
         {
-            var offer = Guid.Parse((await terminal.UntilAsync("Offer", TimeSpan.FromSeconds(60))).OfferId);
-            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow));
-            return Guid.Parse((await terminal.UntilAsync("On the way", TimeSpan.FromSeconds(60))).RideId);
+            TerminalScreen screen = null!;
+            await Assert.That(async () => (screen = (await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab.Id}/screen"))!).Status)
+                .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(60));
+            return screen;
         }
+    }
+
+    private static Task SayYesAsync(HttpClient fleet, CabAtWork cab, Guid offer) =>
+        SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/offers/{offer}/accept", new AcceptOffer(cab.Id, offer, DateTimeOffset.UtcNow));
 
-        // A terminal sends again until it has its 202: the cab can lag behind, and the copy that has the call can die with it
-        async Task SendAsync(HttpMethod method, string address, object command) => await Assert.That(async () =>
+    private async Task PickUpAsync(HttpClient fleet, CabAtWork cab, Guid ride)
+    {
+        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/rides/{ride}/pick-up", new PickUpCustomer(cab.Id, ride, DateTimeOffset.UtcNow));
+        await UntilAsync(ride, "On board");
+    }
+
+    private async Task DropOffAsync(HttpClient fleet, CabAtWork cab, Guid ride)
+    {
+        await SendAsync(fleet, HttpMethod.Post, $"/cabs/{cab.Id}/rides/{ride}/drop-off", new DropOffCustomer(cab.Id, ride, DateTimeOffset.UtcNow));
+        await UntilAsync(ride, "Dropped off");
+    }
+
+    /// <summary>A terminal sends again until it has its 202: the cab can lag behind, and the copy that has the call can die with it</summary>
+    private static async Task SendAsync(HttpClient fleet, HttpMethod method, string address, object command) => await Assert.That(async () =>
+    {
+        try
+        {
+            return (await fleet.SendAsync(new HttpRequestMessage(method, address) { Content = JsonContent.Create(command, command.GetType()) })).StatusCode;
+        }
+        catch (HttpRequestException)
         {
-            try
-            {
-                return (await fleet.SendAsync(new HttpRequestMessage(method, address) { Content = JsonContent.Create(command, command.GetType()) })).StatusCode;
-            }
-            catch (HttpRequestException)
-            {
-                return HttpStatusCode.ServiceUnavailable;
-            }
-        }).Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));
-
-        async Task UntilAsync(Guid ride, string status) => await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
+            return HttpStatusCode.ServiceUnavailable;
+        }
+    }).Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));
+
+    private async Task UntilAsync(Guid ride, string status)
+    {
+        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
+        await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
             .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(30));
     }
@@ -195,4 +269,7 @@ public class Company : IAsyncInitializer, IAsyncDisposable
     public DistributedApplication App => _app!;
 
+    // Aspire builds the company at each start, and two builds at the same time can clash over one file
+    private static readonly SemaphoreSlim OneStartAtATime = new(1);
+
     /// <summary>What the AppHost is started with</summary>
     protected virtual string[] Settings => [];
@@ -200,9 +277,35 @@ public class Company : IAsyncInitializer, IAsyncDisposable
     public async Task InitializeAsync()
     {
-        using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
-        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(Settings, patience.Token);
-        _app = await builder.BuildAsync(patience.Token);
-        await _app.StartAsync(patience.Token);
-        await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
+        await OneStartAtATime.WaitAsync();
+        try
+        {
+            using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
+            var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(Settings, patience.Token);
+            _app = await builder.BuildAsync(patience.Token);
+            await _app.StartAsync(patience.Token);
+            await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
+        }
+        finally
+        {
+            OneStartAtATime.Release();
+        }
+    }
+
+    /// <summary>The copies of a service that run, and all that each has said</summary>
+    public async Task<(ResourceEvent Copy, string Log)[]> CopiesOfAsync(string service, int count)
+    {
+        Dictionary<string, ResourceEvent> copies = [];
+        await foreach (var copy in App.ResourceNotifications.WatchAsync())
+        {
+            if (copy.Resource.Name == service) copies[copy.ResourceId] = copy;
+            if (copies.Count == count) break;
+        }
+        return await Task.WhenAll(copies.Values.Select(async copy =>
+        {
+            var log = new StringBuilder();
+            await foreach (var lines in App.Services.GetRequiredService<ResourceLoggerService>().GetAllAsync(copy.ResourceId))
+                foreach (var line in lines) log.AppendLine(line.Content);
+            return (copy, $"{log}");
+        }));
     }
 
@@ -214,9 +317,23 @@ public class Company : IAsyncInitializer, IAsyncDisposable
         await App.ResourceNotifications.WaitForResourceAsync("fleet", now => now.ResourceId == copy.ResourceId && now.Snapshot.State?.Text == KnownResourceStates.Finished)
             .WaitAsync(TimeSpan.FromSeconds(15));
+    }
 
-        static int? ProcessOf(ResourceEvent copy) =>
-            copy.Snapshot.Properties.FirstOrDefault(property => property.Name == "executable.pid")?.Value is { } id ? Convert.ToInt32(id) : null;
+    /// <summary>Lets the copy that hands out the cabs stand still, until what this gives back is disposed. A copy says at its start which of Wolverine's nodes it is</summary>
+    public async Task<HungCopy> StopTheLeaderAsync()
+    {
+        await using var fleet = new NpgsqlConnection(await App.GetConnectionStringAsync("fleet-db"));
+        await fleet.OpenAsync();
+        await using var asking = new NpgsqlCommand("select node_id from fleet.wolverine_node_assignments where id like 'wolverine://leader%'", fleet);
+        var node = await asking.ExecuteScalarAsync();
+
+        var copies = await CopiesOfAsync("fleet", 2);
+        var leader = copies.Single(copy => copy.Log.Contains($"Starting agents for Node {node}")).Copy;
+        var other = copies.Single(copy => copy.Copy != leader).Copy;
+        return new HungCopy(ProcessOf(leader)!.Value, new Uri(other.Snapshot.EnvironmentVariables.Single(setting => setting.Name == "Kestrel__Endpoints__Http__Url").Value!));
     }
 
+    private static int? ProcessOf(ResourceEvent copy) =>
+        copy.Snapshot.Properties.FirstOrDefault(property => property.Name == "executable.pid")?.Value is { } id ? Convert.ToInt32(id) : null;
+
     public async ValueTask DisposeAsync()
     {
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-29`. Git Bash on Erik's PC doesn't know that zone: `TZ=America/Chicago date` prints GMT there, without an error. PowerShell knows it as `Central Standard Time`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "What to expect" is replaced, and so is the row on `tests` |
| `docs/event-model/README.md` | After the point on a copy of Fleet that stands still, a new one comes in |
| `docs/open-items.md` | Under "A service on anything but one's own PC", the item on a copy of Fleet that hangs and the one after it are replaced. Under "Tools, versions and process" the row on the end-to-end tests goes, and two rows come in before the one on the interceptor |
| `docs/state.md` | The first line under "Box", good state 2 and the line below it are replaced, and the ledger gains a row at its end |

```diff
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two, and its cabs after about 5. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, lets the copy of Fleet that hands out the cabs hang there, and kills one while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+- **When it is the copy that hands out the cabs,** the leader, its cabs would wait until it goes on or ends. It holds a lock in PostgreSQL for as long as its process keeps the connection open, and nobody else can lead meanwhile. So each copy looks every second whether the leader has said something on that connection, as it does every second when it is well. After 5 seconds of silence it ends the connection, and the other copy leads and takes the cabs. `LeaderWatch` in Fleet does that, until Wolverine does it by itself. In the trials the cabs had moved after 4.5 to 5.4 seconds.
-- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). That doesn't help the cabs of a leader that hangs, as the next item says. The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. When no copy of Fleet runs, a call took 5 seconds to fail and still does, since Aspire's proxy takes the connection and says nothing. Only on Windows and without that proxy does it take longer than it did: 5 seconds, where it was 2 at `127.0.0.1` and 4 at `localhost`, since Windows is that slow to refuse a connection. 20 cabs make about 3 a second. Tried on 2026-12-29.
-- **The cabs of a copy that hangs move to the other after 5 seconds, unless it is the leader.** The leader keeps its lock in PostgreSQL for as long as its process is there, also while it stands still. The other copy counts it as dead, but only a leader hands out slots, so its cabs waited for all of the 20 seconds that it was stopped. Once such a process ends, the other copy takes over as after any kill. Tried on 2026-12-27, on WolverineFx 7.4.2.
+- **A copy of Fleet that hangs still gets its share of the calls.** One that dies gets none. In a trial with the AppHost one of the two copies was stopped for 25 seconds. About half of the office's calls timed out, and they still do. Dispatch's calls leave it since box 7's pass 1: one without an answer after a second goes out again over a new connection (`AsksAgain`). Its cabs go to the other copy since pass 2, also when it is the leader (`LeaderWatch`). The limit on what goes out again, 20 at once and then 2 a second, was tried with 10 calls a second and one Dispatch. With more calls the first second of a hang uses it up: at 30 a second one of 90 calls had no answer, and at 100 a second 71 of 300. Such a call ends after 5 seconds and is made again, as before. When no copy of Fleet runs, a call took 5 seconds to fail and still does, since Aspire's proxy takes the connection and says nothing. Only on Windows and without that proxy does it take longer than it did: 5 seconds, where it was 2 at `127.0.0.1` and 4 at `localhost`, since Windows is that slow to refuse a connection. 20 cabs make about 3 a second. Tried on 2026-12-29.
+- **After PostgreSQL was away, the copy that hands out the cabs is replaced, though it doesn't hang.** Its connections are broken by then, so for more than 5 seconds it says nothing on the one that holds its lock, and `LeaderWatch` ends that. The next leader can be either copy. PostgreSQL was paused twice for 10 seconds in a run with 101 rides. All of them ended, no offer came twice, and there was no dead letter. So it was in two more such runs, with 175 rides, each with a rule that was to spare such a leader. Neither rule did, so the code has none. Tried on 2026-12-29.
-| The end-to-end tests start the AppHost twice at the same time, once for the simulator's test and once for all others, and each time Aspire builds the company first. The two builds can clash over a file of the console, `rbcswa.dswa.cache.json`, which is then "being used by another process". The tests of one of the two fail before they start. It was seen once in eight runs of the suite on 2026-12-29, in a clone that had just been built for the first time, with a second suite beside it | The next handoff that adds a test which starts the AppHost, or the second time it is seen |
+| `LeaderWatch.cs` in Fleet, which is there only since a leader that hangs keeps its lock. It knows the lock's connection by the name that Wolverine gives it, `wolverine-advisory-lock:`. With another name `The_cabs_go_on_within_15_seconds_when_the_leader_hangs` fails. Two of its rules have no test that fails when they break. It leaves the locks of other databases alone, as Dispatch's and the console's, whose holders are well and silent for about 10 seconds at a time. And it looks every second | A pin on a WolverineFx that ends the lock of a silent leader by itself: take it out |
+| WolverineFx 7.5, which is not out yet, gives each slot a lock of its own in PostgreSQL, by default. A copy that hangs keeps those, so none of its cabs would move, whether it is the leader or not. Its docs call that a deliberate trade, since no two copies then ever read one slot. Tried on 2026-12-29 with the same setting on 7.4.3: 21 of 33 offers made while a copy stood still never got to a cab, and the test of the row above fails | The move of the pin to 7.5 or later: Erik rules whether to turn it off, with `opts.Durability.FenceExclusiveDatabaseQueueListeners = false` in Fleet |
-Box 7: two sessions at most, one spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
+Box 7: two sessions at most, both spent. **Its goal: the company goes on when a copy of Fleet hangs.** Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The trial of "Who says yes" in `AGENTS.md` runs in this box.
-2. The leader: the cabs of a copy that hangs take messages again within 15 seconds, also when it is the one that hands out the cabs. How is ruled when this session starts, by a mend in Wolverine or by a workaround in Fleet.
+2. The leader: the cabs of a copy that hangs take messages again within 15 seconds, also when it is the one that hands out the cabs. A small service in Fleet ends the lock of a leader that is silent, until Wolverine does. Met on DATE.
-There is no spare session, and the work can stop after the first. The run of 10 minutes comes at the box's close, with an expert review and a retrospective.
+Both sessions are spent, and there is no spare one. The run of 10 minutes comes at the box's close, with an expert review and a retrospective.
+| 7 | 2 | DATE | The leader: the cabs of a copy of Fleet that hangs go to the other after about 5 seconds, also when it is the one that hands out the cabs, and a test shows it: good state 2 |
```

**Then run the skill.** Once checks 1 to 5 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 6.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 10 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-7-pass-2-report.md
docs/open-items.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/HungCopy.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/SilentLeader.cs
```

2. `sha256sum` over the 5 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
977109b20831a266a6eb1762a84a187bf7ab4dfdad492364e67fa6c1d879e006  src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs
79bf532ed61391ffe0c0636f7c197f1dc640c75a0df951b888a942bf02121002  tests/CritterCabs.Fleet.Specs/SilentLeader.cs
2dab807a2f589d9ae32d9bdf1a99a7c669d14bb76935d04ba5814f58dc317b31  tests/CritterCabs.EndToEnd.Specs/HungCopy.cs
9a243bc73fe4b0f38bc7f59b41e285103b460f0d98c37d1bdb1af3257d090254  src/CritterCabs.Fleet/Program.cs
f78a6410e628a7c4b99e9ce0908131f4d8f08b3ea5d828f3f53016f3be86ec15  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 422`, `failed: 0`, `succeeded: 422` and `skipped: 0`. The 422 are the 255 specs, and 167 tests, of which 2 are new. Send its output to a file outside the repo. The report gives the summary.
6. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-7-pass-2.md --base BASE --against HEAD` exits 0. A line for each of the 5 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
7. `git status --porcelain` prints nothing.
8. The simulator runs on Erik's PC. Run `dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60`. Once `simulator` stands on the dashboard, start it from a second shell at the repo root with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo`, or press Start there. After about two minutes the last line of its log, on the dashboard or by the same tool with `logs simulator`, says `All is well: every ride has ended, and every driver is home`. The report gives the last lines, from the one with the number of rides on, and says which of the two started it. Then stop the AppHost with Ctrl+C, or with that tool's `stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing one small service and its tests, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is good state 2 on `docs/state.md`, and the last session of box 7.
- Decided before this pass: the box and its exit, and that a small service in Fleet does this, at the top of `docs/rulings/box-7.md`. Decided with this freeze: the entries under "Proposed in the handoff of the second session" there.
- **This pass works around a gap in a JasperFx product,** on Erik's yes of 2026-12-29. So its pull request doesn't merge on the look-over's verdict alone, but on Erik's yes that names it, as `AGENTS.md` says.
- **What each copy of Fleet does, every second:**

| The connection that holds the leader's lock | What happens |
|---|---|
| Has said something in the last 5 seconds, as it does every second when the leader is well | Nothing |
| Waits for an answer from PostgreSQL | Nothing |
| Has been silent for more than 5 seconds | PostgreSQL ends it, and with it the lock. The other copy leads, and takes the cabs of the silent one |
| Belongs to Dispatch or to the console, which have such a lock too | Nothing. Each has a database of its own |

- **What is worth Erik's look.**
  - **It rests on a name.** The service knows the connection by the name that Wolverine gives it. When a later Wolverine names it otherwise, nothing says so in Fleet, but the box's test fails.
  - **It also replaces a leader that has trouble and doesn't hang,** as after PostgreSQL was away for 10 seconds. The open item has the numbers. Every ride ended in those runs. Two rules that were to spare such a leader were tried, and it was replaced all the same, so the code has none.
  - **5 seconds is Fleet's own setting** for when a copy counts as dead, `StaleNodeTimeout`. The service reads it there, so the two can't drift apart.
  - **Wolverine 7.5 will change this again.** It isn't out yet. By default it gives each slot a lock of its own, which a copy that hangs keeps too. Then no cab of a copy that hangs would move, unless one setting turns that off. A new row in the open items says so, and the box's test fails with that lock on.
- **Not chosen:**
  - **The mend in Wolverine itself,** or stopping after the first session. Erik ruled on both.
  - **Two settings on Fleet's connections,** with which PostgreSQL ends each one that is silent for 5 seconds. The cabs moved as fast. But Wolverine's own connection that listens for messages is silent by nature, and was cut off 15 times in one run of about 3 minutes.
- **What a leader that stands still for 25 seconds costs,** in the whole company on Linux, with the simulator:

| The way | The cabs had moved after | Offers made meanwhile | Of these never at a cab |
|---|---|---|---|
| As it is today, two freezes | not at all | 34 | 24 |
| A first form of this service, two freezes | 4.6 and 5.2 seconds | 37 | 0 |
| This service as given here, the simulator for 10 minutes, six freezes | 4.5 to 5.3 seconds | 138 | 18 |
| The same, in a run of 4 minutes, three freezes | 4.8 to 5.2 seconds | 65 | 15 |
| This service on Erik's PC, on Windows, one freeze by hand | 5.4 seconds | not counted | not counted |

  - **In the 10 minutes no question and no offer of Dispatch went without an answer,** no offer came twice, there was no dead letter, and all 500 rides ended. The simulator said that all was well.
  - **An offer that never got to a cab does no harm with this service.** Until the cabs have moved, one that is free can be offered several rides at once. It takes the first and turns the others down. Each of the 15 in the shorter run was turned down within 5.3 seconds of the freeze, and its ride went on to the next cab at once. As it is today, such an offer waits until its time is over.

- **What it doesn't do:** the office's calls and the terminals' still go to both copies, and those that get to the one that hangs wait there, as the open item says. The box's test sends what a driver does straight to the other copy for that reason.
- **The box's test** is `The_cabs_go_on_within_15_seconds_when_the_leader_hangs`. Twelve cabs have a ride when the leader stands still. Each driver's pick-up has to get to Dispatch within 15 seconds, then each drop-off, and then twelve more rides have to get their cab, all while the leader still stands still. After it goes on, those rides end too, and Dispatch's log may not name one question or offer that got no answer. It takes 8 to 12 seconds. It is not the simulator's run of the box's exit. That comes at the box's close.
- **When the copy that stood still goes on, it isn't silent about it.** Its log says that the others counted it as dead, that it lost its lock and that it steps down. A driver's call that waited there can fail with an `OperationCanceledException`, and for a slot or two it says that it restores its claim. For up to about 5 seconds the table of nodes then names an owner for only some of the slots. No cab was silent for that: 43 offers made in the first 8 seconds got to their cabs at once. After that both copies have cabs again. In the runs above every ride ended, and in those on Linux, where it was counted, no offer came twice.
- **Faults that were planted,** one at a time, and what the two new tests said: the service not started, another name for the connection, 20 seconds of silence and not 5, and Wolverine 7.5's lock for each slot each made the box's test fail. `SilentLeader` failed with each of six: a service that never ends anything, that ends a connection with any name, one that waits for an answer, one that is well, one without a lock, and one that has been silent for only a second. When Dispatch's calls stay with a copy that hangs, as before pass 1, the box's test failed once in two runs, since Dispatch can be connected to the copy that is well. The tests of pass 1 hold that.
- **What no test holds:** that the service goes on after PostgreSQL was away, which was only run, as above. That it leaves the locks of other databases alone, Dispatch's and the console's. And that it looks every second.
- **Two builds at a time.** The end-to-end tests start two AppHosts, and Aspire builds the company for each. The two builds could clash over one file, as an open item says. Now one starts only when the other is well, so the item goes. It makes the suite some seconds longer.
- **No new finding** in a JasperFx product beside those above. The known one, that a leader which hangs keeps its lock, has a draft that waits for Erik, and nothing here opens it.
- **The canvas and the board files** are not touched.
- Not in this pass: the run of 10 minutes and the box's close, the issue on the lock, any change to a contract, a spec, Dispatch or the simulator, and any move of a pin. No CI change.
- Checked before the freeze, in a cloud container on 2026-12-29 and 2026-12-30 UTC, with SDK 11.0.101, WolverineFx 7.4.3, Marten 10.7.0, Aspire 17.0.2 and PostgreSQL 19.0, on Linux with 4 cores:
  - **On Linux:** the whole suite 20 times on these files, always in two copies of the repo side by side: `total: 422, failed: 0, succeeded: 422, skipped: 0` each time, in less than 4 minutes. This handoff was carried out as written in a clean clone. Checks 1 to 3, 6 and 7 came out as above there. The build gave no warning but NuGet's NU1900, since the container could not fetch its list of known faults. The code is byte for byte that of the other runs, and one of the 20 is from that clone.
  - **On Erik's PC,** in a rehearsal of this handoff on 2026-12-29, carried out from its own text: checks 1 to 8 came out as above. The whole suite twice, 422 of 422 both times, in 2 minutes 26 seconds at most. Each of the two new tests five times by itself, green each time. The leader was frozen once by hand for 25 seconds while the simulator ran: its cabs had moved after 5.4 seconds, it went on afterwards as the other copy's follower, and all 61 rides ended. A review of the placed code found no fault in it. After that only sentences changed here, and one number in the edits.
  - Not tried: more than two copies of Fleet, and a leader that hangs while PostgreSQL is away.
- **Pins stay** as they are. Marten 10.7.0 and Aspire 17.0.2 are the newest stable ones on NuGet on 2026-12-30 at 01:35 UTC. WolverineFx 7.4.4 came out on 2026-12-29. Its one change to the code is in a check for messages that came before, which neither Fleet nor Dispatch turns on, and the leader's lock is as it was. So the pin can wait.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-30 02:03 | `handoff-lint` | This handoff, as a draft, and the 5 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No slice, no spec, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to `AGENTS.md`, the board files, the canvas, the glossary, the charter, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's nodes and leader, its durability settings, or testing with Aspire, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs`

````csharp
using Npgsql;
using Wolverine;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// Frees the cabs of a copy of Fleet that hangs, when it is the leader. Only the leader hands out the cabs, and it is the leader for
/// as long as it holds a lock in PostgreSQL. A process that stands still keeps its connection open, and with it the lock, so nobody
/// else could hand out its cabs. A leader that is well speaks on that connection every second. So each copy looks every second, and
/// ends the connection once it has been silent for as long as makes a copy count as dead. The other copy then becomes the leader.
/// <para>
/// This goes once Wolverine does it by itself. It knows the connection only by the name that Wolverine gives it.
/// </para>
/// </summary>
public class LeaderWatch(IConfiguration configuration, WolverineOptions wolverine, ILogger<LeaderWatch> log) : BackgroundService
{
    // Dispatch and the console have such locks too, each in its own database
    private const string EndASilentLeader = """
        select count(pg_terminate_backend(pid)) from pg_stat_activity
        where datname = current_database() and application_name like 'wolverine-advisory-lock:%'
          and state = 'idle' and state_change < clock_timestamp() - @silence
          and pid in (select pid from pg_locks where locktype = 'advisory' and granted)
        """;

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NpgsqlConnection(configuration.GetConnectionString("Fleet"));
                await connection.OpenAsync(stop);
                await using var command = new NpgsqlCommand(EndASilentLeader, connection);
                command.Parameters.AddWithValue("silence", wolverine.Durability.StaleNodeTimeout);
                if (await command.ExecuteScalarAsync(stop) is > 0L) log.LogWarning("The copy of Fleet that hands out the cabs was silent for too long, and has lost its lock");
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogWarning("Fleet can't see whether the copy that hands out the cabs is well, and tries again in a second: {Reason}", e.Message);
            }
            await Task.Delay(TimeSpan.FromSeconds(1), stop);
        }
    }
}
````

## Appendix B — `tests/CritterCabs.Fleet.Specs/SilentLeader.cs`

````csharp
using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Which connections LeaderWatch ends. That a leader which hangs then loses its cabs is held by the tests of the whole company,
/// where Wolverine names the connection.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class SilentLeader(FleetHost fleet)
{
    private const string Name = "wolverine-advisory-lock:a-spec";
    private readonly string _database = fleet.Host.Services.GetRequiredService<IConfiguration>().GetConnectionString("Fleet")!;

    [Test]
    public async Task Only_a_leader_that_is_silent_for_5_seconds_loses_its_lock()
    {
        await using var silent = await ConnectAsync(Name, holdsALock: true);
        await using var well = await ConnectAsync(Name, holdsALock: true);
        await using var another = await ConnectAsync("something-else", holdsALock: true);
        await using var withNoLock = await ConnectAsync(Name, holdsALock: false);
        await using var busy = await ConnectAsync(Name, holdsALock: true);
        var answer = RunAsync(busy, "select pg_sleep(10)");
        var clock = Stopwatch.StartNew();

        // One that is well speaks every second
        while (clock.Elapsed < TimeSpan.FromSeconds(15) && await IsOpenAsync(silent))
        {
            await RunAsync(well, "select 1");
            await Task.Delay(TimeSpan.FromSeconds(0.5));
        }

        await Assert.That(clock.Elapsed).IsBetween(TimeSpan.FromSeconds(4.5), TimeSpan.FromSeconds(14));
        await Assert.That(await IsOpenAsync(silent)).IsFalse();
        await Assert.That(await IsOpenAsync(well)).IsTrue();

        // The others have been silent for as long, and one of them still waits for an answer. A second look ends none of them
        await answer;
        await Assert.That(await IsOpenAsync(another)).IsTrue();
        await Assert.That(await IsOpenAsync(withNoLock)).IsTrue();
    }

    private async Task<NpgsqlConnection> ConnectAsync(string name, bool holdsALock)
    {
        var connection = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(_database) { ApplicationName = name, Pooling = false }.ToString());
        await connection.OpenAsync();
        if (holdsALock) await RunAsync(connection, $"select pg_advisory_lock({Random.Shared.NextInt64()})");
        return connection;
    }

    /// <summary>Asked over a connection of its own, or the question would break the silence</summary>
    private async Task<bool> IsOpenAsync(NpgsqlConnection connection)
    {
        await using var asking = new NpgsqlConnection(_database);
        await asking.OpenAsync();
        return await RunAsync(asking, $"select count(*) from pg_stat_activity where pid = {connection.ProcessID}") is 1L;
    }

    private static async Task<object?> RunAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }
}
````

## Appendix C — `tests/CritterCabs.EndToEnd.Specs/HungCopy.cs`

````csharp
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A copy of Fleet that stands still, as at a breakpoint: its process is there and its connections stay open, but it says nothing.
/// It goes on when this is disposed.
/// </summary>
public sealed class HungCopy : IDisposable
{
    private readonly int _processId;

    public HungCopy(int processId, Uri other)
    {
        _processId = processId;
        TheOther = new HttpClient { BaseAddress = other };
        Send(still: true);
    }

    /// <summary>The copy that is well, without Aspire's proxy between</summary>
    public HttpClient TheOther { get; }

    public void Dispose()
    {
        TheOther.Dispose();
        Send(still: false);
    }

    private void Send(bool still)
    {
        int failed;
        if (OperatingSystem.IsWindows())
        {
            using var process = Process.GetProcessById(_processId);
            failed = still ? NtSuspendProcess(process.Handle) : NtResumeProcess(process.Handle);
        }
        else
        {
            var (stop, goOn) = OperatingSystem.IsMacOS() ? (17, 19) : (19, 18);
            failed = Kill(_processId, still ? stop : goOn);
        }
        if (failed != 0) throw new InvalidOperationException($"Process {_processId} did not {(still ? "stand still" : "go on")}: {failed}");
    }

    [DllImport("ntdll")]
    private static extern int NtSuspendProcess(IntPtr process);

    [DllImport("ntdll")]
    private static extern int NtResumeProcess(IntPtr process);

    [DllImport("libc", EntryPoint = "kill")]
    private static extern int Kill(int processId, int signal);
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-7-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 7 · pass 2 — report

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
