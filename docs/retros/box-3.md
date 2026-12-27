# Box 3

- **Covers:** box 3, passes 1 to 8, and its close: 16 of the ride's 18 slices, in Dispatch and Fleet, and Aspire with CritterWatch.
- **Held:** 2026-12-27, in the thread "Close box 3".
- **Pull requests:** 54 to 70. Number 66, on naming the paid AI skills and no more, merged in between.
- **Written:** 2026-12-27, in that thread, from the reports, the pull requests and the threads' own times.
- **Rulings:** `docs/rulings/box-3.md`.
- **For JasperFx:** no issue was opened. Nine more drafts are parked. What can be shown of all the drafts so far is in a public repo of small programs, [critter-stack-repros-2026-dec](https://github.com/erikshafer/critter-stack-repros-2026-dec).
- **Posts:** none yet.

**The deliverable was met, with all seven sessions spent.** A customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services. 152 of the ride's 169 specs are green. The other 17 are a driver's no and the cancel.

## What it cost

| Part | By the clock | Of that, drafting |
|---|---|---|
| Request a ride, and See a ride, 13 specs | 1 h 28 min | 27 min |
| Find a free cab, 19 specs | 20 h 27 min, a night and a day in it | 30 min |
| Aspire and CritterWatch, 3 tests | 1 h 46 min | 1 h 2 min |
| The offer and its lapse, 31 specs | 2 h | 54 min |
| The driver's yes and Dispatch's answer, 39 specs | 22 h 50 min, a night and a day in it | 1 h 9 min |
| See the terminal, 13 specs | 1 h 23 min | 35 min |
| The pick-up, 20 specs | 1 h 29 min | 29 min |
| The drop-off, 17 specs | 1 h 17 min | 36 min |

The clock runs from a part's first thread to its last merge, and drafting to its first pull request. Each pass took 4 to 6 minutes. The rulings hold 14 cards that Erik ruled, the one at this close included, and the yeses to a merge or a run come on top. Tokens were not measured.

## What surprised us

- **A saved ride that nobody remembered.** With Wolverine's default, 100 rides that waited for Fleet's answer were all forgotten when Dispatch was killed. One line, `UseDurableLocalQueues`, brought back all 100. No test had failed.
- **We killed the services and forgot the database.** With that mended, no ride was lost any more when Dispatch or Fleet was killed. Then a look-over stopped PostgreSQL: 13 to 20 of 60 rides were never looked for again. The answer had come, could not be saved, and was dropped after 0.4 seconds. Now a ride saves its next step together with the question, and none has been forgotten since.
- **A driver's yes can get lost in three rare ways,** and a look-over found them after the handoff's own trials had passed. One is a [bug in gRPC for .NET](https://github.com/grpc/grpc-dotnet/issues/2777), seen once by chance and in none of 41 starts aimed at it. All three are mended. One more way is left, and needs two copies of Fleet.
- **"No" had to be a message.** Offers made at the same instant all pass the check, and the cab takes one. Until the cab told Dispatch about the others, 13 of 25 rides had a cab after 107 seconds. Now all 25 have one after 72.
- **Green specs that check nothing.** The spec "gives up after 10 minutes" also passes when Dispatch gives up after one. And a screen that read "Off shift" for every cab passed all 13 of its specs in a trial.

## The expert's review of the box

**Its verdict was Sound,** with nothing to settle first and no card. It took about 11 minutes. Its cost was not measured.

- **It found three new things for Decline an offer,** and three smaller ones. They are in `docs/open-items.md`, but for one: the event model's notes described a reminder that no code has, and now say so.
- **What found them:** the skill's two lists, and one trick of the reviewer's own. It put six wrong changes into one copy of the code and ran the suite once. All 319 specs and tests stayed green, so no spec holds any of the six. Four are in the open items. The other two change a recorded time that nothing reads.
- **It was no clean test, as at box 2.** Project notes were shown to the reviewer before it began, and it read the open items before it wrote out its lists.
- **It didn't check** two copies of a service, killed services, or the cab against the paid AI skill on actors.

## What went well

- **The look-overs earned their time on the handoffs, not on the passes.** Three of eight handoffs had a fault in their code, five faults in all, each mended before the merge. No pass had one, though a test in the last could upset the test after it.
- **341 faults were put into the code on purpose,** and the specs and tests caught 312.
- **Less paper for each line of code:** the slices, without the Aspire pass, added 6,109 lines of code and specs, and 20,376 of handoffs and reports. That is 3.3 to 1, and it was 5.6 to 1 in box 2.
- **Both ends of a call in one session worked.** It came to about 22 specs a session, against 10 for box 2's four slices in one service.

## What slipped

- **38 of the box's 53 hours were three waits,** each for the answer to a card, two of them with a night in it. The other six parts together took under 10 hours.
- **A handoff grew to 205 KB.** It holds the code again, and so does its report.
- **Some gaps were written down where nobody would look.** Two rules without a spec stood only in pass 2's handoff. The review found them again.

## V1 against its cap

**V1 fits.** The plan at box 2's close was 10 sessions for the ride, or 12, out of 14. Seven were spent, and two slices are left, with 8 and 9 specs. At one session each the ride ends at nine. The cancel was to be cut first if no ride had reached its drop-off. One has, so it stays.

## Watch next

- Two copies of a service. Every trial with two was started by hand, and the AppHost starts one of each.
- Whether a handoff without the whole code would do. Still not tried.
- Nothing in the repo drives the company. Whoever starts it sends each request by hand.

## Worth a post

- We killed everything but the database.
- The spec that would let you give up after a minute.
- Thirty rides, thirty free cabs, and two hundred noes.
- One command, two services, and a model that draws itself.

## Put to Erik

Box 4's goal, on a card: finish the ride and then run two copies of Fleet, only finish the ride, or finish it and add a cab that sets itself a reminder. Only finishing was the cheapest, at about two sessions and not three. Erik picked the first, which Claude had recommended.
