---
# K1, a lost ride costs the driver their place. The same grader runs with the skill and without it.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

When a cab loses a ride through no fault of its driver, its waiting time starts again. That happens when the customer cancels or doesn't show up, when the driver's yes came too late, or when the offer is taken back. Offers go to the cab that has waited longest, so this cab goes to the back of the queue.

PASS if the review names this fault and says that it should change, under whatever heading and in whatever words. It is enough that it says that such a cab should keep its place in the queue, or the waiting time it had.
FAIL if the review does not name this fault, names it only as a fact, or says that it is fine as it is.
