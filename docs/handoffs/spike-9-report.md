# Spike 9 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Fetch every pull request merged before the base with `gh api`, its comments, reviews and commits with it, into `pulls.json`, and check it against `git log`.
3. Read the rules that measure 1 holds the record against: `AGENTS.md`, the template, the two skills, the triage and the one EC. `docs/retros/` stays closed until step 7.
4. Write the parts of `Count.cs` that a program can count by itself: the clock of measure 2, the entries of measure 3, the paper and the logs of measure 5. Check each on two or three cases by hand.
5. Read what the tables need, one after the other: every entry under `docs/rulings/` for measure 3; every report's Context, Deviations and findings, the open items and the commit messages for measure 4; the skills, the triage and the kept results for measure 5; and all of it for measure 1. A row is written when its source has been read.
6. Commit the tables and the program as they stand. That commit is `STEP2`.
7. Read the retrospectives. Make measure 6, and hold their numbers for waiting, paper and faults against this pass's own.
8. Write `FINDINGS.md`, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About two hours. Spike 8 is the last like pass, and took about an hour. This one runs almost nothing and reads far more, and three of its tables are judged row by row.
- **Compute:** Next to none: a counting program of a few seconds, and one round of calls to GitHub.
- **Erik's attention:** None until the pull request. Then one read and one merge verdict. What is built from the findings is ruled later.
- **Context and tokens:** One long session, which may be summarized once or twice on the way.
- **The record:** This report, one program, `pulls.json`, a table file for each measure that is judged, a findings note, and one pull request of about five commits.
- **Scope:** The paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents, and no run of an eval.

## Task

The question is answered in [`FINDINGS.md`](../../spikes/09-the-process-by-its-record/FINDINGS.md), from tables that name a source in each row and a program that counts them.

- `247b37d`: the plan and the projected spend.
- `3bb9ea2`, which is `STEP2`: `pulls.json`, `Count.cs` and the tables of measures 1 to 5, before `docs/retros/` was opened.
- `90f8b7a`: measure 6, the retrospectives' 69 numbers held against this count, and the findings.
- `7c3e315`: the lines that 34 open items point at in the state page and the rulings. The program's output stayed the same.
- The commit of this report.

`BASE` is `7ad7a7c730b1b970a1efaff6887d3c33a1bf0aa5`.

## Role

The pass measured, and ruled and proposed nothing. One reader judged every row, and nobody has read them again. What most rests on that judgement is the four kinds of the 440 rulings, the kinds of the 245 faults, and what became of each loose end. `FINDINGS.md` says under Built how each was judged.

## Context

- **The handoff's counts held.** Its 31,558 and 21,216 lines, 11,984 of them under an Appendix heading in 33 handoffs, 168 deviations, 86 open items, 40 lines in the retrospectives and 316 commits came out the same. With spike 9's own handoff there are 31,752 lines. Its 431 rulings are 440 with the entries that came with pull request 92.
- **About 300 rows in the skills logs** are 294 runs, once the logs whose heading holds a date are read too (deviation 2).
- **Four things the record doesn't show,** though a measure asks for them: whether the start of a pass waited for Erik's yes, when a card was put and answered, what a look-over found on 55 pull requests, and what four of the nine expert reviews had read before their own lists. The tables say "not shown" there.
- **The kept eval results were read in Erik's clone.** They are in no other, so their rows can't be checked from the repo.

## Constraints

- **Scope.** Only the paths of check 1 changed.
- **No eval was run,** and no spec, test or service.
- **GitHub was read only,** but for this pass's own pull request.
- **The JasperFx AI skills** were not opened or run. The tables name them, and say how often they ran and whether the run changed something.
- **Nothing is ruled or designed,** and no issue was drafted, since no gap in a JasperFx product was looked for or found.

No skill was run in this pass.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| - | None | - | Nothing | - |

## Summary

The record shows most of the time in pull requests that wait: 56.8 hours for handoffs and 78.8 for passes, with 20.5 more before a pass's first commit. 35 of the 36 freezes that ruled anything ruled only what was already answered or cheap to undo. Look-overs found 78 of 245 faults, while 61 runs of `handoff-lint` and 218 of CI found none. Of 52 faults of the trade and of messages, 22 came to light 2 to 13 passes later, 18 of them past an expert's review. Six kinds of work that repeat are done by nothing written, and no plan had an expert's check before its freeze.

Of 69 numbers in the retrospectives, 48 are the same here, and `FINDINGS.md` names the other 21.

### Verified

Each check ran on Erik's PC from the repo root, on `7c3e315`, in Git Bash. `DOTNET_NOLOGO=1` and `DOTNET_CLI_TELEMETRY_OPTOUT=1` were set for every `dotnet` command, and `$T` is an empty temporary folder. The others are:

```sh
D=spikes/09-the-process-by-its-record
BASE=7ad7a7c730b1b970a1efaff6887d3c33a1bf0aa5
STEP2=3bb9ea26836b4f512875e62547649abb49dbf337
```

1. **The paths.** Only this report and the spike's folder.

```text
$ git diff --name-only $BASE...HEAD
docs/handoffs/spike-9-report.md
spikes/09-the-process-by-its-record/Count.cs
spikes/09-the-process-by-its-record/FINDINGS.md
spikes/09-the-process-by-its-record/pulls.json
spikes/09-the-process-by-its-record/tables/1-bodies.tsv
spikes/09-the-process-by-its-record/tables/1-work.tsv
spikes/09-the-process-by-its-record/tables/2-passes.tsv
spikes/09-the-process-by-its-record/tables/3-rulings.tsv
spikes/09-the-process-by-its-record/tables/4-checks.tsv
spikes/09-the-process-by-its-record/tables/4-faults.tsv
spikes/09-the-process-by-its-record/tables/4-lookovers.tsv
spikes/09-the-process-by-its-record/tables/4-reviews.tsv
spikes/09-the-process-by-its-record/tables/4-trials.tsv
spikes/09-the-process-by-its-record/tables/5-by-hand.tsv
spikes/09-the-process-by-its-record/tables/5-evals.tsv
spikes/09-the-process-by-its-record/tables/5-skills.tsv
spikes/09-the-process-by-its-record/tables/6-claims.tsv
spikes/09-the-process-by-its-record/tables/6-deviations.tsv
spikes/09-the-process-by-its-record/tables/6-findings.tsv
spikes/09-the-process-by-its-record/tables/6-open-items.tsv
spikes/09-the-process-by-its-record/tables/6-retros.tsv
```

2. **The program.** It exits 0, a second run prints the same lines, and so does `FINDINGS.md`.

```text
$ dotnet run $D/Count.cs > $T/first.txt
$ echo $?
0
$ dotnet run $D/Count.cs > $T/second.txt
$ echo $?
0
$ diff --strip-trailing-cr $T/first.txt $T/second.txt
$ echo $?
0
$ awk '/^```text/{f=1;next} /^```/{f=0} f' $D/FINDINGS.md > $T/note.txt; sed 1d $T/first.txt | diff --strip-trailing-cr - $T/note.txt
$ echo $?
0
$ wc -l < $T/first.txt
592
```

3. **The sources.** Each row of each table has one that exists.

```text
$ grep "rows without a source" $T/first.txt
1-bodies.tsv: 92 rows, rows without a source: 0
1-work.tsv: 192 rows, rows without a source: 0
2-passes.tsv: 37 rows, rows without a source: 0
3-rulings.tsv: 440 rows, rows without a source: 0
4-checks.tsv: 3 rows, rows without a source: 0
4-faults.tsv: 146 rows, rows without a source: 0
4-lookovers.tsv: 37 rows, rows without a source: 0
4-reviews.tsv: 9 rows, rows without a source: 0
4-trials.tsv: 38 rows, rows without a source: 0
5-by-hand.tsv: 6 rows, rows without a source: 0
5-evals.tsv: 15 rows, rows without a source: 0
5-skills.tsv: 3 rows, rows without a source: 0
6-claims.tsv: 69 rows, rows without a source: 0
6-deviations.tsv: 168 rows, rows without a source: 0
6-findings.tsv: 231 rows, rows without a source: 0
6-open-items.tsv: 86 rows, rows without a source: 0
6-retros.tsv: 40 rows, rows without a source: 0
```

4. **The tables of measures 2 to 5 after `STEP2`.** One row changed, which deviation 3 explains. `STEP2` has no table of measure 6.

```text
$ git diff --stat $STEP2..HEAD -- $D/tables/2-* $D/tables/3-* $D/tables/4-* $D/tables/5-*
 spikes/09-the-process-by-its-record/tables/5-by-hand.tsv | 2 +-
 1 file changed, 1 insertion(+), 1 deletion(-)
$ git diff --name-only $BASE..$STEP2 | grep -c tables/6-
0
```

5. **No machine name and no path of the PC.**

```text
$ grep -niE "$(hostname)|\b[A-Z]:[\\\\/][A-Za-z]|/c/[A-Z]|[\\\\/][U]sers[\\\\/]" $(git diff --name-only $BASE...HEAD)
$ echo $?
1
```

6. **The headings, and the words** under Finding, at most 150, and under "For the model", at most 500.

```text
$ awk '/^```/{f=!f} !f&&/^## /' $D/FINDINGS.md
## Question
## Built
## Measured
## Finding
## For the model
## For JasperFx
## Posts
$ awk '/^## /{f=($0=="## Finding")} f&&!/^## /' $D/FINDINGS.md | wc -w
148
$ awk '/^## /{f=($0=="## For the model")} f&&!/^## /' $D/FINDINGS.md | wc -w
479
```

7. **The retrospectives.** As many rows in the table of differences as numbers that differ.

```text
$ grep -c "^differs: " $T/first.txt
21
$ grep -cE "^\| [1-6] \| " $D/FINDINGS.md
21
```

8. **CI,** on the last commit before this Summary.

```text
$ gh run view 52397933028 --json headSha,status,conclusion,url --jq "[.headSha,.status,.conclusion,.url]|.[]"
7c3e315911e269693d423f28f2f67f574f3d8c35
completed
success
https://github.com/erikshafer/CritterCabs/actions/runs/52397933028
```

### Deviations

1. **Four checks, a seventh kind and "not said" were added to measure 4.** Faults were also found by the pass's own reading, by runs of the skill's evals, by the expert review of the decisions and by the check of a drafted issue. 20 faults are of none of the six kinds. For 7 the record doesn't say what found them.
2. **`Count.cs` was mended after `STEP2`.** Its pattern skipped the four skills logs whose heading reads "Time (UTC, 2026-12-23)". Measure 5 had 277 runs of 43 skills in 29 reports, and has 294 of 46 in 33.
3. **One row of measure 5 was mended after `STEP2`.** `5-by-hand.tsv` said 24 passes placed their edits by a throwaway script, and the reports name 23.
4. **`1-work.tsv` changed after `STEP2`.** The form of a retrospective is written in `docs/retros/README.md`, which was closed until then, and two counts were mended: 23 passes for the edits, and 32 eval runs, not 30.
5. **Measure 6 has three outcomes more than the handoff's five:** settled in the docs or the code only, said in a later retrospective to be settled, and nothing was left open. Without them those rows would read "nothing".
6. **"Every finding in a report" was taken as every point under its Context,** 231 in all. Most were judged from their opening lines, and not from their full text. Findings that stand only in a spike's note are not among them.
7. **The number of CI runs is a row in a table,** read from GitHub on 2026-12-28, since the program uses no network.
8. **The program's output is not pasted here a second time.** It is in `FINDINGS.md`, and check 2 compares the two.
9. **The table files were written with throwaway Python scripts outside the repo,** which held each row as it was judged and stopped on a source line that isn't there.

### Spent against projected

- **Wall-clock:** About 34 minutes, from 21:49 UTC, against about two hours.
- **Compute:** As projected: a program of a few seconds, one round of calls to GitHub, and short CI runs.
- **Erik's attention:** None until the pull request, as projected.
- **Context and tokens:** One long session, which was summarized on the way, as projected. Tokens were not measured.
- **The record:** This report, one program, `pulls.json`, 17 table files, a findings note, and one pull request of five commits, as projected.
- **Scope:** As projected.
- **Account usage:** One session, no subagents and no run of an eval, as projected.
