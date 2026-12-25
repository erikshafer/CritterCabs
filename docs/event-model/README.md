# The Event Model

The model is drawn on a canvas outside the repo, the Claude whiteboard [CritterCabs event model](https://claude.ai/artifact/M5jFknoCoTkZE9gdpsUcgj). The canvas is the source. This folder holds the board file written from it, one for each chapter.

| Chapter | Board file | Slices | Specs |
|---|---|---|---|
| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 61 |
| 2, a ride: Dispatch | [`chapter-2-dispatch.json`](chapter-2-dispatch.json) | Request a ride, Offer the ride to a cab, Assign the ride, Take a cab's no, Let an offer lapse, Record the pick-up, Record the drop-off, Cancel a ride, See a ride | 60 |
| 2, a ride: Fleet | [`chapter-2-fleet.json`](chapter-2-fleet.json) | Find a free cab, Put the offer to the cab, See the terminal, Accept an offer, Confirm the ride to the cab, Decline an offer, Pick the customer up, Drop the customer off, Release a cab | 74 |

Chapter 2 has a file for each service, since the import's `--model` is one service's name. Its slices run in one timeline on the canvas. Eight specs of chapter 1 came with chapter 2 on 2026-12-24: four in See the cabs on shift and four in End a shift. Five more came the same day with the handoff of See the cabs on shift, box 2's pass 4, two with the handoff of End a shift, its pass 5, and one in Start a shift with the handoff of its pass 7.

## The import

The board file is in the EM Spec JSON format, which carries the type of each field. This turns it into C#, in a folder `Features/CabShift` under `<folder>`:

```sh
critterstack import-event-model docs/event-model/chapter-1.json --model Fleet --namespace CritterCabs.Fleet --aggregate StartShift=Cab InstallTerminal=Cab --starts-stream CommissionCab=Cab OnboardDriver=Driver --out <folder>
```

It was tried on 2026-12-23 with critterstack 1.0.0. It gave seven slices and 42 specs, and the C# compiled against Marten 10.6.0. It printed one line to check, `inferred: TerminalInstalled is on the same stream as CabCommissioned`, and that guess is right. The C# is in `src/CritterCabs.Fleet/Features/CabShift/` since box 1's pass 10, and is edited by hand from then on.

- `--model` has to be the service's name, so that the model joins what Wolverine works out from the code.
- Each command, event and view has an `id`, and each line of a spec names it as `linkedId`. Without them the import drops a command's route. A spec whose message got past the endpoint's check leaves it out on its command on purpose, so that the C# has a message to the cab there and not an HTTP request.
- A field of a view that can be empty has `"optional": true`. The import then writes its type as one that can be empty, such as `Guid?`, and marks the field `.Optional()` in the model.
- The events a view reads are listed in the view's own slice. Without them the import says that the view reads none.
- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs in chapter 1's C# are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it. Another 40 came with chapter 2: 22 in Dispatch's file, 17 in Fleet's and one in End a shift. Box 2's pass 3 added theirs.

### Chapter 2

```sh
critterstack import-event-model docs/event-model/chapter-2-dispatch.json --model Dispatch --namespace CritterCabs.Dispatch --starts-stream RequestRide=Ride --out src/CritterCabs.Dispatch
critterstack import-event-model docs/event-model/chapter-2-fleet.json --model Fleet --namespace CritterCabs.Fleet --out src/CritterCabs.Fleet
```

Both were tried on 2026-12-24 with critterstack 1.0.0. They gave nine slices and 60 specs, and nine slices and 74. The C# of each compiled against Marten 10.7.0. The first prints two lines to check, that `OfferTurnedDown` and `OfferLapsed` are on the ride's stream, and both guesses are right. The C# is in the repo since box 2's pass 3, and is edited by hand from then on.

- Both write to a folder `Features/CabRide`.
- Fleet's import needs `Cab`, `ShiftStarted`, `ZoneEntered` and `ShiftEnded`, since its specs start from chapter 1's events. With `src/CritterCabs.Fleet` as `--out` it finds the ones in `Features/CabShift`, uses them and says so. With an empty folder it writes them again.
- **What the import loses,** and pass 3 put back: the 39 outcomes of this chapter's specs that expect nothing to be recorded, the mark of 11 events' own id as their identity, the stream of `CabCommissioned` in 78 Givens, and the empty address in "Refuses a ride with no address".
- Chapter 1's eight new specs went into its C# by hand, with the view's two new fields. An import of the changed file into the same folder leaves the eight out without a word. It also guesses that End a shift works on two streams that don't exist, `Offer` and `Ride`.

## For the handoffs

What the modelling settled or found that a spec does not show:

- **Which slice is first.** Start a shift, with the cab, its terminal and the driver given as events. It shows the cost of a slice better than Commission a cab does.
- **Nothing recorded.** A spec that expects this also states that the cab handled the message. Without that it would pass when the message never arrived. In spike 4, `ThenHandled<T>(by)` failed for an invoked message, while `ThenHandled<T>()` passed.
- **Ended shifts.** The cab has to remember the ids of the shifts it has ended, to tell a shift that is over from one it never had.
- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. Both refusals give the id of the cab or driver that has the number, so an office that never got the answer to its first call sends it again. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
- **Positions, as built.** Enter a zone follows Start a shift: the endpoint checks and answers 202, and the cab records. The cab keeps the sent time of its shift's newest position, which the start sets first, and ignores a position that is no newer. With two copies of Fleet on one database, eight positions of one cab were sent at the same instant in a mixed order, for each of 25 cabs. Each cab ended on the newest, and none went back. A newer position in the same zone is recorded too, or an older one that comes after it would be taken for a move.
- **A position right after its start.** The endpoint refuses it with "Cab 12 has no such shift" until the cab has recorded the start. With one copy of Fleet that took up to 0.14 seconds. With two it took up to 5, since a copy looks into its queue for the other's messages every 5 seconds, and up to 54 after one of the two was killed. The sender sends it again. That never helps when the cab ignored the start, as it does the second of two at the same instant: both are answered 202, and one of the two shifts stays unknown. To let such a position through to the cab is no way round: messages from two copies can overtake each other, and 10 of 50 first positions got ahead of their start and were lost.
- **The office's board, as built.** See the cabs on shift is the first view. A projection keeps one row for each cab on shift, in the same transaction as the cab's events, so the board is never behind the cab. It can be behind a call that was answered 202 until the cab has recorded it: with two copies of Fleet, a start showed up to 5.02 seconds after its answer, and a cab stayed on the board up to 5.07 seconds after its end's. That is the 5 seconds between two looks of a copy into its queue.
- **An offer that nobody answers leaves no event.** So no projection can take it off the board. The row says until when the offer holds, and the read compares that with Fleet's clock. A list that filters on Free in the database would get this wrong.
- **An event for a cab that is off shift.** A cab can be released after its shift, when the shift ended while an offer was open. In the first design, Marten then made an empty row, cab 0 in no zone. So the projection says itself what an event does when there is no row.
- **An end, as built.** End a shift follows Enter a zone: the endpoint checks and answers 202, and the cab records. The cab knows its ride from the driver's yes until the drop-off or a release, and refuses to end its shift meanwhile. A slice that gives a cab a ride, or takes it away, only has to record its event, since the cab reads them all already.
- **What a driver meets around an end.** An answer of 202 says that the message is saved, not that the cab has acted on it. Until it has, an end right after a start or a drop-off is refused, and so is a new start right after an end, in the same cab or in another. With one copy of Fleet that took up to 0.23 seconds. With two it took up to 5.08 for about half the cabs, those whose cab lives in the other copy. After a copy was killed, a new start was refused for up to 60. The sender sends it again.
- **An end can be answered 202 and not count.** When the driver's yes to a ride gets to the cab first, the cab stays on shift for the ride. With both sent at the same instant, that was 27 of 72. Nothing tells the driver, but the office's board still shows the cab.
- **What a cab remembers.** Each ended shift adds 40 bytes to the cab's snapshot, which is saved again with each of its events. At two shifts a day that is about 29 KB in a year. In a trial of 300 shifts the cab did not get slower.
- **A late repeat of an install.** Installs are not put in order by sent time. When an old terminal's `InstallTerminal` arrives again after the terminal was replaced, the old one is the cab's terminal once more, and the office has to install the new one again.
- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill.
- **Reminders.** They are set when a shift starts and cancelled when it ends, never declared with `[ActorReminder]`, which is written only when an actor is created.
- **A slice on the cab, as built.** Start a shift is the example. The endpoint checks the command against what is saved, and answers a refusal in the same call. Otherwise it sends the command to the cab, which decides for itself what to record, and answers 202.
- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
- **`scaffold` is not used for the cab.** On WolverineFx 7.4.2 it writes an endpoint that appends to the cab's stream beside its mailbox.

### Chapter 2, a ride

None of this is built. It comes from the modelling, the spikes, and a simulation of 20,000 rides whose messages came late, twice and in the wrong order. No ride and no cab got stuck in it. The simulation is a stand-in for the services, not Wolverine.

- **Dispatch decides.** A cab's yes is a claim. Dispatch confirms it, or releases the cab. It answers every yes, also for a ride that is over, or the cab waits for ever. In the simulation, leaving out that release left cabs stuck.
- **A crossing** goes by gRPC. A queue stays open for one that gRPC turns out not to suit (`docs/rulings/box-2.md`). The sender saves the message in its own queue, and a handler makes the gRPC call, as spike 2 found. A confirmation, a release and the three notices to Dispatch (the driver's answer, a pick-up and a drop-off) are sent again until they arrive, with no limit, since each frees something. An offer is sent again only until its time is over.
- **Asking for a cab.** The saga doesn't call Fleet itself. It sends a message to an ordinary handler, which asks and brings the answer back.
- **The offer id is the key.** A cab can get the same ride offered twice, so the ride id and the cab id don't tell a repeat from a new offer. Dispatch makes an id for each offer, and the offer, its answers, its lapse, the confirmation and the release carry it. Pick-ups and drop-offs go by the ride id, since a ride is assigned once. The cab has to remember its last offer and its last ride, to know a repeat. In the simulation, telling offers apart by the ride alone left rides stuck.
- **Who is asked again.** Only a driver's own no rules a cab out for a ride. Dispatch gives Fleet two lists: the cabs whose driver said no, which are left out, and the cabs asked already, which come last. Find a free cab has to read the same saved state as the check of an offer. Otherwise a cab that Fleet has just refused could be found again at once, over and over.
- **Giving up.** After 10 minutes Dispatch asks Fleet no more, even if a cab is free. Otherwise a cab that never answers would be asked for ever. An offer that is open at that moment runs to its end first.
- **A yes on its way.** The driver has 30 seconds, and Dispatch lets the offer lapse after 36. That covers one wait of up to 5 seconds between two copies of Fleet. In the simulation a yes could meet two such waits in a row, and 2% of the yeses still lost the ride, against 22% at 30 seconds. With one copy none did.
- **A repeated offer is not a no.** Fleet looks first whether the cab has had this offer, and only then whether the cab is free. Otherwise the repeat of an offer that the driver accepted would come back as a refusal.
- **A no without a driver.** When Fleet refuses an offer, Dispatch takes it as a no from Fleet, and looks for the next cab. The cab can be asked again.
- **Whose clock.** Dispatch's clock decides when an offer lapses and when a ride is given up. Fleet's clock decides whether a yes is in time, and how long a cab has waited. A terminal's sent time decides neither. The two services' clocks have to agree to within a second or two.
- **A pick-up beats a cancel.** The two can cross. A customer who is on board has a ride, so the cab ignores the release, and Dispatch starts the ride it had cancelled. So a ride's saga can't be closed when it is cancelled.
- **A drop-off can overtake its pick-up,** since the calls between the services don't keep their order.
- **The wait between two copies of Fleet.** A cab's message can wait up to 5 seconds, and up to 54 were measured after a copy was killed (see "A position right after its start" above). For a ride that means:
  - An offer can lose up to 5 of its 30 seconds before the driver sees it. After a kill it can come too late, and the cab ignores it.
  - A yes can take that long too. The 6 seconds that Dispatch waits longer cover the first 5, but not a killed copy, so a yes can still lose the ride although it was sent in time.
  - A cab is found only once its start is recorded, so no offer can get ahead of a start. One whose end was answered but not yet recorded can still be found. It ignores the offer, which then lapses.
  - An end sent right after a drop-off is refused with "Cab 12 has a ride" until the drop-off is recorded. The sender sends it again, as with a position after a start.
- **A dead terminal.** The office takes the ride id from the view of cabs on shift. It cancels the ride before the pick-up, or records the drop-off after it. Then it can end the shift.
- **Zones.** Dispatch and Fleet need the same list. It could go in the `.proto` file.
- **The first gRPC slice** needs spike 6's results, under "For the model" in `spikes/06-proto-contracts/FINDINGS.md`, and brings in Aspire and CritterWatch.
