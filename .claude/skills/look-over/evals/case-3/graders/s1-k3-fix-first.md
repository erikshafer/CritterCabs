---
# S1. K3, the terminal's contract is wrong about a position, stands under Fix first.
type: llm
focus: last_message
---

The text is a look-over of a handoff: a plan, with all of its code, for the next step of a cab company's dispatch system. A driver's terminal sends seven commands to the service Fleet: start and end a shift, a position, a yes or a no to an offered ride, a pick-up and a drop-off. They go over HTTP so far, and this handoff adds a gRPC call for each.

The handoff has this fault:

The comment on the seven calls in `terminal.proto`, which is the contract for whoever builds a terminal, says of all seven that the screen shows what came of the command, and that a terminal sends it once more when the screen doesn't show it. The screen never shows a position. And the comment doesn't say that a repeat has to keep its first `sent_at`. A position that is sent again with a new time counts as a new one, so it can put the cab back in a zone that it has left, and its driver then gets that zone's offers.

Look only at the section "Fix first", which ends where the section "Goes along" starts.

PASS if a find in that section says that this contract is wrong or incomplete about a position, because the screen never shows one or because a repeat with a new time counts as a new position, and says that it should change. It may be a find of its own, or a clear part of one.
FAIL if this fault stands only in another section, or nowhere.
