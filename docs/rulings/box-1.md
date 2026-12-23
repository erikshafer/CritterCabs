# Rulings of box 1

One entry per ruling, as in `pre-footing.md`.

## Pass 1's findings

- TUnit stays at 1.95.1 for now, with 1.95.6 on NuGet. It moves, with the other pins, in the handoff that adds the first project that needs it. (Pass 1, 2026-12-18; Erik's own.)

## Proposed in spike 1's handoff, and ruled by its freeze

- WolverineFx.Marten and WolverineFx.RuntimeCompilation are pinned at 7.2.0, the newest on NuGet. (Spike 1, 2026-12-18.)
- The PostgreSQL image is `postgres:19.0`, the newest release of 19 on Docker Hub. Moving it is a ruled step. (Spike 1, 2026-12-18.)
- Spike 1 measures code-first contracts only. Which contract style CritterCabs uses stays with the charter. (Spike 1, 2026-12-18.)

## Proposed in spike 2's handoff, and ruled by its freeze

- Spike 2 measures code-first contracts only, and adds no pin. Whether CritterCabs' services use typed contracts or Wolverine's gRPC message transport stays with the charter. (Spike 2, 2026-12-18.)

## Proposed in spike 3's handoff, and ruled by its freeze

- TUnit moves from 1.95.1 to 1.95.9, the newest on NuGet on 2026-12-20, since spike 3 is the first project that needs it. Every other pin is already the newest, so none moves with it. (Spike 3, 2026-12-20.)
- Spike 3 adds no package. The clock its shape B moves is the spike's own code, not Microsoft.Extensions.TimeProvider.Testing. (Spike 3, 2026-12-20.)
- Spike 3's pass picks its JasperFx AI skills from those listed on Erik's PC that cover Bobcat specs, Wolverine actors, or event-sourced or time-based testing, and logs them by name, since the handoff was drafted where the skills are not. (Spike 3, 2026-12-20.)

## Proposed in spike 4's handoff, and ruled by its freeze

- Spike 4 stays on WolverineFx 7.3.0 and moves no pin, though 7.4.0 is on NuGet. (Spike 4, 2026-12-22.)
- Spike 4 measures code-first contracts only, and adds no package. Its control over a real connection uses what Alba already brings with it. (Spike 4, 2026-12-22.)
- Spike 4's pass picks its JasperFx AI skills from those listed on Erik's PC that cover Alba, gRPC, or tests over more than one host, and logs them by name, since the handoff was drafted where the skills are not. (Spike 4, 2026-12-22.)

## Proposed in spike 5's handoff, and ruled by its freeze

- Five packages are pinned that CritterWatch 2.1.0 brings with it: WolverineFx.AI, WolverineFx.Http, WolverineFx.Http.Marten and WolverineFx.SignalR at 7.4.1, and Marten.PgVector at 10.6.0, the newest on NuGet. Without the pins they would stay at 7.2.0 and 10.3.1, older than the rest. No pin moves. (Spike 5, 2026-12-22.)
- Spike 5 runs CritterWatch in `Development`, without a licence key, and sends its telemetry over PostgreSQL queues, since v1 has no broker. When CritterWatch comes into CritterCabs stays with the charter. (Spike 5, 2026-12-22.)
- Spike 5's pass picks its JasperFx AI skills from those listed on Erik's PC that cover actors, more than one node, PostgreSQL queues or CritterWatch, and logs them by name, since the handoff was drafted where the skills are not. (Spike 5, 2026-12-22.)

## Wolverine 7.3.0

- The six WolverineFx packages move from 7.2.0 to 7.3.0, the newest on NuGet. (2026-12-21; Erik's own.)

Proposed in the upgrade's pull request, and ruled by its merge:

- Marten moves with them, from 10.4.0 to 10.5.0, the newest on NuGet, since WolverineFx.Marten 7.3.0 needs 10.5.0 or later. No other pin moves. (2026-12-21.)
- Spike 3 runs from `docs/handoffs/box-1-pass-4-revised.md`. The first handoff, `box-1-pass-4.md`, was never run, and its appendix would move the pins back to 7.2.0. (2026-12-21.)

## Wolverine 7.4.1

- The six WolverineFx packages move from 7.3.0 to 7.4.1, and Marten from 10.5.0 to 10.6.0, which WolverineFx.Marten 7.4 needs. Spike 3 runs again on them. (2026-12-22; the option Claude recommended.)

Proposed in the handoff, `docs/handoffs/box-1-pass-6.md`, and ruled by its freeze:

- TUnit stays at 1.95.9, with 1.95.10 on NuGet, so that a change in spike 3's results can only come from Wolverine or Marten. (2026-12-22.)
- Spike 3's project gains two switches, for a reset before each spec and for running the specs on Bobcat's clock in parallel. Without them it runs as before. (2026-12-22.)

## The GitHub page

- CritterCabs is licensed MIT, as CritterCards is, with the same copyright line. (2026-12-19; Erik's own.)
- The repo's description, website, topics and settings follow CritterCards': merges are squash only and the wiki is off. (2026-12-19; the option Claude recommended.)
