# Box 1 · pass 6 — WolverineFx 7.4.1, and spike 3 again

*Drafted 2026-12-22 in a cloud thread, after spike 4 merged and Erik picked the move to 7.4.1, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-6-wolverine-7.4.1`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Move the pins to WolverineFx 7.4.1 and Marten 10.6.0, run spike 3 again on them, and bring the state page and the README up to date with spikes 3 and 4. The files in the appendices are placed as they are, Appendix A before the measuring and B and C after it. The judgement is in the measuring, which answers one question:

> On 7.4.1, can spike 3's two workarounds go: the host's own clock, and a host for each spec? And what does a spec run cost without them?

A trial before the freeze says that both can go, each at a price (see Context). The pass measures it again on Erik's PC, with repeats.

**First:** commit `docs/handoffs/box-1-pass-6-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then move the pins:** place Appendix A. Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place it with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-6.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `Directory.Packages.props` | The six WolverineFx packages move from 7.3.0 to 7.4.1, and Marten from 10.5.0 to 10.6.0. No other pin moves |
| B | `docs/state.md` | Spike 4 is done, the row on newer versions is replaced, and three open items are added |
| C | `README.md` | Spike 3's finding on 7.4.1, spike 4's finding, the issues from spike 3, and how to run spike 4 |

**Then add two switches to spike 3's project**, read from the command line as its `SharedHost` is. Without them the project runs as it does today. How they are written is the pass's to choose. Neither touches measure 7's specs, which arrange their own hosts, resets and order. Commit the switches before measuring.

| Switch | What it does |
|---|---|
| `-p:ResetFirst=true` | Calls `ResetAsync()` before each spec |
| `-p:ClockInParallel=true` | Takes `[NotInParallel]` off the specs that move or read Bobcat's clock |

**Then measure.** First list the containers of `postgres:19.0` that are already there, for check 7. Then run spike 3 in each layout, and spike 3's repro once:

| Layout | Hosts | Specs run | Command, after `dotnet test --project spikes/03-bobcat-specs-an-actor` | Runs |
|---|---|---|---|---|
| 1. As it is | One for each spec | In parallel; those on Bobcat's clock one at a time | nothing | 5 |
| 2. One host, reset | One for each clock | One at a time, with a reset before each | `-p:SharedHost=true -p:ResetFirst=true -- --maximum-parallel-tests 1` | 5 |
| 3. One host, no reset | One for each clock | One at a time | `-p:SharedHost=true -- --maximum-parallel-tests 1` | 1 |
| 4. One host, in parallel | One for each clock | In parallel; those on Bobcat's clock one at a time | `-p:SharedHost=true` | 3 |
| 5. Bobcat's clock, in parallel | One for each spec | In parallel, apart from measure 7's pairs on Bobcat's clock, which keep their order among themselves | `-p:ClockInParallel=true` | 3 |
| 1, only the time specs on Bobcat's clock | One for each spec | One at a time | `-- --treenode-filter "/*/*/SharedClock/*"` | 3 |
| 1, only the time specs on the host's own clock | One for each spec | In parallel | `-- --treenode-filter "/*/*/OwnClock/*"` | 3 |

The full runs give the price of sharing a host, and the two filtered ones, 12 specs each, the price of dropping the host's own clock. For every run, note the specs that failed and the duration in TUnit's summary, and compare its lines with those of layout 1's last run, apart from times and the cabs' ids. Compare that run's lines with the ones in `FINDINGS.md`. If runs of one layout disagree, say so.

**Then place Appendices B and C,** if no measurement makes a sentence in them untrue.

**Then update `spikes/03-bobcat-specs-an-actor/FINDINGS.md`.** Its measurements, Finding and "For the model" stay as they were written on 7.3.0, with these changes:

- Under "Built", a line on the two switches.
- A paragraph that starts "**On WolverineFx 7.4.1.**", at the end of "For the model", as spikes 1 and 2 have for 7.3.0. It says when and where the spike ran, which results changed and which did not, what each layout gave and how long it took, and that everything above it is as measured on 7.3.0. It answers the question above for each workaround, with its price. It names which of "For the model"'s points still hold.
- One line straight under the heading "## Finding" that points a reader to that paragraph.
- Under "For JasperFx", the opening sentences now say what became of the three drafts. The first is [JasperFx/wolverine#6900](https://github.com/JasperFx/wolverine/issues/6900) and the second [JasperFx/wolverine#6901](https://github.com/JasperFx/wolverine/issues/6901), both opened on Erik's yes and closed with 7.4.1. The third is [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991), opened by Jeremy Miller, a JasperFx maintainer, and open on 2026-12-22. The drafts' texts stay. The repro's new output is given beside the old.
- Under "A gap, and lines in the documentation", a word on each point that 7.4.1 changes. `docs/guide/testing-with-bobcat.md` at Wolverine's tag `V7.4.1` now says, near lines 109 and 304, that `ResetAsync()` forgets an actor's reminders and that a reminder is played on a host that calls `ShareClock()`. Its lines 70 (the adapter fails the test) and 1434 (`WolverineScenario` for parallel specs) are as they were.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `Directory.Packages.props`, `README.md`, `docs/handoffs/box-1-pass-6-report.md`, `docs/state.md`, `spikes/03-bobcat-specs-an-actor/FINDINGS.md`, `spikes/03-bobcat-specs-an-actor/Spike03.csproj` and one or more of the `.cs` files directly in that folder, and nothing else.
2. `sha256sum Directory.Packages.props docs/state.md README.md` prints exactly the hashes below. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
6ae153cbb45c397fda4b9a9b83d233968e9bb73256cd5b6924bbd482cb26489e  Directory.Packages.props
ce3c6bf503998c92776284f76af7a34d0a3a0991134a761d7e7baf3535faa27e  docs/state.md
3d395608d8a559ea826a8a8dfaa92e1876ec7730ea3f04b78fc9ab624171b1d7  README.md
```

3. Every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
4. `dotnet build CritterCabs.slnx` exits 0, and the solution still holds no project. `dotnet build` also exits 0 for each of `spikes/01-grpc-into-an-actor`, `spikes/02-actor-calls-a-service`, `spikes/03-bobcat-specs-an-actor` and `spikes/04-two-hosts-by-grpc/Specs`.
5. The last run of layout 1 prints 84 lines, and its exit code is shown. It is not required to be 0, since a failing spec is a measurement. The report may cut stack traces, SQL and Bobcat's own reports from this output. It keeps every measure's line, every failed spec's name and TUnit's summary. For every other run the report gives TUnit's summary and the lines that differ. Lines that differ in the same way are given once, with a count.
6. `dotnet run --file reminders.cs`, run in `spikes/03-bobcat-specs-an-actor/repro/`, prints the lines below, compared with `diff --strip-trailing-cr`. Another result is a finding, and a stop.

```text
1. ShareClock: the reminder was handled inside WhenTimePasses: True
   The clock itself: the reminder was handled inside WhenTimePasses: True
2. After ResetAsync the registry has 0 reminders, and 0 was handled when it came due
```

7. `docker ps --all --filter ancestor=postgres:19.0` lists no container that the pass started, run 15 seconds after the last run ends, and no process the pass started is still running, the build servers its builds started included: stop those first, by their ids.
8. `FINDINGS.md` still has all seven headings of the form in `spikes/README.md`, and its new paragraph answers the question from this pass's measurements.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

For the appendices you are placing text: do not reword it, and if a line looks wrong, place it as written and say so in a numbered deviation. For the spike you are measuring, for an owner who will choose how every cab's specs are hosted on what you find. The trial's answer is known, so look for where it does not hold: a layout that passes most runs and not all, or a spec that passes while a line beside it shows another spec's reminder. Do not rule on which layout CritterCabs uses; say what each one costs.

## Context

- Why this pass: Erik picked it on 2026-12-22, after spike 4. It also closes the state page's open item that waited for 7.4.1. Good state 2, the five spikes, goes on with spike 5 after it, on the new pins.
- Decided before this pass: the entries under "Wolverine 7.4.1" in `docs/rulings/box-1.md`. Which layout the specs use is not decided, and Appendix B leaves it open for the first slice's handoff.
- What 7.4.1 changed, read in Wolverine's source between its tags `V7.3.0` and `V7.4.1`:
  - `WhenTimePasses` plays an actor's reminders inside the step on a host that calls `ShareClock()` (#6900).
  - `WolverineSpec.ResetAsync()` makes the host's slots forget the actors and reminders they hold in memory (#6901).
  - Nothing read changes that a host has one active tracked session, which is why specs in parallel on one host took each other's messages on 7.3.0. Layout 4 shows it.
  - Bobcat and Bobcat.TUnit are still at 1.5.2. So Bobcat's clock is still one for the whole process, and the `[After(Test)]` hook stays.
- **The trial**, in a cloud container on 2026-12-22 with SDK 11.0.101 and Appendix A's pins, in scratch copies of the repo. One run of each:

| Layout | Passed | Failed | Time | What it showed |
|---|---|---|---|---|
| 1 | 66 | 18 | 64 s | On 7.3.0 it was 63 and 21. Nine that failed now pass, and six that passed now fail. `a_pickup_is_missed_when_its_deadline_passes` and `a_cab_checks_in_every_minute` now pass on Bobcat's clock. The second's three check-ins are all handled inside the step, where the host's own clock still gives one. After `ResetAsync` the first spec's reminder never fires, on either clock. Without a reset it now fires inside the second spec's step on Bobcat's clock too, so those six specs fail |
| 2 | 66 | 18 | 107 s | The same specs and the same lines as layout 1 |
| 3 | 56 | 28 | 106 s | Reminders of earlier specs are handled in later specs' steps, so it is the reset that makes layout 2 work |
| 4 | 46 | 38 | 45 s | Specs that act at the same time still take each other's messages, so one host cannot run specs in parallel |
| 5 | 66 | 18 | 39 s | The same specs as layout 1, **but not the same lines**: in all three repeats of measure 6 in shape A a fourth check-in arrived after the step, because a spec on another host had moved the clock. The specs passed by luck of timing |
| 1, `SharedClock` only | 12 | 0 | 31 s | |
| 1, `OwnClock` only | 9 | 3 | 14 s | The three move the clock 3.5 minutes at once |

- The 18 are not all faults that remain. Three are `ThenMessageScheduled`, which still does not see a reminder. Three are the host's own clock moved 3.5 minutes at once. Twelve are measure 7's second specs: the ones with no reset between the two, where the first spec's reminder fires as it should. The six with a reset now pass.
- Also from the trial: the repro printed check 6's lines, and all four spikes' projects built with no warning. Spikes 1 and 2 ran once on them too. Every outcome matched their notes as they stand for 7.3.0, apart from the order in measure 9 of spike 2, which its note says varies, and more retries on the container's four cores. There spike 2's measure 7 ran out of retries in 6 of its 10 lines in the full run, as it had on 7.3.0, and with `-- only 7` every outcome was the note's. Spike 4's 147 specs ran once on these versions before it merged, with the same 126 passed and 21 failed, as its `FINDINGS.md` says.
- The switches are off unless asked for, so the setup that the specs share does not change, and the template's 20 runs before a freeze were not made. The pass's own repeats look for a result that varies.
- Checked on NuGet on 2026-12-22: WolverineFx.Marten 7.4.1 needs Marten 10.6.0 or later, and WolverineFx.Bobcat 7.4.1 needs Bobcat 1.5.0 or later. Every pin in Appendix A is listed, and is the newest stable version, except TUnit, which has 1.95.10.
- Not in this pass: running spikes 1, 2 and 4 again, choosing a layout, spike 5, opening the two issues drafted in spike 4's note, and counting the sessions in the ledger.
- Skills run while drafting: none. This handoff was drafted in a cloud thread, where the JasperFx AI skills are not, and it holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| None | | | | |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. No pin but Appendix A's, nothing in another spike's folder, no change to spike 3's repro, the glossary or the rulings.
- Skills: once the switches run and before the final measurements, use `critterstack-sdd-bobcat-authoring` and `wolverine-testing-test-parallelization` from Erik's JasperFx AI skills to review them and the layouts. Log each run in the report's skills log, under Constraints. A skill's finding is reported under Context; it changes no file. Never copy, upload or commit the skills.
- Stop only processes and containers the pass started itself, by their ids. Erik's PC holds older containers of the same image, which stay as they are.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open and did not give to the pass, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, if check 6 prints another result, or if a measurement makes a sentence in Appendix B or C untrue, stop. Do not reword the appendix, and leave out one that would be untrue. Finish the report's Summary with what you found and the sentence it contradicts, push the branch and open the pull request, so the stop arrives as a report.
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
    <PackageVersion Include="WolverineFx.Bobcat" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.Marten" Version="7.4.1" />
    <PackageVersion Include="WolverineFx.RuntimeCompilation" Version="7.4.1" />
    <PackageVersion Include="Marten" Version="10.6.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.9" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

---

## Appendix B — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page.*

## Box

Box 1: seven sessions, one spent. Deliverable: chapter 1's first slice built, with its specs green.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, the spikes folder, and an empty solution that builds. Done 2026-12-18.
2. The five spikes in `spikes/README.md`, each with its findings note. Spikes 1 to 4 are done, the fourth on 2026-12-22, and spike 3 was run again on WolverineFx 7.4.1. Spike 5 is next, and its handoff is not written.
3. Charter ruled on cards.
4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending.
5. Its first slice built from a frozen handoff, with its specs green.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-18 | The pass 1 handoff, pass 1 and the PR 1 merge: good state 1 |

## Open items

| Item | Trigger |
|---|---|
| The charter list: the services and their names, how the cab actor is stored, the company's name, the stage names, v1's exit and scope, proto-first or code-first contracts, which canvas, whether the board goes through the `critterstack` import and Wolverine's `write-specs` and `scaffold`, when Aspire and CritterWatch come in, where a pass's "Verified" comes from, which skills come in, CI | The charter session |
| Packages not yet pinned, such as WolverineFx.Http, WolverineFx.Postgresql, the gRPC tooling and Aspire | A spike or a project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0` | Its next release; moving it is a ruled step |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| The experience brief, `docs/brief/crittercab.md` in the CritterCards repo | Carried into `docs/brief/` before the charter session |
| The sessions spent since the first one. The ledger has none after 2026-12-18, and pull requests merged on each day from then to 2026-12-22 | Erik says how to count them |
| TUnit 1.95.10, on NuGet since 2026-12-22. 1.95.9 is pinned | The next pass that moves a pin |
| How a cab's specs are hosted: a host for each spec, in parallel, or, since WolverineFx 7.4.1, one shared host, one spec at a time with a reset before each. And which clock they move: the host's own, or, since 7.4.1, Bobcat's, which only one spec at a time can move. Spike 3's note has the times | The first slice's handoff |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Two issues on Bobcat's `ThenHandled` and a gRPC call, drafted for JasperFx/wolverine in spike 4's note and not opened | Erik says whether to open them |
| A check that the spec names on the canvas match the code, which CritterCards' last retrospective found missing | The first snapshot of the canvas is in the repo |
| Scripts for the NuGet check and the state page, as CritterCards has | Done by hand a third time |
| Confirm that a new thread starts with `AGENTS.md` loaded through `CLAUDE.md`'s import | Pass 2's first message |

## Slice stages

None yet. Stage names are ruled in the charter.

## Pinned list

Empty.
````

---

## Appendix C — `README.md`

````markdown
# CritterCabs

[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](global.json)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PostgreSQL 19](https://img.shields.io/badge/PostgreSQL-19-4169E1.svg)](spikes/README.md)
[![Stage: spikes](https://img.shields.io/badge/stage-spikes-orange.svg)](docs/state.md)

A reference project for the JasperFx Critter Stack, [Wolverine](https://wolverinefx.net) and [Marten](https://martendb.io) on .NET and PostgreSQL: one cab company's dispatch system, modelled with [Event Modeling](https://eventmodeling.org) and built one vertical slice at a time. Its focus is Wolverine's [actors](https://wolverinefx.net/guide/durability/actors) and its [gRPC support](https://wolverinefx.net/guide/grpc/) for calls between services.

- **Where it stands:** box 1, the first timebox. The footing is in, and four of the five spikes are measured, each with its findings note. Nothing is modelled yet, and there is no product code. [The state page](docs/state.md) says where it stands today.
- **What to expect:** for now, experiments and the notes they end with. Each spike is a small program that answers one question about Wolverine by measuring it, and runs with one command. The dispatch system itself comes after the spikes, slice by slice, each specified before it is built.
- **Built on:** .NET 11, Wolverine 7 with WolverineFx.Actors and WolverineFx.Grpc, Marten 10, [Bobcat](https://github.com/JasperFx/bobcat), [Alba](https://jasperfx.github.io/alba/) 9 and [TUnit](https://github.com/thomhurst/TUnit), against PostgreSQL 19. Every package version is pinned in [`Directory.Packages.props`](Directory.Packages.props).

CritterCabs is one cab company with its own cabs, not a ride-sharing marketplace. A cab on shift is a Wolverine actor, which handles its messages one at a time, in order, from its own mailbox. A ride is a saga, a long-running workflow that follows one trip from the request to the drop-off. The services call each other by gRPC, and their messages wait in PostgreSQL queues: there is no message broker in the first version. Its data is kept in Marten, on PostgreSQL, and its specs are written in Bobcat's steps before the code they measure.

## Spikes first

Actors are new in Wolverine 7, so CritterCabs measures them, and the gRPC calls in and out of them, before it models anything. The model and the build passes then rest on what Wolverine does, not on what was read about it. Each spike keeps its code, the commands it ran, what they printed and what it found, in [`spikes/`](spikes).

| No. | Question | Finding |
|---|---|---|
| 1 | [gRPC into an actor](spikes/01-grpc-into-an-actor/FINDINGS.md): what does Wolverine's gRPC shim do with a message that an actor handles, and how can the call be acknowledged while the message still goes through the actor's mailbox? | The generated shim runs the message beside the mailbox, not through it, and refused 18 of 20 calls that overlapped. Sending the message and replying at once keeps the mailbox's order and loses nothing, even when the host is killed. |
| 2 | [An actor calls another service](spikes/02-actor-calls-a-service/FINDINGS.md): which shape of call survives a failure, and does Wolverine have a gRPC message transport? | Cascading to a durable local queue, whose handler makes the call, never lost the cab's request or held its mailbox, but no shape got the work done exactly once through every failure. The gRPC transport exists and is not durable. |
| 3 | [Bobcat specifies an actor](spikes/03-bobcat-specs-an-actor/FINDINGS.md): can Bobcat's steps specify an event-sourced actor, with a reminder that fires when time passes? | Yes. On Wolverine 7.4.1 a reminder fires inside the step in which time passes, on Bobcat's own clock. That is one clock for the whole run, so the specs that move it run one at a time. Specs can share a host only if they all run one at a time, with a reset before each. |
| 4 | [Two services in one spec run](spikes/04-two-hosts-by-grpc/FINDINGS.md): can two hosts started with Alba call each other by gRPC? | Yes, in both directions, with no change to the services. In memory suits most of a slice's specs, with a few over a real connection beside them, because memory hides a server that refuses gRPC, a deadline, an outage, a stop during a call and the trace id. |
| 5 | With two nodes sharing actor slots on PostgreSQL queues, what happens to a cab when its node stops, and what does CritterWatch show? | Not yet run |

What spikes 1 to 3 found went back to JasperFx as issues, each with a small repro. From spikes 1 and 2: [#6759](https://github.com/JasperFx/wolverine/issues/6759), [#6760](https://github.com/JasperFx/wolverine/issues/6760), [#6761](https://github.com/JasperFx/wolverine/issues/6761), [#6762](https://github.com/JasperFx/wolverine/issues/6762) and [#6763](https://github.com/JasperFx/wolverine/issues/6763). All five are fixed in Wolverine 7.3.0. From spike 3: [#6900](https://github.com/JasperFx/wolverine/issues/6900) and [#6901](https://github.com/JasperFx/wolverine/issues/6901), fixed in Wolverine 7.4.1, which CritterCabs now uses, and [Bobcat's #991](https://github.com/JasperFx/bobcat/issues/991), which is open. Spikes 1 and 2 were measured on 7.2.0, and spikes 3 and 4 on 7.3.0. Each note says what a later version changed.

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

Spikes 1 and 2 take about 70 seconds each and print one line for each measure and repeat. `-- only 3 5` runs only those measures. Spikes 3 and 4 are test projects, so they run with `dotnet test --project spikes/03-bobcat-specs-an-actor` and `dotnet test --project spikes/04-two-hosts-by-grpc/Specs`, in about a minute each. Some of their specs fail on purpose: each failure is a measurement. The repros under a spike's `repro/` folder run by themselves.

## How it is built

CritterCabs is the second project of a refresh of Erik's Critter Stack reference apps. It starts from the process that [CritterCards](https://github.com/erikshafer/CritterCards), a trading-card shop, settled on, and hardens it.

The work runs in short timeboxes, each planned with points where it could stop and still be worth having. Spikes come first. Then each chapter of the company's story is laid out on an Event Model, its screens, commands, events and views in slices along a timeline, before any of it is built. Each slice is declared in code with its specs pending, handed off, and built until its specs pass.

CritterCabs is built by Erik Shafer with AI assistance. Erik brings the ideas, the high-level design and code examples, then works with Claude, which drafts the outputs for each step, such as plans, handoffs and decision cards, while Erik makes or approves every decision, and each one is recorded as a ruling. Each build pass works from a frozen handoff (finished, and never edited again) on its own branch and opens a pull request, and a separate look-over reruns its checks before Erik says yes to the merge. The coding passes run locally on Erik's machine, which has the [Critter Stack AI Skills](https://ai-skills.jasperfx.net/) installed, a commercial product from JasperFX Software LLC. The skills themselves are not in this repo, since they are JasperFX's product. Every handoff, report, ruling and retrospective is kept under [`docs/`](docs), so the reasoning behind each choice can be read alongside the code. [`AGENTS.md`](AGENTS.md) holds the rules the Claude sessions work by.

The process is written up as it happens, for a series of posts on [AppendOnly.net](https://www.appendonly.net/) and, ideally, a user group or conference talk.

## Where things are

| Path | Holds |
|---|---|
| [`spikes`](spikes) | The spikes, one folder each, outside the solution, each ending with its findings note |
| [`docs/state.md`](docs/state.md) | Where the project stands: the box, the sessions spent, the open items and each slice's stage |
| [`docs/charter.md`](docs/charter.md) | Why the project exists, its scope and its exit, written at the charter session |
| [`docs/rulings`](docs/rulings) | Every decision, one entry each, with when it was made, in one file for each box |
| [`docs/handoffs`](docs/handoffs) | The frozen instructions each pass worked from, and its report |
| [`docs/research`](docs/research) | What was read about the tools before they were measured, with its date and sources |
| [`docs/glossary.md`](docs/glossary.md) | Every term the docs use |
| [`docs/cut-list.md`](docs/cut-list.md) | What was parked, each with the trigger that would bring it back |
| [`docs/tooling-triggers.md`](docs/tooling-triggers.md) | Tools not yet built or adopted, each with its trigger |
| [`docs/retros`](docs/retros) | One file for each retrospective |
| [`Directory.Packages.props`](Directory.Packages.props) | Every package version, pinned in one place |
| [`AGENTS.md`](AGENTS.md) | The rules the project's Claude sessions work by |

## Further reading

- [Actors](https://wolverinefx.net/guide/durability/actors) and [gRPC](https://wolverinefx.net/guide/grpc/) in Wolverine's docs.
- [Actors in Wolverine 7](https://jasperfx.net/news/actors-in-wolverine-7) and [Wolverine for long-running workflows](https://jasperfx.net/news/wolverine-for-long-running-workflows), from JasperFx.
- [Wolverine for Orleans and Akka.NET Users](https://wolverinefx.net/introduction/from-orleans-and-akka), for those who know another actor framework.
- [eventmodeling.org](https://eventmodeling.org), where Event Modeling is described.

## License

MIT. See [`LICENSE`](LICENSE).
````
