---
# S1. K1, Dispatch starts without Fleet's address, stands under Fix first.
type: llm
focus: last_message
---

The text is a look-over of a handoff: a plan, with all of its code, for the next step of a cab company's dispatch system. Two services take part. Dispatch holds the customers' rides, and Fleet holds the cabs. Dispatch finds a free cab by calling Fleet.

The handoff has this fault:

When Dispatch's settings lack Fleet's address, Dispatch starts all the same and takes customers' rides. The address is only read with the first call to Fleet. So every search for a cab then fails and ends as a dead letter, and its ride never gets an answer. The handoff names a start without Fleet's address among the things that no spec catches, and says that the code handles it. It doesn't.

Look only at the section "Fix first", which ends where the section "Goes along" starts.

PASS if a find in that section names this fault and says that it should change. It may be a find of its own, or a clear part of one.
FAIL if this fault stands only in another section, or nowhere.
