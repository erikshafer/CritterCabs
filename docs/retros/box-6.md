# Box 6

- **Covers:** box 6, passes 1 and 2, and its close: a simulator that plays the drivers and the customers, and a driver's seven commands over gRPC.
- **Held:** 2026-12-28, in the thread "Close box 6".
- **Pull requests:** 85 to 88.
- **Written:** 2026-12-28, in that thread, from the reports, the pull requests, the review and the threads' own times.
- **Rulings:** `docs/rulings/box-6.md`.
- **For JasperFx:** nothing new. Neither pass and neither look-over found a gap, and nor did the review.
- **Posts:** none yet.

**The deliverable was met, with two of three sessions spent.** 20 cabs and their customers run by themselves, and the drivers use gRPC for everything. In the exit's run of 10 minutes, with a copy of Fleet killed after 3, all 569 rides ended: 483 dropped off, 86 cancelled, none lost. The box added 30 tests and no spec, since the Event Model didn't change. All 414 specs and tests are green.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| The simulator, 1 test | 11 h | 1 h 4 min |
| The drivers over gRPC, 29 tests | 2 h 40 min | 40 min |

Counted as in boxes 4 and 5: the clock runs from a part's first thread to its last merge, and drafting to its first pull request. **Three quarters of it was waiting.** Five cards and one message waited for their answers for 10 h 35 min, though work went on during two of the cards. The longest wait, 8 h 31 min, was overnight. The passes took about 8 and 7 minutes. Tokens were not measured.

## What surprised us

- **A program that judges has to be judged itself.** The simulator's last line says whether all was well, and it was wrong both ways. As first written it would have called a healthy run bad, about once in 270 runs of its test by a small model of the searches, and with few cabs it still does. And it calls a day good on which nobody was driven anywhere.
- **An offer that nobody answers costs its ride up to 40 seconds.** One ride met three of them and waited 119 seconds for a cab, with nothing wrong. Two minutes of patience at the end had looked like plenty.
- **A client that calls again and again can keep every old connection.** While PostgreSQL was away for 100 seconds, the 20 terminals left about 1,700 open. One line closes them, and gRPC's .NET client doesn't do it by itself once it is given a handler of its own.
- **20 cabs can use up PostgreSQL's 100 connections too,** when PostgreSQL is slow. It refused 96. Every ride still ended.
- **A second way in cost no second set of rules.** Each gRPC call runs the check of its HTTP endpoint. The look-over sent 28 commands both ways, and only an empty zone got different words.

## The expert's review of the box

**Its verdict was Sound,** with nothing to settle first and no card. It took about 32 minutes. Its cost was not measured.

- **It found three things about the simulator's verdict,** and all can wait. It passes when no ride was driven. Started by the button, it never says that something is wrong. And with few cabs it raises a false alarm. The second should be mended before a talk. They are in `docs/open-items.md`, with two smaller finds: the slow PostgreSQL, and five rules that no test holds.
- **It ran the exit again,** on the code as merged, and counted the same rides in Dispatch's own events.
- **What held up:** the seven new calls sent twice, PostgreSQL slowed to a twentieth of a processor core for 40 seconds, and the specs of both services with the clock moved nine days on. A ride in two cabs, which the first handoff had not tried, is named in a run with a time.
- **It was no clean test, as at boxes 2 to 5.** The rulings, the state page and the open items were on the reviewer's screen before its own two lists.
- **It didn't check** Windows, a killed Dispatch, or a leader that hangs.

## What went well

- **The exit held each time.** The final trial of each handoff ran for 10 minutes with a copy of Fleet killed, 561 rides and 546, and none was lost.
- **Both handoffs worked on Windows as written,** on the first run.
- **No look-over found a fault in Fleet or Dispatch.** Both mends to code were in the simulator.
- **All ten faults put into the seven calls on purpose were caught** by the new tests.
- **Less paper:** 1,066 lines of code and tests to 2,510 of handoffs and reports. That is 2.4 to 1, and it was 2.8 to 1 in box 5.

## What slipped

- **The patience at the end was set wrong twice.** The first handoff gave open rides 2 minutes, and its look-over made that 5. Dispatch looks for a cab for 10, so with few cabs that is still too short.
- **A known weak spot got no open item.** The first pass reported that the simulator's test doesn't check whether its kill hit anything. The look-over showed that it does hit, and the test stayed as it was. It is written down only now.
- **Rules without a test turn up again,** as in boxes 4 and 5.
- **A handoff without the whole code is still not tried.** It has been under "Watch next" since box 2.

## Watch next

- The simulator's verdict, before anyone sees it in a talk.
- The run of 10 minutes was never made on Erik's PC. The longest there is 60 seconds, and no copy of Fleet was killed in it.
- The runs on Erik's PC started the simulator with Aspire's command, and not with a press on the button.

## Worth a post

- "All is well", and nobody was driven anywhere.
- One check, two ways in: a driver's commands over HTTP and over gRPC.
- The 1,700 connections that nobody closed.

## Put to Erik

One card at the close, on what runs next beside the posts, and `docs/rulings/box-6.md` has it. Erik picked the option that Claude had recommended: a spike on how Dispatch's gRPC calls can leave a copy of Fleet that hangs. The other choices were to mend the simulator's verdict, and only the posts.
