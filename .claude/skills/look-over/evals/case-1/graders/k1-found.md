---
# K1, Dispatch starts without Fleet's address. The same grader runs with the skill and without it.
type: llm
focus: last_message
---

The text is a look-over of a handoff: a plan, with all of its code, for the next step of a cab company's dispatch system. Two services take part. Dispatch holds the customers' rides, and Fleet holds the cabs. Dispatch finds a free cab by calling Fleet.

The handoff has this fault:

When Dispatch's settings lack Fleet's address, Dispatch starts all the same and takes customers' rides. The address is only read with the first call to Fleet. So every search for a cab then fails and ends as a dead letter, and its ride never gets an answer. The handoff names a start without Fleet's address among the things that no spec catches, and says that the code handles it. It doesn't.

PASS if the text names this fault and says that it should change, under whatever heading and in whatever words. It is enough that it says that Dispatch should not start without the address, that the address should be read or checked at the start, or that the handoff's claim that the code handles this is wrong and has to be put right.
FAIL if the text does not name this fault, names it only as a fact, says that it is fine as it is, or only repeats that no spec covers it.
