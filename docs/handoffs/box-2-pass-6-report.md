# Box 2 · pass 6 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their 2 hashes, and commit them.
3. Give the skill's folder its `plugin.json` and a `SKILL.md` with only its front matter, and run the throwaway case `case-0` once on `claude-haiku-5-5`. If it cannot run, stop with a report. If it passes, delete it.
4. Write the cases `ride-rule`, `ride-before` and `ride-after` in `case-1` to `case-3`, with their graders. Try the pattern graders on hand-made reports, which costs nothing, before any paid run. Fill the case folders from git.
5. Run `ride-rule` once, without the skill's words, and say in the thread what it cost and how long it took. Add up the money, and check it against the 100 dollars.
6. Write `SKILL.md` and its four question lists.
7. Run `ride-before` and `ride-after` once each, read both reports and transcripts, and improve the skill. Three such rounds at most, with the money checked after each.
8. Freeze the skill's words with a commit. Have a new agent plant the three faults in a copy of `f030c35`'s files outside the repo, and write the case `ride-seeded` in `case-4`.
9. Run all four cases three times each, in the background, with nothing changed between the runs.
10. Search every transcript for a read of this repo outside the run's own folder, on disk or on the web.
11. Run the checks, write the rest of this report, push, and open the pull request with the Summary as its body.

## Projected spend

- **Wall-clock:** 3 to 4 hours, nearly all of it waiting for runs. The last pass that brought in a skill, box 1's pass 8, took about 2 minutes, but it ran no model. The handoff's 6 minutes a run gives about 2 hours for 19 runs, and the rest is writing, reading transcripts and the judge's calls.
- **Compute:** One tiny run and up to 19 full ones, with three judge calls for each soft grader. The cap is 100 dollars at list price. One CI run or two.
- **Erik's attention:** At most one command to type, if Claude Code does not trust the repo yet. Then one read of the scores and two full reports, and one merge verdict.
- **Context and tokens:** One session for the pass, one new agent for the seeded faults, and a fresh session for each run.
- **The record:** This report, the two appendices' files, and the skill with its lists, cases and graders, in about six commits on one branch, with one pull request.
- **Scope:** `docs/skills/expert-review/`, `.claude/skills/expert-review/` and this report, and nothing else.
- **Account usage:** The largest of any pass so far. The runs draw on the Claude plan, and could meet its limit.
