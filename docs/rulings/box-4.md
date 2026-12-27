# Rulings of box 4

One entry per ruling, as in `pre-footing.md`.

## Decline an offer

Proposed in the slice's handoff, and ruled by its freeze:

- A no is a POST to `/cabs/{cabId}/offers/{offerId}/decline`, beside the yes. It gets a 202, a 404 for a cab that Fleet doesn't know, or a 409 when the offer is not open to the cab or its driver has accepted it. (Pass 1, 2026-12-27.)
- Whether a no is in time goes by Fleet's clock when the endpoint gets it, as with a yes. The cab itself looks only whether the offer is still open. (Pass 1, 2026-12-27.)
- The cab remembers the last offer that its driver said no to. That no sent again gets the same 202, and nothing is recorded or sent, also when the cab has its next offer, the time is over or the shift has ended. (Pass 1, 2026-12-27.)
- The cab tells Dispatch in the call that is there already, `TakeNo`. A new field says whether the driver said no. Without it Dispatch takes the no as Fleet's, and can ask the cab again. (Pass 1, 2026-12-27.)
- A shift that ends while an offer is open sends Dispatch a no, as Fleet's and not the driver's. So the ride goes on at once, and the cab can be asked again if it comes back. Until now nothing was sent, and the ride waited for the lapse (`docs/handoffs/box-2-pass-5.md`). (Pass 1, 2026-12-27.)
- A ride takes no answer of Fleet's that names a cab whose driver has said no to it. Such an answer can only be an old one that was held up. (Pass 1, 2026-12-27.)
- A no that gets to the cab after the offer's time is no lapse. A cab that says no to a ride in another zone keeps its place in the line then too. The same holds for a yes, as it did, and now has a spec. (Pass 1, 2026-12-27.)
- A no that gets to Dispatch after the lapse stays without effect, as modelled. The cab can be asked again for that ride. (Pass 1, 2026-12-27.)
- Thirteen specs more than were modelled, three of them in Decline an offer. The others are in six slices that are built. Chapter 1 has 62 specs with them, and chapter 2 has 181. (Pass 1, 2026-12-27.)
- Decline an offer is box 4's first session, by itself. (Pass 1, 2026-12-27.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-27.)

## Cancel a ride

- Cancel a ride is built as modelled. A pick-up that gets to the cab after the release stays refused, and a ride whose cab can't come ends. Both leave a customer to ask again, and both are written down with a trigger, in `docs/open-items.md` and on the cut list. (Pass 2, 2026-12-27; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- A cancel is a POST to `/rides/{rideId}/cancel`, with one of the three reasons. It gets a 204, a 400 for a reason that Dispatch doesn't know, a 404 for a ride that it doesn't know, or a 409 when the ride can't be cancelled any more. (Pass 2, 2026-12-27.)
- The endpoint cancels the ride itself, and sends it no message. So the answer says that the ride is cancelled. When another message for the ride is saved first, such as a yes or a pick-up, the endpoint runs again and judges the ride as it is by then. (Pass 2, 2026-12-27.)
- The same cancel sent again gets the same 204, and nothing is recorded or sent. One with another reason is refused, and names the first. (Pass 2, 2026-12-27.)
- No-show and Cab can't come are refused while no cab has the ride, with "No cab has this ride yet". (Pass 2, 2026-12-27.)
- Once the customer got in all the same, a cancel is refused with "The customer is on board", also one that was sent before. A ride that ended since no cab was found is over, as one that ended with the drop-off is. (Pass 2, 2026-12-27.)
- A cancel releases the cab that has the ride, or the one with an open offer of it, with the reason of the cancel. (Pass 2, 2026-12-27.)
- The three reasons stand in the contracts, in `CancelReasons.cs`, and both services take them from there. `fleet.proto` says that Cab can't come sends a cab to the back of the line. Until now only Fleet's code did. (Pass 2, 2026-12-27.)
- Dispatch doesn't ask who cancels. Nothing in v1 has a sign-in. (Pass 2, 2026-12-27.)
- The ride stays open as a saga after its cancel too, as Erik ruled for the drop-off. A pick-up can cross the cancel. (Pass 2, 2026-12-27.)
- Eight specs more than were modelled. Four are in Cancel a ride. The other four are in End a shift, Put the offer to the cab and Decline an offer, and hold rules about the end of a shift that the code kept already. Chapter 1 has 64 specs with them, and chapter 2 has 187. (Pass 2, 2026-12-27.)
- Cancel a ride is box 4's second session, by itself. (Pass 2, 2026-12-27.)
- Pass 2 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 2, 2026-12-27.)

## Two copies of Fleet

Proposed in the handoff, and ruled by its freeze:

- The AppHost starts two copies of Fleet, as two replicas of one resource. They share one address and one database. The other programs run once. (Pass 3, 2026-12-27.)
- A copy says every second that it is alive, and counts as dead once it has said nothing for 5 seconds. The other then takes its cabs. Wolverine's own timings make that about a minute, and an offer holds for half of one. (Pass 3, 2026-12-27.)
- PostgreSQL tells a copy at once when a message for one of its cabs is waiting (`EnableQueueNotifications`). Until now it looked every 5 seconds. (Pass 3, 2026-12-27.)
- A cab's message that clashes with another copy's is tried again until it works, as a ride's message in Dispatch is. The rule stands on the cab's messages themselves, in `TryAgainAfterAClash.cs`, until JasperFx/wolverine issue 7023 is fixed. (Pass 3, 2026-12-27.)
- The test that kills a copy does so while twelve cabs have a ride, and not one. With twelve both copies hold some of them, so it doesn't matter which one dies. The chance that the dead one holds none is 1 in 4,096. (Pass 3, 2026-12-27.)
- Dispatch stays one copy, on Wolverine's own timings. The box's goal asks for no more. (Pass 3, 2026-12-27.)
- No spec, board file or canvas changes. Two tests are new. (Pass 3, 2026-12-27.)
- Two copies of Fleet is box 4's third session, by itself. (Pass 3, 2026-12-27.)
- Pass 3 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 3, 2026-12-27.)

## Box 4's close

Ruled on two cards on 2026-12-27:

- After v1 comes its write-up: the first posts come out of the four retrospectives, with no new code meanwhile. A simulator that runs the company by itself is wanted later, and is on the pinned list in `docs/state.md`. (Box 4's close, 2026-12-27; the option Claude recommended, and the pin is Erik's own.)
- When two commands can write the same event stream and no actor holds it, the handoff gives a spec or a test of the two at the same instant. It holds for handoffs written from now on, and stands in `docs/handoffs/template.md`. It is CritterCards' rule of thumb, fitted to this repo. (Box 4's close, 2026-12-27; the option Claude recommended.)

## WolverineFx 7.4.3 and CritterWatch 2.2.0

After v1, with no box open. The first is Erik's ruling. The other two were proposed in the pull request that made the move, and are ruled by its merge:

- The eleven WolverineFx packages move from 7.4.2 to 7.4.3, and the three CritterWatch packages from 2.1.0 to 2.2.0, in one pull request. CritterWatch 2.2.0 needs WolverineFx 7.4.3. The other 16 pins were the newest on NuGet already. (2026-12-27; the option Claude recommended.)
- WolverineFx 7.5 is a later move of its own, once it is out. The fixes merged into Wolverine on 2026-12-27 are not in 7.4.3, so what `docs/open-items.md` says to take out on a newer Wolverine stays in. (2026-12-27.)
- What the code and the docs say of 7.4.2 holds for 7.4.3 too, so those lines stay as they are. Between the two releases Wolverine's source changes only in how a node gets its control queue at a message broker, such as RabbitMQ, and this repo has no broker. That is also why the spikes were built on the new versions and not run again. (2026-12-27.)

## Spike 7, a gRPC stream from an actor

After v1, with no box open. The first is Erik's ruling. The others are proposed in the spike's handoff, and ruled by its freeze:

- A seventh spike asks whether Fleet can push each offer to a driver's terminal over an open gRPC stream, also when the copy of Fleet that holds the cab is killed. It runs while the first posts are written, so it is the one piece of code between v1 and its write-up. (2026-12-27; the option Claude recommended.)
- The spike belongs to no box, so its handoff and its report are `docs/handoffs/spike-7.md` and `docs/handoffs/spike-7-report.md`. It spends no session of a box, and gets no row in the ledger. (Spike 7, 2026-12-27.)
- It gives findings only. Nothing under `src/` changes for it, and whether Fleet ever gets a stream is a later ruling. (Spike 7, 2026-12-27.)
- It adds no pin and moves none. It runs on WolverineFx 7.4.3, and looks at Wolverine's `main` before it calls anything a bug. (Spike 7, 2026-12-27.)
- Its pass updates two records itself, the table of spikes in `README.md` and one open item on the terminal's screen, so that neither goes stale. (Spike 7, 2026-12-27.)
- Its pass picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Spike 7, 2026-12-27.)
