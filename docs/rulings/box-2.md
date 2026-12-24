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
