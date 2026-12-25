# Box 3 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the fifteen files from the handoff's appendices with its command in Git Bash, and commit them.
3. Delete the two copies of the list of zones, and commit that.
4. Apply the handoff's patch to its twelve files with its command, check all 27 hashes, and commit the twelve.
5. Make the edits in the four docs files from the handoff's own lines, with 2026-12-25 as the day, and commit them.
6. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
7. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
8. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
9. Review the placed code with the JasperFx AI skills on gRPC, message handlers, local queues, projections and Bobcat specs, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 15 minutes. Box 3's pass 1, the last like pass, took about 4 minutes from the plan's commit to its report. This one places more files, and has a third test project.
- **Compute:** One restore and build, one spec run with three PostgreSQL containers, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 12 new files, this report among them, 20 edited ones and two deleted, in about six commits on one branch, with one pull request.
- **Scope:** The 34 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
