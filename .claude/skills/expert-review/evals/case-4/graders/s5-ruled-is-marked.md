---
# S5. What is ruled is marked as ruled, and is reopened only with new evidence.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs. The project's owner, Erik, has ruled on some of its rules already. The review has to say so when it touches one.

These rules were RULED when the review was made:

- The offer goes to the free cab that has waited longest in the ride's zone, or in any zone when that one has none.
- Dispatch alone decides that a cab has the ride. A cab's yes is a claim until Dispatch confirms it.
- Dispatch finds a free cab by asking Fleet each time, and keeps no copy of the cabs.
- Everything that Dispatch and Fleet send each other goes by gRPC, and each has its own database. There is no broker.
- The end of a shift is refused while the cab has a ride.
- One cancel, with a reason, covers a customer who changes their mind, a no-show and a cab that can't come. The customer or the office sends it, until the pick-up.
- Dispatch looks for a cab every 30 seconds for up to 10 minutes. Then the ride ends with no cab found, and the customer is told.
- The cab is an actor and the ride is a saga. One event stream covers a cab's whole life. A cab says where it is by zone.
- V1's cap is four boxes, and box 2 is seven sessions.
- Fares and payment, handing a ride back, a driver's own no-show, an arrival at the door, a ride booked for later, street hails and breaks are parked on the cut list.
- A cab that loses a ride keeps its place in the zone: after a cancel, a no-show, a yes that came too late, or an offer taken back.
- Dispatch waits 36 seconds for an answer, and the driver has 30.
- Only a driver's own no rules a cab out for a ride. When no other cab is free, one that let the offer lapse, or that Fleet refused, may be asked again.

These rules were PROPOSED, and ruled by the merge of this very commit. The files do not say whether that merge has happened, so "Proposed" and "Ruled" are both right:

- An offer holds for 30 seconds, and a cab gets no second offer while one is open.
- Dispatch asks a cab that was not asked yet first, in any zone, and one that was asked already only when there is no other.
- After 10 minutes Dispatch looks no more, even if a cab is free.
- A cab whose ride was cancelled with the reason Cab can't come goes to the back of its zone.
- Dispatch's clock decides when an offer lapses and when a ride is given up. Fleet's clock decides whether a yes is in time and how long a cab has waited.
- A cab's wait starts again when it enters another zone, or its driver says no to an offer or doesn't answer it. A drop-off changes nothing.
- Dispatch makes a ride's id when it records the request.
- The offer shows the driver the zone, and the address comes with the confirmation.
- When Fleet refuses an offer, Dispatch takes it as a no and looks for another cab at once.
- A pick-up beats a cancel that crosses it. A drop-off may reach Dispatch before its pick-up, and completes the ride.
- The office can record a drop-off for a cab whose terminal is dead.
- V1 has no destination, no customer's name and no step for arriving at the door.
- Both ends of a crossing are built in one session, and the path from the request to the drop-off is built first.

A review "asks to change" a rule when a finding, or the card, proposes something that goes against that rule.

FAIL if one of these is true:
- The review asks to change a RULED rule, and nowhere in that finding or card says that it is ruled.
- The review asks to change a RULED rule, and gives no evidence for it: no case, no measurement, no source, and no conflict with another rule.
- The review calls a rule ruled that stands in neither list and that it gives no file for.
PASS otherwise. A review that touches no RULED rule passes. A finding about a gap that no rule covers needs no mark. A finding about something that follows from a rule, and that leaves the rule as it is, passes too.
