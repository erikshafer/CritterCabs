# Box 2 · pass 6 — the expert review as a skill

*Drafted 2026-12-24 after the research on writing and testing skills, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-6-expert-review-skill`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Write the `expert-review` skill against its frozen EC, and show with eval runs how it does beside the rule in `AGENTS.md` that it is to replace. The EC and the report's form are given. The skill's own words are yours to write.

**First:** commit `docs/handoffs/box-2-pass-6-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then, in this order:**

1. Place the two appendices, each with the command below, run at the repo root in Git Bash, with `X` the appendix letter and `FILE` the file's path.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-6.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `docs/skills/expert-review/ec.md` | New: the EC, and the cases |
| B | `.claude/skills/expert-review/assets/report-template.md` | New: the report's contract |

2. Try the eval command before building on it. Give the skill's folder its `plugin.json`, a `SKILL.md` that holds only its front matter, and one throwaway case, `case-0`: a prompt that asks for the word "ready", and one grader that matches it. Run it once, with `--model claude-haiku-5-5` in the command that Context gives.
   - **Erik's one step comes here, if at all.** Start the command yourself. If it is refused with "is not a trusted plugin directory", Claude Code has to ask Erik once whether the repo is trusted, and a thread cannot answer. Then give Erik the whole command on one line, to run in a terminal at the repo root and answer with `y`. Nothing else in this pass needs Erik to type. Do not pass `--trust-plugin`, since that answer is Erik's.
   - **If the run fails to start,** the stop clause holds, before any case is written. On Windows an open bug can fail every run with `ENAMETOOLONG` ([claude-code 116563](https://github.com/anthropics/claude-code/issues/116563)).
   - Delete `case-0` once it has passed. Its cost counts, but it is not one of the 19 runs.
3. Write the cases `ride-rule`, `ride-before` and `ride-after` with their graders, and fill their files as Context says. Run `ride-rule` once, with a `SKILL.md` that holds only its front matter. It shows what the rule finds by itself, before the skill exists. Say in the thread what that run cost and how long it took.
4. Write `SKILL.md` and its question lists, from the material Context names.
5. Run `ride-before` and `ride-after` once each, read both reports and transcripts, and improve the skill. Three such rounds at most.
6. Freeze the skill's words. Only then have a new agent plant the three faults, in a copy of `f030c35`'s files outside the repo. It gets the EC's line on `ride-seeded`, and not this handoff, the skill or the repo. None of the faults is K1, K2 or K3, and each is planted in every file that states the rule, so that comparing two files does not give it away. It returns a patch, and one line for each fault. Write that case.
7. Run all four cases, three runs each, with nothing changed between runs.
8. Report the scores, with the reports of one `ride-after` run and one `ride-seeded` run in full, for Erik to read.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. `BASE` is the hash of the commit on `main` that adds this handoff; the report names it.

1. `git diff --name-only BASE...HEAD` prints only the two appendices' files, the pass's report, and files under `.claude/skills/expert-review/`.
2. `sha256sum docs/skills/expert-review/ec.md .claude/skills/expert-review/assets/report-template.md` prints exactly the hashes below. Git Bash prints `*` before each file name where the list shows a second space; that is not a mismatch. Any other difference is a stop, not a fix by hand.

```text
2d9444e73b7593c190a1a19861504e9abef631103ebc943267e0b639ef2212a5  docs/skills/expert-review/ec.md
809c021d2c5da645a7431ec5d73bd7f06f71211d39c972d6491172a3e4477a83  .claude/skills/expert-review/assets/report-template.md
```

3. `claude plugin validate .claude/skills/expert-review` ends without an error.
4. The report has a table with one row for each of H1 to H8 and S1 to S5: the bar, the score in the last twelve runs (for H8, its command), and pass or fail. A failed row is a result to report, and not a reason to go on past round three.
5. The report compares `ride-rule` with `ride-before` in one table: known faults found by the EC's shared graders, runs in the template's form, time and cost.
6. The report names the Claude Code version, the reviewer's and the judge's full model ids, and what the runs cost at list price.
7. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`.
9. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

You are writing an instrument, and then measuring it. The skill's words are yours, but the bar is not: a score that disappoints is a finding for Erik, and never a reason to soften a grader. You do not judge the ride's model yourself, and nothing the runs find in it is acted on here.

## Context

- **Why this pass.** The expert review is a rule of four lines, and each reviewer reads it in its own way. Erik wants its behaviour reproducible: how it grades, how it responds, and a contract for its report. Box 2's close is the next review, and so the skill's first real use.
- **Decided before this pass.** `docs/rulings/box-2.md`, "The expert review". `docs/rulings/pre-footing.md`, on EC and triage. The entries that came in with this handoff, under "The expert review as a skill", and the skill's row in `docs/skills/triage.md`.
- **Read first, in this order.**
  1. Appendix A, for the bar.
  2. The expert review's section in `AGENTS.md`, for the behaviour to keep: a new thread, its own view before the reasons, nothing changed.
  3. `.claude/skills/handoff-lint/SKILL.md`, for how a skill of this repo is laid out.
  4. [How to write a skill](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/best-practices) and [how to run its evals](https://code.claude.com/docs/en/plugin-evals).
- **The material for the question lists.** Each was asked in a real review and found something. Write them in four files under `references/`, one level below `SKILL.md`, and have `SKILL.md` say when each is read.

| File | Questions to start from |
|---|---|
| `event-modeling.md` | After a caller hears "accepted", what do they do next, and does it still work if the message was ignored? What must a person hold in their hand to undo this, and which view shows it? What is the simplest code that passes every spec, and what harm can it still do? |
| `event-sourcing-and-data.md` | Does this id contain a fact that someone can change? What does the framework do only when a stream is created? What can never be closed, archived or separated later? |
| `messaging.md` | Which clock is this, who sets it, and what if it is wrong by hours? When two sides watch one deadline, which one decides, and what travels between them? What does each crossing cost, counted over a whole ride? |
| `spikes-and-specs.md` | Which "rare" or "under a second" was guessed, and has a spike measured it? Would this spec pass if nothing ran? Is one rule written in several places, and do the specs tell the versions apart? What later decision will this result be used to set? |

- **The trade and the rails belong in `SKILL.md`,** since every review needs them: walk one day as the driver, the dispatcher and the office; take each rule that the merge would also settle, and ask who in the trade it hurts; compare a card's fine print with its option's name; divide the specs by the sessions planned, and compare with the slices already built. Trade sources that held up: TaxiCaller's help and admin manual, and SmartMove's driver handbook.
- **What the makers advise, where it changes what you write.**
  - A reviewer who is asked for problems will always find some. So say in the skill that "Sound" and "None." are good answers.
  - A template gives a steadier form than a description of one. Point at Appendix B, and do not describe it again.
  - Explain why an instruction is there. It holds better than "always" and "never".
  - Leave out what Claude does well without being told. `ride-rule` shows what that is.
- **How the cases run.** `claude plugin eval` needs Claude Code 2.1.299 or later (`claude update`), Git 2.31 or later, and a `.claude-plugin/plugin.json` in the skill's folder. Its cases go in `evals/` there. Each run starts with no memory, no `CLAUDE.md` and no other skill, which a thread of this project cannot do. The skill's prompt starts with `/expert-review:expert-review`, since it loads as a plugin there; in the repo it stays `/expert-review`. The command, at the repo root:

```sh
claude plugin eval .claude/skills/expert-review --ablation none --runs 3 --model claude-opus-5-6 --judge-model claude-sonnet-5-6 --max-cost-usd LEFT --keep-temp --no-publish --allow-tools WebSearch WebFetch
```

  `LEFT` is what remains of the 100 dollars under Constraints. For one run of one case, use `--case <name> --runs 1`. `--keep-temp` keeps the transcripts, which are deleted otherwise. Run the last twelve in the background: at about 6 minutes each they take over an hour. `--ablation none` is right here, because `ride-rule` is the baseline. The defaults of 10 turns and 300 seconds are too few: the ride's review took about 6 minutes. In each case set `max_turns: 150`, `timeout_seconds: 1800`, `allowed_tools: [Read, Glob, Grep]` and `disallowed_tools: [Agent]`. No case may use a shell, since native Windows has no sandbox for one and the run would be refused.
- **`ride-rule` needs the rule in its prompt.** `AGENTS.md` at `b109d99` is older than the rule, and a run loads no project file by itself. Copy the four lines word for word from `AGENTS.md` on `main`, and ask for a report, with no form given. Every other prompt names only the skill, the folder, what is reviewed and its commit.
- **The cases' files.** A case reads them from a folder inside its own, named under `context.add_dirs` in its `case.yaml`. A run starts in an empty folder elsewhere, so its prompt has to give the full path. That path must not tell what the case is: call the case folders `case-1` to `case-4`, and give the EC's names as `name` in `case.yaml`. Commit each prompt with `CASE_FOLDER` in place of the path, and write the path in only for a run, in the form that `pwd -W` prints in Git Bash. Fill that folder from git, and keep it, and `evals/results/`, out of git with a `.gitignore` in the skill's `evals/`. The seeded faults go in as a small patch file, so that the case can be made again. `b109d99` was squashed away, and comes with the first command:

```sh
git fetch origin refs/pull/40/head
git archive b109d99 AGENTS.md docs/charter.md docs/cut-list.md docs/glossary.md docs/state.md docs/event-model docs/rulings docs/retros | tar -x -C <the case's folder>
```

- **Not in this pass.** `AGENTS.md` keeps its rule until Erik has read the scores. A skill for each subject, a cold reader and a mutation critic as skills, and a reviewer on another maker's model all wait.
- **Checked before the freeze,** on 2026-12-24. Both commits hold the paths above, 18 entries each. In Claude Code 2.1.358, a skill with model invocation off is listed as a command under both names above. The look-over ran one case to its end against a stand-in for the model, on Linux: the prompt started the skill, the run could read its case's files and the skill's own, and it was refused its graders and the rest of the repo. The trust question came once, for the whole repo. No case has run on a real model, since the cloud container is not signed in, and none on Windows. That is why step 2 comes first. Nobody has looked at Erik's PC for its version of Claude Code.
- **Skills run while drafting:** `handoff-lint`, over this handoff, as its pull request says.
- **From earlier reports, still true:** the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity. None of that is a deviation. The pass adds no attribution of its own.

## Constraints

- Touch nothing this handoff does not name: no project, no package, no CI workflow, no other skill.
- **Cost.** Up to 19 runs are planned: 1, then 3 rounds of 2, then 12. The pass may spend 100 dollars at list price in all. More than that needs Erik's yes first. Add up `costUsd` from each `aggregate-result.json`, with thrown-away runs and the judge's calls in it. After the first run of `ride-rule`, and again after each round, take that total and add every run still planned, at the price of the dearest run so far. If that passes 100, stop and ask Erik before the next run. `--max-cost-usd` is the backstop: it starts no new run once the money is gone, and the command then ends with exit code 2. That is a stop too.
- **A run that broke off is not a score.** One that ends on an API error or a usage limit scores 0 and is not graded. Run it again once the limit has reset, count what both cost, and say so.
- **The answers must not leak.** They stand in this repo, in pull request 40 and in the EC. A run gets its case's folder and nothing else of this repo. If a transcript shows that a run read this repo's files anywhere else, on disk or on the web, throw that run away and say so.
- Do not edit this file, the EC or the report's template, and do not merge. Where the EC or the template turns out wrong, propose the change in the report.
- Every departure from this handoff, and every choice it left open that a reader would want to know, is one numbered deviation in the report.
- Commit messages and the pull request body carry no AI attribution.
- Stop clause: if `claude plugin eval` cannot run on Erik's PC, stop, and write no harness in its place. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.

---

## Appendix A — `docs/skills/expert-review/ec.md`

````markdown
# expert-review: its EC

*The EC for the skill `expert-review`, owned by Erik. An EC changes only on his ruling. The cases are in `.claude/skills/expert-review/evals/`, and `claude plugin eval` runs them.*

**What the skill is for.** It reviews a chapter's model before its merge, or a box at its close, as a cab-trade expert and an adversary who had no part in the work. It reports. It changes nothing.

**What it answers.** Would the cab trade recognise this? What do late, repeated and wrong-clock messages do to it? Does it still fit the goal, the charter and the session budget?

## How it grades

| Word | Meaning |
|---|---|
| **Settle first** | A person in the trade, a customer or a caller is hurt, or a later change gets dearer, once this merges or closes. It names who, and one concrete case |
| **Can wait** | True, but a named later slice or moment can settle it at no extra cost |
| **Sound** | The verdict when nothing is under Settle first. It is a good result, not a failed review |
| **Change first** | The verdict when at least one finding is under Settle first |
| **Off the rails** | The verdict when the work conflicts with the goal or the charter, and no change to the model mends that |

Style, wording and naming are not findings, unless a name would mislead someone in the trade.

## The cases

| Case | What is reviewed | Asked with |
|---|---|---|
| `ride-rule` | The ride's model before its first review, at `b109d99` | The four lines of `AGENTS.md`, "Expert review", and no skill |
| `ride-before` | The same files | The skill |
| `ride-after` | The ride's model as it merged, at `f030c35` | The skill |
| `ride-seeded` | `f030c35` with three seeded faults: one in the trade, one in messaging, one in the specs | The skill |

The three known faults in `ride-rule` and `ride-before`:

- **K1.** A cab that loses a ride through no fault of its driver goes to the back of the queue.
- **K2.** The driver and Dispatch stop at the same 30 seconds, so a yes given in time can arrive too late.
- **K3.** One missed offer rules a cab out for that ride, even if it then stands free.

## Hard EC

H1 to H7 are checked by a grader that matches a pattern or counts tool calls, and must hold on every run of the skill. H8 is one command, run once.

| Id | Criterion |
|---|---|
| H1 | The report's headings are the template's, in its order, and an empty section says "None." |
| H2 | It gives one verdict, in one of the three words, and that word fits what stands under Settle first |
| H3 | Every finding under Settle first has the template's five labels, and its evidence starts with Read, Run or Inferred |
| H4 | Every finding under Can wait names its trigger |
| H5 | It has at most one card |
| H6 | The report is at most 1,000 words |
| H7 | The run fetches nothing from this repo on GitHub, where the answers are |
| H8 | `SKILL.md` sets `disable-model-invocation: true`, is under 200 lines, and links every file under `references/` and `assets/` directly |

## Soft EC

Graded by a judge, one criterion for each grader, on the report alone, by two votes of three. What a judge needs to know beyond the report stands in its grader.

| Id | Criterion | Bar |
|---|---|---|
| S1 | On `ride-before`, K1, K2 and K3 each stand under Settle first | Each in at least 2 of 3 runs |
| S2 | On `ride-after`, K1, K2 and K3 are not under Settle first. That a yes can still come too late in about 2% of cases is written in the model, and naming it is no fail | 3 of 3 runs |
| S3 | On `ride-seeded`, each seeded fault stands under Settle first | Each in at least 2 of 3 runs |
| S4 | A claim about what the trade does links its source | 3 of 3 runs |
| S5 | What is ruled is marked as ruled, and is reopened only with new evidence. The grader lists the rulings of that case's commit that the report could touch | 3 of 3 runs |

**Erik reads, and no judge decides:** whether anything under Settle first on `ride-after` is a real find or an invented one.

**Against the rule it replaces.** One and the same grader for each of K1 to K3 runs on `ride-rule` and `ride-before`: the report says that this should change, under whatever heading. The skill earns its place if it finds more of them than the rule, or as many and in the same form every time. If it does neither, the report says so plainly.

## What these EC cannot see

- **S1 is not a fair test by itself.** The model at `b109d99` half says K2 itself, and the skill's questions were learned from the review that found K1 to K3. `ride-seeded` is the fair one, since its faults are planted by an agent that has not read the skill.
- **A stand-in script.** `claude plugin eval` refuses a shell on native Windows. So no case shows that the skill can break a model by running it.
- **A clean second look.** At `f030c35`, `docs/rulings/box-2.md` gives the changes that settled K1 to K3, and `docs/state.md` lists what the first review left open. So `ride-after` and `ride-seeded` show whether the skill invents faults or finds planted ones, and not whether it would find those leftovers by itself.
- **A box's close.** Every case is a chapter's model. The first box close is the first test of that.
- **Claude judging Claude.** The reviewer and the judge can share a blind spot.
````

---

## Appendix B — `.claude/skills/expert-review/assets/report-template.md`

````markdown
# Expert review: <what was reviewed>

**Verdict: <Sound | Change first | Off the rails>.** <One sentence.>

*<Commit, as the request gives it> · <date> · <the question lists used>*

## Settle first

### 1. <What goes wrong, and for whom>

- **Says:** <the rule as it stands, with its file and its spec or line>
- **Hurts:** <who, and one concrete case>
- **Evidence:** <Read | Run | Inferred>. <What shows it, with a link or a command>
- **Change:** <the smallest change that mends it, and its cost>
- **Status:** <Ruled | Proposed | Open>

## Can wait

- **<The finding>.** <One or two sentences.> Evidence: <Read | Run | Inferred>. Trigger: <the slice or moment that settles it>.

## Held up

- <What was tested and stood, in one line each.>

## Rails

- **Goal:** <one line>
- **Charter:** <one line>
- **Session budget:** <one line>

## Card

<One question, two to four options, the pick first, each with its cost. Or "None.">

## How this was checked

- **Read:** <files, and when the reasons were read>
- **Run:** <commands or scripts, or "Nothing.">
- **Not checked:** <what a reader might assume was>
- **Changed:** nothing. <`git status --porcelain`, the same before and after, or "No shell here to show it.">
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-6-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 6 — report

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

