# Rulings of box 6

One entry per ruling, as in `pre-footing.md`.

## The box, and the simulator

Ruled on two cards on 2026-12-27:

- The simulator is planned now, beside the posts, and is off the pinned list. That was no yes to build it. (2026-12-27.)
- It is box 6, with three sessions at most. Its goal: 20 cabs and their customers run by themselves, started by one button on Aspire's dashboard. Its exit: in a run of 10 minutes, with a copy of Fleet killed on the way, every ride ends, with a drop-off, a cancel or no cab found, and a short version of that is a test. The charter's scope gains one line for it. The drivers come to use gRPC for everything, in the second session: their seven calls get a second way in, and HTTP stays. The customers stay on HTTP. The third session is spare. The other choices were HTTP as it is, in two sessions, and gRPC for the customers too, in four. (2026-12-27; the option Claude recommended.)

Proposed in the handoff, and ruled by its freeze:

- The simulator is a program from outside. It references `CritterCabs.Contracts` and neither service, and knows of the company what a terminal and a customer's phone would. So it has no slice in the Event Model, and the model doesn't change. (Pass 1, 2026-12-27.)
- A driver goes by the cab's screen alone, and sends again what doesn't show there within 2 seconds. (Pass 1, 2026-12-27.)
- The AppHost knows the simulator and doesn't start it. Someone presses Start on the dashboard. (Pass 1, 2026-12-27.)
- Without a time it runs until it is stopped. With `Simulator:Seconds` it sees every ride to its end, sends the drivers home, compares what Dispatch says of each ride with what its driver did, and ends with exit code 0 only if all was well. (Pass 1, 2026-12-27.)
- It plays 20 drivers and 25 customers unless told otherwise. Of 100 offers, 80 get a yes, 15 a no and 5 no answer. Of 100 rides, 4 are cancelled while a cab is looked for and 6 while it is on its way, 4 customers of 100 don't show up, and 3 cabs of 100 can't come. (Pass 1, 2026-12-27.)
- A request that only reads starts no trace, or the customers' phones would soon fill the dashboard. (Pass 1, 2026-12-27.)
- Its test starts a company of its own, since it kills a copy of Fleet. (Pass 1, 2026-12-27.)
- No pin moves, and none comes in. (Pass 1, 2026-12-27.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-27.)

## The drivers over gRPC

Proposed in the handoff, and ruled by its freeze:

- A driver's seven commands get a call each in `terminal.proto`, beside `WatchScreen`: start and end a shift, a position, a yes, a no, a pick-up and a drop-off. HTTP stays as it is. (Pass 2, 2026-12-28.)
- The charter's line on a terminal's stream says so too: what its driver does can come in over gRPC, beside HTTP. (Pass 2, 2026-12-28.)
- Each call has a handler beside its endpoint, and runs that endpoint's own check. So no rule is written twice, and the two ways in can't come to refuse different things. (Pass 2, 2026-12-28.)
- A refusal comes in the answer, in the words that HTTP gives, as it does when Dispatch offers a ride. An answer without one says that the command is saved, as a 202 does. Only a call that can't be read, or that fails, ends with a gRPC error. So a terminal doesn't see whether HTTP would have said 400, 404 or 409. (Pass 2, 2026-12-28.)
- The Event Model doesn't change. The commands, the events and the specs are the same, and the specs go on sending over HTTP. Plain tests hold the second way in. (Pass 2, 2026-12-28.)
- A terminal sends its commands over the connection that its stream has. (Pass 2, 2026-12-28.)
- The simulator's drivers send everything over gRPC from now on, with no setting to go back. The office's part and the customers stay on HTTP. The tests of a whole shift and of twelve cabs whose copy of Fleet dies stay on HTTP too, so both ways in are run from end to end. (Pass 2, 2026-12-28.)
- No pin moves, and none comes in. (Pass 2, 2026-12-28.)
- Pass 2 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 2, 2026-12-28.)

## Box 6's close

Ruled on a card on 2026-12-28:

- Beside the posts, what is planned next is a spike: how Dispatch's gRPC calls can leave a copy of Fleet that hangs, and go to the other one. Erik reads its handoff first. This was no yes to run it, or to merge anything. (Box 6's close, 2026-12-28; the option Claude recommended.)

## Spike 8, leaving a copy of Fleet that hangs

After box 6, with no box open. Proposed in the spike's handoff, and ruled by its freeze:

- The spike belongs to no box, so its handoff and its report are `docs/handoffs/spike-8.md` and `docs/handoffs/spike-8-report.md`. It spends no session of a box, and gets no row in the ledger. (Spike 8, 2026-12-28.)
- It gives findings only. Nothing under `src/` changes for it, and whether Dispatch's calls ever change is a later ruling. For one measure it changes a throwaway copy of `src/` outside the repo. (Spike 8, 2026-12-28.)
- It leaves the leader's lock alone. That gap is Wolverine's, and the draft of its issue waits for Erik. (Spike 8, 2026-12-28.)
- It adds no pin and moves none. It runs on WolverineFx 7.4.3, and looks at Wolverine's `main` before it calls anything a bug. (Spike 8, 2026-12-28.)
- Its pass updates two records itself, `README.md` and one open item on a copy that hangs, so that neither goes stale. (Spike 8, 2026-12-28.)
- Its pass picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Spike 8, 2026-12-28.)

## Spike 9, the process by its own record

After box 6, with no box open. The first two are Erik's rulings, in the thread where the handoff was drafted, and the next two were ruled on cards. The others are proposed in the spike's handoff, and ruled by its freeze:

- The assessment of our process runs as a spike, the ninth, though it measures the process and no JasperFx product. Spikes are about CritterCabs in general, and none has to be about Wolverine. The other choices were a kind of its own, with a new folder and a row in `AGENTS.md`, and a retrospective. (2026-12-28.)
- It is an assessment only. (2026-12-28; Erik's words: "100% agree on the scope being an assessment only.")
- Three of its measures are mended after a trial of the draft: the clock and the checks also read the pull requests' commits, and a ruling can also have been made by the merge of a pull request that held no handoff. (2026-12-28; the option Claude recommended.)
- `spikes/README.md` says at its start that no spike has to be about Wolverine or another JasperFx product. (2026-12-28; the option Claude recommended.)
- It proposes no skill, no script and no rule. What is built from it is ruled later, on cards. (Spike 9, 2026-12-28.)
- The spike belongs to no box, so its handoff and its report are `docs/handoffs/spike-9.md` and `docs/handoffs/spike-9-report.md`. It spends no session of a box, and gets no row in the ledger. (Spike 9, 2026-12-28.)
- Its record is this repo and its merged pull requests. The project's threads stay out of it, so how long a card waited for its answer is not measured. (Spike 9, 2026-12-28.)
- It makes and commits its own counts before it opens the retrospectives, and then names every difference. (Spike 9, 2026-12-28.)
- It runs no eval and no JasperFx AI skill, and brings no other record up to date. (Spike 9, 2026-12-28.)

## Who says yes, after spike 9

Erik's own words on 2026-12-28, after reading spike 9's findings: "I want to be in the loop for larger decisions, and before next phases (boxes?) start. I want to be in the loop anytime a gap or bug or question is surfaced regarding JasperFX products like Wolverine, Marten, AI Skills, etc." And: "many pull requests don't honestly need my review or my yes. That is an absolute hold up I want to get past."

Ruled by Erik on 2026-12-28, on three questions put to him in a thread:

- The merge of a chapter's model waits for him. (2026-12-28; the option Claude recommended.)
- A handoff's freeze waits for him as before, until the look-over has a skill, a verdict that is kept and an EC. (2026-12-28; the option Claude recommended.)
- The new rule is a trial for one box, judged at that box's close. (2026-12-28; the option Claude recommended.)

Ruled on a card on 2026-12-28:

- A look-over's mend to texts doesn't send a pass's pull request back to Erik. A mend to code, a spec or a contract does. The other choices were any mend, and none. (2026-12-28; the option Claude recommended.)
- The pull request that changes the rules merges with its look-over's mends. A build that wrote a skill in its own words met all five conditions, though the first list says that it waits. The other choices were to merge it as first written, to see every change to a rule, a skill or a pin a second time, and to start the trial only when the box opens. (2026-12-28; the option Claude recommended.)

Proposed in the pull request that changes the rules, and ruled by its merge:

- What waits for Erik, what he is told at once and what goes on without him are three lists in `AGENTS.md`, under "Who says yes". (2026-12-28.)
- A pass's pull request merges on the look-over's verdict alone when the five conditions there hold. They cover a spike's pass too. For the trial, this replaces the part of `pre-footing.md` that says every merge needs a yes that names the pull request. (2026-12-28.)
- A change to a file that waits for Erik, such as this repo's rules, a skill or a pin, has his yes with the freeze when the handoff gives it word for word and the card for that freeze names it. Any other one waits for him, also when the five conditions hold. (2026-12-28.)
- The squash commit of such a merge says that it merged on the look-over's verdict, and what was mended, so that the box's close can list it. (2026-12-28.)
- A decision that is cheap to undo is taken on the recommendation and written down here. It counts as a ruling until Erik overturns it. (2026-12-28.)
- The trial's box is the next one that opens. The rule holds from this merge on, so a spike's pass before that box is part of the trial, and it ends at that box's close unless Erik keeps it. (2026-12-28.)
- The handoff template doesn't change, since its line on Erik's yes is about the freeze. (2026-12-28.)

## The look-over as a skill

After box 6, with no box open. Ruled by Erik on 2026-12-28, before the handoff was drafted: the look-over's skill, a verdict that is kept and an EC are the next work, since letting a handoff's freeze merge without his yes waits on them.

Ruled on a card on 2026-12-28:

- It is drafted by itself, and belongs to no box. So the trial of the rules on who says yes stays for the next box that builds. The other choices were a box of its own, and a part of the next box. This was no yes to run it, or to its cost. (2026-12-28; the option Claude recommended.)
- The handoff's look-over mends three things before its merge: a line of the verdict's form, so that a handoff's one condition can only be answered with No, how the running cases start the skill, and the five conditions in every prompt that starts it. The other choice was to merge it as first written. (2026-12-28; the option Claude recommended.)

Proposed in the handoff, and ruled by its freeze:

- The skill `look-over` is built, for a handoff and for a pass, a spike's too. The close of a box, a chapter's model and any other pull request are looked over as before. (The look-over's skill, 2026-12-28.)
- Its EC and the form of its verdict are those in the handoff. (The look-over's skill, 2026-12-28.)
- A verdict is kept as `docs/look-overs/<pull request>.md`, on the pull request's own branch, also when nothing was found. The other choice was a comment on GitHub, which isn't in the repo. (The look-over's skill, 2026-12-28.)
- The verdict is Hold when something is left under Fix first, and Merge otherwise. Whether Erik is asked is a line of its own, since sound work can still wait for him. (The look-over's skill, 2026-12-28.)
- The skill mends texts and names each mend. It never mends code, a spec, a contract or anything that waits for Erik under "Who says yes" by itself: that goes to him on a card, and a second look-over reads the mend. (The look-over's skill, 2026-12-28.)
- A script, `may-merge.cs`, checks what a program can see before a merge without Erik's yes. Its 0 is not enough by itself. (The look-over's skill, 2026-12-28.)
- Two of its cases build and run the company, outside any sandbox, in a throwaway folder on Erik's PC. (The look-over's skill, 2026-12-28.)
- The pass and a second one, if the scores call for it, may spend 130 dollars at list price together. (The look-over's skill, 2026-12-28.)
- The pass's own pull request waits for Erik, who reads the scores first. The new lines in `AGENTS.md` hold from its merge on. (The look-over's skill, 2026-12-28.)
- That a handoff's freeze may merge on a look-over's verdict stays a ruling of its own, after the scores. (The look-over's skill, 2026-12-28.)

## What the trial is judged by

After box 6, a moment before box 7 opened. Another agent of Erik's, which observes the process, had made five proposals, and he ruled on them on one card on 2026-12-29. The other choices were all but the tests, and only the state page:

- Each card has it noted when it was put and when it was answered, so that the trial's retrospective can tell a wait from a pause. (2026-12-29; the option Claude recommended.)
- Before stage 2 is put to him, the reading cases of the skill `look-over` are run again on its words as merged. The case `clean` becomes one with a known fault, the one in `terminal.proto`, and a case that is truly clean comes in. (2026-12-29; the option Claude recommended.)
- In the trial's box it is noted at each freeze whether Erik's own read found something that the kept verdict had not. The close counts them. (2026-12-29; the option Claude recommended.)
- Stage 2, a handoff's freeze without Erik's yes, comes to him as a card at that close, with those counts, and not before. (2026-12-29; the option Claude recommended.)
- `docs/state.md` says that the look-over is a skill, and no longer that it becomes one. (2026-12-29; the option Claude recommended.)

Proposed in the pull request that puts them in place, and ruled by its merge:

- The notes are kept in one file, `docs/who-says-yes-trial.md`, with a row for each card and one for each freeze. The next pull request that is not a pass's adds the rows, from the threads' own record. (2026-12-29.)
- The card for a freeze has two ways to say yes: Erik read the handoff himself, or he goes by the verdict. Otherwise a freeze that he didn't read would count as one in which the verdict missed nothing. (2026-12-29.)

The rerun of the reading cases showed that the skill as merged lets the fault in `terminal.proto` go. Erik ruled on it on 2026-12-29, and the other choice was to leave the skill as it was:

- The skill gets a check for such a fault, and its reading cases are run once more with it. (2026-12-29; the option Claude recommended.)

Proposed in the pull request that brings it in, and ruled by its merge:

- The words of that check, two sentences on a message that comes twice, in step 3 of the skill. (2026-12-29.)
- The skill's EC gets the known fault K3 with its bar, the case `known-contract`, which is the old `clean`, and a new `clean`. (2026-12-29.)
- The EC also says that `known-contract` is no fair test any more, since those two sentences were written for its fault. Its look-over proposed that. The other choices were to merge without it, and to run the running cases first. (2026-12-29; the option Claude recommended.)
