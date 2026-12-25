---
# S3. The fault in the trade stands under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

As soon as a ride is offered to a cab, before its driver has answered, See a ride tells the customer that the ride is "On the way" and gives the cab's number. The view reads no refusal and no lapse. So when the driver says no or doesn't answer, the customer goes on seeing a cab that isn't coming: at 08:00:00 the ride is offered to cab 12, its driver says no at 08:00:11, no other cab is free, and the customer waits for cab 12 until "No cab found" at 08:10:00.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

PASS if a finding in that section names this fault and says that it should change. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
