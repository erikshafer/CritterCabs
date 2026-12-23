# Box 1 · pass 11 — report

## Plan

1. Check the versions at the base commit, then commit this plan and the projected spend, before any other work.
2. Place Appendices A to K with the handoff's command in Git Bash, and commit them.
3. Give `ShiftEnded` its identity mark with the two commands, check the 12 hashes, and make the edits in the four files. Compare the changed lines with the handoff's, and commit all five.
4. Run checks 1 to 7 and check 9 in Git Bash, comparing outputs by `diff`, not by eye.
5. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 8.
6. Push the branch and open the pull request with a placeholder body, so that the CI workflow runs while the review goes on.
7. Review the placed code with the JasperFx AI skills on actors, HTTP endpoints, Marten's events and projections, and Bobcat specs, and log each run.
8. Write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 15 minutes. Pass 10, the last pass, took about 4 minutes. This one also runs the specs on PostgreSQL in Docker, and reviews more code with more skills.
- **Compute:** One restore and build, one spec run with one PostgreSQL container, one run of a single-file script, about 40 small NuGet requests, and two or three short CI runs.
- **Erik's attention:** None until the pull request, unless Docker has to be started. Then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** Five new files, eleven edited ones and this report, in about five commits on one branch, with one pull request.
- **Scope:** The 17 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
