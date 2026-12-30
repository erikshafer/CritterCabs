# Handoff template

*The form every handoff in `docs/handoffs/` follows, carried from CritterCards on 2026-12-18 and fitted to this repo after pass 1. A pass is numbered within its box. Copy everything below the line into `docs/handoffs/box-N-pass-M.md` and replace each `<…>`. Keep the headings, their order and the fixed sentences as they are. A heading a pass does not need keeps its place and says "None." A handoff for a spike gives its question and what must be measured, and no code, as `spikes/README.md` says. A handoff that changes a host or store setup the specs share runs the full suite about 20 times before it is frozen. When two commands can write the same event stream and no actor holds it, the handoff gives a spec or a test of the two at the same instant. The rulings a handoff writes are dated by the date in US Central, as the ledger is. Those of a handoff that is meant to freeze without Erik's yes stand there under "Proposed in the handoff, and taken on the recommendation", each with how to undo it. If he is asked after all, his yes rules them.*

---

# Box <N> · pass <M> — <what the pass makes>

*Drafted <date> after <what came before: cards, a read, a modelling session>, and frozen when it merges to `main`, as "Who says yes" in `AGENTS.md` allows. Not edited after that; a revised handoff is a new file. Branch: `box-<N>/pass-<M>-<slug>`. Base: `main` at the commit that adds this file. What `AGENTS.md` and `docs/rulings/` say stands; this handoff names only how its pass differs.*

## Task

<One paragraph: what the pass makes, and how much judgement it takes.>

**First:** commit `docs/handoffs/box-<N>-pass-<M>-report.md` holding only `## Plan` and `## Projected spend` (the seven currencies the glossary's "Spend" names).

**Then <do the work>.** <Steps, or a table of the files the pass writes. Where an appendix gives a file's full text, say how it is placed: each appendix holds one file between a line of four backticks with a language tag and the next line of four backticks, placed with the command below, run at the repo root in a POSIX shell (Git Bash on Erik's PC), with `X` the appendix letter and `FILE` the file's path.>

```sh
awk -v h="## Appendix X " '{sub(/\r$/,"")} index($0,h)==1{f=1;next} f&&/^````/{if(o)exit;o=1;next} f&&o{print}' docs/handoffs/box-<N>-pass-<M>.md > FILE
```

| Appendix | File | Change |
|---|---|---|
| A | `<path>` | <what changes> |

**Done when.** Checks that are commands go into the report's Verified, each as the command and its full output. The rest are for the look-over to judge. Run every `dotnet` command with `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` set, so its output holds no first-run banner. Where a check names an exit code, show it as `$ echo $?` and its output, run in the same shell straight after the command. Where a check compares against `BASE`, `BASE` is the hash of the base commit, the commit on `main` that adds this handoff, never a local `main`, which may be behind; the report names the hash. Where a check gives the lines a command must print, compare them with `diff --strip-trailing-cr`, so Windows line endings are not a difference.

1. `git diff --name-only BASE...HEAD` prints exactly these paths, and nothing else: <paths, the report included>.
2. `sha256sum <files placed from appendices>` prints exactly the hashes below. Git Bash's `sha256sum` prints `*` before each file name where the list below shows a second space; that is not a mismatch. Any other difference means the file is not its appendix; it is a stop, not a fix by hand.
3. <Each further check, as a command and what it must print or exit with.>
4. <Where the pass adds or moves a pin:> every version in `Directory.Packages.props` is on NuGet and listed. Read a package's versions from `https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json`. That index holds unlisted versions too, so read the `listed` flag of the pinned version, and of the highest stable one, from NuGet's registration endpoint, `https://api.nuget.org/v3/registration5-gz-semver2/<id in lower case>/<version>.json`, whose answer is gzipped (`curl --compressed`). The report gives each pin, its flag, and the highest stable version that is listed.
5. <Once the repo has a CI workflow:> the CI workflow ran on the pull request, and its check passed. The report names the run at the last commit pushed before its Summary was written, since a report cannot name the run that its own commit starts. The look-over names the run at the pull request's head.
6. The report is complete. After `## Projected spend` come this handoff's four headings (Task, Role, Context, Constraints) with what was done under each, then `## Summary` with exactly `### Verified`, `### Deviations` and `### Spent against projected`. Verified holds every check that is a command, each as its command and output. Formatting this handoff does not specify (blank lines, commit messages, the pull request's title) is not a deviation.
7. A pull request is open from the branch to `main`. Its body is the report's Summary.

## Role

<Who the thread is, for whom, and what it may and may not judge. For a mechanical pass: every word is given; place it, check it, and report anything that did not go as written. Do not reword, reorder or improve anything in the appendices; if a line looks wrong, place it as written and say so in a numbered deviation.>

## Context

- Why this pass: <the good state on `docs/state.md` it serves>.
- Decided before this pass: <the rulings it rests on, by their entries in `docs/rulings/`>.
- Not in this pass: <what stays out, and which open items it leaves open>.
- Checked before the freeze: <versions and facts, with where and when they were checked>. <Where the handoff has run on Erik's PC: the commit that ran, the date, and what came out. When anything but sentences under Context changes after that, it runs again, or its freeze waits for Erik.> A spec that failed on a repeat run while this handoff was drafted is named here, with its cause, or "cause unknown".
- Skills run while drafting: <the skills log of the thread that wrote this handoff, one row for each run: time in UTC, skill, what it was run over, what it changed, what it found, which for a JasperFx AI skill is "Kept privately">.
- From earlier reports, still true: the project's tooling puts a hidden HTML comment with Erik's GitHub login on top of every pull request body, and may add a "Requested by" line, a "Generated by Claude Code" footer or its own git identity, `Claude <noreply@anthropic.com>`. It also names its own working branch, `claude/project-thread-…`; the pass uses the branch this handoff names. The hidden comment, and anything the tooling adds by itself, is not a deviation. The pass adds no attribution of its own. The look-over thread keeps all of it out of the squash commit, and the squash merge carries Erik's name. The pass may open its pull request with a placeholder body and then set the body to the report's Summary. A NuGet check line that differs from the handoff's only in a version that NuGet gained since the freeze, stable or prerelease, is a finding when every pinned version is still listed and every floor is met: the report names it under Context, not as a numbered deviation.

## Constraints

- Touch nothing this handoff does not name. <Named exclusions: no project, no package reference, no CI workflow, no skill file, no `.claude/` folder, and so on.>
- Use the JasperFx AI skills this handoff names, <skills>, only to review the frozen code once it is placed and checked. Log each run in the report's skills log, under Constraints. What the review shows about our own code is reported under Context, as ours, and names no skill; it changes no file. What a skill says or gets wrong is never written here, only told to Erik in the thread: the log says "Kept privately". Never copy, upload or commit the skills.
- Do not edit this file. Do not merge. Commit messages and the pull request body carry no AI attribution.
- Every departure from this handoff, and every choice it left open, is one numbered deviation in the report.
- Stop clause: if a check cannot run at all, <or a pass-specific stop>, stop. Finish the report's Summary with what you found, push the branch and open the pull request, so the stop arrives as a report.
- If Docker Desktop is not running on Erik's PC, ask him in the thread to start it, and go on once it runs. That is not a stop.

---

## Appendix A — `<path>`

````<language>
<the file's full text>
````

---

## Report skeleton

The pass writes `docs/handoffs/box-<N>-pass-<M>-report.md` in this form. Plan and Projected spend are committed before the work starts; the rest is written after it.

````markdown
# Box <N> · pass <M> — report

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
