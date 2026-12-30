# Box 7

- **Covers:** box 7, passes 1 and 2, the trial of "Who says yes", and the box's close: the company goes on when a copy of Fleet hangs.
- **Held:** 2026-12-29, in the thread "Close box 7".
- **Pull requests:** 98 and 100 to 105. 101 was closed without a merge.
- **Written:** 2026-12-29, in that thread, from the reports, the look-overs, the review and the threads' own times.
- **Rulings:** `docs/rulings/box-7.md`. Those on the trial itself are in `docs/rulings/box-6.md`.
- **For JasperFx:** no issue opened. A leader that hangs keeps its lock, which box 4 had found, and Fleet now works around it. Its draft stays on hold. New is what WolverineFx 7.5 will bring: a lock for each slot, which any copy that hangs keeps. It is in `docs/open-items.md`.
- **Posts:** none yet.

**The goal was met, with both sessions spent.** In the exit's run of 10 minutes the copy that hands out the cabs stood still three times for 25 seconds. All 530 rides ended, 455 dropped off and 75 cancelled. No question and no offer went without an answer, and the cabs had moved after 5.7 seconds at most, where the box allowed 15. The box added 8 tests and no spec, since the Event Model didn't change. All 422 specs and tests are green.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| The calls, 6 tests | 3 h 14 min | 1 h 22 min |
| The leader, 2 tests | 6 h 4 min | 4 h 25 min |

Counted as in boxes 4 to 6: the clock runs from a part's first thread to its last merge, and drafting to its first pull request. **More than a third of it was waiting,** 3 h 20 min of 9 h 18 min, and one card had 2 h 47 min of that. It was three quarters in box 6. The passes took about 5, 6 and 9 minutes, the first of them the one that stopped. Tokens were not measured.

## What surprised us

- **A copy that hangs is worse than one that dies.** When one dies, nobody takes the connection, and everyone notices. One that hangs is still sent calls, and still holds what it held. It took two mends, one for each side, and neither helps alone.
- **Windows takes 2 seconds to refuse a connection, and Linux none.** One test took for granted that it comes at once. It was green on Linux each time, and stopped the first pass on Erik's PC.
- **The next Wolverine makes it harder.** 7.5 gives each slot a lock of its own, so that no two copies ever read one slot. A copy that hangs keeps those too. With the same setting on today's version, 21 of 33 offers never got to a cab. Moving the pin will need a ruling.
- **A leader that is well can't be told from one that hangs,** just after PostgreSQL was away. Two rules that were to spare it didn't, so none is in the code. Every ride ended all the same.
- **The driver waits longer than the cab.** The cabs had moved after 5 to 6 seconds, but 12 of 66 terminals had no screen for more than 15, and one for 25.5. The goal spoke of cabs, and so did the test.

## The expert's review of the box

**Its verdict was Sound,** with nothing to settle first and no card. It took about 33 minutes. Its cost was not measured.

- **It made the exit's run,** in the cloud, on the code as merged.
- **It found three new things,** and all can wait. The drivers' screens are the first. The second is a call that is alone when it meets the copy that hangs: 1 in 18 had no answer in 5 seconds, and the customer then waits 30 more. The third is three rules without a test, and without one of them Fleet would stop when PostgreSQL goes away.
- **It made an open item real.** An offer that comes late from a copy that wakes up was only read in the code before. 20 of 20 cabs showed it again when the call wasn't broken off, and none of 60 when it was, as it is today.
- **What it only worked out:** a copy whose process goes on while its cabs are stuck. Nothing takes them away, since the copy still says that it is alive.
- **It was no clean test,** though a better one than before. Its two lists came before the rulings, the state page and the open items, but it had read the project's notes.
- **It didn't check** Windows, a Dispatch that hangs, or WolverineFx 7.5.

## The trial of "Who says yes"

The counts are in [`docs/who-says-yes-trial.md`](../who-says-yes-trial.md). In short:

- **One pull request merged without Erik's yes,** and three small faults got past it. No ride was lost by them.
- **The rule saved little time in this box,** since Erik was there and answered most cards within half an hour. What it saves in a night wasn't tried.
- **He read none of the three frozen handoffs himself,** so the trial has nothing on what a verdict misses that he would find. The build on his PC found the one fault that mattered.

## What went well

- **Each kind of stop was tried many times:** a copy of Fleet frozen for 5 to 150 seconds, both copies at once, and PostgreSQL away meanwhile. No run lost a ride.
- **A handoff is now carried out on Erik's PC before its freeze.** After the first stop, both others went through there as written.
- **Neither pass's look-over had anything to mend,** and the code was the handoff's, byte for byte.
- **The look-overs are kept now.** Five verdicts are in the repo, and this page could be written from them.

## What slipped

- **The first handoff was tried on Linux only,** though the pass runs on Windows. That cost one pass, one more handoff and about 45 minutes.
- **More paper again:** 625 lines of code and tests to 2,700 of handoffs and reports, 4.3 to 1. It was 2.4 to 1 in box 6. The stop added 880 of them, and without those it would be 2.9. The 353 lines of verdicts are not in it.
- **A card had a wrong drawback on it,** and was put again 21 minutes later. The choices and the pick were the same.
- **A weak spot fell out of the open items.** The second handoff said that no test holds what happens after an error in `LeaderWatch.cs`. The open item left that out until this close.
- **A handoff without the whole code is still not tried.** It has been under "Watch next" since box 2.

## Watch next

- The move to WolverineFx 7.5. The box's own test goes red with it, unless a setting is turned off.
- `LeaderWatch.cs` goes once Wolverine frees such a lock by itself.
- The run of 10 minutes was never made on Erik's PC. The longest there is about a minute, with one freeze by hand.

## Worth a post

- A dead server is easy: what a copy that hangs does to calls, and to actors.
- The two seconds that Windows takes to say no.
- Two copies that must never both own a cab, and what that costs when one of them hangs.

## Put to Erik

Three cards at the close, and `docs/rulings/box-7.md` has them. Erik picked the option that Claude had recommended on each.

- **The rule of the trial stays.** The other choices were one more box on trial, only for tests and docs, and to drop it.
- **A handoff's freeze may merge on the look-over's verdict alone,** on trial for one box and on four conditions. It holds once the rules and the skill say so. The other choices were to repeat the skill's running cases first, and to keep his yes.
- **What runs next beside the posts** is a spike on a cab whose code never returns. The other choices were a box for faster driver screens after a freeze, and only the posts.
