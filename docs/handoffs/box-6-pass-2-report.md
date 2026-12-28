# Box 6 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the two files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its twelve files with its command, check all fourteen hashes, and commit the twelve.
4. Make the edits in the four docs files from the handoff's own lines, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
8. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 8 to 20 minutes. Box 6's pass 1, the last like pass, took about 8 minutes, with a suite of 2 minutes 10 seconds.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 3 new files, the two from the appendices and this report, and 16 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 19 paths of check 1.
- **Account usage:** One session, no subagents.
