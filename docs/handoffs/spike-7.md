# Spike 7 — a gRPC stream from an actor

*Drafted 2026-12-27 in a cloud thread, after v1 was finished and Erik picked this spike on a card, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. It belongs to no box, so its name has none. Branch: `spike-7/grpc-stream`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 7 and write its findings note. The spike answers one question by measuring:

> Fleet pushes each new offer to a driver's terminal over an open gRPC stream. Does every offer arrive once and in order, also when the copy of Fleet that holds the cab is killed, and how late does it come?

A trial before the freeze says yes, within milliseconds, for a stream that reads the cab's events from where the terminal left off, and no for one that is only told by the cab (see Context). So the spike's weight is on where a stream goes wrong without saying so: a stream that ends well and empty, a terminal that waits on a dead connection, a copy that takes half a minute to stop. This handoff gives what must be measured. How the programs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/spike-7-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/07-a-stream-from-an-actor/`, outside the solution:

- A small Fleet, a program with the cab as an `EventSourcedActor` on Marten, with four slots on PostgreSQL queues. Two processes of it, on one database and with one service name, are the two copies. It has the settings of `src/CritterCabs.Fleet/Program.cs`: `HealthCheckPollingTime` 1 second, `StaleNodeTimeout` 5 seconds, `EnableQueueNotifications`, durable local queues, and the rule for `NpgsqlException`. It uses nothing from `src/`.
- Its contract is one `.proto` file, with server streams. The service class is a proto stub, so that Wolverine generates the shim.
- The cab's event for an offer says its number, which copy recorded it, when it was sent and when it was recorded, so that the cab's own event stream is what a terminal's offers are compared with.
- The program that measures, which plays the terminals too. It starts the copies as processes, stops or kills them, and prints one line for each measure, shape, case and repeat, in the form the earlier spikes used. A terminal knows the addresses of both copies. When its stream ends or breaks, it opens a new one at the other copy after 0.1 seconds.
- A relay, a small part of the measuring program that stands between a terminal and Fleet and passes bytes on. It can go silent without closing anything, as a car in a tunnel does. That works the same on Windows and Linux.
- One command runs it from start to finish: `dotnet run --project spikes/07-a-stream-from-an-actor/Run`. `-- only 3 5` runs only those measures. It builds what it starts, and it starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers. Runs that go side by side each have a database of their own.
- It references only packages pinned in `Directory.Packages.props`. No pin is added or moved. Grpc.Net.Client comes with WolverineFx.Grpc.
- Aim for the whole run to take under 15 minutes.

**The shapes to compare**, for how a stream learns of a new offer. In each, an ordinary Wolverine handler takes the terminal's request and returns an `IAsyncEnumerable`:

| Shape | How the stream learns of an offer |
|---|---|
| Told | The cab cascades a message to a local queue, and its handler passes the offer to the streams that are open in the same process |
| Look | The stream reads the cab's events after the terminal's cursor, once a second. The cursor is the version of the last event the terminal has had, and the terminal sends it with each new stream |
| Bell | As Look, but it reads when PostgreSQL says that the cab has saved something, and every 5 seconds in any case. The cab queues a `NOTIFY` with its own id on its Marten session, so that it goes out with the event or not at all. Each copy holds one connection that listens, and looks for every open stream once when that connection is made again |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | What Wolverine does with a server stream. The class it generates, from `wolverine-diagnostics codegen-preview --grpc <service>`. Then what a terminal gets when the cab itself is asked: a request that ends in the cab's own message, whose handler on the cab returns an `IAsyncEnumerable`. Does it go through the mailbox, what is saved, and what does the terminal see? | With and without a retry rule that matches the error; the cab in the same copy, and in the other |
| 2 | The question itself, with offers five a second to two cabs, from 5 seconds before until 10 after both cabs have gone on. For each terminal: how many offers its cab recorded, and of those how many it got, lost and got twice. Were they in the cab's order? How late was each, from its recording to its arrival, as the median and at most, and how long was the longest silence? Say beside it how long the cab itself was silent, and whether it recorded an offer after a later one | Told, Look, Bell; nothing stopped, a kill, a clean stop; the cab in the copy that stops, and in the other; the terminal at the copy that stops, and at the other; the copy that stops is the leader, and is not |
| 3 | How long a clean stop takes while a stream is open, and what the copy does meanwhile. Does it still handle its cabs, and when do its slots move? Once with a stream that takes no notice of the stop, and once with one that ends by itself on `IHostApplicationLifetime.ApplicationStopping` | Bell; no stream, 1 and 24 |
| 4 | A terminal that loses its signal: the relay goes silent for 10 seconds, for 40, and for good. When does the terminal notice, when has it caught up, at which copy, and is anything lost or doubled? How long does the copy keep the stream of a terminal that is gone? | Bell; keep-alive pings every 5 seconds from the terminal, from Fleet, from both, from neither |
| 5 | A stream that fails before its first offer, because the database is away. What does the terminal see: an error, or a stream that ended well with nothing in it? Does the retry rule run the handler again? | A handler that loads the cab before it returns its stream, and one that loads it inside; with and without Fleet's rule for `NpgsqlException`; also over `IMessageBus.StreamAsync` alone |
| 6 | The database goes away under open streams. Every connection is cut at once, and then PostgreSQL is stopped for 10 seconds. Do the streams break, and is anything lost or late? | Look, Bell |
| 7 | What a terminal gets after it was away for longer than an offer holds, 30 seconds, and what a new one gets that has no cursor yet. Then the same with a fourth shape, which sends the screen as it stands, and not each offer: on opening, and again whenever it changes. What does each make the driver see that is no longer true? | Bell, and the fourth shape |
| 8 | What it costs. With nothing new to send: how many reads a second, how many connections to PostgreSQL, and how much memory for each open stream. With one offer to each cab at the same instant: how late the first and the last arrive. Then with each cab sending its position once a second as well, which wakes the bell but is no offer | Look, Bell; 24 and 200 terminals. For the bell, also Marten's own signal, `UseListenNotifyForEventAppends`, which names no cab |
| 9 | What the logs and traces show. When does an open stream's trace come out, while it is open or only at its end? What does Fleet log for a terminal that closes its stream, which is an ordinary thing? | Bell |

Run measures 2 to 6 three times each, and report every repeat, not an average. If repeats disagree, say so in the Finding. Measures 1, 7, 8 and 9 need one run. Measure 1's first part is a command and not a run: the findings give the command and what it printed.

**Then write `spikes/07-a-stream-from-an-actor/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers all of the question: once, in order, after a kill, how late. "For the model" says:

- which shape the measurements support, what it must have so that nothing is lost, and what it costs beside a terminal that asks for its screen once a second, as today;
- whether the stream should carry each offer or the screen as it stands;
- what a terminal, a copy of Fleet and the AppHost's settings each need for it, such as pings, a stream that ends when its copy stops, and a limit on the time a stop may take;
- what a stream still cannot tell a driver.

If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, spike 1's or spike 5's findings, or Wolverine's docs, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro that needs no database where that is possible, kept in the spike's `repro/` folder. Before calling anything a bug, look whether it is mended on Wolverine's `main`, and search its issues and pull requests, closed ones too. Open nothing.

**Then bring two records up to date,** and nothing else in them:

- `README.md`: one row for spike 7 in the table under "Spikes first", in the form of the others, and one sentence at the end of the paragraph under "Run a spike" that says how to run it and how long it takes.
- `docs/open-items.md`: in the item "It has to ask for its screen again and again", replace the last sentence, "Nothing was tried with more cabs, and no way to push it was built.", with what the spike found, in at most three sentences, with a link to its findings.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 4's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `README.md`, `docs/handoffs/spike-7-report.md`, `docs/open-items.md`, `spikes/07-a-stream-from-an-actor/FINDINGS.md` and other paths under `spikes/07-a-stream-from-an-actor/`, and nothing else.
2. `git diff --numstat BASE...HEAD -- README.md docs/open-items.md` prints 2 lines added and 1 removed for `README.md`, and 1 and 1 for `docs/open-items.md`.
3. `git diff BASE...HEAD -- Directory.Packages.props CritterCabs.slnx src tests` prints nothing, and `dotnet build CritterCabs.slnx` exits 0.
4. `dotnet run --project spikes/07-a-stream-from-an-actor/Run` exits 0 and prints a line for every measure, shape, case and repeat that is a run. The report may cut SQL and log lines from this output. It keeps every measure's line. The same lines are in `FINDINGS.md`.
5. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the pass started, run 15 seconds after the last run ends, and no process the pass started is still running.
6. `FINDINGS.md` has all seven headings of the form, and its Finding answers the whole question from the measurements.
7. The CI workflow ran on the pull request, and its check passed. It does not run the spikes. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary. If the measures' lines make it longer than GitHub allows, it leaves them out and says where they are.

## Role

You are measuring, for an owner who works on Wolverine and wants to know how its streams and its actors get on, and who will show it to others. Report what happened, not what should have. The easy answer, that every offer arrives, is already likely for two of the shapes, so do not stop there: look for the stream that is empty and says nothing, the terminal that waits for ever and the copy that will not stop. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Do not mend a shape to make its result look better, and do not leave out Told because it fails: how it fails is a result. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: Erik's words on 2026-12-27, "keep focusing on identifying and surfacing things related to gRPC and Actors as our main focus", and the pick of this spike on a card the same day. It runs while the first posts are written. Its result is findings. Whether v1's Fleet ever gets a stream is a later ruling.
- Decided before this pass: the gRPC contracts are `.proto` files, and v1 carries messages on PostgreSQL queues only, with no broker, both in `docs/rulings/`. The entries on spike 7 in `docs/rulings/box-4.md` are ruled by this freeze.
- What stands in `src/` today: a terminal asks Fleet for its screen over HTTP, `GET /cabs/{cabId}/screen`. Asked once a second by 24 cabs, the screen showed an offer 0.6 seconds after the cab had it, as the median, and 1 at most. An offer holds for 30 seconds.
- From spikes 1 and 5, and box 4's pass 3:
  - A generated shim whose request is the actor's own message runs beside the mailbox and not through it.
  - A killed copy's cabs go on at the other after about 5 seconds on Fleet's settings. Messages can then be handled in another order than they were sent. So "in order" here means the order in which the cab recorded its offers.
- Not in this pass: any change to Fleet, Dispatch, the AppHost or a contract in `src/`; a two-way stream, on which the driver would also answer; a stream from the terminal to Fleet, for its positions; Server-Sent Events, which Wolverine offers over HTTP and which would be the nearest rival; TLS; a load balancer or Aspire's proxy between terminal and Fleet; a copy that hangs; both copies stopping at once; sign-in; Bobcat specs.
- What was read, and not measured, on 2026-12-27, in Wolverine's source at its tag `V7.4.3` and in its docs:
  - All four kinds of gRPC call are generated for `.proto` contracts. A server stream is one line over `IMessageBus.StreamAsync<T>`. `docs/guide/grpc/streaming.md` has it, and says nothing of actors, of reconnecting or of a host that stops.
  - "gRPC and actors", in `docs/guide/grpc/handlers.md`, says that a caller who needs the outcome should "have the actor publish it". It doesn't say how that gets from the node that holds the actor to the node that holds the caller's stream. `StreamAsync` works only for a handler in the same process.
  - A two-way stream reads the next request only once the answer to the last one has ended. So a stream that stays open would never read the driver's yes.
  - `StreamAsync` calls the handler once and doesn't look at what the retry rules decided. `Executor.cs` and `TracingExecutor.cs`, under `src/Wolverine/Runtime/Handlers`, are the files to read.
  - Marten can send a `NOTIFY` for every save of events, `UseListenNotifyForEventAppends`, to wake its projections. It says neither which event stream nor which event.
- Checked before the freeze, in a cloud container with four cores on 2026-12-27, with SDK 11.0.101, `postgres:19.0` and the versions pinned at this handoff's base: a throwaway trial outside the repo, two copies, offers five a second. These results are a trial's, and the pass measures them again:
  - **Look and Bell lost nothing, doubled nothing and kept the cab's order,** in 3 kills, 4 clean stops, 2 cuts of every database connection and 1 run with nothing stopped. Each run had two cabs, with a terminal for each at either copy, and each cab recorded 97 to 99 offers, or 211 and 212 in the two clean stops that took 30 seconds.
  - **Bell was 4 to 6 ms late, as the median, and Look 0.3 to 0.6 seconds.** At most, Bell took 0.16 seconds for a terminal whose copy was killed, and 0.25 after a cut of the connections. That does not count the 5 to 6 seconds in which the killed copy's cab recorded nothing.
  - **Told lost every offer when cab and terminal were at different copies,** 97 of 97, with no error anywhere. After a kill such a terminal got the offers too, since there was only one copy left, and never the 25 from before it.
  - **A copy with an open stream took 30 seconds to stop,** which is .NET's own limit, and broke the stream off at the end. It went on handling its cabs all that time. With streams that end on `ApplicationStopping` it was gone after 0.2 seconds, and its cab went on at the other copy after 1.
  - **A terminal without pings never noticed that its connection was dead,** in 45 seconds, and got none of the 90 offers of that time. With a ping every 5 seconds it was at the other copy after 11, and had them all. Fleet kept the streams of terminals that were gone, until it sent pings of its own: then for 10 to 15 seconds.
  - **The cab asked for a stream gave the terminal an empty one, that ended with no error.** Two things come together there. An event-sourced actor takes the `IAsyncEnumerable` that its handler returns for an event, and Marten can't save it. And a retry rule matched that error.
  - **With a retry rule that matches, a handler that fails before it returns its stream gives one that ends well and empty.** The handler isn't run again, and the caller gets no error. Without the rule the caller gets the error. By the code, a handler that is all one iterator fails inside its stream, and then the caller gets the error too. Seen over `StreamAsync` alone, in a small program with no database. It does the same on Wolverine's `main` of that day, at 91f0d57. A search of Wolverine's issues and pull requests found nothing on it. Fleet has such a rule, for `NpgsqlException`, so measure 5 matters to it. If it shows again, draft it.
  - **200 terminals with nothing new to send** cost 200 reads a second with Look, and 40 with Bell. With one offer to each cab at once, Bell's last came after 10 ms and Look's after 1 second.
  - **A trap in the bell:** `QueueSqlCommand("select pg_notify(…)")` beside the cab's event fails every save, since Marten reads the row it returns as the answer to its own next command. `notify offers, '<cab id>'` returns no row and works. Marten mended the same mistake in its own signal ([JasperFx/marten#5214](https://github.com/JasperFx/marten/pull/5214)), and its docs on `QueueSqlCommand` don't mention it.
  - Each terminal that closed its stream left a warning with a stack trace in Fleet's log, "Mapped OperationCanceledException … to gRPC status Cancelled".
  - A handler that is given an `IQuerySession` could still use it inside its stream.
- Windows has no `SIGTERM` for a clean stop from outside. Spike 5's nodes read their commands, `stop` among them, from standard input, and the trial's copies did too.
- Setting up the tables writes their SQL to the console, which would bury the lines. Spike 5's `Cab/Program.cs` has a way round it.
- PostgreSQL allows 100 connections unless told otherwise. The trial's two copies held 123 with 200 terminals, so it set `max_connections` to 1000.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud, and this handoff holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-27 20:06 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, and no change to the canvas, the board files, the research note, the glossary, the state page, the cut list or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC, its actors or more than one node, only to review the spike's programs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the findings, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- The pass stops only processes and containers it started itself, by their ids. Erik's PC holds older containers of the same image, which stay as they are.
- Everything listens on `127.0.0.1` only. No log that is committed holds a connection string, a machine name or a path of Erik's PC.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. If Look or Bell loses or doubles an offer, that is a result and not a stop: repeat it, and find out why. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Report skeleton

The pass writes `docs/handoffs/spike-7-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Spike 7 — report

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
