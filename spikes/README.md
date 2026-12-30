# Spikes

A spike is a small experiment that answers one question by measuring. CritterCabs runs its spikes before it models anything, except the sixth and all that came after it, so that the model and the handoffs rest on what Wolverine does, not on what was read about it. Most are about Wolverine and the other JasperFx products, but none has to be: the ninth measures our own process.

## Rules

- One folder for each spike, `spikes/<number>-<slug>/`, outside the solution. It uses the repo's pins, and a package it first needs is pinned as a ruled step.
- A spike is not product code. Nothing under `src/` or `tests/` references it, and it is never tidied into a slice.
- A spike's handoff gives its question and what must be measured. It does not give the code.
- A spike ends with `FINDINGS.md` in its folder, in the form below. Without one it is not done.
- A spike that shows a bug or a gap in a JasperFx product keeps a repro small enough to attach to an issue.

## The findings note

- **Question:** the one question the spike answers.
- **Built:** what was written, in a few lines, and how to run it.
- **Measured:** the commands that were run and what they printed.
- **Finding:** the answer, in a sentence or two.
- **For the model:** what this changes in how CritterCabs is modelled or built, or "nothing".
- **For JasperFx:** an issue or a pull request, drafted here and linked once Erik has opened it, or "none".
- **Posts:** links to published posts that draw on it, or "none yet".

## Box 1's spikes

What was read before them is in `docs/research/wolverine-7-actors-sagas-grpc.md`.

| No. | Question |
|---|---|
| 1 | When a gRPC unary call carries a message that an actor handles, what does Wolverine's gRPC shim do with it, and what shape lets the call be acknowledged while the message still goes through the actor's mailbox? |
| 2 | How does an actor make a call to another service that survives a failure: a cascaded message, a typed gRPC client and `[Deduplicated]`? And does Wolverine have a gRPC message transport? |
| 3 | Can Bobcat's steps specify an event-sourced actor, with given events, when a message, then events, and a reminder that fires when time passes? |
| 4 | Can two hosts started with Alba in one spec run call each other by gRPC? |
| 5 | With two nodes sharing actor slots on PostgreSQL queues, what happens to a cab actor when its node stops, and what does CritterWatch show? |
| 6 | Do spike 1's call into the cab and spike 4's two services in one spec run still work with `.proto` contracts? It runs before the first slice that uses gRPC. |

## After v1

| No. | Question |
|---|---|
| 7 | Fleet pushes each new offer to a driver's terminal over an open gRPC stream. Does every offer arrive once and in order, also when the copy of Fleet that holds the cab is killed, and how late does it come? |
| 8 | One of Fleet's two copies hangs: its process is there, and it doesn't answer. How can Dispatch's gRPC calls leave it and go to the other copy, how long does that take, and what does it cost when nothing hangs? |
| 9 | Over the work that is merged: where did it wait, which check found which fault, and which work that repeats rests on no skill, no script and no EC? |
| 10 | One cab's code never returns, while its copy of Fleet goes on and says that it is alive. How many such cabs hold up the others, who notices, and what gets a stuck cab going again? |
