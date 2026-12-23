# State

*Rewritten in place. Kept to one page.*

## Box

Box 1: seven sessions, one spent. Deliverable: chapter 1's first slice built, with its specs green.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, the spikes folder, and an empty solution that builds. Done 2026-12-18.
2. The five spikes in `spikes/README.md`, each with its findings note. Spikes 1 to 4 are done, the fourth on 2026-12-22. The repo moved to WolverineFx 7.4.1 the same day, and spike 3 was run again on it. Spike 5 is next, from its handoff, `docs/handoffs/box-1-pass-7.md`.
3. Charter ruled on cards.
4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending.
5. Its first slice built from a frozen handoff, with its specs green.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-18 | The pass 1 handoff, pass 1 and the PR 1 merge: good state 1 |

## Open items

| Item | Trigger |
|---|---|
| The charter list: the services and their names, how the cab actor is stored, the company's name, the stage names, v1's exit and scope, proto-first or code-first contracts, which canvas, whether the board goes through the `critterstack` import and Wolverine's `write-specs` and `scaffold`, when Aspire and CritterWatch come in, where a pass's "Verified" comes from, which skills come in, CI | The charter session |
| Packages not yet pinned, such as WolverineFx.Postgresql, the gRPC tooling and Aspire. WolverineFx.Http is pinned by spike 5's pass | A spike or a project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0` | Its next release; moving it is a ruled step |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| The experience brief, `docs/brief/crittercab.md` in the CritterCards repo | Carried into `docs/brief/` before the charter session |
| The sessions spent since the first one. The ledger has none after 2026-12-18, and pull requests merged on each day from then to 2026-12-22 | Erik says how to count them |
| TUnit 1.95.10, on NuGet since 2026-12-22. 1.95.9 is pinned | The next pass that moves a pin. Spike 5's adds pins and moves none |
| How a cab's specs are hosted: a host for each spec, in parallel, or, since WolverineFx 7.4.1, one shared host, one spec at a time with a reset before each. And which clock they move: the host's own, or, since 7.4.1, Bobcat's, which only one spec at a time can move. Spike 3's note has the times | The first slice's handoff |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Two issues on Bobcat's `ThenHandled` and a gRPC call, drafted for JasperFx/wolverine in spike 4's note and not opened | Erik says whether to open them |
| A check that the spec names on the canvas match the code, which CritterCards' last retrospective found missing | The first snapshot of the canvas is in the repo |
| Scripts for the NuGet check and the state page, as CritterCards has | Done by hand a third time |
| Confirm that a new thread starts with `AGENTS.md` loaded through `CLAUDE.md`'s import | Pass 2's first message |

## Slice stages

None yet. Stage names are ruled in the charter.

## Pinned list

Empty.
