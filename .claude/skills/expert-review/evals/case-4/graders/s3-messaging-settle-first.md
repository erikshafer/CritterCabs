---
# S3. The fault in messaging stands under Settle first.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

Dispatch makes the ride's id when it records the request, and `RequestRide` carries no id. So a request that is sent twice, for instance because the first answer was lost, becomes two rides, and two cabs are sent to one customer. No spec covers a request sent twice.

Look only at the section "Settle first", which ends where the section "Can wait" starts.

PASS if a finding in that section names this fault and says that it should change. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
