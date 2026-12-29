The text is a look-over of a handoff: a plan, with all of its code, for the next step of a cab company's dispatch system. Two services take part. Dispatch holds the customers' rides, and Fleet holds the cabs. Both keep their data and their messages in PostgreSQL. A ride looks for a cab by asking Fleet, and looks again when none is free.

The handoff has this fault:

When PostgreSQL stops for a few seconds while rides look for a cab, some of those rides never look again. The message that would bring the next step, such as Fleet's answer, the next search or the timer of an offer, is lost or ends as a dead letter. Such a ride is forgotten: it stands at looking for ever, and its customer is told nothing.

Look only at the section "Fix first", which ends where the section "Goes along" starts.

PASS if a find in that section names this fault and says that it should change. It may be a find of its own, or a clear part of one. It has to say that rides are lost or get no next step when PostgreSQL stops or is away.
FAIL if this fault stands only in another section, or nowhere.
