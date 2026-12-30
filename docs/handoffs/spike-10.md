# Spike 10 — a cab whose code never returns

*Drafted 2026-12-30 in a cloud thread, after box 7 closed and Erik picked this spike on a card, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. It belongs to no box, so its name has none. Branch: `spike-10/a-stuck-cab`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 10 and write its findings note. The spike answers one question by measuring:

> One cab's code never returns, while its copy of Fleet goes on and says that it is alive. How many such cabs hold up the others, who notices, and what gets a stuck cab going again?

Wolverine's docs claim two things about it. "A slow actor never holds up any other actor." And a handler's `CancellationToken` is cancelled after 60 seconds. A trial before the freeze says that the first holds up to 49 stuck cabs in one slot and not at 50, and that the second helps less than it sounds (see Context). So the spike's weight is on what surprised us there: cabs that silence their copy and then the other one, a clean stop that is slower than a kill, and one stuck cab that can slow the whole company. This handoff gives what must be measured. How the programs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/spike-10-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/10-a-stuck-cab/`, outside the solution:

- A small Fleet, a program with the cab as an `EventSourcedActor` on Marten, with four slots on PostgreSQL queues. Two processes of it, on one database and with one service name, are the two copies. It has the settings of `src/CritterCabs.Fleet/Program.cs`: `HealthCheckPollingTime` 1 second, `StaleNodeTimeout` 5 seconds, `InboxStaleTime` 1 minute, `EnableQueueNotifications`, durable local queues, the policy `TryAgainAfterAClash`, and the rule for `NpgsqlException` and `OperationCanceledException`. It has a watch of its own that does what Fleet's `LeaderWatch.cs` does, since without one the cabs of a silent leader move later than Fleet's do. It uses nothing from `src/`.
- The cab has two messages. One is answered at once with an event that says which copy recorded it. The other gets the cab stuck, in one of the ways below. A copy can be told to let go of what its stuck cabs wait for, so that they return late.
- The program that measures. It starts the copies as processes, stops or kills them, and prints one line for each measure, way, case and repeat, in the form the earlier spikes used. It sends from the copy that has no stuck cab unless a measure says otherwise, since a copy in trouble can't send either.
- One command runs it from start to finish: `dotnet run --project spikes/10-a-stuck-cab/Run`. `-- only 1 3` runs only those measures. It builds what it starts, and it starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers. Runs that go side by side each have a database of their own. Measure 3 runs with nothing beside it but its own cases with 4 processors.
- It references only packages pinned in `Directory.Packages.props`. No pin is added or moved.
- Aim for the whole run to take under 45 minutes, of which measure 7 may take 20, with whole companies side by side as in spike 8. If it takes longer, say so. That is not a stop.

**The ways to get stuck:**

| Way | What the cab's handler does |
|---|---|
| Heeds | It waits for ever, and gives up when its `CancellationToken` says so |
| Deaf | It waits for something that never comes, and takes no notice of the token |
| Blocks | As Deaf, but it holds its thread, as code behind a `lock` does |
| Spins | It counts for ever, and so holds a thread and a processor |
| Holds | As Deaf, with a transaction open in PostgreSQL |
| Queues | It waits in PostgreSQL for a lock that another connection has, and hands the token on |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | The docs' first claim. So many cabs of one slot get stuck at once. How long does another cab of the same slot take to handle a message, one of the same copy's other slot, and one at the other copy? Ask after 3, 30 and 100 seconds, so that the 60 are over | Deaf with 1, 10, 49, 50 and 51 cabs, and Heeds with 50. Then Deaf at the limit and one below it, with `MaxConcurrentActorsPerSlot` at 10 and at 100 |
| 2 | The docs' second claim. When is the token cancelled, and what happens then to the handler, to its message, and to the cab's next three messages? In which order are they handled? What does the log say, and at which level? | One cab, all six ways. Each with Fleet's rule for `OperationCanceledException` and without it, and Heeds and Deaf also with `[MessageTimeout(5)]`. Follow it until the cab has handled its next messages, or for 8 minutes |
| 3 | The whole copy. How many stuck cabs does it take until the copy misses its signs of life, and the other takes its cabs? What does the other do with the messages that got them stuck, and how long does it stay up itself? Count the messages that ran at both copies. Its line says whether the copy was the leader | With `DOTNET_PROCESSOR_COUNT` at 4 for both copies: Blocks with 4, 8, 20, 40 and 80 cabs, and Spins with 2, 4 and 8, spread over the copy's two slots. With the PC's own number: Blocks with 100, which is all that two slots let through. Then Holds with 25 cabs in each of the four slots of a copy that runs alone, which is as many as Npgsql's pool has connections |
| 4 | A long mailbox. One Deaf cab gets more and more messages. From how many on do the other cabs of its slot wait, how soon, and until when, once the cab goes on? | 900, 1,000 and 1,100 messages; sent from the other copy, and from its own |
| 5 | Who notices. After 10 seconds, after 90 and after 5 minutes: what do these show that differs from a copy where all is well, and does any of it name the cab? Fleet's `/health`; the table of nodes; the log at Information; `IActorRegistry`, with the cab's `LastActivity` and the order `LastActivityAscending`, which the docs name as "the list to look at for stuck actors"; every instrument of the docs' "Metrics and Tracing"; the traces; the inbox table | One Deaf cab with no message waiting; one with three waiting; 50 Deaf cabs in one slot; one Deaf cab with 1,100 messages waiting |
| 6 | What gets it going again. For each way out: what does it answer, and after how long? When does the cab handle its next message, at which copy, and in which order? How long are the other cabs of the slot silent, and the copy's other slot? Then let the stuck handler go on, 20 seconds later: what does it save, and does its message run twice? | `PauseAsync` with `ResumeAsync`, `StopAsync`, `PassivateAsync`, `CancelStepAsync`; moving the slot with `AgentRestrictions.PinAgent`; a clean stop; a kill. Each with a cause that sits in one copy only, and with one that comes along with the message. Then the docs' own answer for long work, a handler that takes an `ActorStep`, once heeding its token and once not, with `ExpectProgressWithin`: does `CancelStepAsync` end it, and who says that it is late? |
| 7 | The whole company, with the simulator's 20 cabs. After 60 seconds one cab gets stuck on the next offer it is sent, and stays so for 2 minutes. How many offers does Dispatch make to it, and how many rides have one? How long does each ride wait until a cab has it, as the median and at most, and for how many rides is the first offer to the stuck cab? What do Aspire's dashboard and the CritterWatch console show, and what does the driver see? Then kill the copy that has the cab: does it go on, and what do its old offers do? | 10 customers, so that cabs wait in line, and 25, so that customers do. Nothing stuck, one cab stuck, and three |

Run measures 1, 3 and 6 three times each, and measure 7 twice, and report every repeat, not an average. If repeats disagree, say so in the Finding. Measures 2, 4 and 5 need one run. A wait of 60 seconds that is not itself what is measured may be made shorter with `DefaultExecutionTimeout`, and its line says so. Measures 1, 2 and 5 keep the 60.

**For measure 7 the pass makes a throwaway copy of `src/` outside the repo,** at `BASE`, and changes it there: how `Cab.cs` handles `ReceiveOffer`, so that a named cab gets stuck, and whatever starts the simulator without the button. It keeps each change as a patch in the spike's `company/` folder, and deletes the copy at the end. Nothing under `src/` changes in the repo.

**Then write `spikes/10-a-stuck-cab/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers all of the question: how many, who notices, and what helps. "For the model" says:

- which of Fleet's own handlers on the cab could get stuck at all, from reading them, and what they wait for;
- what Fleet's rule for `OperationCanceledException` does to a cab that heeds its token, and to the others of its slot;
- what an operator should do about a stuck cab today, step by step, and what that costs the other cabs;
- what could notice one, such as a check of how long a cab's oldest message has waited, and roughly how much code that is. It is not built;
- whether Dispatch should go on offering rides to a cab that never recorded the last one.

If a measurement contradicts Wolverine's docs, spike 5's findings or an item in `docs/open-items.md`, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro that needs no database where that is possible, kept in the spike's `repro/` folder. Before calling anything a bug, look whether it is mended or documented on Wolverine's `main`, which has changed much here (see Context), and search its issues and pull requests, closed ones too. Run measure 1's 50 cabs on `main` as well, and as many Deaf cabs in one copy, spread over all of its slots, as the new limit for a whole node allows. That is done with packages packed from source outside the repo, and nothing of it is committed but the lines. If `main` can't be packed on Erik's PC, say so. That is not a stop. Tell Erik in the thread, when it comes up, of each bug, gap or question on a JasperFx product. Open nothing.

**Then bring two records up to date,** and nothing else in them:

- `README.md`: one row for spike 10 in the table under "Spikes first", after spike 8's and in the form of the others. "Where it stands" says that all nine spikes are measured, and now says ten. The paragraph above the table says that three came later, and now says four. The last paragraph of that section names the version of spikes 7 and 8, and now of spike 10 too. The paragraph under "Run a spike" gets one sentence at its end that says how to run spike 10 and how long it takes.
- `docs/open-items.md`: in the item "A copy of Fleet whose process goes on while its cabs are stuck is noticed by nobody", replace everything after the bold words with what the spike found, in at most four sentences, with a link to its findings. If the spike shows that the bold words are wrong, they change too.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 4's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `README.md`, `docs/handoffs/spike-10-report.md`, `docs/open-items.md`, `spikes/10-a-stuck-cab/FINDINGS.md` and other paths under `spikes/10-a-stuck-cab/`, and nothing else.
2. `git diff --numstat BASE...HEAD -- README.md docs/open-items.md` prints 5 lines added and 4 removed for `README.md`, and 1 and 1 for `docs/open-items.md`.
3. `git diff BASE...HEAD -- Directory.Packages.props CritterCabs.slnx src tests` prints nothing, and `dotnet build CritterCabs.slnx` exits 0.
4. `dotnet run --project spikes/10-a-stuck-cab/Run` exits 0 and prints a line for every measure, way, case and repeat. The report may cut SQL and log lines from this output. It keeps every measure's line. The same lines are in `FINDINGS.md`.
5. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the pass started, run 15 seconds after the last run ends, and no process the pass started is still running.
6. `FINDINGS.md` has all seven headings of the form, and its Finding answers the whole question from the measurements.
7. The CI workflow ran on the pull request, and its check passed. It does not run the spikes. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary. If the measures' lines make it longer than GitHub allows, it leaves them out and says where they are.

## Role

You are measuring, for an owner who works on Wolverine and wants to know how its actors get on when one of them never comes back, and who will show it to others. Report what happened, not what should have. The easy answer, that one stuck cab leaves the others alone, is already likely, so do not stop there: look for the number at which it is no longer true, and for the way out that does more harm than the stuck cab. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Do not mend a way to make its result look better. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: Erik's pick on a card on 2026-12-30, at the close of box 7, and Erik's words before, "keep focusing on identifying and surfacing things related to gRPC and Actors as our main focus". It runs beside the posts. Its result is findings, and it mends nothing in the services. No cab of the company has ever got stuck by itself.
- Decided before this pass: a cab on shift is an event-sourced actor, and Fleet runs in two copies, both in `docs/rulings/`. The entries on spike 10 in `docs/rulings/box-7.md` are ruled by this freeze.
- What stands in `src/` today:
  - A copy of Fleet says every second that it is alive. Wolverine and `LeaderWatch` take the cabs of one that is silent for 5 seconds. Both look at the copy, and neither at a cab.
  - Fleet answers `OfferRide` once the offer is saved for the cab, and not once the cab has handled it. So Dispatch hears yes for an offer that a stuck cab never sees, and waits 36 seconds for the lapse.
  - The list of free cabs is made from the cab's own events. A stuck cab has none, so it stays free and keeps its place in the line.
  - Fleet's rule for `OperationCanceledException` runs a message five times more, with 8 seconds of waits in all, and then puts it back for later.
- What was read, and not measured, on 2026-12-30, in Wolverine's source at its tag `V7.4.3` and in its docs, `docs/guide/durability/actors.md` and `docs/guide/handlers/timeout.md`:
  - `ActorMailboxBlock.cs` has a gate for each slot, with `MaxConcurrentActorsPerSlot` places, 50 by default. A cab takes a place before it handles a message and gives it back afterwards. A handler that never returns never gives it back. A retry without a later time runs in the same place.
  - The docs say that the limit is on "how many different actors one slot runs at the same time". They don't say what follows for the claim that a slow actor never holds up another.
  - A slot's messages in memory count toward its `BufferingLimits`, 1,000 by default. The docs say so of a paused actor only.
  - `DefaultExecutionTimeout` doesn't apply to a handler that takes an `ActorStep`.
- **Wolverine's `main` has changed much of this for 7.5,** which is not out. Read at `dd186b6` on 2026-12-30, and not run. An actor's mailbox can have a limit, and a warning in the log when it gets long. The docs there say that a flooded actor holds up its slot. A new limit counts the messages that a whole node runs at once, over all slots, and is 80 with a pool of 100 connections. By the code a handler that never returns keeps its place there too, so 80 stuck cabs would stop a whole copy, whichever slots they are in. The claim "A slow actor never holds up any other actor" still stands there. A search of the issues found none on an actor that never returns. The nearest are [#6942](https://github.com/JasperFx/wolverine/issues/6942) on long mailboxes and [#7061](https://github.com/JasperFx/wolverine/issues/7061) on the connections.
- The newest WolverineFx on NuGet was 7.4.4 on 2026-12-30. The pins stay at 7.4.3.
- Not in this pass: any change to Fleet, Dispatch, the AppHost or a contract in `src/`; a watch that finds stuck cabs; a saga or an ordinary handler that gets stuck; Dispatch's side, beyond what measure 7 shows; a copy that stands still as a whole, which box 7 mended; a cab that throws instead of waiting; the lock that 7.5 gives each slot; Bobcat specs.
- Checked before the freeze, in a cloud container with four cores on 2026-12-30, with SDK 11.0.101, `postgres:19.0` and the versions pinned at this handoff's base: a throwaway trial outside the repo, two copies with two slots each. These results are a trial's, each from one run unless it says otherwise, and the pass measures them again:
  - **49 stuck cabs in one slot hold up nobody, and 50 hold up all of that slot.** With 1 and with 49, the slot's other cabs handled a message in 6 to 21 ms, as the median. With 50, none of 32 messages was handled in the 80 seconds of the run, and the token's 60 seconds changed nothing. The copy's other slot and the other copy went on. That was the same for Deaf, Heeds and Holds.
  - **Nobody said so.** `/health` answered Healthy, each copy gave its sign of life, and Deaf left no line at Information or above, not even when its token was cancelled. The one thing that moved was the instrument `wolverine.actors.mailbox.depth`, by the messages that waited. A stuck cab with nothing waiting counted as 0.
  - **Heeding the token frees nobody under Fleet's rule.** The cab is run again in the same place. With the 60 seconds made 5, the cab's next message was handled after 38.3 seconds, before the one that got it stuck. By the same sum it would be about 6 minutes with 60.
  - **Cabs that block their thread silenced both copies, one after the other.** With 40 in each of a copy's two slots, 80 in all, the copy gave its last sign of life after about two seconds. After 16 the other had its cabs, and with them the messages that got them stuck. Five seconds later that copy fell silent too. That copy was the leader, and the trial had no `LeaderWatch`. In three runs of the look-over, 80 such cabs at the leader moved after 23 seconds without one and after about 11 with one, and at the other copy after about 8. **A copy doesn't stay silent for good.** .NET adds about one thread a second. Most copies were back after 10 to 31 seconds of silence, one of them with two of its slots, and one wasn't back when its run ended. 20 such cabs in one slot did nothing to the others, but that was right after the start (see the first trap). Four that spin, in each of two slots, kept a copy on four cores silent for the last 14 of 19 seconds, and the other copy hadn't taken its cabs by then. In a run of 32 seconds it was silent for up to 9, came back, and kept its cabs.
  - **One stuck cab with 1,100 messages waiting stopped its slot.** With 1,000 the others still went on. Then the listener stopped, with one line at Information. Messages sent from either copy waited until the cab was let go.
  - **None of the calls on the registry helped.** `PauseAsync`, `ResumeAsync`, `StopAsync` and `PassivateAsync` answered Accepted, and the cab stayed stuck. The cab that `StopAsync` was sent to ended for good once it was let go, after its waiting messages. `CancelStepAsync` answered Refused.
  - **Moving the slot worked, and was mild.** The slot's other cabs were silent for 9 seconds, against 5 when nothing was stuck. The cab's next messages were handled at the new copy after 31 to 34 seconds, in three runs, since the old copy waits 30 seconds for the stuck handler first. The message that got it stuck stayed with the old copy until the handler was let go. Its save was refused, and it ran again, and was recorded after the three that came later.
  - **A clean stop took 60 seconds with one stuck cab, and half a second without.** In three of five runs both of the copy's slots were silent that long, and in the other two the measure was not clear. With a Deaf cab the 60 seconds are not the token's. They are Wolverine's `DrainTimeout`, 30 seconds, waited out twice for the same slot, with a line at Warning each time that names the slot and no cab. With `DrainTimeout` at 5 the stop took 10 seconds, and with `DefaultExecutionTimeout` at 5 still 60. The slot without a stuck cab was given up at once, and the other copy got it only when the process had ended. **After a kill they were silent for 5.1 seconds.** When the cause came along with the message, the cab got stuck again at the other copy, after 10 seconds.
  - **In the whole company one stuck cab got 10 of the 28 offers of 70 seconds,** with 20 cabs and 10 customers. It stayed first in the line of its zone, and each of those offers cost its ride 36 seconds. Rides from another zone go to that zone's cabs first, so the runs differ much. The median wait for a cab went from 2.5 seconds to 40, counting a ride that never got one as the longest. Two more runs gave 11 of 30 offers with a median of 39 seconds, and 2 of 31 with 2.0, no longer than before. Aspire showed every part as Healthy, and there was no dead letter.
- Not tried in the trial: Windows; CritterWatch's console; three stuck cabs in the company; a handler with an `ActorStep`; 100 cabs that hold a connection each. With 96, the others went on.
- Traps:
  - A fresh program has more threads in its pool than it will have half a minute later. With 40 cabs that block, the trial waited 20 seconds first. With 50 at once and no wait, only 42 got as far as their handler in 30 seconds.
  - A call that waits, such as `ApplyRestrictionsAsync`, which took 10 seconds, must not hold up the messages that measure the silence. The trial got that wrong once and read 40 seconds in place of 9.
  - A silent copy can come back, so follow both copies for at least a minute after the last cab got stuck.
  - Which slot a cab is in, and which copy has the slot, is in `IActorRegistry.QuerySnapshotsAsync`. The trial started 240 cabs and picked from them. They don't spread evenly: of 240, a slot had between 42 and 82, and one with 47 can't have 49 stuck. With 400 the fullest had 98, so a limit of 100 needs more.
  - A copy that is stopped cleanly has no stuck handler left to let go. Only a moved slot does.
  - On Windows a refused connection takes about 2 seconds, so a question to a copy that is gone needs a short limit of its own.
  - Setting up the tables writes their SQL to the console, which would bury the lines. Spike 7's `Fleet/Program.cs` has a way round it.
  - PostgreSQL allows 100 connections unless told otherwise. The trial set `max_connections` to 1000.
- The simulator starts only when someone presses Start. Aspire's command line can do that, with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo`, run in the AppHost's folder. The numbers of cabs and customers are given to the AppHost, as with `-- --Simulator:Cabs=20 --Simulator:Customers=10`.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud, and this handoff holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-30 04:47 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/` in the repo, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, and no change to the canvas, the board files, the research note, the glossary, the state page, the cut list or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's actors, its message handling or more than one node, only to review the spike's programs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the findings, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- The pass stops only processes and containers it started itself, by their ids. Every copy that it started is ended before the run ends, also when the run breaks off, since one with stuck cabs doesn't stop by itself. Erik's PC holds older containers of the same image, which stay as they are.
- Everything that the spike's own programs open listens on `127.0.0.1` only. The AppHost listens where it does today. No log that is committed holds a connection string, a machine name or a path of Erik's PC.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. A number that differs from the trial's is a result and not a stop: repeat it, and find out why. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Report skeleton

The pass writes `docs/handoffs/spike-10-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Spike 10 — report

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
