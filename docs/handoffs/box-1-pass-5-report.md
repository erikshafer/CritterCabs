# Report: box 1 · pass 5

## Plan

1. Read what the specs rest on in the sources at the pinned versions: WolverineFx.Bobcat's steps, the typed client, and Alba's host.
2. Write four projects in `spikes/04-two-hosts-by-grpc/`: the contracts, the caller with the cab, the other service, and the specs. Get measure 1 through in shape A, then in shape B, with neither service's own files changed for a shape.
3. Add one group of specs for each of measures 2 to 7, and read every line that surprises against the source before it is written down.
4. Review the running specs with the JasperFx AI skills on Erik's PC that cover them, and log what they find.
5. Make the final run, then measure 8's 23 runs, and write `FINDINGS.md` from them, with any JasperFx finding as a drafted issue and a small repro.
6. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** Two to three hours. Pass 4 took about one, with one host for each spec and no gRPC.
- **Compute:** Forty to sixty runs of the specs on Erik's PC, 23 of them for measure 8, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding. Docker Desktop is already running.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note and a repro or two, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
