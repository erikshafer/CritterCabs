# Box 3 · pass 8 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the four files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its 20 files with its command, check all 24 hashes, and commit the 20.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on Wolverine's actors, its event-sourced sagas, its HTTP endpoints, its gRPC support and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 12 minutes. Box 3's pass 7, the last like pass, took about 5 minutes from the plan's commit to its report. This one has seven files more, and 32 more tests that run.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 1 new file, this report, and 27 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 28 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
