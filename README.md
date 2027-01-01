# CritterCabs

[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PostgreSQL 19](https://img.shields.io/badge/PostgreSQL-19-4169E1.svg)](spikes/README.md)
[![Stage: building](https://img.shields.io/badge/stage-building-orange.svg)](docs/state.md)

A reference project for the JasperFx Critter Stack, [Wolverine](https://wolverinefx.net) and [Marten](https://martendb.io) on .NET and PostgreSQL: one cab company's dispatch system, modelled with [Event Modeling](https://eventmodeling.org) and built one vertical slice at a time. Its focus is Wolverine's [actors](https://wolverinefx.net/guide/durability/actors) and its [gRPC support](https://wolverinefx.net/guide/grpc/) for calls between services.

- **Where it stands:** the first version is finished, in four timeboxes, and a retrospective of [the first](docs/retros/box-1.md), [the second](docs/retros/box-2.md), [the third](docs/retros/box-3.md) and [the fourth](docs/retros/box-4.md) says what each cost. The footing is in, and all ten spikes are measured, each with its findings note. [The charter](docs/charter.md) is ruled. Chapter 1, a cab's shift, is [modelled](docs/event-model/README.md) in seven slices and declared in code. All seven are built in Fleet, and their 64 specs pass. Chapter 2, a ride, is modelled in 18 slices across two services, Dispatch and Fleet, and declared in code. All 18 are built, from the customer's request to the drop-off or a cancel, with what the driver sees of it, and their 191 specs pass. That is all that the first version was to do. The last session of the fourth timebox added a second copy of Fleet, which goes on with the cabs when the first one dies. The fifth timebox, the first after that version, gave a cab's terminal a gRPC stream on which Fleet pushes the driver's screen, and has [its retrospective](docs/retros/box-5.md) too. The sixth added a simulator, which plays the drivers and the customers, and a way for a driver's commands to come in over gRPC too. It has [its retrospective](docs/retros/box-6.md) as well. The seventh lets the company go on when a copy of Fleet doesn't die but hangs, and [its retrospective](docs/retros/box-7.md) says how. [The state page](docs/state.md) says where it stands today. Versions are on [the releases page](https://github.com/erikshafer/CritterCabs/releases), and [`AGENTS.md`](AGENTS.md) says what their numbers mean.
- **What to expect:** a small dispatch system, and the experiments it rests on. The system grew slice by slice, each specified before it was built. Both services run, Fleet in two copies and Dispatch in one, each reached over HTTP. When a copy of Fleet is killed, the other goes on with its cabs after about 5 seconds, and with the rides they have. When a copy hangs instead, a call of Dispatch goes to the other after a second or two, and its cabs after about 5. [One command](#run-the-company) starts them with their databases, and with JasperFx's console CritterWatch to look at them. A customer can ask for a ride and see how it stands. Dispatch asks Fleet for a free cab by gRPC and offers it the ride. When the driver says no, the ride goes to the next cab. Once a driver says yes, Dispatch gives the cab the ride and the customer's address, and the customer reads that it is on the way. The driver says when the customer is on board and when they are dropped off, and the customer reads that too. Until the customer is on board, the customer or the office can cancel the ride, and the cab hears why. After the ride the cab is free for its next one. The driver sees the offer, and then the address, on the cab's screen. The cab's terminal holds a gRPC stream open for it, and has an offer about 0.02 seconds after Dispatch made it. When a copy of Fleet dies, the stream is opened again at the other. There is no page for it, as for all the rest here, but it can be read at an address too. All that a driver does can come in over the same connection, or over HTTP. A simulator can play 20 drivers and their customers, so that the company runs by itself. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command.
- **Built on:** .NET 11, Wolverine 7 with WolverineFx.Actors and WolverineFx.Grpc, Marten 10, CritterWatch 2, [Aspire](https://aspire.dev) 17, [Bobcat](https://github.com/JasperFx/bobcat), [Alba](https://jasperfx.github.io/alba/) 9 and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).

CritterCabs is one cab company with its own cabs, not a ride-sharing marketplace. It has two services, Fleet and Dispatch. A cab on shift is a Wolverine actor in Fleet, which handles its messages one at a time, in order, from its own mailbox. A ride is a saga in Dispatch, a long-running workflow that follows one trip from the request to the drop-off. The services call each other by gRPC, on contracts written as `.proto` files, and their messages wait in PostgreSQL queues: there is no message broker in the first version. Its data is kept in Marten, on PostgreSQL, and its specs are written in Bobcat's steps before the code they measure.

## Spikes first

Actors are new in Wolverine 7, so CritterCabs measures them, and the gRPC calls in and out of them, before it models anything. Four came later: the sixth, on `.proto` contracts, ran while chapter 1 was modelled, before the first slice that uses gRPC, the seventh, on a gRPC stream, the eighth, on a copy of a service that hangs, and the tenth, on a cab whose code never returns, once the first version was finished. The model and the build passes then rest on what Wolverine does, not on what was read about it. Each spike keeps its code, the commands it ran, what they printed and what it found, in [`spikes/`](spikes). The ninth measured [how this project itself is made](spikes/09-the-process-by-its-record/FINDINGS.md), from its own record.

| No. | Question | Finding |
|---|---|---|
| 1 | [gRPC into an actor](spikes/01-grpc-into-an-actor/FINDINGS.md): what does Wolverine's gRPC shim do with a message that an actor handles, and how can the call be acknowledged while the message still goes through the actor's mailbox? | The generated shim runs the message beside the mailbox, not through it, and refused 18 of 20 calls that overlapped. Sending the message and replying at once keeps the mailbox's order and loses nothing, even when the host is killed. |
| 2 | [An actor calls another service](spikes/02-actor-calls-a-service/FINDINGS.md): which shape of call survives a failure, and does Wolverine have a gRPC message transport? | Cascading to a durable local queue, whose handler makes the call, never lost the cab's request or held its mailbox, but no shape got the work done exactly once through every failure. The gRPC transport exists and is not durable. |
| 3 | [Bobcat specifies an actor](spikes/03-bobcat-specs-an-actor/FINDINGS.md): can Bobcat's steps specify an event-sourced actor, with a reminder that fires when time passes? | Yes. On Wolverine 7.4.1 a reminder fires inside the step in which time passes, on Bobcat's own clock. That is one clock for the whole run, so the specs that move it run one at a time. Specs can share a host only if they all run one at a time, with a reset before each. |
| 4 | [Two services in one spec run](spikes/04-two-hosts-by-grpc/FINDINGS.md): can two hosts started with Alba call each other by gRPC? | Yes, in both directions, with no change to the services. In memory suits most of a slice's specs, with a few over a real connection beside them, because memory hides a server that refuses gRPC, a deadline, an outage, a stop during a call and the trace id. |
| 5 | [A node stops](spikes/05-a-node-stops/FINDINGS.md): with two nodes sharing actor slots on PostgreSQL queues, what happens to a cab when its node stops, and what does CritterWatch show? | The cab goes on at the other node by itself, and nothing is lost or saved twice. On Wolverine's own timings it is silent for about 10 seconds after a clean stop and about a minute after a kill. The order does not hold: newer messages can be handled before older ones. CritterWatch shows the move within seconds, but shows a killed node as healthy for the first minute. |
| 6 | [`.proto` contracts](spikes/06-proto-contracts/FINDINGS.md): do spike 1's call into the cab and spike 4's two services in one spec run still work with `.proto` contracts? | Yes, both. The call answers in milliseconds and keeps the mailbox's order. Some things are lost without an error: every call through a `.proto` client carries one wrong correlation id and no tenant id, which one registration works around, and a generated class loses data on a queue. |
| 7 | [A gRPC stream from an actor](spikes/07-a-stream-from-an-actor/FINDINGS.md): when Fleet pushes each new offer to a driver's terminal over an open stream, does every offer arrive once and in order, also when the copy of Fleet that holds the cab is killed, and how late? | Yes, when the stream reads the cab's events from where the terminal left off: none of 12,186 offers was lost or doubled at either of its two terminals, and woken by PostgreSQL's `NOTIFY` they came 4 milliseconds late, as the median. A stream that the cab only tells loses every offer made in the other copy. What goes wrong says nothing: a dead connection without pings, a stop that waits 30 seconds for an open stream, and an empty stream when a retry rule matches. |
| 8 | [Leaving a copy that hangs](spikes/08-leave-a-hung-copy/FINDINGS.md): when one of Fleet's two copies hangs, how can Dispatch's gRPC calls go to the other, how long does that take, and what does it cost when nothing hangs? | Send a call that has no answer after a second again over a new connection, and let the first try go on: no call was lost, and the slowest took 2 seconds. Pings leave late, or never when only the handlers hang. A slow Fleet then does the work twice, and an overloaded one can stay down if it goes on working for calls that were broken off. When the copy is the leader, its cabs stay silent all the same, and rides are still offered to them. |
| 10 | [A cab whose code never returns](spikes/10-a-stuck-cab/FINDINGS.md): how many such cabs hold up the others, who notices, and what gets a stuck cab going again? | 49 in one slot hold up nobody, and 50 hold up all of that slot, for as long as they are stuck. No log, health check or console says so. Killing the cab's copy helps, and costs its other cabs 5 to 6 seconds. Moving the slot can silence it for 40 seconds, and a healthy one for 60. In the whole company one stuck cab is enough to do harm: it stays first in line, and a customer waited 38 seconds for a cab instead of 2. |

What spikes 1 to 3 found went back to JasperFx as issues, each with a small repro. From spikes 1 and 2: [#6759](https://github.com/JasperFx/wolverine/issues/6759), [#6760](https://github.com/JasperFx/wolverine/issues/6760), [#6761](https://github.com/JasperFx/wolverine/issues/6761), [#6762](https://github.com/JasperFx/wolverine/issues/6762) and [#6763](https://github.com/JasperFx/wolverine/issues/6763). All five are fixed in Wolverine 7.3.0. From spike 3: [#6900](https://github.com/JasperFx/wolverine/issues/6900) and [#6901](https://github.com/JasperFx/wolverine/issues/6901), fixed in Wolverine 7.4.1, and [Bobcat's #991](https://github.com/JasperFx/bobcat/issues/991), which we found fixed in Bobcat 1.7.0. Spikes 1 and 2 were measured on 7.2.0, spikes 3 and 4 on 7.3.0, spikes 5 and 6 on 7.4.1, and spikes 7, 8 and 10 on 7.4.3. Each note says what a later version changed.

## Run a spike

You need:

- **The .NET SDK 11.0.101, exactly.** [`global.json`](global.json) pins it with roll-forward disabled, so no other version builds the repo.
- **Docker, running.** A spike starts PostgreSQL in a container from the image `postgres:19.0`, and removes it when the run ends.

Then, from the repo root:

```sh
git clone https://github.com/erikshafer/CritterCabs.git
cd CritterCabs
dotnet run --project spikes/01-grpc-into-an-actor
```

Spikes 1 and 2 take about 70 seconds each and print one line for each measure and repeat. `-- only 3 5` runs only those measures. Spikes 3, 4 and 6 are test projects, so they run with `dotnet test --project spikes/03-bobcat-specs-an-actor`, `dotnet test --project spikes/04-two-hosts-by-grpc/Specs` and `dotnet test --project spikes/06-proto-contracts/Specs`, in about a minute each. Some of their specs fail on purpose: each failure is a measurement. Spike 5 runs with `dotnet run --project spikes/05-a-node-stops/Run`, in about 9 minutes. The repros under a spike's `repro/` folder run by themselves. Spike 7 runs with `dotnet run --project spikes/07-a-stream-from-an-actor/Run`, in about 9 minutes. Spike 8 runs with `dotnet run --project spikes/08-leave-a-hung-copy/Run`, in about 13 minutes. Spike 10 runs with `dotnet run --project spikes/10-a-stuck-cab/Run`, in about 36 minutes, and keeps a PC with 32 logical processors busy.

## Run the company

You need the same .NET SDK, and Docker running. Then, from the repo root:

```sh
dotnet run --project src/CritterCabs.AppHost
```

It starts PostgreSQL, two copies of Fleet, Dispatch and [CritterWatch](https://critterwatch.jasperfx.net), and prints the address of Aspire's dashboard. The dashboard shows each of them with its address, its logs and, once a request comes in, the trace of all that the request caused. CritterWatch's address is there too. CritterWatch shows both services, their messages and the cabs, and the Event Model as the code has it. Ctrl+C stops it all.

- **It is ready in about 10 seconds,** after a first build that downloads several hundred MB for Aspire. A cab can start a shift 5 to 9 seconds after that.
- **To see it at work,** press Start at `simulator` on the dashboard, and open its log there. It puts 20 cabs on shift and lets 25 customers ask for rides, until you press Stop. When it sees one ride in two cabs, its log says WRONG at once, and it ends with exit code 1 after Stop. With `-- --Simulator:Seconds=60` after the command above, it asks for rides for a minute, sees them all to their end, and says whether all was well. A day on which no customer was driven anywhere is not. With very few cabs the end can take more than 10 minutes, since Dispatch looks that long for a cab. `Simulator:Cabs` and `Simulator:Customers` change how many there are.
- **To see a cab go on without its copy,** end one of the two processes called `CritterCabs.Fleet`. The dashboard shows it as finished, and the other copy has all cabs after about 5 seconds. Start, on the dashboard, brings it back.
- **Nothing is kept.** Each start has empty databases.
- **Aspire sends usage data to Microsoft.** Its command line does, which the first build runs once, and its dashboard does at each start. To turn both off, set `ASPIRE_CLI_TELEMETRY_OPTOUT=true` and `ASPIRE_DASHBOARD_TELEMETRY_OPTOUT=true` before the first build.

## How it is built

CritterCabs is the second project of a refresh of Erik's Critter Stack reference apps. It starts from the process that [CritterCards](https://github.com/erikshafer/CritterCards), a trading-card shop, settled on, and hardens it.

The work runs in short timeboxes, each planned with points where it could stop and still be worth having. Spikes come first. Then each chapter of the company's story is laid out on an Event Model, its screens, commands, events and views in slices along a timeline, before any of it is built. Each slice is declared in code with its specs pending, handed off, and built until its specs pass.

CritterCabs is built by Erik Shafer with AI assistance. Erik brings the ideas, the high-level design and code examples, then works with Claude, which drafts the outputs for each step, such as plans, handoffs and decision cards, while Erik makes every decision that only he can make. One that is cheap to undo can go on without him, and he sees it when the timebox closes. Each decision is recorded as a ruling. Each build pass works from a frozen handoff (finished, and never edited again) on its own branch and opens a pull request, and a separate look-over reruns its checks before it merges. Erik says yes to the merge, except where the pass did just what its handoff says. On trial for one timebox, a handoff can be frozen without his yes too, once it has run on his machine and decides nothing that is his to decide. The coding passes run locally on Erik's machine, which has the [Critter Stack AI Skills](https://ai-skills.jasperfx.net/) installed, a commercial product from JasperFX Software LLC. The skills themselves are not in this repo, since they are JasperFX's product. Every handoff, report, ruling and retrospective is kept under [`docs/`](docs), so the reasoning behind each choice can be read alongside the code. [`AGENTS.md`](AGENTS.md) holds the rules the Claude sessions work by.

The process is written up as it happens, for a series of posts on [AppendOnly.net](https://www.appendonly.net/) and, ideally, a user group or conference talk.

## Where things are

| Path | Holds |
|---|---|
| [`spikes`](spikes) | The spikes, one folder each, outside the solution, each ending with its findings note |
| [`src`](src) | The services, one project each: Fleet, which commissions a cab, onboards a driver, installs a cab's terminal, starts a shift, takes a cab's position, lists the cabs on shift, shows what a cab's driver is asked to do, also over a gRPC stream that the cab's terminal holds open, takes the driver's yes or no to a ride and the word that the customer is on board or dropped off, and ends a shift over HTTP, takes all that a driver does over gRPC too, and finds a free cab for Dispatch, puts an offer to it and confirms or releases it over gRPC. It also holds its half of chapter 2's commands, events and views, and its Event Model as C#. And Dispatch, which takes a customer's request for a ride, shows how the ride stands and cancels it, over HTTP, looks for a cab until its time is over, gives the ride to the one whose driver says yes, and records the pick-up and the drop-off over gRPC, and holds the same for the other half of chapter 2. A third project, Contracts, holds the `.proto` files, the list of zones and the reasons for a cancel that both use. ServiceDefaults holds what lets a service be watched and call the other, Console is CritterWatch, Simulator plays the drivers and the customers from outside, and AppHost starts them all |
| [`tests`](tests) | The specs, one project for each service, and a third that runs both services with a real port between them, starts the whole company from the AppHost, lets the copy of Fleet that hands out the cabs hang there, and kills one while twelve terminals watch, and once more while the simulator runs. `dotnet test --solution CritterCabs.slnx` runs them. It needs Docker running, for PostgreSQL |
| [`.github/workflows`](.github/workflows) | CI: one workflow, which builds the solution and runs the specs on each pull request |
| [`docs/state.md`](docs/state.md) | Where the project stands: the box, the sessions spent and each slice's stage |
| [`docs/open-items.md`](docs/open-items.md) | What is known and not settled yet, grouped by the moment it comes due |
| [`docs/charter.md`](docs/charter.md) | Why the project exists, its scope, its exit and a slice's stages |
| [`docs/event-model`](docs/event-model/README.md) | The board file of each chapter of the Event Model, and the link to the canvas |
| [`docs/rulings`](docs/rulings) | Every decision, one entry each, with when it was made, in one file for each box |
| [`docs/handoffs`](docs/handoffs) | The frozen instructions each pass worked from, and its report |
| [`docs/brief`](docs/brief) | What CritterCab, the archived project before this one, knew and chose. It is reference, and nothing is copied from it |
| [`docs/research`](docs/research) | What was read about the tools before they were measured, with its date and sources |
| [`docs/glossary.md`](docs/glossary.md) | Every term the docs use |
| [`docs/cut-list.md`](docs/cut-list.md) | What was parked, each with the trigger that would bring it back |
| [`docs/tooling-triggers.md`](docs/tooling-triggers.md) | Tools not yet built or adopted, each with its trigger |
| [`docs/retros`](docs/retros) | One file for each retrospective |
| [`docs/skills`](docs/skills) | The triage of the repo's own skills: what each is for, and the verdict on it |
| [`.claude/skills`](.claude/skills) | The repo's own skills, each a `SKILL.md` with the scripts it owns: `handoff-lint`, which checks a handoff against the template and a pass's files against its hash list, and `expert-review`, which reviews a chapter's model or a box as a cab-trade expert and an adversary |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## Further reading

- [Actors](https://wolverinefx.net/guide/durability/actors) and [gRPC](https://wolverinefx.net/guide/grpc/) in Wolverine's docs.
- [Actors in Wolverine 7](https://jasperfx.net/news/actors-in-wolverine-7) and [Wolverine for long-running workflows](https://jasperfx.net/news/wolverine-for-long-running-workflows), from JasperFx.
- [Wolverine for Orleans and Akka.NET Users](https://wolverinefx.net/introduction/from-orleans-and-akka), for those who know another actor framework.
- [eventmodeling.org](https://eventmodeling.org), where Event Modeling is described.

## License

MIT. See [`LICENSE`](LICENSE).
