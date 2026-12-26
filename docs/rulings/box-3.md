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
