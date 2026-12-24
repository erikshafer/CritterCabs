# Box 1 · pass 12 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A to F with the handoff's command in Git Bash, check the 6 hashes, and commit them.
3. Make the edits in the three files from the handoff's own lines, with 2026-12-23 as the day. Compare the changed lines with the handoff's, and commit them.
4. Run checks 1 to 6 and check 8 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 7.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on HTTP endpoints, Marten's event streams, projections and indexes, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 5 to 10 minutes. Pass 11, the last like pass, took about 4 minutes from the plan's commit to its report, with more files and more skills.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, and two or three short CI runs.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Two new files, seven edited ones and this report, in about four commits on one branch, with one pull request.
- **Scope:** The 10 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
