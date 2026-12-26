# Rulings of box 2

One entry per ruling, as in `pre-footing.md`. Box 2's goal and its order are in `box-1.md`, under "Box 1's close".

## The fourth slice, Install a terminal

Ruled on cards on 2026-12-24:

- The refusal of a cab's or a driver's number in use gives the id of the one that has it, as `cabId` or `driverId`. So an office that never got the answer to its first call sends it again. The status and the words stay as they are. (Pass 1, 2026-12-24; the option Claude recommended.)
- A cab that loses a terminal to another cab at the same instant ignores its install, after the call was answered 202, as it ignores a second start that gets past the check. The Event Model gets a spec for it, "Ignores a terminal that got past the check", and chapter 1 has 45 specs with it. (Pass 1, 2026-12-24; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- A terminal is installed by a put to `/cabs/{cabId}/terminal`. The endpoint checks the call and answers 202, with no body, once the message to the cab is saved. The cab records the install itself, as it does a start. (Pass 1, 2026-12-24.)
- An unknown cab is refused with 404, and a terminal that is installed in another cab with 409. The time the office sent is not checked. (Pass 1, 2026-12-24.)
- No two cabs keep one terminal, by a unique index on the cab's snapshot. (Pass 1, 2026-12-24.)
- Install a terminal is box 2's first session, since sessions are counted by result. (Pass 1, 2026-12-24.)
- A handoff may give a small change to a file as a patch, with the hash of the whole file, and not as an appendix. (Pass 1, 2026-12-24.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as box 1's passes 10 to 13 did. (Pass 1, 2026-12-24.)

## The fifth slice, Enter a zone

Proposed in the slice's handoff, and ruled by its freeze:

- A position is posted to `/cabs/{cabId}/shifts/{shiftId}/zones`. The endpoint checks the call and answers 202, with no body, once the message to the cab is saved. The cab then records the position or ignores it, as the specs say. (Pass 2, 2026-12-24.)
- An unknown cab, or a shift the cab never had, is refused with 404, since the address names both. An unknown zone, or a time too far ahead, is refused with 400. (Pass 2, 2026-12-24.)
- A command whose shift id differs from the address's is refused with 400, as one that names another cab is. One test covers every endpoint that has a shift in its address. (Pass 2, 2026-12-24.)
- A newer position is recorded even when the zone is the same. Otherwise an older one that comes after it would be taken for a move. The start's own sent time counts as the first position. (Pass 2, 2026-12-24.)
- A position that comes before the cab has recorded its start is refused as an unknown shift, and its sender sends it again. Fleet does not pass it on to the cab, where it can get ahead of the start and be lost. (Pass 2, 2026-12-24.)
- The limit of 5 minutes ahead is in one place, `SentTime.cs`, for starts and positions. (Pass 2, 2026-12-24.)
- Enter a zone is box 2's second session, since sessions are counted by result. (Pass 2, 2026-12-24.)
- Pass 2 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as pass 1 did. (Pass 2, 2026-12-24.)

## The sixth slice, See the cabs on shift

Ruled on a card on 2026-12-24:

- The office's board uses the same words as the cab's terminal. It says Offer while an offer is open, Waiting after a driver's yes, and On the way once Dispatch has confirmed the ride. (Pass 4, 2026-12-24; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- The office reads its board with a get to `/cabs/on-shift`. The answer is the whole list, by zone and then by cab number. (Pass 4, 2026-12-24.)
- The board gives the ride id from the driver's yes on, and not during an offer. During an offer it gives the time the offer holds until. (Pass 4, 2026-12-24.)
- Fleet's clock says whether an offer is still open. At the second it holds until, it is over, and the cab is Free. (Pass 4, 2026-12-24.)
- The board is saved in the same transaction as the cab's events, so it is never behind the cab. (Pass 4, 2026-12-24.)
- A cab that is released after its shift stays off the board. The card's change came with four specs, and this is a fifth: "Leaves out a cab released after its shift". Chapter 1 has 58 specs with them. (Pass 4, 2026-12-24.)
- The board does not show which terminal a cab has. An office that wants to know whether an install was recorded sends it again. (Pass 4, 2026-12-24.)
- See the cabs on shift is box 2's fourth session, since sessions are counted by result. (Pass 4, 2026-12-24.)
- Pass 4 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 1 to 3 did. (Pass 4, 2026-12-24.)

## The seventh slice, End a shift

Proposed in the slice's handoff, and ruled by its freeze:

- An end is posted to `/cabs/{cabId}/shifts/{shiftId}/end`, by the driver or by the office. The endpoint checks the call and answers 202, with no body, once the message to the cab is saved. The cab then records the end or ignores it, as the specs say. (Pass 5, 2026-12-24.)
- An unknown cab, or a shift the cab never had, is refused with 404. A cab that has a ride is refused with 409. An end for a shift that is over is no refusal, even when the cab has a ride in its next shift. (Pass 5, 2026-12-24.)
- The cab keeps the id of its ride, from the driver's yes until the drop-off or a release. An open offer is not a ride. This slice reads those events, though no slice records them yet. (Pass 5, 2026-12-24.)
- An end that comes before the cab has recorded its start is refused as an unknown shift, and one that comes before it has recorded the drop-off is refused with "Cab 12 has a ride". The sender sends it again, as with a position after a start. (Pass 5, 2026-12-24.)
- End a shift has two specs more than it was modelled with, "Takes an end whose time is too far ahead" and "Ends the shift after the cab lost its ride". The first is ruled in `box-1.md`, under "Modelling chapter 1", and had no spec. Chapter 1 has 60 specs with them. (Pass 5, 2026-12-24.)
- End a shift is box 2's fifth session, since sessions are counted by result. (Pass 5, 2026-12-24.)
- Pass 5 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 1 to 4 did. (Pass 5, 2026-12-24.)

## One driver, one cab

Ruled on 2026-12-24:

- Everything still open from the review of the decisions of 2026-12-23 is to be addressed. Erik: "These are all bugs. They are issues. We need to address all of them." (Challenge our decisions so far, 2026-12-24, in the thread.)
- Correcting a cab's number, and a driver leaving the company, are parked on the cut list. V1 keeps that bug, written down and not fixed. (Challenge our decisions so far, 2026-12-24; the option Claude recommended.)

Proposed in the handoff that fixes a driver on shift in two cabs, and ruled by its freeze:

- No two cabs have one driver on shift, by a unique index on the cab's snapshot, as for the terminal. The endpoint's check stays as it is ruled in `box-1.md`. The index stops only the start that got past it. (Pass 7, 2026-12-24.)
- A cab that loses a driver to another cab this way ignores the start, after the call was answered 202, as it ignores a second start of its own. The Event Model gets a spec for it, "Ignores a driver who got past the check", and chapter 1 has 61 specs with it. (Pass 7, 2026-12-24.)
- A database in which a driver is already on shift in two cabs is not repaired by the code. Fleet stops at start, and someone ends one of the two shifts. No such database is known. (Pass 7, 2026-12-24.)
- The fix is box 2's sixth session, since sessions are counted by result. Pass 6 spends none, as ruled above, so one is left. (Pass 7, 2026-12-24.)
- Pass 7 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 1 to 5 did. (Pass 7, 2026-12-24.)

## Modelling the ride

Ruled on cards on 2026-12-24:

- The offer goes to the free cab that has waited longest in the ride's zone, or in any zone when that one has none. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch alone decides that a cab has the ride. A cab's yes is a claim until Dispatch confirms it. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch finds a free cab by asking Fleet each time, in one gRPC call. It keeps no copy of the cabs. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Everything that Dispatch and Fleet send each other goes by gRPC, and each has its own database. This settles the charter's line on PostgreSQL queues, which could be read two ways: the queues are inside each service. (Modelling the ride, 2026-12-24; the option Claude recommended.) Erik added that a queue stays open: "I am very open to using queues in the future if we need to change functionality behavior or find gRPC is not ideal for something." `docs/open-items.md` holds it.
- An end of a shift is refused while the cab has a ride, with "Cab 12 has a ride". The driver finishes the ride first, or the office cancels it or records its drop-off. The view of cabs on shift says which cabs are free. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- One cancel, with a reason, covers a customer who changes their mind, a no-show and a cab that can't come. The customer or the office sends it, until the pick-up. Handing a ride back and a driver's own no-show are on the cut list. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch looks for a cab every 30 seconds for up to 10 minutes. Then the ride ends with no cab found, and the customer is told. (Modelling the ride, 2026-12-24; the option Claude recommended.)

Ruled on a card on 2026-12-24, after an expert's review of the model in a thread that had no part in making it. Erik took all three changes (Modelling the ride, 2026-12-24; the option Claude recommended):

- A cab that loses a ride keeps its place in the zone: after a cancel, a no-show, a yes that came too late, or an offer taken back.
- Dispatch waits 6 seconds longer for an answer than the driver was given: 36 seconds, and the driver has 30.
- Only a driver's own no rules a cab out for a ride. When no other cab is free, one that let the offer lapse, or that Fleet refused, may be asked again. So each offer has an id, and its messages carry it.

Proposed in the model's pull request, and ruled by its merge:

- Chapter 2, a ride, has 18 slices, nine in Dispatch and nine in Fleet, with 134 specs. It has a board file for each service, since the import takes one service at a time. (Modelling the ride, 2026-12-24.)
- Chapter 1 gets eight more specs, four in See the cabs on shift and four in End a shift, and has 53. Its view of cabs on shift gains a status and a ride id. (Modelling the ride, 2026-12-24.)
- The ride is a saga kept as an event stream, one for each ride. (Modelling the ride, 2026-12-24.)
- Whoever asks for a ride makes its id, so that a request sent twice is one ride. (Modelling the ride, 2026-12-24.)
- An offer holds for 30 seconds, and a cab gets no second offer while one is open. (Modelling the ride, 2026-12-24.)
- Dispatch asks a cab that was not asked yet first, in any zone, and one that was asked already only when there is no other. (Modelling the ride, 2026-12-24.)
- After 10 minutes Dispatch looks no more, even if a cab is free. Otherwise a cab that never answers would be asked for ever. (Modelling the ride, 2026-12-24.)
- A cab whose ride was cancelled with the reason Cab can't come goes to the back of its zone. The review suggested this exception, and it was not on the card. So the release carries the cancel's own reason. (Modelling the ride, 2026-12-24.)
- Dispatch's own clock decides when an offer lapses and when a ride is given up. Fleet's clock decides whether a yes is in time and how long a cab has waited. No sent time decides any of these. (Modelling the ride, 2026-12-24.)
- A cab's wait starts again when it drops a customer off, enters another zone, or its driver says no to an offer or doesn't answer it. The same zone reported again changes nothing. (Modelling the ride, 2026-12-24. Box 3 replaced a part of it: a ride in another zone, `docs/rulings/box-3.md`.)
- The offer shows the driver the zone. The address comes with the confirmation. (Modelling the ride, 2026-12-24.)
- When Fleet refuses an offer, Dispatch takes it as a no and looks for another cab at once. (Modelling the ride, 2026-12-24.)
- A pick-up beats a cancel that crosses it: the customer is on board, so the ride goes on. A drop-off may reach Dispatch before its pick-up, and completes the ride. (Modelling the ride, 2026-12-24.)
- The reasons for a cancel are Customer cancelled, No-show and Cab can't come. The terminal shows the driver why a ride is gone. (Modelling the ride, 2026-12-24.)
- The office can record a drop-off for a cab whose terminal is dead, with the ride id from the view of cabs on shift. (Modelling the ride, 2026-12-24.)
- V1 has no destination, no customer's name and no step for arriving at the door. (Modelling the ride, 2026-12-24.)
- Both ends of a crossing are built in one session. That makes 8 sessions for the ride at best, and 10 to 12 likely, and not 18. It is an estimate, and box 2's close looks at it again. (Modelling the ride, 2026-12-24.)
- The path from the request to the drop-off is built first, and then the no, the lapse and the cancel. If the cap comes early, what is cut is then not v1's exit. (Modelling the ride, 2026-12-24.)
- The model and its declaration in code are together box 2's third session. (Modelling the ride, 2026-12-24.)

## The expert review

- An expert reviews each chapter's model before it merges, and each box when it closes. The rule is in `AGENTS.md`. (Challenge the ride's model, 2026-12-24; the option Claude recommended.)
- The wording in `AGENTS.md` works for now. Later it becomes a skill, which is on the pinned list. (Challenge the ride's model, 2026-12-24, in the thread.)

## The expert review as a skill

- Its EC, 8 hard and 5 soft, and its 4 cases are as pass 6's handoff gives them. Erik found them acceptable. They may change, on his ruling, once the first scores are in. (2026-12-24, in the project's chat.)

Proposed in the handoff that builds the skill, and ruled by its freeze:

- The expert review becomes one skill, not one for each subject. Spikes, event modeling, event sourcing with data modeling, and messaging are question lists inside it. A list becomes a skill of its own when it is needed by itself. (Pass 6, 2026-12-24.)
- It grades a finding as "Settle first" or "Can wait", and the work as Sound, Change first or Off the rails. It gives no score. (Pass 6, 2026-12-24.)
- `claude plugin eval` runs the EC on Erik's PC, so no harness is written. (Pass 6, 2026-12-24.)
- `AGENTS.md` keeps its four lines until Erik has read the scores. After that they shrink to when the review happens, and a pointer to the skill. (Pass 6, 2026-12-24.)
- The pass spends none of box 2's seven sessions, as `handoff-lint`'s pass spent none of box 1's. (Pass 6, 2026-12-24.)

Ruled on three cards on 2026-12-24, after the look-over of the skill's pull request:

- The skill's two misses are mended first, and then it merges. It met 11 of its 13 criteria. (Review of pull request 49, 2026-12-24. Claude had recommended to merge it as it was.)
- A spec that wrong code also passes may stand under Settle first or under Can wait. S3 of the EC gains: "The one in the specs may stand under Can wait instead, with its trigger." S2 gains: "A new gap in a mended rule, in a case that its spec does not cover, is no fail either." (Review of pull request 49, 2026-12-24; the option Claude recommended.)
- The eval runs of passes 6 and 8, with the agent that plants the new faults, may cost 110 dollars at list price in all, and not 100. The two new lists make a run longer, and a stop would come after most of the money is spent. (Pass 8's handoff, 2026-12-24; the option Claude recommended.)

Proposed in the handoff that mends the skill, and ruled by its freeze:

- The mending goes on in pull request 49, on its own branch, so that the first version on `main` is the mended one. Its handoff merges by itself before that, since a handoff is frozen by a merge to `main`. (Pass 8, 2026-12-24.)
- The two weak questions become two lists that a review writes out before its report: every command sent twice, and the simplest wrong code for every rule about who comes first. The report gives one line to each. (Pass 8, 2026-12-24.)
- The first three planted faults serve once more, for the trial. After the skill's words are frozen, a new agent plants three others for the last test. (Pass 8, 2026-12-24.)
- The rule's three runs stand and are not repeated, since the rule does not use the skill. (Pass 8, 2026-12-24.)
- Pass 8 spends none of box 2's sessions, as pass 6 spent none. (Pass 8, 2026-12-24.)

Ruled on a card on 2026-12-24, after the second look-over:

- The skill merges with 12 of its 13 criteria met. Its two known misses are asked by hand until a later fix, which needs Erik's yes to pass the 110 dollars. (Review of pull request 49, 2026-12-24; the option Claude recommended.)

## Declaring the ride

Ruled on a card on 2026-12-24:

- The 12 specs of chapter 2 that refuse an unknown cab or ride all stay, one for each slice, as in chapter 1. One test for each service does not replace them. (Pass 3, 2026-12-24; the option Claude recommended.)

Proposed in the handoff that declares the ride, and ruled by its freeze:

- Dispatch starts as a library that references Marten, with a specs project of its own, as Fleet did. It gets its host and its database with its first slice. (Pass 3, 2026-12-24.)
- Chapter 2's C# comes from the import, once for each service, and is edited by hand from then on. Chapter 1's C# is edited by hand and not imported again. (Pass 3, 2026-12-24.)
- The 18 files of pending specs are written from the board files by a script that the handoff holds. The pass runs it outside the repo, and the repo does not keep it. Their hashes are in the handoff. (Pass 3, 2026-12-24.)
- Five specs in which a message got past the endpoint's check say so in the board files: four in chapter 2, and one in End a shift. Their act in the C# is then a message to the cab, as in chapter 1's older ones. (Pass 3, 2026-12-24.)
- Each service's specs have an audit of their own. Fleet's compares both chapters. (Pass 3, 2026-12-24.)
- Pass 3 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as passes 1 and 2 did. (Pass 3, 2026-12-24.)

## Box 2's close

Ruled on cards on 2026-12-24:

- V1 keeps all 18 of the ride's slices. The two ends of a crossing are built in one session, which plans the ride at 10 sessions, or 12 if the biggest are split, against 14 in boxes 3 and 4 if each has seven. Box 3's close checks it. If no ride has reached its drop-off by then, Cancel a ride is cut first. (Box 2's close, 2026-12-24; the option Claude recommended.)
- Box 2 closes with six of its seven sessions spent. The seventh is not carried over. (Box 2's close, 2026-12-24; the option Claude recommended.)
- Box 3 is seven sessions with one goal: a customer asks for a ride, a cab takes it, and it ends with the drop-off, across both services. Its order is in `docs/state.md`. If the box runs short, it is cut from the bottom and the box isn't extended. The no, the lapse and the cancel are left for box 4. (Box 2's close, 2026-12-24; it stood in both options.)
- The expert review's rule in `AGENTS.md` keeps one line more: until the skill is mended, its reviewer also gets the points on it in `docs/open-items.md`. (Review of pull request 53, 2026-12-24; the option Claude recommended.)

Proposed in the close's pull request, and ruled by its merge:

- The open items move out of `docs/state.md` into `docs/open-items.md`, grouped by the moment they come due, and the state page is one page again. (Box 2's close, 2026-12-24.)
- The expert review's lines in `AGENTS.md` shrink to when it happens, who does it and where the skill is, as ruled above. The rule itself is the message by which the skill may be run. (Box 2's close, 2026-12-24.)
