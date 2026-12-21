# Box 1 · pass 4 — spike 3, Bobcat specifies an actor

*Drafted 2026-12-21 in a cloud thread. It revises `docs/handoffs/box-1-pass-4.md`, which was frozen on 2026-12-20 and never run, for WolverineFx 7.3.0, and replaces it. The question, the shapes and the measures are the same. Frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-4-bobcat-specs-an-actor`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 3 and write its findings note. The spike answers one question by measuring:

> Can Bobcat's steps specify an event-sourced actor, with given events, when a message, then events, and a reminder that fires when time passes?

This handoff gives what must be measured. How the specs are written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/box-1-pass-4-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then move the TUnit pin.** Appendix A holds one file between a line of four backticks with a language tag and the next line of four backticks. Place it with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-4-revised.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | Moves TUnit from 1.95.1 to 1.95.9. No other pin moves |

**Then build the spike**, in `spikes/03-bobcat-specs-an-actor/`, outside the solution:

- One TUnit project of specs, which one command runs from start to finish: `dotnet test --project spikes/03-bobcat-specs-an-actor`. It starts and removes its own PostgreSQL, `postgres:19.0`, with Testcontainers.
- It references only packages pinned in `Directory.Packages.props`: Bobcat, Bobcat.TUnit, TUnit, WolverineFx, WolverineFx.Actors, WolverineFx.Bobcat, WolverineFx.Marten, WolverineFx.RuntimeCompilation, Marten and Testcontainers.PostgreSql. It references Bobcat and Marten directly, so that the pins are used and not the lower floors that WolverineFx.Bobcat and WolverineFx.Marten declare.
- One node. The actor is a cab, an `EventSourcedActor` on Marten, with its slots on PostgreSQL queues, as in spikes 1 and 2.
- Each spec is written with WolverineFx.Bobcat's steps, through `WolverineSpec` and `[BobcatScenario]`, the way a slice's spec would be written: its Then steps state what CritterCabs would want. A spec that fails is a measurement, not a fault to fix. Where a Then step cannot say what a measure asks, the spec says it with code of its own and the findings name the gap.
- Each spec also prints one line: the measure's number, its shape, the repeat and what was measured, in the form spikes 1 and 2 used.
- Keep reminder intervals, timeouts and waits short. Aim for the whole run to take under a minute once the container is up, and take longer only where a shorter run would not be reliable. Say so in the report.

**The shapes to compare**, for the measures where time passes:

| Shape | How time passes in the spec |
|---|---|
| A. Shared clock | The host calls `ShareClock()`, and the spec's step is `WhenTimePasses` |
| B. The host's own clock | The host registers a clock written in the spike, a `TimeProvider` with a public `Advance(TimeSpan)`, and the spec's act is a `WhenTracked` step that moves it and waits until the reminder's message is handled |
| C. The pass's own | Only if neither A nor B handles the reminder inside its step: the smallest change to the spec or the host that does, with pinned packages only. If none is found, say so |

**What to measure:**

| No. | Measure | Over |
|---|---|---|
| 1 | Given events, when a message, then events. A cab whose stream holds `ShiftStarted` is offered a ride, and accepts it because it is on shift. Does the act wait for the actor's mailbox, does `ThenEvents` show exactly the event the actor appended, and was the decision made on the given events? Also a cab with no events that starts its shift | A |
| 2 | A refusal. A cab with no shift started refuses the ride with a domain exception. What does the spec see, through `ThenRefusedWith` and `ThenNoEvents`, how many times is the message tried, where does it end, and how long does the step take? | A |
| 3 | A cascade. The cab's handler returns its event and a message in `OutgoingMessages`. Do `ThenEvents` and `ThenMessageSent` both see what they should? | A |
| 4 | A reminder is set. The cab's handler sets a one-time reminder, a deadline to reach the pickup. Which step, if any, shows that it was set: `ThenMessageScheduled`, another, or none? What does `IActorRegistry` report for it? | A |
| 5 | A reminder fires. After measure 4's act, time passes beyond the deadline. Is the reminder's message handled inside the step, and do `ThenHandled` and `ThenEvents` see the event it caused? Then, in its own spec, time passes to one second short of the deadline: is nothing handled? | A, B, C |
| 6 | A recurring reminder. A reminder declared with `[ActorReminder]`, every minute while the cab is on shift. Time passes three and a half minutes. How many times is it handled inside the step? | A, B, C |
| 7 | One spec after another, on one host. (a) A second spec on the same cab id, with `ResetAsync` between the two and without it. (b) A second spec on a new id. Does the second spec see the first's events, the actor's state in memory, or its reminders? Does a reminder set in the first spec fire in the second spec's step? | A |
| 8 | The whole run, repeated. The command run 20 times in a row with TUnit running the specs in parallel, as it does by default, then 5 times with them run one at a time. How many runs pass every spec that passed on the first run, which specs fail when it varies and why, and how long a run takes | All |
| 9 | What Bobcat renders. For the specs of measures 1 and 5, what Bobcat writes as the specification, and where it is written | A |

Measures that let no time pass run on shape A's host. Run measures 1 to 7 three times each, within the run, and report every repeat, not an average. If repeats disagree, say so in the Finding. For measure 5, name how the spec knew the reminder's message had been handled, or had not. For measure 7, name the ids each spec used and whether the actor was still in memory when the second spec began.

**Then write `spikes/03-bobcat-specs-an-actor/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers the question in its four parts, given events, when a message, then events and a reminder, and names which clock shape the measurements support, or says that none does. It also says what a spec of CritterCabs' cab must do to stay apart from the specs before it. Paste one rendered specification. If a measurement contradicts `docs/research/wolverine-7-actors-sagas-grpc.md`, Wolverine's docs or Bobcat's, name the line. A bug or a gap goes under "For JasperFx" as a drafted issue with a small repro, against JasperFx/wolverine for WolverineFx.Bobcat and Wolverine, or JasperFx/bobcat for Bobcat. Open nothing.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `Directory.Packages.props`, `docs/handoffs/box-1-pass-4-report.md`, `spikes/03-bobcat-specs-an-actor/FINDINGS.md` and other paths under `spikes/03-bobcat-specs-an-actor/`, and nothing else.
2. `sha256sum Directory.Packages.props` prints exactly the hash below. Git Bash's `sha256sum` prints `*` before the file name where the line below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
e60a3b30122734f22a9a18b25ee76a2c12a6e7a65dadd4c0a12fb8dd0a6a8512  Directory.Packages.props
```

3. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
4. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project.
5. `dotnet test --project spikes/03-bobcat-specs-an-actor` runs every spec, and prints a line for every measure, shape and repeat. Its exit code is shown, and is not required to be 0, since a failing spec is a measurement. The same lines, and the list of specs passed, failed and skipped, are in `FINDINGS.md`.
6. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the spike started, run 15 seconds after the last run ends, and no process the spike started is still running.
7. `FINDINGS.md` has all seven headings of the form, and its Finding answers the question's four parts from the measurements.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring, for an owner who will write every slice's specs on what you find. Report what happened, not what should have. A surprising result is worth more than a tidy one: repeat it, and then write it down as it was. A spec that fails because Bobcat or Wolverine cannot yet say something is the finding; do not bend the spec until it passes, and do not hide it behind a wait that the slices could not use. Write only as much code as the measurements need, since a spike is never tidied into a slice. Do not rule on anything: the finding says what the measurements support, and Erik decides.

## Context

- Why this pass: good state 2 on `docs/state.md`, the five spikes. This is the third.
- Decided before this pass: specs written before the code are the measure of a slice, and Event Modeling and Bobcat are requirements, in `docs/rulings/pre-footing.md`. TUnit moves in the handoff that adds the first project that needs it, in `docs/rulings/box-1.md`. This spike is that project. The entries under spike 3 in `docs/rulings/box-1.md` were ruled by the first freeze and still stand. The pins this pass starts from are ruled there under "Wolverine 7.3.0".
- From spikes 1 and 2, on one node:
  - An event-sourced actor's return value is an event. A message its handler cascades goes out in an `OutgoingMessages`, beside the event.
  - A message sent to an actor waits for its mailbox. One that is invoked does not.
  - A message refused for good ends as a dead letter, and the actor's event is not saved.
  - Setting up the tables writes their SQL to the console, so the output is silenced while a host starts.
- Not in this pass: gRPC (spikes 1 and 2), two hosts in one spec run (spike 4), and two nodes or CritterWatch (spike 5). Bobcat's binding of a spec to the Event Model, the `critterstack` import, and Wolverine's `write-specs` and `scaffold` are not measured; whether CritterCabs uses them stays with the charter. A ride as a saga is not measured.
- What was read, and not measured, on 2026-12-20, in Wolverine's source at its tag `V7.2.0` and in the XML docs of Bobcat 1.5.2, Bobcat.TUnit 1.5.2 and WolverineFx.Bobcat 7.2.0. The changes from `V7.2.0` to `V7.3.0` were read on 2026-12-21, and they change none of the lines below:
  - WolverineFx.Bobcat has no step that names an actor. Its steps reach an actor through the event store and Wolverine's tracked session, as they reach any handler. The research note left this open.
  - An actor's reminders are not scheduled messages. They are held in their slot's memory, and the slot looks for due ones every second of real time (`ReminderPollingTime`), judged on the application's clock, the registered `TimeProvider`.
  - A tracked session plays an actor's reminders as time passes in it only when the application's clock is the very object the session moves (`actorsOnTheSessionClock` in `TrackedSession.cs`, after Wolverine issue 6410).
  - Bobcat's `WhenTimePasses` hands the session the ambient `BobcatClock`. `ShareClock()` registers an `AmbientClockTimeProvider` in the host, which reads that same clock but is another object. Read together, a reminder may not be played inside the step, and may fire at the slot's next poll instead, outside it. Measure 5 tests this, and shape B is there in case it is so.
  - `WhenTimePasses` fails its step when no earlier act exists, so a reminder's spec starts with an act.
  - `ThenMessageScheduled` reads the messages Wolverine scheduled. A reminder is not one, so it may not see one. Measure 4 tests this.
  - `ResetAsync` clears the event stores and Wolverine's stored envelopes. Nothing read says it clears an actor held in memory or a slot's reminders, and Wolverine's own reminder tests drop their schemas before each host starts for that reason. Measure 7 tests this.
  - New in 7.3.0, and read only: an actor's last activity, how long it may sit idle before it is dropped from memory, and its registry times are judged on the application's clock, where they were on the real one, so a spec that moves the clock moves them too. When a tracked session plays a scheduled message it first deletes the stored copy, so that the message is handled once (Wolverine issue 6853).
  - A clock that a tracked session can move is any `TimeProvider` with a public `Advance(TimeSpan)`, found by reflection, so shape B needs no package. Microsoft.Extensions.TimeProvider.Testing is not pinned and is not used.
- Checked before the freeze, on Erik's PC on 2026-12-21, with SDK 11.0.101: a throwaway TUnit project outside the repo, on the pins of Appendix A, restored and built. One spec, `GivenNoEventsFor<Cab>`, then `WhenReceived(new StartShift(id))`, then `ThenEvents(new ShiftStarted(id))`, on one host with `ShareClock()` (in the namespace `Bobcat.Runtime`) and the cab's slots on PostgreSQL queues, passed once, in about 9 seconds, or 23 with the restore and build. The spike references WolverineFx.RuntimeCompilation because Wolverine compiles its handlers at runtime in Development; without it the host would not start on 7.2.0. The container was gone 15 seconds after the run ended. Nothing else in this spike's question was measured.
- Skills run while drafting: none. This handoff was drafted in a cloud thread, where the JasperFx AI skills are not, and it holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin but TUnit's, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no change to the research note, the glossary, the state page or the rulings.
- If the spike needs a package that is not pinned, stop. Pinning it is a ruled step.
- Skills: before the specs are reviewed, list the JasperFx AI skills on Erik's PC, and use those whose names or descriptions cover Bobcat specs, Wolverine actors, or event-sourced or time-based testing. Use them only to review the spike's specs once they run and before the final measurements. Log each run in the report's skills log, under Constraints, by the skill's exact name; name there too the skills listed and not used. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- The spike stops only processes it started itself, by their ids.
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
    <PackageVersion Include="WolverineFx" Version="7.3.0" />
    <PackageVersion Include="WolverineFx.Actors" Version="7.3.0" />
    <PackageVersion Include="WolverineFx.Grpc" Version="7.3.0" />
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.3.0" />
    <PackageVersion Include="WolverineFx.Marten" Version="7.3.0" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.3.0" />
    <PackageVersion Include="Marten" Version="10.5.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.9" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````
