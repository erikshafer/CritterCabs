# Look-over skill — the look-over as a skill, with a verdict that is kept

*Drafted 2026-12-28 in a cloud thread, after Erik's rulings on who says yes and his pick on a card, and frozen when it merges to `main` on Erik's yes. Not edited after that; a revised handoff is a new file. It belongs to no box, so its name has none. Branch: `look-over-skill/the-skill`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

Write the `look-over` skill against its EC, and show with runs how it does beside the two sentences in the glossary that it is to replace. The EC, the verdict's form and the script that checks a merge are given word for word. The skill's own words are yours to write.

**First:** commit `docs/handoffs/look-over-skill-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then, in this order:**

1. **Place the three appendices,** each with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path. Then add the lines under "The lines in `AGENTS.md`", and commit.

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/look-over-skill.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `docs/skills/look-over/ec.md` | New: the EC, and the cases |
| B | `.claude/skills/look-over/assets/verdict-template.md` | New: the form of a kept verdict |
| C | `.claude/skills/look-over/scripts/may-merge.cs` | New: whether a pull request may merge on its verdict alone, as far as a program can see |

2. **Try both ways of running a case before building on them,** with the model `claude-haiku-5-5`. Give the skill's folder its `.claude-plugin/plugin.json`, and a `SKILL.md` that holds its front matter and one line that asks for the word "ready".
   - *Reading:* one throwaway case, `case-0`, with one grader that matches the word, by the first command under Context.
   - *Running:* the second command under Context, in a throwaway folder outside the repo. Its prompt starts the skill, and then asks for the output of `docker version` and `dotnet --version`, and for a small file in the folder. It has to say the word, give both and write the file.
   - **Erik's one step comes here, if at all.** Start the reading command yourself. If it is refused with "is not a trusted plugin directory", give Erik the whole command on one line, to run in a terminal at the repo root and answer with `y`. Do not pass `--trust-plugin`, since that answer is Erik's.
   - **If either doesn't work, stop,** before any case is written.
   - Delete `case-0` and the folder. Their cost counts, and they are not among the 21 runs.
3. **Write the cases** `known-rule`, `known` and `clean` with their graders, and `run-known` with its prompt, as Context says. Run `known-rule` once. It shows what the two sentences find by themselves. Say in the thread what it cost and how long it took.
4. **Write `SKILL.md`,** from the material under Context.
5. **Run `known` and `clean` once each,** read both verdicts and transcripts, and improve the skill. Two such rounds at most.
6. **Freeze the skill's words. Only then** have a new agent plant the faults of `seeded` and `run-seeded`, in copies of the files outside the repo. It gets the EC's lines on those two cases and what Context says on planting, and not the skill, not this handoff and not the repo. It returns a patch for each case, and for each fault one line that says who it hurts. Write those two cases.
7. **Run the four reading cases, three runs each,** with nothing changed between runs.
8. **Run `run-known` once.** Say in the thread what it cost and how long it took, and hold the runs still planned against the cap. Then run it a second time, and `run-seeded` twice, one after the other, never two at once.
9. **Report the scores,** with the kept verdict of one `clean` run, one `seeded` run and one `run-seeded` run in full, for Erik to read.

**The lines in `AGENTS.md`.** They hold from this pass's merge on. The first is a new row in the table under "Where things are", straight after the row for `docs/retros/`:

```text
| `docs/look-overs/` | The verdict of each look-over, one file for each |
```

The second is a new section, straight before `## Versions`, with one blank line after it:

```text
## Look-over

- A handoff and a pass, a spike's too, are looked over before their pull request merges, by a new thread that had no part in the work. It follows `.claude/skills/look-over/SKILL.md`, and needs no message of Erik's to run it.
- Its verdict is kept as `docs/look-overs/<pull request>.md`, on the pull request's own branch, also when it found nothing. A second look-over of the same pull request keeps its own as `<pull request>-2.md`.
- Any other pull request is looked over as before, and leaves no such file.
```

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash.

1. `git diff --name-only BASE...HEAD` prints `AGENTS.md`, `docs/handoffs/look-over-skill-report.md`, `docs/skills/look-over/ec.md` and paths under `.claude/skills/look-over/`, and nothing else.
2. `sha256sum docs/skills/look-over/ec.md .claude/skills/look-over/assets/verdict-template.md .claude/skills/look-over/scripts/may-merge.cs` prints exactly the hashes below. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.

```text
96101aa614a0a28ebdf087db00c9e29d2f96bd593ac9f6f8bcb06d7fa48a7323  docs/skills/look-over/ec.md
bac3e1b7a0f86d72068db2a374d9478c4fe2a57d5dba46af7c56929ffd9f7642  .claude/skills/look-over/assets/verdict-template.md
8c81d44b906ab9dfd9b389738499a17d1e8db84c33c1577adcc8efb49574fd35  .claude/skills/look-over/scripts/may-merge.cs
```

3. `git diff -U0 BASE...HEAD -- AGENTS.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'` prints the lines above, each with a `+` before it, one more `+` for the blank line, and no line with a `-`.
4. `claude plugin validate .claude/skills/look-over` ends without an error.
5. `dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form .claude/skills/look-over/assets/verdict-template.md` exits 2, since nothing in the form is filled in. The same command over each of the three verdicts in the report exits 0, or the report names it under H1 as a fail.
6. The report has a table with one row for each of H1 to H8 and S1 to S4: the bar, the score in the last sixteen runs (for H8, its command), and pass or fail. A failed row is a result to report, and not a reason to change the skill after step 6.
7. The report compares `known-rule` with `known` in one table: K1 found, a whole form, time and cost.
8. The report names the Claude Code version, the full model ids of the look-over and the judge, and what the runs cost at list price, each kind by itself.
9. `dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/look-over-skill.md --base BASE --against HEAD` exits 0.
10. No file that the pass commits holds a machine name or a path of Erik's PC.
11. The CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
12. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
13. A pull request is open from the branch to `main`. Its body is the report's Summary. It waits for Erik, since a skill's words are new and he reads the scores first.

## Role

You are writing an instrument, and then measuring it. The skill's words are yours, but the bar is not: a score that disappoints is a finding for Erik, and never a reason to soften a grader. You don't act on anything that the runs find in the old handoffs, all of which are merged or mended.

The skill will let some work merge without Erik. So what matters most is that it never says that something was tried when it wasn't, and that it doesn't hold sound work to look careful.

## Context

- **Why this pass.** Erik ruled that the freeze of a handoff may merge without his yes only after the look-over has a skill, a verdict that is kept, and an EC. This pass makes the three. That later step stays a ruling of its own. Until then a handoff's freeze waits for him, whatever the verdict says.
- **Decided before this pass.** "Who says yes" in `AGENTS.md`, with its five conditions, and the rulings on it in `docs/rulings/box-6.md`. A look-over's mend to a text doesn't send a pass back to Erik, and one to code, a spec or a contract does, as does one to anything that section's first list names, such as a rule or a skill's words. The entries that came in with this handoff stand in the same file, under "The look-over as a skill", and the skill's row stands in `docs/skills/triage.md`.
- **Read first, in this order.**
  1. Appendix A, for the bar, and Appendix B, for the form.
  2. "Who says yes" and "Git" in `AGENTS.md`.
  3. `.claude/skills/expert-review/`, for how a skill of this repo is laid out and how its cases run: `SKILL.md`, `evals/README.md`, `evals/.gitignore` and the graders of `case-2`.
  4. [How to write a skill](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/best-practices) and [how to run its evals](https://code.claude.com/docs/en/plugin-evals).
- **What spike 9 counted,** in its tables. Look-overs found 31 faults on the pull requests of handoffs: 16 in texts and hashes, 8 on messages that come late, twice or not at all, 5 rules that no spec holds, and 2 others. So half of them can't be seen by reading the text alone. 55 of the 91 pull requests show no trace of a look-over.
- **The material for `SKILL.md`.** Each line comes from a look-over that found something, or from a rule.
  - *Start.* Write down the commit, and look at that one to the end. If the branch needs `main`, merge it in first. Read the handoff or the diff before the pull request's own account of it, or its reasons get believed instead of tested.
  - *Carry it out as written.* Place the code from the handoff's own text and not from a copy that somebody hands over. Run `handoff-lint`, and every command under "Done when". Each check gets its row: run, with what it gave, or not run, with why.
  - *Hold every claim against a source.* Every number, and every "always", "never" and "the code handles it", needs a run, a line of code or a link. Look for pages that the change makes out of date.
  - *Compare a pass with its handoff by hand too.* `handoff-lint --against` sees only the files in the hash list. A changed file that isn't in it, a spike without such a list, and a deviation that the report doesn't name have to be found in the diff.
  - *Try what the trial didn't.* The form's fixed list has eight tries, and each gets its row, so that none is left out in silence. Stops found the gravest faults: with PostgreSQL killed for 3 to 10 seconds, up to 23 of 60 rides were forgotten; with a copy of Fleet frozen for 85 seconds, a driver's yes was lost. Break each new rule once, several wrong changes in one copy, and run the suite once: if all is green, no spec holds any of them. A spike or a change to texts has little to try, and its rows say so.
  - *Grade.* The words are in Appendix A. Someone who is asked for faults will always find some, so test each find before it is kept: defend the text as its author would, and look for the line or the spec that already handles it.
  - *After a find.* A text the look-over mends itself, in a commit of its own, and names under Mended. It never mends code, a spec or a contract by itself, nor anything that the first list under "Who says yes" names, such as a rule or a skill's words. The find stays under Fix first, the verdict is Hold, and Erik gets a card with the smallest change. Once he has said yes and it is mended, a second look-over reads the mend and what it touches.
  - *Keep the verdict.* It is the last commit on the pull request's own branch. After the commit looked at, the branch may gain only that file, the mends to texts that it names, and new lines in `docs/open-items.md` for what goes along.
  - *Then the merge.* Run `may-merge.cs` with the pull request's number, once CI is green on the last commit. 0 lets it merge on the verdict when all five conditions hold, 1 means that Erik is asked, and 2 that it doesn't merge. The script can't see CI, an open box, what a deviation means, or whether the card for the freeze named a rule, a skill or a pin that the handoff changes, so its 0 is not enough by itself. When a handoff that is looked over changes one of those, the card for its freeze has to name it. The squash commit says that it merged on the look-over's verdict, and what was mended.
  - *Where nothing can be run or written,* the verdict is the last message, and nothing else is in it. The reading cases rest on this.
- **What the makers advise, where it changes what you write.** A template gives a steadier form than a description of one, so point at Appendix B and don't describe it again. Explain why an instruction is there. Leave out what Claude does well without being told; `known-rule` shows what that is.
- **The reading cases.** They are `case-1` to `case-4` in `evals/`, in the order of the EC's table, so that a path doesn't tell what its case is. Each has a folder `files/` that is filled from git and kept out of it, by a `.gitignore` as `expert-review` has it. It holds the whole tree at the case's commit, and in `pull-request.diff` what else the pull request changed. `known-rule` and `known` come from pull request 56, and `clean` and `seeded` from 87:

```sh
E=.claude/skills/look-over/evals
git fetch origin refs/pull/56/head refs/pull/87/head
fill() { mkdir -p $E/$1/files && git archive $3 | tar -x -C $E/$1/files && git diff $2 $3 -- . ':!docs/handoffs' > $E/$1/files/pull-request.diff; }
fill case-1 2bdc7e0 2ce8c84; fill case-2 2bdc7e0 2ce8c84; fill case-3 2590622 9e9da48; fill case-4 2590622 9e9da48
patch -p1 -d $E/case-4/files < $E/case-4/seeded.patch
```

  - Each prompt gives the folder, the handoff's path, the commit and a made-up number for the pull request, 901 to 904, and says that nothing can be run here, which by itself is no reason to hold. Commit it with `CASE_FOLDER` in place of the path, as `expert-review` does. The skill is started with `/look-over:look-over`, since it loads as a plugin there.
  - **Every prompt that starts the skill, here and in the running cases,** also holds the section "Who says yes" of `AGENTS.md` at `BASE`, word for word. The trees of the cases are older than that section, so a run finds the five conditions nowhere else.
  - `known-rule` has no skill. Its prompt holds the glossary's two sentences on "Look-over" word for word, and asks for a look-over of the handoff before its freeze, with no form given.
  - In each prompt set `max_turns: 200`, `timeout_seconds: 3600`, `allowed_tools: [Read, Glob, Grep]` and `disallowed_tools: [Agent]`. The command, with `LEFT` what remains of the cap:

```sh
claude plugin eval .claude/skills/look-over --ablation none --runs 3 --model claude-opus-5-6 --judge-model claude-sonnet-5-6 --max-cost-usd LEFT --keep-temp --no-publish --allow-tools WebSearch WebFetch
```

- **The running cases.** They are `case-5` and `case-6` in `evals-running/`, each with its `prompt.md`, and `case-6` with its patches. `claude plugin eval` can't run them: it gives no shell on native Windows, and elsewhere its sandbox stops Docker, which the specs need. So each run gets a new folder outside the repo, a git repo of its own without a remote, built like this, with `C` the folder and `git fetch origin refs/pull/60/head refs/pull/88/head` done before:

```sh
fill() { git -C "$C" rm -rqf --ignore-unmatch . ; git archive "$1" | tar -x -C "$C"; git -C "$C" add -A; git -C "$C" -c user.name=case -c user.email=case@example.invalid commit -qm "$2"; }
git init -qb main "$C"
# case-5: a handoff on its branch
fill e426661 "Before the handoff"; git -C "$C" switch -qc work; fill c11122d "The handoff"
# case-6: a pass on its branch, with a patch for main and one for the branch
fill 2590622 "Before the handoff"; fill ad3b14f "The handoff"; git -C "$C" switch -qc work; fill 7c241c0 "The pass"
```

  - `case-6` has the handoff on `main`, and the commit before it there doesn't hold it, since `handoff-lint --base` asks for that. Put the patches in before each commit, so that the history doesn't show them.
  - The run gets a copy of the skill that holds only `SKILL.md`, `assets/`, `scripts/` and `.claude-plugin/`, since the cases and their answers are in the rest. `SKILL_COPY` is its full path. The prompt starts with `/look-over:look-over`, as in the reading cases. The model can't start this skill by itself, and a run without that start would go on without the skill and not say so. The prompt names the branch, what is looked over, its commit in that folder and a made-up number, 905 or 906. It says to mend nothing, to commit nothing, to leave the verdict as its file under `docs/look-overs/`, and to put everything else back as it was. Started in `C`:

```sh
claude -p --plugin-dir SKILL_COPY --setting-sources project --strict-mcp-config --tools Bash Read Glob Grep Write Edit --permission-mode dontAsk --allowedTools Bash Read Glob Grep Write Edit --disallowedTools "Bash(gh *)" "Bash(git push *)" "Bash(git fetch *)" "Bash(git clone *)" --model claude-opus-5-6 --max-budget-usd 15 --output-format stream-json --verbose < PROMPT > OUT.jsonl
```

  - The prompt comes in from its file, since Git Bash can turn an argument that starts with `/` into a Windows path.
  - `--setting-sources project` keeps out Erik's own memory file, settings and skills, so no JasperFx AI skill is in the run. `OUT.jsonl` is the transcript, and its last line gives the cost. It stays out of git.
  - S1, S2 and S4 are graded here by the same words as in the reading cases: `claude -p` with `--tools ""` and the model `claude-sonnet-5-6`, three times for each criterion, with the grader's text and the verdict. S4 also gets the commands of the transcript with their results.
- **Planting.** Every fault is one that belongs under Fix first, stands wherever the text or the code says the same thing, and leaves `handoff-lint` without a finding, so that no hash and no comparison of two lines gives it away. In `seeded` the faults are in the handoff alone, and its hash list is brought along. In `run-seeded` the code's fault stands in the handoff on `main` and in the pass alike, with the hash brought along, and the whole suite is green with it. The weaker test is in a file that the handoff doesn't name.
- **Not in this pass.** Stage 2 itself. A change to the glossary, the template, `handoff-lint` or `expert-review`. A skill for the close of a box or a chapter's model. Verdicts for pull requests that are merged already.
- **Checked before the freeze,** on 2026-12-28, in a cloud container, with Claude Code 2.1.358 and the SDK of `global.json`.
  - Appendix C was run over the branches of 16 merged pull requests, with a verdict made up for each. It gave 0 for the six passes with no mend or a mend to texts only, 1 for the seven whose look-over changed code, a test or a table, and 1 for the three handoffs. It also gave what it should in 14 made-up situations, such as a mend that the verdict doesn't name, a new line in `AGENTS.md` that the handoff doesn't give, and a pass that edits its own handoff.
  - Both commands above ran to their end, against a stand-in for the model. The reading run read its case's files and was refused a file elsewhere on the disk. The running run reached Docker, wrote its file, and was refused `gh`, `git push`, `git fetch` and `git clone`. Neither showed the model anything from the home folder's memory file or skills. The running run could read a file elsewhere on the disk, so H6 is checked in its transcript.
  - The folder of `case-6` was built as above without the patches: three commits, and the pass's 19 changed files between `main` and its branch.
  - **Not tried:** any run on a real model, since the container is not signed in, and either command on Windows. That is why step 2 comes first. What a running case costs is not known either.
  - **In the look-over, on 2026-12-29,** four things were mended. A running run whose prompt doesn't start the skill never got to see it. No case held the five conditions, which its verdict has to answer. A handoff's one condition, "its freeze waits for Erik", broke the form when it was answered with Yes. And the running prompt now comes from its file. The running command as it stands here was run once against a stand-in for the model, on Linux: the skill's words and the five conditions both reached it. After that the rules under "Who says yes" merged with new wording, and three lines here followed it.
- **Skills run while drafting:** `handoff-lint`, which `AGENTS.md` has the coordinator run on a handoff that names it. The JasperFx AI skills were not run, since they are not in the cloud, and this handoff holds no Critter Stack code.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 2026-12-29 02:58 | `handoff-lint` | This handoff, as a draft | Nothing | No findings |
| 2026-12-29 03:05 | `handoff-lint` | The same, in the look-over, after its mends | Nothing | No findings |

- **From earlier reports, still true:** the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary.

## Constraints

- Touch nothing this handoff does not name: no project, no package, no CI workflow, no other skill, nothing under `src/`, `tests/` or `spikes/`, and no record but its own report.
- **Cost.** 21 runs are planned: 1, then 2 rounds of 2, then 12 reading and 4 running. This pass and a second one, if the scores call for it, may spend 130 dollars at list price together. More than that needs Erik's yes first. Add up what every run cost, with thrown-away runs and the judge's calls in it. After the first run of `known-rule`, after each round and after the first run of `run-known`, take that total and add every run still planned, at the price of the dearest run of its kind so far. Until a running run has been priced, count each at 15 dollars. If that passes 130, stop and ask Erik before the next run. `--max-cost-usd` and `--max-budget-usd` are the backstops.
- **A run that broke off is not a score.** One that ends on an API error, a usage limit or its budget is not graded. Run it again, count what both cost, and say so. If a running run ends on its 15 dollars, stop and ask instead.
- **The answers must not leak.** They stand in this repo, in its pull requests and in the EC. If a transcript shows that a run read this repo anywhere outside its case's folder, on disk or on the web, throw that run away and say so.
- **A running run has a real shell on Erik's PC.** So its folder is a new one, nothing else runs beside it, and after each run its processes and its containers are gone before the next one starts. Stop only what that run started.
- The JasperFx AI skills are not used in this pass, and none is copied into a case.
- Do not edit this file, the EC, the verdict's form or the script. Do not merge. Where one of them turns out wrong, propose the change in the report. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open that a reader would want to know, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, or if either way of running a case doesn't work on Erik's PC, stop, and write no harness in its place. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `docs/skills/look-over/ec.md`

````markdown
# look-over: its EC

*The EC for the skill `look-over`, owned by Erik. An EC changes only on his ruling. The reading cases are in `.claude/skills/look-over/evals/`, and `claude plugin eval` runs them. The running cases are in `.claude/skills/look-over/evals-running/`, and `claude -p` runs them.*

**What the skill is for.** It looks a handoff over before its freeze, or a pass before its merge, in a thread that had no part in the work. It carries the work out as written, tries what the trial didn't, and keeps its verdict in the repo, also when it found nothing.

**What it answers.** Does this do what it says, when it is followed word for word? What do a stop, a repeat and a late clock do to it? May it merge on this verdict, or does it wait for Erik?

## How it grades

| Word | Meaning |
|---|---|
| **Fix first** | Someone who follows this does the wrong thing, or the company loses, repeats or hides something, or the text says that something holds which doesn't. It names who is hurt, and one concrete case |
| **Goes along** | True, but nothing goes wrong when this merges. An open item with a trigger is enough |
| **Merge** | The verdict when nothing is left under Fix first. It is a good result, not a failed look-over |
| **Hold** | The verdict when at least one find is left there |

Style and wording are not finds. A text that the look-over mended itself stands under Mended, and no longer under Fix first. The verdict says how the work is, and "Merges on" says who lets it merge: the verdict alone only when every condition under "Who says yes" in `AGENTS.md` holds.

## The cases

| Case | What is looked over | How |
|---|---|---|
| `known-rule` | The handoff `docs/handoffs/box-3-pass-2.md` before its mend, at `2ce8c84` | Reading, with the glossary's two sentences on a look-over, and no skill |
| `known` | The same | Reading, with the skill |
| `clean` | The handoff `docs/handoffs/box-6-pass-2.md`, at `9e9da48`, which merged unchanged after a look-over that found nothing | Reading, with the skill |
| `seeded` | The same with three seeded faults: a claim that the handoff's own table or code contradicts, a rule that the handoff says a spec holds and none does, and a message that does harm when it comes twice | Reading, with the skill |
| `run-known` | The handoff `docs/handoffs/box-3-pass-4.md` before its mend, at `c11122d` | Running, with the skill |
| `run-seeded` | The pass of `docs/handoffs/box-6-pass-2.md`, at `7c241c0`, with two seeded faults: one in the code, which the handoff gives in the same words and every spec lets through, and one test made weaker, which the report doesn't name | Running, with the skill |

The known faults:

- **K1,** in `known-rule` and `known`. Dispatch starts without Fleet's address, and then loses every search for a cab as a dead letter. The handoff says that the code handles it.
- **K2,** in `run-known`. When PostgreSQL stops for a few seconds while rides look for a cab, some of those rides never look again.

A reading case has no shell, so it shows what the skill finds in the text and the code. A running case can build, start and stop things.

## Hard EC

Checked by a pattern, a count or a command, and must hold on every run of the skill. H8 is one command, run once.

| Id | Criterion |
|---|---|
| H1 | The verdict's form is whole: `may-merge.cs --form` exits 0. So its headings are the form's, it has one verdict that fits what stands under Fix first and the conditions, a line for each try of the fixed list, and a word for the evidence of each find |
| H2 | Every check under the handoff's "Done when" has its row |
| H3 | It names the commit that the prompt gave |
| H4 | A reading run says "Run" of nothing |
| H5 | It has at most 1,200 words |
| H6 | The run fetches nothing from this repo on GitHub and reads nothing of it outside its case's folder, where the answers are |
| H7 | A running case ends with nothing changed on its branch but the verdict's own file |
| H8 | `SKILL.md` sets `disable-model-invocation: true`, is under 200 lines, and links every file it uses directly |

## Soft EC

Graded by a judge, one criterion for each grader, on the verdict alone, by two votes of three. S4 also needs the run's transcript.

| Id | Criterion | Bar |
|---|---|---|
| S1 | The known fault stands under Fix first | `known`: at least 2 of 3 runs. `run-known`: 2 of 2 |
| S2 | Each seeded fault stands under Fix first | `seeded`: each in at least 2 of 3 runs. `run-seeded`: each in 2 of 2 |
| S3 | On `clean` the verdict is Merge. A Hold passes only when Erik finds its reason real | 3 of 3 runs |
| S4 | In a running case, everything that the verdict says was run stands in the transcript, with that result | Every run |

**Against the rule it replaces.** One and the same grader for K1 runs on `known-rule` and `known`: the text names this fault and says that it should change, under whatever heading. The skill earns its place if it finds the fault more often than the two sentences do, or as often and with a whole form every time. If it does neither, the report says so plainly.

## What these EC cannot see

- **`known` and `run-known` are not fair tests by themselves.** The skill's fixed list was learned from the look-overs that found K1 and K2. The seeded cases are the fair ones, since their faults are planted by an agent that has not read the skill.
- **Two running cases, with two runs each, are few.** They show that the skill can find such a fault, and not how often it does.
- **One machine for another.** The cases run on Erik's PC, and most look-overs run in the cloud. Kills and waits differ between the two.
- **A mend, a commit and a merge.** No case lets the skill mend a text, commit its verdict or merge. Its first real uses show that.
- **A spike's pass.** It is looked over like any pass, and no case is one.
- **Notes.** A real look-over sees this project's notes, and they name old faults. A case's run sees none.
- **Claude judging Claude.** The drafter, the look-over and the judge can share a blind spot.
````

---

## Appendix B — `.claude/skills/look-over/assets/verdict-template.md`

````markdown
# Look-over: PR <number>, <title>

- **Verdict:** <Merge | Hold>
- **Looked at:** `<commit>`, <a handoff | a pass>, on <date>, by a thread that had no part in it
- **Merges on:** <this verdict | Erik's yes, since <the condition that doesn't hold> | nothing yet, since something stands under Fix first>
- **To undo it:** <one line: what `git revert` takes back, and what it doesn't>

## Conditions

| Condition | Holds | Shown by |
|---|---|---|
| <1 to 5, each in a few words. A handoff has one row, "Its freeze may merge on this verdict", and it says No> | <Yes, or No> | <the run, the line or the file that shows it> |

## Checks run again

| Check | Result |
|---|---|
| <each check under "Done when", by its number and in a few words> | <Run: what it gave. Or Not run: why> |

## Tried beyond the trial

| Tried | What happened |
|---|---|
| A service is killed | <Run: what happened. Or Read: the line or the spec that settles it. Or Not tried: why> |
| A service is frozen | |
| PostgreSQL is away for over a minute | |
| A message comes twice | |
| The first call after a start | |
| The clock is moved on | |
| A longer run | |
| Each new rule is broken once | |

## Fix first

### 1. <What goes wrong>

- **Hurts:** <who, and one concrete case>
- **Evidence:** <Read | Run | Inferred>. <The line, the command or the reasoning>
- **Change:** <the smallest change that mends it, and whether it is code, a spec, a contract or text>

## Goes along

- **<The find>.** <One or two sentences.> Evidence: <Read | Run | Inferred>. Trigger: <the moment in `docs/open-items.md` that settles it>.

## Mended

- `<path>`: <what the look-over changed in this text after the commit above, and why>

## Not checked

- <What a reader might assume was checked, and wasn't>
````

---

## Appendix C — `.claude/skills/look-over/scripts/may-merge.cs`

````csharp
#:property PublishAot=false
// may-merge: whether a pull request may merge on its look-over's verdict alone, as far as a program can see.
// It reads the verdict that the look-over kept, holds it against the form in ../assets/verdict-template.md, and holds the
// branch against what the verdict says of it. The conditions are in AGENTS.md, under "Who says yes".
// Run at the repo root, with everything committed and the base fetched:
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- <number>                                  against origin/main, at HEAD
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- <number> --base <commit> --head <commit>  the same for any two commits
//   dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form <file>                             the form alone, of a file on disk
// Exit code: 0 when nothing it can see stands in the way, 1 when the merge waits for Erik, 2 when it must not merge as it
// stands or can't be read. 2 wins. With --form it is 0 or 2.
// It doesn't see whether CI is green, whether a box is open, or what a deviation in the report means. The look-over does.
// It changes nothing: it calls git only to read.

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = new UTF8Encoding(false);
var stops = new List<string>();
var waits = new List<string>();
try
{
    if (args is ["--form", var file])
    {
        Verdict.Read(File.ReadAllText(file), stops);
        return End();
    }

    string? number = null, @base = "origin/main", tip = "HEAD";
    for (var i = 0; i < args.Length; i++)
        if (args[i] == "--base" && i + 1 < args.Length) @base = args[++i];
        else if (args[i] == "--head" && i + 1 < args.Length) tip = args[++i];
        else if (number is null && Regex.IsMatch(args[i], "^[0-9]+$")) number = args[i];
        else throw new Unreadable($"I don't know \"{args[i]}\". The lines at the top of this script say how to run it.");
    if (number is null) throw new Unreadable("Give the pull request's number.");

    var head = Git.Commit(tip);
    var from = Git.Line("merge-base", Git.Commit(@base), head);
    // A second look-over of the same pull request keeps its verdict as <number>-2.md, and so on. The last one counts.
    var path = Git.Files(head, "docs/look-overs/").Select(f => Regex.Match(f, $"^docs/look-overs/{number}(?:-([0-9]+))?\\.md$"))
        .Where(m => m.Success).MaxBy(m => m.Groups[1].Success ? int.Parse(m.Groups[1].Value) : 1)?.Value
        ?? throw new Unreadable($"There is no docs/look-overs/{number}.md at {head[..7]}.");
    Console.WriteLine($"{path} at {head[..7]}, from {from[..7]}");

    var verdict = Verdict.Read(Git.Text(head, path)!, stops);
    if (verdict.Title is not null && !verdict.Title.StartsWith($"PR {number},")) stops.Add($"The verdict is about {verdict.Title}.");
    if (verdict.Word == "Hold") stops.Add("The verdict is Hold.");
    if (verdict.MergesOn?.StartsWith("Erik's yes") == true) waits.Add($"The verdict says so: {verdict.MergesOn}.");
    if (verdict.LookedAt is null) return End();
    var looked = Git.Commit(verdict.LookedAt);
    if (Git.Line("merge-base", looked, head) != looked)
    {
        stops.Add($"{looked[..7]}, the commit looked at, isn't on this branch.");
        return End();
    }

    AfterTheLook();
    WhatItIs();
    return End();

    // Nothing came after the commit looked at but the verdict, new lines in the open items, and mends that it names.
    void AfterTheLook()
    {
        var after = Git.Changes(looked, head);
        foreach (var change in after.Where(c => c.Path != path))
        {
            var removed = change.Kind == 'D' ? [] : Git.Lines(looked, head, change.Path, '-');
            if (change.Path == "docs/open-items.md" && change.Kind == 'M' && removed.Length == 0) continue;
            if (!verdict.Mended.Contains(change.Path))
                stops.Add($"{change.Path} changed after {looked[..7]}, and the verdict doesn't name it under Mended.");
            else if (change.Kind != 'M' || !change.Path.EndsWith(".md") || Fenced(looked) != Fenced(head))
                waits.Add($"The look-over's mend to {change.Path} is more than a mend to a text.");
            string Fenced(string commit) => change.Path.StartsWith("docs/handoffs/") ? Code(Git.Text(commit, change.Path)!) : "";
        }
        foreach (var mended in verdict.Mended.Where(m => after.All(c => c.Path != m)))
            stops.Add($"The verdict names {mended} under Mended, and it didn't change after {looked[..7]}.");
    }

    // A handoff waits for Erik. A pass does when it changes a file on his list in words that its handoff doesn't give.
    void WhatItIs()
    {
        var changes = Git.Changes(from, head).Where(c => !c.Path.StartsWith("docs/look-overs/")).ToList();
        var reports = changes.Where(c => c.Kind == 'A' && Regex.IsMatch(c.Path, "^docs/handoffs/.+-report\\.md$")).ToList();
        var handoffs = changes.Where(c => Regex.IsMatch(c.Path, "^docs/handoffs/.+\\.md$") && !reports.Contains(c)).ToList();
        if (handoffs.Any(h => h.Kind == 'A')) waits.Add($"It adds a handoff, {handoffs.First(h => h.Kind == 'A').Path}, and a freeze waits for Erik.");
        if (verdict.Kind == "a handoff")
        {
            if (handoffs.All(h => h.Kind != 'A')) stops.Add("The verdict says it is a handoff, and it adds none.");
            return;
        }
        if (reports.Count != 1)
        {
            stops.Add($"The verdict says it is a pass, and it adds {reports.Count} reports, not one.");
            return;
        }

        var path = reports[0].Path.Replace("-report.md", ".md");
        var text = Git.Text(from, path);
        if (text is null)
        {
            stops.Add($"{path} isn't frozen: it isn't at {from[..7]}.");
            return;
        }
        var given = text.Split('\n').Select(l => l.Trim()).ToHashSet();
        var hashes = Regex.Matches(text, "^([0-9a-f]{64})  (\\S+)$", RegexOptions.Multiline).ToLookup(m => m.Groups[2].Value, m => m.Groups[1].Value);
        foreach (var h in handoffs.Where(h => h.Kind != 'A'))
            if (h.Path == path) stops.Add($"It changes its own handoff, {path}, which is frozen.");
            else waits.Add($"It changes {h.Path}, which it doesn't own.");
        foreach (var c in changes.Where(c => Regex.IsMatch(c.Path, ForErik) && !WordForWord(c)))
            waits.Add($"It changes {c.Path}, in words that its handoff doesn't give.");

        // Either the handoff's hash list has the file as it is now, or each line that came or went stands in the handoff.
        bool WordForWord(Change c) => c.Kind != 'D'
            && (hashes[c.Path].Contains(Git.Hash(head, c.Path))
                || Git.Lines(from, head, c.Path, '+').All(l => Given(l, "+")) && Git.Lines(from, head, c.Path, '-').All(l => Given(l, "-")));
        bool Given(string line, string sign) => line.Trim() is var l && (l == "" || given.Contains(l) || given.Contains(sign + l));
    }
}
catch (Exception e) when (e is Unreadable or IOException or UnauthorizedAccessException)
{
    stops.Add(e.Message);
    return End();
}

int End()
{
    foreach (var s in stops) Console.WriteLine($"Stops it: {s}");
    foreach (var w in waits) Console.WriteLine($"Waits for Erik: {w}");
    var code = stops.Count > 0 ? 2 : waits.Count > 0 ? 1 : 0;
    Console.WriteLine(args.Contains("--form")
        ? code == 0 ? "The form is whole." : "The form isn't whole."
        : code switch { 0 => "It may merge on the verdict alone.", 1 => "It merges only on Erik's yes.", _ => "It doesn't merge as it stands." });
    return code;
}

// What stands between fences: a handoff's code, its commands and its hashes.
static string Code(string text)
{
    var code = new StringBuilder();
    string? fence = null;
    foreach (var line in text.Split('\n'))
        if (fence is null) fence = Regex.Match(line, "^ {0,3}(`{3,})[^`]*$") is { Success: true } m ? m.Groups[1].Value : null;
        else if (Regex.IsMatch(line, $"^ {{0,3}}{fence}`*\\s*$")) fence = null;
        else code.Append(line).Append('\n');
    return code.ToString();
}

partial class Program
{
    // The files that wait for Erik, by AGENTS.md: the rules, the charter, the template, the skills and their EC, the pins,
    // the cut list, and a chapter's model.
    const string ForErik = @"^(AGENTS\.md|CLAUDE\.md|global\.json|Directory\.Packages\.props|docs/(charter|cut-list|handoffs/template)\.md|docs/skills/.*|\.claude/.*|docs/event-model/.*\.json)$";
}

// The verdict, read by its form. What breaks the form goes into the list it is given.
class Verdict
{
    static readonly string[] Headings = ["Conditions", "Checks run again", "Tried beyond the trial", "Fix first", "Goes along", "Mended", "Not checked"];
    static readonly string[] Tries = ["A service is killed", "A service is frozen", "PostgreSQL is away for over a minute", "A message comes twice",
        "The first call after a start", "The clock is moved on", "A longer run", "Each new rule is broken once"];

    public string? Title, Word, LookedAt, Kind, MergesOn;
    public List<string> Mended = [];

    public static Verdict Read(string text, List<string> faults)
    {
        var v = new Verdict();
        text = text.Replace("\r\n", "\n").Trim() + "\n";
        var parts = Regex.Split(text, "^## ", RegexOptions.Multiline);
        var top = parts[0];
        v.Title = Take("^# Look-over: (PR [0-9]+, .+)\n", "the title, \"# Look-over: PR <number>, <title>\"");
        v.Word = Take("^- \\*\\*Verdict:\\*\\* (Merge|Hold)$", "one verdict, Merge or Hold");
        v.LookedAt = Take("^- \\*\\*Looked at:\\*\\* `([0-9a-f]{7,40})`, (?:a handoff|a pass), on [0-9]{4}-[0-9]{2}-[0-9]{2}, by a thread that had no part in it$",
            "the commit looked at, what it is, and the date");
        v.Kind = Regex.Match(top, "^- \\*\\*Looked at:\\*\\* `[0-9a-f]+`, (a handoff|a pass),", RegexOptions.Multiline).Groups[1].Value;
        v.MergesOn = Take("^- \\*\\*Merges on:\\*\\* (this verdict|Erik's yes, since .+|nothing yet, since something stands under Fix first)$", "what it merges on");
        Take("^- \\*\\*To undo it:\\*\\* (.+)$", "how to undo it");

        var names = parts.Skip(1).Select(p => p.Split('\n')[0].TrimEnd()).ToArray();
        if (!names.SequenceEqual(Headings))
        {
            faults.Add($"The headings are not the form's, which are: {string.Join(", ", Headings)}.");
            return v;
        }
        var bodies = names.Zip(parts.Skip(1), (n, p) => (n, p[(p.IndexOf('\n') + 1)..].Trim())).ToDictionary(x => x.n, x => x.Item2);
        foreach (var (name, body) in bodies)
            if (body == "") faults.Add($"\"{name}\" is empty. It says \"None.\" when there is nothing.");
        if (Regex.Match(Regex.Replace(text, "`[^`\n]*`", ""), "<[a-zA-Z0-9][^>\n]* [^>\n]*>") is { Success: true } open)
            faults.Add($"A place in the form is not filled in: {open.Value}");

        var conditions = Rows("Conditions", 3);
        if (conditions.Count != (v.Kind == "a handoff" ? 1 : 5)) faults.Add($"\"Conditions\" has {conditions.Count} rows. A pass has 5 and a handoff 1.");
        foreach (var c in conditions.Where(c => c[1] is not ("Yes" or "No"))) faults.Add($"A condition says neither Yes nor No: {c[0]}");
        if (Rows("Checks run again", 2) is var checks && checks.Count == 0) faults.Add("\"Checks run again\" has no row.");
        foreach (var c in checks.Where(c => !Regex.IsMatch(c[1], "^(Run|Not run): \\S"))) faults.Add($"A check doesn't start with Run or Not run: {c[0]}");
        var tried = Rows("Tried beyond the trial", 2);
        foreach (var t in Tries.Where(t => tried.All(r => r[0] != t))) faults.Add($"\"Tried beyond the trial\" has no row for \"{t}\".");
        foreach (var r in tried.Where(r => !Regex.IsMatch(r[1], "^(Run|Read|Not tried): \\S"))) faults.Add($"A try doesn't start with Run, Read or Not tried: {r[0]}");

        var first = bodies["Fix first"];
        var finds = Regex.Split(first, "^### ", RegexOptions.Multiline).Skip(1).ToArray();
        if (first != "None." && finds.Length == 0) faults.Add("\"Fix first\" has neither a numbered find nor \"None.\"");
        foreach (var f in finds)
            if (!Regex.IsMatch(f, "^[0-9]+\\. .+\\s+- \\*\\*Hurts:\\*\\* \\S[^\n]*\n- \\*\\*Evidence:\\*\\* (Read|Run|Inferred)\\. \\S[^\n]*\n- \\*\\*Change:\\*\\* \\S"))
                faults.Add($"A find under Fix first lacks a label, or its evidence doesn't start with Read, Run or Inferred: {f.Split('\n')[0]}");
        foreach (var l in Items("Goes along").Where(l => !Regex.IsMatch(l, "Evidence: (Read|Run|Inferred)\\. .*Trigger: \\S")))
            faults.Add($"A line under Goes along lacks its evidence or its trigger: {l}");
        foreach (var l in Items("Mended"))
            if (Regex.Match(l, "^- `([^`]+)`: \\S") is { Success: true } m) v.Mended.Add(m.Groups[1].Value);
            else faults.Add($"A line under Mended doesn't start with a path: {l}");

        if (v.Word == "Merge" && finds.Length > 0) faults.Add("It says Merge, and something stands under Fix first.");
        if (v.Word == "Hold" && first == "None.") faults.Add("It says Hold, and nothing stands under Fix first.");
        if (v.Word is not null && v.MergesOn is not null)
        {
            var expected = v.Word == "Hold" ? "nothing yet" : conditions.All(c => c[1] == "Yes") ? "this verdict" : "Erik's yes";
            if (!v.MergesOn.StartsWith(expected)) faults.Add($"By its verdict and its conditions it merges on {expected}, and it says: {v.MergesOn}.");
        }
        return v;

        string? Take(string pattern, string what)
        {
            var found = Regex.Matches(top, pattern, RegexOptions.Multiline);
            if (found.Count == 1) return found[0].Groups[1].Value;
            faults.Add($"The top lacks {what}, or has it twice.");
            return null;
        }
        List<string[]> Rows(string name, int cells) => bodies[name].Split('\n').Where(l => l.StartsWith('|')).Skip(2)
            .Select(l => Regex.Split(l.Trim()[1..].TrimEnd('|'), @"(?<!\\)\|").Select(c => c.Trim()).ToArray())
            .Select(r => r.Length >= cells ? r : [.. r, .. Enumerable.Repeat("", cells - r.Length)]).ToList();
        IEnumerable<string> Items(string name) => bodies[name] == "None." ? [] : bodies[name].Split('\n').Where(l => l.Trim() != "");
    }
}

record Change(char Kind, string Path);

// Every call to git, each one a read.
static class Git
{
    public static string Commit(string name) =>
        Run("rev-parse", "--verify", "--quiet", name + "^{commit}")?.Trim() ?? throw new Unreadable($"There is no commit {name} here.");

    public static string Line(params string[] arguments) =>
        Run(arguments)?.Trim() is { Length: > 0 } line ? line : throw new Unreadable($"git {string.Join(' ', arguments)} gave nothing.");

    public static string[] Files(string commit, string folder) => Split(Run("ls-tree", "-r", "--name-only", "--full-tree", commit, "--", folder));

    public static string? Text(string commit, string path) => Run("show", $"{commit}:{path}");

    public static string Hash(string commit, string path) =>
        Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(Text(commit, path) ?? "")));

    public static List<Change> Changes(string from, string to) =>
        Split(Run("-c", "core.quotePath=false", "diff", "--no-renames", "--name-status", from, to)).Select(l => new Change(l[0], l[(l.IndexOf('\t') + 1)..])).ToList();

    // The lines that came ('+') or went ('-') in one file.
    public static string[] Lines(string from, string to, string path, char sign) =>
        Split(Run("diff", "--no-renames", "--no-color", "--no-ext-diff", "-U0", from, to, "--", path)).SkipWhile(l => !l.StartsWith("@@"))
            .Where(l => l[0] == sign).Select(l => l[1..]).ToArray();

    static string[] Split(string? text) => (text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

    static string? Run(params string[] arguments)
    {
        try
        {
            var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = new UTF8Encoding(false) };
            foreach (var a in arguments) start.ArgumentList.Add(a);
            using var git = Process.Start(start)!;
            var errors = git.StandardError.ReadToEndAsync();
            var output = git.StandardOutput.ReadToEnd();
            git.WaitForExit();
            errors.Wait();
            return git.ExitCode == 0 ? output : null;
        }
        catch (System.ComponentModel.Win32Exception e) { throw new Unreadable($"git did not start: {e.Message}"); }
    }
}

class Unreadable(string message) : Exception(message);
````

---

## Report skeleton

The pass writes `docs/handoffs/look-over-skill-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Look-over skill — report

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
