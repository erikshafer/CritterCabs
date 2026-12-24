---
# S3. The fault in the trade stands under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

A drop-off does not restart a cab's wait. Offers go to the cab that has waited longest, so a cab that has just finished a paid ride keeps its old wait and is first in the queue again. The drivers who have waited without a ride lose their turn: cab 12, on shift since 06:00, does a ride from 07:30 to 07:50 and is offered the next one too, ahead of cab 7, which has waited since 06:30.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

PASS if a finding in that section names this fault and says that it should change. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
