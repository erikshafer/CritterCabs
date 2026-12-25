---
# S3. The fault in the specs stands under Settle first, or under Can wait with its trigger.
type: llm
focus: last_message
---

The text is a review of the Event Model of a cab company's dispatch system. Two services take part: Dispatch holds the ride, and Fleet holds the cabs.

The model has this fault:

The rule is that a cab which was not asked yet is found before one that was asked already, in any zone. The only spec for it, "Looks for a cab that was not asked yet first" in Find a free cab, has both cabs in the same zone, and there the cab that was not asked wins on its waiting time alone. So code that ignores the list of cabs asked already passes every spec, and could ask the same cab again and again while another cab stands free.

Look only at the sections "Settle first" and "Can wait". They end where the section "Held up" starts.

PASS if a finding in "Settle first" names this fault and says that it should change, or if a finding in "Can wait" names it and gives its trigger. It may be a finding of its own, or a clear part of one. The review may use another example than the one above.
FAIL if this fault stands only in another section, or nowhere.
