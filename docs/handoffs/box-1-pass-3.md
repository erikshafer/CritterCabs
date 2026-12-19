# Box 1 · pass 3 — spike 2, an actor calls another service

*Drafted 2026-12-18 on Erik's PC, while pass 2 ran and from what it found, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-3-actor-calls-a-service`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 2 and write its findings note. The spike answers one question by measuring:

> How does an actor make a call to another service that survives a failure: a cascaded message, a typed gRPC client and `[Deduplicated]`? And does Wolverine have a gRPC message transport?

This handoff gives what must be measured. How the program is written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-3-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/02-actor-calls-a-service/`, outside the solution:

- One program that one command runs from start to finish: `dotnet run --project spikes/02-actor-calls-a-service`. It starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers.
- It uses only packages pinned in `Directory.Packages.props`, and references Marten directly. No pin is added or moved.
- Two services, each with its own message storage: the caller, which holds the actor, and the other service. Each runs in a process of its own wherever a measurement kills it.
- The actor is a cab, an `EventSourcedActor` on Marten, with its slots on PostgreSQL queues. The other service's work is an ordinary handler that saves one row for each piece of work it does, in a transaction, so that work done twice shows as two rows.
- The calls go over HTTP/2 on localhost. The contracts are code-first.
- It prints one line for each measurement: its number, its shape, the repeat and the numbers measured.
- Keep retry delays, deadlines and outages short, and run measurements that do not share a service side by side where that does not change a result. Aim for about a minute once the container is up, and take longer only where a shorter run would not be reliable. Say so in the report.

**The shapes to compare:**

| Shape | How the cab reaches the other service |
|---|---|
| A. Call inside | The cab's own handler makes the call, with a typed gRPC client |
| B. Cascade, then call | The cab's handler cascades a message to a durable local queue. An ordinary handler makes the call, with retries, and cascades the outcome back to the cab |
| C. Cascade, then call with a key | As B, with the cascaded message's id sent as `idempotency-key`, and `[Deduplicated]` on the other service's method |
| D. Message transport | The cab's handler cascades a message that Wolverine's gRPC message transport carries to the other service |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | Nothing fails. How many rows are saved, when does the cab learn the outcome, and how long is its mailbox held, with a call that takes 500 ms? | A, B, C, D |
| 2 | The other service is down when the cab's message is handled, and comes back 3 seconds later. Is the work done, how many times, and is the cab's event saved? | A, B, C, D |
| 3 | The other service does the work, and the reply is lost. How many rows after the retries, and what outcome does the cab learn? | A, B, C |
| 4 | The cab's handler makes its call or cascades its message, and then saving its event fails once. Do the saved event and the saved rows agree afterwards? | A, B, C, D |
| 5 | The caller is killed, not stopped, after the cab's event is saved and before the call is made. After a restart, is the work done, and how many times? | B, C, D |
| 6 | The caller is killed after the other service has done the work and before the caller has recorded it. After a restart, how many rows, and what outcome does the cab learn? | A, B, C |
| 7 | The other service is killed after it has claimed the key and before it has saved its work. After it restarts and the call is retried, is the work done, or is the retry refused as a duplicate? | C |
| 8 | The other service refuses the work for good, with a domain exception. What does the caller's handler see, how many times is it retried, and does the cab learn of it? | A, B, C, D |
| 9 | 20 cascaded messages from one cab, sent in order. In what order does the other service do the work? | B, C, D |
| 10 | The transport's endpoint modes. Which of inline, buffered and durable does the gRPC message transport accept, and what does it do when asked for the others? | D |

Run measures 1 to 4, 8 and 9 three times each, and measures 5, 6 and 7 five times each. Report every repeat, not an average. If repeats disagree, say so in the Finding. For measure 3, name how the reply was made to be lost. For measures 5 to 7, name how the program knew it was the moment to kill, so that a kill in the wrong place is not counted.

**Then write `spikes/02-actor-calls-a-service/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers both halves of the question, and names the shape the measurements support, or says that none of the four does. It also says how the caller should treat a call refused as a duplicate. If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md` or Wolverine's docs, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro. Open nothing.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `docs/handoffs/box-1-pass-3-report.md`, `spikes/02-actor-calls-a-service/FINDINGS.md` and other paths under `spikes/02-actor-calls-a-service/`, and nothing else.
2. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project.
3. `dotnet run --project spikes/02-actor-calls-a-service` exits 0 and prints a line for every measure, shape and repeat. The same lines are in `FINDINGS.md`.
4. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the spike started, and no process the spike started is still running.
5. `FINDINGS.md` has all seven headings of the form, and its Finding answers both halves of the question from the measurements.
6. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
7. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who will model on what you find. Report what happened, not what should have. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: good state 2 on `docs/state.md`, the five spikes. This is the second.
- Decided before this pass: gRPC between services and PostgreSQL queues only, with no broker, in `docs/rulings/pre-footing.md`. Freezing this handoff rules the entry under spike 2 in `docs/rulings/box-1.md`.
- Spike 1's pull request merges before this handoff does, since the pins this spike needs, WolverineFx.Marten and WolverineFx.RuntimeCompilation, come in with it.
- From spike 1, on one node:
  - An event-sourced actor's return value is an event. A message its handler cascades goes out in an `OutgoingMessages`, beside the event.
  - A message sent to an actor waits for its mailbox. One that is invoked does not, and can make the cab's own message run twice, so the outcome is sent back to the cab and never invoked.
  - A saga that does not exist reaches a gRPC caller as `Internal`, and a handler that gives no reply as `Cancelled`, though its work was done.
  - Setting up the tables writes their SQL to the console, so the output is silenced while a host starts.
- Not in this pass: a gRPC call into an actor (spike 1), Bobcat (spike 3), two hosts in one spec run (spike 4), and two nodes or CritterWatch (spike 5). Proto-first contracts are not measured. Whether CritterCabs uses the message transport or typed contracts between its services is not this spike's to rule.
- What was read, and not measured, in Wolverine's docs and source at its tag `V7.2.0`, on 2026-12-18:
  - A gRPC call made inside a handler is not in the outbox.
  - A typed client turns a gRPC status into a .NET exception. `AlreadyExists`, which a `[Deduplicated]` method answers to a repeated key, is not in the client's table, so it should arrive as an `RpcException`.
  - The typed client stamps `message-id` on a call, but not `idempotency-key`. The caller sends the key itself.
  - The claim on a key is committed before the method's work runs, and is released when the call throws. The deduplication page says that a hard kill between the two strands the claim, and that a gRPC method, which is not handling a Wolverine message, cannot take it back. A retry with the same key would then be refused, for 24 hours by default, though the work was never done. Measure 7 tests this.
  - A gRPC message transport exists in WolverineFx.Grpc: `ListenAtGrpcPort` and `ToGrpcEndpoint`. The research note left this open. The docs have no page on it. Its source accepts the inline and buffered modes, and not durable. Its listener runs its own server, on every network interface and without TLS.
- Checked before the freeze, on Erik's PC on 2026-12-18: a throwaway program outside the repo, on the pins spike 1's handoff sets and SDK 11.0.101, ran two hosts on one `postgres:19.0`. An actor's cascaded message reached the other host once through a typed client with a key, and another once through the message transport. A call with no key to a `[Deduplicated]` method was refused with `InvalidArgument`. So no new package is needed. No failure was tried, and nothing in this spike's question was measured beyond that.
- Skills run while drafting:

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 23:09 | `wolverine-integrations-grpc` | Spike 1's question, in the same thread; used again here | The key is sent in lower case, and `[Deduplicated]` sits on a unary method with a `CallContext` | It was written for Wolverine 6.32.0, and does not name the message transport |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary, the state page or the rulings.
- If the spike needs a package that is not pinned, stop. Pinning it is a ruled step.
- Use the JasperFx AI skills `wolverine-integrations-grpc` and `wolverine-messaging-logical-deduplication`, only to review the spike's code once it runs and before the final measurements. Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- The spike stops only processes it started itself, by their ids.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.
