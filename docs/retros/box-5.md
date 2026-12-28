# Box 5

- **Covers:** box 5, pass 1 and its close: Fleet pushes the driver's screen to the cab's terminal over an open gRPC stream. It is the first box after v1.
- **Held:** 2026-12-27, in the thread "Close box 5".
- **Pull requests:** 82 and 83.
- **Written:** 2026-12-27, in that thread, from the report, the pull requests and the threads' own times.
- **Rulings:** `docs/rulings/box-5.md`.
- **For JasperFx:** nothing new. The box was built on what spike 7 had found the same day, which is open as [marten#6502](https://github.com/JasperFx/marten/issues/6502) and [wolverine#7052](https://github.com/JasperFx/wolverine/issues/7052) to [#7055](https://github.com/JasperFx/wolverine/issues/7055).
- **Posts:** none yet.

**The deliverable was met, with one of two sessions spent.** A driver's terminal shows each offer as soon as the cab has it, also after a copy of Fleet dies. In the handoff's trial an offer was there 0.02 seconds after Dispatch had made it, as the median, and in the review's 0.04. The most was 5.5 seconds, with a copy killed. See the terminal has four more specs, and nine tests are new. All 384 specs and tests are green.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| The live screen, 4 specs and 9 tests | 3 h 37 min | 1 h 54 min |

Counted as in box 4: the clock runs from the part's first thread to its last merge, and drafting to its first pull request. Four cards waited for their answers for 2 h 16 min of it, though work went on during the first two. The pass took about 6 minutes. Tokens were not measured. Spike 7, which belongs to no box, had taken 2 h 19 min before that.

## What surprised us

- **Two green tests had a week to live.** They read the real clock, and their offer held until 4 January 2027. They had passed 20 times in the cloud, on Erik's PC and in CI. The look-over moved the clock nine days on, and both failed.
- **The reason for a cancel can be gone in 25 milliseconds.** The next offer takes it off the screen. That was ruled in box 3, and nobody had measured it.
- **About 75 terminals are enough to use up PostgreSQL's connections,** when they all look at once. Each look takes one, PostgreSQL allows 100, and the company holds almost 40 before the first terminal calls.
- **A copy that hangs costs a terminal more than one that dies.** After a kill the terminals had a screen again within a second. After a freeze some waited up to 40 seconds, and 10 to 17 once a terminal gave up after 2 seconds without a first screen.

## The expert's review of the box

**Its verdict was Sound,** with nothing to settle first and no card. It took about 24 minutes. Its cost was not measured.

- **It found three new things,** and all can wait: the 25 milliseconds, the connections, and three rules of the stream that no test holds, two of which only the frozen handoff had named. They are in `docs/open-items.md`.
- **It answered a question that both look-overs had left to it.** Does the ping on the connection to PostgreSQL need a test now? No: without it an offer is at most 5 seconds late, and two tests hold that.
- **It was no clean test, as at boxes 2 to 4.** Project notes were shown to the reviewer before it began.
- **It didn't check** Windows, a leader that hangs, or a real terminal on a mobile network.

## What went well

- **The spike paid off the same day.** The stream reads what the cab has saved, ends itself when Fleet stops, and rings with `NOTIFY`. So none of the five issues needs a way round it in this code.
- **All 19 faults put into the code on purpose for the handoff were caught,** and the handoff itself named four things that no test holds.
- **The weak test of box 4 is mended for good.** The one that kills a copy of Fleet now fails when its kill hits nothing, and it has passed on Windows.
- **No look-over found a fault in Fleet's code.** The one mend was in a test file.

## What slipped

- **The tests with an end date got through the handoff, its look-over and the pass.** Only the look-over of the pass's pull request asked what happens on a later day.
- **Rules without a test turn up again,** as in box 4. One more was found by a look-over and got its test with the mend.
- **Paper:** 663 lines of code, specs and tests to 1,870 of handoff and report. That is 2.8 to 1, and it was 3.8 to 1 in box 4.
- **A handoff without the whole code is still not tried.** It has been under "Watch next" since box 2.

## Watch next

- Only tests hold the stream open. The first real user is a terminal or the simulator, and the 25 milliseconds and the connections come due with it.
- The specs play in January 2027. A test that uses their dates and doesn't set the clock breaks when that month comes.
- The 0.02 seconds were not measured on Windows.

## Worth a post

- The green tests with a week to live.
- "Customer cancelled", for 25 milliseconds.
- Four milliseconds, and the ways a stream lies, from spike 7.

## Put to Erik

One card at the close, on what runs next beside the posts, and `docs/rulings/box-5.md` has it. Erik picked the option that Claude had recommended: a small program and an issue draft for the leader that hangs and keeps its lock. The other choices were the simulator, and only the posts.
