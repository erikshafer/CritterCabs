# Box 2 · pass 3 — chapter 2, a ride, declared

*Drafted 2026-12-24 in a cloud thread, after the ride's model merged, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-3-declare-the-ride`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

**Declare chapter 2, a ride, in code, with its 134 specs pending.** The two board files become C# through the import, one for each service. Dispatch gets its project and its specs project. Chapter 1's C# gets the eight specs that came with the ride. No slice does anything new yet.

This pass is mechanical: every word is given or written by a command below, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the three commands below print `11`, `2` and `3`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
grep -c 'Include="Bobcat[^"]*" Version="1.5.2"' Directory.Packages.props
```

**Then place three files.** Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Make the folders with the first command, then place each file with the second, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
mkdir -p src/CritterCabs.Dispatch tests/CritterCabs.Dispatch.Specs
```

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-3.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj` | New: Dispatch, a library that references Marten, as Fleet began |
| B | `tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj` | New: Dispatch's specs project |
| C | `tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs` | New: Dispatch's audit, and the name of its Event Model |

**Then run the two imports,** once each. The first command installs critterstack in a temporary folder, outside the repo.

```sh
dotnet tool install critterstack --version 1.0.0 --tool-path /tmp/critterstack-1.0.0
```

```sh
/tmp/critterstack-1.0.0/critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out src/CritterCabs.Dispatch
/tmp/critterstack-1.0.0/critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out src/CritterCabs.Fleet
```

They write 11 files and 10, each time in a new folder `Features/CabRide`. These lines are expected:

- **The first** ends with `Model 'Dispatch': 9 slice(s), 60 bound specification(s).` It has two warnings that begin with `inferred:`, for `OfferTurnedDown` and `OfferLapsed`. Both guesses are right.
- **The second** ends with `Model 'Fleet': 9 slice(s), 74 bound specification(s).` It has four warnings `[type-declared-elsewhere]`, for `Cab`, `ShiftStarted`, `ZoneEntered` and `ShiftEnded`, since chapter 1 declares them. It also has seven warnings `[slice-removed-on-board]`, one for each slice of chapter 1. **Do not follow their advice to delete:** those slices are in chapter 1's board file.

**Then put back what the import loses.** Run the two commands once. The first takes out Windows line endings, if there are any. The second edits the two new `CabRideModel.cs` files:

- 39 specs that expect nothing to be recorded get their outcome, `NothingEmitted()`: 22 in Dispatch and 17 in Fleet.
- 11 events get the mark that says which field is their identity: 4 in Dispatch and 7 in Fleet.
- `CabCommissioned` gets its stream, `Cab`, in the 78 Givens that name it, all in Fleet.
- "Refuses a ride with no address" gets its empty address.

```sh
sed -i 's/\r$//' src/CritterCabs.*/Features/CabRide/*.cs
sed -i '/Note = ".*\(records nothing\|Nothing is recorded\)/,/Act = /{
/Act = /a\
                Outcomes =\
                [\
                    SpecificationOutcomeDescriptor.NothingEmitted(),\
                ],
}
/model\.Shape</{n;s/OfType<Guid>()$/OfType<Guid>().Identity()/}
/GivenEventDescriptor("CabCommissioned")/s/ },$/, Stream = "Cab" },/
/refuses a ride with no address/,/Act = /s/\["zone"\] = "Harbour" }/["zone"] = "Harbour", ["address"] = "" }/' src/CritterCabs.*/Features/CabRide/CabRideModel.cs
```

**Then write the 18 files of pending specs,** 9 for each service. The script below reads them out of the two board files. The first command takes it from this file into a temporary folder, outside the repo, and the second runs it. It prints nothing.

```sh
mkdir -p /tmp/ride && awk '/^```script/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-3.md > /tmp/ride/pending-specs.cs
dotnet run /tmp/ride/pending-specs.cs
```

```script
// Writes chapter 2's pending specs from its two board files, one file for each slice. Run at the repo root.
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

string[] beforeTheAct = ["The clock says", "Fleet recorded", "Fleet refused"];
string[] withTheAct = ["Dispatch names", "Fleet finds", "It names", "The message reaches", "The office takes"];

foreach (var service in new[] { "Dispatch", "Fleet" })
{
    using var board = JsonDocument.Parse(File.ReadAllText($"docs/event-model/chapter-2-{service.ToLowerInvariant()}.json"));
    var folder = Directory.CreateDirectory($"tests/CritterCabs.{service}.Specs").FullName;

    foreach (var slice in List(board.RootElement, "slices"))
    {
        var name = Text(List(slice, "commands").Concat(List(slice, "readmodels")).First(), "title");
        var about = Wrap($"{Text(slice, "title")}. {Text(slice, "description")}");
        var specs = List(slice, "specifications").Select(spec =>
            $"    [Test]\n    public void {MethodName(Text(spec, "title"))}()\n    {{\n"
            + string.Concat(Steps(spec).Select(step => $"        // {step}\n"))
            + "        throw new NotImplementedException(\"Pending: declared before the behaviour it describes.\");\n    }\n");

        File.WriteAllText(Path.Combine(folder, $"{name}Specs.cs"), $$"""
            using Bobcat;
            using Bobcat.TUnit;
            using CritterCabs.{{service}}.CabRide;

            namespace CritterCabs.{{service}}.Specs;

            {{about}}
            [BobcatFeature("{{name}}"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
            [BobcatSlice(SliceType = typeof({{name}}), Chapter = "Cab ride")]
            public class {{name}}Specs
            {

            """.ReplaceLineEndings("\n") + string.Join("\n", specs) + "}\n");
    }
}

// A spec's note holds what no event or command says. Each of its sentences becomes a step too
static string Lower(string note) => Regex.IsMatch(note, "^(Dispatch|Fleet)") ? note : char.ToLowerInvariant(note[0]) + note[1..];

IEnumerable<string> Steps(JsonElement spec)
{
    var notes = Text(spec, "contextNote").Split(". ", StringSplitOptions.RemoveEmptyEntries).ToList();
    var question = notes.Where(x => x.StartsWith("Dispatch asks for")).ToList();
    var before = notes.Where(x => beforeTheAct.Any(x.StartsWith)).ToList();
    var with = notes.Where(x => withTheAct.Any(x.StartsWith)).ToList();
    var after = notes.Except([.. question, .. before, .. with]);

    var given = List(spec, "given").Select(Said).Concat(before.Select(Lower)).DefaultIfEmpty("nothing");
    var when = List(spec, "when").Select(Said).Concat(question).Concat(with.Select(Lower));
    var then = List(spec, "then").SelectMany(Expected).Concat(after.Select(Lower));
    return Group("Given", given).Concat(Group("When", when)).Concat(Group("Then", then));
}

static IEnumerable<string> Group(string word, IEnumerable<string> steps) => steps.Select((step, i) => $"{(i == 0 ? word : "And")} {step}");

static IEnumerable<string> Expected(JsonElement then) => Text(then, "type") switch
{
    "SPEC_ERROR" => [$"it is refused: \"{Text(then, "title")}\"", "nothing is recorded"],
    _ when List(then, "fields").Count == 0 => [$"{Text(then, "title")} has no row"],
    _ => [Said(then)],
};

static string Said(JsonElement thing)
{
    var fields = List(thing, "fields").ToDictionary(x => Text(x, "name"), x => Text(x, "example"));
    return $"{Text(thing, "title")}: {string.Join(", ", fields.Where(x => !Twice(x.Key)).Select(x => Field(x.Key, x.Value)))}";

    // An example has a cab's or a driver's id and number, and the number is enough
    bool Twice(string field) => field.EndsWith("Number") && fields.ContainsKey(field.Replace("Number", "Id"));
}

static string Field(string name, string value) => name switch
{
    "cabId" or "driverId" or "shiftId" => $"{name[..^2]} {value[^3..].TrimStart('0', 'c', 'd')}",
    "offerId" or "rideId" => $"{name[..^2]} {value[^3..].TrimStart('0')}",
    "cabNumber" => $"cab {value}",
    "driverNumber" => $"driver {value}",
    "status" or "notice" => $"{name} {value}",
    "address" when value == "" => "no address",
    "turnedDownBy" => $"by {value}",
    "sentAt" => $"sent {Time(value)}",
    "offeredAt" => $"offered {Time(value)}",
    "holdsUntil" => $"holds until {Time(value)}",
    "waitingSince" => $"waiting since {Time(value)}",
    _ => value.StartsWith("2027-") ? Time(value) : value,
};

static string Time(string value)
{
    var time = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    return time.ToString(time.Second == 0 ? "MMM d, HH:mm" : "MMM d, HH:mm:ss", CultureInfo.InvariantCulture);
}

static string MethodName(string title) => Regex.Replace(title.ToLowerInvariant(), "[^a-z0-9]+", "_");

static string Wrap(string text) => "// " + Regex.Replace(text, "(.{1,115})( |$)", "$1\n// ").TrimEnd('/', ' ', '\n');

static List<JsonElement> List(JsonElement parent, string name) =>
    parent.TryGetProperty(name, out var list) ? [.. list.EnumerateArray()] : [];

static string Text(JsonElement parent, string name) => parent.TryGetProperty(name, out var text) ? text.GetString()! : "";
```

**Then patch six files.** The command below takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-2-pass-3.md | git apply
```

| File | Change |
|---|---|
| `CritterCabs.slnx` | Both new projects |
| `CabOnShift.cs` | The view's status and ride id |
| `CabShiftModel.cs` | The view's two fields and the four events it now reads too, and chapter 1's eight new specs |
| `CabOnShiftSpecs.cs` | Four new pending specs, and the status in the two that were there and show a row |
| `EndShiftSpecs.cs` | Four new pending specs |
| `EventModelAudit.cs`, in Fleet's specs | The audit covers both chapters |

```patch
diff --git a/CritterCabs.slnx b/CritterCabs.slnx
index 9262674..b53f2d5 100644
--- a/CritterCabs.slnx
+++ b/CritterCabs.slnx
@@ -2,2 +2,3 @@
   <Folder Name="/src/">
+    <Project Path="src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
     <Project Path="src/CritterCabs.Fleet/CritterCabs.Fleet.csproj" />
@@ -5,2 +6,3 @@
   <Folder Name="/tests/">
+    <Project Path="tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj" />
     <Project Path="tests/CritterCabs.Fleet.Specs/CritterCabs.Fleet.Specs.csproj" />
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs b/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
index 60d3466..af538f2 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
@@ -13,2 +13,2 @@ namespace CritterCabs.Fleet.CabShift;
 /// </summary>
-public record CabOnShift(Guid CabId, int CabNumber, Guid ShiftId, int DriverNumber, string Zone, DateTimeOffset Since);
+public record CabOnShift(Guid CabId, int CabNumber, Guid ShiftId, int DriverNumber, string Zone, DateTimeOffset Since, string Status, Guid RideId);
diff --git a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
index e780ea2..dfbc417 100644
--- a/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
+++ b/src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
@@ -8,3 +8,3 @@ using System.Collections.Generic;
 using JasperFx.Events.EventModeling;
-using CritterCabs.Fleet;
+using CritterCabs.Fleet.CabRide;
 
@@ -528,3 +528,3 @@ public class CabShiftModel : EventModelDefinition
         // From chapter 'See the cabs on shift', actor ''.
-        // The office sees every cab at work now.
+        // The office sees every cab at work now, and which of them are free.
         model.View<CabOnShift>()
@@ -532,2 +532,6 @@ public class CabShiftModel : EventModelDefinition
             .On<ZoneEntered>()
+            .On<OfferAccepted>()
+            .On<CustomerPickedUp>()
+            .On<CustomerDroppedOff>()
+            .On<CabReleased>()
             .On<ShiftEnded>()
@@ -546,3 +550,3 @@ public class CabShiftModel : EventModelDefinition
                 [
-                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Rows, SpecificationMatchMode.Exact) with { Rows = [new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverNumber"] = "9", ["zone"] = "Station", ["since"] = "2027-01-04T06:00:00Z" }] },
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Rows, SpecificationMatchMode.Exact) with { Rows = [new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-0000000000c7", ["cabNumber"] = "7", ["shiftId"] = "01a2df3f-5740-7000-8000-000000000003", ["driverNumber"] = "9", ["zone"] = "Station", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }] },
                 ],
@@ -560,3 +564,3 @@ public class CabShiftModel : EventModelDefinition
                 [
-                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Old Town", ["since"] = "2027-01-04T06:00:00Z" }),
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Old Town", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
                 ],
@@ -577,3 +581,71 @@ public class CabShiftModel : EventModelDefinition
             })
-            .Describe("The office sees every cab at work now.");
+            .LinksToSpecification("CabOnShift/shows a cab with a ride", new SpecificationBody
+            {
+                Note = "The office takes the ride id from here, to cancel the ride or to record its drop-off",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "On the way", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows a customer on board", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "On board", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows a cab as free again after the drop off", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
+                ],
+            })
+            .LinksToSpecification("CabOnShift/shows a cab as free again when it lost its ride", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("DriverOnboarded") { Values = new Dictionary<string, string> { ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["onboardedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Driver" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CabReleased") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["releasedAt"] = "2027-01-04T08:04:00Z" }, Stream = "Cab" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("CabOnShift", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverNumber"] = "4", ["zone"] = "Harbour", ["since"] = "2027-01-04T06:00:00Z", ["status"] = "Free" }),
+                ],
+            })
+            .Describe("The office sees every cab at work now, and which of them are free.");
 
@@ -677,2 +749,66 @@ public class CabShiftModel : EventModelDefinition
             })
+            .LinksToSpecification("EndShift/refuses an end while the cab has a ride", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:30Z", ["offeredAt"] = "2027-01-04T17:59:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T17:59:10Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("Cab 12 has a ride"),
+                ],
+            })
+            .LinksToSpecification("EndShift/ends the shift once the ride is over", new SpecificationBody
+            {
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T08:00:30Z", ["offeredAt"] = "2027-01-04T08:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T08:00:10Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("RideConfirmed") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["address"] = "1 Quay Street", ["confirmedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerPickedUp") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["pickedUpAt"] = "2027-01-04T08:10:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("CustomerDroppedOff") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["droppedOffAt"] = "2027-01-04T08:25:00Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
+            .LinksToSpecification("EndShift/ends the shift while an offer is open", new SpecificationBody
+            {
+                Note = "The offer lapses in Dispatch",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T18:00:20Z", ["offeredAt"] = "2027-01-04T17:59:50Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/cabs/{cabId}/shifts/{shiftId}/end", "EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }, new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.EventEmitted("ShiftEnded", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["endedAt"] = "2027-01-04T18:00:00Z" }) with { Stream = "Cab" },
+                ],
+            })
+            .LinksToSpecification("EndShift/ignores an end that got past the check", new SpecificationBody
+            {
+                Note = "The driver accepted a ride after the check. The message reaches the cab itself. The cab handles it and records nothing, and it is no refusal",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("CabCommissioned") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["commissionedAt"] = "2027-01-01T09:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("ShiftStarted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["driverId"] = "01a2d07a-3680-7000-8000-0000000000d4", ["driverNumber"] = "4", ["zone"] = "Harbour", ["startedAt"] = "2027-01-04T06:00:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferReceived") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["holdsUntil"] = "2027-01-04T17:59:30Z", ["offeredAt"] = "2027-01-04T17:59:00Z" }, Stream = "Cab" },
+                    new GivenEventDescriptor("OfferAccepted") { Values = new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["acceptedAt"] = "2027-01-04T17:59:10Z" }, Stream = "Cab" },
+                ],
+                Act = SpecificationActDescriptor.MessageReceived("EndShift", new Dictionary<string, string> { ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["shiftId"] = "01a2df48-7f00-7000-8000-000000000001", ["sentAt"] = "2027-01-04T18:00:00Z" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.NothingEmitted(),
+                ],
+            })
             .Describe("The driver brings the cab back.");
@@ -760,3 +896,5 @@ public class CabShiftModel : EventModelDefinition
             .Field("Zone").OfType<string>()
-            .Field("Since").OfType<DateTimeOffset>();
+            .Field("Since").OfType<DateTimeOffset>()
+            .Field("Status").OfType<string>()
+            .Field("RideId").OfType<Guid>();
     }
diff --git a/tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs b/tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
index 4590bd3..7232b28 100644
--- a/tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
@@ -6,3 +6,3 @@ namespace CritterCabs.Fleet.Specs;
 
-// See the cabs on shift. The office sees every cab at work now.
+// See the cabs on shift. The office sees every cab at work now, and which of them are free.
 [BobcatFeature("CabOnShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
@@ -20,4 +20,4 @@ public class CabOnShiftSpecs
         // And ShiftStarted: cab 7, shift 3, driver 9, Station, Jan 4, 06:00
-        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00
-        // And CabOnShift: cab 7, shift 3, driver 9, Station, since Jan 4, 06:00
+        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
+        // And CabOnShift: cab 7, shift 3, driver 9, Station, since Jan 4, 06:00, status Free
         // And no other row
@@ -33,3 +33,3 @@ public class CabOnShiftSpecs
         // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
-        // Then CabOnShift: cab 12, shift 1, driver 4, Old Town, since Jan 4, 06:00
+        // Then CabOnShift: cab 12, shift 1, driver 4, Old Town, since Jan 4, 06:00, status Free
         throw new NotImplementedException("Pending: declared before the behaviour it describes.");
@@ -47,2 +47,58 @@ public class CabOnShiftSpecs
     }
+
+    [Test]
+    public void shows_a_cab_with_a_ride()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And DriverOnboarded: driver 4, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
+        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status On the way, ride a1
+        // And the office takes the ride id from here, to cancel the ride or to record its drop-off
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void shows_a_customer_on_board()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And DriverOnboarded: driver 4, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
+        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
+        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
+        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status On board, ride a1
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void shows_a_cab_as_free_again_after_the_drop_off()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And DriverOnboarded: driver 4, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
+        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
+        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
+        // And CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
+        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void shows_a_cab_as_free_again_when_it_lost_its_ride()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And DriverOnboarded: driver 4, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
+        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
+        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
+        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
index 5297265..514d1c6 100644
--- a/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
+++ b/tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
@@ -87,2 +87,56 @@ public class EndShiftSpecs
     }
+
+    [Test]
+    public void refuses_an_end_while_the_cab_has_a_ride()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 17:59:30, offered Jan 4, 17:59
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 17:59:10
+        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
+        // Then it is refused: "Cab 12 has a ride"
+        // And nothing is recorded
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void ends_the_shift_once_the_ride_is_over()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
+        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
+        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
+        // And CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
+        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
+        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void ends_the_shift_while_an_offer_is_open()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 18:00:20, offered Jan 4, 17:59:50
+        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
+        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
+        // And the offer lapses in Dispatch
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
+
+    [Test]
+    public void ignores_an_end_that_got_past_the_check()
+    {
+        // Given CabCommissioned: cab 12, Jan 1, 09:00
+        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
+        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 17:59:30, offered Jan 4, 17:59
+        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 17:59:10
+        // And the driver accepted the ride after the check
+        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
+        // And the message reaches the cab itself
+        // Then the cab handles it and records nothing, and it is no refusal
+        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
+    }
 }
diff --git a/tests/CritterCabs.Fleet.Specs/EventModelAudit.cs b/tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
index 38afa3f..1eb620e 100644
--- a/tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
+++ b/tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
@@ -1,2 +1,3 @@
 using Bobcat;
+using CritterCabs.Fleet.CabRide;
 using CritterCabs.Fleet.CabShift;
@@ -17,2 +18,3 @@ public class EventModelAudit
         new CabShiftModel().Configure(model);
+        new CabRideModel().Configure(model);
 
```

Commit all that, in one commit or more.

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-25`. If that day is 2026-12-24, the ledger's `2026-12-24 to DATE` is just `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands" and "What to expect", and the row for `src` under "Where things are", are replaced |
| `docs/event-model/README.md` | The finding under "The import" is replaced. Under "Chapter 2", the two commands, the line after them and two points are replaced, and one point comes in |
| `docs/state.md` | The first line under "Box" and good state 3 are replaced, the ledger gains a row at its end, the open item on chapter 1's eight new specs goes, and the ride's 18 slices go from Modelled to Declared |

```diff
-- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 10 in code are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and not yet declared. Box 2 finishes chapter 1 and declares the ride. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. So far it is one service, Fleet, reached over HTTP, and no ride can be asked for yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** box 1, the first timebox, is closed, and [its retrospective](docs/retros/box-1.md) says what it cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. Five slices are built in Fleet, Start a shift, Commission a cab, Onboard a driver, Install a terminal and Enter a zone, and their 35 specs pass. The chapter's other 18 are pending. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. Box 2 finishes chapter 1 next. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. So far one service runs, Fleet, reached over HTTP. The other, Dispatch, is only declared, so no ride can be asked for yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: for now Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's commands, events and view, and its Event Model as C# |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift and takes a cab's position over HTTP. It also holds the rest of chapter 1's and its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
-- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift.
+- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.
-critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out <folder>
-critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out <folder>
+critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out src/CritterCabs.Dispatch
+critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out src/CritterCabs.Fleet
-Both were tried on 2026-12-24 with critterstack 1.0.0. They gave nine slices and 60 specs, and nine slices and 74. The C# of each compiled against Marten 10.7.0. The first prints two lines to check, that `OfferTurnedDown` and `OfferLapsed` are on the ride's stream, and both guesses are right.
+Both were tried on 2026-12-24 with critterstack 1.0.0. They gave nine slices and 60 specs, and nine slices and 74. The C# of each compiled against Marten 10.7.0. The first prints two lines to check, that `OfferTurnedDown` and `OfferLapsed` are on the ride's stream, and both guesses are right. The C# is in the repo since box 2's pass 3, and is edited by hand from then on.
-- Fleet's import writes `Cab.cs`, `ShiftStarted.cs`, `ZoneEntered.cs` and `ShiftEnded.cs` again, since its specs start from chapter 1's events. The ones in `Features/CabShift` stay, and these four go.
-- Chapter 1's eight new specs go into its C# by hand, with the view's two new fields. An import of the changed file guesses that End a shift works on two streams that don't exist, `Offer` and `Ride`.
+- Fleet's import needs `Cab`, `ShiftStarted`, `ZoneEntered` and `ShiftEnded`, since its specs start from chapter 1's events. With `src/CritterCabs.Fleet` as `--out` it finds the ones in `Features/CabShift`, uses them and says so. With an empty folder it writes them again.
+- **What the import loses,** and pass 3 put back: the 39 outcomes of this chapter's specs that expect nothing to be recorded, the mark of 11 events' own id as their identity, the stream of `CabCommissioned` in 78 Givens, and the empty address in "Refuses a ride with no address".
+- Chapter 1's eight new specs went into its C# by hand, with the view's two new fields. An import of the changed file into the same folder leaves the eight out without a word. It also guesses that End a shift works on two streams that don't exist, `Offer` and `Ride`.
-Box 2: seven sessions, two spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
+Box 2: seven sessions, three spent. Deliverable: chapter 1, a cab's shift, finished with every slice's specs green, and the ride modelled and declared in code.
-3. The ride modelled on the canvas and declared in code, with its specs pending. It comes before the next two, since it says when a cab is free and what an end does during a ride.
+3. The ride modelled on the canvas and declared in code, with its specs pending. Met on DATE, with 18 slices and 134 specs. It comes before the next two, since it says when a cab is free and what an end does during a ride.
+| 2 | 3 | 2026-12-24 to DATE | The ride modelled in 18 slices, and declared in code with its 134 specs pending |
-| Chapter 1's eight new specs, and the status and the ride id in its view of cabs on shift. They are in the board file and not in the C#, so See the cabs on shift and End a shift are declared without them | The handoff that declares the ride |
-| 2, a ride | Request a ride, in Dispatch | Modelled |
-| 2, a ride | Find a free cab, in Fleet | Modelled |
-| 2, a ride | Offer the ride to a cab, in Dispatch | Modelled |
-| 2, a ride | Put the offer to the cab, in Fleet | Modelled |
-| 2, a ride | See the terminal, in Fleet | Modelled |
-| 2, a ride | Accept an offer, in Fleet | Modelled |
-| 2, a ride | Assign the ride, in Dispatch | Modelled |
-| 2, a ride | Confirm the ride to the cab, in Fleet | Modelled |
-| 2, a ride | Decline an offer, in Fleet | Modelled |
-| 2, a ride | Take a cab's no, in Dispatch | Modelled |
-| 2, a ride | Let an offer lapse, in Dispatch | Modelled |
-| 2, a ride | Pick the customer up, in Fleet | Modelled |
-| 2, a ride | Record the pick-up, in Dispatch | Modelled |
-| 2, a ride | Drop the customer off, in Fleet | Modelled |
-| 2, a ride | Record the drop-off, in Dispatch | Modelled |
-| 2, a ride | Cancel a ride, in Dispatch | Modelled |
-| 2, a ride | Release a cab, in Fleet | Modelled |
-| 2, a ride | See a ride, in Dispatch | Modelled |
+| 2, a ride | Request a ride, in Dispatch | Declared |
+| 2, a ride | Find a free cab, in Fleet | Declared |
+| 2, a ride | Offer the ride to a cab, in Dispatch | Declared |
+| 2, a ride | Put the offer to the cab, in Fleet | Declared |
+| 2, a ride | See the terminal, in Fleet | Declared |
+| 2, a ride | Accept an offer, in Fleet | Declared |
+| 2, a ride | Assign the ride, in Dispatch | Declared |
+| 2, a ride | Confirm the ride to the cab, in Fleet | Declared |
+| 2, a ride | Decline an offer, in Fleet | Declared |
+| 2, a ride | Take a cab's no, in Dispatch | Declared |
+| 2, a ride | Let an offer lapse, in Dispatch | Declared |
+| 2, a ride | Pick the customer up, in Fleet | Declared |
+| 2, a ride | Record the pick-up, in Dispatch | Declared |
+| 2, a ride | Drop the customer off, in Fleet | Declared |
+| 2, a ride | Record the drop-off, in Dispatch | Declared |
+| 2, a ride | Cancel a ride, in Dispatch | Declared |
+| 2, a ride | Release a cab, in Fleet | Declared |
+| 2, a ride | See a ride, in Dispatch | Declared |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 52 paths, and nothing else:

```text
CritterCabs.slnx
README.md
docs/event-model/README.md
docs/handoffs/box-2-pass-3-report.md
docs/state.md
src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
src/CritterCabs.Dispatch/Features/CabRide/LapseOffer.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
```

2. `sha256sum` over the 48 files below prints exactly these hashes. The first 3 are the appendices, the next 21 are what the imports and the two commands after them leave, the next 18 are what the script writes, and the last 6 are patched. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference is a stop, not a fix by hand.

```text
03922f85f6a3733a7676d57ca49c9351831c7c10f52d01578a3f97a2ce918ae5  src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
773bd34f1540de3d33c2b857f3accdcc179d5129c7d4d97dfbd0071ab55c2316  tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
e33ca1d5219c6ef34533aacca505450baf5c75ce3eaf4063f6ca6af9d18fe9b7  tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs
2c9f7561c2c9337b9e72815aa1812b488b72f1d82254cbc906925a1e21ef0734  src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
b57bffa3b1e1eb3337fde7976f8274f2b67a889e5bc08ff72976dbaff17c20aa  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
fa4782a4c4e1d2bffca2c79cb4722f74c47408e24c34f250acdbc53b43540ed3  src/CritterCabs.Dispatch/Features/CabRide/CancelRide.cs
3d46e03460b72bf22284b0f3438e83a41a807ddaeec0b3b6f1fe6034795f0400  src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
aa58c0aaee37862e5afb197cbea7979f6f4a1e88b68f8a069cfe2416c7bffd46  src/CritterCabs.Dispatch/Features/CabRide/LapseOffer.cs
b7ee08e1382f89690225412459e3ff7513c6c0cad04894b01939aa7bc914a616  src/CritterCabs.Dispatch/Features/CabRide/RecordDropOff.cs
9242f843e32b2ed71097196c410f46154487b6d00c49e75f87a06d4e7e36c190  src/CritterCabs.Dispatch/Features/CabRide/RecordPickUp.cs
e80aaf0252dff2a095d00bc942a107342ffce932bec7b5b96785fa83747b6362  src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
757efae7d17a8a4289dc6fba6f148c4c60f8f746bb6bcb0ff42cb7d58e61d006  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
51760ab1bba67ee4a950cb401052df7b7fbf0b507e9104b9c537ef2612b32040  src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
d811c73e8116d8796ae1fd0710b9f420119ac1fea36d3d783b0a58ce69be91a3  src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
6c310dd9266616e2de4cba816502dd273eb233cc5e5626ca954882b0c1b42bb8  src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
f06ed8eca784ba852882f6095caadca5f77e0baf0bb7d8bdc83524d4088274bc  src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
798aee067c0035a40d389768bb1561fba23849d4cabcfb3e08caf418ad7eb815  src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
6e21b64b8cf86c39bc964c39184cd8cd9fa7038b903ff0b9af439260d67d09a0  src/CritterCabs.Fleet/Features/CabRide/DeclineOffer.cs
c179e3cf074f787466e5a67d359fdc54e70fac631935b974388100ac9084f3ff  src/CritterCabs.Fleet/Features/CabRide/DropOffCustomer.cs
ccab05a46d399ba77ae186ff7a95dda1787665ca95ceeb588e35ac9129a66b95  src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
7d5bd4e0e702758b6fede9d7c677e5b43419d47bd9568bb2673cedf999e53f9d  src/CritterCabs.Fleet/Features/CabRide/PickUpCustomer.cs
a0cfbc4a4a1403716e6f3b176171b0494aec3ee98101f14bb19e367e2cd7cf4a  src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
b41e58cf7a2c30faa1332b01b6492e06d3659a82c3401faf2b41fc05e8028402  src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
931cb7a1753348c5152af4c996ad304e4f04343965833566ab7033c0b70195f0  src/CritterCabs.Fleet/Features/CabRide/TerminalScreen.cs
fd722eb6b64181672d3bd40e1134210efc529d665ac4ec074b0cfdde3bd934df  tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
797ed7ca1508fa1d3ddd01f423f9a5e0cb2d13aa0b3be5df2baa6236bd585567  tests/CritterCabs.Dispatch.Specs/CancelRideSpecs.cs
f6935091315c682be1e41215efd207ddc44180c9b1632911e7ebc559552cd420  tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
d2f6c613c5b8bcda327308c9a93823c1a409c8542889e5c2288c8a8e252afc20  tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
bcaa773bf2d78db0c57ffc1fbe0452f4c62f097fdb5d9696ef5e43c34082ac40  tests/CritterCabs.Dispatch.Specs/RecordDropOffSpecs.cs
35125b45783c3e0a531c2b67e9964f742bf18e9fc3117b9fd7b2d03a10fa04bd  tests/CritterCabs.Dispatch.Specs/RecordPickUpSpecs.cs
d3271df86f5c277277ba075737214d0b3ac76cee2a01dd61b97bbb02ee8757be  tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
1c54080c6d764f8dae7d976c4857ba1d086db8923553bfaac87fa5d6cb78256f  tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
554fc70994da8f8735434c710d8c82f21021cb442e382f44cfdb9f9469b0d85b  tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
4e2f2412b16c0b3950f08e1e5670596311b27eacf66a6d65b65cb57240c2cabc  tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
a5936012bdd0d8ba2ecc04f832cb932f94d49b3c094003eeb4838ad5ae0339f6  tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
974200c285b19033a3dd91f0d01be62f1ed031e6ce92cc934dca173d9f01dafe  tests/CritterCabs.Fleet.Specs/DeclineOfferSpecs.cs
a7fa4edf5b93a9b3298f12f63ee46fddde093dfd9adfc8535c15ae2b595c5a19  tests/CritterCabs.Fleet.Specs/DropOffCustomerSpecs.cs
f2e8d1e2de4c2ec4e9e2c7f9319db24e1f47dee2a5e8e49f1cd3b0812375dc93  tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
95e85283d8ac7dd3ef57e4c735e350d0717fb3fcf11bc731baa52d47b68ec658  tests/CritterCabs.Fleet.Specs/PickUpCustomerSpecs.cs
1951911de2c81a813fab32421ab9600daccc0fbdcaaafd39feaacf6cba7378c2  tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
6f5caf0ab071d31542f2d8047edc5605e8c8117043e852efc6525ac9b6391b57  tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
edbec36c11e870065545cccb736abbb117adacd21b98180d48a3bf065cf9a5fd  tests/CritterCabs.Fleet.Specs/TerminalScreenSpecs.cs
ae0c2d64c1e75c1ede7f3af2e0ef31e099c40a7f04c8a510cedaf2e8f6948d93  CritterCabs.slnx
54b8602f2318f6d7f926e659c1905ddd60f7e6a65f5b91afd1b0c620e6b7596e  src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
f0ea134144a1e8ab0bbbb8d90ae5a4e4b7b0f7a062bd2bd43afbb1a75c751430  src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs
344f056157d626188e1163bc6fa4fb8d7e966ed53572f2d960d46fa621a28ed6  tests/CritterCabs.Fleet.Specs/CabOnShiftSpecs.cs
f2e79aaf3c82cdb3ddccd1f92536ae37b12b0a15ae282204b59dc45fc6c70885  tests/CritterCabs.Fleet.Specs/EndShiftSpecs.cs
f65dd7432c49960aed393a4f62a6f113df754f7de9b095fa89dbece5a2d94adc  tests/CritterCabs.Fleet.Specs/EventModelAudit.cs
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 199`, `failed: 0`, `succeeded: 47` and `skipped: 152`. The 47 are the 46 from before this pass and Dispatch's audit. The 152 are the pending specs: 134 of chapter 2 and 18 of chapter 1. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, the text of the specs under `RequestRide` and `ConfirmRide` from the first file, and what `grep -c 'acceptance spec, not yet passing: System.NotImplementedException' <the second file>` prints, which is `152`.
6. Two things hold:
   - Every spec in the three models has an outcome. For each command below, the three counts are for Dispatch, and for chapters 2 and 1 in Fleet, in that order. They are 60, 74 and 53 for the first two commands, and 22, 17 and 12 for the third.

```sh
grep -c 'LinksToSpecification' src/*/Features/*/Cab*Model.cs
grep -c 'Outcomes =' src/*/Features/*/Cab*Model.cs
grep -c 'NothingEmitted()' src/*/Features/*/Cab*Model.cs
```

   - The 35 specs that passed before still pass. With `SPECS` the first file of check 5, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
  does not start an ended shift again OK
  does nothing the second time OK
  does nothing the second time OK
  does nothing the second time OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  onboards a driver OK
  records a new zone OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a cab fleet does not know OK
  refuses a driver fleet does not know OK
  refuses a driver who is on shift in another cab OK
  refuses a number that is in use OK
  refuses a number that is in use OK
  refuses a second shift while one is open OK
  refuses a shift the cab never had OK
  refuses a terminal fleet does not know OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that belongs to another cab OK
  refuses a terminal that was replaced OK
  refuses a time too far ahead OK
  refuses a time too far ahead OK
  refuses a zone fleet does not know OK
  refuses a zone fleet does not know OK
  refuses the second of two at the same instant OK
  refuses the second of two at the same instant OK
  replaces a cab s terminal OK
  starts a shift OK
  starts the next shift OK
```

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-2-pass-3.md --base BASE --against HEAD` exits 0. A line for each of the 48 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
10. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
11. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing chapter 2 in code for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch, the edits or what the imports and the script write, and do not make a pending spec pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it ends box 2's good state 3. The ride was modelled in the same session.
- Decided before this pass: the ride's model, under "Modelling the ride" in `docs/rulings/box-2.md`, and that the 12 specs on an unknown cab or ride stay, under "Declaring the ride" there. The other entries under "Declaring the ride" are ruled by this freeze.
- **What a pending spec is here.** An acceptance spec: it runs, throws, and is reported as skipped, so the build stays green. Its Given, When and Then are comments, which Bobcat reads and prints as steps. The ids are cut to their last digits, so offer `f1` is the one whose id ends in `f1`. A slice's own handoff turns them into real steps.
- **What the audit is for.** Bobcat matches a spec to the model by its name and slice, and says nothing by itself when they drift apart. Each service has an audit that does. It doesn't compare the values.
- **Dispatch does not run yet.** It is a library with commands, events, one view and its Event Model. It gets its host and its database with its first slice.
- **Messages that got past the check.** Five of the new specs send their message to the cab itself: "Ignores an offer", "a yes", "a no", "a pick-up" and "an end that got past the check". Their act is `MessageReceived`, and not an HTTP request. This handoff's pull request changed the board files for that.
- **What is worth knowing for the slices to come.**
  - The view of cabs on shift has a ride id that a free cab does not have. So does the terminal's screen, and a ride has no cab before it is assigned. The C# declares all of these as fields that always have a value. Whether they can be empty is for each slice's own handoff.
  - Chapter 1's board file is not imported again. An import into the folder leaves the eight new specs out and does not say so.
- **The names on the canvas** were compared with the three board files on 2026-12-24. All 187 match, after four texts of chapter 1 on the canvas were changed to the board file's words. No meaning changed.
- Not in this pass: any handler, endpoint, actor, saga, projection or host; gRPC, `.proto` files, Aspire and CritterWatch, which come with the first gRPC slice; a pin; the CI workflow, which builds the whole solution already.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux:
  - The C# was compared with the three board files by a separate script: 187 specs, with every field and value in their Givens, acts and outcomes. So were the comments of the 152 pending specs.
  - With one spec renamed, one class bound to the wrong slice, or chapter 2 left out of Fleet's audit, the audits failed and named the specs.
  - This handoff was carried out as written, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay.** WolverineFx 7.4.3 came out on NuGet on 2026-12-24. This pass stays on 7.4.2, which every spec and spike was last run on. The other pins named above are the newest, and critterstack 1.0.0 is too.
- **Findings on Bobcat's import, not filed.** It drops an example value that is empty. It leaves out new specs of a slice that is in the code already, and does not say so. It gives no stream to an event that the board file does not declare. Two were known before: it drops the outcome of a spec that expects nothing, and the identity marks of some fields.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 17:46 | `handoff-lint` | This handoff, as a draft, and the 48 files made from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No handler, no endpoint, no `Program.cs` for Dispatch, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board files, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Event Modeling, its import, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- critterstack and the script run from their temporary folders. If another version of critterstack is on Erik's PC, leave it as it is.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if an import gives other numbers than 9 and 60, or 9 and 74, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop. The specs that are green already need it.

---

## Appendix A — `src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Marten" />
  </ItemGroup>

</Project>
````

---

## Appendix B — `tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj`

````xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
    <PackageReference Include="Bobcat.TUnit" />
    <PackageReference Include="TUnit" />
    <PackageReference Include="WolverineFx.Bobcat" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="../../src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj" />
  </ItemGroup>

</Project>
````

---

## Appendix C — `tests/CritterCabs.Dispatch.Specs/EventModelAudit.cs`

````csharp
using Bobcat;
using CritterCabs.Dispatch.CabRide;
using JasperFx.Events.EventModeling;

[assembly: EventModelName("Dispatch")]

namespace CritterCabs.Dispatch.Specs;

public class EventModelAudit
{
    // Fails when a spec here is not in the model, when the model has a spec that is not here, or when the two put a spec
    // on different slices
    [Test]
    public async Task The_model_and_the_specs_name_the_same_specs()
    {
        var model = new EventModelBuilder();
        new CabRideModel().Configure(model);

        var audit = SpecIdentityAudit.Compare(model.Build("Dispatch"), typeof(EventModelAudit).Assembly);

        await Assert.That(audit.Drifted).IsFalse().Because(audit.Report());
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-3-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 3 — report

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
