# State

*Rewritten in place. Kept to one page. What is open, and when it comes due, is in [`open-items.md`](open-items.md).*

## Box

Box 3: seven sessions, two spent. **Its goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services.** That is 13 of the ride's 18 slices.

V1's cap is four boxes in all, so box 4 is the last. Box 1 closed on 2026-12-23 and box 2 on 2026-12-24, each with its deliverable met, box 2 with one of its seven sessions unused (`docs/retros/`).

## Plan: box 3's good states, cut from the bottom

One session each. The count is a guess until the first call between the services is built.

1. Request a ride, and See a ride: Dispatch runs for the first time. Met on 2026-12-24.
2. Find a free cab: the first call between the services. Met on 2026-12-25.
3. Offer the ride to a cab, and Put the offer to the cab.
4. Accept an offer, and Assign the ride.
5. Confirm the ride to the cab, and See the terminal.
6. The pick-up, on both sides.
7. The drop-off, on both sides.

Aspire and CritterWatch come in between the second and the third, with a pass of their own. It is handed off, in `docs/handoffs/box-3-pass-3.md`, and spends none of the seven sessions.

If the box runs short, it is cut from the bottom of this list and not extended. The driver's no, the lapse of an offer and the cancel are left for box 4.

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

## Slice stages

The four stages are in `docs/charter.md`, and each chapter's slices are listed in `docs/event-model/README.md`.

| Chapter | Slices | Stage |
|---|---|---|
| 1, a cab's shift | All seven | Green, 61 specs |
| 2, a ride | Request a ride and See a ride, in Dispatch | Green, 13 specs |
| 2, a ride | Find a free cab, in Fleet | Green, 19 specs |
| 2, a ride | The other 15: seven in Dispatch, eight in Fleet | Declared, 109 specs pending |

## Pinned list

Nothing is pinned.
