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
