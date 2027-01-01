# Rulings of box 7

One entry per ruling, as in `pre-footing.md`.

## The box, and the calls

Ruled on two cards on 2026-12-29:

- A mend for a copy of Fleet that hangs is planned next, beside the posts. That was no yes to build it. (2026-12-29.)
- It is box 7, with two sessions at most and none spare. Its goal: the company goes on when a copy of Fleet hangs. Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The first session is Dispatch's calls, and the second is the leader's lock. The work can stop after the first. The other choices were the calls alone, in one session, and not now. (2026-12-29; the option Claude recommended.)
- How the leader loses its lock is ruled when the second session starts. The draft of the issue on it stays where it is until Erik says otherwise. (2026-12-29.)

Proposed in the handoff, and ruled by its freeze:

- A call from Dispatch to Fleet that has no answer after a second goes out again over a new connection, while the tries before it go on. The first answer counts, and later calls take its connection. It is the way called Beside in spike 8. (Pass 1, 2026-12-29.)
- What goes out again has a limit: 20 tries at once, and then 2 a second. Spike 8 did not have it. (Pass 1, 2026-12-29.)
- A call that fails is not sent again here. Dispatch's own rules for a failed call stay as they are. (Pass 1, 2026-12-29.)
- It is a handler of our own, and not gRPC's hedging. (Pass 1, 2026-12-29.)
- Only Dispatch's calls to Fleet use it, since Dispatch runs in one copy. Whoever calls `AddCallsTo` says whether the other service runs in several. (Pass 1, 2026-12-29.)
- The Event Model doesn't change. Plain tests hold the rules. (Pass 1, 2026-12-29.)
- The box's own test, a whole company whose leader stands still, comes with the second session. (Pass 1, 2026-12-29.)
- No pin moves, and none comes in. (Pass 1, 2026-12-29.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-29.)

Proposed in the revised handoff of the first session, and ruled by its freeze:

- The first run stopped on Windows, where a refused connection takes 2 seconds to come back, and one test took for granted that it comes at once. Only the tests change, and the handler stays as it was frozen. (Pass 1, revised, 2026-12-29.)
- A try that fails doesn't end a call while another try is open, also when nobody listens. In the company as the AppHost starts it, a call with no copy of Fleet running fails after 5 seconds, as before. Only on Windows and without Aspire's proxy does it take longer than it did. The other choice was that a refusal ends the call. That fails calls which another try would have had answered. (Pass 1, revised, 2026-12-29.)
- The run that stopped and the revised one are one session of the two. (Pass 1, revised, 2026-12-29.)
- The report of the run that stopped is kept in the repo as it was written, and its pull request, 101, is closed without a merge. (Pass 1, revised, 2026-12-29.)

## The leader's lock

Ruled on a card on 2026-12-29:

- A small service in Fleet ends the lock of a leader that hangs. It works around a gap in Wolverine, and goes once Wolverine does that by itself. The other choices were to mend it in Wolverine first, with the box waiting for a release, and to stop after the first session. The draft of the issue stays on hold. (2026-12-29; the option Claude recommended.)

Proposed in the handoff of the second session, and ruled by its freeze:

- Each copy of Fleet looks every second. When the connection that holds the leader's lock has said nothing for as long as makes a copy count as dead, which is 5 seconds, it is ended. (Pass 2, 2026-12-29.)
- The service knows that connection by the name that Wolverine gives it, and the box's test fails when the name changes. (Pass 2, 2026-12-29.)
- A leader that is silent for that long after an outage of PostgreSQL is replaced too. No rule spares it. (Pass 2, 2026-12-29.)
- The box's test lets the leader of the whole company stand still while twelve cabs have a ride. It doesn't use the simulator, and sends what a driver does straight to the other copy. The simulator's run of 10 minutes comes at the box's close. (Pass 2, 2026-12-29.)
- The end-to-end tests start their AppHosts one after the other, so two builds can't clash. (Pass 2, 2026-12-29.)
- The Event Model doesn't change, no pin moves, and none comes in. (Pass 2, 2026-12-29.)
- Pass 2 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 2, 2026-12-29.)

## Box 7's close

Ruled on cards on 2026-12-29:

- The rule "Who says yes" stays, and is no longer on trial: a pass's pull request that meets its conditions merges on the look-over's verdict alone. When each card was put and answered is no longer noted. The other choices were one more box on trial, only for tests and docs, and to drop it. (Box 7's close, 2026-12-29; the option Claude recommended.)
- A handoff's freeze may merge on the look-over's verdict alone, on trial for one box. It has to meet four conditions. It belongs to an open box, or to a spike that Erik said yes to. It ran once on Erik's PC as written. It decides nothing that waits for him: scope, a rule, a skill, a pin or a workaround for a JasperFx product. And its look-over changed only wording. He is told in the thread when one freezes. The trial starts once he has approved the matching change to `AGENTS.md` and the skill `look-over`, in a pull request of its own, and until then every freeze waits for him. The other choices were to repeat the skill's running cases first, and to keep his yes. (Box 7's close, 2026-12-29; the option Claude recommended.)
- Beside the posts, what is planned next is a spike: what happens when one cab's code never returns, to the other cabs and to who notices. Erik reads its plan first. This was no yes to run it, or to merge anything. The other choices were a box that brings a driver's screen back faster when a copy of Fleet freezes, and only the posts. (Box 7's close, 2026-12-29; the option Claude recommended.)

## A freeze without Erik's yes, on trial

After box 7, with no box open. Proposed in the pull request that puts the ruling above in place, and ruled by its merge. The ruling itself doesn't say these things:

- The trial's box is the next one that opens. The trial runs from this merge to that box's close, so a spike's handoff before it is in it too. After the close every freeze waits for Erik again, unless he keeps the rule. (2026-12-29.)
- "As written" means that nothing in the handoff has changed since the run but sentences under its Context. So its code, its commands, its checks and a spike's measures are those that ran. The handoff names the commit that ran. By this, pull requests 102 and 104 would have waited, since each changed lines for a page of docs after its run. (2026-12-29.)
- A spike's handoff needs such a run too. It gives no code, so that means its measures were made there once, and most such handoffs will wait for Erik. (2026-12-29.)
- "Only wording" means that the pass does, checks and decides the same as before. So a look-over may put a wrong sentence right, and the freeze still goes on. By the narrowest reading, with no fact corrected, all three handoffs of box 7 would have waited. (2026-12-29.)
- What such a handoff decides is taken on the recommendation, and written down as that and not as Erik's ruling. So it decides nothing that isn't cheap to undo. He sees it when the handoff freezes, and again at the box's close. (2026-12-29.)
- The trial is judged by what a frozen handoff did afterwards and by which of its decisions Erik takes back, and not by what he finds in reading it. `docs/freeze-trial.md` says what is counted, and what the close's card recommends for each result. (2026-12-29.)
- `may-merge.cs` sends a handoff to Erik when it, or its pull request, changes a file on his list, when the pull request changes a file that is no text, or when what ran on his PC isn't what freezes. It can't see what a handoff decides beyond that. (2026-12-29.)
- The handoff template says that a freeze follows "Who says yes", and asks for the run on Erik's PC. (2026-12-29.)
- The skill `look-over` says four things more, which its first use on a handoff had shown to be missing. A mend names who the fault would have hurt. The list of claims is for the look-over's own check. After a mend to a handoff, `handoff-lint` and the checks that it touches run again. And when a card for the freeze is already open, Erik is told there what was mended. (2026-12-29.)

Ruled on a card on 2026-12-30:

- The pull request that puts this trial in place merges with three mends of its look-over, once a new look-over finds nothing in them. "As written" had looked only between the handoff's fences, and most checks and all of a spike's measures stand outside them. A decision that isn't cheap to undo could have gone on without him. And a fault that would have been Fix first could still have ended in "It stays". (2026-12-30; the option Claude recommended.)

## Spike 10, a cab whose code never returns

After box 7, with no box open. Proposed in the spike's handoff, and ruled by its freeze:

- The spike belongs to no box, so its handoff and its report are `docs/handoffs/spike-10.md` and `docs/handoffs/spike-10-report.md`. It spends no session of a box, and gets no row in the ledger. (Spike 10, 2026-12-30.)
- It gives findings only. Nothing under `src/` changes for it, and whether anything ever watches for a stuck cab is a later ruling. For one measure it changes a throwaway copy of `src/` outside the repo. (Spike 10, 2026-12-30.)
- It asks a third thing beside the two on the card, how many hold up the rest and who notices: what gets a stuck cab going again. The trial showed that the obvious ways differ by a minute. (Spike 10, 2026-12-30.)
- It adds no pin and moves none. It runs on WolverineFx 7.4.3, and runs its main case on Wolverine's `main` too, before it calls anything a bug. (Spike 10, 2026-12-30.)
- Its pass updates two records itself, `README.md` and the open item on stuck cabs, so that neither goes stale. (Spike 10, 2026-12-30.)
- Its pass picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Spike 10, 2026-12-30.)

## WolverineFx 7.4.4, Bobcat 1.7.0 and TUnit 1.96.0

After spike 10, with no box open. The first is Erik's ruling. The other was proposed in the pull request that made the move, and is ruled by its merge:

- The eleven WolverineFx packages move from 7.4.3 to 7.4.4, the three Bobcat packages from 1.5.2 to 1.7.0, and TUnit from 1.95.10 to 1.96.0, in one pull request. Bobcat 1.7.0 fails a test whose steps found a wrong, so the hook that did it in the specs of Fleet and Dispatch comes out, and so does its open item. All other pins were the newest on NuGet already. (2026-12-30; the option Claude recommended.)
- What the code and the docs say of 7.4.2 and 7.4.3 holds for 7.4.4 too, so those lines stay as they are. Between 7.4.3 and 7.4.4 Wolverine's source changes in one place: with eager idempotency on Marten, a failed concurrency check no longer goes unseen, and no service here turns that on. The mend of JasperFx/wolverine#7016 is not in 7.4.4, so the interceptor in `Calls.cs` stays. The spikes keep their own hooks, as records, and were built on the new versions and not run again. (2026-12-30.)

## Releases

After the move to WolverineFx 7.4.4, with no box open. Erik asked for a release v1.0.0, and for patch and minor releases from there. Ruled on a card:

- `AGENTS.md` says what a release is and which number goes up. The last one is for a fix, a moved pin or a change to the docs, the middle one for something new that the company can do, and the first for a new scope. Erik says yes to each release and its notes, and not only to those with something new. (2027-01-01; the option Claude recommended.)

## The fixes for v1.0.1

After v1.0.0, with no box open. The first is Erik's ruling on a card, and the second his words in the thread. The others are taken on the recommendation:

- Three known faults are fixed now, for a v1.0.1 of their own, and don't wait for Wolverine 7.5: the simulator's "All is well" when no customer was driven, the README's line on a Bobcat bug that is fixed, and the state page's line on spike 10. This was no yes to publish v1.0.1. (2027-01-01; the option Claude recommended.)
- The other two faults of the simulator's verdict go into v1.0.1 too: without a time it never said that something was wrong, and with very few cabs it could call a good day bad. Erik's words: "Add them to v1.0.1, yes." (2027-01-01.)
- A day on which no customer was dropped off is not well, and the simulator ends with exit code 1. That holds for a day so short that nobody asked for a ride too. To undo it, take the line out of `Tally.Verdict`, and the cases that hold it out of `SimulatorVerdict.cs`. (2027-01-01; taken on the recommendation.)
- What goes wrong is said at once, and no longer listed at the end, where a count says how many such lines there are. A run that is stopped ends with exit code 1 if it has seen something wrong, and with 0 otherwise. Rides that are still open then, or a stop before the first drop-off, are nothing wrong. To undo it, let `Program.cs` return 0 after a stop. (2027-01-01; taken on the recommendation.)
- At the end of a day the open rides have 13 minutes, and then the drivers 5. Both had 5. Dispatch can start its last offer just before its 10 minutes are over, and the offer, the drive and a dead copy of Fleet come on top. To undo it, change `ForTheRides` in `Day.cs`, and the limit of `SimulatedDay` with it. (2027-01-01; taken on the recommendation.)
