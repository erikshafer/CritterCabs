# Box 4 · pass 3 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place `TryAgainAfterAClash.cs` from the handoff's appendix with its command in Git Bash, and commit it.
3. Apply the handoff's patch to its four files with its command, check all five hashes, and commit the four.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye. While the tests run, watch the processes called `CritterCabs.Fleet` from outside, to see whether the test's kill ends a copy of Fleet on Windows.
6. Run `handoff-lint` for check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 8 to 20 minutes. Box 4's pass 2, the last like pass, took about 5 minutes from the plan's commit to its report. This one places and patches fewer files, but its new test runs longer, and the kill has to be watched on Windows, where the handoff was not tried.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs. Perhaps one more start of the company, if the suite's run doesn't show what the kill did.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 2 new files, `TryAgainAfterAClash.cs` and this report, and 7 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 9 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
