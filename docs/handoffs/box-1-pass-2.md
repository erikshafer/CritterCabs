# Box 1 · pass 2 — spike 1, gRPC into an actor

*Drafted 2026-12-18 on Erik's PC, after the footing merged (pull request 1), and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-2-grpc-into-an-actor`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 1 and write its findings note. The spike answers one question by measuring:

> When a gRPC unary call carries a message that an actor handles, what does Wolverine's gRPC shim do with it, and what shape lets the call be acknowledged while the message still goes through the actor's mailbox?

This handoff gives what must be measured. How the program is written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-2-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then place the pins.** Appendix A holds one file between a line of four backticks with a language tag and the next line of four backticks. Place it with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-2.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Adds WolverineFx.Marten and WolverineFx.RuntimeCompilation at 7.2.0. No other pin moves |

**Then build the spike**, in `spikes/01-grpc-into-an-actor/`, outside the solution:

- One program that one command runs from start to finish: `dotnet run --project spikes/01-grpc-into-an-actor`. It starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers.
- It uses only packages pinned in Appendix A, and references Marten directly, so that the pin is used and not the lower floor WolverineFx.Marten declares.
- One node. The actor is a cab, an `EventSourcedActor` on Marten, with its slots on PostgreSQL queues.
- The gRPC server is called by a real client over HTTP/2 on localhost, not by a call in memory. The contracts are code-first.
- The cab's handler can be told, by the message, to take a given time or to throw. Each run of it records when it entered, when it left and which message it had.
- It prints one line for each measurement: its number, its shape, the repeat and the numbers measured.
- It finishes in about a minute once the container is up. Take longer only where a shorter run would not be reliable, and say so in the report.

**The shapes to compare:**

| Shape | What the call does |
|---|---|
| A. Forward | The request is the actor's own message, and the shim is the one Wolverine generates |
| B. Send and acknowledge | A service class written by hand sends the actor's message and returns a reply |
| C. Hand over | The request is a message of its own. An ordinary handler returns the reply and cascades the actor's message |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | The control: 20 messages sent to one cab through the bus. Do any two handler runs overlap, and are they handled in the order sent? | The bus, no gRPC |
| 2 | When the reply reaches the client, against when the handler entered and left, with a handler that takes 500 ms. What does the reply hold? | A, B, C |
| 3 | A call made while the cab is still handling a 2-second message sent through the bus. Does the call's message enter the handler before the first one leaves? If so, which is saved, what is retried, and what does the caller see? | A, B, C |
| 4 | 20 calls to one cab, each awaited before the next. Are they handled in the order called? | A, B, C |
| 5 | 20 calls to one cab at once. How many handler runs overlap, how many runs were retries, what does each caller see, and is each message's event in the stream exactly once? | A, B, C |
| 6 | A call whose handler throws every time. What does the caller see, and where does the message end up? | A, B, C |
| 7 | A call for a cab that is not on shift, so no such actor exists. What does the caller see, and what happens to the message? | A, B, C |
| 8 | The host is killed, not stopped, after the caller has its reply and before the handler has finished. After a restart, is the message handled, and is its event in the stream exactly once? | B, C |

Run measures 2 to 7 three times each and measure 8 five times each, and report every repeat, not an average. If repeats disagree, say so in the Finding. Also record the code Wolverine generates for shape A's shim, or the part of it that passes the message on.

**Then write `spikes/01-grpc-into-an-actor/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers both halves of the question, and names the shape the measurements support, or says that none of the three does. If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md` or Wolverine's docs, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro. Open nothing.

**Then change `docs/state.md`** in one place. Replace the row that begins `| The PostgreSQL image |` with:

```text
| The PostgreSQL image, `postgres:19.0` | Its next release; moving it is a ruled step |
```

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `Directory.Packages.props`, `docs/handoffs/box-1-pass-2-report.md`, `docs/state.md`, `spikes/01-grpc-into-an-actor/FINDINGS.md` and other paths under `spikes/01-grpc-into-an-actor/`, and nothing else.
2. `sha256sum Directory.Packages.props` prints exactly the hash below. Git Bash's `sha256sum` prints `*` before the file name where the line below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
11fc5cb92d91ec4ce2d88979e5149a3e3f78e0dfd16c502bff96d321aedacf82  Directory.Packages.props
```

3. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
4. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project.
5. `dotnet run --project spikes/01-grpc-into-an-actor` exits 0 and prints a line for every measure, shape and repeat. The same lines are in `FINDINGS.md`.
6. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the spike started.
7. `FINDINGS.md` has all seven headings of the form, and its Finding answers both halves of the question from the measurements.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who will model on what you find. Report what happened, not what should have. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: good state 2 on `docs/state.md`, the five spikes. This is the first.
- Decided before this pass: spikes run before modelling, the cab is an actor and the ride a saga, PostgreSQL 19, and gRPC between services with PostgreSQL queues only, all in `docs/rulings/pre-footing.md`. Freezing this handoff rules the three entries under spike 1 in `docs/rulings/box-1.md`.
- Not in this pass: calls from an actor to another service and a gRPC message transport (spike 2), Bobcat (spike 3), two hosts (spike 4), and two nodes or CritterWatch (spike 5). Proto-first contracts are not measured. How the cab actor is stored, and the contract style, stay with the charter; this spike's choices are not a ruling on either. TUnit stays at 1.95.1, since the spike has no test project.
- What was read, and not measured, in Wolverine's docs and source at its tag `V7.2.0`, on 2026-12-18:
  - The shim forwards a unary call to `IMessageBus.InvokeAsync<T>`.
  - `InvokeAsync()` on an actor's message runs it at once, outside the actor's mailbox. The docs say to send instead.
  - A message sent to an actor is stamped with the actor's identity and placed on its slot.
  - If something outside the mailbox changed the actor, the version check fails, the copy in memory is thrown away, and the message is retried once against a fresh load.
  - Neither the actors page nor the gRPC pages mention the other.
- Checked before the freeze, on Erik's PC on 2026-12-18: both new pins are the newest stable on NuGet and listed. `postgres:19.0` is the newest release of 19 on Docker Hub, and the tag `19` is the same image. A throwaway program outside the repo, with Appendix A's pins, built on SDK 11.0.101 and started. It answered one code-first gRPC call to an ordinary handler, and started one `EventSourcedActor` by sending to it. So the package list is enough. Nothing in this spike's question was measured.
- Why each new package: WolverineFx.Marten joins Wolverine to Marten, and brings WolverineFx.Postgresql with it for the queues. WolverineFx.RuntimeCompilation lets a host in Development compile its handlers as it starts; without it, code must be written ahead of each run. WolverineFx.Grpc brings the code-first gRPC packages, at the versions it declares.
- Skills run while drafting:

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 23:09 | `wolverine-integrations-grpc` | This spike's question, before drafting | The cab's id goes on each request message | It was written for Wolverine 6.32.0, and says nothing of actors |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No project in the solution, nothing under `src/` or `tests/`, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary or the rulings.
- If the spike needs a package that is not in Appendix A, stop. Pinning it is a ruled step.
- Use the JasperFx AI skills `wolverine-integrations-grpc` and `wolverine-handlers-sagas`, only to review the spike's code once it runs and before the final measurements. Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measurement cannot be made as written, stop. Do not change the question to fit. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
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
    <PackageVersion Include="WolverineFx" Version="7.2.0" />
    <PackageVersion Include="WolverineFx.Actors" Version="7.2.0" />
    <PackageVersion Include="WolverineFx.Grpc" Version="7.2.0" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.2.0" />
    <PackageVersion Include="WolverineFx.Marten" Version="7.2.0" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.2.0" />
    <PackageVersion Include="Marten" Version="10.4.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.1" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````
