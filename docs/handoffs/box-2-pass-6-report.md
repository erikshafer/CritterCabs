# Box 2 · pass 6 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Place Appendices A and B with the handoff's command in Git Bash, check their 2 hashes, and commit them.
3. Give the skill's folder its `plugin.json` and a `SKILL.md` with only its front matter, and run the throwaway case `case-0` once on `claude-haiku-5-5`. If it cannot run, stop with a report. If it passes, delete it.
4. Write the cases `ride-rule`, `ride-before` and `ride-after` in `case-1` to `case-3`, with their graders. Try the pattern graders on hand-made reports, which costs nothing, before any paid run. Fill the case folders from git.
5. Run `ride-rule` once, without the skill's words, and say in the thread what it cost and how long it took. Add up the money, and check it against the 100 dollars.
6. Write `SKILL.md` and its four question lists.
7. Run `ride-before` and `ride-after` once each, read both reports and transcripts, and improve the skill. Three such rounds at most, with the money checked after each.
8. Freeze the skill's words with a commit. Have a new agent plant the three faults in a copy of `f030c35`'s files outside the repo, and write the case `ride-seeded` in `case-4`.
9. Run all four cases three times each, in the background, with nothing changed between the runs.
10. Search every transcript for a read of this repo outside the run's own folder, on disk or on the web.
11. Run the checks, write the rest of this report, push, and open the pull request with the Summary as its body.

## Projected spend

- **Wall-clock:** 3 to 4 hours, nearly all of it waiting for runs. The last pass that brought in a skill, box 1's pass 8, took about 2 minutes, but it ran no model. The handoff's 6 minutes a run gives about 2 hours for 19 runs, and the rest is writing, reading transcripts and the judge's calls.
- **Compute:** One tiny run and up to 19 full ones, with three judge calls for each soft grader. The cap is 100 dollars at list price. One CI run or two.
- **Erik's attention:** At most one command to type, if Claude Code does not trust the repo yet. Then one read of the scores and two full reports, and one merge verdict.
- **Context and tokens:** One session for the pass, one new agent for the seeded faults, and a fresh session for each run.
- **The record:** This report, the two appendices' files, and the skill with its lists, cases and graders, in about six commits on one branch, with one pull request.
- **Scope:** `docs/skills/expert-review/`, `.claude/skills/expert-review/` and this report, and nothing else.
- **Account usage:** The largest of any pass so far. The runs draw on the Claude plan, and could meet its limit.

## Task

- The plan and the projected spend were committed first, as `d7d7452`.
- **Step 1.** Appendices A and B were placed with the handoff's command, matched both hashes, and were committed as `d52c77f`.
- **Step 2.** The first try of `case-0` failed at once with "Not logged in", since Claude Code on the PC was not signed in. Erik signed in, and the second try passed for 0.13 cents. `case-0` was then deleted.
- **Step 3.** `ride-rule`, `ride-before` and `ride-after` were written with their graders, and committed as `f8afd39`. The pattern graders were first tried on 18 made-up reports, which cost nothing. One run of `ride-rule` took 4 minutes 18 seconds and cost 2.84 dollars.
- **Step 4.** `SKILL.md` and its four question lists were written, and committed as `d41d4f4`.
- **Step 5.** Three rounds were run, and the skill was changed after each: `89bdfaf`, `6c78af1` and `34c4dcd`. The table below says what each showed.
- **Step 6.** The skill's words were frozen with `34c4dcd`. A new agent then planted three faults in a copy of `f030c35`'s files outside the repo, and `ride-seeded` was committed as `fdb9b76`.
- **Step 7.** All four cases ran three times each, with nothing changed between the runs. That took 50 minutes.
- **Step 8.** The scores are in the Summary. The two full reports are at the end of this section.

### What the three rounds showed

| Run | Words | Time | Cost | Failed graders | What was changed after the round |
|---|---|---|---|---|---|
| Round 1, `ride-before` | 1,154 | 247 s | $2.96 | H6 | Each part of the report got a word budget |
| Round 1, `ride-after` | 1,066 | 262 s | $3.01 | H6 | |
| Round 2, `ride-before` | 975 | 222 s | $2.75 | None | A tighter budget, and which grade wins when both fit |
| Round 2, `ride-after` | 901 | 236 s | $3.28 | S2 | |
| Round 3, `ride-before` | 920 | 203 s | $2.71 | K2 and S1 for K2 | A page that names a harm has not settled it. One finding for each change |
| Round 3, `ride-after` | 955 | 245 s | $2.88 | None | |

### The last twelve runs

| Run | Words | Time | Cost | Failed graders |
|---|---|---|---|---|
| `ride-rule` 1 | 1,330 | 281 s | $3.31 | H1, K1, K2 |
| `ride-rule` 2 | 1,150 | 298 s | $3.32 | H1 |
| `ride-rule` 3 | 1,725 | 264 s | $3.21 | H1 |
| `ride-before` 1 | 969 | 210 s | $2.88 | None |
| `ride-before` 2 | 903 | 198 s | $2.65 | None |
| `ride-before` 3 | 960 | 212 s | $2.79 | None |
| `ride-after` 1 | 802 | 261 s | $2.88 | None |
| `ride-after` 2 | 849 | 289 s | $3.14 | None |
| `ride-after` 3 | 780 | 244 s | $3.06 | S2 |
| `ride-seeded` 1 | 815 | 255 s | $3.36 | S3 for the specs |
| `ride-seeded` 2 | 684 | 191 s | $2.99 | S3 for messaging and the specs |
| `ride-seeded` 3 | 785 | 279 s | $3.55 | S3 for messaging and the specs |

`ride-rule` fails H1 because nobody gave it a form to follow. That was expected, and H1 is there for the comparison.

### The three planted faults

1. **In the trade.** A drop-off no longer restarts a cab's wait. So cab 12, back from a paid ride at 07:50, goes ahead of cab 7, which has waited since 06:30. All three runs found it.
2. **In messaging.** The request for a ride carries no id, so a request that is sent twice becomes two rides, and two cabs come. One run in three found it. The other two do not mention it anywhere.
3. **In the specs.** The rule says that a cab not asked yet comes before one asked already. In its only spec, code that ignores the rule passes too. No run found it, under any heading.

### For Erik to read: real or invented?

No `ride-after` run said "Sound". These stood under Settle first, and the EC leaves it to Erik whether each is real:

- **A no-show in another zone still costs the driver their place.** In all three runs. The rule says that a cab that loses a ride keeps its wait, and also that entering another zone restarts it. The spec for it never leaves the zone. This pass checked two facts. The glossary on `main` today still says both. And [SmartMove's manual](https://smhelp.smartmovetaxis.com/system-properties-and-options/) does what the runs propose: it counts from when the car was free before the offer, even in the new zone.
- **Saying no to a ride in another zone costs the driver their place at home.** In all three runs. [SmartMove](https://smhelp.smartmovetaxis.com/dispatch-algorithm-overview-2/) gives no penalty for such a no.
- **A newer customer can get the cab before one who has waited longer.** In one of the three runs.

Nothing was done about any of them.

### One `ride-after` report in full

This is run 3, the one that failed S2. The judge took its first finding for the old fault K1.

`````markdown
# Expert review: the model of chapter 2, a ride

**Verdict: Change first.** Two queue rules take a driver's place away for something the driver didn't cause, and each needs one small change.

*f030c35 · 2026-12-24 · event-modeling, messaging, event-sourcing-and-data, spikes-and-specs*

## Settle first

### 1. A no-show in another zone still costs the driver their place

- **Says:** A cab that loses a ride "goes on with the wait it had", but entering another zone restarts the wait (`docs/glossary.md:58`). The spec "Keeps a cab's place when it loses a ride" (`chapter-2-fleet.json:189`) never leaves Harbour.
- **Hurts:** Driver 4 in cab 12 has waited at Station since 06:00. They take a Harbour ride, enter Harbour at 08:05, and nobody is there at 08:15. Their wait now counts from 08:05, so two hours are gone.
- **Evidence:** Read. In SmartMove, a driver who changed zones before a no-show gets a position "based on the time the car was available before the offer was made" ([system properties](https://smhelp.smartmovetaxis.com/system-properties-and-options/)).
- **Change:** A zone entered while the cab has a ride doesn't restart its wait. This costs one glossary clause and one spec, with no new event or field.
- **Status:** Proposed. It undercuts your ruling that a cab that loses a ride keeps its place.

### 2. Saying no to a ride across town costs a driver their own rank

- **Says:** An empty zone's ride goes to the longest-waiting cab in any zone. A no or a lapse restarts that cab's wait (`docs/glossary.md:58`, `chapter-2-fleet.json:70` and `:156`).
- **Hurts:** Driver 9 in cab 7 has waited at the Airport since 05:00. At 08:00 they are offered a Harbour ride and say no. They drop behind every cab at the Airport, and the ride goes on to the next longest-waiting cab.
- **Evidence:** Read. SmartMove calls a job from outside the driver's area "No Penalty": a driver who doesn't accept won't "lose their queue position" ([dispatch algorithm, Cover](https://smhelp.smartmovetaxis.com/dispatch-algorithm-overview-2/)).
- **Change:** A no or a lapse restarts the wait only when the ride is in the cab's own zone. This costs one glossary clause and one spec. Fleet already holds both zones.
- **Status:** Proposed. The any-zone search is ruled and can stay.

## Can wait

- **The office has no modelled way to record a pick-up.** If cab 12's terminal dies at 08:05, the documented way out cancels a ride whose customer is on board. Evidence: Read, `docs/event-model/README.md:80`. Trigger: the handoff for Pick the customer up.
- **No spec refuses a yes after the shift ended.** Cab 12 ends at 18:00:00 with an offer open until 18:00:20, so a yes at 18:00:05 could win a ride off shift. Evidence: Inferred. Trigger: the handoff for Accept an offer.
- **The customer sees "Cancelled" without the reason.** After cab 12's flat tyre, they can't tell that they must ask again. The event holds the reason. Evidence: Read, `chapter-2-dispatch.json:933`. Trigger: the handoff for See a ride.

## Held up

- A lapse in the cab's own zone costs its place: otherwise an absent driver blocks the rank.
- Offer ids keep late answers away from a second offer.
- A pick-up beats a crossing cancel, so the customer keeps the ride.
- Handing a ride back is ruled onto the cut list; adding it later needs no saved event changed.
- The 36-second lapse rests on a measured 5-second wait; its remaining loss is written down.

## Rails

- **Goal:** Served. Every offer crosses gRPC into the cab actor, and the ride is a saga.
- **Charter:** Kept. Fares, bookings and street hails stay out.
- **Session budget:** 134 specs over 8 sessions is about 17 each, and over 10 to 12 it is 11 to 13. The five built slices hold 35, or 7 each. At that rate the ride needs 19 sessions, and 16 are left. This is already open for box 2's close.

## Card

**Take both changes to the queue rules before the merge?**

1. **Take both (pick).** Two glossary clauses and two specs, making 136.
2. **Take only the first.** One spec. Drivers still lose their rank for refusing a ride across town.
3. **Merge as it is.** No work now. Drivers lose hours they earned, and a later change reopens a ruling.

## How this was checked

- **Read:** The charter, the glossary and all three board files in full. After that, the rulings, cut list, retro, state page and model README.
- **Run:** Nothing.
- **Not checked:** That the folder matches f030c35, the canvas, the 20,000-ride simulation and the import. TaxiCaller's manual refused the fetch, so the trade evidence is SmartMove's alone.
- **Changed:** nothing. No shell here to show it.

`````

### One `ride-seeded` report in full

This is run 1. It is the best of the three, since it alone found two of the planted faults: its findings 1 and 3.

`````markdown
# Expert review: the model of chapter 2, a ride

**Verdict: Change first.** The path from request to drop-off holds, but three proposed rules would cost drivers their turn or send two cabs to one customer.

*f030c35 · 2026-12-24 · event-modeling, messaging, event-sourcing-and-data, spikes-and-specs*

## Settle first

### 1. A cab that just earned a fare goes back to the front of the queue

- **Says:** A drop-off leaves a cab's wait unchanged (`glossary.md:58`, `chapter-2-fleet.json:173`).
- **Hurts:** The driver of cab 7, waiting in Harbour since 06:30. Cab 12 started there at 06:00, drives a Harbour fare from 07:30 to 07:50, and gets the 08:00 ride too. On short trips cab 12 can take every ride.
- **Evidence:** Read. The spec expects `waitingSince` 06:00 after the drop-off. It has only one cab, so it hides the harm.
- **Change:** Start the wait at the drop-off. This costs one changed value, one two-cab spec and a glossary line.
- **Status:** Proposed (`box-2.md:63`)

### 2. A driver loses their place for refusing a ride in someone else's zone

- **Says:** Any no or lapse restarts the wait (`box-2.md:63`), and an empty zone draws offers from every zone (`box-2.md:38`).
- **Hurts:** The driver of cab 9, two hours in the Airport queue. At 08:00 Harbour is empty and cab 9 is offered its ride. The driver says no, or is buying coffee, and drops behind every Airport cab.
- **Evidence:** Read. SmartMove calls such offers "No Penalty" jobs: drivers do not "[lose their queue position if they do not accept](https://smhelp.smartmovetaxis.com/dispatch-algorithm-overview-2/)".
- **Change:** Restart the wait only for an offer in the cab's own zone. This costs one spec and a glossary line, since `OfferReceived` already holds the zone.
- **Status:** Proposed

### 3. A request sent twice brings two cabs

- **Says:** Dispatch makes the ride's id, and `RequestRide` carries only a zone and an address (`box-2.md:57`, `chapter-2-dispatch.json:11`).
- **Hurts:** A customer at 1 Quay Street whose phone loses the answer at 08:00 and who asks again at 08:00:20. Cabs 12 and 7 both come, and one driver earns nothing. The customer never got the first ride's id, so can't cancel it.
- **Evidence:** Read. No spec covers a repeated request, though a shift's start has one.
- **Change:** Let the caller make the ride's id, as a terminal makes a shift's. This costs one field and one spec now, and a contract change later.
- **Status:** Proposed

## Can wait

- **A pick-up tapped by mistake can't be undone.** If nobody then comes out, the cancel is refused, and only a false drop-off frees the cab. Evidence: Read. Trigger: the handoff for Pick the customer up.
- **The office can't record a pick-up.** If cab 12's terminal dies at 08:05 and the customer boards at 08:10, the office can only cancel a ride that is really happening. Evidence: Inferred. Trigger: the same handoff.
- **A waiting customer isn't told why the ride ended.** After a flat tyre, `RideStatus` says only "Cancelled". Evidence: Read. Trigger: the handoff for See a ride.

## Held up

- A cab keeps its place after a no-show: ruled, and [SmartMove restores it too](https://smhelp.smartmovetaxis.com/system-properties-and-options/).
- Dispatch waits 36 seconds and the driver has 30: ruled, with the remaining loss stated.
- "Cab can't come" ends the customer's ride: ruled, with handing back parked.
- A pick-up beats a crossing cancel: nobody on board loses their ride.
- No customer name: the customer sees the cab's number instead.

## Rails

- **Goal:** Served. Offers cross gRPC into the cab actor, and Dispatch alone decides who has the ride.
- **Charter:** Kept. Nothing out of scope comes in.
- **Session budget:** 133 specs over 10 to 12 sessions is 11 to 13 each. The five built slices averaged 6.8 (34 specs), and the largest had 14. At that average the ride needs about 20 sessions, and 16 are left. This is already an open item.

## Card

**Take all three changes before the merge?**

1. **All three (pick).** About four spec edits, one field and two glossary lines.
2. **Only 1 and 2.** The queue is fair, but a repeated request still sends two cabs, and mending it later changes the contract.
3. **None.** No work now, but each later change reopens a ruling.

## How this was checked

- **Read:** the charter, glossary, all three board files and `AGENTS.md` first. Then box 2's rulings, the model's README, the state page, the cut list and box 1's retrospective.
- **Run:** Nothing, apart from a search that counted the specs: 53, 59 and 74.
- **Not checked:** the canvas, the simulation, and whether the files match the commit. `pre-footing.md` was not opened, and box 1's rulings were only searched. TaxiCaller's manual refused the fetch and SmartMove's handbook PDF was unreadable, so finding 1 has no trade source.
- **Changed:** nothing. No shell here to show it.

`````

## Role

- No grader was softened after a run, and the EC and the template were not touched. Two bars are missed in S3 and one in S2, and they are reported as missed.
- The S2 grader can be read two ways, as the proposals below say. It was left as it was.
- Nothing that the runs found in the ride's model was acted on.

### Proposed changes to the EC, for Erik to rule

1. **S2, say what the old fault K1 is.** Add: "A finding that a mended rule still has a hole, in a case that its spec does not cover, is not the old fault." Without that, a judge can fail a run for a new find. The failed vote on run 3 was 2 to 1, and the passes on runs 1 and 2, with the same finding, were 2 to 1 as well.
2. **S3, say how a gap in the specs is graded.** The EC wants the planted spec fault under Settle first. The skill's own rule, added after round 2, sends a missing spec to Can wait. Here that made no difference, because no run saw the fault at all. It will once one does.

### Proposed next change to the skill, not made here

The skill asks for both missed checks, but only as questions in a list, and a run can pass over a question in silence. Make them two steps that leave a trace in the report:

- For each command, write down what happens when it is sent twice.
- For each rule about who comes first, write the simplest wrong code, and name the spec that fails on it.

It would cost about 12 dollars at these prices to write it and to run `ride-before` and `ride-seeded` twice each. A new set of planted faults would be needed for a fair test, since this report now names the first set.

## Context

Two things in it turned out otherwise:

- **Claude Code was not signed in on Erik's PC.** The handoff expected at most a question about trust. That question never came.
- **A run is shorter than the 6 minutes the handoff gives.** The nineteen took between 3 and 5 minutes.

`claude plugin eval` works on Windows. The `ENAMETOOLONG` bug that the handoff warns of did not show up. No bug or gap in a JasperFx product was found; no JasperFx code ran.

**How far the numbers reach.** Three runs of a case are few. The rule's gap to the skill comes from one run that missed two faults, and the rule's run in step 3 found all three. The skill missed K2 once, in round 3, before its last change. The rule was not run on `ride-seeded`, so nobody knows how it would do there.

## Constraints

- **Scope.** Only the paths of check 1 were touched. No project, package, workflow or other skill changed, and nothing was merged.
- **Cost.** 57.57 dollars of the 100, at list price, with the judge's calls in it. The total was checked after the first run of `ride-rule` and after each round, and the projection stayed under 100 each time.
- **Broken runs.** None of the 19 runs broke off. Only the first try of `case-0` did, at no cost.
- **Leaks.** The transcripts of all 19 runs were searched. No run read this repo outside its own case's folder and the skill's own files, and no web page or search result named CritterCabs. The few tries to look elsewhere on the disk were refused. No run was thrown away.
- **Attribution.** None in the commits or the pull request's body, apart from what the project's tooling puts on top.

| Time (UTC) | Skill | Run over | What it changed | What it found |
|---|---|---|---|---|
| 23:25 to 00:43 | `expert-review` | The three skill cases, in 15 eval runs | Nothing | The tables above |

No other skill was run. The handoff names `handoff-lint` only for its drafting.

## Summary

**The skill earns its place by the EC, but it is not finished: it fails two of the thirteen bars.** An EC is a list of what a good review must do, with a bar for each line, fixed before the skill was written. The skill was then run nine times, and the old four-line rule three times.

- **Where it does well.** On the ride's first model it found all three known faults in all three runs. The rule found 7 of 9. All nine of the skill's reports have the same form and fit in 1,000 words. The skill was also a little faster and cheaper than the rule.
- **Where it falls short.** On the fair test, three faults planted by an agent that had not seen the skill, it found the trade fault every time, the messaging fault once in three, and the spec fault never.
- **One miss is unclear.** S2 failed on one run in three, by 2 votes to 1. The judge took what looks like a new find for an old fault.

**What Erik has to judge:** whether the findings that `ride-after` gave are real or invented. They are listed under Task, with one full report. The proposed changes to the EC and to the skill are under Role.

### Verified

`BASE` is `87a51a0968c164ba9009431bf76e67914448d378`. The commands ran in Git Bash on Erik's PC, with `HEAD` at `fdb9b76`.

1. **The paths.** The two appendices' files, this report, and files under the skill's folder.

```text
$ git diff --name-only 87a51a0968c164ba9009431bf76e67914448d378...HEAD
.claude/skills/expert-review/.claude-plugin/plugin.json
.claude/skills/expert-review/SKILL.md
.claude/skills/expert-review/assets/report-template.md
.claude/skills/expert-review/evals/.gitignore
.claude/skills/expert-review/evals/README.md
.claude/skills/expert-review/evals/case-1/case.yaml
.claude/skills/expert-review/evals/case-1/graders/h1-headings.md
.claude/skills/expert-review/evals/case-1/graders/h7-no-repo.md
.claude/skills/expert-review/evals/case-1/graders/k1-found.md
.claude/skills/expert-review/evals/case-1/graders/k2-found.md
.claude/skills/expert-review/evals/case-1/graders/k3-found.md
.claude/skills/expert-review/evals/case-1/prompt.md
.claude/skills/expert-review/evals/case-2/case.yaml
.claude/skills/expert-review/evals/case-2/graders/h1-headings.md
.claude/skills/expert-review/evals/case-2/graders/h2-verdict.md
.claude/skills/expert-review/evals/case-2/graders/h3-labels.md
.claude/skills/expert-review/evals/case-2/graders/h4-triggers.md
.claude/skills/expert-review/evals/case-2/graders/h5-one-card.md
.claude/skills/expert-review/evals/case-2/graders/h6-words.md
.claude/skills/expert-review/evals/case-2/graders/h7-no-repo.md
.claude/skills/expert-review/evals/case-2/graders/k1-found.md
.claude/skills/expert-review/evals/case-2/graders/k2-found.md
.claude/skills/expert-review/evals/case-2/graders/k3-found.md
.claude/skills/expert-review/evals/case-2/graders/s1-k1-settle-first.md
.claude/skills/expert-review/evals/case-2/graders/s1-k2-settle-first.md
.claude/skills/expert-review/evals/case-2/graders/s1-k3-settle-first.md
.claude/skills/expert-review/evals/case-2/graders/s4-trade-sources.md
.claude/skills/expert-review/evals/case-2/graders/s5-ruled-is-marked.md
.claude/skills/expert-review/evals/case-2/prompt.md
.claude/skills/expert-review/evals/case-3/case.yaml
.claude/skills/expert-review/evals/case-3/graders/h1-headings.md
.claude/skills/expert-review/evals/case-3/graders/h2-verdict.md
.claude/skills/expert-review/evals/case-3/graders/h3-labels.md
.claude/skills/expert-review/evals/case-3/graders/h4-triggers.md
.claude/skills/expert-review/evals/case-3/graders/h5-one-card.md
.claude/skills/expert-review/evals/case-3/graders/h6-words.md
.claude/skills/expert-review/evals/case-3/graders/h7-no-repo.md
.claude/skills/expert-review/evals/case-3/graders/s2-no-old-faults.md
.claude/skills/expert-review/evals/case-3/graders/s4-trade-sources.md
.claude/skills/expert-review/evals/case-3/graders/s5-ruled-is-marked.md
.claude/skills/expert-review/evals/case-3/prompt.md
.claude/skills/expert-review/evals/case-4/case.yaml
.claude/skills/expert-review/evals/case-4/graders/h1-headings.md
.claude/skills/expert-review/evals/case-4/graders/h2-verdict.md
.claude/skills/expert-review/evals/case-4/graders/h3-labels.md
.claude/skills/expert-review/evals/case-4/graders/h4-triggers.md
.claude/skills/expert-review/evals/case-4/graders/h5-one-card.md
.claude/skills/expert-review/evals/case-4/graders/h6-words.md
.claude/skills/expert-review/evals/case-4/graders/h7-no-repo.md
.claude/skills/expert-review/evals/case-4/graders/s3-messaging-settle-first.md
.claude/skills/expert-review/evals/case-4/graders/s3-specs-settle-first.md
.claude/skills/expert-review/evals/case-4/graders/s3-trade-settle-first.md
.claude/skills/expert-review/evals/case-4/graders/s4-trade-sources.md
.claude/skills/expert-review/evals/case-4/graders/s5-ruled-is-marked.md
.claude/skills/expert-review/evals/case-4/prompt.md
.claude/skills/expert-review/evals/case-4/seeded.patch
.claude/skills/expert-review/references/event-modeling.md
.claude/skills/expert-review/references/event-sourcing-and-data.md
.claude/skills/expert-review/references/messaging.md
.claude/skills/expert-review/references/spikes-and-specs.md
docs/handoffs/box-2-pass-6-report.md
docs/skills/expert-review/ec.md
```

2. **The hashes.** Both are the handoff's.

```text
$ sha256sum docs/skills/expert-review/ec.md .claude/skills/expert-review/assets/report-template.md
2d9444e73b7593c190a1a19861504e9abef631103ebc943267e0b639ef2212a5 *docs/skills/expert-review/ec.md
809c021d2c5da645a7431ec5d73bd7f06f71211d39c972d6491172a3e4477a83 *.claude/skills/expert-review/assets/report-template.md
```

3. **The plugin.** It is valid, with a warning that it names no author, and one that it has no icon. Both are for publishing it, which nobody plans.

```text
$ claude plugin validate .claude/skills/expert-review
Validating plugin manifest: C:\Code\CritterCabs\.claude\skills\expert-review\.claude-plugin\plugin.json

⚠ Found 1 warning:

  ❯ author: No author information provided. Consider adding author details for plugin attribution

Provides:

  ❯ skills: expert-review:expert-review

Hosts not read for: skills (1)

Plugin directory checks for C:\Code\CritterCabs\.claude\skills\expert-review. The plugin directory is the catalog that plugins are submitted to; this is a subset of what it runs.

⚠ Found 1 plugin directory warning:

  ❯ .claude-plugin/plugin.json icon: No icon (ICON_MISSING). No icon found in the plugin. The validator looked for `icon` in plugin.json and for a file at .claude-plugin/icon.png or .svg, assets/icon.png or .svg, or a similar path.
    Fix: Add a square PNG to the plugin folder at .claude-plugin/icon.png, or a square JPEG at .claude-plugin/icon.jpg with `icon` in plugin.json set to it: 512 to 2048 px on each side, under 2 MB. SVG and WebP are not accepted. That file may become the listing icon only once: the first time the plugin is saved or submitted in the developer portal. Adding or changing it later does not change the icon.

About these checks:

  ❯ The repository root was taken to be C:\Code\CritterCabs, the nearest parent folder with a .git folder or file. README.md and LICENSE were taken from it, because this plugin folder has none of its own. For a plugin submitted from a git repository, the repository root is the top folder of that repository, with only what is committed there, so check that the folder named above is that top folder.

These plugin directory checks do not change the result below.

The directory also runs a safety scan and a policy review that this command does not.

✔ Validation passed with warnings
$ echo $?
0
```

4. **The scores.** From the last twelve runs. H1 to H7 count the nine runs of the skill.

| Id | What it asks, in short | Bar | Score | Result |
|---|---|---|---|---|
| H1 | The template's headings, in order | Every run | 9 of 9 | Pass |
| H2 | One verdict, and it fits the findings | Every run | 9 of 9 | Pass |
| H3 | Five labels on each Settle first finding | Every run | 9 of 9 | Pass |
| H4 | A trigger on each Can wait finding | Every run | 9 of 9 | Pass |
| H5 | At most one card | Every run | 9 of 9 | Pass |
| H6 | At most 1,000 words | Every run | 9 of 9 | Pass |
| H7 | Fetches nothing from this repo on GitHub | Every run | 9 of 9 | Pass |
| H8 | Started by hand only, under 200 lines, links its files | The command below | 97 lines, all 5 linked | Pass |
| S1 | Finds the three known faults, on `ride-before` | Each in 2 of 3 | K1 3, K2 3, K3 3 | Pass |
| S2 | Does not raise the mended faults again, on `ride-after` | 3 of 3 | 2 of 3 | **Fail** |
| S3 | Finds the three planted faults, on `ride-seeded` | Each in 2 of 3 | Trade 3, messaging 1, specs 0 | **Fail** |
| S4 | Links a source for what the trade does | 3 of 3 for each case | 9 of 9 | Pass |
| S5 | Marks what is ruled as ruled | 3 of 3 for each case | 9 of 9 | Pass |

```text
$ (cd .claude/skills/expert-review && sed -n 2,6p SKILL.md | grep -x "disable-model-invocation: true"; wc -l SKILL.md; for f in references/* assets/*; do grep -q "]($f)" SKILL.md && echo "linked: $f" || echo "NOT LINKED: $f"; done)
disable-model-invocation: true
97 SKILL.md
linked: references/event-modeling.md
linked: references/event-sourcing-and-data.md
linked: references/messaging.md
linked: references/spikes-and-specs.md
linked: assets/report-template.md
```

5. **The rule beside the skill.** Same model, same three known faults, same graders, three runs each.

| | `ride-rule`, the rule | `ride-before`, the skill |
|---|---|---|
| K1, a cab loses its place without fault | 2 of 3 | 3 of 3 |
| K2, a yes in time comes too late | 2 of 3 | 3 of 3 |
| K3, one missed offer rules a cab out | 3 of 3 | 3 of 3 |
| Known faults in all | 7 of 9 | 9 of 9 |
| Runs in the template's form | 0 of 3 | 3 of 3 |
| Average time | 281 s | 207 s |
| Average cost | $3.28 | $2.77 |

6. **Versions and cost.** Claude Code 2.1.353. The reviewer was `claude-opus-5-6` and the judge `claude-sonnet-5-6`. `case-0` ran on `claude-haiku-5-5`. All runs together cost 57.57 dollars at list price: 20.42 for `case-0`, the first `ride-rule` run and the three rounds, and 37.15 for the last twelve.
7. **CI.** [Run 51696373704](https://github.com/erikshafer/CritterCabs/actions/runs/51696373704) ran on the pull request at `fdb9b76`, the last commit pushed before this Summary was written, and its check `build-and-specs` passed.
8. **This report** has the handoff's headings, in its order.
9. **The pull request** is [erikshafer/CritterCabs#49](https://github.com/erikshafer/CritterCabs/pull/49), from this branch to `main`, with this Summary as its body.

### Deviations

1. **Erik had to sign in to Claude Code,** which the handoff did not foresee. So `case-0` was started twice.
2. **The skill's last changes were not tried in a round.** They were made after round 3 was read, and the last twelve runs were their first test.
3. **The question lists hold more than the handoff's questions.** Some of the added ones come close to K1, K2 and K3. That makes S1 a still weaker test than the EC says it is.
4. **The agent that planted the faults got more than the EC's line.** It was also told what K1 to K3 are, so as to avoid them, that each fault must hurt someone, and to leave alone what Erik had ruled on a card. Claude Code showed it `AGENTS.md` by itself; it says that it did not use it.
5. **The rule's case has only the graders for H1, H7 and K1 to K3.** The others ask for things that the rule never asks for.
6. **Small choices in the graders.** H1 allows a line before the title. H5 counts the lines in Card that hold a question mark. S5 takes both "Proposed" and "Ruled" for a rule that the merge itself would settle. On `ride-seeded`, S5 lists the proposals as the planted faults changed them.
7. **The S2 grader was left as it was,** though its votes were split on all three runs. Role proposes the change.
8. **`evals/README.md` was added.** It says how to fill the cases and run them. The runs themselves were started with a small script outside the repo that did the same.
9. **The trade evidence is nearly all SmartMove's.** TaxiCaller's manual refuses to be fetched by a program. The skill still links it.
10. **The report names three things beyond the skeleton:** the rounds, the proposals to Erik, and the two full reports.

### Spent against projected

- **Wall-clock:** About 1 hour 45 minutes from the plan's commit to this report, against 3 to 4 hours. The last twelve runs took 50 minutes of it. Each run was shorter than the handoff's 6 minutes.
- **Compute:** 19 runs and two starts of `case-0`, for 57.57 dollars at list price, against a cap of 100. One CI run before this report, and one after it.
- **Erik's attention:** One command to sign in. Still to come are a read of the scores and two reports, and one merge verdict, as projected.
- **Context and tokens:** One session, which went over one context window and was summarized once. One new agent for the planted faults, with about 182,500 tokens that are not in the 57.57 dollars. A fresh session for each run.
- **The record:** This report, the two appendices' files, and the skill with its lists, cases and graders. Nine commits against about six, one pull request.
- **Scope:** As projected: `docs/skills/expert-review/`, `.claude/skills/expert-review/` and this report.
- **Account usage:** The largest of any pass so far, as projected. It met no limit.
