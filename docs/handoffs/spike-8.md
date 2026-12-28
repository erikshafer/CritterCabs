# Spike 8 — leaving a copy of Fleet that hangs

*Drafted 2026-12-28 in a cloud thread, after box 6 closed and Erik picked this spike on a card, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. It belongs to no box, so its name has none. Branch: `spike-8/leave-a-hung-copy`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 8 and write its findings note. The spike answers one question by measuring:

> One of Fleet's two copies hangs: its process is there, and it doesn't answer. How can Dispatch's gRPC calls leave it and go to the other copy, how long does that take, and what does it cost when nothing hangs?

A trial before the freeze says that a call which gets no answer within a second should be sent again over a new connection while the first try goes on, and that this lost no call (see Context). It also says that the obvious ways are worse than they look. So the spike's weight is on where a way fails: a hang that still answers pings, a Fleet that is only slow, a new connection that ends at the same copy. This handoff gives what must be measured. How the programs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/spike-8-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/08-leave-a-hung-copy/`, outside the solution:

- A small Fleet, a program that takes one gRPC call from a `.proto` file and says which copy answered. It writes down each call that it runs, with the call's number and the time. It needs no actor and no database. Two processes of it are the two copies.
- The program that measures, which plays Dispatch too. It starts the copies as processes, makes one of them hang, and prints one line for each measure, way, case and repeat, in the form the earlier spikes used.
- A relay, a small part of the measuring program that stands where Aspire's proxy stands. It has one address and passes bytes on. It hands each new connection to one of the two copies at random, and skips a copy that refuses it.
- One command runs it from start to finish: `dotnet run --project spikes/08-leave-a-hung-copy/Run`. `-- only 1 3` runs only those measures. It builds what it starts. Runs that go side by side have ports of their own.
- It references only packages pinned in `Directory.Packages.props`. No pin is added or moved. Grpc.Net.Client 2.76.0 comes with WolverineFx.Grpc 7.4.3.
- Aim for the whole run to take under 25 minutes, of which measure 4 may take 15.

**The ways to compare.** In each, a call has 5 seconds in all, as in `src/CritterCabs.ServiceDefaults/Calls.cs`:

| Way | How Dispatch calls |
|---|---|
| Today | As `Calls.cs` does it: one connection, kept for as long as it lasts, with an `HttpClientHandler` |
| Ping | As Today, but the connection sends keep-alive pings, and is given up when one stays without an answer. Once with 1 second for the delay and 1 for the answer, and once with 5 and 5, which is what a terminal does |
| Redial | A call without an answer after 1 second is broken off, gives up its connection, and is sent again over a new one, until its 5 seconds are over |
| Beside | As Redial, but the first try goes on, and the first answer of any try counts. Later calls go over the connection that answered. The others are closed |
| Both | Dispatch knows the address of each copy, and Grpc.Net.Client takes turns between them (`RoundRobinConfig`), with pings of 1 second. Once so, and once with gRPC's own hedging on top: a second try after half a second |
| Front | Dispatch calls as Today. The relay asks each copy every second with a call of its own. It hands no new connection to a copy that hasn't answered for 2 seconds, and closes the ones it has |

**The three hangs:**

| Hang | What the copy does |
|---|---|
| Still | Its whole process stands still, as at a breakpoint. `SIGSTOP` and `SIGCONT` on Linux; `NtSuspendProcess` and `NtResumeProcess` from `ntdll` on Windows |
| Stuck | Its handlers never return, as when they all wait for one lock. The rest of the process runs, and it answers pings |
| Starved | All threads of its thread pool are blocked, and stay so |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | The question itself. Ten calls a second, from 3 seconds before one copy hangs until 7 after it goes on. It hangs for 20 seconds, and it is the copy that has Dispatch's connection. Of the calls made meanwhile: how many got no answer, and with which error? When was the last such call made? How long did the slowest answer take? How many new connections were there? Then what the hung copy does once it goes on: how many old calls does it still run, and how many calls did both copies run? | All ways, and the three hangs. With new connections at random, and for all but Both and Front also with the first three after the hang going to the copy that hangs |
| 2 | What each way does when nothing hangs. The same numbers as in measure 1, and how many times Fleet ran each call | All ways. Nothing wrong; both copies slow, with 1.5 seconds for each answer, for 15 seconds; one copy standing still for 1.5 seconds; one copy killed; one copy stopped cleanly |
| 3 | The ways inside Wolverine: a host with a client from `AddWolverineGrpcClient`, and two handlers like Dispatch's. One asks once, and takes no answer for "no cab". The other has the rule `SendUntilItArrives`. One copy stands still for 20 seconds. How long does each message take, what does the handler get to see when a call fails, and does a second try carry the same correlation id as the first? Then, for each way that uses a `SocketsHttpHandler`: 200 new clients that each make two first calls at the same instant, for [grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777) | Today, Ping, Redial and Beside |
| 4 | The whole company, with the simulator's 20 cabs and 25 customers. Each copy of Fleet in turn stands still for 25 seconds, with 25 between. For each such time: which copy had Dispatch's connection, and was the one that stood still the leader? How many rides were asked for, how long did each wait for its first offer, as the median and at most, and what was the longest time in which no cab got an offer? To which cabs did the offers go, and at which copy were those cabs? Then, over the whole run: offers that a cab recorded twice, dead letters, and the simulator's own verdict | Today, and the two of Ping, Redial and Beside that did best in measures 1 and 2. If it is not clear which two, all of them |
| 5 | To which copy Aspire's proxy hands each of 24 new connections, one after the other | The company of measure 4. Both copies well; one standing still; one killed |

Run measure 1 three times, and measure 4 twice for each way, and report every repeat, not an average. If repeats disagree, say so in the Finding. Measures 2, 3 and 5 need one run.

**For measure 4 the pass makes a throwaway copy of `src/` outside the repo,** at `BASE`, and changes it there: how `Calls.cs` makes the client for Fleet, and whatever starts the simulator without the button. It keeps each change as a patch in the spike's `company/` folder, and deletes the copy at the end. Nothing under `src/` changes in the repo.

**Then write `spikes/08-leave-a-hung-copy/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers all of the question: how, how long, and at what cost. "For the model" says:

- which way the measurements support, what it does when Fleet is only slow, and how much code it is in `Calls.cs`;
- whether each of the four calls in `fleet.proto` can bear what that way does to it, such as running in both copies at once, or late in the copy that goes on again;
- what the way does not mend: the cabs of a copy that hangs, above all when it is the leader;
- whether a ride whose question to Fleet got no answer should wait as long for its next look as one that heard "no cab";
- what it would mean for Fleet's calls to Dispatch, once Dispatch runs in two copies.

If a measurement contradicts Wolverine's docs or an item in `docs/open-items.md`, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro that needs no database where that is possible, kept in the spike's `repro/` folder. Before calling anything a bug, look whether it is mended on Wolverine's `main`, and search its issues and pull requests, closed ones too. Open nothing.

**Then bring two records up to date,** and nothing else in them:

- `README.md`: one row for spike 8 in the table under "Spikes first", in the form of the others. The paragraph above that table says that two spikes came later, and now says three. The last paragraph of that section names the version of spike 7, and now of spike 8 too. The paragraph under "Run a spike" gets one sentence at its end that says how to run spike 8 and how long it takes.
- `docs/open-items.md`: in the item "A copy of Fleet that hangs still gets its share of the calls", replace the last three sentences, from "Something has to ask each copy", with what the spike found, in at most three sentences, with a link to its findings.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output, except check 4's. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `README.md`, `docs/handoffs/spike-8-report.md`, `docs/open-items.md`, `spikes/08-leave-a-hung-copy/FINDINGS.md` and other paths under `spikes/08-leave-a-hung-copy/`, and nothing else.
2. `git diff --numstat BASE...HEAD -- README.md docs/open-items.md` prints 4 lines added and 3 removed for `README.md`, and 1 and 1 for `docs/open-items.md`.
3. `git diff BASE...HEAD -- Directory.Packages.props CritterCabs.slnx src tests` prints nothing, and `dotnet build CritterCabs.slnx` exits 0.
4. `dotnet run --project spikes/08-leave-a-hung-copy/Run` exits 0 and prints a line for every measure, way, case and repeat. The report may cut SQL and log lines from this output. It keeps every measure's line. The same lines are in `FINDINGS.md`.
5. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the pass started, run 15 seconds after the last run ends, and no process the pass started is still running or standing still.
6. `FINDINGS.md` has all seven headings of the form, and its Finding answers the whole question from the measurements.
7. The CI workflow ran on the pull request, and its check passed. It does not run the spikes. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary. If the measures' lines make it longer than GitHub allows, it leaves them out and says where they are.

## Role

You are measuring, for an owner who works on Wolverine and wants to know how its gRPC calls and its actors get on when a node hangs, and who will show it to others. Report what happened, not what should have. The easy answer, that Beside wins, is already likely, so do not stop there: look for the case in which it does harm. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Do not mend a way to make its result look better, and do not leave out Both because it does badly: how it does badly is a result. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: Erik's pick on a card on 2026-12-28, at the close of box 6, and Erik's words the day before, "keep focusing on identifying and surfacing things related to gRPC and Actors as our main focus". It runs beside the posts. Its result is findings. Whether `Calls.cs` ever changes is a later ruling.
- Decided before this pass: gRPC between the services, and no broker, both in `docs/rulings/`. The entries on spike 8 in `docs/rulings/box-6.md` are ruled by this freeze.
- What stands in `src/` today:
  - Dispatch makes four calls to Fleet. `FindFreeCab` only reads, and is made once: no answer after 5 seconds counts as "no cab", and the ride looks again 30 seconds later. `OfferRide`, `ConfirmRide` and `ReleaseCab` are sent until they are answered, and `fleet.proto` says that each can be sent twice.
  - All of them share one connection. Aspire's proxy hands it to one copy of Fleet when it is made, and it stays there.
  - `Calls.cs` uses an `HttpClientHandler` against [grpc/grpc-dotnet#2777](https://github.com/grpc/grpc-dotnet/issues/2777), and that has no setting for pings. By the source of Grpc.Net.Client 2.76.0 (`GrpcChannel.cs`), a `SocketsHttpHandler` that has a `ConnectCallback` of its own does not take the path of that issue either, and it has the setting. That is read, and not run, which is why measure 3 asks.
- Wolverine's docs on its gRPC client, `docs/guide/grpc/client.md` at the tag `V7.4.3`, say how to add a resilience handler from `IHttpClientFactory`. They say nothing of pings or of a server that hangs. A search of all its gRPC pages for "keep-alive" found nothing.
- Not in this pass: any change to Fleet, Dispatch, the AppHost or a contract in `src/`; the leader's lock, which only Wolverine can mend; a terminal's stream, which leaves a hung copy by its own rule since box 5; Fleet's calls to Dispatch, which runs in one copy; the office's calls over HTTP; a real load balancer or a proxy such as YARP, which would need a pin; TLS; both copies hanging at once; Bobcat specs.
- Checked before the freeze, in a cloud container with four cores on 2026-12-28, with SDK 11.0.101, `postgres:19.0` and the versions pinned at this handoff's base: a throwaway trial outside the repo. These results are a trial's, each from one run unless it says otherwise, and the pass measures them again. In those with 250, 150 or 120 calls, ten a second went out while one copy hung, and new connections took turns between the copies unless it says otherwise:
  - **Today never leaves.** Of 250 calls in 25 seconds, 216 got no answer. For 17 of them the error was `ResourceExhausted`, and why was not looked into.
  - **Pings leave a copy that stands still or is starved, and not one whose handlers are stuck.** With 1 second and 1, 20 of 250 calls failed. With 5 and 5 it was 119, over 12 seconds. Starved, it was 30 of 150 with 1 second and 1. Stuck, the copy answered the pings, and as many calls failed as Today: 100 of 150.
  - **A new connection can end at the same copy.** The system still takes connections for a process that stands still. When the first three went there, pings of 1 second lost 180 of 250.
  - **Both addresses were worse than one with pings.** Grpc.Net.Client took the hung copy back each time it could connect to it, and 114 of 250 calls failed, spread over the whole time. With hedging it was 58.
  - **Redial and Beside failed least.** With new connections taking turns, neither lost a call, in any of the three hangs. The slowest answer took 1.1 seconds with Redial and 2.1 with Beside. With the first three connections going to the hung copy, Redial lost 11 of 250, and Beside none of 120.
  - **But Redial takes a slow Fleet for one that hangs.** With both copies answering after 1.5 seconds, Today lost nothing, and Redial lost 79 of 120. Beside lost nothing. But it made nearly every call twice there, and opened 112 connections for 121 calls.
  - **A new connection every 5 seconds** (`PooledConnectionLifetime`) lost 99 of 250. It is not among the ways.
  - **In the whole company, one question without an answer cost a customer about 34 seconds:** 5 until the call gave up, and then the 30 until the ride looked again. With the copy that had the connection standing still for 25 seconds, though it was not the leader, no ride got an offer for 24.7 seconds, and the rides asked for meanwhile waited 33 seconds, as the median. With pings of 1 second most waited not at all, and the unlucky ones still 32 to 35. With Redial the longest wait was 1.1 seconds.
  - **Leaving the copy is not enough when it is the leader.** Its cabs then stay with it, stay free in Fleet's list, and stay first in line. In one run with Redial every call was answered, and yet no cab recorded an offer for 22.9 seconds: 15 of 17 went to three cabs, nine of them to one, and none of the three answered until the copy went on. In two runs with pings and the leader standing still, other cabs were first in line, and the longest time without an offer was 7 seconds.
  - **Aspire's proxy picks at random.** Of 48 new connections with both copies well, 27 went to the first. With the first standing still it still got 20 of 48.
  - No message ended as a dead letter in any run of the company.
- Not tried in the trial: Windows, and with it `NtSuspendProcess`; Beside in the whole company; a killed copy or a clean stop; the simulator's own verdict.
- A trap: a pattern given to `pgrep -f` inside `sh -c` matches the shell that runs it, too. The trial once stopped that in place of a copy.
- The simulator starts only when someone presses Start. Aspire's command line can do that, with `dotnet tool exec Aspire.Cli@17.0.2 --yes -- resource simulator start --non-interactive --nologo`, run in the AppHost's folder. The `aspire` on Erik's PC is 13.3.5, and doesn't find the AppHost. The simulator gives its verdict only when the AppHost was started with a time, as with `-- --Simulator:Seconds=150`, and only once that time is over and every ride has ended.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud, and this handoff holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-28 18:39 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/` in the repo, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, and no change to the canvas, the board files, the research note, the glossary, the state page, the cut list or the rulings.
- If the spike needs a package that is not pinned and that no pinned package brings with it, stop. Pinning it is a ruled step.
- Skills: use any JasperFx AI skill on Erik's PC whose name or description covers Wolverine's gRPC, its message handling or more than one node, only to review the spike's programs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed that come close and were not used.
- **This repo is public, and those skills are a paid product.** So the report, the findings, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong: no quote and no retelling. The log says "Kept privately" as what each found. What the review shows about our own code is reported under Context, as ours, from the code, the public docs or a run, and names no skill; it changes no file. What a skill says or gets wrong goes only to Erik, in the thread. Never copy, upload or commit the skills.
- The pass stops only processes and containers it started itself, by their ids, and makes no other process stand still. Each one that it made stand still goes on, or is ended, before the run ends, also when the run breaks off. Erik's PC holds older containers of the same image, which stay as they are.
- Everything that the spike's own programs open listens on `127.0.0.1` only. The AppHost listens where it does today. No log that is committed holds a connection string, a machine name or a path of Erik's PC.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. A way that leaves later than in the trial, or never, is a result and not a stop: repeat it, and find out why. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Report skeleton

The pass writes `docs/handoffs/spike-8-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Spike 8 — report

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
