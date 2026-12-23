# Box 1 · pass 10 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Make the folders, place Appendices A to L with the handoff's command in Git Bash, check their 12 hashes, and commit them.
3. Install critterstack 1.0.0 in its temporary folder and run the import once.
4. Run the two commands that add the ten outcomes, check the ten hashes, and commit the ten files.
5. Edit the five files, compare the changed lines with the handoff's, and commit them.
6. Run checks 1 to 7 in Git Bash, comparing outputs by `diff`, not by eye.
7. Read `handoff-lint`'s `SKILL.md` and follow it for a pass's work, over this handoff. That is check 8.
8. Review the placed code with the JasperFx AI skills on Event Modeling and Bobcat specs, and log each run.
9. Push the branch and open the pull request, so that the CI workflow runs. Then write the rest of the report, push it, and set the pull request's body to the Summary.

## Projected spend

- **Wall-clock:** 10 to 15 minutes. Pass 8, the last pass that only placed files, took about 2 minutes. This one also installs a tool, restores packages, builds, runs the specs, runs three skills and waits for CI.
- **Compute:** One tool install, one import, one restore and build, one spec run, one run of a single-file script, and two or three short CI runs. No Docker.
- **Erik's attention:** None until the pull request, then one read and one merge verdict.
- **Context and tokens:** One session, inside one context window.
- **The record:** 22 new files, five edited ones and this report, on one branch, with one pull request.
- **Scope:** The 28 paths that check 1 lists, and nothing else.
- **Account usage:** One short session, no subagents.
