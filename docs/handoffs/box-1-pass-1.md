# Box 1 · pass 1 — the footing

*Drafted 2026-12-18 in the hub Project, after Erik's rulings of that day, and frozen when it is pushed to `main` as the repo's first commit on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-1/pass-1-footing`. Base: `main` at the commit that adds this file. This repo has no rules file yet, so this one handoff carries what a rules file would. From pass 2 on, what stands is `AGENTS.md`'s, and a handoff names only how its pass differs.*

## Task

Create the repo's footing: the rules file, the governing docs, the state page, the version pins, the spikes folder and an empty solution. Write no product code and no spike.

**First, in this order:**

1. Commit `docs/handoffs/box-1-pass-1-report.md` holding only `## Plan` and `## Projected spend`. Projected spend names seven currencies: wall-clock, compute, Erik's attention, context and tokens, the record, scope, and account usage.
2. Run `dotnet --list-sdks`. If `11.0.101` is not listed, stop. Report what is installed, and create nothing else.

**Then place the appendices.** Each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks. Place each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Create the file's folder first. Do not type an appendix's text by hand.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-1-pass-1.md > FILE
```

| Appendix | File |
|---|---|
| A | `AGENTS.md` |
| B | `docs/rulings/pre-footing.md` |
| C | `docs/glossary.md` |
| D | `docs/state.md` |
| E | `global.json` |
| F | `Directory.Packages.props` |
| G | `docs/retros/README.md` |
| H | `spikes/README.md` |
| I | `docs/research/wolverine-7-actors-sagas-grpc.md` |

**Then create these files.**

| File | Content |
|---|---|
| `CLAUDE.md` | One line and nothing else: the text @AGENTS.md, written plain with no backticks around it |
| `docs/charter.md` | The title `# Charter`, then the `##` headings Purpose, Scope, Exit, Stages and Oracle, each followed by the line `Not yet written. See docs/rulings/ for what is ruled so far.` |
| `docs/cut-list.md` | The title `# Cut list` and an empty table with the columns Item, Parked on, Trigger |
| `docs/tooling-triggers.md` | The title `# Tooling triggers` and an empty table with the columns Tool, Trigger, Status |
| `README.md` | The title `# CritterCabs` and the first paragraph of Appendix A. Nothing about plans. |
| `.gitignore` | The output of `dotnet new gitignore`, unchanged |
| `.gitattributes` | One line: `* text=auto eol=lf` |
| The solution | Run `dotnet new sln -n CritterCabs` and keep the file it makes (expected: `CritterCabs.slnx`). Add no project. |

**Then check the pins against NuGet.** For each of the twelve packages in Appendix F, confirm that exact version is listed, and report the highest stable version NuGet lists for it. One way to read a package's versions is `https://api.nuget.org/v3-flatcontainer/<the package id in lower case>/index.json`. Report three more findings:

1. The WolverineFx version that CritterWatch 2.1.0 declares as its floor.
2. The WolverineFx version that WolverineFx.Actors 7.2.0 and WolverineFx.Grpc 7.2.0 each declare as their floor.
3. The Bobcat version that WolverineFx.Bobcat 7.2.0 declares as its floor.

WolverineFx.Actors and WolverineFx.Grpc could not be checked before the freeze. If 7.2.0 of either is not listed, stop. Move no pin, whatever you find.

**Done when:**

1. `git diff --name-only BASE...HEAD`, with `BASE` the hash of the commit that adds this handoff, prints exactly these eighteen paths, in any order, and nothing else: `.gitattributes`, `.gitignore`, `AGENTS.md`, `CLAUDE.md`, `CritterCabs.slnx`, `Directory.Packages.props`, `README.md`, `docs/charter.md`, `docs/cut-list.md`, `docs/glossary.md`, `docs/handoffs/box-1-pass-1-report.md`, `docs/research/wolverine-7-actors-sagas-grpc.md`, `docs/retros/README.md`, `docs/rulings/pre-footing.md`, `docs/state.md`, `docs/tooling-triggers.md`, `global.json`, `spikes/README.md`.
2. `sha256sum AGENTS.md docs/rulings/pre-footing.md docs/glossary.md docs/state.md global.json Directory.Packages.props docs/retros/README.md spikes/README.md docs/research/wolverine-7-actors-sagas-grpc.md`, run straight after the files are placed, prints exactly the hashes below. A mismatch means a file is not its appendix; it is a stop, not a fix by hand.

```text
534f117267ac185c4e9f41bc5b0b4d7403b14b9fe8cdcebb95e13f86a396ce57  AGENTS.md
224f697c3b628a2fdc8a4bb7a4e08a6886c028ff0ec2942142360329c042c971  docs/rulings/pre-footing.md
643334cffc0e686f4c8646d95e05baa21a2db35e0015a5738ded3afc39dff0df  docs/glossary.md
e4318db6cf981f051a90f3addcce6b12348de87ded95b171a7748d64a291aa47  docs/state.md
1a0459a7967384a1de07fc97cd34aa0d1ad2b9105d97fee15e83f24f14cca599  global.json
2e7ce28b8f7412141e9bae8c71c8ebaf2006ed6f99943bbef60266db69eed270  Directory.Packages.props
4f853bb31a0c2bf1b909c84f39d0eb46430ab51c79b3f059133ec1bfbcb2473c  docs/retros/README.md
538c4e77db64116d3d239cc885192da29f85afecf3ffd56632be6a3eb0d0bcaa  spikes/README.md
1db00c76add039c74b3985903bd5f1af7ac2289c49b6ca9d4673fa3a16f28865  docs/research/wolverine-7-actors-sagas-grpc.md
```

3. `dotnet --version`, run at the repo root, prints `11.0.101`.
4. `dotnet build CritterCabs.slnx` exits 0. If the SDK will not build a solution with no projects, report that as a deviation. Do not add a project to make it pass.
5. The twelve pins are confirmed, and the highest stable version of each and the three findings are in the report.
6. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and its full output.
7. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are laying the footing of a new repo for an owner who rules on every decision. This pass is mechanical on purpose. Place what is given, check what can be checked, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices; if a line looks wrong, place it as written and say so in a numbered deviation.

## Context

- CritterCabs is a reference project for the JasperFx Critter Stack: one cab company's dispatch system, with Wolverine's actors and its gRPC support between services as its focus.
- The repo holds nothing but this file. There is nothing to read first.
- It is the second project of Erik's Critter refresh. CritterCards, at `github.com/erikshafer/CritterCards`, is the first, and this footing is seeded from it.
- This pass runs on Erik's PC, where SDK 11.0.101 is installed. Step 2 confirms it.
- Decided before this pass: every entry in Appendix B.
- Not decided, and not this pass's to decide: everything in the charter list on the state page.
- Checked before the freeze: the versions in Appendix F, other than WolverineFx.Actors and WolverineFx.Grpc, are CritterCards' own pins at its `v2.1.0` (commit `ba8fdde`, 2026-12-18), which its last pass checked on NuGet on 2026-12-17. NuGet could not be reached from the hub on 2026-12-18, so nothing was re-read there. This pass confirms each.
- Skills run while drafting: none.

## Constraints

- Touch nothing this handoff does not name. No product code, no spike, no project in the solution, no package reference, no CI workflow, no licence file, no skill, no `.claude/` folder.
- Use no skill.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
- Stop clause: if a check cannot run at all (no SDK, no route to NuGet, no POSIX shell), stop. Do not work around it. On any stop, finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.

---

## Appendix A — `AGENTS.md`

````markdown
# CritterCabs

A reference project for the JasperFx Critter Stack: one cab company's dispatch system, modelled with Event Modeling and built one slice at a time. Its focus is Wolverine's actors and its gRPC support between services.

This file holds only what is always true. Everything else is under `docs/`. Read `docs/state.md` first. `CLAUDE.md` holds one line that imports this file.

## Who does what

- **Erik** rules on every decision, owns the EC of every skill, and says yes to merges and to anything that cannot be undone.
- **The coordinator** reads the repo, drafts cards, plans and handoffs, starts each pass as an implementing thread, runs `git` and `gh`, and looks finished work over. It writes code itself only when Erik asks.
- **An implementing thread** works one frozen handoff on its own branch, opens a pull request and writes the report. It never merges, never edits the handoff, and touches nothing the handoff does not name.

## Where things are

| File | Holds |
|---|---|
| `docs/state.md` | Where the project stands |
| `docs/charter.md` | Why, scope and exit |
| `docs/rulings/` | Every ruling, one entry each, one file for each box |
| `docs/cut-list.md` | Parked items and their triggers |
| `docs/glossary.md` | Every term a rule, a handoff or a skill uses |
| `docs/tooling-triggers.md` | Tools not yet built or adopted, each with its trigger |
| `docs/handoffs/` | Frozen handoffs and their reports |
| `docs/retros/` | One file for each retrospective |
| `docs/research/` | What was read about the tools, with its date and sources |
| `spikes/` | Spikes, each with its findings note |

## Decisions

- Every decision goes to Erik as a card: one question, two to four options, the recommended one first, each defended against each alternative, plus "something else".
- Before any non-trivial step, name its cost and a cheaper alternative.
- Never attribute a verdict to Erik that he did not state.
- A term used in a rule, a handoff or a skill is defined in `docs/glossary.md`, or it is not used.

## Versions

- The SDK is pinned in `global.json`. Package versions are pinned in `Directory.Packages.props` and nowhere else.
- Moving a pin is a ruled step. Check versions on NuGet, not from memory.

## Git

- Commit on Erik's yes, staging by path. A frozen handoff is that yes for commits and pushes on its own pass's branch. Only the look-over thread merges a pull request, a handoff's included: after its merge verdict, on Erik's yes that names the pull request. Erik may merge any pull request himself.
- Squash merges only. No force-push. No history rewrite.
- Commit messages and pull request bodies carry no AI attribution.

## JasperFx findings

- A bug or a gap found in a JasperFx product is a finding. Name it in the report or the thread. Do not work around it without saying so.
- Erik is a JasperFx core team member and is open to issues and pull requests on JasperFx's projects. Draft each with a small repro. Open it only on his yes.

## Scripts

- **C# by default.** A script is one `.cs` file run with `dotnet run`, on the SDK that `global.json` pins.
- **Python on a named reason.** Use Python only when the script is small and simple enough that a cold build is not worth it, or when the task plainly fits Python better. State the reason in the script's first comment line.
- **No packages unless needed.** A script uses only what ships with .NET or Python. If one truly needs a NuGet or pip package, ask first, then name the package and the reason in the script's first comment lines.
- If it is unclear which applies, ask before writing the script.

## Skills

- A skill brought into the repo sets `disable-model-invocation: true` and is triaged before any EC is written for it.
- Threads on Erik's PC that write a handoff or build Critter Stack code use his JasperFx AI skills. A thread that writes a handoff uses them to draft and check its code. A pass uses the skills its handoff names, only to review the frozen code once it is placed: it reports what they find and changes no file for them.
- Every thread that runs a skill keeps a skills log, in its handoff or its report: one row for each run, with the time in UTC, the skill, what it was run over, what it changed and what it found.
- The JasperFx AI skills stay on Erik's PC. They are never copied, uploaded or committed.
- The coordinator runs a skill only when Erik's message names it.

## Stops

- Stop and ask when a rule would be broken, when something required is missing, or when a result contradicts the task.
- A check that cannot run goes back to the coordinator. It is not worked around.
````

## Appendix B — `docs/rulings/pre-footing.md`

````markdown
# Rulings before the footing

One entry per ruling: what was ruled, when, and whether it was the option Claude recommended. Later rulings go in one file for each box, `box-1.md` first.

## The project

- CritterCabs is the second project of Erik's Critter refresh. It starts from the kit that CritterCards settled, and hardens it. (The refresh, 2026-12-06; Erik's own.)
- It is modelled with Event Modeling as if new. The archives are reference: they answer questions that come up while modelling, and nothing is copied from them or rebuilt to match them. (The refresh, 2026-12-06; Erik's own.)
- Specs written before the code are the measure of a slice. (The refresh, 2026-12-06; Erik's own.)
- The repo and the solution are named CritterCabs. The archive keeps the name CritterCab. (Pre-footing, 2026-12-18; the option Claude suggested.)
- CritterCabs is one cab company with its own cabs, not a ride-sharing marketplace. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Its focus is Wolverine's actors and Wolverine's gRPC support for calls between services. Azure Service Bus and Kafka may still be used later, and are not the focus. Wolverine 7's long-running workflow features are explored. Event Modeling and Bobcat are requirements. (Pre-footing, 2026-12-18; Erik's own.)
- In v1 the cab is an actor and the ride is a saga. (Pre-footing, 2026-12-18; the option Claude recommended.)
- V1 uses gRPC between services and PostgreSQL queues only, with no broker. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Spikes run before modelling. (Pre-footing, 2026-12-18; proposed by Claude, Erik's yes.)
- CritterCabs runs on PostgreSQL 19. Erik asked for a version that Azure provides, since he would like to deploy there at some point; 19 was in preview on Azure that day. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Blog posts, as a series and some on their own, and ideally a user group or conference talk, will draw on this repo, so its process and its phases are documented as they happen. The posts are published on AppendOnly.net, from that site's own repo. (Pre-footing, 2026-12-18; Erik's own.)
- Erik is open to issues and pull requests on JasperFx's projects for what CritterCabs finds. Each is opened on his yes. (Pre-footing, 2026-12-18; Erik's own, except the yes before opening, which Claude proposed with the Project's Instructions.)

## Carried from CritterCards

- The coordinator runs the whole loop: it runs `git` and `gh`, and writes code or starts the implementing thread itself. Erik pastes nothing into a terminal. (Ruled for CritterCards, 2026-12-06; Erik's own.)
- Erik's EDD reference, version 0.4, governs skills. Every skill brought into the repo is triaged and has model invocation disabled before any EC is written for it. (Ruled for CritterCards, 2026-12-07; Claude's proposed amendment, Erik's yes.)
- Scripts are single-file C# by default, with Python on a named reason, and no packages unless needed and asked for first. (Ruled for CritterCards, 2026-12-07; Erik's own.)
- A frozen handoff is Erik's yes for commits and pushes on its own pass's branch. Merging still needs a yes that names the pull request. (Ruled for CritterCards, 2026-12-07; the option Claude recommended.)
- The rules live in `AGENTS.md`, and `CLAUDE.md` is one line that imports it. (Ruled for CritterCards, 2026-12-07; Erik's own.)
- Alba is pinned at the latest stable 9.x, and Bobcat at the latest stable 1.x. (Ruled for CritterCards, 2026-12-06 and 2026-12-07.)
- WolverineFx and its packages, Marten and CritterWatch follow the newest version on NuGet. Moving any pin stays a ruled step. (Ruled for CritterCards, 2026-12-08 and after.)
- No session of box 1 is spent before the footing pass is looked over. (Ruled for CritterCards, 2026-12-07; the option Claude recommended.)

## Proposed in the footing handoff, and ruled by its freeze

- Box 1 is seven sessions, with the five good states on the state page. (Footing, 2026-12-18.)
- The footing pass runs on Erik's PC. (Footing, 2026-12-18.)
- The pins start at CritterCards' own at its `v2.1.0`, with WolverineFx.Actors and WolverineFx.Grpc added at WolverineFx's version. (Footing, 2026-12-18.)
- Rulings are kept in `docs/rulings/`, one file for each box, not in one file. (Footing, 2026-12-18.)
- Spikes are kept, under `spikes/`, outside the solution, each with a findings note. (Footing, 2026-12-18.)
- There is no `docs/constraints.md`. CritterCards' was never written; the process rules are in `AGENTS.md`. (Footing, 2026-12-18.)
````

## Appendix C — `docs/glossary.md`

````markdown
# Glossary

- **Actor.** In Wolverine, a saga that is kept in memory on one node, with a mailbox that handles its messages one at a time and in order. Its state is still saved on every message. From the WolverineFx.Actors package.
- **Alba.** The JasperFx library for testing an ASP.NET Core app through its HTTP endpoints.
- **Archive.** One of the closed projects: CritterMart, CritterBids or CritterCab. Each is tagged `<name>-closed` and archived on GitHub, read by that tag and never written to.
- **Bobcat.** The JasperFx tool that renders tests as specifications and binds each to a slice of the Event Model.
- **Box.** A timebox counted in sessions. It has a session count, a good state named for each item, and one deliverable. It is cut, never extended.
- **Broker.** A separate message server, such as Azure Service Bus, Kafka or RabbitMQ. V1 uses none.
- **Cab.** One of the company's own vehicles. In v1 a cab is an actor.
- **Canvas.** The board the Event Model is drawn on. It is the model's source.
- **Card.** One decision put to Erik: one question, two to four options, the recommended one first.
- **Chapter.** A run of slices that tells one part of the company's story in the Event Model.
- **Coordinator.** The Claude project conversation that plans the work, starts each pass and looks it over.
- **Critter Stack.** JasperFx's family of .NET tools: Marten, Wolverine, Alba, Bobcat and CritterWatch, among others.
- **CritterWatch.** JasperFx's console for watching and running Wolverine and Marten apps. Pinned, and not yet used.
- **Cut list.** The parked items, each with its trigger, kept in `docs/cut-list.md`.
- **Deviation.** One departure from a handoff, or one choice the handoff left open, numbered in the report.
- **EC.** Evaluation Criteria: the quality bar for a skill's output, owned by Erik.
- **Event Model.** The company's screens, commands, events and views, laid out in slices along a timeline and drawn on the canvas.
- **Experience brief.** One page per archive, in two parts: domain facts, then past design choices. CritterCab's was written for CritterCards and is carried into this repo before the charter session.
- **Finding.** Something a pass, a spike or a look-over notices that is worth Erik's eye but stops nothing, such as a bug or a gap in a JasperFx product. It is named in the report or the thread.
- **Findings note.** The file `FINDINGS.md` that ends a spike, in the form `spikes/README.md` gives.
- **Floor.** The lowest version of another package that a package declares it needs.
- **Footing.** The first pass: the rules file, the governing docs, the state page, the pins, the spikes folder and an empty solution.
- **Good state.** A point where the work can stop and still be worth having. A box names its good states before the work starts.
- **gRPC.** A way for one service to call another over HTTP/2, with contracts written as protobuf. Wolverine's support for it is the WolverineFx.Grpc package.
- **Handoff.** The frozen instructions one pass works from, kept in `docs/handoffs/`.
- **Implementing thread.** A separate session that works one handoff on its own branch.
- **JasperFx AI skills.** JasperFx's paid skills for the Critter Stack, which Erik holds as a JasperFx core team member. They stay on his PC: never uploaded or committed.
- **Ledger.** The table on the state page of the sessions each box has spent, one row per session.
- **Look-over.** The coordinator's check of a finished pass against its handoff's "Done when". It reruns the commands the handoff names, and ends in merge or hold.
- **Look-over thread.** A thread the coordinator starts to run a look-over and act for it. It is the only thread that merges: a pass's pull request or a handoff's, after its merge verdict, on Erik's yes that names the pull request.
- **Marten.** The Critter Stack's event store and document database, on PostgreSQL.
- **Model invocation.** Claude loading a skill by its own choice, because a request seems to match it. `disable-model-invocation: true` turns it off.
- **NuGet.** .NET's package registry, nuget.org, where every pinned package's versions are checked.
- **Pass.** One implementing thread's work on one handoff.
- **Pin.** An exact version, written in one place.
- **Pinned list.** Things that came up mid-box, one line each on the state page. It has nothing to do with version pins.
- **PostgreSQL queues.** Wolverine's queues kept in PostgreSQL tables, in place of a broker. V1 carries its messages on them.
- **Prerelease.** A version with a label after a hyphen, such as 7.0.0-rc.1, published ahead of its release. A stable version has no label.
- **Report.** What a pass writes back: its plan and projected spend, written before the work; then what was done under each of the handoff's headings; then a summary of what was verified, what deviated and what was spent.
- **Retrospective.** A short look back at a box, a pass, a spike or a slice, held in a thread, in chat, and written down as one file under `docs/retros/`.
- **Ride.** One trip a customer asks the company for, from the request to its end. In v1 a ride is a saga.
- **Ruled step.** A step taken only on a ruling, such as moving a pin.
- **Ruling.** Erik's decision, recorded as one entry under `docs/rulings/`.
- **Saga.** In Wolverine, a handler type whose state is kept between messages, for a flow that waits and reacts over time.
- **Script.** One file in `scripts/` for mechanical work the coordinator repeats: C# by default, and Python only on a named reason.
- **SDK.** The .NET SDK that builds and runs the repo, pinned in `global.json` with roll-forward disabled, so that no other version of it is used.
- **Service.** One separately run app of CritterCabs. Services call each other by gRPC. Which services v1 has is ruled in the charter.
- **Session.** One sitting of Erik's attention with a stated outcome. An unattended run does not count; reviewing it does.
- **Skill.** A folder of instructions, with a `SKILL.md`, that Claude can load to do one kind of task.
- **Skills log.** A table of every skill a thread ran, one row for each run: the time in UTC, the skill, what it was run over, what it changed and what it found. A handoff keeps the log of the thread that wrote it, and a report the log of its pass.
- **Slice.** One unit of the Event Model that is specified, built and checked by itself. Its exact shape is set in the modelling session.
- **Spec.** A test, written before the code, that states what a slice must do.
- **Spend.** What a step costs, in seven currencies: wall-clock time, compute, Erik's attention, context and tokens, the record (what gets written to the repo), scope, and account usage (what it draws from the Claude plan).
- **Spike.** A small experiment, kept under `spikes/` and outside the solution, that answers one question by measuring. It is not product code.
- **Stage.** How far one slice has got. The stage names are ruled in the charter.
- **Testcontainers.** The library that starts PostgreSQL in Docker for a spec run, and removes it when the run ends.
- **Triage.** One row per skill, saying what it is for and Erik's verdict on it, written before any EC. Where the triage file lives is set when the first skill comes in.
- **Trigger.** The named event that reopens a parked item or moves a pin.
- **TUnit.** The test runner the specs run on.
- **Verified.** The part of a report's summary that gives each check its handoff names, as the command and its output.
- **Wolverine.** The Critter Stack's framework for handling commands and messages, WolverineFx on NuGet.
````

## Appendix D — `docs/state.md`

````markdown
# State

*Rewritten in place. Kept to one page.*

## Box

Box 1: seven sessions, none spent. Deliverable: chapter 1's first slice built, with its specs green.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, the spikes folder, and an empty solution that builds.
2. The five spikes in `spikes/README.md`, each with its findings note.
3. Charter ruled on cards.
4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending.
5. Its first slice built from a frozen handoff, with its specs green.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|

## Open items

| Item | Trigger |
|---|---|
| The charter list: the services and their names, how the cab actor is stored, the company's name, the stage names, v1's exit and scope, proto-first or code-first contracts, which canvas, whether the board goes through the `critterstack` import and Wolverine's `write-specs` and `scaffold`, when Aspire and CritterWatch come in, where a pass's "Verified" comes from, which skills come in, the licence, CI | The charter session |
| Packages not yet pinned, such as WolverineFx.Http, WolverineFx.Postgresql, the gRPC tooling and Aspire | A spike or a project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image | The first spike or spec that starts PostgreSQL; it is pinned at an exact tag of 19 |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| The experience brief, `docs/brief/crittercab.md` in the CritterCards repo | Carried into `docs/brief/` before the charter session |
| The handoff template, `docs/handoffs/template.md` in the CritterCards repo | Carried and fitted before pass 2's handoff is written |
| A check that the spec names on the canvas match the code, which CritterCards' last retrospective found missing | The first snapshot of the canvas is in the repo |
| Scripts for the NuGet check and the state page, as CritterCards has | Done by hand a third time |
| Confirm that a new thread starts with `AGENTS.md` loaded through `CLAUDE.md`'s import | Pass 2's first message |

## Slice stages

None yet. Stage names are ruled in the charter.

## Pinned list

Empty.
````

## Appendix E — `global.json`

````json
{
  "sdk": {
    "version": "11.0.101",
    "rollForward": "disable"
  },
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
````

## Appendix F — `Directory.Packages.props`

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
    <PackageVersion Include="Marten" Version="10.4.0" />
    <PackageVersion Include="Bobcat" Version="1.5.2" />
    <PackageVersion Include="Bobcat.TUnit" Version="1.5.2" />
    <PackageVersion Include="Alba" Version="9.0.1" />
    <PackageVersion Include="TUnit" Version="1.95.1" />
    <PackageVersion Include="Testcontainers.PostgreSql" Version="4.17.0" />
  </ItemGroup>
</Project>
````

## Appendix G — `docs/retros/README.md`

````markdown
# Retrospectives

One file for each retrospective, so they can be read back: to check what was learned, what slipped and what to watch, and to find topics worth writing up. A retrospective is still held in a thread, in chat; its file is the record of it, written from the thread the same day.

## Naming

A file is named after what the retrospective covers, in lower case with hyphens: a box (`box-1.md`), a pass (`box-1-pass-2.md`), a spike (`spike-01-grpc-into-an-actor.md`), a slice, or a piece of work with its own name.

## What a file holds

Short, a page or less. A header list, then only the sections that have something in them:

- **Covers:** the box, passes, spikes or slices it looks back on.
- **Held:** the date, in US Central as the ledger is, and the thread's title.
- **Pull requests:** the numbers it covers, and the one that wrote its rulings, if any.
- **Written:** when, and whether from the thread the same day or after the fact.
- **Rulings:** where its rulings are under `docs/rulings/`, by the label they carry, or "none". The rulings stay there and are not restated here.
- **For JasperFx:** the issues and pull requests it led to, with their links, or "none".
- **Posts:** links to published posts that draw on it, or "none yet".

Then, as the retrospective had them: what went well, what it taught, what slipped or caused friction, what to watch next, and what was put to Erik and how he answered.

Erik's words are quoted only as he wrote them. Everything else is Claude's summary or take, and reads as one. Blog drafts stay out of this repo: posts are written in the AppendOnly.net site's own repo. So does anything from the JasperFx AI skills beyond naming the skills that were used.

## The files

| File | Covers | Held |
|---|---|---|
````

## Appendix H — `spikes/README.md`

````markdown
# Spikes

A spike is a small experiment that answers one question by measuring. CritterCabs runs its spikes before it models anything, so that the model and the handoffs rest on what Wolverine does, not on what was read about it.

## Rules

- One folder for each spike, `spikes/<number>-<slug>/`, outside the solution. It uses the repo's pins, and a package it first needs is pinned as a ruled step.
- A spike is not product code. Nothing under `src/` or `tests/` references it, and it is never tidied into a slice.
- A spike's handoff gives its question and what must be measured. It does not give the code.
- A spike ends with `FINDINGS.md` in its folder, in the form below. Without one it is not done.
- A spike that shows a bug or a gap in a JasperFx product keeps a repro small enough to attach to an issue.

## The findings note

- **Question:** the one question the spike answers.
- **Built:** what was written, in a few lines, and how to run it.
- **Measured:** the commands that were run and what they printed.
- **Finding:** the answer, in a sentence or two.
- **For the model:** what this changes in how CritterCabs is modelled or built, or "nothing".
- **For JasperFx:** an issue or a pull request, drafted here and linked once Erik has opened it, or "none".
- **Posts:** links to published posts that draw on it, or "none yet".

## Box 1's spikes

What was read before them is in `docs/research/wolverine-7-actors-sagas-grpc.md`.

| No. | Question |
|---|---|
| 1 | When a gRPC unary call carries a message that an actor handles, what does Wolverine's gRPC shim do with it, and what shape lets the call be acknowledged while the message still goes through the actor's mailbox? |
| 2 | How does an actor make a call to another service that survives a failure: a cascaded message, a typed gRPC client and `[Deduplicated]`? And does Wolverine have a gRPC message transport? |
| 3 | Can Bobcat's steps specify an event-sourced actor, with given events, when a message, then events, and a reminder that fires when time passes? |
| 4 | Can two hosts started with Alba in one spec run call each other by gRPC? |
| 5 | With two nodes sharing actor slots on PostgreSQL queues, what happens to a cab actor when its node stops, and what does CritterWatch show? |
````

## Appendix I — `docs/research/wolverine-7-actors-sagas-grpc.md`

````markdown
# Wolverine 7: actors, sagas and gRPC

*Read from JasperFx's public docs and posts on 2026-12-18, before CritterCabs' footing. Nothing here was measured. Where a spike measures one of these points, its findings note is the better source.*

## Actors

Actors are in the WolverineFx.Actors package, new in Wolverine 7.0.

- An actor is a saga kept in memory on exactly one node, with a mailbox. It follows the saga conventions (`Start`, `Handle`, `NotFound`, `MarkCompleted()`), plus `StartOrHandle`. The base types are `Actor` and `EventSourcedActor`. `[Actor("alias")]` names it, and its identity is `actor://alias/{id}`, or `actor://alias/{tenant}/{id}`. The alias must stay stable.
- It is durable first: state is saved on every message. A failure discards the in-memory copy, and the retry reloads it.
- It is opt-in, through `opts.UseActors(...)`. `GlobalPartitioned(...)` sets the slots; one node owns a slot at a time; sharded queues from PostgreSQL, SQL Server, RabbitMQ, SQS, Azure Service Bus or Kafka carry them. The topology must be durable. It adds the tables `wolverine_actors` and `wolverine_actor_reminders`.
- `ForActor<T>` sets, for one type, its own slots, `IdleTimeout` (passivation), `MaxConcurrentActorsPerSlot` and `KeepCompletedFor`.
- State is stored in saga tables, as documents in Marten, Polecat or Fisher, through EF Core, or as an event stream (`EventSourcedActor`) in Marten, Polecat or Fisher.
- Reminders: `[ActorReminder]` on the type for recurring ones; `ScheduleReminder` and `CancelReminder` in a handler, one-time, by interval or by cron. A reused name replaces. They follow the registered `TimeProvider`.
- `IActorRegistry` starts, finds, queries, counts, stops, passivates, pauses and resumes actors, and controls their reminders. A pause holds the mailbox in order and survives a handover.
- Long work is done in steps, one chunk a message with the cursor saved alongside, or in one long handler that takes an `ActorStep` for progress and cancellation.
- An HTTP endpoint can return `AcceptedOperation<TActor>`: a 202 with a status endpoint.
- CritterWatch 2 has an Actor Explorer.

The limits the docs state:

- `InvokeAsync()` on an actor's message runs at once, outside the mailbox. Send instead.
- Request and reply between two actors can deadlock.
- No read-only handlers beside the mailbox. A message type that an actor handles cannot be handled anywhere else.
- No streams, no supervision trees, and no pinning one actor to a node.
- JasperFx's guide for Orleans and Akka.NET users says actors suit the volumes of business systems. It names presence, multiplayer games, thousands of messages a second for one key, and request and reply against objects held in memory as poor fits. It lists devices, one actor for each, as a good one.

What follows for CritterCabs: a cab on shift fits. Its raw GPS feed does not; only position changes that matter should reach the actor.

## Long-running workflows

- Workflow-as-code, `[DurableWorkflow]` with `IWorkflowContext`, did not ship. It was spiked and parked on 2026-11-20 (Wolverine issue 5405).
- What ships is sagas, made stronger: compensation (`CompensatingSaga`, `Compensate` methods, an undo stack); faults routed to a saga (`Handle(Fault<T>)`); event-sourced sagas on Marten, Polecat and Fisher; one message at a time for a saga, from 7.1; parent and child sagas, from 7.2; scheduled messages and saga timeouts that can be cancelled and rescheduled; `saga-flow`, which draws a saga as a Mermaid diagram.
- JasperFx's guidance: a saga for a flow that mostly waits and reacts; an actor for long work with progress and cancellation, and for heavy fan-in; an event-sourced saga when the history should be domain events.

## gRPC

- A gRPC service in WolverineFx.Grpc is a thin shim over `IMessageBus.InvokeAsync` or `StreamAsync`. The handler is an ordinary Wolverine handler.
- Proto-first contracts have all four call shapes generated. Code-first contracts have unary, server streaming and client streaming generated; bidirectional is written by hand.
- `AddWolverineGrpcClient<T>()` gives a typed client that carries Wolverine's envelope headers and maps `RpcException` to typed exceptions.
- Errors follow AIP-193. `[Deduplicated]` gives idempotency keys.
- A saga reached over a gRPC hop must be identified by a member of the message. The saga id header does not cross the hop.
- Before-middleware and `Validate` are not woven into client-streaming or bidirectional methods.

## Where actors and gRPC meet

Neither set of pages mentions the other. Reading both together:

1. The shim invokes, and an invoke on an actor's message bypasses the mailbox. A unary call that must respect the mailbox has to acknowledge and send, then report the outcome some other way. HTTP has `AcceptedOperation<TActor>` for this. Nothing like it is documented for gRPC.
2. An actor's identity is matched as a saga's is, so the actor's id belongs on the request message.
3. A gRPC call made inside a handler is not in the outbox. The durable shape is a cascaded message whose handler makes the call, with retries and an idempotency key.

## Around them

- Wolverine 7 loads pre-generated code in production. A Release build without `codegen write` fails at startup.
- The `critterstack` CLI has `import-event-model` and `describe-event-model`. Wolverine has `write-specs`, which writes a Bobcat spec for each example on the board, and `scaffold`.
- Bobcat has `WhenTimePasses`.

## Not verified

- Whether WolverineFx.Bobcat has steps for actors.
- Whether a gRPC message transport exists. An old package description mentions one; the current docs page does not.
- The 7.1 and 7.2 release notes themselves. What is said of them here is from JasperFx's post of 2026-12-16.

## Sources

- [Critter Stack 2027 is Here](https://jasperfx.net/news/critter-stack-on-net-11-is-here.html)
- [Actors in Wolverine 7](https://jasperfx.net/news/actors-in-wolverine-7)
- [Long Running Workflows with the Critter Stack](https://jasperfx.net/news/wolverine-for-long-running-workflows)
- [Actors guide](https://wolverinefx.net/guide/durability/actors)
- [Wolverine for Orleans and Akka.NET Users](https://wolverinefx.net/introduction/from-orleans-and-akka)
- [gRPC guide](https://wolverinefx.net/guide/grpc/), with its [streaming](https://wolverinefx.net/guide/grpc/streaming) and [sagas](https://wolverinefx.net/guide/grpc/sagas) pages
- [Wolverine issue 5405, durable workflow-as-code](https://github.com/JasperFx/wolverine/issues/5405)
- [Wolverine issue 5599, the actors epic](https://github.com/JasperFx/wolverine/issues/5599)
````
