# Box 3 · pass 5 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the twelve files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its thirty-three files with its command, check all 45 hashes, and commit the thirty-three.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-26 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on actors, sagas, scheduled messages, error handling, durable messages, gRPC, HTTP endpoints, Marten's concurrency and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 20 minutes. Box 3's pass 4, the last like pass, took about 6 minutes from the plan's commit to its report. This one has 72 more tests to run, one of which takes 30 seconds, and more skills to read.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 8 new files, this report among them, and 41 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 49 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.

## Task

- The versions at the base commit are the ones the handoff names: `11` and `2`.
- The plan and the projected spend were committed first, as `14812e5`. One number in the projected spend was put right before any other work, as `bf70cd7`.
- The twelve files were placed with the handoff's command in Git Bash and committed as `7d10266`. Seven are new, and five were written over.
- The patch was applied with the handoff's command. It printed nothing and exited 0. Its thirty-three files were committed as `ce7239c`. All 45 hashes matched.
- The three docs files were edited, with 2026-12-26 as the day, and committed as `f1f7e67`. Every line to be replaced was there word for word, once.
- Checks 1 to 8 came out as written on the first run. The suite ran once.
- The placed code was then reviewed with the JasperFx AI skills.

## Role

The appendices, the patch and the edits stand as frozen. Nothing was reworded, reordered or improved, and no spec, test or code was changed to make one pass.

## Context

**The handoff on Windows,** which it calls not tried, works on Erik's PC. The suite took 53 seconds there, and 70 to 87 on Linux after the mend.

Nothing in the handoff's text turned out not to be true. The trials with both services as programs of their own, the freezes, the kills of PostgreSQL, the 115 faults and the 8 runs of the suite were not repeated. The handoff's numbers for them are from its own trials.

### What the skills found

None of these changed a file. All come from reading the skills beside the code. None was tried.

- **A refused yes leaves no trace after 10 days.** `SendUntilItArrives` lets what the other service refuses go to the dead letters, and the cab of such a yes stays claimed. `wolverine-messaging-resiliency-policies` says that Wolverine 7 deletes a dead letter after 10 days unless told otherwise, and the code comments of WolverineFx 7.4.2 say the same. Neither service sets `DeadLetterQueueExpirationEnabled` or `DeadLetterQueueExpiration`. It takes a ride that Dispatch doesn't know, or an id that can't be read, so it is unlikely.
- **A call that can never work is tried for ever.** `SendUntilItArrives` tries again after every failure but two. That covers a service that is away, as it should, but also a lasting fault in the other service, such as a bug in its handler. The message then never gets to the dead letters. The same skill calls endless tries without a circuit breaker dangerous. Here it is ruled, since someone waits for each of these messages, so what is missing is only a place where someone would see it.
- **Two failures in one save still get past Dispatch's rule for two messages at once.** Pass 4's report has this, and the rule still looks only at the exception itself. `critterstack-troubleshooting-concurrency` advises `OnInnerException` beside it, for a save that collects more than one failure. A yes that ends that way would go to the dead letters.
- **Fleet waits up to 8 seconds on the spot,** where the same skill advises a few hundred milliseconds, since the message holds its place meanwhile. It is on purpose, and the comment in `Program.cs` says why: the cab's next messages must not pass the first.
- **The cab is as `wolverine-handlers-actors` advises.** It has an alias, its messages carry its id and have no other handler, none is invoked past its mailbox, and it hands its calls to ordinary handlers. No cab is ever dropped from memory, since no `IdleTimeout` is set. For one company's cabs that is little.
- **The ride's later messages check on arrival whether they still apply,** as `wolverine-messaging-scheduled-messages` asks. They are still plain scheduled messages and no `TimeoutMessage`, for the reason in pass 4's report.
- **What comes twice is told by the offer's id.** `wolverine-messaging-handler-idempotency` and `wolverine-messaging-logical-deduplication` both say that Wolverine's own check knows only the same message, and a call that is made again brings a new one. A key from the business is what they advise, and the offer's id is one. `[Deduplicated]` would add nothing.
- **The endpoint answers 202 without a `Location`** in the way that `wolverine-http-fundamentals` gives for it. `wolverine-http-marten-integration` would load the cab with an attribute and not by hand. The endpoint loads it by hand to say "There is no such cab", as the other endpoints of Fleet do.

### On JasperFx products

- **No new bug or gap was found in the products,** so there is no new draft. The one that the handoff names, a second clash of an actor that is a dead letter, stands as it is.
- **`wolverine-handlers-actors` tells half of that gap.** It says that a message which clashes is tried once more. It doesn't say that this rule wins over the service's own, or that the next clash is a dead letter. That belongs in the draft on it.
- **`wolverine-integrations-grpc` is unchanged since pass 4's report.** It still says that a `Validate` in the service class runs only for its own request. It also doesn't say that a client's interceptor is made once, so that every call carries the first one's correlation id, or that two first calls at the same instant can leave a client that never connects. `Calls.cs` works around both and says so.
- **`critterstack-sdd-bobcat-authoring` still doesn't know `ThenNothingCaused`,** which 29 of the 39 new specs use.

## Constraints

- Only the 49 paths of check 1 were touched. No pin moved, and the other slices, the other specs, the board files, the canvas, the glossary, the open items, the cut list, the rulings, the CI workflow, `spikes/` and `.claude/` were left alone.
- The skills were read where they are on Erik's PC. Nothing of them was copied, uploaded or committed, and they changed no file.
- The handoff was not edited, and nothing was merged. The commit messages carry no AI attribution. The project's tooling asks for its hidden comment and its "Requested by" line on top of the pull request's body.
- Only what the pass started was stopped. After the tests no container, volume or network was left that was not there before. The compiler's background process, which the build had started, was stopped by its id at the end. Another project's PostgreSQL container was running before and was left alone.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 03:23:26 | `handoff-lint` | This handoff at `971aaed`, and the 45 files at `f1f7e67` | Nothing | No findings, exit 0 |
| 03:23:35 | `wolverine-handlers-actors` | `Cab.cs`, Fleet's `Program.cs`, `AcceptOffer.cs`, `ConfirmRide.cs`, `ReleaseCab.cs`, `ReceiveOffer.cs` | Nothing | As it advises. It tells half of the known gap on clashes |
| 03:23:49 | `wolverine-messaging-resiliency-policies` | `Calls.cs`, both `Program.cs` | Nothing | Dead letters that are deleted after 10 days, and tries without end |
| 03:23:49 | `wolverine-integrations-grpc` | `Calls.cs`, `DispatchGrpcService.cs`, `AssignRide.cs`, `TurnDownOffer.cs`, and Fleet's three ends | Nothing | Three things that it gets wrong or leaves out |
| 03:24:03 | `critterstack-troubleshooting-concurrency` | Both `Program.cs`, `TwiceOrAtOnce.cs` | Nothing | Two failures in one save, and Fleet's 8 seconds on the spot |
| 03:24:03 | `wolverine-http-marten-integration`, its parts on aggregates | `AcceptOffer.cs` | Nothing | It would load the cab with an attribute |
| 03:24:03 | `wolverine-testing-integration`, its parts on tracking, waiting and scheduled messages | `WithoutDispatch.cs`, `NextRide.cs`, `TwiceOrAtOnce.cs` | Nothing | Each wait is for a condition, as it advises. It would take the bus from `Host.MessageBus()` |
| 03:24:03 | `wolverine-handlers-sagas`, its parts on ids, timeouts, missing sagas and anti-patterns | `Ride.cs`, `AssignRide.cs`, `TurnDownOffer.cs` | Nothing | The ride's id is on each message, as a call by gRPC needs |
| 03:24:04 | `wolverine-messaging-scheduled-messages`, its parts on restarts, timing and arrival | `Ride.cs`, `FindCab.cs`, `SendOffer.cs` | Nothing | As it advises: saved, and checked on arrival |
| 03:24:04 | `wolverine-messaging-endpoint-modes`, its parts on order, the outbox and long handlers | Both `Program.cs` | Nothing | Local queues are saved in both services, as it asks |
| 03:24:04 | `wolverine-messaging-handler-idempotency` | `Cab.cs`, `Ride.cs` | Nothing | As it advises, by the offer's id |
| 03:24:04 | `wolverine-messaging-logical-deduplication`, its first part | `Cab.cs`, `Ride.cs`, `dispatch.proto` | Nothing | Not needed here |
| 03:24:04 | `wolverine-http-fundamentals`, its parts on answers, checks and pitfalls | `AcceptOffer.cs` | Nothing | As it advises |
| 03:24:04 | `critterstack-sdd-bobcat-authoring`, its parts on base classes, layers and false greens | `AcceptOfferSpecs.cs`, `AssignRideSpecs.cs`, `FleetSpec.cs` | Nothing | One step that it doesn't know |

The times are those of the commands that read the skills. These come close and were not used: `critterstack-sdd-specs-from-model`, `critterstack-sdd-code-from-specs` and `critterstack-sdd-event-model-import`, which write specs, code and models rather than review them; `wolverine-http-sagas`, since no endpoint reaches the saga itself; `wolverine-http-hybrid-handlers`, since no handler here is an endpoint too; `wolverine-messaging-recurring-schedules` and `wolverine-integrations-critterwatch-scheduled-messages`, on fixed schedules and on a console that runs; `wolverine-integrations-critterwatch-dlq-triage`, on dead letters that are there; `marten-aggregate-handler-workflow`, since the cab is an actor and the ride a saga; `wolverine-troubleshooting-http`, on endpoints that fail; and `wolverine-testing-alba` and `wolverine-testing-integration-marten`, on hosts that Bobcat sets up here.

## Summary

**A driver can now say yes and get the ride, on Erik's PC as in the cloud.** All 45 hashes match, the build has no warnings, 245 tests pass, none fail, and the ride's other 50 specs are still pending. The handoff worked on Windows as written, and nothing stopped the pass.

Three things from the skills are good to know. None was tried, and each is under Context, for Erik to weigh:

- **A refused yes leaves no trace after 10 days,** since Wolverine 7 deletes dead letters by then. Its cab stays claimed.
- **A call that can never work is tried for ever,** and never gets to the dead letters, where someone would look.
- **Two failures in one save still get past Dispatch's rule** for two messages at once, as pass 4's report said.

### Verified

`BASE` is `971aaedf88041de8545eca745fc8c959d678a9e2`. The commands ran in Git Bash on Erik's PC, on SDK 11.0.101, with `DOTNET_NOLOGO=1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` set. `HEAD` was `f1f7e67`. `$S` is a temporary folder outside the repo, in the form `C:/...`.

Before the work, the versions at the base commit:

```text
$ grep -c 'Include="WolverineFx[^"]*" Version="7.4.2"' Directory.Packages.props
11
$ grep -c 'Include="Marten[^"]*" Version="10.7.0"' Directory.Packages.props
2
```

1. **The paths.** The 49 the handoff names, and nothing else. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff --name-only --no-renames BASE...HEAD
README.md
docs/event-model/README.md
docs/handoffs/box-3-pass-5-report.md
docs/state.md
src/CritterCabs.AppHost/Program.cs
src/CritterCabs.Contracts/Protos/dispatch.proto
src/CritterCabs.Contracts/Protos/fleet.proto
src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs
src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
src/CritterCabs.Dispatch/Program.cs
src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
src/CritterCabs.Fleet/Features/CabShift/Cab.cs
src/CritterCabs.Fleet/Program.cs
src/CritterCabs.ServiceDefaults/Calls.cs
src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
tests/CritterCabs.Dispatch.Specs/EveryCall.cs
tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
tests/CritterCabs.EndToEnd.Specs/BothServices.cs
tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
tests/CritterCabs.Fleet.Specs/EveryCall.cs
tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
tests/CritterCabs.Fleet.Specs/FleetHost.cs
tests/CritterCabs.Fleet.Specs/FleetSpec.cs
tests/CritterCabs.Fleet.Specs/NextRide.cs
tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
```

2. **The hashes.** All 45 match. The `*` is Git Bash's, as the handoff says.

```text
$ sha256sum <the 45 files>
cd7ff4ba2b1f82a5c5001c849f8e3bdb17c7e8ba236754c9f9d61800530adf01 *src/CritterCabs.Contracts/Protos/dispatch.proto
f8b0d643de35dec78345f25ca96314fa453fa31f7f6e77f55842d34f0bb8e80e *src/CritterCabs.ServiceDefaults/Calls.cs
2f1ba01b2657c679b4b8d222bc4a523ad6be82b241b6f2673a79a840c9c61069 *src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs
323755fda8c083f1f0d7413902b704a64acca166066e7c2c4e88e6e79322331f *tests/CritterCabs.Dispatch.Specs/EveryCall.cs
b983bef538f896a57720289a0d5227465cf576dd3773d132487122b85ef80646 *tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
e00bf7078662c57e228da45036fd64b0cb067493cbc2231b6c1c81501bf8d9c6 *tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
856574bd2bbca642555abcaa153cb2aa47d81fbc0f621a29bcb2d5f101de9a85 *tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
fdbc5808ba293639f5b6fa28ec00551985680cd2abd03bae2d999bef3304c725 *tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
e5e108d5a04f973fa837cde1bb4727a4f5ec76e6c64008c2421c47eb190cf38d *tests/CritterCabs.Fleet.Specs/NextRide.cs
35c3bf69a20328ac942e712c54ae2012a13f4eba8f38ab45d70be3c9031a9ed2 *tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
37b6d8a9620ba4cabaf33389af233de73dc63fa6fdaed89327756eab54c76c46 *tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
ba62a2113828559491a01b1781bc71c696f2c0303656916df1cf6fad50f302cd *tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
189665bc79930435f6fb47ae6c76c99e0e728f6919314f4a2ddcb9cfeff7d7bd *src/CritterCabs.AppHost/Program.cs
e239ff44ad409f0074caadd57bd661aa4b388792c0dd064bbe674e6db8663319 *src/CritterCabs.Contracts/Protos/fleet.proto
9f51a36fb5e1f610e5c87ec5593cc16b61187de0569bdf62fad0cb562cdf35c6 *src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
d4944d12cd8570987aab71f4c2e492e9be22cce5fe93f4879be2e47365bf4ed1 *src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
f6d9d6f9152c667b2596239911972ffaad7d8b1831285ad193bcb9af03006b9b *src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
f9f85bf9221dd4183478caf1547e51bea92a8d49a7599b967296fedefc545367 *src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
94cbc32c8721cbb7c27ef8de46586280a8c1913b8e8dfa3f5f7d079208e4a4f7 *src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
2657cf3b013de35654d923bc3972dfc53e5f7ed11b40bb81170359100cd4047c *src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
dc184650b4f335c87c1fc628a11917ba58916e506012339fc273ab2ef9788b41 *src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
baeb9c5e88b438afb6b6a0d16b79c24aba4345d668d153812e704b4f60d22f07 *src/CritterCabs.Dispatch/Program.cs
bd4bde44472a9829104efeb650c0ab03846d1f0e4d8b2b27905b3963d7b28623 *src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
86fc4c2903cb7cb40260aadcaabbbd08f7470f60087ea4264f3a49f57edf91e3 *src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
b556fcb21e011c094e1649d130c92f038a8a2bad2cac1e971024d1ec6220bc21 *src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
01aef894d9c3ea646f359579b2fbd0c016fa49f1712ddc6312d3c26e6bec1168 *src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
73a01af3982e7544e1fc69f1572b227a95797a9dab461abb5eb16096258c9b63 *src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
5512523b447ebaeddc58f410c77d7f28686c5f8332b8fec08643258dff909d7c *src/CritterCabs.Fleet/Features/CabShift/Cab.cs
ec30b93d35cfbf68b6b44df3e4b4dc20c1b89c96630cf8ce61a23cd0a28722a0 *src/CritterCabs.Fleet/Program.cs
aeaecbce9c4ab0c0277b08a62cc28474901b3abd9c6a4f375928a4c5c289da9d *src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
cfa33b8dfdae9c028b26e4b71506779694e2e6708b6cc1d66ae6d66866d10b21 *tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
52ccaaee3a79c13eeb8788f74e1ab45a7b12c1f5f8f9c8bd3fc442191fd2da41 *tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
21458e1767f57634e190bc36817fda021c7c83083068acab7358f3f9a98d766f *tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
84a565ec40fa038601917d7dbaf6394925f1fa29ed59030060e9dd43c4b1e270 *tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
865b5ab82b130fe07de869c83b6978cf3050456638465d8b3bfb90fadcdbdc65 *tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
3a48558717c2f8a5214e1a8f0e60ac617aa0586d7f372a1aff8b22c8ef196576 *tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
40a28b8236ec0afcdde57f19d37f7938fac0d69e63ec8707ace51165fa7bb158 *tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
5d14d4426221a7792263eb766a55d452979536b8f5e3e3f833baa45e71832f77 *tests/CritterCabs.EndToEnd.Specs/BothServices.cs
7c0a33a27362b127338ecdbc8136a2f74c12ac5456141ecba98565054b0ea864 *tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
f008e69e73ff47389d0209515505190b758efab1bc872dde37efb562398f8c21 *tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
103d72e98b834e4bd957eb9ca1c0286a79536ab180ef8f89a2504e5d56c115a4 *tests/CritterCabs.Fleet.Specs/EveryCall.cs
b606dbad71270c42ade8fc3e77d518bc5415a7037b83c0f91f3c54fa1aeea04f *tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
8c70cbb8764d23810882ee705629350fe1a89c9d9d6df4a56607a1e6fd1eeb53 *tests/CritterCabs.Fleet.Specs/FleetHost.cs
a5b2dd971bb48505302c83999ec75bc37a7c9e944cb43859f61a4557310a27d0 *tests/CritterCabs.Fleet.Specs/FleetSpec.cs
47bb5bd55fe3f3385a05d0f843992c804e44766379e2e57d3a504bac6734a464 *tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
```

3. **The edits.** The lines of the handoff's edits, with 2026-12-26 for the day, in that order. `diff --strip-trailing-cr` against them printed nothing.

```text
$ git diff -U0 BASE...HEAD -- README.md docs/event-model/README.md docs/state.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
-- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Six of them are built, and their 63 specs pass: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 84 are pending. [The state page](docs/state.md) says where it stands today.
-- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. The driver can't say yes yet, so each offer lapses, and no cab comes. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
+- **Where it stands:** two timeboxes are done, and a retrospective of [the first](docs/retros/box-1.md) and [the second](docs/retros/box-2.md) says what each cost. The footing is in, and all six spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 61 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. Eleven of them are built, from the customer's request to the cab that is on its way, and their 102 specs pass. The other 50 are pending: a driver's no, the terminal's own screen, the pick-up, the drop-off and the cancel. [The state page](docs/state.md) says where it stands today.
+- **What to expect:** the start of a dispatch system, and the experiments it rests on. The system grows slice by slice, each specified before it is built. Both services run, Fleet and Dispatch, each reached over HTTP. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. Once the driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The ride stops there for now, since the pick-up comes next, and nothing shows a driver the offer yet. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
-| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift and ends a shift over HTTP, and finds a free cab for Dispatch and puts an offer to it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, and looks for a cab until its time is over, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` file and the list of zones that both use. ServiceDefaults holds what lets a service be watched, Console is CritterWatch, and AppHost starts them all |
+| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, takes a driver's yes to a ride and ends a shift over HTTP, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride and shows how the ride stands, over HTTP, looks for a cab until its time is over, and gives the ride to the one whose driver says yes over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files and the list of zones that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, and AppHost starts them all |
-Six slices are built: Request a ride, Offer the ride to a cab, Let an offer lapse and See a ride in Dispatch, and Find a free cab and Put the offer to the cab in Fleet. The other 12 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
+Eleven slices are built: Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse and See a ride in Dispatch, and Find a free cab, Put the offer to the cab, Accept an offer, Confirm the ride to the cab and Release a cab in Fleet. The other 7 are not, and what stands here about them comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.
-- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride.
+- **One row of looks.** A ride looks again at once when Fleet or a driver says no, or the offer lapses, and that look saves a next one too. So a `FindCab` names the offer it follows, in `After`, and the ride ignores one that follows an older offer. Without that, 25 rides ended a trial with 157 looks still planned, and with it with one.
+- **When PostgreSQL is away,** a message that Dispatch can't handle waits, and is tried every 5 seconds until it works. Without that rule in `Program.cs` it went to the dead letters, and with it the lapse or the next look of a ride. Fleet has the rule too, but tries for the first 8 seconds on the spot, so that the cab's next messages wait behind the first. If a yes had to wait for a later try, an end of the shift could pass it, and the yes would be ignored. After 8 seconds that can still happen. The offer then lapses, and the ride goes to another cab. Wolverine also stops a message that has run for a minute, as one has when the PC slept or a copy of the service stood still in the middle of it. Both services try that one again in the same way.
+- **When PostgreSQL stops in the middle of a save,** it can have saved a handler's work, and the message that goes on from it, without being able to say so. Nobody handles that message then. Wolverine finds it once it is as old as `InboxStaleTime`, which is an hour unless it is set, and here a minute. In a trial one ride of 30 was stuck that way, and none since.
-- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **Two messages for one ride at the same instant.** A ride is not an actor, so two copies of a handler can hold it at once. Marten saves one, and Dispatch handles the other again, up to three times within 1.3 seconds, and then every 5 seconds until it works. A fixed number would not do, since Wolverine counts the tries that failed for another reason too. Without the retry in `Program.cs` it went to the dead letters, and the ride would have looked no more.
+- **A no from the cab itself.** Offers of the same instant all pass the check in the call, since none of them is recorded yet. So the cab says no to all but the first, in a call of its own to Dispatch, `TakeNo`, and each of those rides looks for the next cab at once. Without that call each waited 36 seconds for the lapse. In a trial with 25 rides and 25 cabs that came one by one, 13 rides then had a cab after 107 seconds, and with it all 25 after 72.
+- **A yes, as built.** The endpoint judges it by Fleet's clock, answers 202 or refuses with 409, and sends `AcceptOffer` to the cab. The cab takes it as long as the offer is still open there, also when its time has passed on the way. It records `OfferAccepted` and sends `SendYes` in the same save. An ordinary handler brings that to Dispatch, where the ride gives itself to the cab or sends a release. Between the yes and the confirmation lay 0.02 seconds, as the median.
+- **What is sent until it arrives.** A yes, a no, a confirmation and a release go every 5 seconds until the other service has answered, since someone waits for each. `SendUntilItArrives` in `Calls.cs` does that. Only what the other service refuses, an unknown ride or an id that can't be read, goes to the dead letters.
+- **Every service that calls has the other's address,** and does not start without it: `Services:Fleet` for Dispatch and `Services:Dispatch` for Fleet. That goes for `codegen write` too.
-- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. `docs/open-items.md` has the numbers, under Take a cab's no.
+- **When a timer goes off.** Wolverine looks every 5 seconds for messages that are due. So the next look comes 30 to 35 seconds after "no cab", and a lapse 36 to 41 after the offer. All rides whose time came in between look at the same instant, and find the same cab. The cab says no to all but the first, and they look on.
-- **A further call between the services** follows this one. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. The client's extra registration in `Program.cs` is needed for each client, or every call carries the correlation id of the first. A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
+- **A further call between the services** follows this one. Its messages go in `fleet.proto`, or in a file for Dispatch beside it. `AddCallsTo` in `Calls.cs` registers the client. It has one registration more than Wolverine's docs show, or every call would carry the correlation id of the first. It also gives the client an `HttpClientHandler`. With the handler that it takes by itself, two first calls at the same instant can leave a service with a client that never connects until the service starts again (grpc/grpc-dotnet issue 2777). A class made from a `.proto` file never goes on a queue, since it would lose its lists. The rest is in `spikes/06-proto-contracts/FINDINGS.md`, under "For the model".
-Box 3: seven sessions, three spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
+Box 3: seven sessions, four spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 16 of the ride's 18 slices.
-4. Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab, and Take a cab's no.
+4. Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab, and Take a cab's no. Met on 2026-12-26.
+| 3 | 4 | 2026-12-26 | Five more slices of the ride, Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab and Take a cab's no, built with their 38 specs green, and one more in Offer the ride to a cab: good state 4 |
-| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 29 specs, and one more handed off |
-| 2, a ride | Assign the ride and Take a cab's no, in Dispatch, and Accept an offer, Confirm the ride to the cab and Release a cab, in Fleet | Handed off, 38 specs |
+| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 30 specs |
+| 2, a ride | Assign the ride and Take a cab's no, in Dispatch, and Accept an offer, Confirm the ride to the cab and Release a cab, in Fleet | Green, 38 specs |
```

4. **The build.** No warnings, no errors.

```text
$ dotnet build CritterCabs.slnx --no-incremental
  Determining projects to restore...
  Restored C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\CritterCabs.ServiceDefaults.csproj (in 409 ms).
  Restored C:\Code\CritterCabs\src\CritterCabs.Dispatch\CritterCabs.Dispatch.csproj (in 409 ms).
  Restored C:\Code\CritterCabs\src\CritterCabs.Fleet\CritterCabs.Fleet.csproj (in 409 ms).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\CritterCabs.Fleet.Specs.csproj (in 415 ms).
  Restored C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\CritterCabs.Dispatch.Specs.csproj (in 415 ms).
  Restored C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\CritterCabs.EndToEnd.Specs.csproj (in 418 ms).
  3 of 9 projects are up-to-date for restore.
  CritterCabs.ServiceDefaults -> C:\Code\CritterCabs\src\CritterCabs.ServiceDefaults\bin\Debug\net11.0\CritterCabs.ServiceDefaults.dll
  CritterCabs.Contracts -> C:\Code\CritterCabs\src\CritterCabs.Contracts\bin\Debug\net11.0\CritterCabs.Contracts.dll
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

Time Elapsed 00:00:11.43
$ echo $?
0
```

5. **The tests.** 295 in all: 245 passed, 50 skipped, none failed. They ran once.

```text
$ BOBCAT_SPEC_CONSOLE_FILE=$S/specs.txt dotnet test --solution CritterCabs.slnx > $S/test.txt 2>&1
$ echo $?
0
```

The summary, from `$S/test.txt`:

```text
Test run summary: Passed!
  C:\Code\CritterCabs\tests\CritterCabs.Fleet.Specs\bin\Debug\net11.0\CritterCabs.Fleet.Specs.dll (net11.0|x64) passed [+163/x0/?29] (37s 480ms)
  C:\Code\CritterCabs\tests\CritterCabs.EndToEnd.Specs\bin\Debug\net11.0\CritterCabs.EndToEnd.Specs.dll (net11.0|x64) passed [+12/x0/?0] (45s 308ms)
  C:\Code\CritterCabs\tests\CritterCabs.Dispatch.Specs\bin\Debug\net11.0\CritterCabs.Dispatch.Specs.dll (net11.0|x64) passed [+70/x0/?21] (52s 950ms)

  total: 295
  failed: 0
  succeeded: 245
  skipped: 50
  duration: 53s 225ms
```

The text of the 38 specs, under `AcceptOffer`, `ConfirmRide`, `ReleaseCab`, `AssignRide` and `TurnDownOffer` in `$S/specs.txt`, without their color codes:

```text
Feature: AcceptOffer
═════════════════════

  accepts the offer OK
  ───────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (130ms)
          status: 202
    ✓ Then  the response is 202
        ✓ status: 202
    ✓ And   OfferAccepted is emitted on the Cab stream #Cab (8ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferAccepted │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00 │   OK    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears yes (42ms)
        ✓ yes: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "cabId": 
"01a2d07a-3680-7000-8000-000000000c12" }
        ✓ noes: 0

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 211ms (steps 185ms)


  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (167ms)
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
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (641ms)
          status: 202
    ✓ Then  the response is 202 (1ms)
        ✓ status: 202
    ✓ And   AcceptOffer is handled (4ms)
        ✓ handled: yes
    ✓ And   nothing is caused (1ms)
    ✓ And   Dispatch hears nothing
        ✓ yeses and noes: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 897ms (steps 814ms)


  ignores a yes that got past the check OK
  ───────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, CabReleased (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:00:09.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is received (6ms)
    ✓ Then  AcceptOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch hears nothing
        ✓ yeses and noes: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 12ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ Given the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c99/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (2ms)
          status: 404
    ✓ Then  refused with "There is no such cab"
        ✓ reason: There is no such cab
    ✓ And   the response is 404
        ✓ status: 404
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 23ms (steps 2ms)


  refuses a yes after the end of the shift OK
  ──────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, ShiftEnded (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ ShiftEnded      │ CabId: #Cab, ShiftId: #Shift, EndedAt: 2027-01-04T08:00:05.0000000+00:00                                           │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (1ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12"
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 30ms (steps 7ms)


  refuses a yes at the second the time is over OK
  ──────────────────────────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:00:30
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (2ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12"
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 32ms (steps 6ms)


  refuses a yes to an earlier offer of the same ride OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:01:06.0000000+00:00,      │
│   │                 │ OfferedAt: 2027-01-04T08:00:36.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:40
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (2ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12"
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 28ms (steps 7ms)


  refuses an offer the cab does not have OK
  ────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted (4ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (1ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12"
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 27ms (steps 5ms)


  refuses an offer the driver declined OK
  ──────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferDeclined (7ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferDeclined   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, DeclinedAt: 2027-01-04T08:00:05.0000000+00:00                         │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (2ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12"
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 9ms)


  refuses once the time is over OK
  ───────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (8ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:31
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:10.0000000+00:00) is posted to 
"/cabs/01a2d07a-3680-7000-8000-000000000c12/offers/01a2dfb6-5c00-7000-8000-0000000000f1/accept" (17ms)
          status: 409
    ✓ Then  refused with "This offer is not open to cab 12" (1ms)
        ✓ reason: This offer is not open to cab 12
    ✓ And   the response is 409
        ✓ status: 409
    ✓ And   nothing is caused
    ✓ And   no AcceptOffer is sent (1ms)

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 55ms (steps 27ms)


  takes a yes that gets to the cab after the offer s time OK
  ────────────────────────────────────────────────────────────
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
    ✓ And   the current time is 2027-01-04 08:00:33
    ✓ When  AcceptOffer(CabId: #Cab, OfferId: #Offer, SentAt: 2027-01-04T08:00:28.0000000+00:00) is received (19ms)
    ✓ Then  OfferAccepted is emitted on the Cab stream #Cab (1ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                     │ Verdict │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferAccepted │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:33.0000000+00:00 │   OK    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch hears yes
        ✓ yes: { "rideId": "01a2dfb6-5c00-7000-8000-0000000000a1", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "cabId": 
"01a2d07a-3680-7000-8000-000000000c12" }
        ✓ noes: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 48ms (steps 25ms)


Feature: ConfirmRide
═════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  RideConfirmation is received (10ms)
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message          │ values                                                                                                            │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideConfirmation │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:           │
│   │                  │ "01a2dfb6-5c00-7000-8000-0000000000a1", Address: "1 Quay Street", SentAt: Timestamp(Seconds: 1799049611, Nanos:   │
│   │                  │ 0)                                                                                                                │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ConfirmRide is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 34ms (steps 15ms)


  gives the cab the address OK
  ───────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (5ms)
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
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  RideConfirmation is received (123ms)
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message          │ values                                                                                                            │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideConfirmation │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:           │
│   │                  │ "01a2dfb6-5c00-7000-8000-0000000000a1", Address: "1 Quay Street", SentAt: Timestamp(Seconds: 1799049611, Nanos:   │
│   │                  │ 0)                                                                                                                │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideConfirmed is emitted on the Cab stream #Cab (1ms)
╭───┬───────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event         │ values                                                                                               │ Verdict │
├───┼───────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideConfirmed │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00 │   OK    │
╰───┴───────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 158ms (steps 129ms)


  ignores a confirmation that comes after the release OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, CabReleased (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:00:20.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  RideConfirmation is received (10ms)
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message          │ values                                                                                                            │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideConfirmation │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:           │
│   │                  │ "01a2dfb6-5c00-7000-8000-0000000000a1", Address: "1 Quay Street", SentAt: Timestamp(Seconds: 1799049611, Nanos:   │
│   │                  │ 0)                                                                                                                │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ConfirmRide is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 38ms (steps 16ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ When  Dispatch calls Fleet (46ms)
    ✓ Then  the call is refused: There is no such cab
        ✓ status: NotFound
        ✓ reason: There is no such cab
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 67ms (steps 46ms)


Feature: ReleaseCab
════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased 
(5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00            │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CabRelease is received (10ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Customer cancelled", SentAt: Timestamp(Seconds: 1799049840, Nanos: 0)  │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReleaseCab is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 37ms (steps 15ms)


  ignores a release once the customer is on board OK
  ─────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CustomerPickedUp
(5ms)
╭───┬──────────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event            │ values                                                                                                            │
├───┼──────────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned  │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                     │
│ 2 │ ShiftStarted     │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:      │
│   │                  │ 2027-01-04T06:00:00.0000000+00:00                                                                                 │
│ 3 │ OfferReceived    │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,      │
│   │                  │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                      │
│ 4 │ OfferAccepted    │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                        │
│ 5 │ RideConfirmed    │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00              │
│ 6 │ CustomerPickedUp │ CabId: #Cab, RideId: #Ride, PickedUpAt: 2027-01-04T08:10:00.0000000+00:00                                         │
╰───┴──────────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CabRelease is received (9ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Customer cancelled", SentAt: Timestamp(Seconds: 1799049840, Nanos: 0)  │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReleaseCab is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 38ms (steps 15ms)


  leaves a second offer of the same ride alone OK
  ──────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferReceived (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:01:06.0000000+00:00,      │
│   │                 │ OfferedAt: 2027-01-04T08:00:36.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:40
    ✓ When  CabRelease is received (10ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Too late", SentAt: Timestamp(Seconds: 1799049637, Nanos: 0)            │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReleaseCab is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 15ms)


  leaves the next ride alone OK
  ────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed, CabReleased, 
OfferReceived, OfferAccepted (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
│ 6 │ CabReleased     │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00            │
│ 7 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, Zone: "Harbour", HoldsUntil: 2027-01-04T08:05:30.0000000+00:00,     │
│   │                 │ OfferedAt: 2027-01-04T08:05:00.0000000+00:00                                                                       │
│ 8 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer2, RideId: #Ride2, AcceptedAt: 2027-01-04T08:05:10.0000000+00:00                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CabRelease is received (9ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Customer cancelled", SentAt: Timestamp(Seconds: 1799049840, Nanos: 0)  │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  ReleaseCab is handled
        ✓ handled: yes
    ✓ And   nothing is caused

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 38ms (steps 15ms)


  refuses a cab fleet does not know OK
  ───────────────────────────────────────────
    ✓ When  Dispatch calls Fleet (3ms)
    ✓ Then  the call is refused: There is no such cab
        ✓ status: NotFound
        ✓ reason: There is no such cab
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 24ms (steps 3ms)


  releases a cab that is on its way OK
  ───────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted, RideConfirmed (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
│ 4 │ OfferAccepted   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, AcceptedAt: 2027-01-04T08:00:10.0000000+00:00                         │
│ 5 │ RideConfirmed   │ CabId: #Cab, RideId: #Ride, Address: "1 Quay Street", ConfirmedAt: 2027-01-04T08:00:11.0000000+00:00               │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:04
    ✓ When  CabRelease is received (14ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Customer cancelled", SentAt: Timestamp(Seconds: 1799049840, Nanos: 0)  │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  CabReleased is emitted on the Cab stream #Cab
╭───┬─────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                  │ Verdict │
├───┼─────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CabReleased │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:04:00.0000000+00:00 │   OK    │
╰───┴─────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 43ms (steps 20ms)


  releases a cab whose yes came too late OK
  ────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived, OfferAccepted (5ms)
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
    ✓ And   the current time is 2027-01-04 08:00:32
    ✓ When  CabRelease is received (15ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Too late", SentAt: Timestamp(Seconds: 1799049632, Nanos: 0)            │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  CabReleased is emitted on the Cab stream #Cab
╭───┬─────────────┬───────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                        │ Verdict │
├───┼─────────────┼───────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CabReleased │ CabId: #Cab, RideId: #Ride, Reason: "Too late", ReleasedAt: 2027-01-04T08:00:32.0000000+00:00 │   OK    │
╰───┴─────────────┴───────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 43ms (steps 20ms)


  takes an open offer back OK
  ──────────────────────────────────
    ✓ Given the Cab stream has already recorded CabCommissioned, ShiftStarted, OfferReceived (6ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabCommissioned │ CabId: #Cab, CabNumber: 12, CommissionedAt: 2027-01-01T09:00:00.0000000+00:00                                      │
│ 2 │ ShiftStarted    │ CabId: #Cab, CabNumber: 12, ShiftId: #Shift, DriverId: #Driver, DriverNumber: 4, Zone: "Harbour", StartedAt:       │
│   │                 │ 2027-01-04T06:00:00.0000000+00:00                                                                                  │
│ 3 │ OfferReceived   │ CabId: #Cab, OfferId: #Offer, RideId: #Ride, Zone: "Harbour", HoldsUntil: 2027-01-04T08:00:30.0000000+00:00,       │
│   │                 │ OfferedAt: 2027-01-04T08:00:00.0000000+00:00                                                                       │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:20
    ✓ When  CabRelease is received (14ms)
╭───┬────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message    │ values                                                                                                                  │
├───┼────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabRelease │ CabId: "01a2d07a-3680-7000-8000-000000000c12", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", RideId:                 │
│   │            │ "01a2dfb6-5c00-7000-8000-0000000000a1", Reason: "Customer cancelled", SentAt: Timestamp(Seconds: 1799049620, Nanos: 0)  │
╰───┴────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  CabReleased is emitted on the Cab stream #Cab
╭───┬─────────────┬─────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event       │ values                                                                                                  │ Verdict │
├───┼─────────────┼─────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ CabReleased │ CabId: #Cab, RideId: #Ride, Reason: "Customer cancelled", ReleasedAt: 2027-01-04T08:00:20.0000000+00:00 │   OK    │
╰───┴─────────────┴─────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 5, Wrongs: 0, Errors: 0
  Duration: 45ms (steps 20ms)


Feature: AssignRide
════════════════════

  assigns the ride to the cab that says yes OK
  ───────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (179ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  CabYes is received (549ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideAssigned is emitted on the Ride stream #Ride (8ms)
╭───┬──────────────┬──────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                                                                   │ Verdict │
├───┼──────────────┼──────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideAssigned │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00 │   OK    │
╰───┴──────────────┴──────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch confirms the ride to cab 12 (41ms)
        ✓ confirmation: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "address": "1 Quay Street", "sentAt": "2027-01-04T08:00:11Z" }
        ✓ releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 890ms (steps 777ms)


  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideAssigned  │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:11.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:13
    ✓ When  CabYes is received (6ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch tells no cab anything
        ✓ confirmations and releases: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 33ms (steps 11ms)


  ignores a yes that comes after the lapse OK
  ──────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed (7ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                  │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:38
    ✓ When  CabYes is received (66ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled (5ms)
        ✓ handled: yes
    ✓ And   nothing is caused (1ms)
    ✓ And   Dispatch releases cab 12: Too late
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Too late", "sentAt": "2027-01-04T08:00:38Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 103ms (steps 79ms)


  ignores a yes to a cancelled ride OK
  ───────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, RideCancelled (6ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
│ 3 │ RideCancelled │ RideId: #Ride, Reason: "Customer cancelled", CancelledAt: 2027-01-04T08:00:08.0000000+00:00               │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:10
    ✓ When  CabYes is received (8ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch releases cab 12: Customer cancelled
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Customer cancelled", "sentAt": "2027-01-04T08:00:10Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 14ms)


  ignores a yes to an earlier offer to the same cab OK
  ───────────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed, RideOffered (5ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                     │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00   │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00  │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                   │
│ 4 │ RideOffered   │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:38
    ✓ When  CabYes is received (9ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch releases cab 12: Too late
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Too late", "sentAt": "2027-01-04T08:00:38Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 35ms (steps 14ms)


  leaves the ride with the cab that has it OK
  ──────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed, RideOffered, RideAssigned (4ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                     │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00   │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00  │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                   │
│ 4 │ RideOffered   │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │
│ 5 │ RideAssigned  │ RideId: #Ride, CabId: #Cab2, CabNumber: 7, AssignedAt: 2027-01-04T08:00:46.0000000+00:00                   │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:48
    ✓ When  CabYes is received (8ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch releases cab 12: Too late
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Too late", "sentAt": "2027-01-04T08:00:48Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 38ms (steps 13ms)


  refuses a ride dispatch does not know OK
  ───────────────────────────────────────────────
    ✓ When  Fleet calls Dispatch (93ms)
    ✓ Then  the call is refused: There is no such ride (1ms)
        ✓ status: NotFound
        ✓ reason: There is no such ride
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 114ms (steps 94ms)


  takes a yes that was on its way for 5 seconds OK
  ───────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (7ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:34
    ✓ When  CabYes is received (14ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  RideAssigned is emitted on the Ride stream #Ride (1ms)
╭───┬──────────────┬──────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                                                                   │ Verdict │
├───┼──────────────┼──────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ RideAssigned │ RideId: #Ride, CabId: #Cab, CabNumber: 12, AssignedAt: 2027-01-04T08:00:34.0000000+00:00 │   OK    │
╰───┴──────────────┴──────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   Dispatch confirms the ride to cab 12
        ✓ confirmation: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "address": "1 Quay Street", "sentAt": "2027-01-04T08:00:34Z" }
        ✓ releases: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 48ms (steps 22ms)


  tells a late cab only that it is too late OK
  ───────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed, RideOffered, RideAssigned, RideCancelled (4ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                     │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00   │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00  │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                   │
│ 4 │ RideOffered   │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │
│ 5 │ RideAssigned  │ RideId: #Ride, CabId: #Cab2, CabNumber: 7, AssignedAt: 2027-01-04T08:00:46.0000000+00:00                   │
│ 6 │ RideCancelled │ RideId: #Ride, Reason: "Cab can't come", CancelledAt: 2027-01-04T08:02:00.0000000+00:00                    │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:02:02
    ✓ When  CabYes is received (9ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabYes  │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  AssignRide is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch releases cab 12: Too late
        ✓ release: { "cabId": "01a2d07a-3680-7000-8000-000000000c12", "offerId": "01a2dfb6-5c00-7000-8000-0000000000f1", "rideId": 
"01a2dfb6-5c00-7000-8000-0000000000a1", "reason": "Too late", "sentAt": "2027-01-04T08:02:02Z" }
        ✓ confirmations: 0

  Succeeded with Rights: 7, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 13ms)


Feature: TurnDownOffer
═══════════════════════

  does nothing the second time OK
  ──────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferTurnedDown (5ms)
╭───┬─────────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event           │ values                                                                                                             │
├───┼─────────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested   │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00           │
│ 2 │ RideOffered     │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00          │
│ 3 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver", TurnedDownAt:                                 │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                                  │
╰───┴─────────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:13
    ✓ When  TurnDownOffer(RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver") is received (50ms)
    ✓ Then  TurnDownOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 77ms (steps 55ms)


  ignores a no that comes after the lapse OK
  ─────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed, RideOffered (5ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                     │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00   │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00  │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                   │
│ 4 │ RideOffered   │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab2, CabNumber: 7, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:38
    ✓ When  TurnDownOffer(RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver") is received (4ms)
    ✓ Then  TurnDownOffer is handled
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 31ms (steps 9ms)


  leaves a second offer to the same cab alone OK
  ─────────────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered, OfferLapsed, RideOffered (5ms)
╭───┬───────────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                     │
├───┼───────────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00   │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00  │
│ 3 │ OfferLapsed   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, LapsedAt: 2027-01-04T08:00:36.0000000+00:00                   │
│ 4 │ RideOffered   │ RideId: #Ride, OfferId: #Offer2, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:01:06.0000000+00:00 │
╰───┴───────────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:38
    ✓ When  TurnDownOffer(RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver") is received (4ms)
    ✓ Then  TurnDownOffer is handled (1ms)
        ✓ handled: yes
    ✓ And   nothing is caused
    ✓ And   Dispatch asks Fleet 0 times
        ✓ times: 0

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 36ms (steps 10ms)


  moves on when fleet refuses the offer OK
  ───────────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (5ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  CabNo is received (22ms)
╭───┬─────────┬────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ message │ values                                                                                                                     │
├───┼─────────┼────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ CabNo   │ RideId: "01a2dfb6-5c00-7000-8000-0000000000a1", OfferId: "01a2dfb6-5c00-7000-8000-0000000000f1", CabId:                    │
│   │         │ "01a2d07a-3680-7000-8000-000000000c12"                                                                                     │
╰───┴─────────┴────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ Then  OfferTurnedDown is emitted on the Ride stream #Ride
╭───┬─────────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event           │ values                                                                                                   │ Verdict │
├───┼─────────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Fleet", TurnedDownAt:                        │   OK    │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                        │         │
╰───┴─────────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   FindCab(RideId: #Ride, After: #Offer) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ After: 01a2dfb6-5c00-7000-8000-0000000000f1
    ✓ And   Dispatch asks Fleet 1 times
        ✓ times: 1

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 59ms (steps 27ms)


  moves on when the driver declines OK
  ───────────────────────────────────────────
    ✓ Given the Ride stream has already recorded RideRequested, RideOffered (4ms)
╭───┬───────────────┬───────────────────────────────────────────────────────────────────────────────────────────────────────────╮
│ # │ event         │ values                                                                                                    │
├───┼───────────────┼───────────────────────────────────────────────────────────────────────────────────────────────────────────┤
│ 1 │ RideRequested │ RideId: #Ride, Zone: "Harbour", Address: "1 Quay Street", RequestedAt: 2027-01-04T08:00:00.0000000+00:00  │
│ 2 │ RideOffered   │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, CabNumber: 12, HoldsUntil: 2027-01-04T08:00:30.0000000+00:00 │
╰───┴───────────────┴───────────────────────────────────────────────────────────────────────────────────────────────────────────╯
    ✓ And   the current time is 2027-01-04 08:00:11
    ✓ When  TurnDownOffer(RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver") is received (15ms)
    ✓ Then  OfferTurnedDown is emitted on the Ride stream #Ride
╭───┬─────────────────┬──────────────────────────────────────────────────────────────────────────────────────────────────────────┬─────────╮
│ # │ event           │ values                                                                                                   │ Verdict │
├───┼─────────────────┼──────────────────────────────────────────────────────────────────────────────────────────────────────────┼─────────┤
│ 1 │ OfferTurnedDown │ RideId: #Ride, OfferId: #Offer, CabId: #Cab, TurnedDownBy: "Driver", TurnedDownAt:                       │   OK    │
│   │                 │ 2027-01-04T08:00:11.0000000+00:00                                                                        │         │
╰───┴─────────────────┴──────────────────────────────────────────────────────────────────────────────────────────────────────────┴─────────╯
    ✓ And   FindCab(RideId: #Ride, After: #Offer) is sent
        ✓ RideId: 01a2dfb6-5c00-7000-8000-0000000000a1
        ✓ After: 01a2dfb6-5c00-7000-8000-0000000000f1
    ✓ And   Dispatch asks Fleet 1 times
        ✓ times: 1

  Succeeded with Rights: 8, Wrongs: 0, Errors: 0
  Duration: 40ms (steps 19ms)


  refuses a ride dispatch does not know OK
  ───────────────────────────────────────────────
    ✓ When  Fleet calls Dispatch (4ms)
    ✓ Then  the call is refused: There is no such ride
        ✓ status: NotFound
        ✓ reason: There is no such ride
    ✓ And   nothing is caused

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 24ms (steps 4ms)
```

6. **The steps.** All 163 specs ran as steps and came out right. `diff --strip-trailing-cr` against the handoff's lines printed nothing.

```text
$ sed 's/\x1b\[[0-9;]*m//g' $S/specs.txt | tr -d '\r' | grep -E ' OK *$' | sed 's/ *$//' | LC_ALL=C sort
  accepts the offer OK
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
  takes a yes that gets to the cab after the offer s time OK
  takes a yes that was on its way for 5 seconds OK
  takes an end whose time is too far ahead OK
  takes an offer at the second the last one s time is over OK
  takes an offer on a new shift whatever the last one left open OK
  takes an offer once the last one is over OK
  takes an open offer back OK
  tells a late cab only that it is too late OK
```

7. **`handoff-lint`.** No findings, and 45 lines that say `same at`.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/box-3-pass-5.md --base BASE --against HEAD
docs/handoffs/box-3-pass-5.md at 971aaed, against docs/handoffs/template.md at 971aaed
docs/handoffs/box-3-pass-5.md:2042: note: same at f1f7e67: src/CritterCabs.Contracts/Protos/dispatch.proto
docs/handoffs/box-3-pass-5.md:2043: note: same at f1f7e67: src/CritterCabs.ServiceDefaults/Calls.cs
docs/handoffs/box-3-pass-5.md:2044: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/DispatchGrpcService.cs
docs/handoffs/box-3-pass-5.md:2045: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/EveryCall.cs
docs/handoffs/box-3-pass-5.md:2046: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/AssignRideSpecs.cs
docs/handoffs/box-3-pass-5.md:2047: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/TurnDownOfferSpecs.cs
docs/handoffs/box-3-pass-5.md:2048: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/FakeDispatch.cs
docs/handoffs/box-3-pass-5.md:2049: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs
docs/handoffs/box-3-pass-5.md:2050: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/NextRide.cs
docs/handoffs/box-3-pass-5.md:2051: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs
docs/handoffs/box-3-pass-5.md:2052: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/ConfirmRideSpecs.cs
docs/handoffs/box-3-pass-5.md:2053: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/ReleaseCabSpecs.cs
docs/handoffs/box-3-pass-5.md:2054: note: same at f1f7e67: src/CritterCabs.AppHost/Program.cs
docs/handoffs/box-3-pass-5.md:2055: note: same at f1f7e67: src/CritterCabs.Contracts/Protos/fleet.proto
docs/handoffs/box-3-pass-5.md:2056: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/AskForCab.cs
docs/handoffs/box-3-pass-5.md:2057: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/AssignRide.cs
docs/handoffs/box-3-pass-5.md:2058: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-5.md:2059: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/FindCab.cs
docs/handoffs/box-3-pass-5.md:2060: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/Ride.cs
docs/handoffs/box-3-pass-5.md:2061: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/SendOffer.cs
docs/handoffs/box-3-pass-5.md:2062: note: same at f1f7e67: src/CritterCabs.Dispatch/Features/CabRide/TurnDownOffer.cs
docs/handoffs/box-3-pass-5.md:2063: note: same at f1f7e67: src/CritterCabs.Dispatch/Program.cs
docs/handoffs/box-3-pass-5.md:2064: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs
docs/handoffs/box-3-pass-5.md:2065: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabRide/CabRideModel.cs
docs/handoffs/box-3-pass-5.md:2066: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabRide/ConfirmRide.cs
docs/handoffs/box-3-pass-5.md:2067: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabRide/ReceiveOffer.cs
docs/handoffs/box-3-pass-5.md:2068: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabRide/ReleaseCab.cs
docs/handoffs/box-3-pass-5.md:2069: note: same at f1f7e67: src/CritterCabs.Fleet/Features/CabShift/Cab.cs
docs/handoffs/box-3-pass-5.md:2070: note: same at f1f7e67: src/CritterCabs.Fleet/Program.cs
docs/handoffs/box-3-pass-5.md:2071: note: same at f1f7e67: src/CritterCabs.ServiceDefaults/CritterCabs.ServiceDefaults.csproj
docs/handoffs/box-3-pass-5.md:2072: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/DispatchHost.cs
docs/handoffs/box-3-pass-5.md:2073: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/DispatchSpec.cs
docs/handoffs/box-3-pass-5.md:2074: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/FakeFleet.cs
docs/handoffs/box-3-pass-5.md:2075: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/FindCabSpecs.cs
docs/handoffs/box-3-pass-5.md:2076: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/LapseOfferSpecs.cs
docs/handoffs/box-3-pass-5.md:2077: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/TwiceOrAtOnce.cs
docs/handoffs/box-3-pass-5.md:2078: note: same at f1f7e67: tests/CritterCabs.Dispatch.Specs/WithoutFleet.cs
docs/handoffs/box-3-pass-5.md:2079: note: same at f1f7e67: tests/CritterCabs.EndToEnd.Specs/BothServices.cs
docs/handoffs/box-3-pass-5.md:2080: note: same at f1f7e67: tests/CritterCabs.EndToEnd.Specs/OfferingARide.cs
docs/handoffs/box-3-pass-5.md:2081: note: same at f1f7e67: tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs
docs/handoffs/box-3-pass-5.md:2082: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/EveryCall.cs
docs/handoffs/box-3-pass-5.md:2083: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/EveryEndpoint.cs
docs/handoffs/box-3-pass-5.md:2084: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/FleetHost.cs
docs/handoffs/box-3-pass-5.md:2085: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/FleetSpec.cs
docs/handoffs/box-3-pass-5.md:2086: note: same at f1f7e67: tests/CritterCabs.Fleet.Specs/ReceiveOfferSpecs.cs
No findings.
$ echo $?
0
```

8. **The working tree.** Nothing is printed.

```text
$ git status --porcelain
```

9. **CI.** [Run 52050199805](https://github.com/erikshafer/CritterCabs/actions/runs/52050199805) passed at `f1f7e67`, the last commit pushed before this Summary was written. It too had 245 passed, 50 skipped and none failed.

### Deviations

1. **The plan was committed twice.** Its first commit said that 120 more tests run than in pass 4. It is 72, and a second commit put that right before any file was placed.
2. **The edits were made with a small throwaway script,** which took the lines from the handoff and stopped unless each line to be replaced was there exactly once. The handoff doesn't say how to make them.
3. **Checks 1 to 3 and 6 to 8 ran after the tests, side by side.** The handoff asks for `handoff-lint` once checks 1 to 6 have come out. It ran beside checks 1, 2, 3 and 6, after 4 and 5. It only reads, and all came out as written.
4. **The pull request was opened before the skills' review and this report,** with a placeholder body, so that CI could run meanwhile. The handoff allows the placeholder and leaves the order open.
5. **The pull request's body leaves out the text of the 38 specs under check 5,** and links to this report for it. With it the body would be longer than GitHub allows, 65,536 characters.
6. **Of the longer skills, only the parts that bear on this code were read.** The skills log names them.
7. **A few commands more than the handoff names,** which only read: lists of the containers, volumes, networks and programs before and after the tests, and a look into the code comments that come with WolverineFx 7.4.2.

### Spent against projected

- **Wall-clock:** About 6 minutes, from the plan's commit to this report. Projected: 10 to 20.
- **Compute:** As projected: one build, one run of the suite with its PostgreSQL containers and the starts of the company in it, and `handoff-lint` once.
- **Erik's attention:** None so far, as projected. Docker was running.
- **Context and tokens:** One session, inside one context window, as projected. The skills and the handoff took the largest part of it.
- **The record:** 8 new files, this report among them, and 41 edited ones, in six commits and not five, with one pull request.
- **Scope:** The 49 paths, as projected.
- **Account usage:** One session, no subagents, as projected.
