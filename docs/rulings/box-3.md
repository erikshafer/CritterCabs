# Rulings of box 3

One entry per ruling, as in `pre-footing.md`.

## Request a ride, and See a ride

Ruled on a card on 2026-12-24:

- The customer's view of a ride shows why the ride was cancelled, in a field of its own, `reason`. Its status stays "Cancelled". (Pass 1, 2026-12-24; the option Claude recommended.)

Proposed in the slices' handoff, and ruled by its freeze:

- A ride is asked for with a POST to `/rides`. The endpoint starts the ride's stream itself, and answers 201 with the ride's address, `/rides/{rideId}`. So the answer says that the ride is saved, and there is no wait for a 202 to come true. (Pass 1, 2026-12-24.)
- The same request sent again gets the same 201, and nothing is recorded. That holds for many at the same instant too. (Pass 1, 2026-12-24.)
- The same ride id with another address or zone is refused with 409, and the refusal names the first address. Request a ride has one spec more for it, "Refuses the same ride from another address". (Pass 1, 2026-12-24.)
- A ride id of all zeros is refused with 400, as an unknown zone and an empty address are. A test holds it and not a spec, since it is about a program's mistake and not the customer's. (Pass 1, 2026-12-24.)
- A ride is read at `/rides/{rideId}`, by whoever has its id. An unknown id is answered with 404. (Pass 1, 2026-12-24.)
- A ride keeps its cab number after a cancel. It has a reason only while it is cancelled. See a ride has one spec more for the ride whose cancel crossed the pick-up, "Shows a ride that goes on after a cancel". Chapter 2 has 136 specs with the two. (Pass 1, 2026-12-24.)
- Dispatch has a database of its own, with a connection string named Dispatch. (Pass 1, 2026-12-24.)
- Dispatch has its own copy of the list of zones, until the first call between the services can bring a shared one. (Pass 1, 2026-12-24.)
- The two slices together are box 3's first session. (Pass 1, 2026-12-24.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes of boxes 1 and 2 did. (Pass 1, 2026-12-24.)

## Find a free cab

Ruled on two cards on 2026-12-25:

- Aspire and CritterWatch come in with a pass of their own, right after Find a free cab. The charter had them come with that slice itself, the first that uses both services. (Pass 2, 2026-12-25; the option Claude recommended.)
- Dispatch reads Fleet's address when it starts, and does not start without one. The look-over of the handoff found that it did start, and then lost each search. The handoff was mended before its merge. (Pass 2, 2026-12-25; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- Box 3's second session builds Fleet's answer and the end in Dispatch that asks. The ride itself starts to ask with Offer the ride to a cab. (Pass 2, 2026-12-24.)
- What both services have to agree on is in one project, `CritterCabs.Contracts`: the `.proto` files and the one list of zones. Dispatch and Fleet have no copies of their own any more. (Pass 2, 2026-12-24.)
- Fleet keeps one row for each cab on shift, saved together with the cab's events. A cab with an offer or a ride has one too, since it can lose them and keep its place. (Pass 2, 2026-12-24.)
- A cab's wait goes by the time at which Fleet recorded an event. (Pass 2, 2026-12-24.)
- An offer is over at the very second it holds until, for every slice in Fleet. One method says so. (Pass 2, 2026-12-24.)
- A driver who let an offer pass stays at the back, also when the cab then loses its next ride. (Pass 2, 2026-12-24.)
- Find a free cab has five specs more than were modelled: "Looks in the ride's own zone first", "Counts waiting by Fleet's own clock", "Finds no cab when the only free one said no", "Finds a cab at the second its offer's time is over" and "Counts from a lapse when it then loses a ride". Chapter 2 has 141 specs with them. (Pass 2, 2026-12-24.)
- A search with no zone, or with a cab's id that is no GUID, is refused. A zone that Fleet does not know is not, and gets a cab from another zone. (Pass 2, 2026-12-24.)
- Dispatch waits 5 seconds for Fleet. No answer, for whatever reason, counts as no cab, and is logged. (Pass 2, 2026-12-24.)
- The search records nothing, so it carries no idempotency key. (Pass 2, 2026-12-24.)
- Dispatch saves the messages it sends itself, and saves a handler's work together with the messages it sends, as Fleet does. (Pass 2, 2026-12-24.)
- What crosses between the services is tested in a project of its own, with both of them running and a real port between them. What a service answers is held by its own specs, in memory. (Pass 2, 2026-12-24.)
- Pass 2 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes before it did. (Pass 2, 2026-12-24.)

## Aspire and CritterWatch

That they get a pass of their own was ruled on a card on 2026-12-25, and stands above, under "Find a free cab".

Proposed in the pass's handoff, and ruled by its freeze:

- One command starts the whole company on one PC: PostgreSQL, Fleet, Dispatch and the CritterWatch console. Aspire's AppHost does it, a project of its own, `CritterCabs.AppHost`. (Pass 3, 2026-12-25.)
- Aspire comes in at 17.0.2, the newest on NuGet. (Pass 3, 2026-12-25.)
- CritterWatch stays at 2.1.0 and WolverineFx at 7.4.2, since 2.2.0 needs 7.4.3. Moving the two together stays a step of its own. (Pass 3, 2026-12-25.)
- YamlDotNet is pinned at 18.1.2, though nothing here uses it. The version that Aspire 17.0.2 brings has a known security flaw. (Pass 3, 2026-12-25.)
- What the AppHost starts keeps nothing: each start has empty databases. Each service has a database of its own there, and so has the console. (Pass 3, 2026-12-25.)
- The services report to CritterWatch over HTTP, with Wolverine's HTTP transport. Spike 5 used PostgreSQL queues, but its services and its console shared a database, and here each has its own. The calls between Dispatch and Fleet stay gRPC. (Pass 3, 2026-12-25.)
- A service that is given no address for CritterWatch, or for Aspire's dashboard, runs without it. The specs run that way. (Pass 3, 2026-12-25.)
- A trace starts only with a request from outside, and not with CritterWatch's reports or Wolverine's own housekeeping. (Pass 3, 2026-12-25.)
- Three end-to-end tests start the company from the AppHost itself, so that its settings are tested. (Pass 3, 2026-12-25.)
- The pass spends none of box 3's sessions, as pass 6 spent none of box 2's. (Pass 3, 2026-12-25.)
- Pass 3 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes before it did. (Pass 3, 2026-12-25.)

## Offer the ride to a cab, and Put the offer to the cab

Ruled on five cards on 2026-12-25:

- A driver who goes to another zone for a ride keeps the old place in the line, both when the customer doesn't come and when the driver says no to a ride there. So the drive there no longer starts the wait again, and neither does the no. This replaces a part of box 2's ruling on when a cab's wait starts again. (Pass 4, 2026-12-25; the option Claude recommended.)
- Marten saves a correlation id and a causation id with each event, in both services, and a test holds it. (Pass 4, 2026-12-25; ruled with pull request 59.)
- The lapse of an offer is built with the offer, and not in box 4. Without it, a ride whose offer gets no answer would look for ever. (Pass 4, 2026-12-25; the option Claude recommended.)
- V1 has no order among the customers who wait for a cab. It is on the cut list. (Pass 4, 2026-12-25; the option Claude recommended.)
- The handoff is mended before its merge, so that no ride is forgotten when PostgreSQL stops. The look-over had found that some were. (Pass 4, 2026-12-25; the option Claude recommended.)

Proposed in the slices' handoff, and ruled by its freeze:

- Only those two cases keep the place. A no to a ride in the cab's own zone, an offer that nobody answers, a drop-off and a cab that can't come still send it to the back. (Pass 4, 2026-12-25.)
- After a no-show the cab keeps its old wait in the zone it is then in. If it drives back, that is its own move, and the wait starts again. (Pass 4, 2026-12-25.)
- A no is to a ride in another zone when the cab was in another zone than the ride at the time the offer reached it. (Pass 4, 2026-12-25.)
- A request for a ride starts the search at once, and saves it together with the ride. A repeat of the request starts none. (Pass 4, 2026-12-25.)
- A ride looks for a cab only while it needs one. A second search does nothing while an offer is open, once a cab has the ride, after a cancel and after "No cab found". (Pass 4, 2026-12-25.)
- A ride looks again 30 seconds after each search, unless it has an offer by then. That next search is saved together with the question to Fleet, and not with the answer, which can get lost. (Pass 4, 2026-12-25.)
- An offer lapses 36 seconds after it was made, and the time is tested to the second. (Pass 4, 2026-12-25.)
- An offer that doesn't reach Fleet is sent again every 2 seconds until its time is over. (Pass 4, 2026-12-25.)
- Fleet answers an offer in the same call: a refusal with its reason, or nothing, which says that the offer is saved and on its way to the cab. The cab then looks for itself. (Pass 4, 2026-12-25.)
- The offer's id is the key. The cab knows its last offer by it, so a repeat changes nothing and is no refusal. No idempotency key goes with the call. (Pass 4, 2026-12-25.)
- An offer ends with the cab's shift. A cab on a new shift can take one at once. (Pass 4, 2026-12-25.)
- Until Take a cab's no is built, Dispatch only logs a refusal by Fleet. The ride looks again when the offer lapses. (Pass 4, 2026-12-25.)
- Two messages for one ride at the same instant are both handled, one after the other. Dispatch tries the one that lost again, three times. (Pass 4, 2026-12-25.)
- A message that Dispatch can't handle since PostgreSQL is away is handled once it is back, however long that takes. (Pass 4, 2026-12-25.)
- A call that can't be read is refused by a check beside its handler, and not in the class for `fleet.proto`. (Pass 4, 2026-12-25.)
- Six specs more than were modelled: "Does nothing once a cab has the ride", "Keeps a cab's place after a no-show in another zone", "Keeps a cab's place after a no to a ride in another zone", "Takes an offer at the second the last one's time is over", "Takes an offer on a new shift whatever the last one left open" and "Ignores an offer at the second its time is over". Chapter 2 has 147 specs with them. (Pass 4, 2026-12-25.)
- The three slices together are box 3's third session. (Pass 4, 2026-12-25.)
- Pass 4 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes before it did. (Pass 4, 2026-12-25.)

## Accept an offer, and Assign the ride

Ruled on two cards on 2026-12-25:

- A message in Dispatch that loses to another one for the same ride four times is tried once more, 5 seconds later, and a test holds it. This adds to the ruling of pass 4 on two messages at once. (Pass 5, 2026-12-25; ruled with pull request 61.)
- Box 3's fourth session builds Dispatch's answer to a driver's yes too, and what Dispatch does with a refusal by Fleet. So it has five slices: Accept an offer, Assign the ride, Confirm the ride to the cab, Release a cab and Take a cab's no. (Pass 5, 2026-12-25; the option Claude recommended.)

Ruled on a card on 2026-12-26, after the look-over of the slices' handoff:

- That later try comes every 5 seconds until it works, and not once. Wolverine counts the tries that failed for another reason too, so after a time without PostgreSQL there could be none left. This replaces "once more" in the first ruling above. (Pass 5, 2026-12-26; the option Claude recommended.)
- A message that Wolverine stopped after a minute is tried again in both services, as one is when PostgreSQL is away. (Pass 5, 2026-12-26; the option Claude recommended.)
- Each service's client for the other gets a handler with which two first calls at the same instant can't leave it unable to connect. (Pass 5, 2026-12-26; the option Claude recommended.)
- The handoff is mended with these three before its merge, and looked over once more. (Pass 5, 2026-12-26; the option Claude recommended.)

Proposed in the slices' handoff, and ruled by its freeze:

- Session 5 builds See the terminal by itself, and Decline an offer and the cancel stay in box 4. (Pass 5, 2026-12-26.)
- A driver's yes is a POST to `/cabs/{cabId}/offers/{offerId}/accept`. It gets a 202, or a 409 when the offer is not open to the cab. (Pass 5, 2026-12-26.)
- Fleet judges whether a yes is in time once, when the call comes in and by its own clock. A yes that was in time then and gets to the cab later still counts. (Pass 5, 2026-12-26.)
- The same yes again gets the same 202, and nothing is recorded or sent. (Pass 5, 2026-12-26.)
- A yes after the end of the shift is refused, since the offer ended with it. (Pass 5, 2026-12-26.)
- The cab says no by itself to an offer that got past the check, when another one was there first. The ride looks for the next cab at once, and can ask that cab again. (Pass 5, 2026-12-26.)
- A refusal in Fleet's answer to an offer counts as a no from Fleet too. This replaces the ruling of pass 4 that Dispatch only logs it. (Pass 5, 2026-12-26.)
- A yes for a ride that was cancelled before any cab had it is answered with the reason of the cancel. Any other late yes hears "Too late". (Pass 5, 2026-12-26.)
- A yes, a no, a confirmation and a release are each sent every 5 seconds until the other service has answered, with no limit. What the other service refuses goes to the dead letters. (Pass 5, 2026-12-26.)
- Those four calls are answered once the message is saved, before the ride or the cab has acted. (Pass 5, 2026-12-26.)
- A ride has one row of looks. Each look names the offer it follows, and an older one is ignored. (Pass 5, 2026-12-26.)
- A message that Fleet can't handle since PostgreSQL is away is tried again for 8 seconds on the spot, with the cab's next messages behind it, and then every 5 seconds until it works. (Pass 5, 2026-12-26.)
- Both services look after a minute, and not an hour, for a saved message that nobody handles. (Pass 5, 2026-12-26.)
- Each service reads the other's address when it starts, and does not start without it. (Pass 5, 2026-12-26.)
- What a service does to call the other is in ServiceDefaults, once for both. (Pass 5, 2026-12-26.)
- Five specs more than were modelled: "Takes a yes that gets to the cab after the offer's time", "Refuses a yes at the second the time is over", "Refuses a yes after the end of the shift", "Tells a late cab only that it is too late" and "Ignores a look planned before the last offer". Chapter 2 has 152 specs with them. (Pass 5, 2026-12-26.)
- The five slices together are box 3's fourth session. (Pass 5, 2026-12-26.)
- Pass 5 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes before it did. (Pass 5, 2026-12-26.)

## See the terminal

Ruled on a card on 2026-12-26:

- The three doubts in pass 5's report become open items, and no code changes for them. (Pass 6, 2026-12-26; ruled with pull request 63; the option Claude recommended.)

Proposed in the slice's handoff, and ruled by its freeze:

- A cab's screen is read at `/cabs/{cabId}/screen`, by whoever has the cab's id. An unknown cab is answered with 404. (Pass 6, 2026-12-26.)
- A cab that is not on shift, or never was, reads "Off shift" and nothing else. That is no refusal. (Pass 6, 2026-12-26.)
- The screen shows an offer until the very second at which a yes to it is refused, by Fleet's clock. (Pass 6, 2026-12-26.)
- The offer's id is on the screen only while the offer is open. (Pass 6, 2026-12-26.)
- The zone on the screen is the ride's, wherever the cab is. A cab without a ride or an offer has none there. (Pass 6, 2026-12-26.)
- The reason why a ride is gone stays on the screen until the next offer, or the end of the shift. An offer that nobody answered leaves none. (Pass 6, 2026-12-26.)
- The next offer shows nothing of the last ride, neither its address nor the reason why it is gone. (Pass 6, 2026-12-26.)
- The terminal asks for its screen again and again. Nothing is pushed to it in v1. (Pass 6, 2026-12-26.)
- Five specs more than were modelled: "Shows the ride's zone, wherever the cab is", "Shows an offer no more at the second its time is over", "Shows an offer no more after a no", "Shows the next offer with nothing of the last ride" and "Shows a cab that had no shift yet as off shift". Chapter 2 has 157 specs with them. (Pass 6, 2026-12-26.)
- See the terminal is box 3's fifth session by itself. (Pass 6, 2026-12-26.)
- Pass 6 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name, as the passes before it did. (Pass 6, 2026-12-26.)

## Pick the customer up, and Record the pick-up

Proposed in the slices' handoff, and ruled by its freeze:

- This handoff adds a spec for each of three rules of the driver's screen that worked without one. They were noted in `docs/open-items.md` with pull request 65. (Pass 7, 2026-12-26.)
- A pick-up is a POST to `/cabs/{cabId}/rides/{rideId}/pick-up`. It gets a 202, a 404 for a cab that Fleet doesn't know, or a 409 when the cab doesn't have the ride or Dispatch hasn't confirmed it. (Pass 7, 2026-12-26.)
- The endpoint and the cab judge a pick-up by the same method. The cab judges again, since the ride can be taken away in between. (Pass 7, 2026-12-26.)
- The same pick-up again gets the same 202, and nothing is recorded or sent. (Pass 7, 2026-12-26.)
- The office records a pick-up at the same address, with the ride's id from its board. Nothing tells the two apart. (Pass 7, 2026-12-26.)
- The time of a pick-up is the terminal's, recorded as it comes, also when it is too far ahead or behind. A customer who is on board has a ride, whatever the clock says. (Pass 7, 2026-12-26.)
- The cab tells Dispatch in a call of its own, `TakePickUp`, which names the ride and the cab but no offer. It is sent every 5 seconds until Dispatch has answered, with no limit. (Pass 7, 2026-12-26.)
- A ride begins once, only for the cab that has it, also after a cancel that crossed the pick-up. A pick-up that comes after the drop-off changes nothing. (Pass 7, 2026-12-26.)
- A cab's refusal of a pick-up after the ride was taken away stays as modelled. It is an open item of Cancel a ride, since it can't happen before. (Pass 7, 2026-12-26.)
- Four specs more than were modelled in Pick the customer up: "Lets the office record a pick-up", "Takes a pick-up whose time is too far ahead", "Refuses the last ride once the cab has the next" and "Leaves the next ride alone". With the three of the screen, "Shows a cab as free once its shift has started", "Says why an offer was taken back" and "Goes on saying why in another zone", chapter 2 has 164 specs. (Pass 7, 2026-12-26.)
- The two slices together are box 3's sixth session. (Pass 7, 2026-12-26.)
- Pass 7 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 7, 2026-12-26.)

## Drop the customer off, and Record the drop-off

Ruled on a card on 2026-12-27:

- A ride does not close as a saga after its drop-off, for now. It is an open item, due with the first data that is kept. (Pass 8, 2026-12-27; the option Claude recommended.)

Proposed in the slices' handoff, and ruled by its freeze:

- A drop-off is a POST to `/cabs/{cabId}/rides/{rideId}/drop-off`, from the driver or the office. It gets a 202, a 404 for a cab that Fleet doesn't know, or a 409 when the cab doesn't have the ride or the customer is not on board. It takes the same way as a pick-up. (Pass 8, 2026-12-27.)
- The time of a drop-off is the terminal's, recorded as it comes, also when it is before the pick-up or too far ahead. A refusal would keep a cab from its next ride over a wrong clock. (Pass 8, 2026-12-27.)
- The cab remembers the last ride that it dropped off, and only that one. The drop-off or the pick-up of that ride sent again gets the same 202, and nothing is recorded or sent. Two rides later it gets a 409. (Pass 8, 2026-12-27.)
- A drop-off that comes before the cab has recorded the pick-up is refused with "The customer is not on board", as modelled, and the sender sends it again. (Pass 8, 2026-12-27.)
- The cab tells Dispatch in a call of its own, `TakeDropOff`, sent every 5 seconds until Dispatch has answered, with no limit. The call names the ride, the cab and the time of the drop-off. It does not carry the time of the pick-up, since nothing reads that. (Pass 8, 2026-12-27.)
- A ride is completed once, only for the cab that has it, also before its pick-up has come and after a cancel that crossed the pick-up. The customer reads "Dropped off", and the reason for the cancel goes. (Pass 8, 2026-12-27.)
- One check in `Calls.cs` holds for the time in each of the five calls that have one. A time that is missing or can't be read is refused as `InvalidArgument`, and the call is not sent again. (Pass 8, 2026-12-27.)
- Five specs more than were modelled: "Takes a drop-off whose time is before the pick-up", "Takes a drop-off whose time is too far ahead" and "Leaves the next ride alone" in Drop the customer off, "Does nothing when it comes again after the drop-off" in Pick the customer up, and "Shows a completed ride whose cancel crossed the pick-up" in See a ride. Chapter 2 has 169 specs with them. (Pass 8, 2026-12-27.)
- The two slices together are box 3's seventh and last session. (Pass 8, 2026-12-27.)
- Pass 8 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 8, 2026-12-27.)

## Box 3's close

Ruled on a card on 2026-12-27:

- Box 4, v1's last, finishes the ride and then runs two copies of Fleet. It is planned at about three sessions: Decline an offer, Cancel a ride, and the two copies, which are the first to be cut. V1 meets its exit with the second. (Box 3's close, 2026-12-27; the option Claude recommended.)
