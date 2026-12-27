# Box 4

- **Covers:** box 4, passes 1 to 3, and its close: the ride's last two slices, and two copies of Fleet. It is v1's last box, so v1 against its cap is here too.
- **Held:** 2026-12-27, in the thread "Close box 4 and v1".
- **Pull requests:** 72 to 77.
- **Written:** 2026-12-27, in that thread, from the reports, the pull requests and the threads' own times.
- **Rulings:** `docs/rulings/box-4.md`.
- **For JasperFx:** many of the drafts from the spikes and the boxes were opened on the same day. Wolverine's: [7016](https://github.com/JasperFx/wolverine/issues/7016), [7017](https://github.com/JasperFx/wolverine/issues/7017), [7020 to 7035](https://github.com/JasperFx/wolverine/issues?q=is%3Aissue+author%3Aerikshafer+created%3A2026-12-27), and [7042](https://github.com/JasperFx/wolverine/issues/7042) and [7043](https://github.com/JasperFx/wolverine/issues/7043). [Five of Bobcat's](https://github.com/JasperFx/bobcat/issues?q=is%3Aissue+author%3Aerikshafer+created%3A2026-12-27), 1021 to 1025, and two of JasperFx's, [1546](https://github.com/JasperFx/jasperfx/issues/1546) and [1547](https://github.com/JasperFx/jasperfx/issues/1547). Eight fixes to Wolverine were merged that day, [7018, 7019 and 7036 to 7041](https://github.com/JasperFx/wolverine/pulls?q=is%3Apr+author%3Aerikshafer+is%3Amerged+created%3A2026-12-27). One find of this box has no issue yet: a leader that hangs keeps its lock.
- **Posts:** none yet.

**The deliverable was met, with all three sessions spent.** A driver can say no, a customer or the office can cancel, and a cab goes on with its ride when the copy of Fleet that holds it dies. All 251 specs are green, 38 of them new in this box.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| Decline an offer, 21 specs | 1 h 26 min | 32 min |
| Cancel a ride, 17 specs | 1 h 23 min | 35 min |
| Two copies of Fleet, 2 tests | 6 h | 1 h 6 min |

The clock runs from a part's first thread to its last merge, and drafting to its first pull request. Each pass took 5 or 6 minutes. The rulings hold one card that Erik ruled before this close, and the yeses to a merge or a run come on top. Tokens were not measured.

## What surprised us

- **On Wolverine's own timings a killed copy's cabs come back too late.** They were back after 64 seconds, and an offer to a driver holds for 30. With two settings it is about 5.4.
- **A copy that hangs is worse than one that dies.** It still gets its share of the calls. If it is the leader, it also keeps its lock, so nobody hands out its cabs. They waited for all of the 20 seconds that it was stopped.
- **The test that a killed copy is survived passed without a kill.** It looked only at the rides, and those go on when both copies live. The run on Erik's PC noticed it, and the look-over proved it. The test now waits until Aspire says that the copy is finished.
- **A customer who cancels and then gets in rides in a cab that counts as free.** In seven trials 36 of 129 pick-ups were refused because the ride was cancelled. Erik left it as modelled.
- **A driver who went home cost the customer 36 seconds,** until the offer lapsed. The end of a shift now says no to it, and the next offer comes after 0.04.

## The expert's review of the box

**[Its verdict was Sound](https://claude.ai/artifact/1LqQaZEY3tv72qjRc9RYEN),** with nothing to settle first and no card. It took about 21 minutes. Its cost was not measured.

- **It found four new things,** all about a cab's place in the line or a driver's no. They are in `docs/open-items.md`, due with the next handoff that changes `Cab.cs` or `FreeCab.cs`.
- **What found them:** five wrong changes put into one copy of the code, as at box 3. All 353 specs and tests of the two services stayed green. Three of the five showed rules that nobody knew had no spec, one was known, and one only changes the words of a refusal. Probes on the running code found the rest.
- **It tried what the last one had not:** two copies of Fleet, stopped together with their database for 30 and 75 seconds. All 12 cabs moved again within 0.4 seconds, and nothing was lost.
- **It was no clean test, as at boxes 2 and 3.** Project notes were shown to the reviewer before it began. This time it read the open items only after its own lists.
- **It didn't check** a leader that hangs, or the run on Windows.

## What went well

- **No look-over found a fault in a service's code,** in three handoffs and three passes. In box 3 three of eight handoffs had one.
- **The open items did their work.** Both slices had a group there with most of what their handoffs had to settle. Decline an offer needed no card, and Cancel a ride one.
- **78 faults were put into the code on purpose,** and the specs and tests caught 71. One of the other seven can do no harm.

## What slipped

- **Rules without a spec keep turning up.** 21 of the 38 new specs were not in the model. After them the look-overs and the review still found more rules that no spec holds.
- **More paper again.** The two slices added 1,240 lines of code and specs, and 4,732 of handoffs and reports. That is 3.8 to 1, and it was 3.3 to 1 in box 3.
- **Half of the box's 8 h 50 min was one wait,** 4 h 19 min for the answer to a card.
- **A handoff without the whole code is still not tried.** It has been under "Watch next" since box 2.

## V1 against its cap

**V1 meets its exit within its cap of four boxes.** A shift and a ride run from start to end across both services, and every slice's specs are green. It took 23 sessions in ten days, from 2026-12-18 to 2026-12-27, for six spikes, 25 slices and a second copy of Fleet. Box 2 left one of its seven sessions unused. The exit came with box 4's second session, and no slice had to be cut for the cap.

## Watch next

- What v1 knows and has not settled is in `docs/open-items.md`. Most of it comes due when a program first uses the services, when they first run on more than one PC, or when data is first kept.
- Nothing in the repo drives the company. Whoever starts it sends each request by hand, until there is a simulator.
- The mended test has not run on Windows yet.

## Worth a post

- From 64 seconds to 5, with two settings.
- The kill that hit nothing, and the test that passed.
- The copy that hangs is worse than the copy that dies.
- The customer who cancelled and got in.

## Put to Erik

Two cards at the close, and `docs/rulings/box-4.md` has both. Erik picked the option that Claude had recommended on each.

- **What comes after v1:** write it up first. The other choices were a simulator that runs the company by itself, tidying up on the next Wolverine, and a new phase such as fares. Erik also asked to pin the simulator, for when it makes sense.
- **CritterCards' rule of thumb:** two commands that can write one event stream get a spec or a test of the two at the same instant, in handoffs from now on. Leaving it out was the other choice. The rule would not have caught this repo's worst race, one driver in two cabs, since those were two streams.
