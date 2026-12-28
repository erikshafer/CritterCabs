# Spike 8 — report

## Plan

1. Commit this plan and the projected spend, before any other work.
2. Read what the measures rest on: how Grpc.Net.Client 2.76.0 makes its connections, its balancing and its hedging, and how `AddWolverineGrpcClient` puts a client together at `V7.4.3`.
3. Build the small Fleet and the measuring program in `spikes/08-leave-a-hung-copy/`: the relay, the three hangs, and the ways. Try first whether `NtSuspendProcess` makes a copy stand still on Windows, and whether the system still takes connections for it, since the trial ran on Linux.
4. Get one case of measure 1 right by hand, and check its lines against what the copies wrote down, before trusting any other.
5. Add measures 1, 2 and 3 one by one, each run by itself with `only`. Look closer at whatever surprises, above all at the cases in which the likely winner does harm.
6. Make the throwaway copy of `src/` outside the repo, write the patches, and get one run of the company right by hand. Take each company's PostgreSQL container from `aspire describe`, and the leader from the slots.
7. Choose the two ways for measure 4 from measures 1 and 2. Add measures 4 and 5.
8. Review the running programs with the JasperFx AI skills that fit, and log each run. Commit the programs.
9. Run the whole matrix with the one command, and keep that run's output.
10. Look on Wolverine's `main` and in its issues and pull requests for each find, and draft what is new with a small repro. Open nothing.
11. Write `FINDINGS.md`, bring the two records up to date, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About two hours. Spike 7 is the last like pass: it took about 50 minutes, 8.6 of them for its measured run. This one has a whole company to start and to stop, on a throwaway copy, and a run of up to 25 minutes that may be needed twice.
- **Compute:** Two whole runs on Erik's PC, with 32 logical processors, and some twenty smaller ones while building. A company is a PostgreSQL container and six processes, and several may run side by side.
- **Erik's attention:** None until the pull request, since Docker is running. Then one read, one merge verdict, and a verdict on each drafted issue.
- **Context and tokens:** One long session, which may be summarized once or twice on the way.
- **The record:** This report, two programs with their contract, the patches for the company, a findings note, up to two repros, two edited records, and one pull request.
- **Scope:** The paths that check 1 lists, and nothing else.
- **Account usage:** One session, no subagents.
