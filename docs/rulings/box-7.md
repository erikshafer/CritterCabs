# Rulings of box 7

One entry per ruling, as in `pre-footing.md`.

## The box, and the calls

Ruled on two cards on 2026-12-29:

- A mend for a copy of Fleet that hangs is planned next, beside the posts. That was no yes to build it. (2026-12-29.)
- It is box 7, with two sessions at most and none spare. Its goal: the company goes on when a copy of Fleet hangs. Its exit: a run of the simulator for 10 minutes, in which the copy that hands out the cabs stands still for 25 seconds. No call goes unanswered, its cabs are back within 15 seconds, and every ride ends. A short version of that is a test. The first session is Dispatch's calls, and the second is the leader's lock. The work can stop after the first. The other choices were the calls alone, in one session, and not now. (2026-12-29; the option Claude recommended.)
- How the leader loses its lock is ruled when the second session starts. The draft of the issue on it stays where it is until Erik says otherwise. (2026-12-29.)

Proposed in the handoff, and ruled by its freeze:

- A call from Dispatch to Fleet that has no answer after a second goes out again over a new connection, while the tries before it go on. The first answer counts, and later calls take its connection. It is the way called Beside in spike 8. (Pass 1, 2026-12-29.)
- What goes out again has a limit: 20 tries at once, and then 2 a second. Spike 8 did not have it. (Pass 1, 2026-12-29.)
- A call that fails is not sent again here. Dispatch's own rules for a failed call stay as they are. (Pass 1, 2026-12-29.)
- It is a handler of our own, and not gRPC's hedging. (Pass 1, 2026-12-29.)
- Only Dispatch's calls to Fleet use it, since Dispatch runs in one copy. Whoever calls `AddCallsTo` says whether the other service runs in several. (Pass 1, 2026-12-29.)
- The Event Model doesn't change. Plain tests hold the rules. (Pass 1, 2026-12-29.)
- The box's own test, a whole company whose leader stands still, comes with the second session. (Pass 1, 2026-12-29.)
- No pin moves, and none comes in. (Pass 1, 2026-12-29.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-29.)

Proposed in the revised handoff of the first session, and ruled by its freeze:

- The first run stopped on Windows, where a refused connection takes 2 seconds to come back, and one test took for granted that it comes at once. Only the tests change, and the handler stays as it was frozen. (Pass 1, revised, 2026-12-29.)
- A try that fails doesn't end a call while another try is open, also when nobody listens. In the company as the AppHost starts it, a call with no copy of Fleet running fails after 5 seconds, as before. Only on Windows and without Aspire's proxy does it take longer than it did. The other choice was that a refusal ends the call. That fails calls which another try would have had answered. (Pass 1, revised, 2026-12-29.)
- The run that stopped and the revised one are one session of the two. (Pass 1, revised, 2026-12-29.)
- The report of the run that stopped is kept in the repo as it was written, and its pull request, 101, is closed without a merge. (Pass 1, revised, 2026-12-29.)
