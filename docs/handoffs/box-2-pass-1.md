# Box 2 · pass 1 — the fourth slice, Install a terminal

*Drafted 2026-12-24 in a cloud thread, after box 1 closed and Erik picked box 2's goal and its order on a card, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-1-install-a-terminal`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build chapter 1's slice Install a terminal, so that its 6 specs pass. The office puts a terminal in a cab. Fleet refuses an unknown cab, or a terminal that another cab has, in the same call. Otherwise it answers 202, and the cab records the install. No two cabs keep one terminal, even when both are sent it at the same instant. With this slice, a shift can start outside the specs for the first time.

Two slices that are built change a little too: when a cab's or a driver's number is in use, the refusal also gives the id of the one that has it. The other 19 specs stay pending. This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place two files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Every folder is there already.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs` | The endpoint. The command and the event stay as they are |
| B | `tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs` | The 6 specs, as steps |

**Then patch ten files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-1.md | git apply
```

| File | Change |
|---|---|
| `Cab.cs` | The cab records an install, and ignores one that it lost to another cab |
| `Program.cs` | The unique index on a cab's terminal |
| `CommissionCab.cs`, `OnboardDriver.cs` | The refusal of a number in use gives the id |
| `CommissionCabSpecs.cs`, `OnboardDriverSpecs.cs` | Their four refusals check that id |
| `FleetSpec.cs` | The step that checks it |
| `EveryEndpoint.cs` | One line more, for this endpoint, and a method for each command, since this one is a PUT |
| `chapter-1.json`, `CabShiftModel.cs` | The slice's sixth spec, and a note on each refusal that gives an id |

```patch
diff --git a/docs/event-model/chapter-1.json b/docs/event-model/chapter-1.json
index e32944c..11b5997 100644
--- a/docs/event-model/chapter-1.json
+++ b/docs/event-model/chapter-1.json
@@ -37,3 +37,4 @@
             {"title": "There is already a cab 12", "type": "SPEC_ERROR", "fields": []}
-          ]
+          ],
+          "contextNote": "The refusal gives the cab's id too, for an office that never got the answer to its first call"
         },
@@ -86,3 +87,4 @@
             {"title": "There is already a driver 4", "type": "SPEC_ERROR", "fields": []}
-          ]
+          ],
+          "contextNote": "The refusal gives the driver's id too, for an office that never got the answer to its first call"
         },
@@ -166,2 +168,15 @@
         },
+        {
+          "title": "Ignores a terminal that got past the check",
+          "given": [
+            {"title": "CabCommissioned", "type": "SPEC_EVENT", "linkedId": "CabCommissioned", "fields": [{"name": "cabId", "example": "01a2d07a-3680-7000-8000-000000000c12"}, {"name": "cabNumber", "example": "12"}, {"name": "commissionedAt", "example": "2027-01-01T09:00:00Z"}]},
+            {"title": "CabCommissioned", "type": "SPEC_EVENT", "linkedId": "CabCommissioned", "fields": [{"name": "cabId", "example": "01a2d07a-3680-7000-8000-0000000000c7"}, {"name": "cabNumber", "example": "7"}, {"name": "commissionedAt", "example": "2027-01-01T09:00:00Z"}]},
+            {"title": "TerminalInstalled", "type": "SPEC_EVENT", "linkedId": "TerminalInstalled", "fields": [{"name": "cabId", "example": "01a2d07a-3680-7000-8000-0000000000c7"}, {"name": "terminalId", "example": "01a2d07a-3680-7000-8000-0000000000e7"}, {"name": "installedAt", "example": "2027-01-01T09:05:00Z"}]}
+          ],
+          "when": [
+            {"title": "InstallTerminal", "type": "SPEC_COMMAND", "fields": [{"name": "cabId", "example": "01a2d07a-3680-7000-8000-000000000c12"}, {"name": "terminalId", "example": "01a2d07a-3680-7000-8000-0000000000e7"}, {"name": "sentAt", "example": "2027-01-01T09:05:00Z"}]}
+          ],
+          "then": [],
+          "contextNote": "The message reaches the cab itself. The cab handles it and records nothing"
+        },
         {
diff --git a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
index 94138f1..c1d8f4d 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/Cab.cs
@@ -1 +1,2 @@
+using JasperFx;
 using Wolverine;
@@ -34,2 +35,12 @@ public class Cab : EventSourcedActor
 
+    public TerminalInstalled? Handle(InstallTerminal command) =>
+        TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);
+
+    // Two cabs can both be sent one terminal at the same instant, and both pass the endpoint's check. The unique index on
+    // the terminal, set in Program.cs, then lets only one of them save it. The other ends up here, and ignores its install.
+    // Wolverine calls this for any message to the cab, and the terminal is the only thing of the cab's that can clash
+    public static void OnCommitFailed(DocumentAlreadyExistsException _)
+    {
+    }
+
     public void Apply(CabCommissioned e) => CabNumber = e.CabNumber;
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index f6cad81..e780ea2 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -36,2 +36,3 @@ public class CabShiftModel : EventModelDefinition
             {
+                Note = "The refusal gives the cab's id too, for an office that never got the answer to its first call",
                 GivenEvents =
@@ -73,2 +74,3 @@ public class CabShiftModel : EventModelDefinition
             {
+                Note = "The refusal gives the driver's id too, for an office that never got the answer to its first call",
                 GivenEvents =
@@ -152,2 +154,17 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("InstallTerminal/ignores a terminal that got past the check", new SpecificationBody
+            {
+                Note = "The message reaches the cab itself. The cab handles it and records nothing",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("TerminalInstalled") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["installedAt"] = "2027-01-01T09:05:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("InstallTerminal", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["terminalId"] = "01a2d07a-3680-7000-8000-0000000000e7", ["sentAt"] = "2027-01-01T09:05:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .LinksToSpecification("InstallTerminal/refuses a cab fleet does not know", new SpecificationBody
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs b/src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
index 73ff7b4..8d7e0e5 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
@@ -26,3 +26,3 @@ public static class CommissionCabEndpoint
     public static async Task<ProblemDetails> ValidateAsync(CommissionCab command, IQuerySession session, CancellationToken token) =>
-        await session.Query<Cab>().AnyAsync(x => x.CabNumber == command.CabNumber, token) ? InUse(command) : WolverineContinue.NoProblems;
+        await InUseAsync(command, session, token) ?? WolverineContinue.NoProblems;
 
@@ -38,6 +38,11 @@ public static class CommissionCabEndpoint
     // one of them be saved
-    public static ProblemDetails OnCommitFailed(DocumentAlreadyExistsException _, CommissionCab command) => InUse(command);
+    public static async Task<ProblemDetails> OnCommitFailedAsync(
+        DocumentAlreadyExistsException e, CommissionCab command, IQuerySession session, CancellationToken token) =>
+        await InUseAsync(command, session, token) ?? throw e;
 
-    private static ProblemDetails InUse(CommissionCab command) =>
-        new() { Status = 409, Detail = $"There is already a cab {command.CabNumber}" };
+    // The refusal gives the cab's id too. So an office that never got the answer to its first call sends it again
+    private static async Task<ProblemDetails?> InUseAsync(CommissionCab command, IQuerySession session, CancellationToken token) =>
+        await session.Query<Cab>().FirstOrDefaultAsync(x => x.CabNumber == command.CabNumber, token) is { } cab
+            ? new() { Status = 409, Detail = $"There is already a cab {cab.CabNumber}", Extensions = { ["cabId"] = cab.Id } }
+            : null;
 }
diff --git a/src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs b/src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
index b545e46..4dbdc75 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
@@ -26,3 +26,3 @@ public static class OnboardDriverEndpoint
     public static async Task<ProblemDetails> ValidateAsync(OnboardDriver command, IQuerySession session, CancellationToken token) =>
-        await session.Query<Driver>().AnyAsync(x => x.DriverNumber == command.DriverNumber, token) ? InUse(command) : WolverineContinue.NoProblems;
+        await InUseAsync(command, session, token) ?? WolverineContinue.NoProblems;
 
@@ -38,6 +38,11 @@ public static class OnboardDriverEndpoint
     // one of them be saved
-    public static ProblemDetails OnCommitFailed(DocumentAlreadyExistsException _, OnboardDriver command) => InUse(command);
+    public static async Task<ProblemDetails> OnCommitFailedAsync(
+        DocumentAlreadyExistsException e, OnboardDriver command, IQuerySession session, CancellationToken token) =>
+        await InUseAsync(command, session, token) ?? throw e;
 
-    private static ProblemDetails InUse(OnboardDriver command) =>
-        new() { Status = 409, Detail = $"There is already a driver {command.DriverNumber}" };
+    // The refusal gives the driver's id too. So an office that never got the answer to its first call sends it again
+    private static async Task<ProblemDetails?> InUseAsync(OnboardDriver command, IQuerySession session, CancellationToken token) =>
+        await session.Query<Driver>().FirstOrDefaultAsync(x => x.DriverNumber == command.DriverNumber, token) is { } driver
+            ? new() { Status = 409, Detail = $"There is already a driver {driver.DriverNumber}", Extensions = { ["driverId"] = driver.Id } }
+            : null;
 }
diff --git a/src/CritterCabs.Fleet/Program.cs b/src/CritterCabs.Fleet/Program.cs
index d87b4c8..e39310d 100644
--- a/src/CritterCabs.Fleet/Program.cs
+++ b/src/CritterCabs.Fleet/Program.cs
@@ -24,2 +24,5 @@ builder.Services.AddMarten(marten =>
     marten.Schema.For<Driver>().UniqueIndex(driver => driver.DriverNumber);
+
+    // Nor do two cabs share a terminal. Any number of cabs can have none
+    marten.Schema.For<Cab>().UniqueIndex(cab => cab.TerminalId!);
 }).IntegrateWithWolverine();
diff --git a/tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs b/tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
index 1b8a1b2..d11d005 100644
--- a/tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
@@ -35,2 +35,3 @@ public class CommissionCabSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenResponseIs(409);
+        await ThenTheRefusalGives("cabId", Cab12);
         ThenNothingCaused();
@@ -49,2 +50,3 @@ public class CommissionCabSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenResponseIs(409);
+        await ThenTheRefusalGives("cabId", Cab12);
         ThenNothingCaused();
diff --git a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
index a62d0f5..5349eae 100644
--- a/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
+++ b/tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
@@ -17,6 +17,6 @@ public class EveryEndpoint(FleetHost fleet)
 {
-    public static IEnumerable<(string, object)> Commands() =>
+    public static IEnumerable<(string, string, object)> Commands() =>
     [
-        ("/cabs", new CommissionCab(12, Jan(1, 9, 0))),
-        ("/drivers", new OnboardDriver(4, Jan(1, 9, 0))),
+        ("POST", "/cabs", new CommissionCab(12, Jan(1, 9, 0))),
+        ("POST", "/drivers", new OnboardDriver(4, Jan(1, 9, 0))),
         .. CommandsToCab12(Cab12),
@@ -24,8 +24,9 @@ public class EveryEndpoint(FleetHost fleet)
 
-    public static IEnumerable<(string, object)> CommandsToCab12(Guid address) =>
+    public static IEnumerable<(string, string, object)> CommandsToCab12(Guid address) =>
     [
-        ($"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
+        ("PUT", $"/cabs/{address}/terminal", new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5))),
+        ("POST", $"/cabs/{address}/shifts", new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0))),
     ];
 
-    public static IEnumerable<(string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);
+    public static IEnumerable<(string, string, object)> CommandsSentToAnotherCab() => CommandsToCab12(Cab7);
 
@@ -34,5 +35,4 @@ public class EveryEndpoint(FleetHost fleet)
     [MethodDataSource(nameof(Commands))]
-    public async Task A_command_that_leaves_a_field_out_is_refused(string address, object command)
+    public async Task A_command_that_leaves_a_field_out_is_refused(string method, string address, object command)
     {
-        using var http = fleet.Host.GetTestServer().CreateClient();
         var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();
@@ -44,3 +44,3 @@ public class EveryEndpoint(FleetHost fleet)
 
-            var answer = await http.PostAsJsonAsync(address, body);
+            using var answer = await SendAsync(method, address, body);
 
@@ -53,7 +53,5 @@ public class EveryEndpoint(FleetHost fleet)
     [MethodDataSource(nameof(CommandsSentToAnotherCab))]
-    public async Task A_command_that_names_another_cab_than_its_address_is_refused(string address, object command)
+    public async Task A_command_that_names_another_cab_than_its_address_is_refused(string method, string address, object command)
     {
-        using var http = fleet.Host.GetTestServer().CreateClient();
-
-        var answer = await http.PostAsJsonAsync(address, command);
+        using var answer = await SendAsync(method, address, command);
 
@@ -62,2 +60,9 @@ public class EveryEndpoint(FleetHost fleet)
     }
+
+    private async Task<HttpResponseMessage> SendAsync(string method, string address, object body)
+    {
+        using var http = fleet.Host.GetTestServer().CreateClient();
+        using var request = new HttpRequestMessage(new HttpMethod(method), address) { Content = JsonContent.Create(body) };
+        return await http.SendAsync(request);
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
index 2987585..1c1d133 100644
--- a/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
+++ b/tests/CritterCabs.Fleet.Specs/FleetSpec.cs
@@ -1,3 +1,5 @@
+using System.Text.Json.Nodes;
 using Bobcat;
 using Bobcat.Engine;
+using Bobcat.Runtime;
 using Wolverine.Bobcat.Http;
@@ -15,2 +17,14 @@ public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
 
+    /// <summary>A refusal that carries an id. The steps that come with Wolverine check only its reason and its status</summary>
+    [StepText("the refusal gives the {name} {id}")]
+    protected async Task ThenTheRefusalGives(string name, Guid id)
+    {
+        using var step = ScenarioRecorder.Step("Then", $"the refusal gives the {name}");
+        var given = (await LastResponse!.ReadAsJsonAsync<JsonObject>())?[name]?.ToString();
+        ScenarioRecorder.RecordCell(new CellResult(name, given == id.ToString() ? ResultStatus.success : ResultStatus.failed)
+        {
+            Expected = id.ToString(), Actual = given
+        });
+    }
+
     // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
diff --git a/tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs b/tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
index df1b234..d450cc5 100644
--- a/tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
@@ -35,2 +35,3 @@ public class OnboardDriverSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenResponseIs(409);
+        await ThenTheRefusalGives("driverId", Driver4);
         ThenNothingCaused();
@@ -49,2 +50,3 @@ public class OnboardDriverSpecs(FleetHost fleet) : FleetSpec(fleet)
         ThenResponseIs(409);
+        await ThenTheRefusalGives("driverId", Driver4);
         ThenNothingCaused();
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | The row for chapter 1 has 45 specs, and "Numbers in use" and "Terminals" are replaced |
| `docs/state.md` | The first line under "Box" and good state 1 are replaced, the ledger gains a row at its end, one open item comes in for the two on a cab's terminal and on a lost answer, and Install a terminal goes from Handed off to Green |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Three slices are built in Fleet, Start a shift, Commission a cab and Onboard a driver, and their 20 specs pass. The chapter's other 24 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all five spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Four slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver and Install a terminal, and their 26 specs pass. The chapter's other 19 are pending. Box 2 finishes the chapter and models the ride. [The state page](docs/state.md) says where it stands today.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal and starts a shift over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
-| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 44 |
+| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 45 |
-- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
-- **Terminals.** A cab's own message installs its terminal, so the endpoint's check refuses a terminal that belongs to another cab. Two installs of one terminal at the same instant can both pass that check. A unique index on the snapshot's terminal can stop the second, but only after the call was answered. On Marten 10.6.0 alone, one terminal installed in two cabs at the same instant was saved for one cab and refused for the other with a `DocumentAlreadyExistsException`, in each of 25 rounds. It was not tried with Wolverine.
+- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. Both refusals give the id of the cab or driver that has the number, so an office that never got the answer to its first call sends it again. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
+- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
-Box 2: seven sessions, none spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, one spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-1. Install a terminal, green. Until then no shift starts outside the specs, since a start needs the cab's terminal.
+1. Install a terminal, green. Met on DATE: a shift can now start outside the specs.
+| 2 | 1 | DATE | The fourth slice, Install a terminal, built with its 6 specs green |
-| Whether a unique index on a cab's terminal holds in Fleet as it did on Marten alone, and what the cab does when two installs of one terminal clash. The one on its number holds | The handoff for Install a terminal |
-| How the office learns the id of a cab or a driver when the answer that carries it is lost. The same number sent again is refused, and no view shows a cab that has never been on shift, or any driver's id | The handoff for Install a terminal, which needs the cab's id |
+| How the office sees which terminal a cab has, which no view shows. So it can't see either that a cab ignored an install that was answered 202 | The handoff for See the cabs on shift |
-| 1, a cab's shift | Install a terminal | Handed off |
+| 1, a cab's shift | Install a terminal | Green |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 16 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/event-model/chapter-1.json
docs/handoffs/box-2-pass-1-report.md
docs/state.md
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
```

2. `sha256sum` over the 12 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
160c907ec3ca98bea6fff52da753ca138af0799dd2d3f68fe783190c06cd943b  src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs
2de25ff64221c11ed49ff124c8a991a48e2a327d46ac97b28846d139dcf09392  tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs
12265296abacb75f7c674a010cdc7b4ca8d5e9fb53dd83562d31db23d9a0b112  src/CritterCabs.Fleet/Program.cs
b5848a82cee1f74e7810a3ea45cf546ed587ba753bdc38244ae40a19148bac06  src/CritterCabs.Fleet/Features/CabShift/Cab.cs
39229c6070d1a7e1fc1e809386324417fc462a6bb8b37b6a93e79a43a85f84dd  src/CritterCabs.Fleet/Features/CabShift/CommissionCab.cs
3d16c606a59357615fd6da7cdb240fa6bab2d03614bbb23c22b628374da174d4  src/CritterCabs.Fleet/Features/CabShift/OnboardDriver.cs
ded95b09d1622620bec75b86db17ddd3572a86400ed5b2a4287ec4e2fe86555f  tests/CritterCabs.Fleet.Specs/CommissionCabSpecs.cs
9f032082f87e7742f593ea65e2271bb7693304285159dee188840fcae95e2670  tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
d021d7b35fb1f277ce9b8b98af83f5e2080d9f570f9d9610f54f62c07a8e1cde  tests/CritterCabs.Fleet.Specs/FleetSpec.cs
3fd8c27cea0043d278400ae243dce06e1cf35bf6b18a3df60b42c64c188dd703  tests/CritterCabs.Fleet.Specs/OnboardDriverSpecs.cs
070467207d9ac811d2050d183dd0ea302190e3cc04ad7fdd1af3ddae28c09d60  docs/event-model/chapter-1.json
83ed9643c63ed8709f01a1c5dcd6bb63071cc1b751b4fcda6ce834feb3c88fa2  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 53`, `failed: 0`, `succeeded: 34` and `skipped: 19`. The 34 are the 26 specs of the four slices, the audit, `CabNumbers`, and the two tests of `EveryEndpoint`, which run four times and twice. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, the text of all 6 specs under `InstallTerminal`, and that of `refuses a number that is in use` under `CommissionCab`, from the first file.
6. All 26 specs ran as steps and came out right. Names that two slices share are there twice. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  installs a cab s terminal OK
  onboards a driver OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  starts a shift OK
  starts the next shift OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-1.md --base BASE --against HEAD` exits 0. A line for each of the 12 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the fourth slice of this repo that runs, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 2's good state 1.
- Decided before this pass: "Each terminal is installed in one cab", "Installs are not put in order by sent time" and the five specs first modelled, under "Modelling chapter 1" in `docs/rulings/box-1.md`, and the rules for an endpoint on the cab, under "The first slice, Start a shift" there. Of the entries in `docs/rulings/box-2.md`, those marked as proposed are ruled by this freeze.
- **How it works.** As Start a shift does. The endpoint checks what is saved, answers a refusal in the same call, and otherwise sends the command to the cab and answers 202. The cab records `TerminalInstalled`, or nothing if it has that terminal already.
- **Two installs of one terminal at the same instant.** Both can pass the check. The unique index then fails the second cab's save, and `OnCommitFailed` on the cab ends its message there. Without that method the message is set aside as failed. The cab's copy in memory is thrown away, so its next message starts from what is saved.
- **The lost answer.** Fleet makes a cab's id, and only the answer to its commission held it. If that answer is lost, the office sends the same number again, and the refusal now gives the id. Drivers work the same way. This closes the open item that waited for this slice.
- **What is worth Erik's look.**
  - The office isn't told when a cab ignores an install that was answered 202, and no view shows which terminal a cab has. The edits make this an open item for See the cabs on shift. The only trace is in the log, where Marten writes about five errors for each clash.
  - Two cabs can't swap terminals without a third one, since a terminal leaves a cab only when another replaces it. That was so in the model already.
  - `OnCommitFailed` on the cab runs for all of its messages, so it can't name `InstallTerminal`. When it did, starts failed too, with a `HandlerClassMiddlewareMismatchException`, as Wolverine's docs say. A later unique index on the cab would be ignored in the same way.
  - A terminal id of all zeros is taken, as a cab's number 0 is.
- **A patch in place of appendices.** The changes to ten of the files are small, so they are shown as a patch. It makes this handoff shorter and shows what changes.
- **The canvas** has the sixth spec and the two notes since 2026-12-24. The thread that drafted this handoff put them there.
- Not in this pass: any other slice, a view of the cabs, Dispatch and gRPC, telemetry and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times, two runs side by side, since the unique index changes the store the specs share. Every run gave 34 passed, 19 skipped and none failed, in 11.6 to 12.9 seconds. Only the model's two notes on the refusals came after those runs, and the suite passed with them too.
  - With two copies of Fleet on one database, one terminal was sent to two cabs at the same instant, one call to each copy, in 25 rounds. Every round saved it for one cab. In 24 rounds both calls were answered 202, and in one the second was refused with 409. No message was set aside as failed, and each of the 25 cabs without a terminal took a new one afterwards.
  - Then a driver was onboarded, and a cab, its terminal and that driver, all made over HTTP, started a shift over HTTP.
  - Twenty faults were put into the code one at a time, such as the index left out or the id left out of a refusal. The specs and the tests caught all twenty.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **A gap in WolverineFx.Bobcat.Http, drafted outside the repo and not filed.** On 7.4.2, `ThenRefusedWithProblem` can't check a field that an endpoint adds to its problem answer. `With(x => x.Extensions["cabId"], ...)` throws an `ArgumentException`, "is not a member path". So `FleetSpec` has a step of its own, `ThenTheRefusalGives`.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 06:29 | `handoff-lint` | This handoff, as a draft, and the 12 files placed or patched from it in a clean clone | Nothing | No findings |
| 06:31 | `handoff-lint` | This handoff, after one sentence changed for Erik's two rulings | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no second service, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, no change to the board file beyond the patch, and none to the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors or HTTP endpoints, Marten's event streams or indexes, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Fleet/Features/CabShift/InstallTerminal.cs`

````csharp
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of InstallTerminal.
/// </summary>
public record InstallTerminal(Guid CabId, Guid TerminalId, DateTimeOffset SentAt);

/// <summary>
/// emitted by InstallTerminal.
/// </summary>
public record TerminalInstalled(Guid CabId, Guid TerminalId, DateTimeOffset InstalledAt);

/// <summary>
/// Checks an install against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class InstallTerminalEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, InstallTerminal command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (await session.LoadAsync<Cab>(cabId, token) is null) return Refused(404, "There is no such cab");

        var other = await session.Query<Cab>().FirstOrDefaultAsync(x => x.TerminalId == command.TerminalId && x.Id != cabId, token);
        return other is null
            ? WolverineContinue.NoProblems
            : Refused(409, $"This terminal is installed in cab {other.CabNumber}");
    }

    [WolverinePut("/cabs/{cabId}/terminal")]
    public static (Accepted, InstallTerminal) Put(InstallTerminal command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix B — `tests/CritterCabs.Fleet.Specs/InstallTerminalSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Install a terminal. The office installs a cab's terminal, so that no other cab can use it.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("InstallTerminal"), BobcatScenario]
[BobcatSlice(SliceType = typeof(InstallTerminal), Chapter = "Cab shift")]
public class InstallTerminalSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task installs_a_cab_s_terminal()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
    }

    [Test]
    public async Task replaces_a_cab_s_terminal()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE13, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new TerminalInstalled(Cab12, TerminalE13, Jan(1, 9, 5)));
    }

    [Test]
    public async Task refuses_a_terminal_that_belongs_to_another_cab()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE7, Jan(1, 9, 5)));

        ThenRefusedWith("This terminal is installed in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenHandled<InstallTerminal>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab99, TerminalE12, Jan(1, 9, 5)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_terminal_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenReceived(new InstallTerminal(Cab12, TerminalE7, Jan(1, 9, 5)));

        ThenHandled<InstallTerminal>();
        ThenNothingCaused();
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 1 — report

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
