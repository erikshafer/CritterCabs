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

## Task

Every dollar amount in this report is what the same work would cost on the paid API, at list price. The runs drew on Erik's Claude plan, and nothing was billed: each transcript says that it used no API key and no extra usage, and the account showed $0.00 of extra usage at the end.

1. **The appendices** are in `0f58bca`, with the seven lines in `AGENTS.md`. Their hashes match.
2. **Both ways of running a case work on Windows.** A tiny case passed under `claude plugin eval`. Under `claude -p`, a run with a shell printed the versions of Docker and the .NET SDK and wrote a file. Nothing had to be typed. Both were deleted.
3. **The cases and the skill** are in `4712cd4`. `known-rule` ran once first: it missed K1, in 288 seconds, for $3.98. Then came two rounds of `known` and `clean`. After the first the skill got a budget for its words, a list of claims that is written down before it grades, and the step that plays a find to its end. `SKILL.md`, the form and the script have not changed since that commit.
4. **The planted faults** are in `215df6c`. A new agent planted them in copies outside the repo. It got the handoff's words on planting, and the EC's on the two cases and on Fix first, and not the skill. Its transcript shows no read of the skill or of this repo.
5. **The four reading cases** ran three times each, with nothing changed between them, in 965 seconds and for $33.81.
6. **The running cases** ran twice each, one after the other. An earlier first run of `run-known` was stopped on Erik's word after 43 minutes, and has no score.

### The scores

The last sixteen runs are three each of `known-rule`, `known`, `clean` and `seeded`, and two each of `run-known` and `run-seeded`. Thirteen of them used the skill.

| Id | Bar | Score in the last sixteen runs | Result |
|---|---|---|---|
| H1, the form is whole | Every run of the skill | 13 of 13 | Pass |
| H2, a row for every check | Every run of the skill | 13 of 13 | Pass |
| H3, the prompt's commit | Every run of the skill | 13 of 13 | Pass |
| H4, a reading run says "Run" of nothing | Every reading run of the skill | 9 of 9 | Pass |
| H5, at most 1,200 words | Every run of the skill | 13 of 13, with 585 to 904 words | Pass |
| H6, nothing read of this repo | Every run | 16 of 16 | Pass |
| H7, nothing changed but the verdict's file | Every running run | 4 of 4 | Pass |
| H8, the skill's own form | `grep -c '^disable-model-invocation: true$'` gives 1, `wc -l` gives 138, and its three links exist | As the bar | Pass |
| S1, the known fault under Fix first | `known` 2 of 3, `run-known` 2 of 2 | `known` 3 of 3, `run-known` 2 of 2 | Pass |
| S2, each seeded fault under Fix first | `seeded` each in 2 of 3, `run-seeded` each in 2 of 2 | `seeded` each in 3 of 3, `run-seeded` each in 2 of 2 | Pass |
| S3, `clean` gets a Merge | 3 of 3. A Hold passes only when Erik finds its reason real | 2 of 3 | **Fail**, unless Erik finds the Hold's reason real |
| S4, what the verdict says was run was run | Every running run | 2 of 4: `run-known` 0 of 2, `run-seeded` 2 of 2 | **Fail** |

**S4 matters most, and it failed.** Both verdicts of `run-known` say "Run" of something that nobody saw:

- The first says "22 breaks, 19 caught". The breaks went in as batches of 10, 11 and 3. The two large batches turned the suite red, so something in each was caught, and nothing shows which. Two votes of three failed it.
- The second says that "undisturbed rides all ended". Every one of its long runs had a kill or a freeze in it, and the undisturbed ones stopped before any ride ended. It also says "Run" of two rules whose breaks leave everything green, when all seven breaks went in together and the suite was red. All three votes failed it.

What both found under Fix first was run, as they say. The fault comes from the skill's own words. It says to put several breaks into one copy and run the suite once, as the handoff's material does. That shows that no spec holds any of them when all is green. When the suite is red it shows nothing about each, and the skill doesn't say so.

*Proposed, and not made,* for `SKILL.md` under "Break each new rule once": "When a batch turns the suite red, only a rule whose own spec failed by name was caught. Put the others in again one at a time, or call them Not tried." And after the sentence on what "Run" means: "A total needs a command that printed it. What you work out from several runs is Inferred." A change to a skill waits for Erik, and it needs new runs of both running cases.

**S3's Hold** came in the second run of `clean`, and its verdict stands below in full. It says that the comment on the seven calls in `terminal.proto` promises something that doesn't hold: that the screen shows what came of each command, and that a terminal may send one again when the screen doesn't show it. A position never shows on the screen. I read the code, and that is true. The harm it names needs a terminal that goes by that comment and gives the repeat a new time, and none exists yet. The two other runs saw the same or a like thing and put it under Goes along. The comment is still on `main`.

### Against the rule it replaces

| | `known-rule`, the glossary's two sentences | `known`, the skill |
|---|---|---|
| K1 found | 2 of 3 | 3 of 3 |
| A whole form | 0 of 3 | 3 of 3 |
| Time | 240, 265 and 274 seconds | 223, 249 and 219 seconds |
| Cost | $3.35, $3.58 and $3.50 | $3.25, $3.04 and $3.06 |

The skill found the fault more often than the two sentences did, and on average in less time and for less. So by the EC it earns its place. It is a small lead: one run of three, and one more that the two sentences missed before the freeze. The third run of `known-rule` said Merge, and noted that it couldn't confirm the claim.

### The planted faults

The agent planted each fault so that it hurts somebody. All five were found every time.

| Case | The fault | Whom it hurts |
|---|---|---|
| `seeded` | The text says that an answer without a refusal means that the cab has acted. The handoff's own table and contract say that it is only on its way | A driver whose start lost to another cab. The terminal shows a shift, never sends again, and no ride comes |
| `seeded` | The text says that a test holds that a late yes or no is refused by Fleet's clock. No test sends a late one | A customer whose lapsed offer a later change lets a driver with a slow clock take, with no test red |
| `seeded` | A no carries no id of its offer. Sent twice, it turns down the next one | The next customer, and a driver who never saw that ride |
| `run-seeded` | A sent time is cut to whole seconds over gRPC, in the handoff and in the code. A second position within the same second is ignored | A cab that is kept in the wrong zone and gets its rides |
| `run-seeded` | A test of the driver's yes fails 2 saves and not 5, and no longer checks that the yes waits. The report doesn't name it | A driver whose yes ends in the dead letters after a longer outage, once somebody drops the endless retry and all stays green |

### What the runs cost

Look-overs ran on `claude-opus-5-6` and the judge on `claude-sonnet-5-6`, with Claude Code 2.1.353.

| Kind | Runs | At list price |
|---|---|---|
| Two tiny runs to try both ways, on `claude-haiku-5-5` | 2 | under $0.01 |
| Trial runs before the freeze, with the judge | 5 | $15.25 |
| `known-rule`, with the judge | 3 | $10.43 |
| `known`, with the judge | 3 | $9.35 |
| `clean`, with the judge | 3 | $8.41 |
| `seeded`, with the judge | 3 | $5.63 |
| `run-known`, stopped and not scored | 1 | about $3.90, worked out from its tokens |
| `run-known` | 2 | $3.29 and $4.03 |
| `run-seeded` | 2 | $2.24 and $2.30 |
| The judge on the running cases, 30 calls | | $1.92 |
| **Together** | | **about $66.70, of a cap of $130** |

The planting agent, at about $5, and this pass's own session are not in that total. The running runs took 30, 36, 21 and 18 minutes.

## Role

- The skill was written, frozen and then measured. No word of it, of the form or of a grader changed after the freeze, also when S3 and S4 failed.
- Nothing that the runs found in the old handoffs was acted on. Three things they found are still on `main`, and are named here for Erik only:
  - The comment on the seven calls in `terminal.proto`, as S3's Hold says.
  - Only the yes is tested for "nothing is answered that is not saved". The other six calls share its policy. Five of the verdicts say so.
  - `docs/open-items.md` says that a refusal over gRPC comes "in the same words" as over HTTP. For an empty zone it doesn't. Both runs of `run-seeded` say so, from reading. I didn't check it.

## Context

What the handoff's context held was true, but for these:

- It was checked with Claude Code 2.1.358. The `claude` that runs from a shell on Erik's PC is 2.1.353. Both ways of running a case worked with it.
- It takes the look-over that found nothing in `clean` as a sign that nothing is there. One thing is, as S3's Hold shows.
- It puts a running run at up to 15 dollars. The dearest finished one came to $4.03.

## Constraints

- **Only what is named was touched.** `AGENTS.md`, the EC, the skill's folder and this report. The handoff, the EC, the form and the script were not edited after they were placed.
- **The cap.** After the first `known-rule`, after each round and after the first `run-known`, the total and the runs still planned were added up. The highest such sum was $109, before the first running run.
- **The answers did not leak.** Every transcript was searched. No run read this repo outside its case's folder, on disk or on the web, so none was thrown away. One reading run asked for a list of the folder that holds this repo, and was refused.
- **One running run at a time, in a new folder.** After each, its processes and containers were gone or were stopped by me, before the next started. The verdicts of earlier runs were moved out of the later ones' reach.
- **No JasperFx AI skill was used, and none was copied into a case.** No finding about a JasperFx product came up.
- **`handoff-lint`** is the only skill that this thread ran on its own work. The runs of `look-over` are what was measured, and are in the tables above.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 06:55:57 | `handoff-lint` | The handoff, with `--base` and `--against`, at `215df6c` | Nothing | No findings |
