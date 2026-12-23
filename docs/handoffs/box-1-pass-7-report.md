# Report: box 1 · pass 7

## Plan

1. Move the pins by placing Appendix A, and check each pin on NuGet.
2. Build three programs in `spikes/05-a-node-stops/`: `Cab`, the cab service that runs as a node; `Console`, the CritterWatch console; and `Run`, which starts the others as processes, stops or kills them, and prints the measures' lines.
3. Get one clean stop and one kill right by hand, and check each measure's line against the rows in the database before trusting it.
4. Measure how many databases the PC carries side by side: compare the control's silence with one database and with many, and take a number at which it does not change.
5. Review the programs with the JasperFx AI skills that cover actors, more than one node, PostgreSQL queues or CritterWatch, and log each run.
6. Run all seven measures from start to finish with the one command, and keep that run's output.
7. Open CritterWatch's pages in a browser in one clean stop and one kill, before the stop, while the cab is silent and after it has moved, and keep up to eight pictures.
8. Look closer at whatever is late, run twice or shown wrong, and read Wolverine's source at `V7.4.1` for why. Search both trackers before drafting anything for JasperFx.
9. Write `FINDINGS.md`, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About five hours. One whole run is to take under 30 minutes, and I expect to need three or four, with the smaller ones that find the programs' mistakes.
- **Compute:** Some 100 stops of a node, each with two or three processes, on one PostgreSQL container with a database for each run. Erik's PC has 32 logical processors.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One long session. The most of it goes to the programs and to reading what late messages did.
- **The record:** This report, three small programs, a findings note, up to eight pictures, and drafts for JasperFx if there is something to draft.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
