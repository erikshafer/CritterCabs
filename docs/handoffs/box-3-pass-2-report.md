# Box 3 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the fifteen files from the handoff's appendices with its command in Git Bash, and commit them.
3. Delete the two copies of the list of zones, and commit that.
4. Apply the handoff's patch to its twelve files with its command, check all 27 hashes, and commit the twelve.
5. Make the edits in the four docs files from the handoff's own lines, with 2026-12-25 as the day, and commit them.
6. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
7. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
8. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
9. Review the placed code with the JasperFx AI skills on gRPC, message handlers, local queues, projections and Bobcat specs, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 15 minutes. Box 3's pass 1, the last like pass, took about 4 minutes from the plan's commit to its report. This one places more files, and has a third test project.
- **Compute:** One restore and build, one spec run with three PostgreSQL containers, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 12 new files, this report among them, 20 edited ones and two deleted, in about six commits on one branch, with one pull request.
- **Scope:** The 34 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `ba6cf5e`.
- The fifteen files were placed with the handoff's command in Git Bash and committed as `ce28467`. Eleven were new.
- The two copies of the list of zones were deleted, as `5c96467`.
- The patch was applied with the handoff's command. It printed nothing and exited 0. Its twelve files were committed as `a579dc2`. All 27 hashes matched.
- The four docs files were edited, with 2026-12-25 as the day, and committed as `bc5ca52`. Every line to be replaced was there word for word, once.
- Docker Desktop was running, so nothing was asked of Erik. Checks 1 to 8 came out as written on the first run, and so did the CI workflow. Ten JasperFx AI skills then reviewed the placed code.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass. No line looked wrong.

## Context

Nothing in the handoff turned out to be untrue. **This handoff on Windows,** which it calls not tried, works as written. The suite ran once on Erik's PC, in 14 seconds. The new test project, with a real port between the two services, was done in 8 of them.

The 36 faults, the kills with 100 rides, the search times and the trials with two copies of each service were not run again. The handoff's numbers for them are from its own trials.

### What the skills found

None of these is a fault in the frozen code, and none changed a file. All but the first two come from reading alone.

- **Each search gets a client of its own, so the way round the known bug holds.** `wolverine-handlers-ioc-and-service-optimization` says that Wolverine can't build a gRPC client itself, and that such a client may need a setting, or the service stops at start. It needs none here. The code that Wolverine generates for `AskForCab` opens a new scope for each message and takes the client from it. That is what the extra registration in `Program.cs` relies on when it makes the interceptor "for each handler".
- **Fleet's search only reads, and still ends with a save.** In the generated code, `CabWanted` gets a Marten session with the outbox, and `SaveChangesAsync` is called at the end, though there is nothing to save. That comes with `AutoApplyTransactions`. The handoff's search times were taken with the same search code, so they should include it.
- **The wait goes by Marten's time, on purpose.** `marten-projections-single-stream` warns against reading an event's `Timestamp` where the event has a time of its own, since the two are easily mixed up. Here Fleet's own clock is the ruling. The skill also asks for a test in which the two times differ, and "counts waiting by fleet s own clock" is one. It covers the start of a shift. A move to another zone has none, as the handoff says.
- **`TimeProvider` is right here.** `wolverine-handlers-fundamentals` prefers a plain `now` parameter, but says that it reads the system's clock. A spec that moves the clock needs `TimeProvider`, which is what the search takes.
- **The refusal has the exact form it needs.** `wolverine-integrations-grpc` warns that a `Validate` whose return type is not `Status?` is passed over in silence. This one returns `Status?`, and the three tests of `EveryCall` show that it runs.
- **The saved queues cover only what Dispatch sends itself.** `wolverine-messaging-endpoint-modes` says that `UseDurableLocalQueues` does nothing for a queue between services. There is none yet, since the call goes by gRPC. A later PostgreSQL queue needs its own look.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft. The known bug, one interceptor for all calls of a `.proto` client, is still worked round in `Program.cs`, as the handoff says.
- **The JasperFx AI skills now describe Wolverine 7, Marten 10 and Bobcat 1.5.2.** In pass 1 they were a major version behind. Two gaps are left:
  - `wolverine-integrations-grpc` says that a typed client passes the envelope's headers on. It does not mention the known bug with the correlation id.
  - Some skills that these ten point to are not on the PC, among them `wolverine-migration-v6-to-v7`, `wolverine-messaging-serverless`, `critterstack-sdd-bobcat-troubleshooting` and `critterstack-sdd-bobcat-supervisor`. None on actors is there either. This pass needed none of them.

## Constraints

- Only the 34 paths of check 1 were touched. No pin moved, and the ride, the other slices, the board file, the canvas, the glossary, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- This handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.
- The saved test files of the `expert-review` skill were left in place. Git ignores them, so none is in a commit.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 17:58:50 | `handoff-lint` | This handoff at `d6d495e`, and the 27 files at `bc5ca52` | Nothing | No findings, exit 0 |
| 17:59:10 | `wolverine-integrations-grpc` | `FleetGrpcService.cs`, `fleet.proto`, `AskForCab.cs`, both `Program.cs` | Nothing | `Validate` has the form it needs. The skill does not mention the known bug |
| 17:59:10 | `wolverine-messaging-endpoint-modes` | Dispatch's `Program.cs`, `WithoutFleet.cs` | Nothing | Saved local queues do not cover a queue between services |
| 17:59:10 | `wolverine-handlers-fundamentals` | `AskForCab.cs`, `FreeCab.cs` | Nothing | `TimeProvider` is right for a clock that specs move |
| 17:59:10 | `marten-projections-single-stream` | `FreeCab.cs`, Fleet's `Program.cs` | Nothing | Marten's time is used on purpose, and one spec holds it |
| 17:59:10 | `critterstack-sdd-bobcat-authoring` | `FreeCabSpecs.cs`, `FleetSpec.cs`, `FleetHost.cs` | Nothing | No finding. One host, and each spec acts once |
| 17:59:30 | `critterstack-sdd-specs-from-model` | `FreeCabSpecs.cs`, `CabRideModel.cs` | Nothing | No finding |
| 17:59:30 | `critterstack-sdd-code-from-specs` | `FreeCab.cs`, against its specs | Nothing | No finding |
| 17:59:30 | `wolverine-messaging-message-routing` | `AskForCab.cs`, Dispatch's `Program.cs` | Nothing | No finding. The answer goes back as a return value, as it says |
| 17:59:30 | `wolverine-handlers-ioc-and-service-optimization` | `AskForCab.cs`, Dispatch's `Program.cs` | Nothing | Each message gets its own client. The search in Fleet ends with a save |
| 17:59:30 | `wolverine-handlers-pure-functions` | `AskForCab.cs`, `FreeCab.cs`, `WithoutFleet.cs` | Nothing | No finding. The tests use real calls and no mocks |

The times are those of the commands that ran beside the skills. These come close and were not used: `wolverine-messaging-resiliency-policies`, since the handler catches what the call throws; `critterstack-troubleshooting-projections` and `critterstack-projection-troubleshooting`, which are for things that fail; `marten-projections-composite`, `marten-projections-multi-stream`, `marten-projections-flat-table`, `marten-projections-event-enrichment` and `marten-projections-raise-side-effects`, which are on other kinds of projection; `wolverine-handlers-sagas`, since the ride does not change; `wolverine-handlers-a-frame-architecture` and the other skills on handlers, whose subject is another; and `wolverine-testing-with-tunit` and `wolverine-testing-integration`, which are on tests and not on Bobcat specs.

## Summary

**Dispatch can ask Fleet for a free cab, and Fleet names the one that comes first.** It is the first call between the two services, by gRPC. Find a free cab is built, and its 19 specs pass. All 27 hashes match, the build has no warnings, 124 tests pass, none fail, and the ride's other 109 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass.

No ride asks yet, so a customer still sees "Looking for a cab". That comes with the next slice, Offer the ride to a cab.

The review with ten JasperFx AI skills found no fault. Two things are good to know:

- Wolverine makes a new gRPC client for each search. So the way round the known bug, where every call carries the first correlation id, does what it should.
- Fleet's search only reads, but Wolverine still ends it with a save that has nothing in it.

### Verified

`BASE` is `d6d495e70bdd57b4723cb31d7f957c5987d4e95e`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set. `HEAD` was `bc5ca52`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 34 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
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

2. **The hashes.** All 27 match.

```text
$ sha256sum <the 27 files>
f70e39bf0fd372f3d89acfff2371669d5eeaacae0648ffeb345bddb7343e2b92 *src/CritterCabs.Contracts/CritterCabs.Contracts.csproj
0127c36ed118c053d24c1d5f89ccbfacf0b1a7fcd9393476bdfce53ffe203074 *src/CritterCabs.Contracts/Protos/fleet.proto
2434d03002cd6c7276c3d35162b0b2f8df0cd8d369ebf8ad7eed6e1d5681516e *src/CritterCabs.Contracts/Zones.cs
648051d529e2f350d969302501d5c9633e1dd2281fca21a300ab227d1612547e *src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
47f987b50c839cf233c5657ad0ee47ccf9ec54fcd6240c1882c1e89bacf01ba2 *src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
9b01f29983a33c97475e96b895327664c845ae6d9c7fe9ef66d09d1b7af6d386 *src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs
025d21936dfc3885a766d3980f3b09c38c3a5677eb49ec3622d0fa6b1dd915b1 *src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
033b5a6c4d1330eb739f865d309e3b1db9a3b1db32e3fcfa33896076156fbae8 *src/CritterCabs.Dispatch/Program.cs
606649b0f70fe340d30d512a5c2730553eb2c4b53bedf9dad1282562e049b360 *tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
cdb170149aaf86c9d315f006b6fdd353fd1769be0f527ecb676b467428aff6a7 *tests/CritterCabs.Fleet.Specs/EveryCall.cs
a3b3652d2fa299b8305168bbe9d62df1abd75b0fe5efb6519539e969f2476c89 *tests/CritterCabs.Fleet.Specs/FleetHost.cs
883a11b3381fa9d8f452703163d88c2364ae4ad74274c5ed61cebe08140ba838 *tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
42671e14dc69792f2dd339c09c7e6f2235d77904286027a2e961d98c3369adc5 *tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
7a347780ed9cd4f6f71d8c3516bdf6c634c84f047e11fd32dbad2f71be531901 *tests/CritterCabs.EndToEnd.Specs/BothServices.cs
a372a49663bea509ed3a22daa47dd3cdd17c4d69b0f11ec1959e6b255a010d96 *tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs
4dc13297b4dd6f2ce94102a77a8ae4d57055642970eb80e0e5bec9bb3ddecb8b *CritterCabs.slnx
469116bfe62c40b0415e89a27ec0a5fd406457e794e8db4907bdb7d78c81e3ad *src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
14167673be48cbf0782a0747b5068309f210de8028d98b679fd756b4c6fb50db *src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
7c082059c0fb275511868eb68a052e754efd30330b8516c7a3f208fa36b0cb79 *src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
b26dbea158ac79447ed0d1617b75a8f58312a5706668e8736d269817007d4a0b *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
3137b45f8465af6696f353e090a5165cde9baabe75f4eb6f641830b4fdda7a11 *src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
30d23a862cf3ad370922b9ba3956dfe371cd905d76e80b65418f2eabb9c89fb8 *src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
78d39562b4d03b29bb389fb309da3712540cd8cd2f4c90a150b8d2aafd5c440d *src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
7a030bf83ddb67a94513167dbe67812051aa38ed94ef8577077639df3cf2200a *src/CritterCabs.Fleet/Program.cs
946fdaad9f5cdb0a194869af17ac43d92e8d936a3f153adb243f4347d37cdc8b *tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
e996f9a80e93debb0d34bbe682727c947eb0019ba889ab1b4886eb620f68783a *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
0d3e3242b0d4b8c67702390e13730f0887b9bac20adb2ac4da4cfd02df59ffc5 *tests/CritterCabs.Fleet.Specs/Known.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-25 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- AGENTS.md README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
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
+2. Find a free cab: the first call between the services. Met on 2026-12-25.
+| 3 | 2 | 2026-12-25 | The third slice of the ride, Find a free cab, built in Fleet with its 19 specs green, and the first call between the services: good state 2 |
-| 2, a ride | Find a free cab, in Fleet | Handed off, 19 specs |
+| 2, a ride | Find a free cab, in Fleet | Green, 19 specs |
```

4. **The build.** No warnings, no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  Restored C:\Code\CritterCabs\src\CritterCabs.Contracts\CritterCabs.Contracts.csproj (in 1.17 sec).
  Restored C:\Code\CritterCabs\src\CritterCabs.Fleet\CritterCabs.Fleet.csproj (in 1.17 sec).
  Restored C:\Code\CritterCabs\src\CritterCabs.Dispatch\CritterCabs.Dispatch.csproj (in 1.17 sec).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\CritterCabs.Fleet.Specs.csproj (in 1.17 sec).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\CritterCabs.Dispatch.Specs.csproj (in 1.17 sec).
  Restored C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\CritterCabs.EndToEnd.Specs.csproj (in 1.18 sec).
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:09.00
$ echo $?
0
```

5. **The tests.** 233 in all: 124 passed, 109 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+4/x0/?0] (8s 065ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+23/x0/?49] (13s 801ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+97/x0/?60] (11s 040ms)

  total: 233
  failed: 0
  succeeded: 124
  skipped: 109
  duration: 14s 016ms
```

The 19 specs, under `FreeCab` in `$S/specs.txt`, without their color codes:

```text
Feature: FreeCab
═════════════════

  counts from a lapse when it then loses a ride OK
  ───────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:30
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:30:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:30:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil: 2027-01-04T07:58:30.0000000+00:00,       │
│   │               │ OfferedAt: 2027-01-04T07:58:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58:20
    ✓ And   the Cab stream has already recorded OfferAccepted(CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, AcceptedAt:
2027-01-04T07:58:20.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-04 07:59
    ✓ And   the Cab stream has already recorded CabReleased(CabId: #Cab, RideId: #Ride2, Reason: "Customer cancelled", ReleasedAt:
2027-01-04T07:59:00.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(2ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (5ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 25, Wrongs: 0, Errors: 0
  Duration: 63ms (steps 41ms)


  counts waiting by fleet s own clock OK
  ─────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 07:00
    ✓ And   the Cab stream has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 22ms)


  counts waiting from when the cab entered the zone OK
  ───────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Station", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:00
    ✓ And   the Cab stream has already recorded ZoneEntered(CabId: #Cab, ShiftId: #Shift, Zone: "Harbour", EnteredAt:
2027-01-04T07:00:00.0000000+00:00) (7ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 19, Wrongs: 0, Errors: 0
  Duration: 51ms (steps 30ms)


  finds a cab again after its drop off OK
  ──────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:30
    ✓ And   the Cab stream has already recorded OfferReceived (4ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:30:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:30:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:30:10
    ✓ And   the Cab stream has already recorded OfferAccepted(CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt:
2027-01-04T07:30:10.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-04 07:30:11
    ✓ And   the Cab stream has already recorded RideConfirmed(CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt:
2027-01-04T07:30:11.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 07:35
    ✓ And   the Cab stream has already recorded CustomerPickedUp(CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T07:35:00.0000000+00:00)
(6ms)
    ✓ And   the current time is 2027-01-04 07:50
    ✓ And   the Cab stream has already recorded CustomerDroppedOff(CabId: #Cab, RideId: #Ride, DroppedOffAt:
2027-01-04T07:50:00.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (1ms)
    ✓ Then  the FreeCab matches (1ms)
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 07:50:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 23, Wrongs: 0, Errors: 0
  Duration: 57ms (steps 38ms)


  finds a cab at the second its offer s time is over OK
  ────────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:30
    ✓ When  Dispatch asks for a cab in Harbour, and names a cab that was asked already (1ms)
    ✓ Then  the FreeCab matches (1ms)
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 08:00:30 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 15, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 16ms)


  finds a cab that was asked already when no other is free OK
  ────────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  Dispatch asks for a cab in Harbour, and names a cab that was asked already (1ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 08:00:30 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 15, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 16ms)


  finds no cab OK
  ──────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:50
    ✓ And   the Cab stream has already recorded ShiftEnded(CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T07:50:00.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  no cab is found
        ✓ cab: none

  Succeeded with Rights: 9, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 17ms)


  finds no cab when the only free one said no OK
  ─────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ And   the Cab stream has already recorded OfferDeclined(CabId: #Cab, OfferId: #Offer, RideId: #Ride, DeclinedAt:
2027-01-04T08:00:10.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  Dispatch asks for a cab in Harbour, and names a cab that said no, and names a cab that was asked already (2ms)
    ✓ Then  no cab is found
        ✓ cab: none

  Succeeded with Rights: 11, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 22ms)


  finds the cab that has waited longest in the zone OK
  ───────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (8ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:00:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 24ms)


  keeps a cab s place when it loses a ride OK
  ──────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:58:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:58:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58:20
    ✓ And   the Cab stream has already recorded OfferAccepted(CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt:
2027-01-04T07:58:20.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 07:59
    ✓ And   the Cab stream has already recorded CabReleased(CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt:
2027-01-04T07:59:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (1ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:00:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 23, Wrongs: 0, Errors: 0
  Duration: 54ms (steps 34ms)


  keeps its place when it reports the same zone again OK
  ────────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:00
    ✓ And   the Cab stream has already recorded ZoneEntered(CabId: #Cab, ShiftId: #Shift, Zone: "Harbour", EnteredAt:
2027-01-04T07:00:00.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (5ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:00:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 19, Wrongs: 0, Errors: 0
  Duration: 46ms (steps 26ms)


  leaves out a cab whose driver said no to this ride OK
  ────────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour, and names a cab that said no (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 40ms (steps 21ms)


  leaves out a cab with a ride OK
  ──────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:59
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:59:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:59:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:59:10
    ✓ And   the Cab stream has already recorded OfferAccepted(CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt:
2027-01-04T07:59:10.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (5ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (1ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 21, Wrongs: 0, Errors: 0
  Duration: 48ms (steps 28ms)


  leaves out a cab with an open offer OK
  ─────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:59:50
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:20.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:59:50.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (5ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 19, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 24ms)


  looks for a cab that was not asked yet first OK
  ──────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Airport", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour, and names a cab that was asked already (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Airport
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 39ms (steps 21ms)


  looks in the other zones when the zone is empty OK
  ─────────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Station", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Airport", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (1ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ CabNumber: 12
        ✓ Zone: Station
        ✓ WaitingSince: 01/04/2027 06:00:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 43ms (steps 21ms)


  looks in the ride s own zone first OK
  ────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (7ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Airport", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 22ms)


  sends a cab that can t come to the back OK
  ─────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (16ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58
    ✓ And   the Cab stream has already recorded OfferReceived (6ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:58:30.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:58:00.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58:20
    ✓ And   the Cab stream has already recorded OfferAccepted(CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt:
2027-01-04T07:58:20.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-04 07:59
    ✓ And   the Cab stream has already recorded CabReleased(CabId: #Cab, RideId: #Ride, Reason: "Cab can't come", ReleasedAt:
2027-01-04T07:59:00.0000000+00:00) (6ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(3ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (5ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (47ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 23, Wrongs: 0, Errors: 0
  Duration: 117ms (steps 93ms)


  sends a cab to the back after a no or a lapse OK
  ───────────────────────────────────────────────────────
    ✓ Given the current time is 2027-01-01 09:00
    ✓ And   the Cab stream has already recorded CabCommissioned(CabId: #Cab, CabNumber: 12, CommissionedAt:
2027-01-01T09:00:00.0000000+00:00) (3ms)
    ✓ And   the current time is 2027-01-04 06:00
    ✓ And   the Cab stream has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:          │
│   │              │ 2027-01-04T06:00:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:58:50
    ✓ And   the Cab stream has already recorded OfferReceived (5ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                               │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:59:20.0000000+00:00,         │
│   │               │ OfferedAt: 2027-01-04T07:58:50.0000000+00:00                                                                         │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 07:59
    ✓ And   the Cab stream has already recorded OfferDeclined(CabId: #Cab, OfferId: #Offer, RideId: #Ride, DeclinedAt:
2027-01-04T07:59:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-01 09:00
    ✓ And   Cab #Cab2 has already recorded CabCommissioned(CabId: #Cab2, CabNumber: 7, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00)
(2ms)
    ✓ And   the current time is 2027-01-04 06:30
    ✓ And   Cab #Cab2 has already recorded ShiftStarted (6ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event        │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ShiftStarted │ CabId: #Cab2, CabNumber: 7, ShiftId: #Shift2, DriverId: #Driver2, DriverNumber: 9, Zone: "Harbour", StartedAt:        │
│   │              │ 2027-01-04T06:30:00.0000000+00:00                                                                                     │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  Dispatch asks for a cab in Harbour (2ms)
    ✓ Then  the FreeCab matches
        ✓ FreeCab: FreeCab
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ CabNumber: 7
        ✓ Zone: Harbour
        ✓ WaitingSince: 01/04/2027 06:30:00 +00:00
        ✓ HasRide: False
        ✓ HoldsUntil: NULL

  Succeeded with Rights: 21, Wrongs: 0, Errors: 0
  Duration: 49ms (steps 29ms)
```

6. **The steps.** All 93 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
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

7. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-2.md --base BASE --against HEAD
docs/handoffs/box-3-pass-2.md at d6d495e, against docs/handoffs/template.md at d6d495e
docs/handoffs/box-3-pass-2.md:396: note: same at bc5ca52: src/CritterCabs.Contracts/CritterCabs.Contracts.csproj
docs/handoffs/box-3-pass-2.md:397: note: same at bc5ca52: src/CritterCabs.Contracts/Protos/fleet.proto
docs/handoffs/box-3-pass-2.md:398: note: same at bc5ca52: src/CritterCabs.Contracts/Zones.cs
docs/handoffs/box-3-pass-2.md:399: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
docs/handoffs/box-3-pass-2.md:400: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
docs/handoffs/box-3-pass-2.md:401: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabRide/OfferTime.cs
docs/handoffs/box-3-pass-2.md:402: note: same at bc5ca52: src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
docs/handoffs/box-3-pass-2.md:403: note: same at bc5ca52: src/CritterCabs.Dispatch/Program.cs
docs/handoffs/box-3-pass-2.md:404: note: same at bc5ca52: tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
docs/handoffs/box-3-pass-2.md:405: note: same at bc5ca52: tests/CritterCabs.Fleet.Specs/EveryCall.cs
docs/handoffs/box-3-pass-2.md:406: note: same at bc5ca52: tests/CritterCabs.Fleet.Specs/FleetHost.cs
docs/handoffs/box-3-pass-2.md:407: note: same at bc5ca52: tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
docs/handoffs/box-3-pass-2.md:408: note: same at bc5ca52: tests/CritterCabs.EndToEnd.Specs/CritterCabs.EndToEnd.Specs.csproj
docs/handoffs/box-3-pass-2.md:409: note: same at bc5ca52: tests/CritterCabs.EndToEnd.Specs/BothServices.cs
docs/handoffs/box-3-pass-2.md:410: note: same at bc5ca52: tests/CritterCabs.EndToEnd.Specs/AskingFleet.cs
docs/handoffs/box-3-pass-2.md:411: note: same at bc5ca52: CritterCabs.slnx
docs/handoffs/box-3-pass-2.md:412: note: same at bc5ca52: src/CritterCabs.Dispatch/CritterCabs.Dispatch.csproj
docs/handoffs/box-3-pass-2.md:413: note: same at bc5ca52: src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
docs/handoffs/box-3-pass-2.md:414: note: same at bc5ca52: src/CritterCabs.Fleet/CritterCabs.Fleet.csproj
docs/handoffs/box-3-pass-2.md:415: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-2.md:416: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs
docs/handoffs/box-3-pass-2.md:417: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabShift/EnterZone.cs
docs/handoffs/box-3-pass-2.md:418: note: same at bc5ca52: src/CritterCabs.Fleet/Features/CabShift/StartShift.cs
docs/handoffs/box-3-pass-2.md:419: note: same at bc5ca52: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-3-pass-2.md:420: note: same at bc5ca52: tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
docs/handoffs/box-3-pass-2.md:421: note: same at bc5ca52: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-3-pass-2.md:422: note: same at bc5ca52: tests/CritterCabs.Fleet.Specs/Known.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 51825642986](https://github.com/erikshafer/CritterCabs/actions/runs/51825642986) passed at `bc5ca52`, the last commit pushed before this Summary was written. It too had 124 passed, 109 skipped and none failed.

### Deviations

1. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
2. **The pull request was opened before the skills' review and this report,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
3. **Two commands more than the handoff names.** To check what a skill says of gRPC clients, `wolverine-diagnostics codegen-preview` was run on Dispatch for `AskForCab` and on Fleet for `CabWanted`. It prints the code that Wolverine generates. Both were given addresses where nothing listens, so no database and no Fleet was reached, and no file changed.
4. **The pull request's body leaves out the text of the 19 specs under check 5,** and links to this report for it. With it the body would be longer than GitHub allows, 65,536 characters.

### Spent against projected

- **Wall-clock:** About 4 minutes, from the plan's commit to this report. Projected: 5 to 15.
- **Compute:** As projected: one build, one spec run with three PostgreSQL containers, and `handoff-lint` once. The two previews came on top, at about two seconds.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The ten JasperFx skills took the largest part of it.
- **The record:** 12 new files, this report among them, 20 edited ones and two deleted, in six commits, with one pull request, as projected.
- **Scope:** The 34 paths, as projected.
- **Account usage:** One short session, no subagents, as projected.
