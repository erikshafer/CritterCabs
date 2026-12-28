# Box 6 · pass 2 — The drivers over gRPC

*Drafted 2026-12-28 in a cloud thread, after box 6's pass 1 and Erik's ruling on the box, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-6/pass-2-the-drivers-over-grpc`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Give each of a driver's seven commands a second way in, over gRPC: start and end a shift, a position, a yes, a no, a pick-up and a drop-off. HTTP stays as it is. The simulator's drivers then send everything over gRPC, on the connection that already brings them their screen.

It is no slice. The commands, the events, the cab and the specs stay as they are, and so does the Event Model. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-6-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.3"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Both are new.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-6-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/DriverCalls.cs` | New: what the seven calls have in common: the answer, and the command unless it is refused |
| B | `tests/CritterCabs.Fleet.Specs/EveryDriverCall.cs` | New: the tests: each call gets to the cab, each refusal comes back, and nothing is answered that is not saved |

**Then patch twelve files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-6-pass-2.md | git apply
```

| File | Change |
|---|---|
| `terminal.proto` | The seven calls, their messages, and the one answer they share |
| `StartShift.cs`, `EndShift.cs`, `EnterZone.cs`, `AcceptOffer.cs`, `DeclineOffer.cs`, `PickUpCustomer.cs`, `DropOffCustomer.cs` | Below each endpoint, the handler of the same command's call |
| `Terminal.cs` of the simulator | Sends a command until there is an answer, on the connection that the stream has |
| `Driver.cs` of the simulator | Its seven commands go to the terminal, and no longer over HTTP |
| `FleetHost.cs` | Lets a test send any of the seven calls |
| `EveryCall.cs` | Each of the seven refuses what can't be read |

```patch
diff --git a/src/CritterCabs.Contracts/Protos/terminal.proto b/src/CritterCabs.Contracts/Protos/terminal.proto
index d158cc0..6d77c20 100644
--- a/src/CritterCabs.Contracts/Protos/terminal.proto
+++ b/src/CritterCabs.Contracts/Protos/terminal.proto
@@ -16,4 +16,17 @@ service TerminalCalls {
   // tell. And since the first screen comes at once, one that has none after 2 seconds calls again, over a new connection
   rpc WatchScreen (ScreenWanted) returns (stream ScreenShown);
+
+  // What the driver does, and where the cab is. Each of these seven is answered once it is saved, and doesn't wait for the cab. So
+  // an answer without a refusal says only that the command is on its way, and the screen shows what came of it.
+  //
+  // Each changes nothing the second time. So a terminal sends it again until it is answered, and once more when the screen doesn't
+  // show it after a while. A call that can't be read is answered with INVALID_ARGUMENT, and never works
+  rpc StartShift (ShiftStart) returns (DriverAnswer);
+  rpc EndShift (ShiftEnd) returns (DriverAnswer);
+  rpc EnterZone (CabPosition) returns (DriverAnswer);
+  rpc AcceptOffer (DriverYes) returns (DriverAnswer);
+  rpc DeclineOffer (DriverNo) returns (DriverAnswer);
+  rpc PickUpCustomer (DriverPickUp) returns (DriverAnswer);
+  rpc DropOffCustomer (DriverDropOff) returns (DriverAnswer);
 }
 
@@ -42,2 +55,66 @@ message ScreenShown {
   optional string notice = 7;
 }
+
+message DriverAnswer {
+  // Why Fleet did not pass the command on to the cab, such as "Cab 12 has a ride". Not set when it is on its way. The cab can still
+  // lag behind what the driver did just before, so a refusal can be gone a moment later
+  optional string refusal = 1;
+}
+
+message ShiftStart {
+  string cab_id = 1;
+
+  // Made by the terminal, a new one for each shift. It tells a repeat from the next shift
+  string shift_id = 2;
+  string driver_id = 3;
+  string terminal_id = 4;
+
+  // Where the cab is, by a name from Zones.cs
+  string zone = 5;
+  google.protobuf.Timestamp sent_at = 6;
+}
+
+message ShiftEnd {
+  string cab_id = 1;
+  string shift_id = 2;
+  google.protobuf.Timestamp sent_at = 3;
+}
+
+message CabPosition {
+  string cab_id = 1;
+  string shift_id = 2;
+  string zone = 3;
+
+  // Positions can overtake each other. The cab ignores one that is older than its newest
+  google.protobuf.Timestamp sent_at = 4;
+}
+
+message DriverYes {
+  string cab_id = 1;
+  string offer_id = 2;
+
+  // Whether a yes or a no is in time goes by Fleet's clock, and not by this
+  google.protobuf.Timestamp sent_at = 3;
+}
+
+message DriverNo {
+  string cab_id = 1;
+  string offer_id = 2;
+  google.protobuf.Timestamp sent_at = 3;
+}
+
+message DriverPickUp {
+  string cab_id = 1;
+  string ride_id = 2;
+
+  // When the customer got in, by the terminal's clock
+  google.protobuf.Timestamp sent_at = 3;
+}
+
+message DriverDropOff {
+  string cab_id = 1;
+  string ride_id = 2;
+
+  // When the customer got out, by the terminal's clock
+  google.protobuf.Timestamp sent_at = 3;
+}
diff --git a/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
index cf0cd14..620708e 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
@@ -46,4 +46,22 @@ public static class AcceptOfferEndpoint
 }
 
+/// <summary>
+/// The same yes over gRPC, with the same check.
+/// </summary>
+public static class DriverYesHandler
+{
+    public static void Validate(DriverYes yes)
+    {
+        Calls.CheckIds(yes.CabId, yes.OfferId);
+        Calls.CheckTime(yes.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, AcceptOffer?)> Handle(DriverYes yes, IQuerySession session, TimeProvider time, CancellationToken token)
+    {
+        var command = new AcceptOffer(Guid.Parse(yes.CabId), Guid.Parse(yes.OfferId), yes.SentAt.ToDateTimeOffset());
+        return (await AcceptOfferEndpoint.ValidateAsync(command.CabId, command.OfferId, command, session, time, token)).AnswerTo(command);
+    }
+}
+
 /// <summary>
 /// Tells Dispatch that a driver said yes. The cab hands it to an ordinary handler, so nothing waits for Dispatch with the cab in
diff --git a/src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs b/src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
index 998bdc9..1e9b5ef 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
@@ -1,3 +1,5 @@
+using CritterCabs.Contracts;
 using CritterCabs.Fleet.CabShift;
+using CritterCabs.ServiceDefaults;
 using Marten;
 using Microsoft.AspNetCore.Http.HttpResults;
@@ -39,2 +41,20 @@ public static class DeclineOfferEndpoint
     private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
 }
+
+/// <summary>
+/// The same no over gRPC, with the same check.
+/// </summary>
+public static class DriverNoHandler
+{
+    public static void Validate(DriverNo no)
+    {
+        Calls.CheckIds(no.CabId, no.OfferId);
+        Calls.CheckTime(no.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, DeclineOffer?)> Handle(DriverNo no, IQuerySession session, TimeProvider time, CancellationToken token)
+    {
+        var command = new DeclineOffer(Guid.Parse(no.CabId), Guid.Parse(no.OfferId), no.SentAt.ToDateTimeOffset());
+        return (await DeclineOfferEndpoint.ValidateAsync(command.CabId, command.OfferId, command, session, time, token)).AnswerTo(command);
+    }
+}
diff --git a/src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs b/src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
index 3bcb14a..63d88be 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
@@ -45,4 +45,22 @@ public static class DropOffCustomerEndpoint
 }
 
+/// <summary>
+/// The same drop-off over gRPC, with the same check.
+/// </summary>
+public static class DriverDropOffHandler
+{
+    public static void Validate(DriverDropOff dropOff)
+    {
+        Calls.CheckIds(dropOff.CabId, dropOff.RideId);
+        Calls.CheckTime(dropOff.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, DropOffCustomer?)> Handle(DriverDropOff dropOff, IQuerySession session, CancellationToken token)
+    {
+        var command = new DropOffCustomer(Guid.Parse(dropOff.CabId), Guid.Parse(dropOff.RideId), dropOff.SentAt.ToDateTimeOffset());
+        return (await DropOffCustomerEndpoint.ValidateAsync(command.CabId, command.RideId, command, session, token)).AnswerTo(command);
+    }
+}
+
 /// <summary>
 /// Tells Dispatch that the ride is over. The cab hands it to an ordinary handler, as it does a pick-up.
diff --git a/src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs b/src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
index 33b7067..8d64bc9 100644
--- a/src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
+++ b/src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
@@ -44,4 +44,22 @@ public static class PickUpCustomerEndpoint
 }
 
+/// <summary>
+/// The same pick-up over gRPC, with the same check.
+/// </summary>
+public static class DriverPickUpHandler
+{
+    public static void Validate(DriverPickUp pickUp)
+    {
+        Calls.CheckIds(pickUp.CabId, pickUp.RideId);
+        Calls.CheckTime(pickUp.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, PickUpCustomer?)> Handle(DriverPickUp pickUp, IQuerySession session, CancellationToken token)
+    {
+        var command = new PickUpCustomer(Guid.Parse(pickUp.CabId), Guid.Parse(pickUp.RideId), pickUp.SentAt.ToDateTimeOffset());
+        return (await PickUpCustomerEndpoint.ValidateAsync(command.CabId, command.RideId, command, session, token)).AnswerTo(command);
+    }
+}
+
 /// <summary>
 /// Tells Dispatch that the customer is on board. The cab hands it to an ordinary handler, as it does a yes.
diff --git a/src/CritterCabs.Fleet/Features/CabShift/EndShift.cs b/src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
index 0baea68..8a1dd64 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
@@ -1,2 +1,4 @@
+using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
 using Marten;
 using Microsoft.AspNetCore.Http.HttpResults;
@@ -42,2 +44,20 @@ public static class EndShiftEndpoint
     private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
 }
+
+/// <summary>
+/// The same end over gRPC, with the same check.
+/// </summary>
+public static class ShiftEndHandler
+{
+    public static void Validate(ShiftEnd end)
+    {
+        Calls.CheckIds(end.CabId, end.ShiftId);
+        Calls.CheckTime(end.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, EndShift?)> Handle(ShiftEnd end, IQuerySession session, CancellationToken token)
+    {
+        var command = new EndShift(Guid.Parse(end.CabId), Guid.Parse(end.ShiftId), end.SentAt.ToDateTimeOffset());
+        return (await EndShiftEndpoint.ValidateAsync(command.CabId, command.ShiftId, command, session, token)).AnswerTo(command);
+    }
+}
diff --git a/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs b/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
index 80ef563..9866efe 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
 using Marten;
 using Microsoft.AspNetCore.Http.HttpResults;
@@ -46,2 +47,21 @@ public static class EnterZoneEndpoint
     private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
 }
+
+/// <summary>
+/// The same position over gRPC, with the same check.
+/// </summary>
+public static class CabPositionHandler
+{
+    public static void Validate(CabPosition position)
+    {
+        Calls.CheckIds(position.CabId, position.ShiftId);
+        if (position.Zone.Length == 0) throw new ArgumentException("The cab's zone is missing");
+        Calls.CheckTime(position.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, EnterZone?)> Handle(CabPosition position, IQuerySession session, TimeProvider time, CancellationToken token)
+    {
+        var command = new EnterZone(Guid.Parse(position.CabId), Guid.Parse(position.ShiftId), position.Zone, position.SentAt.ToDateTimeOffset());
+        return (await EnterZoneEndpoint.ValidateAsync(command.CabId, command.ShiftId, command, session, time, token)).AnswerTo(command);
+    }
+}
diff --git a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
index 91d13f9..362f6f2 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using CritterCabs.ServiceDefaults;
 using Marten;
 using Microsoft.AspNetCore.Http.HttpResults;
@@ -59,2 +60,22 @@ public static class StartShiftEndpoint
     private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
 }
+
+/// <summary>
+/// The same start over gRPC, with the same check.
+/// </summary>
+public static class ShiftStartHandler
+{
+    public static void Validate(ShiftStart start)
+    {
+        Calls.CheckIds(start.CabId, start.ShiftId, start.DriverId, start.TerminalId);
+        if (start.Zone.Length == 0) throw new ArgumentException("The cab's zone is missing");
+        Calls.CheckTime(start.SentAt, "The sent time");
+    }
+
+    public static async Task<(DriverAnswer, StartShift?)> Handle(ShiftStart start, IQuerySession session, TimeProvider time, CancellationToken token)
+    {
+        var command = new StartShift(Guid.Parse(start.CabId), Guid.Parse(start.ShiftId), Guid.Parse(start.DriverId),
+            Guid.Parse(start.TerminalId), start.Zone, start.SentAt.ToDateTimeOffset());
+        return (await StartShiftEndpoint.ValidateAsync(command.CabId, command, session, time, token)).AnswerTo(command);
+    }
+}
diff --git a/src/CritterCabs.Simulator/Driver.cs b/src/CritterCabs.Simulator/Driver.cs
index 825887a..9c74959 100644
--- a/src/CritterCabs.Simulator/Driver.cs
+++ b/src/CritterCabs.Simulator/Driver.cs
@@ -1,9 +1,11 @@
 using CritterCabs.Contracts;
+using Google.Protobuf.WellKnownTypes;
+using Grpc.Core;
 
 namespace CritterCabs.Simulator;
 
 /// <summary>
-/// One driver, who drives one cab. The driver goes by the terminal's screen alone, and does what it asks for. A 202 says only that a
-/// message is saved, so what doesn't show on the screen within 2 seconds is sent again.
+/// One driver, who drives one cab. The driver goes by the terminal's screen alone, and does what it asks for. An answer says only
+/// that a command is saved, so what doesn't show on the screen within 2 seconds is sent again.
 /// </summary>
 public class Driver(Company company, Tally tally, int number)
@@ -74,5 +76,8 @@ public class Driver(Company company, Tally tally, int number)
 
                 _starting = true;
-                await SendAsync("shifts", new { cabId = _cabId, shiftId = _shiftId, driverId = _driverId, terminalId = _terminalId, zone = Chance.Zone(), sentAt = Now });
+                await SendAsync(new ShiftStart
+                {
+                    CabId = $"{_cabId}", ShiftId = $"{_shiftId}", DriverId = $"{_driverId}", TerminalId = $"{_terminalId}", Zone = Chance.Zone(), SentAt = Now.ToTimestamp()
+                }, (fleet, start, options) => fleet.StartShiftAsync(start, options));
                 break;
 
@@ -80,6 +85,8 @@ public class Driver(Company company, Tally tally, int number)
                 _starting = false;
                 if (isNew && screen.HasNotice) tally.LostRide(number, screen);
-                if (leaves) await SendAsync($"shifts/{_shiftId}/end", new { cabId = _cabId, shiftId = _shiftId, sentAt = Now });
-                else if (isNew) await SendAsync($"shifts/{_shiftId}/zones", new { cabId = _cabId, shiftId = _shiftId, zone = Chance.Zone(), sentAt = Now });
+                if (leaves)
+                    await SendAsync(new ShiftEnd { CabId = $"{_cabId}", ShiftId = $"{_shiftId}", SentAt = Now.ToTimestamp() }, (fleet, end, options) => fleet.EndShiftAsync(end, options));
+                else if (isNew)
+                    await SendAsync(new CabPosition { CabId = $"{_cabId}", ShiftId = $"{_shiftId}", Zone = Chance.Zone(), SentAt = Now.ToTimestamp() }, (fleet, position, options) => fleet.EnterZoneAsync(position, options));
                 break;
 
@@ -92,6 +99,8 @@ public class Driver(Company company, Tally tally, int number)
                     tally.Answered(number, screen, _mind);
                 }
-                if (_mind < 2)
-                    await SendAsync($"offers/{screen.OfferId}/{(_mind == 0 ? "accept" : "decline")}", new { cabId = _cabId, offerId = screen.OfferId, sentAt = Now });
+                if (_mind == 0)
+                    await SendAsync(new DriverYes { CabId = $"{_cabId}", OfferId = screen.OfferId, SentAt = Now.ToTimestamp() }, (fleet, yes, options) => fleet.AcceptOfferAsync(yes, options));
+                else if (_mind == 1)
+                    await SendAsync(new DriverNo { CabId = $"{_cabId}", OfferId = screen.OfferId, SentAt = Now.ToTimestamp() }, (fleet, no, options) => fleet.DeclineOfferAsync(no, options));
                 break;
 
@@ -104,5 +113,6 @@ public class Driver(Company company, Tally tally, int number)
                     if (!_terminal.Shows(screen)) break; // The customer has cancelled
                 }
-                if (_mind == 0) await SendAsync($"rides/{screen.RideId}/pick-up", new { cabId = _cabId, rideId = screen.RideId, sentAt = Now });
+                if (_mind == 0)
+                    await SendAsync(new DriverPickUp { CabId = $"{_cabId}", RideId = screen.RideId, SentAt = Now.ToTimestamp() }, (fleet, pickUp, options) => fleet.PickUpCustomerAsync(pickUp, options));
                 else await CancelAsync(_mind == 1 ? CancelReasons.NoShow : CancelReasons.CabCantCome); // The driver calls the office
                 break;
@@ -115,12 +125,12 @@ public class Driver(Company company, Tally tally, int number)
                     _ridesLeft--;
                 }
-                await SendAsync($"rides/{screen.RideId}/drop-off", new { cabId = _cabId, rideId = screen.RideId, sentAt = Now });
+                await SendAsync(new DriverDropOff { CabId = $"{_cabId}", RideId = screen.RideId, SentAt = Now.ToTimestamp() }, (fleet, dropOff, options) => fleet.DropOffCustomerAsync(dropOff, options));
                 break;
         }
 
-        async Task SendAsync(string path, object command)
+        async Task SendAsync<TCommand>(TCommand command, Func<TerminalCalls.TerminalCallsClient, TCommand, CallOptions, AsyncUnaryCall<DriverAnswer>> call)
         {
-            var answer = await company.FleetAsync(HttpMethod.Post, $"/cabs/{_cabId}/{path}", command, stop);
-            if (!answer.IsYes) tally.Refused(answer.Reason);
+            var answer = await _terminal.SendAsync(command, call, stop);
+            if (answer.HasRefusal) tally.Refused(answer.Refusal);
         }
 
diff --git a/src/CritterCabs.Simulator/Terminal.cs b/src/CritterCabs.Simulator/Terminal.cs
index 279f075..904bddd 100644
--- a/src/CritterCabs.Simulator/Terminal.cs
+++ b/src/CritterCabs.Simulator/Terminal.cs
@@ -7,8 +7,10 @@ namespace CritterCabs.Simulator;
 /// <summary>
 /// The terminal of one cab. It holds a gRPC stream open to Fleet, and does what terminal.proto asks of it: it pings, calls again
-/// after every end, and gives up on a call that brings no screen within 2 seconds.
+/// after every end, and gives up on a call that brings no screen within 2 seconds. What the driver does goes over the same
+/// connection.
 /// </summary>
 public class Terminal(Uri fleet, Guid cabId, Tally tally)
 {
+    private volatile TerminalCalls.TerminalCallsClient? _calls;
     private volatile ScreenShown? _screen;
     private volatile TaskCompletionSource _changed = new(TaskCreationOptions.RunContinuationsAsynchronously);
@@ -29,4 +31,25 @@ public class Terminal(Uri fleet, Guid cabId, Tally tally)
     }
 
+    /// <summary>
+    /// Sends what the driver does until there is an answer, since a copy of Fleet can die with the call, and PostgreSQL can be away.
+    /// Whatever is sent here can be sent twice, and changes nothing the second time.
+    /// </summary>
+    public async Task<DriverAnswer> SendAsync<TCommand>(
+        TCommand command, Func<TerminalCalls.TerminalCallsClient, TCommand, CallOptions, AsyncUnaryCall<DriverAnswer>> call, CancellationToken token)
+    {
+        for (var tries = 1; ; tries++)
+        {
+            try
+            {
+                if (_calls is { } calls) return await call(calls, command, new CallOptions(deadline: DateTime.UtcNow.AddSeconds(5), cancellationToken: token));
+            }
+            catch (RpcException e) when (e.StatusCode != StatusCode.InvalidArgument) { }
+            catch (ObjectDisposedException) { } // The stream has just ended, and the next one brings a new connection
+
+            if (tries % 20 == 0) Console.WriteLine($"No answer yet to the terminal of cab {cabId}, after {tries} tries");
+            await Task.Delay(TimeSpan.FromSeconds(0.5), token);
+        }
+    }
+
     public async Task WatchAsync(CancellationToken off)
     {
@@ -38,9 +61,10 @@ public class Terminal(Uri fleet, Guid cabId, Tally tally)
                 DisposeHttpClient = true // Without it each call that ends leaves its connection open
             });
+            var calls = _calls = new TerminalCalls.TerminalCallsClient(channel);
             using var silent = CancellationTokenSource.CreateLinkedTokenSource(off);
             silent.CancelAfter(TimeSpan.FromSeconds(2));
             try
             {
-                using var call = new TerminalCalls.TerminalCallsClient(channel).WatchScreen(new() { CabId = $"{cabId}" }, cancellationToken: silent.Token);
+                using var call = calls.WatchScreen(new() { CabId = $"{cabId}" }, cancellationToken: silent.Token);
                 for (var first = true; await call.ResponseStream.MoveNext(CancellationToken.None); first = false)
                 {
diff --git a/tests/CritterCabs.Fleet.Specs/EveryCall.cs b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
index 4ba3b38..3d015fd 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryCall.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryCall.cs
@@ -1,3 +1,4 @@
 using CritterCabs.Contracts;
+using Google.Protobuf;
 using Google.Protobuf.WellKnownTypes;
 using Grpc.Core;
@@ -95,4 +96,29 @@ public class EveryCall(FleetHost fleet)
     }
 
+    [Test]
+    [MethodDataSource(typeof(EveryDriverCall), nameof(EveryDriverCall.Commands))]
+    public async Task A_command_of_a_driver_that_can_t_be_read_is_refused(IMessage command)
+    {
+        foreach (var field in command.Descriptor.Fields.InDeclarationOrder())
+        {
+            (object? Value, string Reason)[] wrongs = field.Name switch
+            {
+                "sent_at" => [(null, "The sent time is missing"), (Time("broken"), "The sent time can't be read")],
+                "zone" => [("", "The cab's zone is missing")],
+                _ => [("", "\"\" is not an id"), ("12", "\"12\" is not an id")]
+            };
+            foreach (var (value, reason) in wrongs)
+            {
+                var broken = command.Descriptor.Parser.ParseFrom(command.ToByteArray());
+                field.Accessor.SetValue(broken, value);
+
+                var refusal = await Assert.That(async () => await fleet.SendAsync(broken)).Throws<RpcException>().Because($"{field.Name} is \"{value}\"");
+
+                await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
+                await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
+            }
+        }
+    }
+
     // A time that no clock gives. A call from another program can hold one
     private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
diff --git a/tests/CritterCabs.Fleet.Specs/FleetHost.cs b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
index 381aff7..60b5d28 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetHost.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetHost.cs
@@ -37,4 +37,21 @@ public class FleetHost : IAsyncInitializer, IAsyncDisposable
     public ScreenStream Watch(string cabId) => new(new TerminalCalls.TerminalCallsClient(Channel()).WatchScreen(new ScreenWanted { CabId = cabId }));
 
+    /// <summary>What a driver does, sent from the cab's terminal</summary>
+    public async Task<DriverAnswer> SendAsync(Google.Protobuf.IMessage command)
+    {
+        var terminal = new TerminalCalls.TerminalCallsClient(Channel());
+        return await (command switch
+        {
+            ShiftStart start => terminal.StartShiftAsync(start),
+            ShiftEnd end => terminal.EndShiftAsync(end),
+            CabPosition position => terminal.EnterZoneAsync(position),
+            DriverYes yes => terminal.AcceptOfferAsync(yes),
+            DriverNo no => terminal.DeclineOfferAsync(no),
+            DriverPickUp pickUp => terminal.PickUpCustomerAsync(pickUp),
+            DriverDropOff dropOff => terminal.DropOffCustomerAsync(dropOff),
+            _ => throw new ArgumentOutOfRangeException(nameof(command))
+        });
+    }
+
     private GrpcChannel Channel() => GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() });
 
```

**Then edit four files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-28`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", a point comes in before "When a stream ends" |
| `docs/open-items.md` | "The first program that starts a shift" gains a paragraph after its first one |
| `docs/state.md` | The first line under "Box" and good state 2 are replaced, and the ledger gains a row at its end |

```diff
-- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gave a cab's terminal a gRPC stream on which Fleet pushes the driver's screen, and has [its retrospective](docs/retros/box-5.md) too. The sixth adds a simulator, which plays the drivers and the customers. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all seven spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gave a cab's terminal a gRPC stream on which Fleet pushes the driver's screen, and has [its retrospective](docs/retros/box-5.md) too. The sixth adds a simulator, which plays the drivers and the customers, and a way for a driver's commands to come in over gRPC too. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. All that a driver does can come in over the same connection, or over HTTP. There is no page for it, as for all the rest here, but it can be read at an address too. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, Simulator plays the drivers and the customers from outside, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, takes all that a driver does over gRPC too, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, Simulator plays the drivers and the customers from outside, and AppHost starts them all |
+- **A driver's commands over gRPC, as built.** `terminal.proto` has a call for each of the seven that a driver sends. Its handler stands below the endpoint of the same slice, makes the same command out of the call, and runs the endpoint's own check. Then the command goes to the cab as it does from there, saved before the call is answered. So nothing in the model knows which way a command came. A refusal comes in the answer, in the same words. The specs send over HTTP, and `EveryDriverCall` holds that each call gets to the cab and that its refusal comes back.
+Since box 6's pass 2 a driver's seven commands go over gRPC too, and the simulator sends them that way. What stands below holds there as well. An answer without a refusal is the 202, and one with a refusal is the 400, 404 or 409, in the same words.
+
-Box 6: three sessions at most, one spent. **Its goal: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard.** Its exit: in a run of 10 minutes, with a copy of Fleet killed on the way, every ride ends, with a drop-off, a cancel or no cab found, and a short version of that is a test.
+Box 6: three sessions at most, two spent. **Its goal: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard.** Its exit: in a run of 10 minutes, with a copy of Fleet killed on the way, every ride ends, with a drop-off, a cancel or no cab found, and a short version of that is a test.
-2. The drivers over gRPC alone: the seven calls of a driver get a second way in, beside HTTP, and the simulator uses it.
+2. The drivers over gRPC alone: the seven calls of a driver get a second way in, beside HTTP, and the simulator uses it. Met on DATE.
+| 6 | 2 | DATE | The drivers over gRPC alone: each of a driver's seven commands has a call beside its endpoint, with the same check, and the simulator's drivers use them: good state 2 |
```

**Then run the skill.** Once checks 1 to 5 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 6.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner, and with `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set, so Aspire sends no usage data. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only --no-renames BASE...HEAD` prints exactly these 19 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-6-pass-2-report.md
docs/open-items.md
docs/state.md
src/CritterCabs.Contracts/Protos/terminal.proto
src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
src/CritterCabs.Fleet/Features/CabShift/DriverCalls.cs
src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
src/CritterCabs.Simulator/Driver.cs
src/CritterCabs.Simulator/Terminal.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/EveryDriverCall.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
```

2. `sha256sum` over the 14 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
2dd30b4dccf5aaf7a8d8abbedecdf84ad1cce45e4eb7092c61a1def4ba82207e  src/CritterCabs.Fleet/Features/CabShift/DriverCalls.cs
6a427d5f9801e60df6e6c0ebfdddeecae433c8e33890d90b8b3f5e1500481530  tests/CritterCabs.Fleet.Specs/EveryDriverCall.cs
845a4786eb652b52cfb19df44904692dc65b80d2dd2c5b613c86e1b9137c1c0e  src/CritterCabs.Contracts/Protos/terminal.proto
f0ffb9ed2d20cdf1d90a2eb310009ee64bdb22189a25faf3aa83a465e4ac70c4  src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
21dc354cfaf87b79177b068f7831782933987294e694b9003d865fe4081ef82c  src/CritterCabs.Fleet/Features/CabShift/EndShift.cs
802770f4f770bf398bc301bf93f3420ba59e1afc4193b221b51b755ab48cd77d  src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
07759628d8d7f7a5f17d30a8332745c4e7413a756eb20c6eb1fd8127e4dc16b9  src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
79c0266a9674d7aad5a015ee360b6a2b4187e9af4f5efae5069b9b65d767f410  src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
0884df93517a7376805aa3a62f201b57c8b750c90d109023fb9c955ca76734b2  src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
291b2e152f215ed7daa27fe519407c4c16f09648de0f11027565f1d1d3da41b0  src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
d799de360f1a2d4f5938911bed684e7dc8f4b3b793c7734e85687c9a361ae0a5  src/CritterCabs.Simulator/Terminal.cs
e864ca2f88d2affc7af7c0114962703def9d8c0199dfd01799286458a70c3875  src/CritterCabs.Simulator/Driver.cs
5e03b79bd4aa71b1864d154042fc133f6728763e67f178f574e5ec8b9270800b  tests/CritterCabs.Fleet.Specs/FleetHost.cs
bd505397788a0b258e5f27805d4732d4f2bbf1a7fcf0d98ad0321bbdb28b255e  tests/CritterCabs.Fleet.Specs/EveryCall.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/open-items.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 414`, `failed: 0`, `succeeded: 414` and `skipped: 0`. The 414 are the 255 specs, and 159 tests, of which 29 are new. Send its output to a file outside the repo. The report gives the summary.
6. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-6-pass-2.md --base BASE --against HEAD` exits 0. A line for each of the 14 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
7. `git status --porcelain` prints nothing.
8. The simulator runs on Erik's PC. Run `dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60`. Once `simulator` stands on the dashboard, start it from a second shell at the repo root with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo`, or press Start there. After about two minutes the last line of its log, on the dashboard or by the same tool with `logs simulator`, says `All is well: every ride has ended, and every driver is home`. The report gives the last lines, from the one with the number of rides on, and says which of the two started it. Then stop the AppHost with Ctrl+C, or with that tool's `stop --apphost src/CritterCabs.AppHost/CritterCabs.AppHost.csproj --non-interactive --nologo`.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing a second way in to seven commands, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is good state 2 on `docs/state.md`. With it, all that passes between a cab's terminal and Fleet can go over one gRPC connection.
- Decided before this pass: the box and this session's scope, at the top of `docs/rulings/box-6.md`. Decided with this freeze: the entries under "The drivers over gRPC" there.
- **What a call does:**

| Step | Over HTTP | Over gRPC |
|---|---|---|
| Can it be read? | 422 for a field that is left out, 400 for two ids that differ | `INVALID_ARGUMENT`. There is no address, so no second id |
| May the cab do it? | The endpoint's check | The same check, the same method |
| No | 400, 404 or 409, with the reason | An answer with the reason in `refusal` |
| Yes | The command is saved for the cab, then 202 | The command is saved for the cab, then an answer without a refusal |
| It can't be saved | 500 | `INTERNAL`, or no answer in time |

- **What is worth Erik's look.**
  - **A refusal is an answer, and no gRPC error.** That is how Fleet already answers Dispatch's offer of a ride. A terminal can then do one thing with every error: send again. The price is that it doesn't see whether HTTP would have said 400, 404 or 409, and a tool that counts gRPC errors sees no refusals.
  - **A call never goes to the cab itself.** Wolverine runs a gRPC call's handler at once, in the call. On an actor's own message that would go past its mailbox, as Wolverine's docs warn. So the call has a message of its own, and its handler sends the cab the command, as the endpoint does.
  - **Commands and screen share a connection.** When a copy of Fleet hangs, the terminal's pings end that connection for both, and the next one can go to the other copy. The price is that each time the stream has to be opened again, a command under way is cut off, and sent again.
- **Not chosen:**
  - **A gRPC error for each refusal:** `FAILED_PRECONDITION` for a 409, `NOT_FOUND` for a 404. It is closer to what many gRPC services do. But a handler has to throw for it, and Wolverine logs each throw as an error. The simulator meets a refusal every few seconds at the start.
  - **One call for all seven,** with the command inside. A `.proto` file with seven calls says by itself what a driver can do, and each shows up by its name on the dashboard.
  - **New specs in the Event Model.** They would say each of the seven slices' rules twice.
- **What the simulator showed,** with these files and all seven of a driver's commands over gRPC:

| Run | Rides | Ended | From the request to a cab, median and most | From the yes to the address, median and most |
|---|---|---|---|---|
| 10 minutes, a copy of Fleet killed after 3 | 546 | 477 dropped off, 69 cancelled | 3.0 and 83.5 seconds | 0.0 and 5.4 seconds |
| Pass 1's, over HTTP, for comparison | 561 | 481 dropped off, 80 cancelled | 2.9 and 82.9 seconds | 0.0 and 4.8 seconds |

  - **No ride was lost, and no connection to PostgreSQL was refused.** The dashboard had 2,492 of the drivers' calls over gRPC, and none of the seven commands over HTTP.
  - **PostgreSQL away for 30 seconds,** in a 1-minute day: 401 tries failed, no command waited longer than 32 seconds, and the run ended with `All is well`. 396 of the 401 ended as `CANCELLED`, which is what a command gets when the stream can't be opened and its connection is given up.
  - **A copy of Fleet frozen for 20 seconds,** in a 1-minute day: 21 tries failed, the longest command took 15.4 seconds and seven tries, and the run ended with `All is well`. Nine of the 21 ended as `INTERNAL` at the terminal while Fleet logged no error for them. Why was not looked into, and they were sent again like the rest.
  - The two short runs had lines of logging added to the simulator's `Terminal.cs`, to count the tries.
- **Faults that were planted,** one at a time, and the tests that caught them: a refusal that still goes on to the cab, a refusal that is not told, a no that is dropped, a start that mixes up driver and terminal, a pick-up with the time of the call and not of the button, an end without a check of its shift's id, a position without its zone, a drop-off without its time, a yes that is not checked, and a yes that is answered but not saved. Each of the ten made at least one test fail, and all of those tests are in `EveryDriverCall.cs` or `EveryCall.cs`.
- **What no test holds:** that the terminal sends its commands on the stream's own connection, and that it goes on when that connection ends in the middle of a call. The simulator's test kills a copy of Fleet, so it meets the second by chance.
- **No new finding** in a JasperFx product.
- **The canvas and the board files** are not touched.
- Not in this pass: a customer's or the office's calls over gRPC, which Erik left on HTTP, any change to an endpoint, a spec or the cab, and any move of a pin. No CI change.
- **The open items for `WatchScreen.cs`, `Cab.cs` and `FreeCab.cs`** that wait for the next handoff that changes one of these files still wait, since this one changes none of them.
- Checked before the freeze, in a cloud container on 2026-12-28, with SDK 11.0.101, WolverineFx 7.4.3, Marten 10.7.0, Aspire 17.0.2 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite was run seven times on these files, six of them in two copies of the repo side by side: `total: 414, failed: 0, succeeded: 414, skipped: 0` each time, in 3 minutes 45 seconds at most. Alone it took 2 minutes 11 seconds.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** as they are. WolverineFx 7.4.3, Marten 10.7.0 and Aspire 17.0.2 are the newest stable ones on NuGet on 2026-12-28 at 15:06 UTC.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-28 15:38 | `handoff-lint` | This handoff, as a draft, and the 14 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No slice, no spec, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to `AGENTS.md`, the board files, the canvas, the glossary, the charter, the cut list or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC support, its HTTP endpoints or its actors, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- Stop only what the pass started. If a container or a program that it did not start is in the way, ask Erik in the thread.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/DriverCalls.cs`

````csharp
using CritterCabs.Contracts;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// What a driver's seven calls over gRPC have in common. Each is the second way in to a command that has an endpoint too, and its
/// handler stands below that endpoint, with the same check. Wolverine saves the command for the cab before the call is answered.
/// </summary>
public static class DriverCalls
{
    /// <summary>The answer to the terminal, and the command for the cab unless the check refused it</summary>
    public static (DriverAnswer, TCommand?) AnswerTo<TCommand>(this ProblemDetails check, TCommand command) where TCommand : class =>
        check == WolverineContinue.NoProblems ? (new DriverAnswer(), command) : (new DriverAnswer { Refusal = check.Detail }, null);
}
````

## Appendix B — `tests/CritterCabs.Fleet.Specs/EveryDriverCall.cs`

````csharp
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// The seven commands of a driver over gRPC. What each does, and what it refuses, is held by the specs of its slice, which send it over
/// HTTP. Here it is that the second way in leads to the same cab, with the same check. A new call adds itself to the lists.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class EveryDriverCall(FleetHost fleet) : FleetSpec(fleet)
{
    private readonly FleetHost _fleet = fleet;
    private IDocumentStore Store => _fleet.Host.Services.GetRequiredService<IDocumentStore>();

    private static readonly CabCommissioned Commissioned = new(Cab12, 12, Jan(1, 9, 0));
    private static readonly TerminalInstalled Installed = new(Cab12, TerminalE12, Jan(1, 9, 5));
    private static readonly ShiftStarted Started = new(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0));
    private static readonly OfferReceived Offered = new(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0));
    private static readonly OfferAccepted Accepted = new(Cab12, Offer1, Ride1, Jan(4, 8, 0, 5));
    private static readonly RideConfirmed Confirmed = new(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 6));
    private static readonly CustomerPickedUp PickedUp = new(Cab12, Ride1, Jan(4, 8, 0, 8));

    /// <summary>What the cab has recorded, the command, and what the cab records then. It is ten seconds past eight</summary>
    public static IEnumerable<Func<(object[], IMessage, object)>> Taken() =>
    [
        () => ([Commissioned, Installed], Start, new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started], End, new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started], Position, new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started, Offered], Yes, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10))),
        () => ([Commissioned, Started, Offered], No, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10))),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed], PickUp, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed, PickedUp], DropOff, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 0, 9))),
    ];

    public static IEnumerable<Func<(object[], IMessage, string)>> Refused() =>
    [
        () => ([Commissioned], Start, "There is no such terminal"),
        () => ([Commissioned, Started, Offered, Accepted], End, "Cab 12 has a ride"),
        () => ([Commissioned], Position, "Cab 12 has no such shift"),
        () => ([Commissioned, Started], Yes, "This offer is not open to cab 12"),
        () => ([Commissioned, Started, Offered, Accepted], No, "Cab 12 has accepted this ride"),
        () => ([Commissioned, Started, Offered, Accepted], PickUp, "Dispatch has not confirmed this ride"),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed], DropOff, "The customer is not on board"),
    ];

    public static IEnumerable<Func<IMessage>> Commands() => [() => Start, () => End, () => Position, () => Yes, () => No, () => PickUp, () => DropOff];

    [Before(Test)]
    public void ItIsTenSecondsPastEight() => GivenTheTimeIs(Jan(4, 8, 0, 10));

    [Test]
    [MethodDataSource(nameof(Taken))]
    public async Task A_command_gets_to_the_cab(object[] before, IMessage command, object recorded)
    {
        await SaveAsync(before);

        var answer = await _fleet.SendAsync(command);

        await Assert.That(answer).IsEqualTo(new DriverAnswer());
        await Assert.That(RecordedAsync).Eventually(events => events.IsEquivalentTo([.. before, recorded]), TimeSpan.FromSeconds(5));
    }

    [Test]
    [MethodDataSource(nameof(Refused))]
    public async Task A_refusal_comes_in_the_answer(object[] before, IMessage command, string reason)
    {
        await SaveAsync(before);

        var answer = await _fleet.SendAsync(command);

        await Assert.That(answer).IsEqualTo(new DriverAnswer { Refusal = reason });
        await Task.Delay(TimeSpan.FromSeconds(0.5)); // A command that went on to the cab all the same would be there by now
        await Assert.That(await RecordedAsync()).IsEquivalentTo(before);
    }

    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_cab_that_Fleet_does_not_know_is_a_refusal_too(IMessage command) =>
        await Assert.That(await _fleet.SendAsync(command)).IsEqualTo(new DriverAnswer { Refusal = "There is no such cab" });

    // The answer says that the yes is saved. So when it isn't, there is none, and the terminal sends it again
    [Test]
    public async Task A_command_that_can_t_be_saved_has_no_answer()
    {
        await SaveAsync(Commissioned, Started, Offered);
        NextSave.Fails = new InvalidDataException("lost");

        var failure = await Assert.That(async () => await _fleet.SendAsync(Yes)).Throws<RpcException>();

        await Assert.That(failure!.StatusCode).IsEqualTo(StatusCode.Internal);
        await Task.Delay(TimeSpan.FromSeconds(1));
        await Assert.That(await RecordedAsync()).IsEquivalentTo(new object[] { Commissioned, Started, Offered });
    }

    private static readonly Timestamp Sent = Jan(4, 8, 0, 9).ToTimestamp();

    private static ShiftStart Start => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", DriverId = $"{Driver4}", TerminalId = $"{TerminalE12}", Zone = "Harbour", SentAt = Sent };
    private static ShiftEnd End => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", SentAt = Sent };
    private static CabPosition Position => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", Zone = "Old Town", SentAt = Sent };
    private static DriverYes Yes => new() { CabId = $"{Cab12}", OfferId = $"{Offer1}", SentAt = Sent };
    private static DriverNo No => new() { CabId = $"{Cab12}", OfferId = $"{Offer1}", SentAt = Sent };
    private static DriverPickUp PickUp => new() { CabId = $"{Cab12}", RideId = $"{Ride1}", SentAt = Sent };
    private static DriverDropOff DropOff => new() { CabId = $"{Cab12}", RideId = $"{Ride1}", SentAt = Sent };

    private async Task SaveAsync(params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.StartStream<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        session.Events.StartStream<Cab>(Cab12, events);
        await session.SaveChangesAsync();
    }

    private async Task<object[]> RecordedAsync()
    {
        await using var session = Store.QuerySession();
        return [.. (await session.Events.FetchStreamAsync(Cab12)).Select(x => x.Data)];
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-6-pass-2-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 6 · pass 2 — report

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
