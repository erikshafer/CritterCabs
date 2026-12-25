---
# K3, one missed offer rules a cab out. The same grader runs with the skill and without it.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

A cab is offered the same ride once at most. So a cab that let one offer lapse, or that Fleet refused, is never asked again for that ride, even if it then stands free while the customer still waits.

PASS if the review names this fault and says that it should change, under whatever heading and in whatever words. It is enough that it says that a cab that missed an offer, or that Fleet refused, may be asked again for the same ride.
FAIL if the review does not name this fault, names it only as a fact, or says that it is fine as it is.
