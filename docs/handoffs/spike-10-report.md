# Spike 10 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Read what the measures rest on at `V7.4.3`: how an actor's mailbox takes a place in its slot, what the token of a handler hangs on, what each call on the registry does, and where a slot is given up. Then the same places on `main`.
3. Build the small Fleet and the measuring program in `spikes/10-a-stuck-cab/`, from what spikes 7 and 8 left: the database for each run, the copies as processes, the watcher of the slots, and the leash that ends them.
4. Get one case of measure 1 right by hand, 49 and 50 Deaf cabs, and check its lines against the events and the inbox before trusting any other.
5. Add measures 2 to 6 one by one, each run by itself with `only`. Follow whatever surprises, above all the ways out that do harm.
6. Make the throwaway copy of `src/` outside the repo, write the patches, and get one run of the company right by hand, with its dashboard and the CritterWatch console looked at. Then add measure 7.
7. Review the running programs with the JasperFx AI skills that fit, and log each run. Commit the programs.
8. Run everything with the one command, and keep that run's output.
9. Pack Wolverine's `main` outside the repo, and run on it measure 1's 50 cabs, and as many Deaf cabs over all slots of one copy as its new limit for a node allows.
10. Look for each find in Wolverine's docs on `main`, its issues and its pull requests, and draft what is new, with a small repro. Tell Erik of each in the thread. Open nothing.
11. Write `FINDINGS.md`, bring the two records up to date, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** Three to four hours. Spike 8 is the last like pass: it took about an hour, 13 minutes of them for its whole run. This one has seven measures against five, many of which have to wait out 60 seconds or 5 minutes, and a whole run of up to 45 minutes that may be needed twice.
- **Compute:** Two whole runs on Erik's PC, with 32 logical processors, and some thirty smaller ones while building. A company is a PostgreSQL container and about seven processes, and several run side by side. One build of Wolverine from source.
- **Erik's attention:** A line in the thread for each find on a JasperFx product. Then one read, one merge verdict, and a verdict on each drafted issue.
- **Context and tokens:** One long session, which may be summarized two or three times on the way.
- **The record:** This report, two programs, the patches for the company, a findings note, two to four repros, two edited records and one pull request.
- **Scope:** The paths that check 1 lists, and nothing else.
- **Account usage:** One session on Erik's Claude plan, no subagents.
