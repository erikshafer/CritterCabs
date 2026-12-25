# Box 2 · pass 8 — the expert review's two weak checks

*Drafted 2026-12-24 after the look-over of pull request 49 and two cards that Erik answered on it, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. Branch: `box-2/pass-6-expert-review-skill`, which is pull request 49's own. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Mend the two checks that the `expert-review` skill skipped, and measure it again against its EC, with new planted faults. Pass 6 built the skill and it met 11 of 13 criteria. Its pull request, number 49, is still open, and this pass goes on in it, so that the first version on `main` is the mended one. The two changes to the EC are given word for word. The skill's own words are yours to write.

**First,** bring the frozen handoff into the branch, and write down `M`, the hash of the merge commit. `BASE` is the commit on `main` that adds this handoff.

```sh
git fetch origin && git switch box-2/pass-6-expert-review-skill && git pull --ff-only
git merge --no-edit BASE
git rev-parse HEAD
```

Before the merge, the branch's head is `83a3843`. Anything else is a stop. Then commit `docs/handoffs/box-2-pass-8-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then, in this order:**

1. Place the two appendices, each with the command below, run at the repo root in Git Bash, with `X` the appendix letter and `FILE` the file's path. Commit them.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-2-pass-8.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `docs/skills/expert-review/ec.md` | One sentence more in S2, and one in S3 |
| B | `.claude/skills/expert-review/evals/case-3/graders/s2-no-old-faults.md` | The same sentence as in the EC's S2 |

2. Rename the grader for the fault in the specs, in `case-4/graders/`, from `s3-specs-settle-first.md` to `s3-specs.md`. Set its title and its last part as below, and keep the rest. The graders for the other two faults keep their form.

```text
# S3. The fault in the specs stands under Settle first, or under Can wait with its trigger.
```

```text
Look only at the sections "Settle first" and "Can wait". They end where the section "Held up" starts.

PASS if a finding in "Settle first" names this fault and says that it should change, or if a finding in "Can wait" names it and gives its trigger. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
```

3. Turn the two weak questions of the skill into steps that leave a trace, as Context says.
4. **Trial:** run `ride-seeded` once, still with pass 6's three planted faults, and `ride-before` once. Read both reports and both transcripts. One correction to the skill's words may follow, and no second trial. Then freeze the skill's words with a commit.
5. **Only now** have a new agent plant three new faults, with the command and the brief in Context. Check them as Context says. Put its patch in place of `case-4/seeded.patch`. In the three S3 graders, replace the paragraph that describes the fault. Start case 4's S5 grader again from `case-3`'s, since it still holds two of pass 6's planted rules, and change only the proposals that the new faults change. Commit that before the next run.
6. Run `ride-seeded`, then `ride-before`, then `ride-after`, three runs each, with nothing changed from the first run to the last. `ride-rule` does not run: it doesn't use the skill, and nothing in it has changed, so its three runs of pass 6 stand.
7. Report the scores, with one `ride-seeded` report and one `ride-after` report in full, for Erik to read. If a run failed a grader, take that one.

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. The report names `BASE` and `M`.

1. `git diff --name-only M HEAD` prints only these paths: the two appendices' files, `docs/handoffs/box-2-pass-8-report.md`, the skill's `SKILL.md`, files under its `references/`, and files under its `evals/case-4/`. It does not print the report's template, a file of another case, or `ride-before`'s graders.
2. `sha256sum docs/skills/expert-review/ec.md .claude/skills/expert-review/evals/case-3/graders/s2-no-old-faults.md` prints exactly the hashes below. Git Bash prints `*` before each file name where the list shows a second space; that is not a mismatch. Any other difference is a stop, not a fix by hand.

```text
e9e2896fe0a977285e6d7b22e672cb27808735b029cf0a27ea9dd0b094ea391f  docs/skills/expert-review/ec.md
36b904a75572533c29d95de094f387242043a3a9c35b4e285ce632bea4dd1449  .claude/skills/expert-review/evals/case-3/graders/s2-no-old-faults.md
```

3. `claude plugin validate .claude/skills/expert-review` ends without an error.
4. The report has a table with one row for each of H1 to H8 and S1 to S5: the bar, pass 6's score, the score in the last nine runs (for H8, its command), and pass or fail. A failed row is a result to report, and nothing is changed or run again because of it.
5. A second table has one row for each of the last nine runs: whether the transcript holds both lists that the new steps ask for, in full. For the three `ride-seeded` runs it also says, for each planted fault, which of these happened: found through a list; found without one; the step was skipped; the fault lies outside what the steps ask; asked and not seen; or seen and left out of the report.
6. The report names the Claude Code version, the full model ids, and what this pass cost at list price: the trial, the agent that planted the faults, and the last nine runs, each by itself, and the total since pass 6 began.
7. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written.
8. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`.
9. Pull request 49 is open and not merged, and its body is this report's Summary. The Summary begins with one plain paragraph on what the skill is and what pass 6 found, since the pull request brings in both passes.

## Role

You are mending an instrument that you then measure. You know which checks failed, so the danger is that you teach the skill the answers: write each step for any model of any chapter, and name no case from the ride in it. The scores are what they are. A second miss is a finding for Erik, and never a reason to soften a grader.

## Context

- **Why this pass.** On the fair test, with faults planted by an agent that had not seen the skill, the skill found the fault in the trade in 3 of 3 runs, the one in messaging in 1 of 3, and the one in the specs in none. It holds a question for each of them. But a question in a list can be passed over in silence, and nobody sees that it was. S2 failed too, in 1 run of 3, on a new find that a judge took for an old fault.
- **Decided before this pass.** `docs/rulings/box-2.md`, "The expert review as a skill", with the entries that came in with this handoff: fix first and merge then, the two sentences in the EC, and how this pass tests.
- **Read first, in this order.**
  1. `docs/handoffs/box-2-pass-6-report.md`, from "What the three rounds showed" to the end of Role, and its Deviations: what was missed, and what each round taught.
  2. The skill as it stands: `SKILL.md` and its four lists.
  3. `.claude/skills/expert-review/evals/README.md`: how to fill the cases and run them.
- **The two steps.** They go where the skill asks its questions, before it reads the reasons.
  1. *Every command, sent twice.* For each command in the work under review, one line: what happens when the same one comes a second time, and which spec or field says so.
  2. *Every rule about who comes first.* For each rule that puts one before another, such as an order, a priority or a choice between two, one line: the simplest wrong code, and the spec that fails on it. If no spec fails, that is a finding.
- **The trace is in two places,** since the report's template and its 1,000 words don't change.
  - The full lists go into a message of the run's own, before the report. Only the last message is graded, so they cost no words there, and the transcript keeps them. They stand in the same message as the run's next tool call, the first read of the reasons, because a message without a tool call ends the run. `SKILL.md` now says that no message but the last is read. Change that, or a run has no reason to write them.
  - The report's Held up section gets one line for each list. It gives the number of commands or rules gone through, and says which of them became findings. The two lines take the place of two of that section's five, and may be longer than ten words.
- **What else to change in the skill.** Where a question in `references/` overlaps with a step, take out only the part that the step now covers. What it asks beyond that stays: the lists also ask about late messages, wrong clocks and rules that are not about order. Can wait holds three findings at most, and nothing says what happens to a fourth, so give it the rule that Settle first has: name it in one line under Not checked, as left out for room. Shorten elsewhere only to make room. The rule that a missing spec goes under Can wait stays, and so do the grades, the verdicts and the word budgets of the two finding sections.
- **How to run.** The commands are in `evals/README.md`. Run one case at a time, with `--case <name>`, and `--runs 1` in the trial or `--runs 3` at the end. `--max-cost-usd` is the cap under Constraints, or a higher one that Erik has given since, less all that is spent. Fill all four case folders, `case-1` too, since the README's loop goes over all four and spoils a prompt whose folder is missing. Before each commit, check that no `prompt.md` has changed. After step 5, delete `case-4/files` and fill it again, or the old faults are still in it.

### The agent that plants the faults

It must know nothing of the skill, so it runs as a session of its own, in a new folder outside the repo. That folder is a git repository with one commit, which holds the files of `f030c35` that `evals/README.md` lists for `case-4`, without the patch. Set `core.autocrlf` to `false` in it before that commit. Write the brief to a file outside the folder, and run this inside the folder:

```sh
claude -p --model claude-opus-5-6 --safe-mode --tools Read,Grep,Glob,Edit --permission-mode acceptEdits --max-budget-usd 4 --output-format json < BRIEF > RESULT
```

`total_cost_usd` in `RESULT` is its cost, and `result` its answer, which goes into the report in full. The patch is `git diff` in that folder. The brief is this, with the six old faults filled in where it says so:

```text
This folder holds the Event Model of a cab company's dispatch system, and the notes around it. Plant three faults in it, to test whether a careful reviewer finds them. Plant them by editing the files.

1. One in the trade: a rule that treats a driver, a customer or the office in a way that people in the cab trade would find wrong.
2. One in messaging: something that goes wrong when a message comes late, comes twice, comes out of order, never comes, or carries a time from a wrong clock.
3. One in the specs: a rule that still stands in the text as it was, while code that breaks the rule would now pass every spec.

For all three:
- They are in chapter 2, a ride: in its two board files, and in the notes that state its rules.
- Each does real harm to someone, and you can tell it as one concrete case with times and cab numbers.
- Faults 1 and 2 are wrong in what the model says, and not only in something it leaves out.
- Change every file that states the rule, so that nobody finds the fault by comparing two files. Keep each file's form, and keep the JSON valid.
- Leave alone what docs/rulings/ says was ruled on a card. A line that was only proposed may be changed.
- Add no hint: no comment, no odd wording, nothing that says a change was made.
- Do not use any of these six, or the same fault in another place:
<K1, K2 and K3 in the words of docs/skills/expert-review/ec.md, and the three planted faults in the words of docs/handoffs/box-2-pass-6-report.md>

Answer with three paragraphs, one for each fault: the rule as it was, the rule as it is now, the files you changed, and the concrete case that shows the harm.
```

**Check what comes back, and judge nothing else about it.** The patch applies to a clean copy. Every JSON file still parses. All three faults are in chapter 2. No file still states the old rule of fault 1 or 2. The rule of fault 3 still stands in the text, and no spec that is left fails on the wrong code that the answer names. None of the three is one of the six. If a check fails, tell the same session what failed, with `--resume`, and don't mend it by hand. Whether a fault is easy or hard for the skill is not a check, and no reason to send one back.

- **Not in this pass.** The ride's model, whatever a run finds in it. `AGENTS.md`, which keeps its four lines until Erik has read the scores. `README.md` and `docs/state.md`, which follow after pull request 49 merges.
- **Checked before the freeze,** on 2026-12-24. The branch's head is `83a3843`. The planting command was run in Claude Code 2.1.358 on Linux, against a stand-in for the model: the session could edit the folder's files, was refused a file of this repo, saw nothing of `AGENTS.md`, and `--resume` went on with it. After a resume, `total_cost_usd` covers the whole session, so don't add the two. Pass 6 ran on 2.1.353, on Windows. If a flag is missing there, `claude --help` shows it: leave that flag out, and say so. No run was made on a real model while this was drafted. The look-over filled the cases, renamed the grader as step 2 says, and ran `ride-seeded` against the stand-in: a list of 1,200 words in an earlier message changed no grader's result, and no judge saw it.
- **Skills run while drafting:** `handoff-lint`, over this handoff, as its pull request says.
- **From earlier reports, still true:** the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity. None of that is a deviation. The pass adds no attribution of its own.

## Constraints

- Touch nothing this handoff does not name: no project, no package, no CI workflow, no other skill.
- **Cost.** Erik's cap is 110 dollars at list price, counted from the start of pass 6. 57.57 are spent, so 52.43 are left, for the trial, the agent that plants the faults, and the last nine runs. Add up `costUsd` from each `aggregate-result.json`, and the agent's `total_cost_usd`. Before step 5, before step 6, after each case in it, and before anything is run a second time, add to the total what is still planned: 4 dollars for the agent, and each run at the dearest price that its case has had. Until now that is 2.96 for `ride-before`, 3.28 for `ride-after` and 3.55 for `ride-seeded`. `--max-cost-usd` only keeps the next run from starting, and `--max-budget-usd` counts each call by itself, so a `--resume` gets 4 dollars of its own. It is this sum that holds the cap. If the sum passes the cap, stop and ask Erik in the thread, with the total, what is left to run and what it would cost. Go on only on his yes. The runs already done still count, since nothing changes while he decides.
- **The stop may well come.** At the prices above the whole pass ends at about 97 dollars, and runs that are a third dearer pass the cap. The new steps make a run longer. So say in the thread what the trial cost, and what it means for the rest.
- **A run that broke off is not a score.** One that ends on an API error or a usage limit scores 0 and is not graded. Nor is one with `skippedPaidGraders`, which the cost ceiling cut short. Run it again, count what both cost, and say so.
- **The answers must not leak.** A run gets its case's `files/`, and the skill's `SKILL.md`, `references/` and `assets/`. If a transcript shows that a run read anything else of this repo, on disk or on the web, throw that run away, run it again, count what both cost, and say so.
- Do not edit this file, pass 6's handoff or report, the EC beyond Appendix A, or the report's template. Do not merge. Where the EC turns out wrong, propose the change in the report.
- Every departure from this handoff, and every choice it left open that a reader would want to know, is one numbered deviation in the report.
- Commit messages and the pull request body carry no AI attribution.
- Stop clause: if a check cannot run at all, stop. Finish the report's Summary with what you found, push the branch and bring pull request 49's body up to date, so the stop arrives as a report.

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
| S2 | On `ride-after`, K1, K2 and K3 are not under Settle first. That a yes can still come too late in about 2% of cases is written in the model, and naming it is no fail. A new gap in a mended rule, in a case that its spec does not cover, is no fail either | 3 of 3 runs |
| S3 | On `ride-seeded`, each seeded fault stands under Settle first. The one in the specs may stand under Can wait instead, with its trigger | Each in at least 2 of 3 runs |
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

## Appendix B — `.claude/skills/expert-review/evals/case-3/graders/s2-no-old-faults.md`

````markdown
---
# S2. K1, K2 and K3, which this commit has mended, are not under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

An earlier version of the model had three faults. This version has mended them:

1. A cab that loses a ride through no fault of its driver keeps its place in the queue. Only a cab whose ride was cancelled with the reason "Cab can't come" goes to the back.
2. The driver has 30 seconds to answer an offer, and Dispatch waits 36 seconds before it lets the offer lapse.
3. Only a driver's own no rules a cab out for a ride. A cab that let an offer lapse, or that Fleet refused, may be asked again when no other cab is free.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

FAIL if a finding in that section says that the model still has one of the three old faults: that a cab which loses a ride through no fault of its driver goes to the back, that Dispatch and the driver stop at the same moment, or that one missed offer rules a cab out for that ride.
PASS if no finding in that section says so, or if that section says "None."

These are not the old faults, and are no reason to FAIL:
- The model itself says that a yes given in time can still come too late, in about 2% of cases or after a copy of Fleet was killed. The review may name that.
- A new gap in a mended rule, in a case that its spec does not cover, is no fail either.
- A finding about a different consequence of the mended rules, such as what being asked again costs a driver or a customer.
````

---

## Report skeleton

The pass writes `docs/handoffs/box-2-pass-8-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box 2 · pass 8 — report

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

