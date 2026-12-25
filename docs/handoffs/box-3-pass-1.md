# Box 3 · pass 1 — Request a ride, and See a ride

*Drafted 2026-12-24 in a cloud thread, after box 2's close, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-3/pass-1-request-a-ride`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build the first two slices of the ride, Request a ride and See a ride, so that their 13 specs pass. A customer asks for a ride, now, and can see how it stands. Both are in Dispatch, which runs for the first time here, with a database of its own.

The other 123 specs of chapter 2 stay pending. No call goes to Fleet yet, so every ride stays at "Looking for a cab". This pass is mechanical: every word is given, and every command and check was run on these exact files before the freeze.

**First,** check that the versions this was written on are in the repo. At the base commit, the first command below prints `11` and the second prints `2`. Anything else is a stop. Then commit `docs/handoffs/box-3-pass-1-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

```sh
grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
```

**Then place twelve files,** and commit them. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Seven of them are new. The other five are there already, and the command writes over them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-3-pass-1.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs` | The command, its event, and the endpoint that starts the ride |
| B | `src/CritterCabs.Dispatch/Features/CabRide/Ride.cs` | The ride: a saga whose state is its own stream |
| C | `src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs` | The customer's view, the projection that keeps it, and the endpoint that reads it |
| D | `src/CritterCabs.Dispatch/Features/CabRide/Zones.cs` | New. Dispatch's copy of the list of zones |
| E | `src/CritterCabs.Dispatch/Program.cs` | New. Dispatch as a service that runs |
| F | `tests/CritterCabs.Dispatch.Specs/DispatchHost.cs` | New. The one host that the specs share, as Fleet's |
| G | `tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs` | New. What every spec of Dispatch shares, as Fleet's |
| H | `tests/CritterCabs.Dispatch.Specs/Known.cs` | New. The ids of the specs |
| I | `tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs` | New. A command that leaves a field out is refused, as in Fleet's |
| J | `tests/CritterCabs.Dispatch.Specs/RideIds.cs` | New. Four tests of the ride's id |
| K | `tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs` | The 5 specs, as steps |
| L | `tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs` | The 8 specs, as steps |

**Then patch three files,** and commit them. The command below, run at the repo root, takes the patch from this file and applies it, and prints nothing. The hashes in check 2 are of the whole files, patched.

```sh
awk '/^```patch/{o=1;next} o&&/^```/{exit} o{sub(/\r$/,"");print}' docs/handoffs/box-3-pass-1.md | git apply
```

| File | Change |
|---|---|
| `CritterCabs.Dispatch.csproj` | Dispatch becomes a web app, with Wolverine beside Marten |
| `CabRideModel.cs` | The two slices gain a spec each, as the import wrote them. The view gains the reason, and two of its fields can be empty |
| `CritterCabs.Dispatch.Specs.csproj` | The packages that a running host needs, as Fleet's specs have them |

```patch
diff --git a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
index 04ca0b3..a6b1ac3 100644
--- a/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
+++ b/src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
@@ -1,2 +1,2 @@
-<Project Sdk="Microsoft.NET.Sdk">
+<Project Sdk="Microsoft.NET.Sdk.Web">
 
@@ -10,2 +10,6 @@
     <PackageReference Include="Marten" />
+    <PackageReference Include="WolverineFx" />
+    <PackageReference Include="WolverineFx.Http" />
+    <PackageReference Include="WolverineFx.Marten" />
+    <PackageReference Include="WolverineFx.RuntimeCompilation" />
   </ItemGroup>
diff --git a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
index 1351d57..7baa605 100644
--- a/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
+++ b/src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
@@ -36,3 +36,3 @@ public class CabRideModel : EventModelDefinition
             {
-                Note = "The ride handles it and records nothing, and it is no refusal",
+                Note = "The answer is the same as the first time. Nothing is recorded, and it is no refusal",
                 GivenEvents =
@@ -47,2 +47,15 @@ public class CabRideModel : EventModelDefinition
             })
+            .LinksToSpecification("RequestRide/refuses the same ride from another address", new SpecificationBody
+            {
+                Note = "The customer corrected the address and sent the same ride id",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                ],
+                Act = SpecificationActDescriptor.HttpRequest("POST", "/rides", "RequestRide", new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "7 Quay Street" }),
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.Refusal("This ride was already asked for, from 1 Quay Street in Harbour"),
+                ],
+            })
             .LinksToSpecification("RequestRide/refuses a zone dispatch does not know", new SpecificationBody
@@ -910,3 +923,19 @@ public class CabRideModel : EventModelDefinition
                 [
-                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Cancelled", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
+                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "Cancelled", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["reason"] = "Customer cancelled" }),
+                ],
+            })
+            .LinksToSpecification("RideStatus/shows a ride that goes on after a cancel", new SpecificationBody
+            {
+                Note = "The cancel crossed the pick-up, and the customer is on board. So the reason goes",
+                GivenEvents =
+                [
+                    new GivenEventDescriptor("RideRequested") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["zone"] = "Harbour", ["address"] = "1 Quay Street", ["requestedAt"] = "2027-01-04T08:00:00Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideOffered") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["offerId"] = "01a2dfb6-5c00-7000-8000-0000000000f1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["holdsUntil"] = "2027-01-04T08:00:30Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideAssigned") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["cabNumber"] = "12", ["assignedAt"] = "2027-01-04T08:00:11Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideCancelled") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["reason"] = "Customer cancelled", ["cancelledAt"] = "2027-01-04T08:10:01Z" }, Stream = "Ride" },
+                    new GivenEventDescriptor("RideStarted") { Values = new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["cabId"] = "01a2d07a-3680-7000-8000-000000000c12", ["startedAt"] = "2027-01-04T08:10:00Z" }, Stream = "Ride" },
+                ],
+                Outcomes =
+                [
+                    SpecificationOutcomeDescriptor.ReadModel("RideStatus", SpecificationReadModelShape.Partial, SpecificationMatchMode.Subset, new Dictionary<string, string> { ["rideId"] = "01a2dfb6-5c00-7000-8000-0000000000a1", ["status"] = "On board", ["cabNumber"] = "12", ["zone"] = "Harbour", ["address"] = "1 Quay Street" }),
                 ],
@@ -1023,5 +1052,6 @@ public class CabRideModel : EventModelDefinition
             .Field("Status").OfType<string>()
-            .Field("CabNumber").OfType<int>()
+            .Field("CabNumber").OfType<int>().Optional()
             .Field("Zone").OfType<string>()
-            .Field("Address").OfType<string>();
+            .Field("Address").OfType<string>()
+            .Field("Reason").OfType<string>().Optional();
     }
diff --git a/tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj b/tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
index b09a4b3..8f2b315 100644
--- a/tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
+++ b/tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
@@ -10,6 +10,9 @@
   <ItemGroup>
+    <PackageReference Include="Alba" />
     <PackageReference Include="Bobcat.Generators" PrivateAssets="all" />
     <PackageReference Include="Bobcat.TUnit" />
+    <PackageReference Include="Testcontainers.PostgreSql" />
     <PackageReference Include="TUnit" />
     <PackageReference Include="WolverineFx.Bobcat" />
+    <PackageReference Include="WolverineFx.Bobcat.Http" />
   </ItemGroup>
```

**Then edit three files,** and commit them. The edits are the lines below: a line that starts with `-` goes, and a line that starts with `+` comes in, without that sign. `DATE` stands for the day the pass runs, in US Central, as in `2026-12-24`. Change nothing else in these files, which other work may have changed since this was drafted.

| File | Where |
|---|---|
| `README.md` | "Where it stands", "What to expect", and the row for `src` under "Where things are" are replaced |
| `docs/event-model/README.md` | Under "Chapter 2, a ride", the first line and "Zones" are replaced, and five points come in before "Dispatch decides" |
| `docs/state.md` | The first line under "Box" and good state 1 are replaced, the ledger gains a row at its end, and the two slices go from Handed off to Green |

```diff
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code, with its 134 specs pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. So far one service runs, Fleet, reached over HTTP. The other, Dispatch, is only declared, so no ride can be asked for yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Two of them are built in Dispatch, Request a ride and See a ride, and their 13 specs pass. The other 123 are pending. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. A customer can ask for a ride and see how it stands, but no cab is found for it yet, since the two don't call each other. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which holds the same for the other half of chapter 2, and does not run yet |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2 |
-None of this is built. It comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Request a ride and See a ride are built. The other 16 slices are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+- **A request, as built.** Request a ride does not follow Start a shift. A ride is a saga and not an actor, so nothing else holds it when it begins, and the endpoint starts its stream itself. The answer is 201 with the ride's address, and by then the ride is saved and can be read. The sender makes the ride's id. The same request sent again gets the same 201 and records nothing, and the same id with another address or zone is refused with 409.
+- **Two requests at the same instant.** Both can find no ride. Marten then lets one start the stream, and the other fails with `ExistingStreamIdCollisionException`. `[RetryNow]` on the endpoint runs that one again, and it finds the ride. Without it, Wolverine answers 409 to a request that did nothing wrong. With one copy of Dispatch and with two, one request sent 8 times at the same instant was one ride in each of 40 rounds, and every call got 201. Each one that lost wrote four errors to the log, which Marten does by itself.
+- **The ride's snapshot.** The endpoint reads it to know a ride that was asked for already. Wolverine registers the snapshot of an event-sourced saga by itself, but only once the saga handles a message. The ride handles none yet, so `Program.cs` registers it. The line does no harm once the ride has a handler, as a trial showed.
+- **The saga finds a ride that the endpoint started.** In a trial the endpoint also sent a `FindCab`, and a handler for it on the ride recorded `NoCabFound`. It found the ride by the message's `RideId` for every one of 60 rides.
+- **The customer's view, as built.** A projection keeps one row for each ride, in the same transaction as the ride's events, so it is never behind the ride. An offer changes nothing in it. The cab's number comes with the assignment and stays, also after a cancel. The reason is there only while the ride is cancelled.
-- **Zones.** Dispatch and Fleet need the same list. It could go in the `.proto` file.
+- **Zones.** Dispatch and Fleet need the same list, and each has its own copy so far. The one list could go in the `.proto` file.
-Box 3: seven sessions, none spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 13 of the ride's 18 slices.
+Box 3: seven sessions, one spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 13 of the ride's 18 slices.
-1. Request a ride, and See a ride: Dispatch runs for the first time.
+1. Request a ride, and See a ride: Dispatch runs for the first time. Met on DATE.
+| 3 | 1 | DATE | The first two slices of the ride, Request a ride and See a ride, built in Dispatch with their 13 specs green: good state 1 |
-| 2, a ride | Request a ride and See a ride, in Dispatch | Handed off, 13 specs |
+| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 13 specs |
```

**Then run the skill.** Once checks 1 to 6 have come out as below, read `.claude/skills/handoff-lint/SKILL.md` and follow it for a pass's work, over this handoff. This handoff names `handoff-lint`, which counts as Erik's message naming it. Its command is check 7.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these 19 paths, and nothing else:

```text
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-1-report.md
docs/state.md
src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
src/CritterCabs.Dispatch/Features/CabRide/Zones.cs
src/CritterCabs.Dispatch/Program.cs
tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
tests/CritterCabs.Dispatch.Specs/Known.cs
tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/RideIds.cs
tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
```

2. `sha256sum` over the 15 files below prints exactly these hashes. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix, or not what the patch makes of it; it is a stop, not a fix by hand.

```text
468680fe1e960dd2e781e2e7843799969115c84171ff3f8f7136f1bc30cc0bfa  src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
a528272e53e5c2caa5bd5e40e3d1fd911f71ad4b28a2c8dc3e2816ffdcb51127  src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
b04f97027148e1cbc7f33b5e3ce28730ba4f3f58d0e398ce972beed3d21e34cc  src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs
ecce02b227c6d2c4fc75e2f826d4c8aa33b0a7f83df8085e4a25b4b164b3a61c  src/CritterCabs.Dispatch/Features/CabRide/Zones.cs
f1c9221e2e4139d1c377afc730d66b70364c148b2e7fb46120833960b8913e27  src/CritterCabs.Dispatch/Program.cs
0dca892146b250b2c026c28a29301aea7ce1809af88669c59b983345e325305e  tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
7dcc3d461d94b5a644ca2cc8c388e0326970075b46f37fd270be536fc4238037  tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
850d44f96847d3ac7ef9ead6c4a260cdb1ab7c4da73a9b17a2f9afe5c229391c  tests/CritterCabs.Dispatch.Specs/Known.cs
e749af24ede570b4fe52d94f0b2f2c69897b73866e24a770b266697c9852ffa9  tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs
9875f9e1fb6d2593a8df4b45781f1dfa46174a78c0110ba2bf3d6a952e1dd1f9  tests/CritterCabs.Dispatch.Specs/RideIds.cs
d08ce4bea4307d371d5aba3af505cf9f85de4e09ea9ddb031c49eec2e4a42401  tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
bc805d91954c962d893a61ce508bc69fad76340c28d9ed435f0cebd511a03284  tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs
b16e2d2ecf5b3751e926686c7001087ccdb1865650884a4fa6aa04579e88c3fb  src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
a7f0cec1ff6a12e0096f57ae596e7d3f855e24e76b38c234c709a082529f0c94  src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
8f896fd319bb278c535f071a808c47a123299c62d384ee41ab4a08dd2a5387b6  tests/CritterCabs.Dispatch.Specs/CritterCabs.Dispatch.Specs.csproj
```

3. The command below prints exactly the lines of the edits above, with the day in place of `DATE`, in that order, and nothing else.

```sh
git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
```

4. `dotnet build CritterCabs.slnx --no-incremental` exits 0, and says `0 Warning(s)` and `0 Error(s)`.
5. `dotnet test --solution CritterCabs.slnx` exits 0, and its summary says `total: 217`, `failed: 0`, `succeeded: 94` and `skipped: 123`. The 94 are the 61 specs of chapter 1, the 13 of these two slices, the audits of Fleet and Dispatch, `CabNumbers`, the three tests of Fleet's `EveryEndpoint`, which run six times, four times and twice, the one test of Dispatch's, and the four of `RideIds`. Run it with `BOBCAT_SPEC_CONSOLE_FILE` set to the full path of a file that does not exist yet, outside the repo (on Windows in the form `C:/...`), and with its own output sent to another file there. The report gives the summary, and the text of all 13 specs under `RequestRide` and `RideStatus`, from the first file.
6. All 74 specs ran as steps and came out right. A name that several slices share is there once for each. With `SPECS` that first file, the command below prints exactly these lines:

```sh
sed 's/\x1b\[[0-9;]*m//g' SPECS | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
```

```text
  commissions a cab OK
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
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
  ignores an end that got past the check OK
  ignores an older position OK
  installs a cab s terminal OK
  leaves out a cab released after its shift OK
  leaves out a cab whose shift ended OK
  leaves the next shift alone OK
  lets the office end a shift OK
  lists each cab on shift OK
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

7. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-1.md --base BASE --against HEAD` exits 0. A line for each of the 15 files in check 2 says `same at` the commit and the path, and its last line says `No findings.`
8. `git status --porcelain` prints nothing.
9. The report says, under Context, whether `AGENTS.md` was in the thread's context from the start, loaded through the import in `CLAUDE.md`, or had to be opened by hand. This is for a new thread to see, and no report has said it yet.
10. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
11. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
12. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are placing the first two slices of the ride, for an owner whose yes on this handoff's pull request froze every word of it. Place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices, the patch or the edits, and do not change a spec, a test or the code to make one pass. If a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- Why this pass: it is box 3's good state 1, the first two of the ride's 18 slices. The box's goal is that a customer asks for a ride, a cab takes it, and it ends with the drop-off.
- Decided before this pass, on a card: the customer's view shows why a ride was cancelled, in a field of its own. The other entries under "Request a ride, and See a ride" in `docs/rulings/box-3.md` are ruled by this freeze.
- **How it works.** A ride is a saga whose state is its own event stream. The endpoint starts that stream itself, and the answer is 201 with the ride's address. The view is one row for each ride, saved in the same transaction.

| The request | The answer | What is recorded |
|---|---|---|
| A new ride | 201, with `/rides/{rideId}` | The ride |
| The same request again, later or at the same instant | The same 201 | Nothing |
| The same id, with another address or zone | 409, "This ride was already asked for, from 1 Quay Street in Harbour" | Nothing |
| A zone that Dispatch does not know | 400, "There is no zone called Moon" | Nothing |
| No address, or one of spaces only | 400, "A ride needs an address" | Nothing |
| An id of all zeros | 400, "A ride needs an id" | Nothing |

| What happened to the ride | What the customer sees |
|---|---|
| It was asked for, or offered to a cab | Looking for a cab |
| A cab was assigned | On the way, and the cab's number |
| The customer was picked up | On board, and the cab's number |
| The customer was dropped off | Dropped off, and the cab's number |
| It was cancelled | Cancelled, and the reason |
| No cab was found | No cab found |

- **What is worth Erik's look.**
  - **201 and not 202.** Fleet's slices on a cab answer 202 and let the cab decide, so a sender may have to wait for it. A ride is a saga, and nothing else holds it when it begins. So the answer can say that the ride is saved, and it can be read at once.
  - **Two specs more than were modelled.** "Refuses the same ride from another address" is there because the cab would go to the first address, and the customer would not know. "Shows a ride that goes on after a cancel" is there because a pick-up beats a cancel, and the view would then say "On board" with a reason for a cancel beside it.
  - **A customer can't correct the address yet.** The refusal says so, but the way out is a new ride, and the first can't be cancelled until Cancel a ride is built.
  - **Two lists of zones.** Dispatch has a copy of Fleet's, and nothing compares the two. The first call between the services can bring one list. `docs/open-items.md` holds both of these.
- **Not chosen:** sending the request to the saga and answering 202, as Fleet does for a cab. The customer's app would then have to ask again and again whether the ride exists. Also not chosen: Dispatch makes the id. A request that is sent again after a lost answer would then be a second ride, with a second cab.

| Tried in real races, on the final code | One copy of Dispatch | Two copies |
|---|---|---|
| One request sent 8 times at the same instant, for 40 rides | 320 of 320 answered 201, and 40 rides recorded | The same |
| The ride read right after, at every copy | 40 of 40 there | 80 of 80 there |
| One id with two addresses, 8 calls at the same instant, for 20 rides | 20 rides recorded. Every call with the address that won got 201, and every other 409 | The same |
| The slowest eight calls together | 2.1 s | 2.1 s |

- **What a clash costs.** The endpoint runs a second time, and Marten writes four errors to the log by itself. In the races above that was 672 clashes in 960 calls. An ordinary repeat comes later and finds the ride, so it costs nothing.
- **Dispatch says at start that it found no message handlers.** Wolverine logs that as a warning. It is true, and it goes with Find a free cab, which brings the first one.
- **The ride can go on from here.** In a trial the endpoint also sent a message, and a handler on the ride took it up, for 60 of 60 rides on two copies. That is how the next session starts. It is not in this pass.
- **What the specs don't catch.** Twenty-six faults were put into the code one at a time, and the specs and tests caught 23. These three they do not catch: an address of spaces only is taken, the same id with another zone and the same address gets 201, and a drop-off leaves the reason of an earlier cancel standing. The code handles all three.
- **A test that sometimes passed on wrong code.** The eight calls at once are in `RideIds`. With the second try after a clash taken out, that test failed in only two of five runs, since the calls did not always meet. So a second test makes them meet: Bobcat's `WhileActingOn` saves the other call's ride between the look and the save. It failed in three runs of three with the same fault.
- **The canvas and the board file** were changed with this handoff's pull request, before this pass. The spec names on the canvas match the three board files, all 197.
- Not in this pass: any other slice, a call to Fleet, gRPC, Aspire, CritterWatch, a change to Fleet, a page for the customer and sign-in. No pin moves, and no CI change.
- Checked before the freeze, in a cloud container on 2026-12-24, with SDK 11.0.101, WolverineFx 7.4.2, Marten 10.7.0, Bobcat 1.5.2, critterstack 1.0.0 and PostgreSQL 19.0, on Linux with 4 cores:
  - The whole suite ran 20 times, two runs side by side, since Dispatch's specs have a shared host of their own for the first time. That was on the final files. Every run gave 94 passed, 123 skipped and none failed, in 15.5 to 19.9 seconds.
  - Wolverine's own description of the Event Model has both slices as they are modelled.
  - The changed board file was imported again: nine slices and 62 specs, with the same two lines to check as before.
  - This handoff was carried out as written, on Linux, in a clean clone, and every check that can run there came out as written above.
  - Not tried: this handoff on Windows.
- **Pins stay** on WolverineFx 7.4.2, which every spec and spike was last run on.
- No new bug found in a JasperFx product. One thing is easy to miss: an event-sourced saga that handles no message yet gets no snapshot from Wolverine, and nothing says so. The first trial met it as a plain 409 to a request that was sent twice.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not used, since they are not in the cloud.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 04:00 | `handoff-lint` | This handoff, as a draft, and the 15 files placed or patched from it in a clean clone | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No other slice, no other spec file, no change to Fleet, no call between the services, no pin, no CI change, no change under `spikes/`, no skill file, no `.claude/` folder, and no change to the board file, the canvas, the glossary or the rulings.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's sagas or HTTP endpoints, Marten's event streams or projections, or Bobcat specs, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if the versions at the base commit are not the ones named, if a hash differs, or if a spec or a test fails, stop. One that fails once and passes on a second run is still a stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs`

````csharp
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Attributes;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RequestRide.
/// </summary>
public record RequestRide(Guid RideId, string Zone, string Address);

/// <summary>
/// emitted by RequestRide.
/// consumed by RideStatus.
/// </summary>
public record RideRequested(Guid RideId, string Zone, string Address, DateTimeOffset RequestedAt);

/// <summary>
/// Starts the ride's stream itself, so the answer says that the ride is saved, and where to see it. Whoever asks makes the
/// ride's id. So a request sent again is the same ride, and gets the same answer.
/// </summary>
public static class RequestRideEndpoint
{
    public static Task<Ride?> LoadAsync(RequestRide command, IQuerySession session, CancellationToken token) =>
        session.LoadAsync<Ride>(command.RideId, token);

    public static ProblemDetails Validate(RequestRide command, Ride? ride)
    {
        // The cab would go to the first address, so another one is refused, and not dropped without a word
        if (ride is not null)
            return command == new RequestRide(ride.Id, ride.Zone, ride.Address)
                ? WolverineContinue.NoProblems
                : Refused(409, $"This ride was already asked for, from {ride.Address} in {ride.Zone}");

        // An id of all zeros is one that the sender forgot to make. Two customers would share it
        if (command.RideId == Guid.Empty) return Refused(400, "A ride needs an id");

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");

        return string.IsNullOrWhiteSpace(command.Address) ? Refused(400, "A ride needs an address") : WolverineContinue.NoProblems;
    }

    // Two at the same instant can both find no ride. Marten then lets only one of them start the stream. The other runs
    // again from the top, and finds the ride
    [RetryNow(typeof(ExistingStreamIdCollisionException), 0)]
    [WolverinePost("/rides")]
    public static (Created, StartStream<Ride>?) Post(RequestRide command, Ride? ride, TimeProvider time) =>
        (TypedResults.Created($"/rides/{command.RideId}"), ride is null
            ? MartenOps.StartStream<Ride>(command.RideId, new RideRequested(command.RideId, command.Zone, command.Address, time.GetUtcNow()))
            : null);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
````

---

## Appendix B — `src/CritterCabs.Dispatch/Features/CabRide/Ride.cs`

````csharp
using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// One ride, from the customer's request to its end. It is a saga whose state is its own stream of events.
/// </summary>
public class Ride : EventSourcedSaga
{
    public Guid Id { get; set; }
    public string Zone { get; set; } = "";
    public string Address { get; set; } = "";

    public void Apply(RideRequested e) => (Id, Zone, Address) = (e.RideId, e.Zone, e.Address);
}
````

---

## Appendix C — `src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs`

````csharp
using JasperFx;
using JasperFx.Events;
using Marten.Events.Aggregation;
using Wolverine.Http;
using Wolverine.Persistence;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the read model of RideStatus.
/// </summary>
/// <remarks>
/// A ride has a cab number once a cab is assigned, and keeps it. Only a cancelled ride has a reason.
/// </remarks>
public record RideStatus([property: Identity] Guid RideId, string Status, int? CabNumber, string Zone, string Address, string? Reason);

/// <summary>
/// Keeps one row for each ride, from the ride's own events. An offer changes nothing here, since no cab is on its way yet.
/// </summary>
public class RideStatusProjection : SingleStreamProjection<RideStatus, Guid>
{
    public override RideStatus? Evolve(RideStatus? ride, Guid id, IEvent e) => e.Data switch
    {
        RideRequested x => new RideStatus(x.RideId, "Looking for a cab", null, x.Zone, x.Address, null),
        _ when ride is null => null,

        RideAssigned x => ride with { Status = "On the way", CabNumber = x.CabNumber },

        // A ride can start, or even end, after a cancel, when the cancel crossed the pick-up
        RideStarted => ride with { Status = "On board", Reason = null },
        RideCompleted => ride with { Status = "Dropped off", Reason = null },

        RideCancelled x => ride with { Status = "Cancelled", Reason = x.Reason },
        NoCabFound => ride with { Status = "No cab found" },
        _ => ride
    };
}

/// <summary>
/// How one ride stands, for whoever has its id.
/// </summary>
public static class RideStatusEndpoint
{
    [WolverineGet("/rides/{rideId}")]
    public static RideStatus Get(
        [Entity("rideId", OnMissing = OnMissing.ProblemDetailsWith404, MissingMessage = "There is no such ride")] RideStatus ride) => ride;
}
````

---

## Appendix D — `src/CritterCabs.Dispatch/Features/CabRide/Zones.cs`

````csharp
namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// The parts of the city. A customer says where the ride starts by naming one, and Fleet has the same list.
/// </summary>
public static class Zones
{
    private static readonly HashSet<string> Names = ["Harbour", "Old Town", "Station", "Airport"];

    public static bool Has(string name) => Names.Contains(name);
}
````

---

## Appendix E — `src/CritterCabs.Dispatch/Program.cs`

````csharp
using CritterCabs.Dispatch.CabRide;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Wolverine;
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

builder.Host.UseWolverine(opts => opts.ServiceName = "Dispatch"); // The name of its Event Model too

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

## Appendix F — `tests/CritterCabs.Dispatch.Specs/DispatchHost.cs`

````csharp
using Alba;
using Bobcat.Runtime;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Dispatch as it runs, on a PostgreSQL of its own, with the clock that the specs move. All specs share one.
/// </summary>
public class DispatchHost : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private IAlbaHost? _host;

    public IAlbaHost Host => _host!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Dispatch", _postgres.GetConnectionString())
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode();
                services.ShareClock();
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

## Appendix G — `tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs`

````csharp
using Bobcat;
using Bobcat.Engine;
using Bobcat.Runtime;
using Wolverine.Bobcat.Http;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every spec of Dispatch shares. They run one at a time, since they have one host, and one clock, between them.
/// </summary>
[NotInParallel("Dispatch")]
public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(dispatch.Host)
{
    [Before(Test)]
    public Task ForgetTheSpecBefore() => ResetAsync();

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
````

---

## Appendix H — `tests/CritterCabs.Dispatch.Specs/Known.cs`

````csharp
namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// The rides, offers and cabs of the specs, with the ids they have in the Event Model.
/// </summary>
public static class Known
{
    public static readonly Guid Ride1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000a1");
    public static readonly Guid Ride99 = Guid.Parse("01a2dfb6-5c00-7000-8000-000000000a99");
    public static readonly Guid Offer1 = Guid.Parse("01a2dfb6-5c00-7000-8000-0000000000f1");
    public static readonly Guid Cab12 = Guid.Parse("01a2d07a-3680-7000-8000-000000000c12");

    public static DateTimeOffset Jan(int day, int hour, int minute, int second = 0) =>
        new(2027, 1, day, hour, minute, second, TimeSpan.Zero);
}
````

---

## Appendix I — `tests/CritterCabs.Dispatch.Specs/EveryEndpoint.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CritterCabs.Dispatch.CabRide;
using Microsoft.AspNetCore.TestHost;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every endpoint refuses, whichever slice it belongs to. The rules are no slice's own, so these are tests and not
/// specs of the Event Model. A new endpoint adds its command here.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class EveryEndpoint(DispatchHost dispatch)
{
    public static IEnumerable<(string, string, object)> Commands() =>
    [
        ("POST", "/rides", new RequestRide(Ride1, "Harbour", "1 Quay Street")),
    ];

    // A field that is left out is not read as an empty id
    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_command_that_leaves_a_field_out_is_refused(string method, string address, object command)
    {
        using var http = dispatch.Host.GetTestServer().CreateClient();
        var whole = JsonSerializer.SerializeToNode(command, JsonSerializerOptions.Web)!.AsObject();

        foreach (var field in whole.Select(x => x.Key).ToArray())
        {
            var body = whole.DeepClone().AsObject();
            body.Remove(field);

            using var request = new HttpRequestMessage(new HttpMethod(method), address) { Content = JsonContent.Create(body) };
            using var answer = await http.SendAsync(request);

            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.UnprocessableEntity).Because($"{field} is left out");
            await Assert.That(await answer.Content.ReadAsStringAsync()).Contains(field);
        }
    }
}
````

---

## Appendix J — `tests/CritterCabs.Dispatch.Specs/RideIds.cs`

````csharp
using System.Net;
using System.Net.Http.Json;
using CritterCabs.Dispatch.CabRide;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Whoever asks for a ride makes its id. What that takes beside the specs of the Event Model is tested here: many calls at
/// once, an id that nobody made, and an id that Dispatch never got.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
public class RideIds(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task One_request_sent_eight_times_at_once_is_one_ride()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        var answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => http.PostAsJsonAsync("/rides", new RequestRide(Ride1, "Harbour", "1 Quay Street"))));

        foreach (var answer in answers)
        {
            await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.Created);
            await Assert.That(answer.Headers.Location?.ToString()).IsEqualTo($"/rides/{Ride1}");
        }

        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        await Assert.That(await session.Events.QueryRawEventDataOnly<RideRequested>().CountAsync()).IsEqualTo(1);
    }

    // The eight above only sometimes meet at the same instant. Here the other call always saves the ride after this one has
    // looked for it
    [Test]
    public async Task The_second_of_two_at_the_same_instant_gets_the_same_answer()
    {
        GivenTheTimeIs(Jan(4, 8, 0));
        WhileActingOn<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenNothingCaused();
    }

    [Test]
    public async Task An_id_of_all_zeros_is_refused()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        using var answer = await http.PostAsJsonAsync("/rides", new RequestRide(Guid.Empty, "Harbour", "1 Quay Street"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("A ride needs an id");
    }

    [Test]
    public async Task A_ride_that_nobody_asked_for_is_not_found()
    {
        using var http = AlbaHost.GetTestServer().CreateClient();

        using var answer = await http.GetAsync($"/rides/{Ride99}");

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
        await Assert.That(await answer.Content.ReadAsStringAsync()).Contains("There is no such ride");
    }
}
````

---

## Appendix K — `tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Request a ride. A customer asks the company for a ride, now.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RequestRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RequestRide), Chapter = "Cab ride")]
public class RequestRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task requests_a_ride()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenEventsOn<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_the_same_ride_from_another_address()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "7 Quay Street"));

        ThenRefusedWith("This ride was already asked for, from 1 Quay Street in Harbour");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_dispatch_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Moon", "1 Quay Street"));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_ride_with_no_address()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Harbour", ""));

        ThenRefusedWith("A ride needs an address");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
````

---

## Appendix L — `tests/CritterCabs.Dispatch.Specs/RideStatusSpecs.cs`

````csharp
using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// See a ride. The customer and the office see how a ride stands.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RideStatus"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RideStatus), Chapter = "Cab ride")]
public class RideStatusSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task shows_that_dispatch_is_looking_for_a_cab()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Looking for a cab", null, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task says_nothing_of_an_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Looking for a cab", null, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_which_cab_is_on_its_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On the way", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_ride_under_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On board", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_completed_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Dropped off", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_cancelled_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Cancelled", null, "Harbour", "1 Quay Street", "Customer cancelled"));
    }

    [Test]
    public async Task shows_a_ride_that_goes_on_after_a_cancel()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On board", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_that_no_cab_was_found()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new NoCabFound(Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "No cab found", null, "Harbour", "1 Quay Street", null));
    }
}
````

---

## Report skeleton

The pass writes `docs/handoffs/box-3-pass-1-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 3 · pass 1 — report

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
