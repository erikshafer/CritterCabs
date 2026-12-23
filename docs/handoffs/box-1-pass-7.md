# Box 1 · pass 7 — spike 5, a node stops

*Drafted 2026-12-22 in a cloud thread, after WolverineFx 7.4.1 merged, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-7-a-node-stops`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 5 and write its findings note. The spike answers one question by measuring:

> With two nodes sharing actor slots on PostgreSQL queues, what happens to a cab actor when its node stops, and what does CritterWatch show?

A trial before the freeze says that the cab moves to the other node by itself and loses nothing, but that its messages can come out of order, and that a killed node is silent for a minute first (see Context). So the spike's weight is on what a slice has to live with: how long a cab is silent, in what order its messages are then handled, what runs twice, and whether CritterWatch tells the truth meanwhile. This handoff gives what must be measured. How the programs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-7-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then add the pins:** place Appendix A. It holds one file between a line of four backticks with a language tag and the next line of four backticks. Place it with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-7.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Five pins are added, for what CritterWatch brings with it: WolverineFx.AI, WolverineFx.Http, WolverineFx.Http.Marten and WolverineFx.SignalR at 7.4.1, and Marten.PgVector at 10.6.0. No pin moves |

**Then build the spike**, in `spikes/05-a-node-stops/`, outside the solution:

- The cab service, a program with the cab as an `EventSourcedActor` on Marten, in `DurabilityMode.Balanced`, with four slots on PostgreSQL queues. Two processes of it, on one database and with one service name, are the two nodes.
- The CritterWatch console, a program and a project of its own, so that the cab service references only `Wolverine.CritterWatch`. The console's project references WolverineFx.Actors and the five new pins directly, so that no WolverineFx or Marten package in it is older than the repo's.
- The program that measures. It starts the others as processes, stops or kills them, and prints one line for each measure, way of stopping, timing and repeat, in the form spikes 1 and 2 used.
- One command runs it from start to finish: `dotnet run --project spikes/05-a-node-stops/Run`. `-- only 3 5` runs only those measures. It builds what it starts, and it starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers. Runs that go side by side each have a database and a console of their own.
- It references only packages pinned in `Directory.Packages.props`.
- Telemetry goes over PostgreSQL queues, as v1 has no broker. The console runs in ASP.NET Core's `Development` environment, which needs no licence key.
- The event a cab appends says which node handled it and which message caused it, so that the stream itself shows the order, the node and the time.
- Aim for the whole run to take under 30 minutes. A kill on Wolverine's own timings takes about 3 minutes and cannot be shortened, so run several databases side by side, as far as the PC carries it without changing a result. Say in the report how many.

**The ways to stop a node:**

| Way | What it is |
|---|---|
| Clean | The host is told to stop and ends by itself, as when a new version is deployed |
| Kill | The process is ended from outside, as when a machine fails |
| None | The control: both nodes keep running |

**The timings:**

| Timing | Settings on `opts.Durability` |
|---|---|
| Wolverine's own | None set. At 7.4.1: `HealthCheckPollingTime` 10 s, `StaleNodeTimeout` 1 min, `StaleNodeEjectionThreshold` 2, `CheckAssignmentPeriod` 30 s, `NodeReassignmentPollingTime` 5 s, `ScheduledJobPollingTime` 5 s, `DrainTimeout` 30 s |
| Short | `HealthCheckPollingTime`, `CheckAssignmentPeriod`, `NodeReassignmentPollingTime` and `ScheduledJobPollingTime` 1 s, `StaleNodeTimeout` 3 s. Wolverine's own test of an actor's failover uses the same values, and leaves `ScheduledJobPollingTime` alone |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | How long a cab is silent. From the surviving node, send numbered messages to a cab on the node that stops, ten a second, from 5 seconds before the stop until the cab has caught up, and the same to a cab on the surviving node. For each cab: the longest time between two handled messages. From the stop: when the database shows the slot on the other node, when the first message is handled there, when the stopped node's row goes, and when the cab has caught up | Clean, kill and none; the stopped node is the leader, and is not; both timings |
| 2 | What becomes of the messages, in the same runs. How many were sent, handled, lost and handled twice. How many were handled after a later one, by how many places, and how long they waited. Where each late message was when the node stopped: in the slot's queue, or already taken in by the node that stopped | As 1 |
| 3 | A message being handled when its node stops. Three cases: a clean stop that leaves the handler time to finish, a clean stop with `DrainTimeout` set to 2 seconds and a handler that takes 6, and a kill. How many times did the handler start, on which nodes, and how many events did it append? | Clean, kill; short |
| 4 | Work the cab had handed on. The cab cascades a message to a durable local queue, as spike 2's shape does, and its node stops before that queue's handler has run, and while it runs. Is the message handled, on which node, how long after, and how many times? | Clean, kill; short, and once each on Wolverine's own timings |
| 5 | Reminders. One due while no node owns the slot, one due after the move, and a recurring one with a 5 second interval. When does each fire, on which node, how late, and how many times? | Clean, kill; short |
| 6 | The node comes back. A new process starts 10 seconds after the cab has moved. Do slots move to it, does the cab, and how long is the cab silent this time? Are its messages in order? Then replace both nodes one after the other, as a deployment does: how many times does one cab move? | Clean; both timings |
| 7 | What CritterWatch shows, before, during and after. Read once a second, or as often as it answers, through its HTTP API, beside the same facts read from the cab service's database: the nodes, the leader, which node owns the cab's slot, whether a slot is shown without an owner, the counts of actors by node, the alerts and the timeline. For how long, and in what, does CritterWatch differ from the database? Does it raise an alert? Does its actor history show the messages that came late? | Clean, kill; Wolverine's own timings |

Run each measure three times and report every repeat, not an average. If repeats disagree, say so in the Finding. Order is the likeliest thing to vary, so a run in which it held does not stand for the others.

**Then look at CritterWatch's own pages**, since a person will read those and not the API. In one clean stop and one kill, on Wolverine's own timings, open the service's Cluster tab, the Actor Explorer and the Timeline before the stop, while the cab is silent, and after it has moved. Say what each page says, and where it differs from the API. Keep up to eight pictures as `.png` files in `spikes/05-a-node-stops/pages/`, for the findings and for a post. Press nothing that acts on the service, such as Eject or Trigger Election. Use whatever browser the pass can drive on Erik's PC, and add no package to the repo for it. If it can drive none, that is not a stop: measure 7's API reads stand, and the report says the pages were not seen.

**Then write `spikes/05-a-node-stops/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers both halves of the question. "For the model" says:

- what a cab's handlers must allow for when messages come late, out of order or twice, and which of CritterCabs' messages that matters to, such as a cab's position, an offered ride or the end of a shift;
- how long a cab can be silent on each timing, what the short timing costs, and which one the measurements support;
- what CritterWatch is good for here, and what it would not have told us.

If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, Wolverine's docs or CritterWatch's, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro: against JasperFx/wolverine, or, for CritterWatch, JasperFx/ProductSupport, which is its public tracker. Search both for the same finding first. Open nothing.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 5's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `Directory.Packages.props`, `docs/handoffs/box-1-pass-7-report.md`, `spikes/05-a-node-stops/FINDINGS.md` and other paths under `spikes/05-a-node-stops/`, and nothing else.
2. `sha256sum Directory.Packages.props` prints exactly the hash below. Git Bash's `sha256sum` prints `*` before the file name where the line below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
5e07c31aa4c846fd7abdddc9a136530c34b65ad310138ca9d286488dfda0af29  Directory.Packages.props
```

3. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
4. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project. `dotnet build` also exits 0 for each of `spikes/01-grpc-into-an-actor`, `spikes/02-actor-calls-a-service`, `spikes/03-bobcat-specs-an-actor` and `spikes/04-two-hosts-by-grpc/Specs`. `dotnet list <the console's project> package --include-transitive` shows no WolverineFx package below 7.4.1 and no Marten package below 10.6.0.
5. `dotnet run --project spikes/05-a-node-stops/Run` exits 0 and prints a line for every measure, way, timing and repeat. The report may cut SQL and log lines from this output. It keeps every measure's line. The same lines are in `FINDINGS.md`.
6. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the spike started, run 15 seconds after the last run ends, and no process the spike started is still running.
7. `FINDINGS.md` has all seven headings of the form, and its Finding answers both halves of the question from the measurements.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who will model a cab's whole shift on what you find, and who will show it to others. Report what happened, not what should have. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. The easy answer, that the cab moves and nothing is lost, is already likely, so do not stop there: look for the late message, the second run and the page that is wrong. Do not add a wait, a retry or a guard to the cab to make a result look better. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: good state 2 on `docs/state.md`, the five spikes. This is the last.
- Decided before this pass: v1 carries messages on PostgreSQL queues only, with no broker, in `docs/rulings/pre-footing.md`. The entries under spike 5 in `docs/rulings/box-1.md` are ruled by this freeze.
- From spikes 1 to 4:
  - A cab never calls another service in its own handler. It cascades to a durable local queue, whose handler makes the call. Measure 4 needs that shape, without the call.
  - Spikes 1 and 2 killed a host by its process and started it again on the same database. There was one node, in `Solo` mode, so no slot moved.
  - Setting up the tables writes their SQL to the console, which would bury the lines. Spike 1's `CabHost.cs` has a way round it.
- Not in this pass: a node that is paused and then wakes while the others think it dead, and the fence for it, `FenceExclusiveDatabaseQueueListeners`; both nodes stopping at once; long-running steps; a ride as a saga; gRPC; Bobcat specs over two nodes; CritterWatch's operator actions and its MCP server; more than one console; Aspire. When CritterWatch comes into CritterCabs stays with the charter.
- How CritterWatch is obtained and run, checked on 2026-12-22:
  - Its packages are on nuget.org, with no private feed: `CritterWatch` for the console and `Wolverine.CritterWatch` for each watched service, both 2.1.0, the newest. They need WolverineFx 7.2.0 or later.
  - Its licence allows non-production use. Its docs say that reading is free without a key, for any number of services, and that acting on a service needs a paid one. In `Development` its own licence endpoint answered with the tier "Development", everything on and no expiry. So nothing here needs Erik to buy, sign in or enter anything.
  - Its docs: <https://critterwatch.jasperfx.net/>. The page on transport channels covers PostgreSQL queues.
- What was read, and not measured, on 2026-12-22, at Wolverine's tag `V7.4.1` and in CritterWatch's docs:
  - `docs/guide/durability/actors.md`, line 16, promises that an actor handles its messages "strictly one at a time, in order". `docs/guide/messaging/partitioning.md`, lines 422 and 423, says that after a crash the order is "best effort", since the recovery of a dead node's messages loads them in no order.
  - `docs/guide/durability/leadership-and-troubleshooting.md` says that a killed node is ejected after a little over a minute on Wolverine's own timings, and that messages it had taken in are released only then. `docs/guide/durability/postgresql.md` says a killed node can hold up to about 500 of them.
  - A PostgreSQL queue is polled, every 5 seconds when it is idle. So a message to a cab on the other node can wait that long with no node stopping. A message sent on the node that owns the slot skips the queue.
  - CritterWatch's docs list no alert for a node that is gone. `ServiceOffline` needs every node of a service to be silent for 5 minutes, and never fires on a console that watches one service. Its Cluster tab marks a node amber after 60 seconds of silence and red after 150.
- Checked before the freeze, in a cloud container on 2026-12-22, with SDK 11.0.101, `postgres:19.0`, the versions in Appendix A, except that two of the clean stops ran without the five new pins: a throwaway trial outside the repo, with one cab service on two nodes, 12 cabs, one console and ten messages a second to each of two cabs. It ran five clean stops, three of them on short timings, and three kills on Wolverine's own. These results are a trial's, and the pass measures them again:
  - In all eight runs, every message was handled once, nothing went to the dead letters, and the cab on the other node was not disturbed.
  - **After a clean stop** the cab went on at the other node, with no silence longer than 8 seconds, 3 of which were a handler told to take that long.
  - **After a kill** the cab was silent for about a minute. The messages the dead node had already taken in came last: in one run, message 11 was handled after message 753, about 77 seconds after the kill.
  - **The order broke** in all three kills and in three of the five clean stops, two of them on Wolverine's own timings. In one, message 85 was handled before 18 to 84. That is documented for a crash. No line was found that says so for a clean stop, so that may be a finding.
  - A reminder that came due during the move fired once, on the new node: within 4 seconds of its time after a clean stop, and over a minute late after a kill.
  - CritterWatch 2.1.0 worked beside WolverineFx 7.4.1. It showed the cab's node and slot, and its timeline had "Node 2 left" after a clean stop, and "Dormant node 2 ejected" after a kill. It raised no alert in the two minutes after a kill.
  - The console did not listen to its own queue until it was told to with `ListenToPostgresqlQueue("critterwatch")`. Until then it stayed empty and logged nothing, while the queue filled. The docs page on transport channels does not seem to show the console's side for PostgreSQL. If the pass sees the same, draft it.
  - The Actor Explorer's "At a glance" said that the service cannot count its actors and needs a newer `Wolverine.CritterWatch`, though the service was on 2.1.0, announced the feature, and the console's API answered with the counts. If the pass sees the same, draft it.
  - The API is under `/api/critterwatch/`: `services/{name}`, `services/{name}/agents`, `services/{name}/actors/summary`, `services/{name}/actors/actor?uri=actor://cab/{id}`, `services/{name}/actors/history?uri=…`, `alerts` and `timeline`. The actor routes ask the service itself and can take 5 seconds to answer, or time out while a node is dead, so read them apart from the others.
  - A page fills only once it has connected to the console, some seconds after it loads. Chrome's own `--screenshot` took it too early; a browser driven by a script, with a wait, did not.
- In a rerun by the look-over, one database with its two nodes and a console held up to 36 connections. PostgreSQL allows 100 unless told otherwise, so more than two databases side by side need a higher `max_connections` on the spike's container. The trial and the rerun set it to 500.
- Windows has no `SIGTERM` for a clean stop from outside. The trial's nodes read their commands, `stop` among them, from standard input.
- Newer versions on NuGet on 2026-12-22, and not used: TUnit 1.95.10. This spike has no specs, so TUnit does not matter to it. Every other pin is the newest.
- Skills run while drafting: none. This handoff was drafted in a cloud thread, where the JasperFx AI skills are not, and it holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin but Appendix A's, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary, the state page or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: list the JasperFx AI skills on Erik's PC, and use those whose names or descriptions cover Wolverine actors, more than one node, PostgreSQL queues, or CritterWatch. Use them only to review the spike's programs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- The spike stops only processes and containers it started itself, by their ids. Erik's PC holds older containers of the same image, which stay as they are.
- The console listens on `127.0.0.1` only. No picture or log that is committed holds a connection string, a machine name or a path of Erik's PC.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. If CritterWatch asks for a key or will not run on these versions, finish measures 1 to 6 first. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `Directory.Packages.props`

````xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="CritterWatch" Version="2.1.0" />
    <PackageVersion Include="Wolverine.CritterWatch" Version="2.1.0" />
    <PackageVersion Include="WolverineFx" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Actors" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Grpc" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.AI" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Http" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Http.Marten" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Marten" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.SignalR" Version="7.4.1" />
    <PackageVersion Include="Marten" Version="10.6.0" />
    <PackageVersion Include="Marten.PgVector" Version="10.6.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.9" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````
