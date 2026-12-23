# Report: box 1 · pass 6

## Plan

1. Move the pins by placing Appendix A, and check each pin on NuGet.
2. Add the two switches to spike 3's project, `ResetFirst` and `ClockInParallel`, check that without them the project runs as before, and commit them before measuring.
3. Review the switches and the layouts with the two JasperFx AI skills the handoff names, and log what they find.
4. Run the seven layouts for their 23 runs, and the repro once. Keep every run's output outside the repo, and compare its lines and its failed specs with those of layout 1's last run by script, not by eye.
5. Read every line that differs, and look for a spec that passes beside a line that shows another spec's reminder.
6. Place Appendices B and C, if no measurement makes a sentence in them untrue, and update `FINDINGS.md`.
7. Run the checks, write the report and open the pull request.

## Projected spend

- **Wall-clock:** About an hour and a half. The 23 runs take about 25 minutes of it by the trial's times, and Erik's PC is faster than the trial's container.
- **Compute:** 23 measured runs of the specs and one of the repro, on Erik's PC, each with its own `postgres:19.0` container. A few more to try the switches.
- **Erik's attention:** None until the pull request. Docker Desktop is already running.
- **Context and tokens:** One session.
- **The record:** This report, a few lines in spike 3's project, a paragraph and some corrections in its findings note, and the three appendices.
- **Scope:** What the handoff names, and nothing else.
- **Account usage:** One session, no subagents.
