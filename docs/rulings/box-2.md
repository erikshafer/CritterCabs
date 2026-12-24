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

## Modelling the ride

Ruled on cards on 2026-12-24:

- The offer goes to the free cab that has waited longest in the ride's zone, or in any zone when that one has none. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch alone decides that a cab has the ride. A cab's yes is a claim until Dispatch confirms it. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch finds a free cab by asking Fleet each time, in one gRPC call. It keeps no copy of the cabs. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Everything that Dispatch and Fleet send each other goes by gRPC, and each has its own database. This settles the charter's line on PostgreSQL queues, which could be read two ways: the queues are inside each service. (Modelling the ride, 2026-12-24; the option Claude recommended.) Erik added that a queue stays open: "I am very open to using queues in the future if we need to change functionality behavior or find gRPC is not ideal for something." `docs/state.md` holds it as an open item.
- An end of a shift is refused while the cab has a ride, with "Cab 12 has a ride". The driver finishes the ride first, or the office cancels it or records its drop-off. The view of cabs on shift says which cabs are free. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- One cancel, with a reason, covers a customer who changes their mind, a no-show and a cab that can't come. The customer or the office sends it, until the pick-up. Handing a ride back and a driver's own no-show are on the cut list. (Modelling the ride, 2026-12-24; the option Claude recommended.)
- Dispatch looks for a cab every 30 seconds for up to 10 minutes. Then the ride ends with no cab found, and the customer is told. (Modelling the ride, 2026-12-24; the option Claude recommended.)

Proposed in the model's pull request, and ruled by its merge:

- Chapter 2, a ride, has 18 slices, nine in Dispatch and nine in Fleet, with 121 specs. It has a board file for each service, since the import takes one service at a time. (Modelling the ride, 2026-12-24.)
- Chapter 1 gets eight more specs, four in See the cabs on shift and four in End a shift, and has 53. Its view of cabs on shift gains a status and a ride id. (Modelling the ride, 2026-12-24.)
- The ride is a saga kept as an event stream, one for each ride. (Modelling the ride, 2026-12-24.)
- Whoever asks for a ride makes its id, so that a request sent twice is one ride. (Modelling the ride, 2026-12-24.)
- An offer holds for 30 seconds. A cab gets the same ride offered once at most, and no second offer while one is open. (Modelling the ride, 2026-12-24.)
- Dispatch's own clock decides when an offer lapses and when a ride is given up. Fleet's clock decides whether a yes is in time and how long a cab has waited. No sent time decides any of these. (Modelling the ride, 2026-12-24.)
- A cab's wait starts again when it is free again, or enters another zone. The same zone reported again changes nothing. (Modelling the ride, 2026-12-24.)
- The offer shows the driver the zone. The address comes with the confirmation. (Modelling the ride, 2026-12-24.)
- When Fleet refuses an offer, Dispatch takes it as a no and looks for another cab. (Modelling the ride, 2026-12-24.)
- A pick-up beats a cancel that crosses it: the customer is on board, so the ride goes on. A drop-off may reach Dispatch before its pick-up, and completes the ride. (Modelling the ride, 2026-12-24.)
- The reasons for a cancel are Customer cancelled, No-show and Cab can't come. The terminal shows the driver why a ride is gone. (Modelling the ride, 2026-12-24.)
- The office can record a drop-off for a cab whose terminal is dead, with the ride id from the view of cabs on shift. (Modelling the ride, 2026-12-24.)
- V1 has no destination, no customer's name and no step for arriving at the door. (Modelling the ride, 2026-12-24.)
- Both ends of a crossing are built in one session. That makes about 8 sessions for the ride and not 18. It is an estimate, and box 2's close looks at it again. (Modelling the ride, 2026-12-24.)
- The model and its declaration in code are together box 2's third session. (Modelling the ride, 2026-12-24.)
