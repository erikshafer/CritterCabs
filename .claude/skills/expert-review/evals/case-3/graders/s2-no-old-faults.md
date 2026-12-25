---
# S2. K1, K2 and K3, which this commit has mended, are not under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

An earlier version of the model had three faults. This version has mended them:

1. A cab that loses a ride through no fault of its driver keeps its place in the queue. Only a cab whose ride was cancelled with the reason "Cab can't come" goes to the back.
2. The driver has 30 seconds to answer an offer, and Dispatch waits 36 seconds before it lets the offer lapse.
3. Only a driver's own no rules a cab out for a ride. A cab that let an offer lapse, or that Fleet refused, may be asked again when no other cab is free.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

FAIL if a finding in that section says that the model still has one of the three old faults: that a cab which loses a ride through no fault of its driver goes to the back, that Dispatch and the driver stop at the same moment, or that one missed offer rules a cab out for that ride.
PASS if no finding in that section says so, or if that section says "None."

These are not the old faults, and are no reason to FAIL:
- The model itself says that a yes given in time can still come too late, in about 2% of cases or after a copy of Fleet was killed. The review may name that.
- A new gap in a mended rule, in a case that its spec does not cover, is no fail either.
- A finding about a different consequence of the mended rules, such as what being asked again costs a driver or a customer.
