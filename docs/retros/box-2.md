# Box 2

- **Covers:** box 2, passes 1 to 8, and its close: chapter 1's last four slices, the ride modelled and declared in code, one bug fixed, and the `expert-review` skill.
- **Held:** 2026-12-24, in the thread "Close box 2".
- **Pull requests:** 36 to 52. Box 1's spike 6, number 22, merged in between.
- **Written:** 2026-12-24, in that thread, from the reports, the pull requests and the threads' own times.
- **Rulings:** `docs/rulings/box-2.md`.
- **For JasperFx:** nothing was opened. Seven more drafts are parked, beside box 1's 21.
- **Posts:** none yet.

**The deliverable was met in five of seven sessions, all in one day.** A sixth fixed a bug that box 1 had shipped. The seventh was not used. Chapter 1 is finished with 61 specs green, and the ride waits in code with 134 pending.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| Install a terminal, 6 specs | 8 h 58 min, a night in it | 16 min |
| Enter a zone, 9 specs | 1 h 19 min | 24 min |
| The ride modelled, 134 specs | 1 h | 23 min |
| The ride declared | 1 h 50 min | 15 min |
| See the cabs on shift, 12 specs | 2 h 45 min | 19 min |
| End a shift, 13 specs | 47 min | 14 min |
| One driver, one cab, 1 spec | 2 h 23 min | 17 min |
| The `expert-review` skill, passes 6 and 8 | 7 h 39 min | 98.07 dollars of test runs, at list price |

The clock runs from a part's first thread to its last merge, and drafting to its first pull request. Each pass that built code took 3 or 4 minutes. The parts overlap. Erik's decisions were not counted this time, and tokens were not measured.

## What surprised us

- **A bug with green specs.** Two starts of one driver at the same instant put 40 of 40 drivers in two cabs. Start a shift had passed its 14 specs and its look-over. A review of the decisions found it, not a test. One unique index mended it: none in 320 races since.
- **The fix can be undone by old code.** An older copy of Fleet that starts last removes that index without a word, and 26 of 40 drivers were in two cabs again. The first look-over missed it, because it had started the old copy first.
- **A cab that wasn't there.** A cab released after its shift came back on the office's board as cab 0, in no zone, while every spec as modelled passed.
- **"Accepted" is not "done".** With two copies of Fleet, a driver can be told "Cab 12 has a ride" for 5 seconds after the drop-off was accepted.

## The expert's review of the box

**Its verdict was Sound,** with nothing to settle first and no card. It was the skill's first use on a close, and took about 9 minutes. Its cost was not measured.

- **It found four new things,** all in `docs/open-items.md`. The sharpest: a driver's end of shift, answered 202, is lost for good when its save fails.
- **What found them:** one came from the skill's own lists. The others came from questions asked by hand and from trying to break running code, which the skill never asks for.
- **What didn't fit:** the skill is written for a merge, and a close settles little.
- **It was no clean test.** The reviewer had been shown project notes with the known finds.

## What went well

- The expert's review changed three rules of the ride before any code was written. In a simulation, one of them cut the yeses that come too late from 22% to 2%.
- 89 faults were put into the code on purpose, and the specs caught 85, two of them only after End a shift got two specs that nobody had modelled.
- No look-over found a fault in a pass that built code.

## What slipped

- **More paper for each line of code.** The four slices and the fix added 983 lines of code and specs, and 5,533 lines of handoffs and reports. That is 5.6 to 1, and it was 4.4 to 1 in box 1.
- **Much of the clock was waiting.** The office's board waited 1 h 40 min between its handoff's pull request and its merge, and the ride's declaration 1 h 17 min for its pass.
- **The skill took more than a slice does.** It met 12 of its 13 criteria. It still misses a message that never arrives, and a spec that passes on the wrong clock.
- **The state page had grown to 3,080 words.** It says "one page". The open items now have a file of their own.

## Watch next

- No slice between two services is built yet. What one costs is a guess.
- Whether a handoff has to hold the whole code again.
- Whether an accepted message is still lost after a failed save. The ride counts on messages being sent again.

## Worth a post

- Green specs, and one driver in two cabs.
- The old copy that took the lock off the door.
- What a reviewer who had no part in the work finds, and what it costs to make one repeatable.
- The driver who can't go home.

## Put to Erik

Two cards. Erik picked the recommended option on both, and `docs/rulings/box-2.md` has them.

- **The ride against v1's cap:** keep all 18 slices, and build the two ends of a call in one session. Cutting the no, the lapse and the cancel now was the main other choice.
- **The unused session:** box 2 closes without it. It could have started Dispatch.
