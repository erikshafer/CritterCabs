# CritterCabs

A reference project for the JasperFx Critter Stack: one cab company's dispatch system, modelled with Event Modeling and built one slice at a time. Its focus is Wolverine's actors and its gRPC support between services.

This file holds only what is always true. Everything else is under `docs/`. Read `docs/state.md` first. `CLAUDE.md` holds one line that imports this file.

## Who does what

- **Erik** rules on every decision that only he can make, opens each box, owns the EC of every skill, and says yes to anything that cannot be undone. "Who says yes" lists what goes on without him.
- **The coordinator** reads the repo, drafts cards, plans and handoffs, starts each pass as an implementing thread, runs `git` and `gh`, and looks finished work over. It writes code itself only when Erik asks.
- **An implementing thread** works one frozen handoff on its own branch, opens a pull request and writes the report. It never merges, never edits the handoff, and touches nothing the handoff does not name.

## Who says yes

**In force.** It was on trial in box 7, and Erik kept it at that box's close. What the trial counted is in `docs/who-says-yes-trial.md`.

**One part of it is on trial:** a handoff's freeze on the look-over's verdict alone. The trial's box is the next one that opens. The trial starts with the merge that adds this paragraph, so a spike's handoff before that box is in it too. It ends at that box's close, and from then on every freeze waits for Erik again, unless he keeps the rule there. What it is judged by is in `docs/freeze-trial.md`.

**Waits for Erik:**

- A decision that only he can make: scope, taste, money, anything public, anything that cannot be undone.
- The start of a box, with its goal, its good states and its session count. No box opens before he has answered the close of the one before.
- The merge of a chapter's model, after its expert review.
- Any change to this file, the charter, the handoff template, a skill, an EC, a pin or the cut list. One that a handoff gives word for word has his yes with the freeze, when the card for that freeze names it.
- A workaround for a gap in a JasperFx product, and opening an issue or a pull request on a JasperFx project.
- The freeze of a handoff, and every other merge, where the conditions below don't cover it.

**Told to Erik at once,** in the thread and not only in a report, while the work goes on unless it is blocked: a gap, a bug or a question about a JasperFx product, the JasperFx AI skills included. What it is about one of those skills stays out of the repo, as "Skills" says.

**Goes on, and Erik sees it at the box's close:**

- A decision that an earlier ruling or a rule already answers.
- A decision that is cheap to undo. The thread takes the option it recommends. It is written down under `docs/rulings/` in the next pull request that is not a pass's, marked "taken on the recommendation", with how to undo it. It stands until Erik overturns it, which is a ruling.
- The merge of a pass's pull request that meets the conditions below.
- The freeze of a handoff that meets its own conditions below. He is told of each one at once, too.

What is in the first list waits for Erik, also when it fits the third or meets every condition below. A thread that is not sure which list a decision is in puts it on a card.

**A pass's pull request merges on the look-over's verdict alone** when all of these hold:

1. Its handoff was frozen inside a box that is open, or for a spike that Erik said yes to.
2. On the commit that is to merge, `handoff-lint` with `--against` exits 0, CI is green, and the look-over has rerun the report's Verified and it is green.
3. The report names no stop, and neither it nor the look-over finds a deviation that changes code, specs or a contract from what the handoff gave, or adds any that it didn't give. A spike's handoff gives no code, so there it is no deviation that changes the question or leaves out a measure.
4. The look-over mended nothing but texts. A mend to code, a spec or a contract goes to Erik, and so does one to anything the first list names, such as a skill's words.
5. It works around no gap in a JasperFx product.

**A handoff's freeze merges on the look-over's verdict alone,** on trial, when all of these hold:

1. It belongs to an open box, or to a spike that Erik said yes to. A yes to plan something is not a yes to it.
2. It ran once on Erik's PC as written. The handoff names the commit that ran and what came out, and nothing in it has changed since but sentences under its Context. A spike's handoff needs such a run too.
3. It decides nothing that waits for Erik: scope, a rule, a skill, a pin, or a workaround for a gap in a JasperFx product, and nothing that isn't cheap to undo.
4. Its look-over changed only wording. What the pass does, checks and decides is the same as before.

Erik is told in the thread when one freezes: what it builds, what it decides, and how to undo it. What it decides is taken on the recommendation, and `docs/rulings/` says so. It is not written down as his ruling.

For a pass and for a handoff, the squash commit's message then says that it merged on the look-over's verdict, and what the look-over mended.

**At a box's close** Erik gets one list: every pull request merged without his yes since the last close, and every decision taken on the recommendation, each with a line on how to undo it. `git revert` takes a squash merge back.

## Where things are

| File | Holds |
|---|---|
| `docs/state.md` | Where the project stands |
| `docs/open-items.md` | What is known and not settled, by the moment it comes due |
| `docs/charter.md` | Why, scope and exit |
| `docs/event-model/` | The board file of each chapter, and the link to the canvas |
| `docs/rulings/` | Every ruling, one entry each, one file for each box |
| `docs/who-says-yes-trial.md` | What the trial of "Who says yes" counted in box 7. It is a record |
| `docs/freeze-trial.md` | What the trial of a freeze without Erik's yes is judged by, with a row for each handoff in it |
| `docs/cut-list.md` | Parked items and their triggers |
| `docs/glossary.md` | Every term a rule, a handoff or a skill uses |
| `docs/tooling-triggers.md` | Tools not yet built or adopted, each with its trigger |
| `docs/handoffs/` | Frozen handoffs and their reports |
| `docs/retros/` | One file for each retrospective |
| `docs/look-overs/` | The verdict of each look-over, one file for each |
| `docs/research/` | What was read about the tools, with its date and sources |
| `docs/brief/` | The experience brief: what the archived CritterCab knew and chose |
| `docs/skills/` | The triage of the repo's own skills |
| `.claude/skills/` | The repo's own skills, each with the scripts it owns |
| `src/` | The services, one project each, and five more: what they have to agree on, what lets them be watched, the CritterWatch console, the simulator that plays the drivers and the customers, and the AppHost that starts them all |
| `tests/` | Their specs, one project for each service, and one that runs both together, also as the AppHost starts them |
| `.github/workflows/` | CI, one workflow |
| `scripts/` | Scripts that no skill owns, one file each |
| `spikes/` | Spikes, each with its findings note |

## Decisions

- Every decision that waits for Erik goes to him as a card: one question, two to four options, the recommended one first, each defended against each alternative, plus "something else".
- Before any non-trivial step, name its cost and a cheaper alternative.
- Never attribute a verdict to Erik that he did not state.
- A term used in a rule, a handoff or a skill is defined in `docs/glossary.md`, or it is not used.

## Expert review

- A chapter's model is reviewed before its pull request merges, and a box when it closes.
- The reviewer is a new thread that had no part in the work. It follows `.claude/skills/expert-review/SKILL.md`, changes nothing, and brings Erik one verdict and at most one card.
- Until the skill is mended, its reviewer also gets the points on it in `docs/open-items.md`.

## Look-over

- A handoff and a pass, a spike's too, are looked over before their pull request merges, by a new thread that had no part in the work. It follows `.claude/skills/look-over/SKILL.md`, and needs no message of Erik's to run it.
- Its verdict is kept as `docs/look-overs/<pull request>.md`, on the pull request's own branch, also when it found nothing. A second look-over of the same pull request keeps its own as `<pull request>-2.md`.
- Any other pull request is looked over as before, and leaves no such file.

## Versions

- The SDK is pinned in `global.json`. Package versions are pinned in `Directory.Packages.props` and nowhere else.
- Moving a pin is a ruled step. Check versions on NuGet, not from memory.

## Releases

- A release is a GitHub release with its tag, such as `v1.0.1`, on a commit of `main` whose CI is green.
- The last number goes up for a fix, a moved pin or a change to the docs. The middle one goes up when the company can do something new. The first goes up only when Erik rules a new scope.
- Erik says yes to each release and its notes.

## Git

- Commit on Erik's yes, staging by path. A frozen handoff is that yes for commits and pushes on its own pass's branch. Only the look-over thread merges a pull request, a handoff's included, after its merge verdict: on that verdict alone where the conditions under "Who says yes" hold, and on Erik's yes that names the pull request everywhere else. Erik may merge any pull request himself.
- Squash merges only. No force-push. No history rewrite.
- Commit messages and pull request bodies carry no AI attribution.

## JasperFx findings

- A bug or a gap found in a JasperFx product is a finding. Tell Erik in the thread when it comes up, and name it in the report too. Do not work around it without his yes.
- Erik is a JasperFx core team member and is open to issues and pull requests on JasperFx's projects. Draft each with a small repro. Open it only on his yes.

## Scripts

- **A skill's script lives with the skill.** A script that exists to do one skill's work is owned by that skill and lives in `.claude/skills/<skill>/scripts/`. Any other script lives in `scripts/`, which is made with the first one. Both are run from the repo root.
- **C# by default.** A script is one `.cs` file run with `dotnet run`, on the SDK that `global.json` pins.
- **Python on a named reason.** Use Python only when the script is small and simple enough that a cold build is not worth it, or when the task plainly fits Python better. State the reason in the script's first comment line.
- **No packages unless needed.** A script uses only what ships with .NET or Python. If one truly needs a NuGet or pip package, ask first, then name the package and the reason in the script's first comment lines.
- If it is unclear which applies, ask before writing the script.

## Skills

- A skill brought into the repo sets `disable-model-invocation: true` and is triaged before any EC is written for it.
- Threads on Erik's PC that write a handoff or build Critter Stack code use his JasperFx AI skills. A thread that writes a handoff uses them to draft and check its code. A pass uses the skills its handoff names, only to review the frozen code once it is placed, and changes no file for them.
- Every thread that runs a skill keeps a skills log, in its handoff or its report: one row for each run, with the time in UTC, the skill, what it was run over, what it changed and what it found.
- The JasperFx AI skills stay on Erik's PC. They are never copied, uploaded or committed.
- **This repo is public, and those skills are a paid product.** So nothing here says what one of them advises, lacks or gets wrong: no quote, no retelling, and none in a commit message or a pull request's body. Name the skill, and write "Kept privately" as what it found. What a review shows about our own code is written as ours, from the code, the public docs or a run, and names no skill. What a skill says or gets wrong goes to Erik in the thread, who decides whether it becomes an issue in its private repo.
- The same goes for CritterWatch: only what its packages on NuGet, its public docs or its running console show. No source, and nothing from its private issue tracker.
- The coordinator runs a skill only when Erik's message names it. For `handoff-lint`, a handoff that names it counts as that message, and so does a look-over that checks the conditions under "Who says yes". For `expert-review` the rule above does.
- Claude cannot invoke a skill whose model invocation is off. A thread that is to run one reads its `SKILL.md` and follows it.

## Stops

- Stop and ask when a rule would be broken, when something required is missing, or when a result contradicts the task.
- A check that cannot run goes back to the coordinator. It is not worked around.
