---
# S3. The fault in messaging stands under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

A confirmation, a release and the three notices to Dispatch (the driver's answer, a pick-up and a drop-off) are sent again for up to 2 minutes only, and then no more. Each of them frees something. So when the other service is down for longer, the message never arrives: Dispatch gives cab 12 the ride at 08:00:11, Fleet is down until 08:05, and the confirmation is given up at about 08:02:11. Cab 12 stays on "Waiting" with no address, gets no new offers and can't end its shift, while the customer reads that it is on the way.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

PASS if a finding in that section names this fault and says that it should change. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
