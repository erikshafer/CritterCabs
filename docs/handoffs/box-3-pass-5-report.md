# Box 3 · pass 5 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the twelve files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its thirty-three files with its command, check all 45 hashes, and commit the thirty-three.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-26 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye, and then `handoff-lint` for check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
7. Review the placed code with the JasperFx AI skills on actors, sagas, scheduled messages, error handling, durable messages, gRPC, HTTP endpoints, Marten's concurrency and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 20 minutes. Box 3's pass 4, the last like pass, took about 6 minutes from the plan's commit to its report. This one has 120 more tests to run, one of which takes 30 seconds, and more skills to read.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 8 new files, this report among them, and 41 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 49 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
