# Box 5 · pass 1 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place the six files from the handoff's appendices with its command in Git Bash, and commit them.
3. Apply the handoff's patch to its six files with its command, check all twelve hashes, and commit the six.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-27 as the day, and commit them.
5. Run checks 1 to 6 in Git Bash, comparing outputs by `diff`, not by eye. While the tests run, watch the processes called `CritterCabs.Fleet` from outside, since the test that kills a copy of Fleet with twelve terminals open was not tried on Windows.
6. Run `handoff-lint` for check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs.
8. Review the placed code with the JasperFx AI skills that the handoff's constraint covers, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 8 to 20 minutes. Box 4's pass 3, the last like pass, took about 6 minutes from the plan's commit to its report. This one places and patches more files, and has more code to review.
- **Compute:** One build, one run of the suite with its PostgreSQL containers and the starts of the whole company inside it, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 7 new files, the six from the appendices and this report, and 9 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 16 paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
