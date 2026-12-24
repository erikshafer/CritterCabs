# Box 2 · pass 5 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their 2 hashes, and commit them.
3. Apply the handoff's patch to the three files with its command, check the other 3 hashes, and commit them.
4. Make the edits in the three docs files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
5. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
6. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
7. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
8. Review the placed code with the JasperFx AI skills on Wolverine's actors and HTTP endpoints, Marten's event streams, and Bobcat specs, and log each run.
9. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 3 to 10 minutes. Box 2's pass 4, the last pass that built a slice, took about 4 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** One new file, this report, and 8 edited ones, in about five commits on one branch, with one pull request.
- **Scope:** The 9 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
