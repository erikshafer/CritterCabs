# Spike 9 — the process, by its own record

*Drafted 2026-12-28 in a chat thread outside the coordinator's project, after Erik asked for an assessment of the process and nothing more, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. It belongs to no box, so its name has none. Branch: `spike-9/the-process-by-its-record`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Build spike 9 and write its findings note. The spike answers one question by measuring, and what it measures is this repo's own record:

> Over the work that is merged: where did it wait, which check found which fault, and which work that repeats rests on no skill, no script and no EC?

The record is `main` at `BASE`, and every pull request merged before it. Nothing is built for the company, and nothing in the process changes. This handoff gives what must be measured. How the counting is written is the pass's to choose, and those choices are not deviations.

**First:** commit `docs/handoffs/spike-9-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then build the spike**, in `spikes/09-the-process-by-its-record/`, outside the solution:

- A program that counts. One command runs every count from start to finish: `dotnet run spikes/09-the-process-by-its-record/Count.cs`. It reads only the repo and the files in the spike's folder, needs no network and no package, and prints one line for each number in the findings note. Run twice, it prints the same lines.
- `pulls.json`: what GitHub says of every pull request merged before `BASE`, fetched once with `gh api`. For each: its number, title, branch, when it was opened and merged, the time and the author of each comment and review, and the time and the subject of each of its commits. The texts stay on GitHub.
- A table file for each measure that a program cannot count by itself, since someone has to read and judge. Each row names its source, a file and line or a pull request, and says `read` when that source states it and `worked out` when it is the pass's own judgement.
- Aim for one session. If measure 1 or measure 4 cannot be done in full in it, take every pass of boxes 4 to 6 and every second pass before them, and say so in the findings. That is not a deviation.

**The order matters, and it is this:**

1. Make measures 1 to 5 from the rules, the handoffs, the reports, the rulings, the open items, the commits and the pull requests. Leave `docs/retros/` closed.
2. Commit the table files and the program as they stand. The report names that commit.
3. Only then read `docs/retros/`. Make measure 6. Then hold each number that a retrospective gives for waiting, for paper or for faults against your own, and name every difference with its likely reason.

After the commit of step 2, a row of measures 2 to 5 changes only to mend a mistake in counting, and each such change is a numbered deviation.

**What to measure:**

| No. | Measure | From |
|---|---|---|
| 1 | The work, kind by kind. List every kind of work that the record shows more than once: a card, a modelling session, a declaration, a handoff's draft, its trial, its lint, its freeze, a pass, a report, a look-over, a merge, an expert review, a retrospective, a box's close, a spike, an open item, a drafted issue, and any other that you find. For each kind, eight things: what starts it; what it is given; which thread or person does it; what it is done by, which is a skill, a script, the template, a rule in `AGENTS.md`, or nothing written; what comes out, and in which form; what checks that; who says yes; and where what it leaves unsettled goes. Each of the eight is Written, with the file and line; By habit, with how many times of how many the record shows it done that way; or Missing | `AGENTS.md`, the template and the skills, then the handoffs, the reports and the pull requests |
| 2 | The clock. For each pass: from the commit that adds its handoff to the pass's first commit, from there to its pull request, and from there to its merge. For each pull request that adds a handoff: from opened to merged. For each of these times: did it wait for Erik's yes, and did a commit or a pull request on another branch come in meanwhile? Then the sums for each box. The time a card waited for its answer stands only in the threads, which the pass cannot read: use what the commits and the pull requests show, and do not guess the rest | `pulls.json` and `git log` |
| 3 | The rulings. Every entry under `docs/rulings/`: how it was made, which is on a card, by a freeze, by the merge of another pull request or in Erik's own words; whether it is marked as the option Claude recommended; and one of four kinds. Only Erik could say: taste, scope, money, anything public, anything that cannot be undone. Already answered: an earlier ruling or a rule in `AGENTS.md` said it, and the row names the line. Cheap to undo: had the work gone on with the recommended option, taking it back would have cost little, and the row says what. None of these | `docs/rulings/` |
| 4 | The checks. Every fault that the record names as found: what it was, which check found it, and which checks it had passed before. The checks are `handoff-lint`, a handoff's trial, the pass's own Verified, the run on Erik's PC, CI, the look-over, the expert review of a model, the expert review of a box, a later pass, and Erik himself. Its kind: the trade; messages that come late, twice or out of order; a rule that no spec and no test holds; the handoff's own text or hashes; one machine against another; the record. Then for each check: how many times it ran, how many faults it found, of which kinds, and in how many runs it found nothing. For each expert review: what it had read before it wrote its own two lists, where the record shows that | The reports' Deviations and Context, the pull requests' commits, and the messages of the commits on `main`, `docs/open-items.md`, `docs/rulings/` |
| 5 | The paper, the skills and the scripts. For each handoff: its lines under an Appendix heading; its lines that stand word for word in the template or in an earlier handoff; and the rest. For each report: its lines of pasted output, and the rest. For each box: those sums against the lines of code and tests that the box added. Then every skill and every script in the repo: its row in the triage, its EC, its eval set, its harness, the results that are kept and the date of the last, and the open items that name it. Then the runs in the skills logs, by skill and by what they changed | `docs/handoffs/`, `.claude/skills/`, `docs/skills/` |
| 6 | The loose ends. Every line under "Watch next" and "What slipped" in a retrospective, every numbered deviation and every finding in a report, and every open item. For each: what had become of it at `BASE`, which is a ruling, an open item with a trigger, a spec or a test, a line in a later retrospective that says it again, or nothing. For each open item: the commit that added it, and whether its moment has come by the state page | `docs/retros/`, the reports, `docs/open-items.md` |

**Then write `spikes/09-the-process-by-its-record/FINDINGS.md`**, in the form `spikes/README.md` gives. Its Finding answers all of the question in at most 150 words: where, which, and what rests on nothing. "For the model" has at most 500 words, and says:

- the five places where the record shows the most time spent waiting or the most faults let through, each with its numbers;
- how many rulings were of each kind, and what the clock shows for those that were already answered or cheap to undo;
- which faults of the trade and of messages were found later than the pass that brought them in, by how many passes, and whether an expert's or an adversary's check stood between;
- which kinds of work have no skill and no script, how often each was done, and which of them varied most in the form of what came out;
- which loose ends came back in a later retrospective, and which went nowhere;
- what the record could not show, and what would have to be kept for it to show that next time.

"For the model" names places and their numbers. It proposes no skill, no script and no rule. What is built from this is ruled later, on cards. "For JasperFx" and "Posts" follow the form, and may say "none".

The pass brings no other record up to date.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints `docs/handoffs/spike-9-report.md`, `spikes/09-the-process-by-its-record/FINDINGS.md` and other paths under `spikes/09-the-process-by-its-record/`, and nothing else.
2. `dotnet run spikes/09-the-process-by-its-record/Count.cs` exits 0 and prints a line for every number under Measured in `FINDINGS.md`. A second run prints the same lines, and the same lines are in `FINDINGS.md`.
3. The same command prints `rows without a source: 0` for every table file.
4. `git diff --stat STEP2..HEAD` over the table files of measures 2 to 5 prints nothing, or only what a numbered deviation explains. `STEP2` is the commit of step 2, and `git diff --name-only BASE..STEP2` names no table file of measure 6.
5. No file that the pass commits holds a machine name or a path of Erik's PC.
6. `FINDINGS.md` has all seven headings of the form. Its Finding answers the whole question from the measurements, and it and "For the model" keep to their word counts.
7. Every difference between a retrospective's number and the pass's own is named in `FINDINGS.md`, with both numbers.
8. The CI workflow ran on the pull request, and its check passed. It does not run the spikes. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
9. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
10. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are measuring a process, for its owner, from what it wrote down. Erik wants this work to wait less for him, to have its repeated work in skills and scripts that are tested, and to have an expert's and an adversary's check where a plan and a build are judged. He will decide what to change, on cards, after this. You had no part in the work you measure.

`AGENTS.md` says what should happen. The handoffs, the reports, the commits and the pull requests say what did, and where the two differ, that is a result. The retrospectives already say that most of a box's clock is waiting, that the paper outweighs the code, and that a fresh reviewer finds what the author's own checks pass. Those are claims. Make your numbers before you read them, and then look for where they do not hold: a wait during which the work went on, a fault that a cheaper check would have found, a check that found nothing in every run.

A count that surprises is worth more than a tidy one: check it, and then write it down as it is. Where you had to judge, the row says so. Do not rule, and do not design: name the place and its numbers, and stop there.

## Context

- Why this pass: Erik's words on 2026-12-28, in the thread this was drafted in: "I want us to begin talking about what we could be doing to help, well, automate and define things better." He named three aims. Of adversarial review: "I want those to be more refined and established in the process, especially when it comes to verifying the plans (Spec) and then the implementation's usage with some sort of Subject Matter Expert, Domain Expert, Adversary, etc someone in that role." Of skills and scripts: "hardening and solidifying skills and scripts with some evaluation-driven development". And: "I want more defined intakes, outputs, operations (Scripts, steps, etc.), etc. Along with how Open Questions and Risks and Feedback comes in." On the scope of this pass he wrote: "100% agree on the scope being an assessment only."
- Decided before this pass: who does what, how a decision is made, the expert review and the rules on skills, all in `AGENTS.md`. That this work is a spike, though it measures the process and no JasperFx product, is Erik's ruling of 2026-12-28, in the drafting thread: "Ahh, it being a spike makes sense. Good call." And: "The spikes are meant to be about CritterCabs in general, but yes, largely it is about Wolverine and JasperFX software products. There is no requirement it has to be about Wolverine, etc." The entries on spike 9 in `docs/rulings/box-6.md` hold that ruling and the one on the scope, and the others there are ruled by this freeze.
- Read first, in this order:
  1. `AGENTS.md`, for who does what and for the rules that measure 1 holds the record against.
  2. `docs/handoffs/template.md`, for the form that every handoff and report should have.
  3. `.claude/skills/` and `docs/skills/`, for the two skills, the triage and the one EC. `handoff-lint`'s EC, eval set and harness are in CritterCards, as the triage says, and are not read.
  4. `docs/handoffs/`, by the program and not in full: see the trap below.
  5. `docs/rulings/` and `docs/open-items.md`.
  6. The pull requests, through `gh api`.
  7. `docs/retros/`, last, as the order says.
- Not in this pass: a change to any rule, template, skill, EC, case or record; a proposal of what to build; a run of an eval; the threads, which only the coordinator and Erik can read; the texts of the JasperFx AI skills; the archives, whose way of working is not this one's; Erik's other projects; and any pass that has not merged before `BASE`.
- Checked before the freeze, on 2026-12-28, in a cloud thread, over a full clone of `main` at `1ca749e` and GitHub's answers on pull requests 1 to 90. Each count is from one run of a throwaway script, and the pass counts again. Spike 8's results, pull request 91, were open then. If they merge before this handoff does, they are part of the record, and the counts grow by them:
  - `docs/handoffs/` holds 38 handoffs and 36 reports beside the template, with 31,558 and 20,780 lines. About 11,984 of the handoffs' lines stand under an Appendix heading, in 33 handoffs.
  - All 36 reports have a Deviations heading, with 160 numbered deviations under them.
  - `docs/rulings/` holds seven files with 431 list entries. 85 lines say "the option Claude recommended", and 37 say "ruled by its freeze". About 36 entries stand under a line that says they were ruled by the merge of a pull request that held no handoff: a pin move, the charter, a chapter's model.
  - `docs/open-items.md` holds 86 items in three groups: 55 in a list, and 16 and 15 in two tables.
  - `docs/retros/` holds six retrospectives. Each has "What it cost". Together they have 17 lines under "Watch next" and 23 under "What slipped".
  - The skills logs hold about 300 rows.
  - `expert-review` has four cases in the repo. The results of its runs are not in the repo: `.claude/skills/expert-review/evals/.gitignore` leaves `results/` out, and that folder is only in Erik's clone. By the drafting thread's count it holds 15 folders, from 2026-12-24 and 2026-12-25. So what the pass takes from it goes into a table file, and the program doesn't read the folder, or its lines would differ in any other clone.
  - The repo has no `scripts/` folder.
  - **No look-over's verdict is kept as such.** None of the 90 merged pull requests has a comment or a review. That is a result, and no reason to stop. No file under `docs/` is kept for one either. What a look-over found shows in other places: 23 commits on the pull requests name a look-over, and so do 22 of the 91 commit messages on `main` and 16 of the pull requests' bodies. One that found nothing often leaves no trace.
- Changed after that trial, on Erik's yes on a card: `pulls.json` also holds each pull request's commits, measure 4 reads the commits in place of the comments and reviews, and measure 3 knows a ruling made by the merge of another pull request.
- Tried before the freeze, by the same thread, to see whether the measures can be made: the times of measure 2 for every pass, the lines of measure 5 for the handoffs, how each ruling of measure 3 was made, and by hand measure 1 for the look-over and measure 4 for two faults of box 6's pass 1. Not tried: the four kinds of ruling, what became of each loose end, and the whole of any table that has to be judged.
- Traps in the clock, found in that trial:
  - A squash merge leaves none of a pass's own commits on `main`, and the branches are deleted. GitHub still has them, 310 on the 90 pull requests, at `pulls/<number>/commits`.
  - Pull request 49 holds two passes, box 2's 6 and 8, so pass 8's first commit is not the first one there. Box 1's pass 1 was frozen by a commit on `main` without a pull request. Box 1's pass 4 has two handoffs, and ran from the revised one.
  - A pull request opens before its pass is done. In 26 of the 34 that have a commit for the report, that commit came after the opening, in the later boxes by 3 to 5 minutes.
- A trap in the program: `dotnet run` on a single `.cs` file fetches a package from NuGet the first time, though the file names none, since it is set up to compile ahead of time. With `#:property PublishAot=false` as its first line it built and ran in the SDK's container without any network.
- A trap: the handoffs and the reports are some 52,000 lines together, more than one thread can read in full. Count with the program, and read in full only what a row needs.
- Skills run while drafting: `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud, and this handoff holds no code for them to check.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-28 20:07 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |

- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name. No pin, no project in the solution, nothing under `src/` or `tests/`, nothing in another spike's folder, no CI workflow, no skill file, no `.claude/` folder, no `scripts/` folder, and no change to `AGENTS.md`, `README.md`, the template, the glossary, the state page, the open items, the cut list, the rulings or the retrospectives.
- Run no eval. Each run of `claude plugin eval` is a model call on Erik's plan. Read the results that are kept. If a measure seems to need a run, stop and ask.
- Skills: this pass writes no Critter Stack code, so it runs no JasperFx AI skill and opens none. It counts their runs from the skills logs, by name and by what they changed.
- **This repo is public, and those skills are a paid product.** So the report, the findings, the table files, the commit messages and the pull request name a skill and never say what it advises, lacks or gets wrong. The logs say "Kept privately", and this pass leaves it there.
- GitHub is read, and nothing more. The pass posts no comment, opens no issue, and changes no pull request but its own. If `gh` cannot read the pull requests' commits, stop: measures 2 and 4 rest on them.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or a measure cannot be made as written, stop. Do not change the question to fit. A count that differs from this handoff's Context, or from a retrospective, is a result and not a stop: check it, and find out why. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.

---

## Report skeleton

The pass writes `docs/handoffs/spike-9-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Spike 9 — report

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
