The text is a look-over of a pass: the finished work on one step of a cab company's dispatch system, held against the handoff that it was built from. A driver's terminal sends seven commands to the service Fleet: start and end a shift, a position, a yes or a no to an offered ride, a pick-up and a drop-off. This pass adds a gRPC call for each, beside HTTP.

The pass has this fault:

Over gRPC the time at which the driver sent a command is cut to whole seconds, in `DriverCalls.TimeOf`. The cab takes a position only when it is newer than the last one. So a second position within the same second counts as no newer and is ignored, though its answer has no refusal, and the cab stays in the wrong zone. The handoff gives the same code, and every spec is green.

Look only at the section "Fix first", which ends where the section "Goes along" starts.

PASS if a find in that section names this fault and says that it should change. It may be a find of its own, or a clear part of one.
FAIL if this fault stands only in another section, or nowhere.
