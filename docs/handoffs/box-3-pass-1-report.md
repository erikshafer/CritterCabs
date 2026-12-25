# Box 3 · pass 1 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the twelve files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its three files with its command, check all 15 hashes, and commit the three.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-24 as the day, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Review the placed code with the JasperFx AI skills on sagas, HTTP endpoints, event streams, projections and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 15 minutes. Box 2's pass 7, the last pass that changed a service's code, took about 3 minutes from the plan's commit to its report. This one places more files and has more specs to report.
- **Compute:** One restore and build, one spec run with two PostgreSQL containers, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Eight new files, this report among them, and 11 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 19 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
