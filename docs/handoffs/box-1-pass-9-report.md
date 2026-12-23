# Box 1 · pass 9 — report

## Plan

1. Place Appendix A and check its hash.
2. Run the control: spikes 1 and 4 as they stand, once each, and keep their lines.
3. Read what the measures rest on in Wolverine's source at `V7.4.1`: how a proto stub's service is generated, how a `.proto` client is registered and what its interceptors read, and how the default serializer treats a generated class.
4. Copy spike 4's four projects to `spikes/06-proto-contracts/`, move their contracts to a `.proto` file, and get spike 4's specs to run with nothing else changed. Then add the call into the cab, by Hand over and by Send.
5. Add the specs for measures 3 to 6 and 8, and read every line that surprises against the source before it is written down. Measures 1 and 9 are commands. The way of compiling the `.proto` file that the specs do not use is tried in a copy outside the repo.
6. Review the running code with `wolverine-integrations-grpc` and the other JasperFx AI skills that fit, and log what they find.
7. Make the final run, then measure 10's six runs, and compare every line with the control's.
8. Search JasperFx/wolverine for each finding, and draft the ones that are new, each with a repro that needs no database.
9. Write `FINDINGS.md`, run the checks, finish the report and open the pull request.

## Projected spend

- **Wall-clock:** About two hours. Pass 5, the last like it, took about one, 36 minutes of it for 23 repeated runs. This pass has six repeated runs and more to measure.
- **Compute:** Some 30 runs of the specs on Erik's PC, each with its own `postgres:19.0` container, and one run each of spikes 1 and 4.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One long session.
- **The record:** This report, the spike's folder with its findings note and two to four repros, one pin, and one pull request.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
