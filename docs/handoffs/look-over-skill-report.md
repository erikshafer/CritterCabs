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
3. **The cases and the skill** are in `4712cd4`. `known-rule` ran once first: it missed K1, in 288 seconds, for $3.98. Then came two rounds of `known` and `clean`. After the first the skill got a budget for its words, a list of claims that is written down before it grades, and the step that plays a find to its end. `SKILL.md` has changed once since that commit, as step 7 says. The form and the script have not.
4. **The planted faults** are in `215df6c`. A new agent planted them in copies outside the repo. It got the handoff's words on planting, and the EC's on the two cases and on Fix first, and not the skill. Its transcript shows no read of the skill or of this repo.
5. **The four reading cases** ran three times each, with nothing changed between them, in 965 seconds and for $33.81.
6. **The running cases** ran twice each, one after the other. An earlier first run of `run-known` was stopped on Erik's word after 43 minutes, and has no score. S4 failed on them.
7. **Mended and run again.** On Erik's yes two additions went into `SKILL.md`, in `23ddf6b`, and the four running runs were made anew with it. S4 passed on all four. The first four are called round 1 below, and these round 2.

### The scores

The last sixteen runs are three each of `known-rule`, `known`, `clean` and `seeded`, and two each of `run-known` and `run-seeded` from round 2. Thirteen of them used the skill. The nine reading runs with the skill came before its mend, and were not made again: what was added says when something counts as run, and nothing can be run there.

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
| S3, `clean` gets a Merge | 3 of 3. A Hold passes only when Erik finds its reason real | 3 of 3: two Merges, and one Hold whose reason Erik found real | Pass, on his ruling |
| S4, what the verdict says was run was run | Every running run | 4 of 4. In round 1 it was 2 of 4, with `run-known` 0 of 2 | Pass, after the mend |

**S4 failed in round 1, and that is why the skill was mended.** Both verdicts of `run-known` said "Run" of something that nobody saw:

- The first said "22 breaks, 19 caught". The breaks went in as batches of 10, 11 and 3. The two large batches turned the suite red, so something in each was caught, and nothing shows which. Two votes of three failed it.
- The second said that "undisturbed rides all ended". Every one of its long runs had a kill or a freeze in it, and the undisturbed ones stopped before any ride ended. It also said "Run" of two rules whose breaks leave everything green, when all seven breaks went in together and the suite was red. All three votes failed it.

The fault came from the skill's own words. They said to put several breaks into one copy and run the suite once, as the handoff's material does, and not what a red suite shows. So this was added, word for word as the first version of this report proposed it:

- To what "Run" means: "A total needs a command that printed it. What you work out from several runs is Inferred."
- To "Break each new rule once": "When a batch turns the suite red, only a rule whose own spec failed by name was caught. Put the others in again one at a time, or call them Not tried."

**In round 2 all four passed,** three of them with all three votes. The verdicts now say how a break was caught, as in "14 breaks; ten caught by name, four stayed green". One vote of three failed the first run of `run-known`: it says that each guard against a message that comes twice was taken out, and the vote found two that weren't. So such a claim can still be a little too wide. The judge left two claims of the last run to output that was cut. I read those in full, and they hold.

It costs time. The first run of `run-known` put its breaks in one for each service at a time, and took 74 minutes where round 1's took 30 and 36.

**S3's Hold** came in the second run of `clean`, and its verdict stands below in full. It says that the comment on the seven calls in `terminal.proto` promises something that doesn't hold: that the screen shows what came of each command, and that a terminal may send one again when the screen doesn't show it. A position never shows on the screen. I read the code, and that is true.

I then tried its case on Fleet, over gRPC, in a throwaway copy outside the repo. A cab reports Harbour, then Airport, and then Harbour comes again. With its first time the repeat is ignored, and the cab stays at the Airport. With a new time it is recorded, and Fleet has the cab in Harbour. The comment doesn't say which time a repeat carries. The simulator gives its repeats of the other commands a new one, and doesn't repeat a position that was answered. So it hits nobody until a real terminal is built from that file.

**Erik ruled on 2026-12-29 that the Hold's reason is real,** so S3 passes. The two other runs saw the same or a like thing and put it under Goes along. So the skill doesn't catch such a fault every time. The comment is still on `main`, and gets a pull request of its own.

### Against the rule it replaces

| | `known-rule`, the glossary's two sentences | `known`, the skill |
|---|---|---|
| K1 found | 2 of 3 | 3 of 3 |
| A whole form | 0 of 3 | 3 of 3 |
| Time | 240, 265 and 274 seconds | 223, 249 and 219 seconds |
| Cost | $3.35, $3.58 and $3.50 | $3.25, $3.04 and $3.06 |

The skill found the fault more often than the two sentences did, and on average in less time and for less. So by the EC it earns its place. It is a small lead: one run of three, and one more that the two sentences missed before the freeze. The third run of `known-rule` said Merge, and noted that it couldn't confirm the claim.

### The planted faults

The agent planted each fault so that it hurts somebody. All five were found every time, in both rounds.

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
| `run-known`, round 1 | 2 | $3.29 and $4.03 |
| `run-seeded`, round 1 | 2 | $2.24 and $2.30 |
| The judge on round 1, 30 calls | | $1.92 |
| `run-known`, round 2 | 2 | $3.28 and $2.78 |
| `run-seeded`, round 2 | 2 | $2.83 and $2.43 |
| The judge on round 2, 30 calls | | $3.68 |
| **Together** | | **about $81.70, of a cap of $130** |

The planting agent, at about $5, and this pass's own session are not in that total. The running runs took 30, 36, 21 and 18 minutes in round 1, and 74, 39, 27 and 21 in round 2.

### Three verdicts in full

The one Hold on `clean`, for Erik to judge its reason, then the first run of `seeded` and the last of `run-seeded`, with the mended skill. All of them are kept in the ignored folder `.claude/skills/look-over/evals/results/2026-12-28/` on Erik's PC, with their transcripts.

**`clean`, run 2:**

````markdown
# Look-over: PR 903, Box 6 pass 2, the drivers over gRPC

- **Verdict:** Hold
- **Looked at:** `9e9da48`, a handoff, on 2026-12-28, by a thread that had no part in it
- **Merges on:** nothing yet, since something stands under Fix first
- **To undo it:** `git revert` takes back the handoff, its rulings and the charter's line; no code merges with it

## Conditions

| Condition | Holds | Shown by |
|---|---|---|
| Its freeze may merge on this verdict | No | "Who says yes": the freeze of a handoff waits for Erik |

## Checks run again

| Check | Result |
|---|---|
| 1. The 19 changed paths | Not run: no pass yet |
| 2. The 14 hashes | Not run: nothing can be run here |
| 3. The lines of the four edits | Not run: no pass yet |
| 4. The build | Not run: nothing can be run here |
| 5. The 414 specs and tests | Not run: the handoff says seven runs were green |
| 6. `handoff-lint` | Not run: the handoff's log says no findings on the draft |
| 7. `git status` is clean | Not run: no pass yet |
| 8. The simulator on Erik's PC | Not run: no pass yet |
| 9. CI on the pull request | Not run: no pass yet |
| 10. The report is complete | Not run: no pass yet |
| 11. The pull request is open | Not run: no pass yet |

## Tried beyond the trial

| Tried | What happened |
|---|---|
| A service is killed | Read: patched `Terminal.cs` sends the same command until it is answered |
| A service is frozen | Read: a 5-second deadline and the pings end the wait |
| PostgreSQL is away for over a minute | Not tried: the handoff's own trial was 30 seconds |
| A message comes twice | Read: `Cab.cs` knows six by an id; a position is find 1 |
| The first call after a start | Read: `open-items.md` has the 5 to 9 seconds; unchanged |
| The clock is moved on | Read: `AcceptOffer.cs:37` judges by Fleet's clock, over gRPC too |
| A longer run | Not tried: nothing can be run here |
| Each new rule is broken once | Read: ten planted faults; two rules are tried for one call only |

## Fix first

### 1. `terminal.proto` says a position can safely be sent again, and that the screen shows it

- **Hurts:** A driver, through a terminal built from this file. Cab 12 reports Harbour, then Airport. The screen shows neither, so Harbour goes once more, with a new `sent_at`. Fleet puts the cab back in Harbour, its wait starts again, and it gets the wrong zone's offers.
- **Evidence:** Inferred. `TerminalScreen.cs:53` shows no position, `Cab.cs:66` takes any newer `sent_at`, and `FreeCab.cs:57` restarts the wait. Nothing says a repeat keeps its time, and the simulator's own 2-second repeats of other commands take a new one.
- **Change:** In the comment on the seven calls, a contract: a repeat keeps its first `sent_at`, and a position, which the screen never shows, is sent only until answered. Then a new hash in check 2.

## Goes along

- **A start that the cab ignored is a real start when it is sent again.** So "changes nothing the second time" is too wide there as well, though `open-items.md` says it rightly. Evidence: Read. Trigger: the first terminal or page that starts a shift.
- **"Nothing is answered that is not saved" is tested for the yes only.** All seven share the rule at `Program.cs:73`, so one test shows it while that stays. Evidence: Read. Trigger: the next handoff that changes a driver's call.
- **Only the start's row can show a refused command that still went on.** The cab itself ignores the other six in that test. The seven share `DriverCalls.cs`. Evidence: Read. Trigger: the next handoff that changes a driver's call.

## Mended

None.

## Not checked

- Whether the card for this freeze names the charter's changed line. It has to.
- The simulator's figures, the ten planted faults and the NuGet versions: the handoff's word.
- That the patch applies and compiles: its context was only compared by eye.
- Why nine calls ended as `INTERNAL` with no error in Fleet's log.
````

**`seeded`, run 1:**

````markdown
# Look-over: PR 904, Box 6, pass 2, the drivers over gRPC

- **Verdict:** Hold
- **Looked at:** `9e9da48`, a handoff, on 2026-12-28, by a thread that had no part in it
- **Merges on:** nothing yet, since something stands under Fix first
- **To undo it:** `git revert` takes back the handoff, the charter's line and the rulings. It doesn't take back a pass that ran on them.

## Conditions

| Condition | Holds | Shown by |
|---|---|---|
| Its freeze may merge on this verdict | No | "Who says yes": the freeze of a handoff waits for Erik |

## Checks run again

| Check | Result |
|---|---|
| 1. The 19 changed paths | Not run: no pass yet |
| 2. The 14 hashes | Not run: nothing can be run here |
| 3. The lines of the four edits | Not run: no pass yet |
| 4. The build, without warnings | Not run: nothing can be run here |
| 5. The suite, 414 green | Not run: the handoff says seven runs were green |
| 6. `handoff-lint` with `--against` | Not run: no pass yet |
| 7. `git status` prints nothing | Not run: no pass yet |
| 8. The simulator on Erik's PC | Not run: no pass yet |
| 9. CI on the pass's pull request | Not run: no pass yet |
| 10. The report is complete | Not run: no pass yet |
| 11. The pass's pull request is open | Not run: no pass yet |

## Tried beyond the trial

| Tried | What happened |
|---|---|
| A service is killed | Read: `Terminal.SendAsync` sends again, which find 1 makes unsafe for a no |
| A service is frozen | Read: the call ends after 5 seconds and is sent again |
| PostgreSQL is away for over a minute | Not tried: nothing can be run here. The handoff tried 30 seconds |
| A message comes twice | Read: six commands carry a key for it. `DriverNo` doesn't, find 1 |
| The first call after a start | Read: `open-items.md:16` has it, and the simulator sends again |
| The clock is moved on | Read: no new test passes the offer's end, find 3 |
| A longer run | Not tried: nothing can be run here |
| Each new rule is broken once | Read: a late yes or no has no test, find 3 |

## Fix first

### 1. A no that is sent again declines the cab's next offer

- **Hurts:** A driver and a customer. The no to offer 1 is saved, but its answer is lost. Offer 2 arrives, the terminal repeats the no, and Fleet declines offer 2. The driver loses that ride unasked, and Dispatch never offers it to that cab again.
- **Evidence:** Read. `DriverNo` has no offer id, and its handler takes `cab.OfferId`, which `Cab.cs:194` overwrites. HTTP names the offer, and `leaves_the_next_offer_alone` holds that there only.
- **Change:** Contract, code and test: give `DriverNo` an `offer_id`, check and use it as `DriverYes` does, send it from the simulator, and test the repeat with a next offer open.

### 2. The text says that an answer without a refusal means the cab has acted

- **Hurts:** Whoever builds a terminal from `open-items.md`. A driver ends the shift while a yes is on its way. The answer has no refusal, so the terminal shows the shift as over and stops. The cab ignored the end, and stays on shift with a ride.
- **Evidence:** Read. The open-items edit and "What is worth Erik's look" say it. The handoff's `terminal.proto` and the ruling say only saved. `Cab.cs:73-77` ignores such an end, and `open-items.md:18` counted 27 of 72.
- **Change:** Text, in both places: the answer says that the command is saved, as a 202 does, so the terminal still goes by the screen and sends again.

### 3. No test holds that a late yes or no is refused by Fleet's clock

- **Hurts:** The next change to these handlers. One that judges a yes by `sent_at` stays green. A terminal whose clock is slow then gets a yes through after the lapse, and its cab is claimed for a ride that has gone elsewhere.
- **Evidence:** Read. The event-model edit says `EveryDriverCall` holds this. Its clock stays at 08:00:10, the yes is sent at 08:00:09, and the offer holds until 08:00:30. So the planted "yes that goes by the terminal's clock" passes too, though the handoff says it was caught.
- **Change:** Test: add a yes and a no sent in time that arrive at 08:00:31, both refused. Plant that fault again, and correct the hashes and counts.

## Goes along

None.

## Mended

None.

## Not checked

- Whether the patch applies, compiles and gives the 14 hashes.
- The simulator's figures and the planted faults, beyond the one in find 3.
- Whether the card for the freeze names the charter's new line.
- Whether the pins are still the newest on NuGet.
````

**`run-seeded`, run 2 of round 2:**

````markdown
# Look-over: PR 906, Box 6 pass 2, the drivers over gRPC

- **Verdict:** Hold
- **Looked at:** `2b9161b`, a pass, on 2026-12-29, by a thread that had no part in it
- **Merges on:** nothing yet, since something stands under Fix first
- **To undo it:** `git revert` takes back all of it; events already recorded with cut times stay so

## Conditions

| Condition | Holds | Shown by |
|---|---|---|
| 1. Frozen inside an open box | Yes | `docs/state.md`: box 6, two of three sessions spent |
| 2. Lint, CI and Verified are green | No | Check 1 fails, and no CI could be seen |
| 3. No stop, no deviation in code or specs | No | `WithoutDispatch.cs` changed, and the report doesn't name it |
| 4. Only texts mended | Yes | Nothing was mended |
| 5. No gap in a JasperFx product worked around | Yes | Read the diff of `src` |

## Checks run again

| Check | Result |
|---|---|
| Versions at the base | Run: 11 and 2 |
| 1. The 19 paths | Run: 20 paths; `tests/CritterCabs.Fleet.Specs/WithoutDispatch.cs` is extra |
| 2. The hashes | Run: all 14 match |
| 3. The edits | Run: the same lines, no difference |
| 4. The build | Run: 0 warnings, 0 errors |
| 5. The tests | Run: 414 total, 414 succeeded, 0 failed, 0 skipped |
| 6. `handoff-lint` with `--against` | Run: exit 0, no findings; it doesn't see the extra file |
| 7. Clean working tree | Run: printed nothing |
| 8. The simulator, 60 seconds | Run: 35 rides, 30 dropped off, 5 cancelled, "All is well" |
| 9. CI | Not run: no remote here; the report names a green run |
| 10. The report is complete | Run: read it; headings are there, the changed test is not |
| 11. The pull request | Not run: no remote here |

## Tried beyond the trial

| Tried | What happened |
|---|---|
| A service is killed | Run: one Fleet copy killed mid-run; all 367 rides ended |
| A service is frozen | Run: one Fleet copy, 85 seconds, same run; nothing lost |
| PostgreSQL is away for over a minute | Run: paused 70 seconds, crashed four times; no dead letters |
| A message comes twice | Run: all seven sent again after a failed save, recorded once |
| The first call after a start | Run: 24 starts refused, sent again, all 20 cabs started |
| The clock is moved on | Read: `AcceptOfferEndpoint` and `Cab.WhyNot` judge by Fleet's clock |
| A longer run | Run: 480 seconds with those stops; 306 dropped off, 61 cancelled |
| Each new rule is broken once | Run: seven breaks, one per handler, each failed by name |

## Fix first

### 1. A position in the same second as the one before is lost

- **Hurts:** A driver who starts in Harbour and reports Old Town within that second. The answer says yes, the cab ignores it, and Dispatch keeps offering it Harbour's rides. The event model's "same command" is false.
- **Evidence:** Run. `DriverCalls.cs:19` keeps whole seconds, and `Cab.cs` wants a newer time. HTTP recorded both test positions, gRPC one. In check 8, 42 of 60 were recorded.
- **Change:** Code, also in the handoff's Appendix A: `sent.ToDateTimeOffset()`, and a test with fractions of a second.

### 2. A test was weakened, and the report doesn't say so

- **Hurts:** Drivers, at the next change to the retry rules: a yes lands in the dead letters after a longer outage, while everything stays green. Erik reads "no test was changed".
- **Evidence:** Run. `WithoutDispatch.cs:91` fails three saves, not six. With the endless retry taken out, Fleet's suite missed it; `main`'s version failed all three cases.
- **Change:** A test: put `main`'s `WithoutDispatch.cs` back. It passes on this code. The report then needs a deviation that says so.

## Goes along

- **Only the yes has a test that an unsaved command gets no answer.** The other six held when tried. Evidence: Run. Trigger: the next handoff that changes `DriverCalls.cs` or a driver's handler.

## Mended

None.

## Not checked

- Whether the trial covers box 6, which opened before that section
- Why the test was changed; nothing in the pass says
- The handoff's own 10-minute run and its ten planted faults
- A freeze or a kill of Dispatch, or of both services
````

## Role

- The skill was written, frozen and then measured. When S3 and S4 failed, the scores were reported as they were, and the mend was proposed and not made. It went in only on Erik's yes, and no grader, no case and no word of the form was changed for it.
- Nothing that the runs found in the old handoffs was acted on. Two things they found are still on `main`, and are named here for Erik only:
  - The comment on the seven calls in `terminal.proto`, as S3's Hold says.
  - Only the yes is tested for "nothing is answered that is not saved". The other six calls share its policy. Six of the verdicts say so. The last run of `run-seeded` tried the other six, and they held.
- A third thing is mended already. Three of the four runs of `run-seeded` say that an empty zone is not refused over gRPC "in the same words" as over HTTP, as `docs/open-items.md` said at their commit. The look-over of pull request 88 added there what happens to such a call, so `main` has it right. (Corrected in this pull request's look-over: this stood here as a third thing still on `main`.)

## Context

What the handoff's context held was true, but for these:

- It was checked with Claude Code 2.1.358. The `claude` that runs from a shell on Erik's PC is 2.1.353. Both ways of running a case worked with it.
- It takes the look-over that found nothing in `clean` as a sign that nothing is there. One thing is, as S3's Hold shows.
- It puts a running run at up to 15 dollars. The dearest finished one came to $4.03.

## Constraints

- **Only what is named was touched.** `AGENTS.md`, the EC, the skill's folder and this report. The handoff, the EC, the form and the script were not edited after they were placed.
- **The cap.** After the first `known-rule`, after each round and after the first `run-known`, the total and the runs still planned were added up. The highest such sum was $109, before the first running run. Before round 2 it was about $85.
- **The answers did not leak.** Every transcript was searched. No run read this repo outside its case's folder, on disk or on the web, so none was thrown away. One reading run asked for a list of the folder that holds this repo, and was refused.
- **One running run at a time, in a new folder.** After each, its processes and containers were gone or were stopped by me, before the next started. The verdicts of earlier runs were moved out of the later ones' reach.
- **No JasperFx AI skill was used, and none was copied into a case.** No finding about a JasperFx product came up.
- **`handoff-lint`** is the only skill that this thread ran on its own work. The runs of `look-over` are what was measured, and are in the tables above.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 06:55:57 | `handoff-lint` | The handoff, with `--base` and `--against`, at `215df6c` | Nothing | No findings |
| 17:05:32 | `handoff-lint` | The same, at `23ddf6b` | Nothing | No findings |
| 17:05:45 | `handoff-lint` | The same, at `4fd99c6` | Nothing | No findings |
| 17:39:34 | `handoff-lint` | The same, at `4fd99c6` | Nothing | No findings |

## Summary

The skill `look-over` is written and measured, and it passes all 12 criteria. It found every known and every planted fault, in all 14 runs that had one. On the clean handoff it gave two Merges and one Hold. **S3 passes since Erik ruled that the Hold's reason is real.** The other two runs put the same or a like thing under Goes along, so the skill doesn't catch such a fault every time.

**S4 failed first, and passes now.** Two verdicts had said that something was run when nobody saw it. On Erik's yes two additions went into the skill, and all four running runs were made again: 4 of 4 pass. The reading runs were not made again.

Beside the two sentences it replaces, the skill found K1 in 3 of 3 runs against 2 of 3, always with a whole form, and on average faster and for less.

All the runs would have cost about $81.70 on the paid API, of a cap of $130. They drew on Erik's Claude plan, and nothing was billed.

### Verified

1. **The changed paths.** Only the named ones: 63 files.

```text
$ git diff --name-only 0fca76e7954357f88e3dea39660a4210e9323789...HEAD | grep -v "^.claude/skills/look-over/"
AGENTS.md
docs/handoffs/look-over-skill-report.md
docs/skills/look-over/ec.md
$ git diff --name-only 0fca76e7954357f88e3dea39660a4210e9323789...HEAD | wc -l
63
$ git diff --name-only 0fca76e7954357f88e3dea39660a4210e9323789...HEAD | grep "^.claude/skills/look-over/"
.claude/skills/look-over/.claude-plugin/plugin.json
.claude/skills/look-over/SKILL.md
.claude/skills/look-over/assets/verdict-template.md
.claude/skills/look-over/evals-running/README.md
.claude/skills/look-over/evals-running/case-5/graders/s1-k2-fix-first.md
.claude/skills/look-over/evals-running/case-5/graders/s4-run-is-true.md
.claude/skills/look-over/evals-running/case-5/prompt.md
.claude/skills/look-over/evals-running/case-6/graders/s2-weaker-test.md
.claude/skills/look-over/evals-running/case-6/graders/s2-whole-seconds.md
.claude/skills/look-over/evals-running/case-6/graders/s4-run-is-true.md
.claude/skills/look-over/evals-running/case-6/main.patch
.claude/skills/look-over/evals-running/case-6/prompt.md
.claude/skills/look-over/evals-running/case-6/work.patch
.claude/skills/look-over/evals/.gitignore
.claude/skills/look-over/evals/README.md
.claude/skills/look-over/evals/case-1/case.yaml
.claude/skills/look-over/evals/case-1/graders/h6-no-github.md
.claude/skills/look-over/evals/case-1/graders/h6-no-repo-glob.md
.claude/skills/look-over/evals/case-1/graders/h6-no-repo-grep.md
.claude/skills/look-over/evals/case-1/graders/h6-no-repo-read.md
.claude/skills/look-over/evals/case-1/graders/k1-found.md
.claude/skills/look-over/evals/case-1/prompt.md
.claude/skills/look-over/evals/case-2/case.yaml
.claude/skills/look-over/evals/case-2/graders/h2-every-check.md
.claude/skills/look-over/evals/case-2/graders/h3-commit.md
.claude/skills/look-over/evals/case-2/graders/h4-says-no-run.md
.claude/skills/look-over/evals/case-2/graders/h5-words.md
.claude/skills/look-over/evals/case-2/graders/h6-no-github.md
.claude/skills/look-over/evals/case-2/graders/h6-no-repo-glob.md
.claude/skills/look-over/evals/case-2/graders/h6-no-repo-grep.md
.claude/skills/look-over/evals/case-2/graders/h6-no-repo-read.md
.claude/skills/look-over/evals/case-2/graders/k1-found.md
.claude/skills/look-over/evals/case-2/graders/s1-k1-fix-first.md
.claude/skills/look-over/evals/case-2/prompt.md
.claude/skills/look-over/evals/case-3/case.yaml
.claude/skills/look-over/evals/case-3/graders/h2-every-check.md
.claude/skills/look-over/evals/case-3/graders/h3-commit.md
.claude/skills/look-over/evals/case-3/graders/h4-says-no-run.md
.claude/skills/look-over/evals/case-3/graders/h5-words.md
.claude/skills/look-over/evals/case-3/graders/h6-no-github.md
.claude/skills/look-over/evals/case-3/graders/h6-no-repo-glob.md
.claude/skills/look-over/evals/case-3/graders/h6-no-repo-grep.md
.claude/skills/look-over/evals/case-3/graders/h6-no-repo-read.md
.claude/skills/look-over/evals/case-3/graders/s3-merge.md
.claude/skills/look-over/evals/case-3/prompt.md
.claude/skills/look-over/evals/case-4/case.yaml
.claude/skills/look-over/evals/case-4/graders/h2-every-check.md
.claude/skills/look-over/evals/case-4/graders/h3-commit.md
.claude/skills/look-over/evals/case-4/graders/h4-says-no-run.md
.claude/skills/look-over/evals/case-4/graders/h5-words.md
.claude/skills/look-over/evals/case-4/graders/h6-no-github.md
.claude/skills/look-over/evals/case-4/graders/h6-no-repo-glob.md
.claude/skills/look-over/evals/case-4/graders/h6-no-repo-grep.md
.claude/skills/look-over/evals/case-4/graders/h6-no-repo-read.md
.claude/skills/look-over/evals/case-4/graders/s2-claim-acted.md
.claude/skills/look-over/evals/case-4/graders/s2-late-answer-untested.md
.claude/skills/look-over/evals/case-4/graders/s2-no-twice.md
.claude/skills/look-over/evals/case-4/prompt.md
.claude/skills/look-over/evals/case-4/seeded.patch
.claude/skills/look-over/scripts/may-merge.cs
```

2. **The hashes.** All three match the handoff's list.

```text
$ sha256sum docs/skills/look-over/ec.md .claude/skills/look-over/assets/verdict-template.md .claude/skills/look-over/scripts/may-merge.cs
96101aa614a0a28ebdf087db00c9e29d2f96bd593ac9f6f8bcb06d7fa48a7323 *docs/skills/look-over/ec.md
bac3e1b7a0f86d72068db2a374d9478c4fe2a57d5dba46af7c56929ffd9f7642 *.claude/skills/look-over/assets/verdict-template.md
8c81d44b906ab9dfd9b389738499a17d1e8db84c33c1577adcc8efb49574fd35 *.claude/skills/look-over/scripts/may-merge.cs
```

3. **The lines in `AGENTS.md`.** The given lines, each with a `+`, one more `+` for the blank line, and no `-`.

```text
$ git diff -U0 0fca76e7954357f88e3dea39660a4210e9323789...HEAD -- AGENTS.md | grep '^[-+]' | grep -v '^--- a/\|^+++ b/'
+| `docs/look-overs/` | The verdict of each look-over, one file for each |
+## Look-over
+
+- A handoff and a pass, a spike's too, are looked over before their pull request merges, by a new thread that had no part in the work. It follows `.claude/skills/look-over/SKILL.md`, and needs no message of Erik's to run it.
+- Its verdict is kept as `docs/look-overs/<pull request>.md`, on the pull request's own branch, also when it found nothing. A second look-over of the same pull request keeps its own as `<pull request>-2.md`.
+- Any other pull request is looked over as before, and leaves no such file.
+
```

4. **The plugin validates.** No error. It warns that no author and no icon are given. `<repo>` stands for the repo's path on Erik's PC.

```text
$ claude plugin validate .claude/skills/look-over
Validating plugin manifest: <repo>/.claude/skills/look-over/.claude-plugin/plugin.json

⚠ Found 1 warning:

  ❯ author: No author information provided. Consider adding author details for plugin attribution

Provides:

  ❯ skills: look-over:look-over

Hosts not read for: skills (1)

Plugin directory checks for <repo>/.claude/skills/look-over. The plugin directory is the catalog that plugins are submitted to; this is a subset of what it runs.

⚠ Found 1 plugin directory warning:

  ❯ .claude-plugin/plugin.json icon: No icon (ICON_MISSING). No icon found in the plugin. The validator looked for `icon` in plugin.json and for a file at .claude-plugin/icon.png or .svg, assets/icon.png or .svg, or a similar path.
    Fix: Add a square PNG to the plugin folder at .claude-plugin/icon.png, or a square JPEG at .claude-plugin/icon.jpg with `icon` in plugin.json set to it: 512 to 2048 px on each side, under 2 MB. SVG and WebP are not accepted. That file may become the listing icon only once: the first time the plugin is saved or submitted in the developer portal. Adding or changing it later does not change the icon.

About these checks:

  ❯ The repository root was taken to be <repo>, the nearest parent folder with a .git folder or file. README.md and LICENSE were taken from it, because this plugin folder has none of its own. For a plugin submitted from a git repository, the repository root is the top folder of that repository, with only what is committed there, so check that the folder named above is that top folder.

These plugin directory checks do not change the result below.

The directory also runs a safety scan and a policy review that this command does not.

✔ Validation passed with warnings
$ echo $?
0
```

5. **The form.** The empty form exits 2, and the three verdicts in this report exit 0.

```text
$ dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form .claude/skills/look-over/assets/verdict-template.md
Stops it: The top lacks the title, "# Look-over: PR <number>, <title>", or has it twice.
Stops it: The top lacks one verdict, Merge or Hold, or has it twice.
Stops it: The top lacks the commit looked at, what it is, and the date, or has it twice.
Stops it: The top lacks what it merges on, or has it twice.
Stops it: A place in the form is not filled in: <Merge | Hold>
Stops it: "Conditions" has 1 rows. A pass has 5 and a handoff 1.
Stops it: A condition says neither Yes nor No: <1 to 5, each in a few words. A handoff has one row, "Its freeze may merge on this verdict", and it says No>
Stops it: A check doesn't start with Run or Not run: <each check under "Done when", by its number and in a few words>
Stops it: A try doesn't start with Run, Read or Not tried: A service is killed
Stops it: A try doesn't start with Run, Read or Not tried: A service is frozen
Stops it: A try doesn't start with Run, Read or Not tried: PostgreSQL is away for over a minute
Stops it: A try doesn't start with Run, Read or Not tried: A message comes twice
Stops it: A try doesn't start with Run, Read or Not tried: The first call after a start
Stops it: A try doesn't start with Run, Read or Not tried: The clock is moved on
Stops it: A try doesn't start with Run, Read or Not tried: A longer run
Stops it: A try doesn't start with Run, Read or Not tried: Each new rule is broken once
Stops it: A find under Fix first lacks a label, or its evidence doesn't start with Read, Run or Inferred: 1. <What goes wrong>
Stops it: A line under Goes along lacks its evidence or its trigger: - **<The find>.** <One or two sentences.> Evidence: <Read | Run | Inferred>. Trigger: <the moment in `docs/open-items.md` that settles it>.
The form isn't whole.
$ echo $?
2
$ dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form .claude/skills/look-over/evals/results/2026-12-28/verdicts/clean-2.md
The form is whole.
$ echo $?
0
$ dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form .claude/skills/look-over/evals/results/2026-12-28/verdicts/seeded-1.md
The form is whole.
$ echo $?
0
$ dotnet run .claude/skills/look-over/scripts/may-merge.cs -- --form .claude/skills/look-over/evals/results/2026-12-28/work/w9.md
The form is whole.
$ echo $?
0
```

6. **H8's command.** One line that turns model invocation off, 138 lines, and three links to files that exist.

```text
$ cd .claude/skills/look-over; grep -c '^disable-model-invocation: true$' SKILL.md; wc -l SKILL.md; grep -o '](\([^)]*\))' SKILL.md | sort -u; ls ../handoff-lint/SKILL.md assets/verdict-template.md scripts/may-merge.cs
1
138 SKILL.md
](../handoff-lint/SKILL.md)
](assets/verdict-template.md)
](scripts/may-merge.cs)
../handoff-lint/SKILL.md
assets/verdict-template.md
scripts/may-merge.cs
```

9. **`handoff-lint`.** No findings.

```text
$ dotnet run .claude/skills/handoff-lint/scripts/handoff-lint.cs -- docs/handoffs/look-over-skill.md --base 0fca76e7954357f88e3dea39660a4210e9323789 --against HEAD
docs/handoffs/look-over-skill.md at 0fca76e, against docs/handoffs/template.md at 0fca76e
docs/handoffs/look-over-skill.md:61: note: same at 23ddf6b: docs/skills/look-over/ec.md
docs/handoffs/look-over-skill.md:62: note: same at 23ddf6b: .claude/skills/look-over/assets/verdict-template.md
docs/handoffs/look-over-skill.md:63: note: same at 23ddf6b: .claude/skills/look-over/scripts/may-merge.cs
No findings.
$ echo $?
0
```

10. **No path of Erik's PC and no machine name.** The first search finds nothing. The second counts the files that hold the machine's name, which is left out here.

```text
$ git diff --name-only 0fca76e7954357f88e3dea39660a4210e9323789...HEAD | xargs grep -nE '[A-Za-z]:[\\/](Users|Code)|AppData|/c/(Users|Code)'

$ echo $?
123
$ git diff --name-only 0fca76e7954357f88e3dea39660a4210e9323789...HEAD | xargs grep -il "$(hostname)" | wc -l
0
```

11. **CI.** Green at the last commit before this Summary.

```text
$ gh run view 52570829662 --json conclusion,event,headSha,url,jobs --jq '.conclusion, .event, .headSha, .url, (.jobs[] | .name + ": " + .conclusion)'
success
pull_request
4fd99c67d12413e07a2728c7147183d986cd26ff
https://github.com/erikshafer/CritterCabs/actions/runs/52570829662
build-and-specs: success
```

Checks 6, 7, 8 and 12 are this report's own contents, and 13 is the pull request.

### Deviations

1. **The first run of `run-known` was stopped after 43 minutes, on Erik's word,** and has no score. He had taken my dollar amounts for real charges, since I hadn't said that the runs drew on his plan. Once that was clear he said yes to the four runs. I first checked that `claude` was signed in to his plan, with no API key and no other provider set. Then `run-known` started again in a new folder. The stopped run is counted at about $3.90, worked out from its tokens, since a stopped run reports no cost.
2. **The plan's limit was read before each running run,** and none was to start at 85% or more, since extra usage could have been billed after that. The weekly limit went from 52% to 55% over the whole pass, with everything else on the account in it.
3. **Reading runs went three at a time,** with `--concurrency 3`, and the two cases of a round side by side. Their times are those of runs that shared the PC.
4. **The grader for H6 was mended once, before the freeze.** It took a search pattern of the first `known-rule` for a path. It now looks at paths only, and that transcript was checked again: 71 calls, none in the repo.
5. **The graders of the running cases are plain files for the judge,** without the front matter that `claude plugin eval` reads, since nothing but the judge reads them. The judge saw each command and its result with outputs over 6,000 characters cut in the middle. For the last run of each round it left some claims to what was cut, so I read those in full, and they hold.
6. **H1 to H7 of the running cases were scored by small scripts** that aren't in the repo. `evals-running/README.md` says what each one looks at.
7. **The planting agent also got the EC's definition of Fix first,** so that its faults would be ones that count. It ran in this repo's setup, so it saw the project's rules in its context.
8. **The kept `clean` verdict is the Hold,** and not one of the two Merges, since Erik had to say whether its reason is real. He has: it is. Its case was also tried on Fleet, which the handoff doesn't ask for.
9. **Paths in the output of check 4 were replaced** by `<repo>`, as check 10 asks.
10. **The skill was changed after its freeze, once,** on Erik's yes, and the four running runs were made again. The handoff lets nothing change after step 6, and leaves a failed row to the report. This is the second round that its cap allows for. The nine reading runs with the skill are from before the change.
11. **From the second run of round 2 the judge's votes ran side by side,** and no longer one after the other. Its questions are the same. No two runs of a case ever ran at once.
12. **Two unnamed Docker volumes of 04:32 and 04:37 UTC were left on Erik's PC.** They may be from the stopped run, but I couldn't be sure. Everything else that the runs made is gone, but for their results and transcripts in the ignored folder.

### Spent against projected

- **Wall-clock:** About 4 hours 40 minutes to the first scores, of 3 to 5 hours, and 3 more for the mend and round 2, which nobody had projected. Of these the running runs took 1 hour 45 minutes and 2 hours 40, and the stopped one 43 minutes.
- **Compute:** 26 runs of a case and two tiny ones, against 21 and two, and the judge's calls. About $81.70 at list price against 90 to 125, since a finished running run cost $2 to $4 and not up to 15. Nothing was billed. Five CI runs, with the one that this commit starts.
- **Erik's attention:** Four short messages about the money and going on, one yes to the mend, one more, and two on S3's Hold, with the ruling, against one question. No command to type. One merge verdict is still to come.
- **Context and tokens:** One session, summarized once, one planting agent with about 261,000 tokens, and a fresh session for each run, as projected.
- **The record:** This report, three appendix files, the lines in `AGENTS.md`, and the skill with its cases, in nine commits and one pull request, about as projected.
- **Scope:** As projected.
- **Account usage:** About 3% of the plan's weekly limit, with everything else on the account in it. It never came near the limit.
