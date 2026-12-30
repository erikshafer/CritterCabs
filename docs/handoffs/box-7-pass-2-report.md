# Box 7 · pass 2 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the three files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its two files with its command, check all five hashes, and commit the two.
4. Make the edits in the four docs files from the handoff's own lines, with the day from PowerShell's Central Standard Time, and commit them.
5. Run checks 1 to 5 in Git Bash, comparing outputs by `diff`, not by eye.
6. Run `handoff-lint` for check 6, and look at check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Start the AppHost and the simulator for check 8, read its log, and stop the AppHost.
9. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
10. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 20 minutes. Pass 1 of this box, revised, the last like pass, took about 6. This one's suite is about a minute longer, and this session is new to the code.
- **Compute:** One build, one run of the suite with its PostgreSQL containers, one run of a single-file script, one run of the AppHost of a few minutes, and two or three short CI runs.
- **Erik's attention:** None in the pass, since Docker is running. The merge needs his yes, since this pass works around a gap in Wolverine.
- **Context and tokens:** One new session, inside one context window.
- **The record:** 4 new files, the three from the appendices and this report, and 6 edited ones, in five or six commits on one branch, with one pull request.
- **Scope:** The 10 paths of check 1.
- **Account usage:** One session, no subagents.
