# Report: box 1 · pass 4

## Plan

1. Move the TUnit pin with Appendix A's file, and check its hash.
2. Write one TUnit project: the cab actor on Marten, a host for shape A and one for shape B, the clock that shape B moves, and one group of specs for each measure. Build until every measure prints.
3. Where neither clock handles the reminder inside its step, look for shape C, with pinned packages only.
4. Review the running specs with the JasperFx AI skills on Erik's PC that cover them, and log what they find.
5. Make the final run, then measure 8's 25 runs, and write `FINDINGS.md` from them, with any JasperFx finding as a drafted issue and a small repro.
6. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** 60 to 90 minutes.
- **Compute:** Forty to sixty runs of the specs on Erik's PC, 25 of them for measure 8, each with its own `postgres:19.0` container.
- **Erik's attention:** None until the Finding.
- **Context and tokens:** One session.
- **The record:** The spike's folder with its findings note, the TUnit pin, and this report.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
