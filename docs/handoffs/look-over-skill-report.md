# Look-over skill — report

## Plan

1. Commit this plan and the projected spend before any other work, on the branch `look-over-skill/the-skill`, from `BASE`, which is `0fca76e7954357f88e3dea39660a4210e9323789`.
2. Place Appendices A, B and C with the handoff's command in Git Bash, check their hashes, add the lines in `AGENTS.md`, and commit.
3. Try both ways of running a case on this PC with `claude-haiku-5-5`: a throwaway `case-0` under `claude plugin eval`, and a throwaway folder outside the repo under `claude -p`. Stop if either doesn't work. Delete both.
4. Write the cases `known-rule`, `known` and `clean` with their graders, and the prompt of `run-known`. Fill their folders from git. Run `known-rule` once, read it, and say in the thread what it cost and how long it took.
5. Write `SKILL.md` from the handoff's material.
6. Run `known` and `clean` once each, read both verdicts and both transcripts, and improve the skill. Two such rounds at most, with the total held against the cap after each.
7. Freeze the skill's words with a commit. Then have a new agent plant the faults of `seeded` and `run-seeded`, in copies outside the repo. Write those two cases with their graders.
8. Run the four reading cases, three runs each, with nothing changed between them.
9. Run `run-known` once, say in the thread what it cost and how long it took, and hold the rest against the cap. Then run it again, and `run-seeded` twice, one after the other, with each run's processes and containers gone before the next.
10. Search every transcript for a read of this repo outside its case's folder. Grade the running cases with the judge, three votes for each criterion.
11. Run the checks, write the rest of this report, push, and open the pull request with the Summary as its body.

## Projected spend

- **Wall-clock:** 3 to 5 hours. The last pass that wrote a skill and measured it, box 2's pass 6, took 1 hour 45 minutes for 19 reading runs of 3 to 5 minutes. This one has 17 reading runs over larger folders, and 4 running ones that build and start the company, which nobody has timed yet.
- **Compute:** 21 runs on `claude-opus-5-6`, the judge's calls on `claude-sonnet-5-6`, two tiny runs on `claude-haiku-5-5`, and one planting agent. Reading runs at 3 to 4 dollars and running ones at up to 15 come to 90 to 125 dollars at list price, under the cap of 130. One or two CI runs.
- **Erik's attention:** At most one command to type, if Claude Code doesn't trust the folder, and perhaps one question about money. Then one read of the scores and three verdicts, and one merge verdict.
- **Context and tokens:** One session for the pass, which may be summarized once, one new agent for the planted faults, and a fresh session for each run.
- **The record:** This report, three appendix files, the lines in `AGENTS.md`, and the skill with its cases and graders, in about eight commits on one branch, with one pull request.
- **Scope:** `AGENTS.md`, `docs/skills/look-over/ec.md`, `.claude/skills/look-over/` and this report, and nothing else.
- **Account usage:** The largest of any pass so far, about twice box 2's pass 6. The runs draw on the Claude plan, and could meet its limit.
