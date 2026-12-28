# State

*Rewritten in place. Kept to one page. What is open, and when it comes due, is in [`open-items.md`](open-items.md).*

## Box

Box 5: two sessions at most, one spent, and the first after v1. **Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies.** One session is planned. The second is spare, for what the reviews find.

V1 is finished. Box 4, its last, closed on 2026-12-27 with its deliverable met and all three sessions spent: a driver can say no, a ride can be cancelled, and a cab goes on with its ride when the copy of Fleet that holds it dies.

Box 1 closed on 2026-12-23, box 2 on 2026-12-24 and box 3 on 2026-12-27. Each has its retrospective in `docs/retros/`.

**V1 meets its exit, within its cap of four boxes.** All 25 slices of the two chapters are built, all their specs are green, and a shift and a ride run from start to end across both services.

## Plan: box 5's good state

1. The live screen: Fleet pushes the driver's screen to the terminal over an open stream, and a test kills a copy of Fleet while twelve terminals watch. Met on 2026-12-27.

The box closes with an expert review and a retrospective.

## What comes next

V1 is written up: the first posts come out of the four retrospectives. Box 5 runs beside that. Drafts stay out of this repo.

The seventh spike ran beside it on 2026-12-27: [Fleet can push each offer to a driver's terminal over an open gRPC stream](../spikes/07-a-stream-from-an-actor/FINDINGS.md), and none is lost when a copy of Fleet is killed, if the stream reads the cab's events. It changed nothing under `src/`. Box 5 builds what it found.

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

- Build a simulator: customers and drivers that run the company by themselves, so that one command shows rides, noes and a killed copy. It has to cope with the waits under "When something first runs outside the specs" in `docs/open-items.md`. Comes up again once the first posts are out, or when a talk needs a live demo, whichever is first. (Erik asked for the pin on 2026-12-27. When it comes up again is Claude's proposal.)
