# State

*Rewritten in place. Kept to one page.*

## Box

No box is open. Box 1 closed on 2026-12-23, with its deliverable met, chapter 1's first slice built with its specs green, and its seven sessions spent. Its retrospective is `docs/retros/box-1.md`.

## Plan: box 1's good states, cut from the bottom

1. Footing: rules file, governing docs, state page, pins, the spikes folder, and an empty solution that builds. Done 2026-12-18.
2. The five spikes in `spikes/README.md`, each with its findings note. Done 2026-12-23, when spike 5's results merged. The repo moved to WolverineFx 7.4.1 on 2026-12-22, and spike 3 was run again on it. It moved to WolverineFx 7.4.2 and Marten 10.7.0 on 2026-12-23.
3. Charter ruled on cards. Done 2026-12-23.
4. Chapter 1, a cab's shift, modelled on a canvas and declared in code, with its specs pending. Modelled 2026-12-23 and declared 2026-12-23, in seven slices with 42 specs.
5. Its first slice built from a frozen handoff, with its specs green. Start a shift, done 2026-12-23.

## Ledger

| Box | Session | Date | Outcome |
|---|---|---|---|
| 1 | 1 | 2026-12-18 | The pass 1 handoff, pass 1 and the PR 1 merge: good state 1 |
| 1 | 2 | 2026-12-18 to 2026-12-23 | The five spikes, with their handoffs, merges and pin moves: good state 2 |
| 1 | 3 | 2026-12-23 | The charter's cards and its pull request: good state 3 |
| 1 | 4 | 2026-12-23 | Chapter 1 modelled, and declared in code with its specs pending: good state 4 |
| 1 | 5 | 2026-12-23 | The first slice, Start a shift, built with its 14 specs green: good state 5 |
| 1 | 6 | 2026-12-23 | The second slice, Commission a cab, built with its 2 specs green |
| 1 | 7 | 2026-12-23 | The third slice, Onboard a driver, built with its 3 specs green |

## Open items

| Item | Trigger |
|---|---|
| Spike 6, `.proto` contracts: a call into the cab through an ordinary handler, and two services in one spec run on `.proto` clients | Before the first slice that uses gRPC, while chapter 1 goes on |
| The cap on boxes, and box 2's goal | Erik's answers on the cards at box 1's close |
| Whether a unique index on a cab's terminal holds in Fleet as it did on Marten alone, and what the cab does when two installs of one terminal clash. The one on its number holds | The handoff for Install a terminal |
| How the office learns the id of a cab or a driver when the answer that carries it is lost. The same number sent again is refused, and no view shows a cab that has never been on shift, or any driver's id | The handoff for Install a terminal, which needs the cab's id |
| How a cab's terminal learns the driver's id, which a start has to name. A driver has a number, and only the answer to the office's call holds the id | The first program that starts a shift, such as a terminal or a simulator |
| An issue on Bobcat's import, which drops the outcome of a spec that expects nothing to be recorded. It is described in `docs/event-model/README.md` and not drafted | Erik says whether to draft it |
| Packages not yet pinned, such as WolverineFx.Postgresql, the gRPC tooling and Aspire. WolverineFx.Http is pinned by spike 5's pass | A spike or a project first needs one; it is pinned at the newest on NuGet, as a ruled step |
| The PostgreSQL image, `postgres:19.0` | Its next release; moving it is a ruled step |
| PostgreSQL 19 on Azure, in preview there on 2026-12-18 | The first Azure deploy: check that 19 is generally available in the region, or rule a move to 18 |
| Where a service claims an idempotency key: in its handler, which spike 2's measurements support, or on the gRPC method with a lease | The first slice in which one service calls the other |
| Which timings the nodes run on. Spike 5's measurements support the short ones for a cab whose handlers make no calls | The first run with two nodes of a service |
| Two issues found on the move to WolverineFx 7.4.2, drafted for JasperFx/wolverine and not opened. The first bears on the cab: its own check of a message belongs in its handler, not in an instance `Validate`. See `docs/research/wolverine-7.4.2.md` | Erik says whether to open them |
| How Fleet runs by itself. It needs a connection string named Fleet. In Production it stops at start, since Wolverine looks there for code that `codegen write` has written ahead | Fleet first runs outside its specs, as with Aspire |
| The `[After(Test)]` hook that fails a spec whose steps found a wrong | A Bobcat.TUnit release that fixes [JasperFx/bobcat#991](https://github.com/JasperFx/bobcat/issues/991) |
| Two issues on Bobcat's `ThenHandled` and a gRPC call, drafted for JasperFx/wolverine in spike 4's note and not opened | Erik says whether to open them |
| A check that the spec names on the canvas match the board file. The audit in Fleet's specs compares the model with the code, and nothing compares the canvas with either | Chapter 2's board file is written |
| Scripts for the NuGet check and the state page, as CritterCards has | Done by hand a third time |
| Confirm that a new thread starts with `AGENTS.md` loaded through `CLAUDE.md`'s import | Pass 2's first message |

## Slice stages

The four stages are in `docs/charter.md`. The slices are in chapter order, not the order they are built in.

| Chapter | Slice | Stage |
|---|---|---|
| 1, a cab's shift | Commission a cab | Green |
| 1, a cab's shift | Onboard a driver | Green |
| 1, a cab's shift | Install a terminal | Declared |
| 1, a cab's shift | Start a shift | Green |
| 1, a cab's shift | Enter a zone | Declared |
| 1, a cab's shift | See the cabs on shift | Declared |
| 1, a cab's shift | End a shift | Declared |

## Pinned list

Empty.
