# Spike 7 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Read what the measures rest on in Wolverine's source at `V7.4.3`: how the shim of a server stream is generated, `StreamAsync`, `Executor` and `TracingExecutor`, how an actor's handler is called, and how the host stops.
3. Build the small Fleet in `spikes/07-a-stream-from-an-actor/`: the cab, the `.proto` contract, the shapes Told, Look and Bell, and the fourth that sends the screen as it stands.
4. Build the measuring program: the terminals, the relay, and the starts, stops and kills of the copies. Get one kill and one clean stop right by hand, and check their lines against the cab's own event stream before trusting any other.
5. Add the measures one by one, each run by itself with `only`. Look closer at whatever is empty, waits or won't stop.
6. Find how many databases this PC carries side by side without making the milliseconds worse.
7. Review the running programs with the JasperFx AI skills whose names or descriptions cover Wolverine's gRPC, its actors or more than one node, and log each run. Commit the programs.
8. Run the whole matrix with the one command, and keep that run's output.
9. Look on Wolverine's `main` and in its issues and pull requests for each find, and draft what is new with a small repro. Open nothing.
10. Write `FINDINGS.md`, bring the two records up to date, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About an hour and a half. Box 1's pass 7, spike 5, is the last like pass: it took about 45 minutes, 9 of them for its measured run. This one has two more measures, a relay and terminals to write, and a whole run of up to 15 minutes.
- **Compute:** Two or three whole runs on Erik's PC, with 32 logical processors, each with one PostgreSQL container and a database with two copies for each run, and some twenty smaller runs while building.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read, one merge verdict, and a verdict on each drafted issue.
- **Context and tokens:** One long session, which may be summarized once on the way.
- **The record:** This report, two programs with their contract, a findings note, one to three repros, two edited records, and one pull request.
- **Scope:** The paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
