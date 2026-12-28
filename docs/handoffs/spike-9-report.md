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
