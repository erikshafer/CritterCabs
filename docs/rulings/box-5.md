# Rulings of box 5

One entry per ruling, as in `pre-footing.md`.

## The box, and the live screen

Ruled on three cards on 2026-12-27:

- The live stream to a driver's terminal is planned now: the change to the model and a handoff. That was no yes to build it. (2026-12-27.)
- It is box 5, with two sessions at most. Its goal: a driver's terminal shows each offer as soon as the cab has it, over an open gRPC stream, also after a copy of Fleet dies. The charter's scope gains one line for it. One session is planned, and the second is for what the reviews find. The box closes with an expert review and a retrospective. (2026-12-27; the option Claude recommended.)
- The screen can still be read over HTTP, at `/cabs/{cabId}/screen`, beside the stream. (2026-12-27; the option Claude recommended.)

Proposed in the handoff, and ruled by its freeze:

- The stream carries the whole screen each time, and not each event. So it needs no place to go on from, and a terminal that was away is never sent what is no longer true. (Pass 1, 2026-12-27.)
- A terminal calls `WatchScreen` in a `.proto` file of its own, `terminal.proto`. The first screen comes at once, and the next whenever the screen differs, also at the second at which an offer's time is over. (Pass 1, 2026-12-27.)
- The cab's own save rings, through PostgreSQL's `NOTIFY`, so a stream hears it in whichever copy of Fleet it is open. A position doesn't ring. Each stream also looks by itself every 5 seconds, since a ring can get lost. (Pass 1, 2026-12-27.)
- A stream reads the saved screen, and never asks the cab. An actor in Wolverine 7.4.3 can't answer with a stream (JasperFx/wolverine issue 7053), and the stream may be open in the other copy. (Pass 1, 2026-12-27.)
- Fleet ends its streams itself when it is told to stop, and sends HTTP/2 pings every 5 seconds, so that a terminal that is gone doesn't keep a stream. (Pass 1, 2026-12-27.)
- Built on WolverineFx 7.4.3 and Marten 10.7.0, with no wait for newer ones. None of the five issues from spike 7 needs a way round it in this code. (Pass 1, 2026-12-27.)
- The canvas and the board file get no slice of their own for it. See the terminal has a new description and four more specs, since a slice of the Event Model is named by its view, and the view is the same. Chapter 2 has 191 specs with them. (Pass 1, 2026-12-27.)
- The test that kills a copy of Fleet has its drivers see only the stream from now on, before the kill and after it. The endpoint stays under test in the other test of a whole shift. (Pass 1, 2026-12-27.)
- The live screen is box 5's first session, by itself. (Pass 1, 2026-12-27.)
- Pass 1 picks its JasperFx AI skills by topic from those listed on Erik's PC, and logs them by name only. (Pass 1, 2026-12-27.)

## Box 5's close

Ruled on a card on 2026-12-27:

- Beside the posts, what runs next is a small program that shows a leader which hangs and keeps its lock, and a draft of an issue for Wolverine. Erik reads the draft before anything is opened. Nothing in this repo changes for it. (Box 5's close, 2026-12-27; the option Claude recommended.)
