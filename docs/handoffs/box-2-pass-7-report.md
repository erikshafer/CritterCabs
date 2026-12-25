# Box 2 · pass 7 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Apply the handoff's patch to the four files with its command in Git Bash, check their 4 hashes, and commit them.
3. Make the edits in the three docs files from the handoff's own lines, with 2026-12-24 as the day. Compare the changed lines with the handoff's, and commit them.
4. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on Marten's indexes, documents and projections, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 3 to 10 minutes. Box 2's pass 5, the last pass that changed Fleet's code, took about 3 minutes from the plan's commit to its report.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** One new file, this report, and 7 edited ones, in about four commits on one branch, with one pull request.
- **Scope:** The 8 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
