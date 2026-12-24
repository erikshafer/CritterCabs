# Box 1

- **Covers:** box 1, passes 1 to 13, and its close: the footing, the spikes, the charter, chapter 1 modelled and declared, and its first three slices. Spike 6's results are in pull request 22, still open.
- **Held:** 2026-12-23, in the thread "Close box 1".
- **Pull requests:** 1 to 34.
- **Written:** 2026-12-23, in that thread, from the reports, the pull requests and the threads' own times.
- **Rulings:** `docs/rulings/box-1.md`, under "Box 1's close".
- **For JasperFx:** eleven Wolverine issues, all closed: [#6759](https://github.com/JasperFx/wolverine/issues/6759) to [#6763](https://github.com/JasperFx/wolverine/issues/6763), [#6811](https://github.com/JasperFx/wolverine/issues/6811), [#6814](https://github.com/JasperFx/wolverine/issues/6814) and [#6898](https://github.com/JasperFx/wolverine/issues/6898) to [#6901](https://github.com/JasperFx/wolverine/issues/6901). Two merged pull requests: [#6813](https://github.com/JasperFx/wolverine/pull/6813) and [#6815](https://github.com/JasperFx/wolverine/pull/6815). One Bobcat issue, still open: [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991), from spike 3. 21 drafts are parked.
- **Posts:** none yet.

The deliverable was met in the fifth of seven sessions, and the last two built two more slices. 20 of chapter 1's 44 specs are green.

## What it cost

| Part | By the clock | Threads at work | Erik's decisions |
|---|---|---|---|
| Start a shift, 14 specs | 1 h 46 min | 44 min | 5 |
| Commission a cab, 2 specs | 2 h 16 min | 29 min | 4 |
| Onboard a driver, 3 specs | 1 h 12 min | 29 min | 3 |
| Chapter 1 modelled | 4 h 14 min | at most 1 h 25 min | 12 cards, and answers in chat |
| Chapter 1 declared | 42 min | not split | 3 |
| The charter | 1 h 2 min | not split | 12 rulings |
| Spikes 1 to 5, with two pin moves | 5 days | about 4 h of passes, drafting and look-overs not counted | not counted |

The clock runs from a part's first thread to its last merge. Each slice took two pull requests, one for its handoff and one for its pass. Tokens and plan usage were never measured.

## What went well

- The slices rest on what the spikes measured: send to the cab and answer at once, one shared host with a reset, and how long the gap at the check can be.
- None of the three slices' look-overs found a fault in the code.
- Findings came back as releases. The issues filed on 2026-12-18 were fixed in Wolverine 7.3.0, in use here on 2026-12-21, and those of 2026-12-22 in 7.4.1, in use that night.
- An independent review, which Erik asked for, took the model from 27 specs to 34. A later remark by Erik about a cab "programmed with the wrong identity" led to the terminal's slice.

## What it taught

- A slice is built in its handoff. Drafting took 14 to 29 minutes, since the thread builds the slice and tries to break it first. The pass took about 4.
- Green specs don't show that every rule is tested. Commission a cab's two still passed without its unique index. Putting in one fault at a time showed that.
- A session counted by result says little about effort. Five spikes were one session, and so was a slice of two specs.

## What slipped

- Waiting, for an answer or for another pull request, was about 3½ of the three slices' 5¼ hours.
- The three slices added 683 lines under `src/` and `tests/`, and 3,030 lines of handoffs and reports, which hold that code again.
- Projected times ran high. For spike 5 it was five hours, against 45 minutes spent.
- The model's gaps showed only in building. Nothing gives a terminal the driver's id, and a lost answer hides a cab's.

## Watch next

- These three slices are the easy kind. None uses two services, gRPC, a reminder or a timed step, so a ride's slice may cost more.
- Whether a small slice needs a handoff of about 600 lines, two look-overs and a report.

## Worth a post

- A gRPC call that goes round an actor's mailbox: 18 of 20 overlapping calls refused.
- A cab whose node dies: about a minute of silence, nothing lost, and the order gone.
- Two cabs, one number, the same instant.
- From a whiteboard to C#, and what the import loses on the way.

## Put to Erik

The cap on boxes for v1, on a card: four boxes in all, three in all, or ruled after box 2. Claude guessed that v1 needs about 15 more sessions; three boxes would leave 14, and four leave 21. Erik picked four.

Box 2's goal, on a card: finish the shift and model the ride midway, model it last, or get a first ride accepted. Erik leaned to finishing the shift, and first asked whether "an actual Cab Driver and Operator" would see sense in it. An independent review found that a dispatcher would miss which cabs are free, so the ride's model moved ahead of the last two slices. Erik picked that order.
