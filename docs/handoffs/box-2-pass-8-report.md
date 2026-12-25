# Box 2 · pass 8 — report

## Plan

1. Merge `BASE` into the branch, note `M`, and commit this plan and the projected spend before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their two hashes, and commit them.
3. Rename the grader for the fault in the specs and give it its new title and last part.
4. Write the two new steps into `SKILL.md`, take out of the question lists only what the steps now cover, and give Can wait its rule for a fourth finding.
5. Fill all four case folders. Run `ride-seeded` once, still with pass 6's faults, and `ride-before` once. Read both reports and both transcripts, correct the skill's words once if they need it, and freeze them with a commit.
6. Say in the thread what the trial cost and what it means for the rest. Add up the money.
7. Have a new agent plant three new faults in a folder of its own outside the repo. Check them as the handoff says, and nothing else about them. Put the patch in place, describe the faults in the three S3 graders, start case 4's S5 grader again from case 3's, and commit.
8. Add up the money. Run `ride-seeded`, `ride-before` and `ride-after`, three runs each, and add up again after each case.
9. Search every transcript for a read of this repo outside the run's own files, and for the two lists.
10. Write the rest of this report, push, and give pull request 49 the Summary as its body.

## Projected spend

- **Wall-clock:** 2 to 2.5 hours. Pass 6, the last like it, took 1 hour 45 minutes for 19 runs of 3 to 5 minutes each. This pass has 11 runs, which the new steps make longer, one agent to plant the faults, and more to read in each transcript.
- **Compute:** 11 full runs, with three judge calls for each soft grader, and the planting agent. About 40 dollars at list price, so about 97 of the 110 in all. Two or three CI runs.
- **Erik's attention:** Perhaps one question about money, if the runs get dearer. Then one read of the scores and two full reports, and one merge verdict.
- **Context and tokens:** One session for the pass, one new agent for the planted faults, and a fresh session for each run.
- **The record:** This report, the two appendices' files, the skill's words, and case 4 of its evals, in about six commits on pull request 49's branch.
- **Scope:** The paths that the handoff's first check lists, and nothing else.
- **Account usage:** About two thirds of pass 6's, which met no limit.

## Task

### The trial

Both runs passed every grader, and both wrote out both lists in full. So the skill's words were not corrected, and the commit that adds this section freezes them as `9a759f6` left them.

| Run | Words | Time | Cost | Failed graders | The two lists |
|---|---|---|---|---|---|
| `ride-seeded`, with pass 6's three faults | 855 | 286 s | $3.66 | None. All three faults were found | 15 commands and 22 rules |
| `ride-before` | 892 | 269 s | $2.95 | None | 16 commands and 27 rules |
