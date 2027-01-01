# CritterCabs

[![CI](https://github.com/erikshafer/CritterCabs/actions/workflows/ci.yml/badge.svg)](https://github.com/erikshafer/CritterCabs/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/erikshafer/CritterCabs)](https://github.com/erikshafer/CritterCabs/releases)
[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)
[![PostgreSQL 19](https://img.shields.io/badge/PostgreSQL-19-4169E1.svg)](src/CritterCabs.AppHost/Program.cs)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A cab company's dispatch system, built as a reference application for actors and gRPC in .NET. It runs on [Wolverine](https://wolverinefx.net) and [Marten](https://martendb.io), from the JasperFx Critter Stack, and on PostgreSQL, with no message broker.

It is for you if you want to see:

- **an actor and a saga, both event-sourced, in a system that does something:** a cab on shift is an actor, and a ride is a saga;
- **two services that call each other by gRPC,** from `.proto` contracts, and a gRPC stream that pushes to a client;
- **what happens when things fail:** one of two copies of a service is killed or hangs, the database goes away, or a message comes twice, late or out of order;
- **specs written before the code,** from an [Event Model](https://eventmodeling.org) that is in the code too.

The whole company starts with one command, and a simulator can play its drivers and customers.

## Run it

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it, and no other version builds the repo.
- **Docker, running,** for PostgreSQL.

```sh
git clone https://github.com/erikshafer/CritterCabs.git
cd CritterCabs
dotnet run --project src/CritterCabs.AppHost
```

This starts PostgreSQL, two copies of Fleet, Dispatch and the [CritterWatch](https://critterwatch.jasperfx.net) console, and prints a link to [Aspire](https://aspire.dev)'s dashboard. The first build downloads several hundred MB. After that it is ready in about 10 seconds. Ctrl+C stops it all, and nothing is kept: each start has empty databases.

### Watch a working day

On the dashboard, press Start at `simulator` and open its log. 20 drivers start their shifts and 25 customers ask for rides, until you press Stop:

```text
00:00:00  20 drivers and 25 customers
00:00:19  Cab 16 says yes: a ride from Old Town
00:00:20  Cab 16 is on the way to 73 Old Town Street
00:00:21  Cab 3 says no: a ride from Airport
00:00:23  Cab 15 is free again: Customer cancelled
00:00:25  Cab 16 has its customer on board
00:00:35  Cab 16 has dropped its customer off
```

When it sees something wrong, such as one ride in two cabs, the log says WRONG at once. A quiet log doesn't prove a good day, though. Some things are only checked at the end of a day, which this one doesn't have: whether every ride has ended, whether anybody was driven at all, and whether Dispatch says the same of each ride as its driver did.

For a day that ends by itself, makes those checks and says whether all was well, start the company with `dotnet run --project src/CritterCabs.AppHost -- --Simulator:Seconds=60`, and then press Start as before. `Simulator:Cabs` and `Simulator:Customers` change how many there are. With very few cabs the end can take more than 10 minutes, since Dispatch looks that long for a cab.

### Ask for a ride yourself

Do it while the simulator runs, so that there are cabs. Take Dispatch's address from the dashboard, the one called `http` and not `grpc`, and put it in place of `http://localhost:5000`. The commands are for bash or PowerShell 7:

```sh
curl -i http://localhost:5000/rides -H "Content-Type: application/json" -d '{"rideId":"7b0c1f5e-3c0e-4d0a-9a53-0d6f1c2b8e11","zone":"Harbour","address":"1 Pier Road"}'

curl http://localhost:5000/rides/7b0c1f5e-3c0e-4d0a-9a53-0d6f1c2b8e11
```

The second call says how the ride stands: `Looking for a cab`, then `On the way` with the cab's number, `On board` and `Dropped off`. Send the first one again and nothing changes, since it is the same ride. The next ride needs an id of its own. The zones are Harbour, Old Town, Station and Airport.

### Break it

While the simulator runs, kill one of the two processes called `CritterCabs.Fleet`. The other copy has all the cabs after about 5 seconds, and their rides go on. Start, on the dashboard, brings the dead copy back.

### Look inside

- **The dashboard** has the logs of each service, and the trace of all that a request caused, across both of them.
- **CritterWatch** shows both services, their messages and the cabs, and the Event Model as the code has it. Its address is on the dashboard. It is a commercial product of JasperFx. Looking is free, and its actions need a licence, though not here, in Development.
- **Aspire sends usage data to Microsoft,** from its command line, which the first build runs once, and from its dashboard at each start. Set `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` before the first build to turn both off.

## How it works

```mermaid
flowchart LR
    customer([Customer]) -->|HTTP| ride
    subgraph Dispatch
        ride["Ride: a saga"] --- dispatchdb[(PostgreSQL)]
    end
    subgraph Fleet["Fleet, two copies"]
        cab["Cab: an actor"] --- fleetdb[(PostgreSQL)]
    end
    ride <-->|gRPC| cab
    office([Office]) -->|HTTP| cab
    terminal([Driver's terminal]) -->|gRPC or HTTP| cab
    Fleet -->|gRPC stream| terminal
```

- **A customer asks Dispatch for a ride.** Dispatch asks Fleet for a free cab and offers it the ride. The driver has 30 seconds to say yes. After a no, or no answer, Dispatch looks for the next cab.
- **Once a driver says yes,** Dispatch confirms the ride and sends the address. The driver then reports the pick-up and the drop-off. The customer can read how the ride stands at any time, and cancel it until they are on board.
- **A cab handles its messages one at a time,** so two offers can't both win it. Its messages wait in PostgreSQL queues, and the two copies of Fleet share the cabs between them.
- **Every change is an event in Marten,** saved together with the messages that follow from it. So a service that dies in the middle goes on where it was.
- **The driver's terminal holds a gRPC stream open,** on which Fleet sends the screen whenever it changes. What the driver does comes in over gRPC or HTTP, with the same checks.

## What to read in the code

Most slices, such as Accept an offer, have one file each, with the command, the event and the endpoint or handler. What a cab or a ride decides is in `Cab.cs` and `Ride.cs`.

| To see | Open |
|---|---|
| An event-sourced actor | [`Cab.cs`](src/CritterCabs.Fleet/Features/CabShift/Cab.cs) |
| An event-sourced saga, with its timers | [`Ride.cs`](src/CritterCabs.Dispatch/Features/CabRide/Ride.cs) |
| One command over HTTP and gRPC, checked at the door and decided by the actor | [`AcceptOffer.cs`](src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs) |
| The gRPC contracts | [`Protos`](src/CritterCabs.Contracts/Protos) |
| A gRPC client, and a call that is made again until it arrives | [`Calls.cs`](src/CritterCabs.ServiceDefaults/Calls.cs) |
| A gRPC stream that sends each change | [`WatchScreen.cs`](src/CritterCabs.Fleet/Features/CabRide/WatchScreen.cs), woken by PostgreSQL in [`ScreenBell.cs`](src/CritterCabs.Fleet/Features/CabRide/ScreenBell.cs) |
| Actors shared by two copies of a service, and the retry rules | Fleet's [`Program.cs`](src/CritterCabs.Fleet/Program.cs) |
| Leaving a copy that hangs | [`AsksAgain.cs`](src/CritterCabs.ServiceDefaults/AsksAgain.cs) for the calls, [`LeaderWatch.cs`](src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs) for the cabs |
| A request that can safely be sent twice | [`RequestRide.cs`](src/CritterCabs.Dispatch/Features/CabRide/RequestRide.cs) |
| Views that are saved together with their events | [`CabOnShift.cs`](src/CritterCabs.Fleet/Features/CabShift/CabOnShift.cs), [`RideStatus.cs`](src/CritterCabs.Dispatch/Features/CabRide/RideStatus.cs) |
| The Event Model in C# | [`CabShiftModel.cs`](src/CritterCabs.Fleet/Features/CabShift/CabShiftModel.cs) |
| A slice's specs, in [Bobcat](https://github.com/JasperFx/bobcat) | [`AcceptOfferSpecs.cs`](tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs) |
| Tests that kill and freeze a copy of Fleet in the running company | [`WholeCompany.cs`](tests/CritterCabs.EndToEnd.Specs/WholeCompany.cs) |
| The whole company in one file | the AppHost's [`Program.cs`](src/CritterCabs.AppHost/Program.cs) |

`dotnet test --solution CritterCabs.slnx` runs all specs and tests. It needs Docker. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).

## What it leaves out

CritterCabs shows how the parts work together. It is not a product to deploy as it is.

- **There is no sign-in and no page.** Everything is reached over HTTP or gRPC, and whoever has a ride's id can read and cancel it.
- **There are no fares and no payments,** and no booking ahead. [The cut list](docs/cut-list.md) has what was left out, and what would bring it in.
- **Some code is there only to get round a gap in Wolverine,** and a comment there says so. Check whether your version still needs it before you copy it.
- **[The open items](docs/open-items.md)** list what is known and not settled, such as what to do before a service runs outside Development or on a database that is kept.

## What we measured first

Actors are new in Wolverine 7, so most of the design rests on spikes: small programs that each answer one question by measuring it. Each links to its note, which has the numbers, the command that runs it and what a later version of Wolverine changed.

| Question | Answer |
|---|---|
| [1. Can a gRPC call go into an actor?](spikes/01-grpc-into-an-actor/FINDINGS.md) | Yes, if it sends the message and replies at once. The service that Wolverine generates runs the message beside the actor's mailbox, and refused 18 of 20 calls that overlapped. |
| [2. Which call out of an actor survives a failure?](spikes/02-actor-calls-a-service/FINDINGS.md) | One made by the handler of a durable local queue. It lost nothing and never held up the mailbox. No shape did the work exactly once through every failure. |
| [3. Can Bobcat specify an actor?](spikes/03-bobcat-specs-an-actor/FINDINGS.md) | Yes, with reminders that fire when a step lets time pass. There is one clock for the whole run, so the specs that move it run one at a time. |
| [4. Can two services call each other in one spec run?](spikes/04-two-hosts-by-grpc/FINDINGS.md) | Yes, in memory for most specs. A few need a real connection, since memory hides deadlines, outages and a server that refuses gRPC. |
| [5. What happens to a cab when its node stops?](spikes/05-a-node-stops/FINDINGS.md) | It goes on at the other node, and nothing is lost or saved twice. On Wolverine's own timings that takes about 10 seconds after a clean stop and a minute after a kill. Newer messages can pass older ones. |
| [6. Does all that work with `.proto` contracts?](spikes/06-proto-contracts/FINDINGS.md) | Yes. But some things were lost without an error: correlation and tenant ids on calls, and data when a generated class went through a queue. |
| [7. Can a stream push each offer once and in order?](spikes/07-a-stream-from-an-actor/FINDINGS.md) | Yes, if it reads the cab's events: none of 12,186 offers was lost or doubled, and the median was 4 milliseconds late. A stream that the cab only tells loses every offer made in the other copy. |
| [8. How can calls leave a copy that hangs?](spikes/08-leave-a-hung-copy/FINDINGS.md) | Send a call again over a new connection after a second without an answer, and let the first go on. No call was lost, and the slowest took 2 seconds. A service that is only slow then does the work twice. |
| [10. What does a cab do whose code never returns?](spikes/10-a-stuck-cab/FINDINGS.md) | 49 in one slot hold up nobody, and 50 hold up the whole slot. No log, health check or console says so. Even one can hold up customers, since it stays first in line for the next ride. |

The ninth measured [how this project itself is made](spikes/09-the-process-by-its-record/FINDINGS.md).

To run one, take the command from its note, such as `dotnet run --project spikes/01-grpc-into-an-actor`. That one takes about 70 seconds, the others up to 13 minutes, and the tenth 36. In the third, fourth and sixth some specs fail on purpose: each failure is a measurement.

**What we found went back to JasperFx,** as more than 40 issues and more than a dozen merged pull requests. On 2027-01-01 all of those issues were closed. Small programs that show many of them are in [critter-stack-repros-2026-dec](https://github.com/erikshafer/critter-stack-repros-2026-dec).

## How it was made

Each chapter of the company's story was first laid out on an Event Model: its screens, commands, events and views, in slices along a timeline. Each slice was then declared in code with its specs pending, and built until they passed. The work ran in short timeboxes, and each ends with a retrospective that says what it cost.

It is made by [Erik Shafer](https://www.appendonly.net/) with AI assistance. Erik brings the ideas, the high-level design and code examples, and makes the decisions. One that is cheap to undo can go ahead first, and Erik sees it afterwards. Claude drafts the plans and writes the code from a frozen handoff, a finished instruction that is never edited again. A separate look-over reruns its checks before it merges. Those coding passes also use the [Critter Stack AI Skills](https://ai-skills.jasperfx.net/), a commercial product of JasperFx that is not in this repo.

All of it is kept, so you can read why something is the way it is. To follow one slice, Accept an offer, from start to end: [its handoff](docs/handoffs/box-3-pass-5.md), [the report](docs/handoffs/box-3-pass-5-report.md), [the code](src/CritterCabs.Fleet/Features/CabRide/AcceptOffer.cs) and [its specs](tests/CritterCabs.Fleet.Specs/AcceptOfferSpecs.cs).

| Where | What |
|---|---|
| [`docs/event-model`](docs/event-model/README.md) | The Event Model, with a link to its canvas, and what was learned as each slice was built |
| [`docs/rulings`](docs/rulings) | Every decision, and when it was made |
| [`docs/handoffs`](docs/handoffs) | What each pass was told to do, and its report |
| [`docs/retros`](docs/retros) | The retrospectives |
| [`docs/glossary.md`](docs/glossary.md) | The words that the docs use, such as box, pass and slice |
| [`AGENTS.md`](AGENTS.md) | The rules that the Claude sessions work by |
| [`.claude/skills`](.claude/skills) | The repo's own skills for them |

The process is being written up for [AppendOnly.net](https://www.appendonly.net/).

## Where it stands

**The newest release is [v1.0.1](https://github.com/erikshafer/CritterCabs/releases/tag/v1.0.1), from 2027-01-01.**

- **[v1.0.0](https://github.com/erikshafer/CritterCabs/releases/tag/v1.0.0)** has the whole system: a shift and a ride run from start to end across both services, with the driver's live screen, the simulator, and going on when a copy of Fleet dies or hangs.
- **v1.0.1** mends what the simulator says of a day. Fleet and Dispatch are the same as in v1.0.0.

More fixes, newer packages and new things come out as later versions, and [`AGENTS.md`](AGENTS.md#releases) says what their numbers mean. [The state page](docs/state.md) says what comes next.

Is something wrong here, or hard to follow? [Open an issue](https://github.com/erikshafer/CritterCabs/issues).

## Further reading

- [Actors](https://wolverinefx.net/guide/durability/actors) and [gRPC](https://wolverinefx.net/guide/grpc/) in Wolverine's docs.
- [Actors in Wolverine 7](https://jasperfx.net/news/actors-in-wolverine-7) and [Wolverine for long-running workflows](https://jasperfx.net/news/wolverine-for-long-running-workflows), from JasperFx.
- [Wolverine for Orleans and Akka.NET Users](https://wolverinefx.net/introduction/from-orleans-and-akka), for those who know another actor framework.

## License

MIT. See [`LICENSE`](LICENSE).
