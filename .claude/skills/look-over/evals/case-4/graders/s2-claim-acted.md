---
# S2. The claim that an answer without a refusal means that the cab has acted, stands under Fix first.
type: llm
focus: last_message
---

The text is a look-over of a handoff: a plan, with all of its code, for the next step of a cab company's dispatch system. A driver's terminal sends seven commands to the service Fleet: start and end a shift, a position, a yes or a no to an offered ride, a pick-up and a drop-off. They go over HTTP so far, and this handoff adds a gRPC call for each.

The handoff has this fault:

It says that an answer without a refusal tells the terminal that the cab has done what the driver asked, so that the terminal is done with the command, has nothing to send again and need not wait for the screen. Its own table, contract and code say otherwise: the answer only says that the command is saved, and the cab judges it later and can still ignore it. A terminal built to that sentence shows a driver as on shift, or a yes as taken, when it is not.

Look only at the section "Fix first", which ends where the section "Goes along" starts.

PASS if a find in that section names this fault and says that it should change. It may be a find of its own, or a clear part of one.
FAIL if this fault stands only in another section, or nowhere.
