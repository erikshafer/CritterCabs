# Box 7 · pass 1, revised — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the two files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its two files with its command, check all four hashes, and commit the two.
4. Make the edits in the four docs files from the handoff's own lines, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 7 to 15 minutes. The first run of this pass took about 5 minutes and stopped at check 5. Box 6's pass 2, the last like pass that ran to its end, took about 7.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None in the pass, since Docker is running. The merge needs none either, if the look-over finds that the five conditions hold.
- **Context and tokens:** The same session as the first run and the rehearsal, inside one context window.
- **The record:** 3 new files, the two from the appendices and this report, and 6 edited ones, in five or six commits on one branch, with one pull request.
- **Scope:** The 9 paths of check 1.
- **Account usage:** One session, no subagents.
