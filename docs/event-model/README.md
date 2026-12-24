# The Event Model

The model is drawn on a canvas outside the repo, the Claude whiteboard [CritterCabs event model](https://claude.ai/artifact/M5jFknoCoTkZE9gdpsUcgj). The canvas is the source. This folder holds the board file written from it, one for each chapter.

| Chapter | Board file | Slices | Specs |
|---|---|---|---|
| 1, a cab's shift | [`chapter-1.json`](chapter-1.json) | Commission a cab, Onboard a driver, Install a terminal, Start a shift, Enter a zone, See the cabs on shift, End a shift | 45 |

## The import

The board file is in the EM Spec JSON format, which carries the type of each field. This turns it into C#, in a folder `Features/CabShift` under `<folder>`:

```sh
critterstack import-event-model docs/event-model/chapter-1.json --model Fleet --namespace CritterCabs.Fleet --aggregate StartShift=Cab InstallTerminal=Cab --starts-stream CommissionCab=Cab OnboardDriver=Driver --out <folder>
```

It was tried on 2026-12-23 with critterstack 1.0.0. It gave seven slices and 42 specs, and the C# compiled against Marten 10.6.0. It printed one line to check, `inferred: TerminalInstalled is on the same stream as CabCommissioned`, and that guess is right. The C# is in `src/CritterCabs.Fleet/Features/CabShift/` since box 1's pass 10, and is edited by hand from then on.

- `--model` has to be the service's name, so that the model joins what Wolverine works out from the code.
- Each command, event and view has an `id`, and each line of a spec names it as `linkedId`. Without them the import drops a command's route.
- The events a view reads are listed in the view's own slice. Without them the import says that the view reads none.
- **Finding, not filed.** A spec that expects nothing to be recorded comes through with no outcome and no callout, though JasperFx has `SpecificationOutcomeDescriptor.NothingEmitted()`, and Bobcat's import writes it for two other formats. Eleven specs are like this, and each says so in its note. Pass 10 added the outcome to ten of them, and the eleventh was written with it.

## For the handoffs

What the modelling settled or found that a spec does not show:

- **Which slice is first.** Start a shift, with the cab, its terminal and the driver given as events. It shows the cost of a slice better than Commission a cab does.
- **Nothing recorded.** A spec that expects this also states that the cab handled the message. Without that it would pass when the message never arrived. In spike 4, `ThenHandled<T>(by)` failed for an invoked message, while `ThenHandled<T>()` passed.
- **Ended shifts.** The cab has to remember the ids of the shifts it has ended, to tell a shift that is over from one it never had.
- **Numbers in use, as built.** Commission a cab is the example, and Onboard a driver is built the same way. The endpoint writes `CabCommissioned` itself, and does not send it to the cab's mailbox, so that it can refuse in the same call. It looks for the number first. A unique index on the cab's inline snapshot stops the second of two at the same instant, and the endpoint's `OnCommitFailed` answers that one with the same 409. Both refusals give the id of the cab or driver that has the number, so an office that never got the answer to its first call sends it again. With two copies of Fleet on one database, one number sent 16 times at the same instant saved one cab in each of 25 rounds, and one driver in each of 25 more. A spec shows the second of two with `WhileActingOn`, which saves another call's event between the look and the save. The index alone would do, but each save it stops costs three errors in the log and an empty event in the store.
- **Terminals, as built.** Install a terminal follows Start a shift: the endpoint checks and answers 202, and the cab records. Two installs of one terminal at the same instant can both pass that check. A unique index on the terminal in the cab's inline snapshot then stops the second, after its call was answered. The cab's own `OnCommitFailed` takes that refusal, so the cab ignores the install, and no message is set aside as failed. With two copies of Fleet on one database, one terminal sent to two cabs at the same instant was saved for one of them in each of 25 rounds, and each of the other cabs took a new terminal afterwards. `OnCommitFailed` on the cab runs for any of its messages, so it can't name one, and a later unique index on the cab would be ignored in the same way.
- **Positions, as built.** Enter a zone follows Start a shift: the endpoint checks and answers 202, and the cab records. The cab keeps the sent time of its shift's newest position, which the start sets first, and ignores a position that is no newer. With two copies of Fleet on one database, eight positions of one cab were sent at the same instant in a mixed order, for each of 25 cabs. Each cab ended on the newest, and none went back. A newer position in the same zone is recorded too, or an older one that comes after it would be taken for a move.
- **A position right after its start.** The endpoint refuses it with "Cab 12 has no such shift" until the cab has recorded the start. With one copy of Fleet that took up to 0.14 seconds. With two it took up to 5, since a copy looks into its queue for the other's messages every 5 seconds, and up to 54 after one of the two was killed. The sender sends it again. That never helps when the cab ignored the start, as it does the second of two at the same instant: both are answered 202, and one of the two shifts stays unknown. To let such a position through to the cab is no way round: messages from two copies can overtake each other, and 10 of 50 first positions got ahead of their start and were lost.
- **A late repeat of an install.** Installs are not put in order by sent time. When an old terminal's `InstallTerminal` arrives again after the terminal was replaced, the old one is the cab's terminal once more, and the office has to install the new one again.
- **The gap at the check.** Two starts can both pass while the first waits for its cab. On one node that is milliseconds. Spike 5 measured about 5 seconds between two nodes on an ordinary day, and 71 after a kill.
- **Reminders.** They are set when a shift starts and cancelled when it ends, never declared with `[ActorReminder]`, which is written only when an actor is created.
- **A slice on the cab, as built.** Start a shift is the example. The endpoint checks the command against what is saved, and answers a refusal in the same call. Otherwise it sends the command to the cab, which decides for itself what to record, and answers 202.
- **What a spec sees.** `ThenEvents` sees only what the endpoint recorded itself, and fails for what the cab records after it. `ThenEventsOn<Cab>(id, ...)` sees that, and `ThenNothingCaused()` says that nothing was recorded or sent. Each spec sets the clock with `GivenTheTimeIs`, since a sent time is checked against it.
- **`scaffold` is not used for the cab.** On WolverineFx 7.4.2 it writes an endpoint that appends to the cab's stream beside its mailbox.
