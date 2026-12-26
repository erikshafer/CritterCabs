# Box 3 · pass 4 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the nine files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its eighteen files with its command, check all 27 hashes, and commit the eighteen.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-25 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on sagas, scheduled messages, error handling, gRPC, actors, projections, event metadata and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 20 minutes. Box 3's pass 3, the last like pass, took about 5 minutes from the plan's commit to its report. This one has more specs to run and more skills to read.
- **Compute:** One build, one spec run with its PostgreSQL containers and one start of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 5 new files, this report among them, and 26 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 31 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `50ba88e`.
- The nine files were placed with the handoff's command in Git Bash and committed as `bf4c067`. Four are new, and five were written over.
- The patch was applied with the handoff's command. It printed nothing and exited 0. Its eighteen files were committed as `3416ce1`. All 27 hashes matched.
- The three docs files were edited, with 2026-12-25 as the day, and committed as `f7e6a7c`. Every line to be replaced was there word for word, once.
- Checks 1 to 8 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC. The suite took 43 seconds there.

One thing in the handoff's text is not right: its table of edits says that nine points come in place of "The saga finds a ride that the endpoint started" in `docs/event-model/README.md`. Its lines give eleven, and those were placed.

The trials with 30 cabs and 60 rides, the kills of PostgreSQL, the 52 faults and the 20 runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

The end-to-end tests start the company through the AppHost. The PC still has `aspire` 13.3.5 on its PATH, as pass 3's report says.

### What the skills found

None of these changed a file. All come from reading the skills beside the code. None was tried.

- **A ride can still lose its next step, if it loses four times in a row.** Dispatch handles a message again three times when another one reached the ride first. After that it goes to the dead letters, and a comment in `Program.cs` says what that means: nobody looks for a cab any more. `critterstack-troubleshooting-concurrency` ends the same rule with `.Then.ScheduleRetry(...)`, which tries once more, later. It takes four collisions on one ride in about 1.3 seconds, so it is unlikely. The three tries are ruled, so this is Erik's to weigh.
- **Two failures in one save would get past that rule.** The same skill says that Marten throws an `AggregateException` when a save collects more than one failure, and that the rule then needs `OnInnerException`. The rule for a database that is away looks at the inner exception. The one for two messages at once doesn't. The test `A_lapse_loses_to_a_cancellation` shows that the ordinary case comes as a single exception.
- **The last wait of that rule is long for its kind.** The skill advises a few hundred milliseconds at most, since the message holds its place in the queue meanwhile. The rule's last wait is 1 second.
- **The timers are plain scheduled messages, not `TimeoutMessage`.** `wolverine-handlers-sagas` prefers the latter, mostly since it ends quietly when the saga is gone. A ride is never deleted, and the lapse is due by the offer's own end, which a type can't hold. So the skill's reason doesn't apply here. The saga's ids, its `OutgoingMessages` and its check on arrival are as the skills advise.
- **`SendOffer` catches its own failure,** which `wolverine-messaging-resiliency-policies` calls an anti-pattern. Here the retry has to stop when the offer's time is over, and the comment in the code says so.
- **The database rule tries for ever,** which the same skill warns of for an outside service with no circuit breaker. It is ruled, waits up to 5 seconds between tries, and covers only PostgreSQL.
- **The ids on events are set as `wolverine-integrations-critterwatch-setup` asks.** The same skill says that documents have ids of their own, which stay off. CritterWatch's filters on documents, such as a `Ride` or a `Cab`, stay empty without them. Its conversation view needs only the ones on events.
- **`FreeCab` goes by the time at which Fleet recorded an event.** `marten-projections-single-stream` warns of doing so by mistake. Here it is on purpose, and the class says so.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft. The five that the handoff names stand as they are.
- **`wolverine-integrations-grpc` repeats what the handoff found to be wrong.** It says that a `Validate` in the service class runs only for its own request, and advises that form. The handoff found that WolverineFx.Grpc 7.4.2 runs each before every call, and that two of them don't compile. The skill should change with the docs.
- **`critterstack-sdd-bobcat-authoring` and Wolverine's own code comments** say that `ThenMessageScheduled` with a delay means "no sooner than" that delay. The handoff found that it lets a whole minute pass. That belongs in the draft on it.
- **That skill doesn't know three steps that the specs use:** `ThenNothingCaused`, `WhileActingOn` and `ThenNotDeadLettered`. All three are in WolverineFx.Bobcat 7.4.2.
- **The skill on actors is not on Erik's PC.** `wolverine-handlers-sagas` points to `wolverine-handlers-actors`, which is not installed, so the cab's side was not reviewed against a skill on actors. `agentskills-cli update` doesn't add skills that are new in a release.

## Constraints

- Only the 31 paths of check 1 were touched. No pin moved, and the other slices, the other specs, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling puts its hidden comment and its "Requested by" line on top of the pull request's body.
- Only what the pass started was stopped. After the tests no container, volume or network was left that was not there before. The compiler's background process, which the build had started, was stopped by its id at the end. Another project's PostgreSQL container was running before and was left alone.
- The saved test files of the `expert-review` skill were left in place. Git ignores them, so none is in a commit.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 05:05:15 | `handoff-lint` | This handoff at `78d0bad`, and the 27 files at `f7e6a7c` | Nothing | No findings, exit 0 |
| 05:06:25 | `wolverine-handlers-sagas` | `Ride.cs`, `RequestRide.cs` | Nothing | It prefers `TimeoutMessage`, for a reason that doesn't apply to a ride |
| 05:06:25 | `wolverine-messaging-scheduled-messages` | `Ride.cs`, `SendOffer.cs`, Dispatch's `Program.cs` | Nothing | As it advises: saved, returned by the handler, and checked on arrival |
| 05:06:25 | `wolverine-messaging-resiliency-policies` | Dispatch's `Program.cs`, `SendOffer.cs` | Nothing | A catch inside a handler and a retry without end, both on purpose |
| 05:06:25 | `wolverine-integrations-grpc` | `FleetGrpcService.cs`, `ReceiveOffer.cs`, `FreeCab.cs`, `SendOffer.cs` | Nothing | Its text on `Validate` is wrong for 7.4.2, by the handoff's trial |
| 05:06:25 | `marten-projections-single-stream` | `FreeCab.cs` | Nothing | Its warning on an event's time is met on purpose |
| 05:06:25 | `critterstack-troubleshooting-concurrency` | Dispatch's `Program.cs`, `TwiceOrAtOnce.cs` | Nothing | No later try after the third, two failures in one save, and a long last wait |
| 05:06:42 | `wolverine-integrations-critterwatch-event-query`, its first half | Both `Program.cs` | Nothing | The two ids are what its filters need |
| 05:06:42 | `wolverine-integrations-critterwatch-setup`, its part on the store's settings | Both `Program.cs` | Nothing | The events' ids are right. The documents' are off |
| 05:06:43 | `critterstack-sdd-bobcat-authoring`, its parts on steps, the clock, messages and false greens | `FindCabSpecs.cs`, `LapseOfferSpecs.cs`, `ReceiveOfferSpecs.cs`, `DispatchSpec.cs`, `TwiceOrAtOnce.cs` | Nothing | Three steps that it doesn't know, and its text on `ThenMessageScheduled` |
| 05:06:53 | `critterstack-arch-new-project-wolverine-marten`, its part on event metadata | Both `Program.cs` | Nothing | As it advises |

The times are those of the commands that read the skills. These come close and were not used: `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs` and `critterstack-sdd-event-model-import`, which write specs, code and models rather than review them; `marten-projections-raise-side-effects`, `marten-projections-multi-stream`, `marten-projections-composite`, `marten-projections-event-enrichment`, `marten-projections-flat-table`, `critterstack-troubleshooting-projections` and `critterstack-projection-troubleshooting`, on kinds of projections that are not here or on ones that fail; `wolverine-http-sagas`, since no endpoint reaches the saga itself; `wolverine-messaging-recurring-schedules` and `wolverine-integrations-critterwatch-scheduled-messages`, on fixed schedules and on a console that runs; `wolverine-messaging-handler-idempotency` and `wolverine-messaging-logical-deduplication`, since the offer's id is ruled as the key; and `wolverine-testing-with-tunit`, on TUnit without Bobcat.

## Summary

**A ride now looks for a cab and offers itself to one, on Erik's PC as in the cloud.** All 27 hashes match, the build has no warnings, 173 tests pass, none fail, and the ride's other 84 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass.

Three things are good to know:

- **Every ride still ends without a cab,** as the handoff says. The driver can't say yes until the next session.
- **A ride that loses four collisions in a row still has no next step.** One of the skills ends the rule in Dispatch's `Program.cs` with a later try. It is unlikely, was not tried, and the three tries are ruled. It is under Context, for Erik to weigh.
- **The skill on Wolverine's actors is not installed on the PC,** so the cab's side was reviewed without it.

### Verified

`BASE` is `78d0bade13cacba5dba4e3a3e68422d2543d3497`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `f7e6a7c`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 31 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-4-report.md
docs/state.md
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Program.cs
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/Known.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
tests/CritterCabs.Fleet.Specs/Known.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

2. **The hashes.** All 27 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 27 files>
82b386e4f81cd71ec2f60ca8e07de2563217d2d304050fd27533fb721e08015e *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
7a46b600833502228f81c4d58929c5e8a3d1e62abd447de697b9a4144da8196f *src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
29adb758dd9b8b997df76324e57df44cc6a57e903d3c9921fd38ece1af26b464 *src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
0c0250cecea60c029bb43d453f5a856e1aa83cd1fed7593623119cae24241039 *tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
c69fc4e9037b0220c1d1c8efc3ecf8629e380c958358413c2180a26fa671bc9a *tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
2e3ed505ba075a41fa9ad813403719ccb4facd549855a11b9241a368e8b8eb23 *tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
1c004c0ec7a1d94e24ea110217a9fb75052dcb32e0f5fb50b0ed6f0e30069830 *tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
351840593348340171275004e62c81c382c2687bfba0ae9babb9ebd177b8aaf5 *tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
2d22eb447e6a5be850a95fc64dec591c05092eed73b4cb0c9f58c557229d6a7d *tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
16fac2a371a4bad0dad7b140cfd74437c607a14a026729353351ba4a1726544c *src/CritterCabs.Contracts/Protos/fleet.proto
ee7cc667ca3e4ccef06f32f2bfe4b27d2fe826b19960e6822405a169c2e5efcd *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
e85bf1051db48ebdc6257620959999dfd98363cf5f7c42ed0b95c5237a81de7e *src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
f9fa40332805f92ca2ebe126677aecd17d69ea84e7aae0c6aeff7b9eb44198f4 *src/CritterCabs.Dispatch/Program.cs
d6c13b207d1c1862187bd5dbcf42231e3e965797fef26533fc0a2459749edfae *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
409edbfe16b004027359ca8af254000bf12f8aac87c4d7f5506439d325458112 *src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
bb349c803938883307283c0ac00065332f5e3a72a874d6fc0ed4eedddb131e8e *src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
9b95fdab9cc153a95120bbbd7d99f982bb3b59283c2ec1f697fba455b5a67a23 *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
9d12a54a3522ee7a7e8eed82ab45b7975028667b19477f0e92fec6835b269ac8 *src/CritterCabs.Fleet/Program.cs
ea1f416662c220d3e2df6ce7bafb519114d935a64fd34c081d9ca696ac97ab52 *tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
3e47e7c52b191e9ca18c943670c0227820a2ee13914b34a939fa68843ad87430 *tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
4e9d1cd781f2fade61be3d7fb0ad2ee9e95dea23560c6033d0b5cd6daf4df083 *tests/CritterCabs.Dispatch.Specs/Known.cs
81c6f7c05822c1a47f26fe44eb994cc0a26a6630dd4dd1d9affe282180f655d1 *tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
ae15c8a185d3ba266ed69349b295a92330dbca7a5f31c501ef4f5b3018f7e52a *tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
a26cb16f65feeae635fefd3d662129ddce00cc852670fdefd6268e24a40e7ed0 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
e78f8be97ba51823e4c0ea65df07b1f4225dd8955ccfab810fca00f00a291222 *tests/CritterCabs.Fleet.Specs/EveryCall.cs
c0bcf18fe7883676e75111734f61ed49fb866952287cf5dc66fd9cd4b835ecb6 *tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
50841e89b798b9cb9b8a8222754db239ded671479e399e51549353adcae1f191 *tests/CritterCabs.Fleet.Specs/Known.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-25 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Three of them are built, Request a ride and See a ride in Dispatch and Find a free cab in Fleet, and their 32 specs pass. The other 109 are pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch can ask Fleet for a free cab by gRPC, but no ride does so yet, so no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Six of them are built, and their 63 specs pass: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 84 are pending. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. The driver can't say yes yet, so each offer lapses, and no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch and puts an offer to it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and looks for a cab until its time is over, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
-- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
+- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded, by the act or by what it led to. A message that records nothing goes unseen there. `ThenNoMessageSent<T>()` sees it. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
-Request a ride, See a ride and Find a free cab are built. The other 15 slices are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Six slices are built: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 12 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **The ride's snapshot.** The endpoint reads it to know a ride that was asked for already. Wolverine registers the snapshot of an event-sourced saga by itself, but only once the saga handles a message. The ride handles none yet, so `Program.cs` registers it. The line does no harm once the ride has a handler, as a trial showed.
-- **The saga finds a ride that the endpoint started.** In a trial the endpoint also sent a `FindCab`, and a handler for it on the ride recorded `NoCabFound`. It found the ride by the message's `RideId` for every one of 60 rides.
+- **The ride's snapshot.** The endpoint reads it to know a ride that was asked for already. Wolverine registers the snapshot of an event-sourced saga by itself, once the saga handles a message.
+- **An offer, as built.** The request saves a first `FindCab` together with the ride. The ride then asks Fleet, and the answer makes the offer. The event, the message to Fleet and the timer of the lapse are saved together. A handler on the ride returns its messages in `OutgoingMessages`, since Wolverine saves anything else that a saga returns as an event.
+- **A ride always has a next step that is saved.** Each search saves the next one, 30 seconds on, together with the question to Fleet. If the ride has an offer by then, that look finds it open and does nothing, and the lapse goes on with the ride. It can't wait for Fleet's answer: when PostgreSQL stops while the question is out, Wolverine 7.4.2 tries for 0.4 seconds to save the answer, then drops it and counts the question as handled. In a trial 13 to 20 of 60 rides were forgotten that way, and none since.
+- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride.
+- **What a ride ignores.** It looks for a cab only while `Looking` is true, which each event of the ride sets. So a second search, a second answer of Fleet's and the timer of an old offer all find that the ride has moved on.
+- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **The cab's end of an offer, as built.** An ordinary handler takes the call, checks the saved cab, and answers a refusal at once. Otherwise it sends `ReceiveOffer` to the cab, and answers when that message is saved, before the cab has acted. The cab then judges the offer again with the same method, `WhyNot`.
+- **A check of a gRPC call** goes beside its handler and throws an `ArgumentException`, which the caller gets as `InvalidArgument`. In the class for the `.proto` file, WolverineFx.Grpc 7.4.2 runs each check before every call. With two calls of different types that doesn't compile.
+- **Which request caused an event.** Marten saves two ids with each event, in both services. The correlation id is the same from the customer's request to the cab's `OfferReceived`. The causation id is the id of the message that made the event, and is empty for one that an endpoint saves itself.
+- **What a spec of a call can't see.** Wolverine 7.4.2 stamps a call with the machine's clock. When the spec's clock is ahead of it, a tracked call ignores all that it caused, so "nothing caused" passes whatever happened. The specs of Put the offer to the cab hand in the request as a message instead, and make the call itself only for the text of a refusal.
+- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. `docs/open-items.md` has the numbers, under Take a cab's no.
+- **When a spec says something is due.** `ThenMessageScheduled` finds a wrong only when the message is due more than a minute too early, so 30 seconds and 36 look the same. `ThenDue` in `DispatchSpec` asks for the exact second.
-Box 3: seven sessions, two spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 14 of the ride's 18 slices.
+Box 3: seven sessions, three spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 14 of the ride's 18 slices.
-3. Offer the ride to a cab, Put the offer to the cab, and Let an offer lapse.
+3. Offer the ride to a cab, Put the offer to the cab, and Let an offer lapse. Met on 2026-12-25.
+| 3 | 3 | 2026-12-25 | Three more slices of the ride, Offer the ride to a cab, Put the offer to the cab and Let an offer lapse, built with their 29 specs green, and two more in Find a free cab: good state 3 |
-| 2, a ride | Find a free cab, in Fleet | Green, 19 specs, and two more handed off |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Handed off, 29 specs |
+| 2, a ride | Find a free cab, in Fleet | Green, 21 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 29 specs |
```

4. **The build.** No warnings, no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  All projects are up-to-date for restore.
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.AppHost -> C:\Code\CritterCabs\src\CritterCabs.AppHost\bin\Debug\net11.0\CritterCabs.AppHost.dll
  CritterCabs.Console -> C:\Code\CritterCabs\src\CritterCabs.Console\bin\Debug\net11.0\CritterCabs.Console.dll
  CritterCabs.Dispatch -> C:\Code\CritterCabs\src\CritterCabs.Dispatch\bin\Debug\net11.0\CritterCabs.Dispatch.dll
  CritterCabs.Fleet -> C:\Code\CritterCabs\src\CritterCabs.Fleet\bin\Debug\net11.0\CritterCabs.Fleet.dll
  CritterCabs.EndToEnd.Specs -> C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll
  CritterCabs.Dispatch.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll
  CritterCabs.Fleet.Specs -> C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:08.53
$ echo $?
0
```

5. **The tests.** 257 in all: 173 passed, 84 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+10/x0/?0] (42s 747ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+45/x0/?35] (19s 892ms)
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+118/x0/?49] (15s 414ms)

  total: 257
  failed: 0
  succeeded: 173
  skipped: 84
  duration: 43s 013ms
```

The text of the 29 specs, under `ReceiveOffer`, `FindCab` and `LapseOffer` in `$S/specs.txt`, without their color codes:

```text
Feature: ReceiveOffer
══════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:05
    ✓ When  RideOffer is received (9ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReceiveOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 39ms (steps 13ms)


  does nothing when it comes again after the yes OK
  ────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:15
    ✓ When  RideOffer is received (9ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReceiveOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 40ms (steps 15ms)


  ignores an offer at the second its time is over OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:30
    ✓ When  RideOffer is received (10ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReceiveOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 15ms)


  ignores an offer that got past the check OK
  ──────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:29.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:59.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  ReceiveOffer is received (57ms)
╭───┬──────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message      │ values                                                                                                                │
├───┼──────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ ReceiveOffer │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,        │
│   │              │ SentAt: 2027-01-04T08:00:00.0000000+00:00                                                                             │
╰───┴──────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReceiveOffer is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 89ms (steps 62ms)


  ignores an offer whose time is over OK
  ─────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:01
    ✓ When  RideOffer is received (8ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReceiveOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 13ms)


  puts a second offer of the same ride to the cab OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  RideOffer is received (13ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-e8a0-7000-8000-0000000000f4", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049666, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049636, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferReceived is emitted on the Cab stream #Cab
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride, Zone: "Harbour", HoldsUntil:                                 │   OK    │
│   │               │ 2027-01-04T08:01:06.0000000+00:00, OfferedAt: 2027-01-04T08:00:36.0000000+00:00                            │         │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 43ms (steps 18ms)


  puts the offer to a free cab OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (13ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferReceived is emitted on the Cab stream #Cab
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil:                                  │   OK    │
│   │               │ 2027-01-04T08:00:30.0000000+00:00, OfferedAt: 2027-01-04T08:00:00.0000000+00:00                            │         │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 45ms (steps 18ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (2ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c99", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  Fleet refuses the offer: There is no such cab (2ms)
        ✓ reason: There is no such cab
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 4ms)


  refuses a cab that has a ride OK
  ───────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:59:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T07:59:10.0000000+00:00                         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (1ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  Fleet refuses the offer: Cab 12 has a ride (2ms)
        ✓ reason: Cab 12 has a ride
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 7ms)


  refuses a cab that has another offer OK
  ──────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:20.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:50.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (1ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  Fleet refuses the offer: Cab 12 has another offer (2ms)
        ✓ reason: Cab 12 has another offer
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 8ms)


  refuses a cab that is not on shift OK
  ────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, ShiftEnded (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T07:50:00.0000000+00:00                                           │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (7ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  Fleet refuses the offer: Cab 12 is not on shift (3ms)
        ✓ reason: Cab 12 is not on shift
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 14ms)


  takes an offer at the second the last one s time is over OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:00.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:30.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (14ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049599, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferReceived is emitted on the Cab stream #Cab
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil:                                │   OK    │
│   │               │ 2027-01-04T08:00:30.0000000+00:00, OfferedAt: 2027-01-04T08:00:00.0000000+00:00                            │         │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 19ms)


  takes an offer on a new shift whatever the last one left open OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, ShiftEnded, ShiftStarted (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:20.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:50.0000000+00:00                                                                       │
│ 4 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T07:59:55.0000000+00:00                                           │
│ 5 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift2, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:      │
│   │                 │ 2027-01-04T07:59:58.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (12ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferReceived is emitted on the Cab stream #Cab
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil:                                │   OK    │
│   │               │ 2027-01-04T08:00:30.0000000+00:00, OfferedAt: 2027-01-04T08:00:00.0000000+00:00                            │         │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 18ms)


  takes an offer once the last one is over OK
  ──────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T07:59:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T07:59:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  RideOffer is received (13ms)
╭───┬───────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message   │ values                                                                                                                   │
├───┼───────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideOffer │ OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", CabId:                  │
│   │           │ "01a2d07a-3680-7000-8000-000000000c12", Zone: "Harbour", HoldsUntil: Timestamp(Seconds: 1799049630, Nanos: 0), SentAt:   │
│   │           │ Timestamp(Seconds: 1799049600, Nanos: 0)                                                                                 │
╰───┴───────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferReceived is emitted on the Cab stream #Cab
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferReceived │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil:                                │   OK    │
│   │               │ 2027-01-04T08:00:30.0000000+00:00, OfferedAt: 2027-01-04T08:00:00.0000000+00:00                            │         │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 18ms)


Feature: FindCab
═════════════════

  can ask a cab again after fleet refused OK
  ─────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferTurnedDown (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested   │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00           │
│ 2 │ RideOffered     │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00          │
│ 3 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Fleet", TurnedDownAt:                                  │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:41
    ✓ And   Fleet finds cab 12
    ✓ When  FindCab(RideId: #Ride) is received (11ms)
    ✓ Then  Dispatch names the cabs that said no, and the ones it asked already
        ✓ said no:
        ✓ asked already: 01a2d07a-3680-7000-8000-000000000c12
    ✓ And   RideOffered is emitted on the Ride stream #Ride (1ms)
╭───┬─────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                     │ Verdict │
├───┼─────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideOffered │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:01:11.0000000+00:00 │   OK    │
╰───┴─────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   the offer has an id of its own
        ✓ new id: True
    ✓ And   SendOffer(RideId: #Ride, OfferId: #Offer2, CabId: #Cab, Zone: "Harbour", HoldsUntil: 2027-01-04T08:01:11.0000000+00:00) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ OfferId: 01a2b0bc-70ef-7525-addb-fd7dab9d23c8
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Zone: Harbour
        ✓ HoldsUntil: 01/04/2027 08:01:11 +00:00
    ✓ And   LapseOffer is due at 08:01:17
        ✓ due: 2027-01-04T08:01:17.0000000+00:00
    ✓ And   FindCab is due at 08:01:11
        ✓ due: 2027-01-04T08:01:11.0000000+00:00
    ✓ And   Fleet gets the offer
        ✓ offer: { "offerId": "01a2b0bc-70ef-7525-addb-fd7dab9d23c8", "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId":
"01a2d07a-3680-7000-8000-000000000c12", "zone": "Harbour", "holdsUntil": "2027-01-04T08:01:11Z", "sentAt": "2027-01-04T08:00:41Z" }

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 44ms (steps 16ms)


  does nothing once a cab has the ride OK
  ──────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (8ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:41
    ✓ And   Fleet finds cab 7
    ✓ When  FindCab(RideId: #Ride) is received (5ms)
    ✓ Then  FindCab is handled (4ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 53ms (steps 17ms)


  does nothing while an offer is open OK
  ─────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ And   Fleet finds cab 7
    ✓ When  FindCab(RideId: #Ride) is received (4ms)
    ✓ Then  FindCab is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 8ms)


  gives up after 10 minutes OK
  ───────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested(RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt:
2027-01-04T08:00:00.0000000+00:00) (5ms)
    ✓ And   the current time is 2027-01-04 08:10
    ✓ And   Fleet finds cab 12
    ✓ When  FindCab(RideId: #Ride) is received (9ms)
    ✓ Then  NoCabFound is emitted on the Ride stream #Ride (1ms)
╭───┬────────────┬────────────────────────────────────────────────────────────┬─────────╮
│ # │ event      │ values                                                     │ Verdict │
├───┼────────────┼────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ NoCabFound │ RideId: #Ride, GaveUpAt: 2027-01-04T08:10:00.0000000+00:00 │   OK    │
╰───┴────────────┴────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 60ms (steps 15ms)


  looks again when no cab is free OK
  ─────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested(RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt:
2027-01-04T08:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 08:00
    ✓ When  FindCab(RideId: #Ride) is received (8ms)
    ✓ Then  nothing is caused
    ✓ And   FindCab is due at 08:00:30
        ✓ due: 2027-01-04T08:00:30.0000000+00:00

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 41ms (steps 12ms)


  offers it to the next cab after a lapse OK
  ─────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed (9ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ And   Fleet finds cab 7
    ✓ When  FindCab(RideId: #Ride) is received (12ms)
    ✓ Then  Dispatch names the cabs that said no, and the ones it asked already
        ✓ said no:
        ✓ asked already: 01a2d07a-3680-7000-8000-000000000c12
    ✓ And   RideOffered is emitted on the Ride stream #Ride
╭───┬─────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                     │ Verdict │
├───┼─────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideOffered │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │   OK    │
╰───┴─────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   the offer has an id of its own
        ✓ new id: True
    ✓ And   SendOffer(RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, Zone: "Harbour", HoldsUntil: 2027-01-04T08:01:06.0000000+00:00) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ OfferId: 01a2b0bc-708a-75ba-b9f5-76d5b6347942
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ Zone: Harbour
        ✓ HoldsUntil: 01/04/2027 08:01:06 +00:00
    ✓ And   LapseOffer is due at 08:01:12
        ✓ due: 2027-01-04T08:01:12.0000000+00:00
    ✓ And   FindCab is due at 08:01:06
        ✓ due: 2027-01-04T08:01:06.0000000+00:00
    ✓ And   Fleet gets the offer
        ✓ offer: { "offerId": "01a2b0bc-708a-75ba-b9f5-76d5b6347942", "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId":
"01a2d07a-3680-7000-8000-0000000000c7", "zone": "Harbour", "holdsUntil": "2027-01-04T08:01:06Z", "sentAt": "2027-01-04T08:00:36Z" }

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 54ms (steps 21ms)


  offers it to the next cab after a no OK
  ──────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferTurnedDown (157ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested   │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00           │
│ 2 │ RideOffered     │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00          │
│ 3 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver", TurnedDownAt:                                 │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ And   Fleet finds cab 7 (1ms)
    ✓ When  FindCab(RideId: #Ride) is received (450ms)
    ✓ Then  Dispatch names the cabs that said no, and the ones it asked already (1ms)
        ✓ said no: 01a2d07a-3680-7000-8000-000000000c12
        ✓ asked already: 01a2d07a-3680-7000-8000-000000000c12
    ✓ And   RideOffered is emitted on the Ride stream #Ride (10ms)
╭───┬─────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                     │ Verdict │
├───┼─────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideOffered │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:00:41.0000000+00:00 │   OK    │
╰───┴─────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   the offer has an id of its own
        ✓ new id: True
    ✓ And   SendOffer(RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:41.0000000+00:00) is sent
(3ms)
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ OfferId: 01a2b0bc-6ed6-7fd0-8bf4-9b2285f84284
        ✓ CabId: 01a2d07a-3680-7000-8000-0000000000c7
        ✓ Zone: Harbour
        ✓ HoldsUntil: 01/04/2027 08:00:41 +00:00
    ✓ And   LapseOffer is due at 08:00:47 (1ms)
        ✓ due: 2027-01-04T08:00:47.0000000+00:00
    ✓ And   FindCab is due at 08:00:41 (1ms)
        ✓ due: 2027-01-04T08:00:41.0000000+00:00
    ✓ And   Fleet gets the offer (60ms)
        ✓ offer: { "offerId": "01a2b0bc-6ed6-7fd0-8bf4-9b2285f84284", "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId":
"01a2d07a-3680-7000-8000-0000000000c7", "zone": "Harbour", "holdsUntil": "2027-01-04T08:00:41Z", "sentAt": "2027-01-04T08:00:11Z" }

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 811ms (steps 684ms)


  offers it to the same cab again when no other is free OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ And   Fleet finds cab 12
    ✓ When  FindCab(RideId: #Ride) is received (11ms)
    ✓ Then  Dispatch names the cabs that said no, and the ones it asked already
        ✓ said no:
        ✓ asked already: 01a2d07a-3680-7000-8000-000000000c12
    ✓ And   RideOffered is emitted on the Ride stream #Ride (1ms)
╭───┬─────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                     │ Verdict │
├───┼─────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideOffered │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │   OK    │
╰───┴─────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   the offer has an id of its own
        ✓ new id: True
    ✓ And   SendOffer(RideId: #Ride, OfferId: #Offer2, CabId: #Cab, Zone: "Harbour", HoldsUntil: 2027-01-04T08:01:06.0000000+00:00) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ OfferId: 01a2b0bc-70be-7243-9552-3824a5b15d7a
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Zone: Harbour
        ✓ HoldsUntil: 01/04/2027 08:01:06 +00:00
    ✓ And   LapseOffer is due at 08:01:12
        ✓ due: 2027-01-04T08:01:12.0000000+00:00
    ✓ And   FindCab is due at 08:01:06
        ✓ due: 2027-01-04T08:01:06.0000000+00:00
    ✓ And   Fleet gets the offer
        ✓ offer: { "offerId": "01a2b0bc-70be-7243-9552-3824a5b15d7a", "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId":
"01a2d07a-3680-7000-8000-000000000c12", "zone": "Harbour", "holdsUntil": "2027-01-04T08:01:06Z", "sentAt": "2027-01-04T08:00:36Z" }

  Succeeded with Rights: 17, Wrongs: 0, Errors: 0
  Duration: 47ms (steps 17ms)


  offers the ride to the cab fleet finds OK
  ────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested(RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt:
2027-01-04T08:00:00.0000000+00:00) (4ms)
    ✓ And   the current time is 2027-01-04 08:00
    ✓ And   Fleet finds cab 12
    ✓ When  FindCab(RideId: #Ride) is received (26ms)
    ✓ Then  RideOffered is emitted on the Ride stream #Ride (1ms)
╭───┬─────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                    │ Verdict │
├───┼─────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideOffered │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │   OK    │
╰───┴─────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   the offer has an id of its own
        ✓ new id: True
    ✓ And   SendOffer(RideId: #Ride, OfferId: #Offer, CabId: #Cab, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ OfferId: 01a2b0bc-701f-7df6-ba96-287c5093cc04
        ✓ CabId: 01a2d07a-3680-7000-8000-000000000c12
        ✓ Zone: Harbour
        ✓ HoldsUntil: 01/04/2027 08:00:30 +00:00
    ✓ And   LapseOffer is due at 08:00:36
        ✓ due: 2027-01-04T08:00:36.0000000+00:00
    ✓ And   FindCab is due at 08:00:30
        ✓ due: 2027-01-04T08:00:30.0000000+00:00
    ✓ And   Fleet gets the offer
        ✓ offer: { "offerId": "01a2b0bc-701f-7df6-ba96-287c5093cc04", "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "cabId":
"01a2d07a-3680-7000-8000-000000000c12", "zone": "Harbour", "holdsUntil": "2027-01-04T08:00:30Z", "sentAt": "2027-01-04T08:00:00Z" }

  Succeeded with Rights: 15, Wrongs: 0, Errors: 0
  Duration: 60ms (steps 31ms)


  stops looking when the ride is cancelled OK
  ──────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideCancelled (6ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                   │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00 │
│ 2 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:00:20.0000000+00:00              │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:30
    ✓ And   Fleet finds cab 12
    ✓ When  FindCab(RideId: #Ride) is received (4ms)
    ✓ Then  FindCab is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 42ms (steps 10ms)


Feature: LapseOffer
════════════════════

  does nothing once the ride is assigned OK
  ────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  LapseOffer(RideId: #Ride, OfferId: #Offer) is received (3ms)
    ✓ Then  LapseOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 7ms)


  does nothing once the ride is cancelled OK
  ─────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideCancelled (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:00:20.0000000+00:00               │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  LapseOffer(RideId: #Ride, OfferId: #Offer) is received (54ms)
    ✓ Then  LapseOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 84ms (steps 58ms)


  leaves a second offer to the same cab alone OK
  ─────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferTurnedDown, RideOffered (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested   │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00           │
│ 2 │ RideOffered     │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00          │
│ 3 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Fleet", TurnedDownAt:                                  │
│   │                 │ 2027-01-04T08:00:01.0000000+00:00                                                                                  │
│ 4 │ RideOffered     │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:32.0000000+00:00         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  LapseOffer(RideId: #Ride, OfferId: #Offer) is received (4ms)
    ✓ Then  LapseOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 38ms (steps 9ms)


  leaves the next cab s offer alone OK
  ───────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferTurnedDown, RideOffered (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested   │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00           │
│ 2 │ RideOffered     │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00          │
│ 3 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver", TurnedDownAt:                                 │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                                  │
│ 4 │ RideOffered     │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:00:41.0000000+00:00         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  LapseOffer(RideId: #Ride, OfferId: #Offer) is received (4ms)
    ✓ Then  LapseOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 8ms)


  lets the offer lapse after 36 seconds OK
  ───────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:36
    ✓ When  LapseOffer(RideId: #Ride, OfferId: #Offer) is received (14ms)
    ✓ Then  OfferLapsed is emitted on the Ride stream #Ride
╭───┬─────────────┬──────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                   │ Verdict │
├───┼─────────────┼──────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferLapsed │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00 │   OK    │
╰───┴─────────────┴──────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   FindCab(RideId: #Ride) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 51ms (steps 18ms)
```

6. **The steps.** All 124 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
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
  gives up after 10 minutes OK
  ignores a driver who got past the check OK
  ignores a position after the shift OK
  ignores a position from an earlier shift OK
  ignores a second shift that got past the check OK
  ignores a terminal that got past the check OK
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
  leaves a second offer to the same cab alone OK
  leaves out a cab released after its shift OK
  leaves out a cab whose driver said no to this ride OK
  leaves out a cab whose shift ended OK
  leaves out a cab with a ride OK
  leaves out a cab with an open offer OK
  leaves the next cab s offer alone OK
  leaves the next shift alone OK
  lets the offer lapse after 36 seconds OK
  lets the office end a shift OK
  lists each cab on shift OK
  looks again when no cab is free OK
  looks for a cab that was not asked yet first OK
  looks in the other zones when the zone is empty OK
  looks in the ride s own zone first OK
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
  refuses a cab that has a ride OK
  refuses a cab that has another offer OK
  refuses a cab that is not on shift OK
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
  stops looking when the ride is cancelled OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
```

7. **`handoff-lint`.** No findings, and 27 lines that say `same at`.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-4.md --base BASE --against HEAD
docs/handoffs/box-3-pass-4.md at 78d0bad, against docs/handoffs/template.md at 78d0bad
docs/handoffs/box-3-pass-4.md:863: note: same at f7e6a7c: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-3-pass-4.md:864: note: same at f7e6a7c: src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
docs/handoffs/box-3-pass-4.md:865: note: same at f7e6a7c: src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
docs/handoffs/box-3-pass-4.md:866: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
docs/handoffs/box-3-pass-4.md:867: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
docs/handoffs/box-3-pass-4.md:868: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
docs/handoffs/box-3-pass-4.md:869: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
docs/handoffs/box-3-pass-4.md:870: note: same at f7e6a7c: tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
docs/handoffs/box-3-pass-4.md:871: note: same at f7e6a7c: tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
docs/handoffs/box-3-pass-4.md:872: note: same at f7e6a7c: src/CritterCabs.Contracts/Protos/fleet.proto
docs/handoffs/box-3-pass-4.md:873: note: same at f7e6a7c: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-4.md:874: note: same at f7e6a7c: src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs
docs/handoffs/box-3-pass-4.md:875: note: same at f7e6a7c: src/CritterCabs.Dispatch/Program.cs
docs/handoffs/box-3-pass-4.md:876: note: same at f7e6a7c: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-4.md:877: note: same at f7e6a7c: src/CritterCabs.Fleet/Features/CabRide/FleetGrpcService.cs
docs/handoffs/box-3-pass-4.md:878: note: same at f7e6a7c: src/CritterCabs.Fleet/Features/CabRide/FreeCab.cs
docs/handoffs/box-3-pass-4.md:879: note: same at f7e6a7c: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-3-pass-4.md:880: note: same at f7e6a7c: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-3-pass-4.md:881: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
docs/handoffs/box-3-pass-4.md:882: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
docs/handoffs/box-3-pass-4.md:883: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/Known.cs
docs/handoffs/box-3-pass-4.md:884: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/RequestRideSpecs.cs
docs/handoffs/box-3-pass-4.md:885: note: same at f7e6a7c: tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
docs/handoffs/box-3-pass-4.md:886: note: same at f7e6a7c: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-3-pass-4.md:887: note: same at f7e6a7c: tests/CritterCabs.Fleet.Specs/EveryCall.cs
docs/handoffs/box-3-pass-4.md:888: note: same at f7e6a7c: tests/CritterCabs.Fleet.Specs/FreeCabSpecs.cs
docs/handoffs/box-3-pass-4.md:889: note: same at f7e6a7c: tests/CritterCabs.Fleet.Specs/Known.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 51900662309](https://github.com/erikshafer/CritterCabs/actions/runs/51900662309) passed at `f7e6a7c`, the last commit pushed before this Summary was written. It too had 173 passed, 84 skipped and none failed.

### Deviations

1. **Eleven points were placed where the handoff's table says nine,** in `docs/event-model/README.md`. The lines of the edits give eleven, and check 3 asks for exactly those lines.
2. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
3. **Checks 1 to 3 and 6 to 8 ran after the tests,** all but the last side by side. The handoff asks for `handoff-lint` once checks 1 to 6 have come out. It ran beside checks 1, 2, 3 and 6, after 4 and 5. It only reads, and all came out as written.
4. **The pull request was opened before the skills' review and this report,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
5. **The pull request's body leaves out the text of the 29 specs under check 5,** and links to this report for it. With it the body would be longer than GitHub allows, 65,536 characters.
6. **A few commands more than the handoff names,** which only read: lists of the containers, volumes, networks and programs before and after the tests, `aspire --version`, and a look into the code comments that come with WolverineFx.Bobcat 7.4.2.

### Spent against projected

- **Wall-clock:** About 6 minutes, from the plan's commit to this report. Projected: 10 to 20.
- **Compute:** As projected: one build, one spec run with its PostgreSQL containers and one start of the company in it, and `handoff-lint` once.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills took the largest part of it.
- **The record:** 5 new files, this report among them, and 26 edited ones, in five commits, with one pull request, as projected.
- **Scope:** The 31 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
