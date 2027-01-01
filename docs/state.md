# State

*Rewritten in place. Kept to one page. What is open, and when it comes due, is in [`open-items.md`](open-items.md).*

## Box

**No box is open.** Box 7 closed on 2026-12-29 with its goal met and both its sessions spent: the company goes on when a copy of Fleet hangs. A call from Dispatch leaves such a copy after a second, and its cabs go to the other copy after about 5, also when it is the one that hands out the cabs.

**Box 7's exit was run at its close,** in the cloud: 10 minutes, in which the copy that hands out the cabs stood still three times for 25 seconds. All 530 rides ended, 455 with a drop-off and 75 with a cancel. No question and no offer from Dispatch went without an answer, no offer came twice, and the cabs had moved after 4.9, 4.8 and 5.7 seconds. The simulator's exit code was 0. A short version of that is a test. On Erik's PC the longest run is about a minute, with one freeze by hand. In a quiet company a call can still end without an answer, which is in [`open-items.md`](open-items.md).

Box 6 closed on 2026-12-28 with its deliverable met and two of its three sessions spent: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard, and what a driver does can come in over gRPC too. The third session was spare, and the expert's review found nothing that needs it.

**Box 6's exit was run at its close,** in the cloud: 10 minutes, with a copy of Fleet killed after 3, and it was the one that hands out the cabs. All 569 rides ended, 483 with a drop-off and 86 with a cancel, and the simulator's exit code was 0. A short version of that is a test.

Box 5, the first after v1, closed on 2026-12-27 with its deliverable met and one of its two sessions spent: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.

V1 is finished. Box 4, its last, closed on 2026-12-27 with its deliverable met and all three sessions spent: a driver can say no, a ride can be cancelled, and a cab goes on with its ride when the copy of Fleet that holds it dies.

Box 1 closed on 2026-12-23, box 2 on 2026-12-24 and box 3 on 2026-12-27. Each box has its retrospective in `docs/retros/`.

**V1 meets its exit, within its cap of four boxes.** All 25 slices of the two chapters are built, all their specs are green, and a shift and a ride run from start to end across both services.

## Releases

The repo is released on GitHub from v1.0.0 on, which marks `bc87e1f`, with all that boxes 1 to 7 built. Fixes, moved pins and new things come out as later versions, numbered as `AGENTS.md` says, on [the releases page](https://github.com/erikshafer/CritterCabs/releases).

## What comes next

V1 is written up: the first posts come out of the retrospectives. Drafts stay out of this repo. Beside that runs one spike, the tenth: [how many cabs whose code never returns hold up the others, who notices, and what gets one going again](handoffs/spike-10.md)? It ends in findings, and mends nothing under `src/`. When building goes on, the first handoff reads its group in [`open-items.md`](open-items.md) first. The eighth spike asked [how Dispatch's gRPC calls can leave a copy of Fleet that hangs](../spikes/08-leave-a-hung-copy/FINDINGS.md), and box 7 built what it found. A ninth spike measured this repo's own record: [where did the work wait, which check found which fault, and which work that repeats rests on nothing written](../spikes/09-the-process-by-its-record/FINDINGS.md)? It changed nothing by itself. The first thing built from it is a rule, on trial in box 7 and kept at its close: a pass's pull request that does just what its handoff says merges without Erik's yes, and a decision that is cheap to undo goes on without him (`AGENTS.md`, "Who says yes"). A small program shows the gap in Wolverine that box 4 found, when the copy of Fleet that hands out the cabs hangs and keeps its lock. It is in the [public repo of repros](https://github.com/erikshafer/critter-stack-repros-2026-dec), and the draft of its issue waits for Erik.

The look-over is a skill since 2026-12-29, built outside any box, and [its report](handoffs/look-over-skill-report.md) has the first scores and [a page of its own](skills/look-over/scores.md) the later ones. Every handoff and every pass from then on is looked over by it, and each verdict is kept in `docs/look-overs/`. A handoff's freeze may merge without Erik's yes too, on trial for one box, as he ruled at box 7's close with [what the first trial counted](who-says-yes-trial.md). The rules and the skill now say so, the next box that opens is the trial's box, and [a page of its own](freeze-trial.md) says what it is judged by.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-18 | The pass 1 handoff, pass 1 and the PR 1 merge: good state 1 |
| 1 | 2 | 2026-12-18 to 2026-12-23 | The five spikes, with their handoffs, merges and pin moves: good state 2 |
| 1 | 3 | 2026-12-23 | The charter's cards and its pull request: good state 3 |
| 1 | 4 | 2026-12-23 | Chapter 1 modelled, and declared in code with its specs pending: good state 4 |
| 1 | 5 | 2026-12-23 | The first slice, Start a shift, built with its 14 specs green: good state 5 |
| 1 | 6 | 2026-12-23 | The second slice, Commission a cab, built with its 2 specs green |
| 1 | 7 | 2026-12-23 | The third slice, Onboard a driver, built with its 3 specs green |
| 2 | 1 | 2026-12-24 | The fourth slice, Install a terminal, built with its 6 specs green |
| 2 | 2 | 2026-12-24 | The fifth slice, Enter a zone, built with its 9 specs green |
| 2 | 3 | 2026-12-24 | The ride modelled in 18 slices, and declared in code with its 134 specs pending |
| 2 | 4 | 2026-12-24 | The sixth slice, See the cabs on shift, built with its 12 specs green |
| 2 | 5 | 2026-12-24 | The seventh slice, End a shift, built with its 13 specs green, and chapter 1 finished |
| 2 | 6 | 2026-12-24 | One driver, one cab: a gap in Start a shift that the review of the decisions had found, closed with one more spec |
| 3 | 1 | 2026-12-24 | The first two slices of the ride, Request a ride and See a ride, built in Dispatch with their 13 specs green: good state 1 |
| 3 | 2 | 2026-12-25 | The third slice of the ride, Find a free cab, built in Fleet with its 19 specs green, and the first call between the services: good state 2 |
| 3 | 3 | 2026-12-25 | Three more slices of the ride, Offer the ride to a cab, Put the offer to the cab and Let an offer lapse, built with their 29 specs green, and two more in Find a free cab: good state 3 |
| 3 | 4 | 2026-12-26 | Five more slices of the ride, Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab and Take a cab's no, built with their 38 specs green, and one more in Offer the ride to a cab: good state 4 |
| 3 | 5 | 2026-12-26 | One more slice of the ride, See the terminal, built with its 13 specs green: good state 5 |
| 3 | 6 | 2026-12-27 | Two more slices of the ride, Pick the customer up and Record the pick-up, built with their 17 specs green, and three more in See the terminal: good state 6 |
| 3 | 7 | 2026-12-27 | The last two slices of box 3, Drop the customer off and Record the drop-off, built with their 15 specs green, and one more each in Pick the customer up and See a ride. A ride runs from the request to the drop-off: good state 7 |
| 4 | 1 | 2026-12-27 | One more slice of the ride, Decline an offer, built with its 11 specs green, and ten more in six other slices, one of them in chapter 1: good state 1 |
| 4 | 2 | 2026-12-27 | The last slice of the ride, Cancel a ride, built with its 13 specs green, and four more in three slices of Fleet, two of them in chapter 1. V1 meets its exit: good state 2 |
| 4 | 3 | 2026-12-27 | Two copies of Fleet, started by the one command. When one is killed, the other goes on with its cabs and their rides after about 5 seconds, and a test shows it: good state 3 |
| 5 | 1 | 2026-12-27 | The live screen: Fleet pushes the driver's screen to the terminal over an open gRPC stream, also after a copy of Fleet dies, with four more specs green in See the terminal: good state 1 |
| 6 | 1 | 2026-12-27 | The simulator: 20 drivers and 25 customers run the company by themselves, started from the dashboard, and a test kills a copy of Fleet meanwhile: good state 1 |
| 6 | 2 | 2026-12-28 | The drivers over gRPC alone: each of a driver's seven commands has a call beside its endpoint, with the same check, and the simulator's drivers use them: good state 2 |
| 7 | 1 | 2026-12-29 | The calls: a call from Dispatch that has no answer after a second goes out again over a new connection, and so leaves a copy of Fleet that hangs: good state 1 |
| 7 | 2 | 2026-12-29 | The leader: the cabs of a copy of Fleet that hangs go to the other after about 5 seconds, also when it is the one that hands out the cabs, and a test shows it: good state 2 |

## Slice stages

The four stages are in `docs/charter.md`, and each chapter's slices are listed in `docs/event-model/README.md`.

| Chapter | Slices | Stage |
|---|---|---|
| 1, a cab's shift | All seven | Green, 64 specs |
| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 14 specs |
| 2, a ride | Find a free cab, in Fleet | Green, 25 specs |
| 2, a ride | Offer the ride to a cab and Let an offer lapse, in Dispatch, and Put the offer to the cab, in Fleet | Green, 34 specs |
| 2, a ride | Assign the ride and Take a cab's no, in Dispatch, and Accept an offer, Confirm the ride to the cab and Release a cab, in Fleet | Green, 38 specs |
| 2, a ride | See the terminal, in Fleet | Green, 20 specs |
| 2, a ride | Pick the customer up, in Fleet, and Record the pick-up, in Dispatch | Green, 19 specs |
| 2, a ride | Drop the customer off, in Fleet, and Record the drop-off, in Dispatch | Green, 16 specs |
| 2, a ride | Decline an offer, in Fleet | Green, 12 specs |
| 2, a ride | Cancel a ride, in Dispatch | Green, 13 specs |

## Pinned list

Nothing. The simulator was on it from 2026-12-27 until box 6 took it up the same day.
