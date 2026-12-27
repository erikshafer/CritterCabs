# Box 4 · pass 3 — Two copies of Fleet

*Drafted 2026-12-27 in a cloud thread, after box 4's pass 2, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-4/pass-3-two-copies-of-fleet`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Let the AppHost start two copies of Fleet, so that a cab goes on with its ride when the copy that holds it dies. The one that is left has all cabs after about 5 seconds, where Wolverine's own timings take about a minute. A new test kills a copy while twelve cabs have a ride, and every ride goes on to its end.

It is box 4's third and last session. No spec changes. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-4-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place one file,** and commit it. Appendix A holds it between a line of four backticks with a language tag and the next line of four backticks. Place it with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. The file is new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-4-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/TryAgainAfterAClash.cs` | New: a cab's message that clashes is tried again until it works |

**Then patch four files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-4-pass-3.md | git apply
```

| File | Change |
|---|---|
| `src/CritterCabs.AppHost/Program.cs` | Two copies of Fleet |
| `src/CritterCabs.Fleet/Program.cs` | Word from PostgreSQL when a message waits, the two timings, and the rule for a clash |
| `WholeCompany.cs` | New test: one of the two copies dies while twelve cabs have a ride |
| `WithoutDispatch.cs` | One more case of a test that is there: a yes waits also when another copy was first, five times in a row |

```patch
diff --git a/src/CritterCabs.AppHost/Program.cs b/src/CritterCabs.AppHost/Program.cs
index 467230f..b0fd2f3 100644
--- a/src/CritterCabs.AppHost/Program.cs
+++ b/src/CritterCabs.AppHost/Program.cs
@@ -9,6 +9,9 @@ var postgres = builder.AddPostgres("postgres").WithImageTag("19.0");
 var console = Service("critterwatch", "Console", "CritterWatch").AsCritterWatch();
 
-// Each calls the other. The addresses are known before either runs, so neither waits for the other
-var fleet = Service("fleet", "Fleet", "Fleet").WithGrpcPort();
+// Two copies of Fleet share the cabs, and when one dies the other goes on with all of them. Aspire gives them one address, and
+// hands each new connection to a copy that runs. A dead one stays dead until someone starts it on the dashboard
+var fleet = Service("fleet", "Fleet", "Fleet").WithGrpcPort().WithReplicas(2);
+
+// Each service calls the other. The addresses are known before either runs, so neither waits for the other
 var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithGrpcPort();
 fleet.WithEnvironment("Services__Dispatch", dispatch.GetEndpoint("grpc"));
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index ee6d51d..aa1187d 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -14,4 +14,5 @@ using Wolverine.Http;
 using Wolverine.Marten;
 using Wolverine.Postgresql;
+using Wolverine.Postgresql.Transport;
 
 var builder = WebApplication.CreateBuilder(args);
@@ -58,4 +59,15 @@ builder.Host.UseWolverine(opts =>
     opts.UseActors(actors => actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("cabs", 4)));
 
+    // Each copy of Fleet has some of the slots. A message for a cab in the other copy waits in a queue, where that copy looks every
+    // 5 seconds. With this, PostgreSQL tells it at once
+    opts.Transports.GetOrCreate<PostgresqlTransport>().EnableQueueNotifications = true;
+
+    // Each copy says every second that it is alive. One that has said nothing for 5 seconds counts as dead, and the other takes its
+    // cabs. By default that takes a minute, and an offer holds for half of one. A copy that only stood still can come back and
+    // save nothing wrong, since the cab's stream has moved on
+    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
+    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(5);
+    opts.Policies.Add<TryAgainAfterAClash>();
+
     // An endpoint saves the message it sends to a cab before it answers
     opts.Policies.AutoApplyTransactions();
diff --git a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
index b8a0985..dee89ad 100644
--- a/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
+++ b/tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
@@ -1,2 +1,3 @@
+using System.Diagnostics;
 using System.Net;
 using System.Net.Http.Json;
@@ -45,5 +46,5 @@ public class WholeCompany(Company company)
     /// A shift and a ride, from the start of the one to its end. The office puts a cab on shift, Dispatch finds it for a ride, and
     /// its driver says yes, picks the customer up, drops them off and goes home. So each of the two has the other's right address.
-    /// The last of the tests here, since the others count on a company with no cab
+    /// The last of the tests here but one, since the others count on a company with no cab
     /// </summary>
     [Test]
@@ -97,4 +98,72 @@ public class WholeCompany(Company company)
     }
 
+    /// <summary>
+    /// One of the two copies of Fleet dies while twelve cabs have a ride, and each ride goes on to its end. With twelve, both copies
+    /// hold some of the cabs, whichever dies. The last of the tests here, since a dead copy stays dead
+    /// </summary>
+    [Test]
+    [DependsOn(nameof(A_shift_and_a_ride_run_from_end_to_end))]
+    [DependsOn(nameof(CritterWatch_and_both_services_hear_each_other))]
+    public async Task A_ride_goes_on_when_the_copy_of_Fleet_that_holds_its_cab_dies()
+    {
+        using var fleet = company.App.CreateHttpClient("fleet", "http");
+        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
+        var cabs = await Task.WhenAll(Enumerable.Range(21, 12).Select(OnShiftAsync));
+        await Task.WhenAll(cabs.Select(_ => dispatch.PostAsJsonAsync("/rides", new RequestRide(Guid.CreateVersion7(), "Harbour", "1 Quay Street"))));
+        var rides = await Task.WhenAll(cabs.Select(WithARideAsync));
+
+        await company.KillACopyOfFleetAsync();
+
+        await Task.WhenAll(cabs.Zip(rides, async (cab, ride) =>
+        {
+            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/rides/{ride}/pick-up", new PickUpCustomer(cab, ride, DateTimeOffset.UtcNow));
+            await UntilAsync(ride, "On board");
+            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/rides/{ride}/drop-off", new DropOffCustomer(cab, ride, DateTimeOffset.UtcNow));
+            await UntilAsync(ride, "Dropped off");
+        }));
+
+        async Task<Guid> OnShiftAsync(int number)
+        {
+            var (now, terminal) = (DateTimeOffset.UtcNow, Guid.CreateVersion7());
+            var cab = await IdOf(fleet.PostAsJsonAsync("/cabs", new CommissionCab(number, now)));
+            var driver = await IdOf(fleet.PostAsJsonAsync("/drivers", new OnboardDriver(number, now)));
+            await SendAsync(HttpMethod.Put, $"/cabs/{cab}/terminal", new InstallTerminal(cab, terminal, now));
+            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/shifts", new StartShift(cab, Guid.CreateVersion7(), driver, terminal, "Harbour", now));
+            return cab;
+        }
+
+        // Its driver says yes to the offer, and Dispatch confirms the ride
+        async Task<Guid> WithARideAsync(Guid cab)
+        {
+            var offer = (await ScreenAsync(cab, "Offer")).OfferId!.Value;
+            await SendAsync(HttpMethod.Post, $"/cabs/{cab}/offers/{offer}/accept", new AcceptOffer(cab, offer, DateTimeOffset.UtcNow));
+            return (await ScreenAsync(cab, "On the way")).RideId!.Value;
+        }
+
+        async Task<TerminalScreen> ScreenAsync(Guid cab, string status)
+        {
+            TerminalScreen? screen = null;
+            await Assert.That(async () => (screen = await fleet.GetFromJsonAsync<TerminalScreen>($"/cabs/{cab}/screen"))!.Status)
+                .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(60));
+            return screen!;
+        }
+
+        // A terminal sends again until it has its 202: the cab can lag behind, and the copy that has the call can die with it
+        async Task SendAsync(HttpMethod method, string address, object command) => await Assert.That(async () =>
+        {
+            try
+            {
+                return (await fleet.SendAsync(new HttpRequestMessage(method, address) { Content = JsonContent.Create(command, command.GetType()) })).StatusCode;
+            }
+            catch (HttpRequestException)
+            {
+                return HttpStatusCode.ServiceUnavailable;
+            }
+        }).Eventually(status => status.IsEqualTo(HttpStatusCode.Accepted), TimeSpan.FromSeconds(30));
+
+        async Task UntilAsync(Guid ride, string status) => await Assert.That(async () => (await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status)
+            .Eventually(now => now.IsEqualTo(status), TimeSpan.FromSeconds(30));
+    }
+
     private static async Task<Guid> IdOf(Task<HttpResponseMessage> created) => await (await created).Content.ReadFromJsonAsync<Guid>();
 
@@ -133,4 +202,14 @@ public class Company : IAsyncInitializer, IAsyncDisposable
     }
 
+    /// <summary>Ends one copy's process at once, as a crash does. It has no time to hand its cabs over</summary>
+    public async Task KillACopyOfFleetAsync()
+    {
+        var copy = await App.ResourceNotifications.WaitForResourceAsync("fleet", copy => ProcessOf(copy) is not null);
+        Process.GetProcessById(ProcessOf(copy)!.Value).Kill();
+
+        static int? ProcessOf(ResourceEvent copy) =>
+            copy.Snapshot.Properties.FirstOrDefault(property => property.Name == "executable.pid")?.Value is { } id ? Convert.ToInt32(id) : null;
+    }
+
     public async ValueTask DisposeAsync()
     {
diff --git a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
index 44030a8..5a12b77 100644
--- a/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
+++ b/tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
@@ -2,4 +2,5 @@ using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
 using Grpc.Core;
+using JasperFx;
 using JasperFx.Core;
 using Marten;
@@ -74,12 +75,19 @@ public class WithoutDispatch(FleetHost fleet) : FleetSpec(fleet)
     }
 
-    // A message is stopped after a minute, also one that the PC slept through
+    // A message is stopped after a minute, also one that the PC slept through. And another copy of Fleet can hold the same cab for
+    // a moment, and save first
     [Test]
     [Arguments("PostgreSQL is away")]
     [Arguments("It took a minute")]
+    [Arguments("Another copy was first")]
     public async Task A_yes_waits_for_as_long_as_it_can_t_be_saved(string why)
     {
         await GivenAnOfferAsync();
-        (NextSave.Fails, NextSave.More) = (why == "It took a minute" ? new OperationCanceledException() : Away, 5);
+        (NextSave.Fails, NextSave.More) = (why switch
+        {
+            "It took a minute" => new OperationCanceledException(),
+            "Another copy was first" => new ConcurrencyException(typeof(Cab), Cab12),
+            _ => Away
+        }, 5);
 
         await PublishAsync(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-27`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | Four lines are replaced: "Where it stands", "What to expect", what the command under "Run the company" starts, and the row for `tests` under "Where things are". The point on how soon it is ready is replaced by two |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", "The wait between two copies of Fleet" and the first two of the four points under it are replaced. A new point comes in right before "A dead terminal". "After a start of Fleet" is replaced |
| `docs/state.md` | The first line under "Box" and good state 3 are replaced, and the ledger gains a row at its end |

```diff
-- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox runs two copies of Fleet. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** three timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md) and [the third](docs/retros/box-3.md) says what each cost. The fourth is the last of the first version. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 187 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. That is an address to read so far, as all the rest here, and not a page. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-It starts PostgreSQL, Fleet, Dispatch and [CritterWatch](https://critterwatch.jasperfx.net), and prints the address of Aspire's dashboard. The dashboard shows each of them with its address, its logs and, once a request comes in, the trace of all that the request caused. CritterWatch's address is there too. CritterWatch shows both services, their messages and the cabs, and the Event Model as the code has it. Ctrl+C stops it all.
+It starts PostgreSQL, two copies of Fleet, Dispatch and [CritterWatch](https://critterwatch.jasperfx.net), and prints the address of Aspire's dashboard. The dashboard shows each of them with its address, its logs and, once a request comes in, the trace of all that the request caused. CritterWatch's address is there too. CritterWatch shows both services, their messages and the cabs, and the Event Model as the code has it. Ctrl+C stops it all.
-- **It is ready in about 10 seconds,** after a first build that downloads several hundred MB for Aspire. A cab can start a shift about 13 seconds after that.
+- **It is ready in about 10 seconds,** after a first build that downloads several hundred MB for Aspire. A cab can start a shift 5 to 9 seconds after that.
+- **To see a cab go on without its copy,** end one of the two processes called `CritterCabs.Fleet`. The dashboard shows it as finished, and the other copy has all cabs after about 5 seconds. Start, on the dashboard, brings it back.
-| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, and starts the whole company from the AppHost. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
+| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, and kills a copy of Fleet there. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
-- **The wait between two copies of Fleet.** A cab's message can wait up to 5 seconds, and up to 54 were measured after a copy was killed (see "A position right after its start" above). For a ride that means:
-  - An offer can lose up to 5 of its 30 seconds before the driver sees it. After a kill it can come too late, and the cab ignores it.
-  - A yes can take that long too. The 6 seconds that Dispatch waits longer cover the first 5, but not a killed copy, so a yes can still lose the ride although it was sent in time.
+- **Two copies of Fleet, as built.** The AppHost starts two, with one address. Each holds some of the slots, and so some of the cabs, and a call can come in at either. A message for a cab in the other copy waits in a queue, and PostgreSQL tells that copy at once. In a trial with 12 cabs, each sending a position every 0.4 seconds, such a message waited 0.01 seconds, as the median, and 0.42 at most.
+- **When a copy of Fleet dies,** the other counts it as dead after 5 seconds and takes its cabs. In the trials the longest silence of a cab was 5.1 to 6.2 seconds, and nothing that was answered 202 was lost. After a clean stop it is less. The times come from two settings in Fleet's `Program.cs`. On Wolverine's own it was about a minute. Where this page gives a wait of 5 seconds with two copies, or of about a minute after a kill, it was measured on those. For a ride a dead copy means:
+  - An offer can lose about 5 of its 30 seconds before the driver sees it.
+  - A yes can take that long too, and the 6 seconds that Dispatch waits longer cover it. They don't cover one that the dead copy was just sending to Dispatch. In a trial that took 9.6 seconds. Such a yes loses the ride only if the driver gave it in the last seconds of the offer.
+- **When a copy of Fleet stands still for more than 5 seconds,** as at a breakpoint, it counts as dead too. It can come back and handle a message for a cab that the other copy has by now. Marten lets only one of the two save, since each names the version of the cab that it read. `TryAgainAfterAClash` hands the other its message again, with the cab as it is by then. Without it the second clash in a row put the message with the dead letters. `docs/open-items.md` says what a copy that hangs means for the calls.
-- **After a start of Fleet** it takes about 13 seconds until a cab takes its first message, though Fleet answers calls after 4. Wolverine first hands out the cabs' slots. CritterWatch does not change that. `docs/open-items.md` says what it means for a program that starts a shift.
+- **After a start of Fleet** it takes 5 to 9 seconds, from its first answer, until a cab takes its first message. Wolverine first hands out the cabs' slots. On its own timings that took about 13 seconds from the start with one copy, and 17 to 21 from the first answer with two. `docs/open-items.md` says what it means for a program that starts a shift.
-Box 4: three sessions, two spent, and v1's last box. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
+Box 4: three sessions, all spent, and v1's last box. What is left of it is its close. **Its goal: v1 is finished, and a cab goes on with its ride when the copy of Fleet that holds it dies.**
-3. Two copies of Fleet: one command starts them, and a test kills one while its cab has a ride.
+3. Two copies of Fleet: one command starts them, and a test kills one while its cab has a ride. Met on DATE.
+| 4 | 3 | DATE | Two copies of Fleet, started by the one command. When one is killed, the other goes on with its cabs and their rides after about 5 seconds, and a test shows it: good state 3 |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 9 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-4-pass-3-report.md
docs/state.md
src/CritterCabs.AppHost/Program.cs
src/CritterCabs.Fleet/Features/CabShift/TryAgainAfterAClash.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. `sha256sum` over the 5 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
5565519c7517ee2c946d649cf3653dc3120123c1e7b9081fd4d2786b408cf184  src/CritterCabs.Fleet/Features/CabShift/TryAgainAfterAClash.cs
b14f73038afa81d01b5eb965b1d8c9c38519e0db482c2ade2f836b9e34a1e953  src/CritterCabs.AppHost/Program.cs
7c98d50f5eb9b3e1887e5261c460e542f2dd2c0ac1b347bebd46f7a183fc9565  src/CritterCabs.Fleet/Program.cs
a082030c7d966daee11d53c8a646d1810fd1b58a8c58a6196bf46b16a24b06f5  tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
afd001ca6ffa6269ce076d2c8bc6b9e3375005e9e5570df39e3a238c2456445a  tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 371`, `failed: 0`, `succeeded: 371` and `skipped: 0`. The 371 are the 64 specs of chapter 1, the 187 of the ride's 18 slices, and 120 tests, of which two are new. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary.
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-4-pass-3.md --base BASE --against HEAD` exits 0. A line for each of the 5 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the second copy of Fleet, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 4's good state 3. Actors are what this project looks at, and an actor that outlives its process is the reason to use one.
- Decided with this freeze: the entries under "Two copies of Fleet" in `docs/rulings/box-4.md`.
- **How it works:**

| Step | What happens |
|---|---|
| 1 | The AppHost starts Fleet twice, with one address. Aspire hands each new connection to a copy that runs |
| 2 | Wolverine splits the cabs' four slots between the two. A message for a cab in the other copy goes through a queue in PostgreSQL |
| 3 | A copy dies. It said each second that it was alive, and after 5 seconds without a word the other takes its slots |
| 4 | The other copy loads each cab from its events, and handles what waits for it in the queue |

- **What is worth Erik's look.**
  - **The timings are short: 1 second and 5.** Spike 5 found short ones sound for a cab whose handlers call nobody, and ours don't: the calls are made by ordinary handlers. The price is one small write a second for each copy, and that a copy which stands still for more than 5 seconds loses its cabs until it is back. So does Fleet at a breakpoint in the debugger. In the trials that lost nothing.
  - **A copy that hangs is not covered.** It still gets its share of the calls, and if it is the leader its cabs wait for it. The goal asks for a copy that dies. Both are in `docs/open-items.md`, under the first run on anything but one's own PC.
  - **Two messages for one cab can overtake each other** when they come in at different copies, or when a slot moves (spike 5, and [issue 7020](https://github.com/JasperFx/wolverine/issues/7020)). The slices were built for that from the start: an endpoint refuses a message until the cab has recorded the one before it, and a cab ignores an older position. So nothing changes here, and in the trials it did no harm.
  - **Dispatch stays one copy.** The goal says Fleet.
  - **The test kills by process id,** which it reads from Aspire. It was run on Linux only.
- **Not chosen:**
  - **Wolverine's own timings.** They need no setting. But a ride's offer holds for 30 seconds, and a cab was silent for 58.
  - **3 seconds in place of 5.** The cabs were back after 3.7. But a call may take up to 5 seconds here, and a short stop would more often look like a death.
  - **A look into the queues every quarter of a second,** in place of word from PostgreSQL. It does as well, at four questions a second for each queue. The word costs one connection for each copy.
  - **Wolverine's fence on its queues** (`FenceExclusiveDatabaseQueueListeners`). It keeps two copies from ever holding a cab at once. But a copy that hangs would then keep its cabs until it ends. The version of the cab's stream does the job already.
  - **Two resources with a name each,** in place of two replicas. Dispatch has one address for Fleet, and would need something in between.
- **Tried with the AppHost:** 8 cabs with a ride each on Wolverine's own timings, and 12 on the new ones. A copy was killed, and every driver then reported the pick-up:

| | The dead copy's cabs, from the kill to "On board" | The other cabs |
|---|---|---|
| Wolverine's own timings | 64.0 to 64.2 seconds | 0.5 to 0.9 seconds |
| The new ones, twice | 5.4 to 5.6 seconds | 0.4 to 0.8 seconds |

- **Tried with 12 cabs that send a position every 0.4 seconds,** on two copies started by hand:

| What was done | The longest silence of a cab |
|---|---|
| Nothing | Under a second. A message waited 0.42 seconds at most |
| A copy killed | 5.1 to 6.2 seconds |
| A copy killed, on Wolverine's own timings | 57.5 to 57.7 seconds |
| A copy stopped for 7 seconds, and then let go on | 5.4 seconds |
| The leader stopped for 20 seconds, and then let go on | 20 seconds |
| Both copies stopped for 10 seconds, PostgreSQL stopped for 12, or killed for 8 | About as long as the stop |

- **Tried with whole rides,** as in box 4's pass 2, with 20 or 24 cabs and as many rides. Most customers cancelled at a random moment:

| What was done | From the cancel to the cab's release, median and most | From the cab's yes to Dispatch, at most |
|---|---|---|
| Two copies of each service | 0.03 and 0.39 seconds | 0.42 seconds |
| A copy of Fleet killed, and started again after 8 seconds | 0.22 and 4.99 seconds | 9.57 seconds |
| The same again | 0.03 and 4.44 seconds | 0.19 seconds |
| Each copy of Fleet stopped for 8 seconds, one after the other | 0.02 and 0.09 seconds | 0.19 seconds |
| PostgreSQL killed, and started again after 8 seconds | 0.03 and 0.21 seconds | 0.61 seconds |
| A copy of each service killed, and started again after 8 seconds | 0.02 and 3.03 seconds | 0.21 seconds |
| One copy of each | 0.01 and 0.24 seconds | 0.17 seconds |
| One copy of each, and Fleet killed | 0.02 and 0.22 seconds | 0.8 seconds |
| One copy of each, and both killed | 0.02 and 0.18 seconds | 29.17 seconds |

- **In all of these** nothing went to the dead letters, no position that was the newest was missing, every ride came to its end, and no cab was left with one. No cancel that was answered 204 was lost, and no ride had two cabs. One yes in the first trial with a killed copy was answered 202 and is not in its cab. In eight more trials with a killed copy that came up once, and the cause showed: the customer cancelled at the same instant, and the release got to the cab first. The cab then ignores the yes, as it should.
- **What the specs and tests don't catch.** Nine faults were put in one at a time, and six are caught: one copy in place of two, a dead copy that counts as alive for a minute, copies that don't share the cabs, no rule for a clash, that rule on another class, and one that gives up after three tries. Three are not. Without word from PostgreSQL, and with a copy that says only every 10 seconds that it is alive, the rides still go on within the test's 30 seconds. And a clash that is never tried again on the spot, only after 5 seconds, still ends well. So the two settings in `Program.cs` have to be looked after by hand: a copy must say that it is alive more often than the 5 seconds after which it counts as dead.
- **One new gap in a JasperFx product,** WolverineFx 7.4.2. The leader of a service's copies holds a lock in PostgreSQL. When its process stands still and doesn't end, it keeps the lock. The others eject it, since it has gone silent. But only a leader hands out slots, and while the lock is held no other node can become one. So its actors wait until the process goes on or ends. That is from the trial, and from reading `NodeAgentController.HeartBeat.cs`. To see it: start two nodes, send the leader's process `SIGSTOP`, and send a message to an actor in one of its slots. No issue is open for it, and none is drafted yet. `docs/open-items.md` has the rest of this pass's gaps, and [issue 7023](https://github.com/JasperFx/wolverine/issues/7023) is the one that `TryAgainAfterAClash.cs` is there for.
- Not in this pass: two copies of Dispatch, any spec, `Cab.cs` and `Ride.cs`, and any move of a pin. No CI change, no change to the board files or the canvas.
- Checked before the freeze, in a cloud container on 2026-12-27, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run 20 times on these files, in two copies of the repo side by side: `total: 371`, `failed: 0`, `succeeded: 371` and `skipped: 0` each time, in 107 seconds at most.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 12:38 | `handoff-lint` | This handoff, as a draft, and the five files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary, the open items, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors, its nodes and durability, its PostgreSQL queues or its error handling, or Aspire, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/TryAgainAfterAClash.cs`

````csharp
using JasperFx;
using JasperFx.CodeGeneration;
using Wolverine.Configuration;
using Wolverine.ErrorHandling;
using Wolverine.Persistence.Sagas;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// Two copies of Fleet can hold one cab for a moment, when one of them stood still and was taken for dead. Only one can save. The
/// other handles its message again, with the cab as it is then, until it works.
/// <para>
/// Wolverine gives an actor's message one more try, and the next clash puts it with the dead letters, a driver's yes too. That
/// rule comes before any in Program.cs, so this one has to be set on the cab's messages themselves. It can go to Program.cs once
/// JasperFx/wolverine issue 7023 is fixed.
/// </para>
/// </summary>
public class TryAgainAfterAClash : IHandlerPolicy
{
    public void Apply(IReadOnlyList<HandlerChain> chains, GenerationRules rules, IServiceContainer container)
    {
        foreach (var chain in chains.OfType<SagaChain>().Where(chain => chain.SagaType == typeof(Cab)))
            chain.OnException<ConcurrencyException>()
                .RetryWithCooldown(TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1))
                .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(5));
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-4-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 4 · pass 3 — report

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
