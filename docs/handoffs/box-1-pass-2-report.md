# Box 1 · pass 2 — report

## Plan

1. Commit this plan and the projected spend, on `box-1/pass-2-grpc-into-an-actor`, cut from `19a5a86`.
2. Place Appendix A as `Directory.Packages.props` with the handoff's `awk` command, and compare its hash.
3. Build the spike in `spikes/01-grpc-into-an-actor/`: one program that starts PostgreSQL 19.0, one host with the cab actor and the three gRPC shapes, and a real client over HTTP/2. For measure 8, the same program runs as a child process that can be killed.
4. Try each measurement alone until the trace shows what it is meant to show. Then review the code with the two skills the handoff names, changing no file for them.
5. Run the whole program from start to finish, and copy its lines into `FINDINGS.md`. Record the code Wolverine generates for shape A's shim.
6. Write the Finding from the lines, and draft an issue for any bug or gap. Open nothing.
7. Change the one row in `docs/state.md`, run the "Done when" checks, finish this report, push and open the pull request. Do not merge.

## Projected spend

- **Wall-clock:** 30 to 45 minutes. Pass 1 took about 2 minutes, and is not a like pass: it wrote no code.
- **Compute:** Ten to twenty builds and runs of one small program, with one PostgreSQL container for each run. The final run should take about a minute.
- **Erik's attention:** None during the pass, unless it stops. Then one read of the Finding, and one ruling on the merge.
- **Context and tokens:** One session, shared with the drafting of spike 2's handoff. Wolverine's source is the long read.
- **The record:** One spike folder, one pins file, one row on the state page, one report, one branch, one pull request.
- **Scope:** The handoff's question and its eight measures; nothing under `src/` or `tests/`.
- **Account usage:** One session on the Claude plan; no subagents.
