# Report: box 1 · pass 3

## Plan

1. Write the caller, with the cab actor and shapes A to D, and the other service, with one table of the work it does. One project, with each service also able to run in a process of its own.
2. Add the faults: a lost reply, a save that fails once, a service that is down, and kills at a known moment. Build until every measure prints.
3. Review the running code with the two skills the handoff names, and log what they find.
4. Make the final run, and write `FINDINGS.md` from it, with any JasperFx finding as a drafted issue and a small repro.
5. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** 30 to 60 minutes.
- **Compute:** Ten to twenty runs of the program or parts of it on Erik's PC, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
