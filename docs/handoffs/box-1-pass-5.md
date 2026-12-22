# Box 1 · pass 5 — spike 4, two services in one spec run

*Drafted 2026-12-22 in a cloud thread, after spike 3 merged, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-5-two-hosts-by-grpc`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 4 and write its findings note. The spike answers one question by measuring:

> Can two hosts started with Alba in one spec run call each other by gRPC?

A trial before the freeze says yes for the simplest call (see Context). So the spike's weight is on what a slice needs: what a spec that spans two services can say, what a call in memory hides that a real connection shows, and whether it stays reliable run after run. This handoff gives what must be measured. How the specs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-5-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/04-two-hosts-by-grpc/`, outside the solution:

- Two service projects, the caller and the other service, each a web app with its own `Program.cs`, as CritterCabs' services will be. A third project holds the specs. A fourth may hold the gRPC contracts. The names are the spike's own, since the services' names are not ruled.
- One command runs the specs from start to finish: `dotnet test --project spikes/04-two-hosts-by-grpc/Specs`. It starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers. Every host has its own schemas in it.
- It references only packages pinned in `Directory.Packages.props`. No pin moves and none is added.
- The caller holds the cab, an `EventSourcedActor` on Marten, one node, its slots on PostgreSQL queues, as in spikes 1 to 3. It calls the other service in the shape spike 2 supports: the cab cascades a message to a durable local queue, an ordinary handler makes the call with a typed client and an idempotency key, and the outcome goes back to the cab as a message. The other service claims the key in its handler, in the transaction that appends an event of its own.
- The contracts are code-first, and Wolverine generates the shims.
- Each spec is written with WolverineFx.Bobcat's steps, through `WolverineSpec` and `[BobcatScenario]`, the way a slice's spec would be written. A spec that fails is a measurement, not a fault to fix. Where a step cannot say what a measure asks, the spec says it with code of its own and the findings name the gap.
- Each spec gets a pair of hosts of its own, as spike 3 found a cab's spec needs. The specs' base class keeps spike 3's `[After(Test)]` hook, without which a failed step passes.
- Each spec also prints one line: the measure's number, its shape, the repeat and what was measured, in the form spikes 1 to 3 used.
- Keep timeouts and waits short. Aim for the whole run to take under a minute once the container is up, and take longer only where a shorter run would not be reliable. Say so in the report.

**The shapes to compare:**

| Shape | How a call reaches the other service |
|---|---|
| A. In memory | Both services are started with `AlbaHost.For<T>`, and each typed client's channel uses the other host's test server as its `HttpHandler`. No port is opened |
| B. Over a connection | The same two services, started without Alba on Kestrel, each on a free port of `127.0.0.1` that the system picks, over HTTP/2 without TLS. This is the control: where A and B differ, A hides something |

Neither shape may change a service's own `Program.cs` or handlers. What a shape needs is set from the specs, and the findings list it.

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | One slice across two services. Given a cab on shift, when it is offered a ride, then the cab's event, the call, the other service's event, and the outcome back at the cab. Does the act wait for all of it? Which Then step sees each part, with `AlsoTrack(other)` and without it: `ThenEvents`, `ThenMessageSent`, `ThenHandled<T>()`, `ThenHandled<T>(by)`? How does the spec read the event the other service appended, and can a Given put events in the other service's store? | A, B |
| 2 | Each calls the other. (a) The other service calls the caller back while it handles the first call. (b) The other service starts a call of its own, and it reaches the cab through its mailbox. Repeat (a) with each of the two hosts started first | A, B |
| 3 | Failures the caller sees: the other service refuses with a domain exception, it does not find what was asked for, the call's deadline passes, and the caller cancels. For each: the exception's type, its gRPC status, and whether the other service's handler was told to stop | A, B |
| 4 | An outage. The other service is stopped before the call, and a new host for it is started 2 seconds later. What does the caller see while it is down? Does a retry policy that tries again only on `Unavailable` get the work done? Does the caller's client reach the new host? If not in A, what is the smallest change in the specs that makes it? | A, B |
| 5 | What crosses with a call: the correlation id, the trace id, and an idempotency key. Does a second call with the same key do the work once, and what does its caller see? | A, B |
| 6 | An act by HTTP. The spec posts to a minimal API endpoint on the caller with Alba's `Scenario`, inside `WhenTracked`, and the endpoint sends the message that measure 1 starts from. Does the act wait for the other service's work? | A |
| 7 | What a pair costs. The time to start a pair and to stop it, for the first spec and for later ones. Stop the caller first, then the other first: does either order hang, or fail a spec? | A, B |
| 8 | The whole run, repeated. The command run 20 times in a row with TUnit running the specs in parallel, as it does by default, then 3 times with them run one at a time. How many runs pass every spec that passed on the first run, which specs fail when it varies and why, and how long a run takes | All |

Run measures 1 to 7 three times each, within the run, and report every repeat, not an average. If repeats disagree, say so in the Finding.

**Then write `spikes/04-two-hosts-by-grpc/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers the question, says which shape the measurements support for a slice's specs, and lists what A hides that needs B or a test of another kind. "For the model" says what a spec that spans two services can state with Bobcat's steps, and what it needs of our own. Paste measure 1's rendered specification. If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, Wolverine's docs, Alba's or Bobcat's, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro, against JasperFx/wolverine, JasperFx/alba or JasperFx/bobcat. Open nothing.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 4's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `docs/handoffs/box-1-pass-5-report.md`, `spikes/04-two-hosts-by-grpc/FINDINGS.md` and other paths under `spikes/04-two-hosts-by-grpc/`, and nothing else.
2. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
3. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project.
4. `dotnet test --project spikes/04-two-hosts-by-grpc/Specs` runs every spec, and prints a line for every measure, shape and repeat. Its exit code is shown, and is not required to be 0, since a failing spec is a measurement. The report may cut stack traces, SQL and Bobcat's own reports from this output. It keeps every measure's line, every failed spec's name and TUnit's summary. The same lines, and the list of specs passed, failed and skipped, are in `FINDINGS.md`.
5. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the spike started, run 15 seconds after the last run ends, and no process the spike started is still running.
6. `FINDINGS.md` has all seven headings of the form, and its Finding answers the question from the measurements.
7. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
8. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who will write every spec that spans two services on what you find. Report what happened, not what should have. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. The easy answer is already known to be yes, so do not stop there: look for where a spec in memory would pass and the running services would fail. Do not bend a spec until it passes, and do not hide a failure behind a wait that the slices could not use. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: good state 2 on `docs/state.md`, the five spikes. This is the fourth.
- Decided before this pass: v1 uses gRPC between services and PostgreSQL queues only, and specs written before the code are the measure of a slice, in `docs/rulings/pre-footing.md`. The entries under spike 4 in `docs/rulings/box-1.md` are ruled by this freeze.
- From spikes 1 to 3:
  - A gRPC call whose message an actor handles runs beside the mailbox. The shape that respects it sends the message and acknowledges at once. Measure 2 (b) needs that shape.
  - A cab never calls another service in its own handler. It cascades to a durable local queue, whose handler makes the call.
  - On WolverineFx 7.3.0, a repeat of a key claimed in the other service's handler reaches the caller as `AlreadyExists`.
  - A cab's spec needs a host of its own, because a slot keeps an earlier spec's reminders. The hosts can share one PostgreSQL container. Spike 3 raised its `max_connections` to 500; this spike starts two hosts for each spec.
  - Bobcat.TUnit 1.5.2 passes a test whose steps found a wrong. Spike 3's `CabSpec.cs` has the hook that fails it.
  - Setting up the tables writes their SQL to the console. TUnit keeps `Console` for a test's own output, so spike 3's lines go to the standard output stream directly.
- Not in this pass: time passing across two services, a ride as a saga, proto-first contracts, Wolverine's gRPC message transport (spike 2 measured it), killing a process (spike 2), two nodes and CritterWatch (spike 5), and which services v1 has (the charter).
- What was read, and not measured, on 2026-12-22, in the sources of Wolverine at its tag `V7.3.0` and of Alba 9.0.1:
  - An `AlbaHost` always runs on ASP.NET Core's test server, and opens no port. Its `Server.CreateHandler()` gives an `HttpMessageHandler` that calls the app in memory.
  - `AlbaHost.For<T>` sets `JasperFxEnvironment.AutoStartHost`, which a service whose `Program.cs` runs JasperFx's commands needs in a test. In B the spike sets it itself, as the trial below did.
  - A code-first typed client does not use `IHttpClientFactory`. Its channel is made on first use, by `WolverineGrpcCodeFirstChannelFactory`, from what `ConfigureChannel` was given, and is kept for the life of the host. So a handler looked up inside that callback may belong to a host that starts later, and the client then keeps that one handler.
  - Wolverine's gRPC guide, `docs/guide/grpc/handlers.md`, warns that on the test server the client's trace id does not reach the server.
  - `AlsoTrack(host)` adds a second host to every act, and `by` in a Then step is that host's `ServiceName`.
  - `ThenHandled<T>()` counts a message that was invoked. `ThenHandled<T>(by)` counts only `MessageSucceeded` records, which an invoked message does not have, and a gRPC shim invokes.
- Checked before the freeze, in a cloud container on 2026-12-22, with SDK 11.0.101 and the repo's pins: a throwaway trial outside the repo, two services with a `Program.cs` each and one TUnit project, with no PostgreSQL, no actor and no key. It ran five times, in about 6 seconds each, and grew from 6 specs to 11. These results are a trial's, and the pass measures them again:
  - In A, both services started in one process, one called the other, and the other called back inside the first call. The caller started first, with its handler looked up on first use.
  - `AlbaHost.For<T>` takes any public type of the service's assembly as `T`, so two services with a `Program` each do not collide.
  - In B, Microsoft's `WebApplicationFactory<T>` with `UseKestrel(0)`, which Alba brings with it, did the same over real ports.
  - A handler's `InvalidOperationException` reached the caller as `InvalidOperationException`, status `FailedPrecondition`, in both.
  - **With the other service stopped, A gave `Internal`, with an `ObjectDisposedException` in its detail, and B gave `Unavailable`.** In A, starting a new host in its place changed nothing: the client kept the old handler.
  - The correlation id reached the other service in both. The trace id reached it in B, and not in A.
  - On the same call, `ThenHandled<DoWork>()` passed and `ThenHandled<DoWork>("other")` failed. That looks like a bug in WolverineFx.Bobcat. The source is the same in 7.4.0, and a search of Wolverine's issues found none for it. If measure 1 shows it again, draft it.
- Newer versions on NuGet on 2026-12-22, and not used: WolverineFx 7.4.0, Marten 10.6.0 and TUnit 1.95.10. As far as was read, nothing this spike measures changed in the source of WolverineFx.Bobcat or WolverineFx.Grpc between 7.3.0 and 7.4.0.
- Skills run while drafting: none. This handoff was drafted in a cloud thread, where the JasperFx AI skills are not, and it holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary, the state page or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: list the JasperFx AI skills on Erik's PC, and use those whose names or descriptions cover Alba, gRPC, or specs and tests over more than one host. Use them only to review the spike's specs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- The spike stops only processes and containers it started itself, by their ids. Erik's PC holds older containers of the same image, which stay as they are.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.
