# Box 2 · pass 3 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A, B and C with the handoff's command in Git Bash.
3. Run the two imports, compare what they print with the handoff's lines, and run the two commands that put back what the import loses.
4. Write the 18 files of pending specs with the handoff's script, and apply its patch to the six files.
5. Check all 48 hashes, then commit.
6. Make the edits in the three files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
7. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
8. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
9. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
10. Review the placed code with the JasperFx AI skills on Event Modeling, its import and Bobcat specs, and log each run.
11. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 15 minutes. Box 2's pass 2, the last like pass, took about 3 minutes from the plan's commit to its report. This one has more files, two imports and a script.
- **Compute:** One tool install, two imports, one restore and build, one spec run with one PostgreSQL container, two runs of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 43 new files, this report among them, and 9 edited ones, in about four commits on one branch, with one pull request.
- **Scope:** The 52 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
