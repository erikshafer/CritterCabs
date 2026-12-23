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

## Proposed in spike 6's handoff, and ruled by its freeze

- Grpc.Tools is pinned at 2.86.0, the newest on NuGet, since a `.proto` file needs it to become C#. No pin moves. Google.Protobuf and the Grpc.Net packages stay at the versions WolverineFx.Grpc brings with it, and are not pinned. (Spike 6, 2026-12-23.)
- Spike 6 compares `.proto` contracts with spikes 1 and 4, run again as they stand on the same pins. It does not repeat spike 1's kills, since Wolverine generates the same line of code for both kinds of contract. (Spike 6, 2026-12-23.)
- Spike 6's pass uses the JasperFx AI skill `wolverine-integrations-grpc`, and picks any others from those listed on Erik's PC that cover `.proto` contracts, message serialization or tests over more than one host, and logs them by name. (Spike 6, 2026-12-23.)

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

## The charter

Ruled on cards on 2026-12-23, and written into `docs/charter.md`:

- V1 has two services, Dispatch and Fleet. Fleet holds the cab, the actor, and Dispatch holds the ride, the saga, so every offer of a ride crosses gRPC into an actor. (Charter, 2026-12-23; the option Claude recommended.)
- V1's scope is a shift and a ride, from the start of the shift to the drop-off, with offers that are declined, lapse or are cancelled. It exits when that runs end to end across both services, with every slice's specs green. It is backend only, reached over HTTP. Anything else is parked with a trigger. The cap on boxes is ruled when box 1 closes. (Charter, 2026-12-23; the option Claude recommended.)
- Each cab is stored as a Marten event stream. Whether a stream covers one shift or the cab's whole life is left for the modelling session. (Charter, 2026-12-23; the option Claude recommended.)
- The gRPC contracts are `.proto` files. They are called through typed clients, not Wolverine's gRPC message transport, which lost the cab's message in all 10 kills of spike 2. (Charter, 2026-12-23; not the option Claude recommended, which was C# interfaces.)
- A small sixth spike measures `.proto` contracts before the first slice that uses gRPC, while chapter 1 is modelled and built. This narrows the ruling that spikes run before modelling, for this spike alone. (Charter, 2026-12-23; the option Claude recommended.)
- Every message to a cab carries the time its sender sent it. The cab remembers the newest it has seen and ignores an older position. An offer that comes too late, or after the shift ended, is an ordinary case and not an error. (Charter, 2026-12-23; the option Claude recommended.)
- The Event Model is drawn on a Claude whiteboard. A board file is written from it for `critterstack import-event-model`, which is tried on chapter 1. If that fails, the chapter is declared by hand. The specs are written by hand on TUnit, since Wolverine 7.4.1's `write-specs` creates xUnit projects only. (Charter, 2026-12-23; the option Claude recommended.)
- Three rules of CritterCards' charter carry over unchanged: the stages Modelled, Declared, Handed off and Green; "Verified" as the commands a handoff names, with their output pasted in the report and rerun at the look-over; and one GitHub Actions workflow that builds and runs the specs on each pull request, added with the first specs, which does not run the spikes. (Charter, 2026-12-23; the option Claude recommended.)
- Aspire and CritterWatch come in with the first slice that uses both services. (Charter, 2026-12-23; the option Claude recommended.)
- CritterCards' `handoff-lint` comes into this repo before the first slice, in a small pass. A handoff that names it counts as Erik's message naming it. (Charter, 2026-12-23; the option Claude recommended.)
- Box 1's sessions are counted by result. The footing is the first, the five spikes the second and the charter the third, which leaves four. (Charter, 2026-12-23; not the option Claude recommended, which was to count by day.)
- The cab company is called CritterCabs, the same as the repo. (Charter, 2026-12-23; the option Claude recommended.)

Proposed in the charter's pull request, and ruled by its merge:

- Fares and payment are parked on the cut list until a scenario first needs a price on a ride. (Charter, 2026-12-23.)
- Two questions the spikes left open wait for a trigger, on the state page: where a service claims an idempotency key, and which of the measured timings the nodes run on. (Charter, 2026-12-23.)

## Where scripts live

- A script that a skill owns lives in that skill's folder, `.claude/skills/<skill>/scripts/`. `scripts/` is for scripts that no skill owns. `handoff-lint`'s tool, which pass 8 had placed in `scripts/`, moves into its skill's folder. (Pass 8's thread, 2026-12-23; Erik's own.)

## Proposed in the handoff checker's handoff, and ruled by its freeze

- `handoff-lint` comes in as two files, its tool and its `SKILL.md`. Its EC, its eval set and its harness stay in CritterCards. A change to the tool here is first run through that harness. (Pass 8, 2026-12-23.)
- The tool gains one change: a handoff with no appendix needs no awk line, since it places no file. Two of box 1's handoffs, for spikes 2 and 4, have none. (Pass 8, 2026-12-23.)
- From pass 8 on, a handoff ends with the template's report skeleton, as the template asks. The seven that were frozen without it, of passes 2 to 7 and pass 4's revised one, are `handoff-lint`'s known findings, and none of them is edited. (Pass 8, 2026-12-23.)
- The triage of skills is kept in `docs/skills/triage.md`. (Pass 8, 2026-12-23.)
