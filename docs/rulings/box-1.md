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

## The GitHub page

- CritterCabs is licensed MIT, as CritterCards is, with the same copyright line. (2026-12-19; Erik's own.)
- The repo's description, website, topics and settings follow CritterCards': merges are squash only and the wiki is off. (2026-12-19; the option Claude recommended.)
