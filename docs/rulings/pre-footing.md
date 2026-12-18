# Rulings before the footing

One entry per ruling: what was ruled, when, and whether it was the option Claude recommended. Later rulings go in one file for each box, `box-1.md` first.

## The project

- CritterCabs is the second project of Erik's Critter refresh. It starts from the kit that CritterCards settled, and hardens it. (The refresh, 2026-12-06; Erik's own.)
- It is modelled with Event Modeling as if new. The archives are reference: they answer questions that come up while modelling, and nothing is copied from them or rebuilt to match them. (The refresh, 2026-12-06; Erik's own.)
- Specs written before the code are the measure of a slice. (The refresh, 2026-12-06; Erik's own.)
- The repo and the solution are named CritterCabs. The archive keeps the name CritterCab. (Pre-footing, 2026-12-18; the option Claude suggested.)
- CritterCabs is one cab company with its own cabs, not a ride-sharing marketplace. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Its focus is Wolverine's actors and Wolverine's gRPC support for calls between services. Azure Service Bus and Kafka may still be used later, and are not the focus. Wolverine 7's long-running workflow features are explored. Event Modeling and Bobcat are requirements. (Pre-footing, 2026-12-18; Erik's own.)
- In v1 the cab is an actor and the ride is a saga. (Pre-footing, 2026-12-18; the option Claude recommended.)
- V1 uses gRPC between services and PostgreSQL queues only, with no broker. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Spikes run before modelling. (Pre-footing, 2026-12-18; proposed by Claude, Erik's yes.)
- CritterCabs runs on PostgreSQL 19. Erik asked for a version that Azure provides, since he would like to deploy there at some point; 19 was in preview on Azure that day. (Pre-footing, 2026-12-18; the option Claude recommended.)
- Blog posts, as a series and some on their own, and ideally a user group or conference talk, will draw on this repo, so its process and its phases are documented as they happen. The posts are published on AppendOnly.net, from that site's own repo. (Pre-footing, 2026-12-18; Erik's own.)
- Erik is open to issues and pull requests on JasperFx's projects for what CritterCabs finds. Each is opened on his yes. (Pre-footing, 2026-12-18; Erik's own, except the yes before opening, which Claude proposed with the Project's Instructions.)

## Carried from CritterCards

- The coordinator runs the whole loop: it runs `git` and `gh`, and writes code or starts the implementing thread itself. Erik pastes nothing into a terminal. (Ruled for CritterCards, 2026-12-06; Erik's own.)
- Erik's EDD reference, version 0.4, governs skills. Every skill brought into the repo is triaged and has model invocation disabled before any EC is written for it. (Ruled for CritterCards, 2026-12-07; Claude's proposed amendment, Erik's yes.)
- Scripts are single-file C# by default, with Python on a named reason, and no packages unless needed and asked for first. (Ruled for CritterCards, 2026-12-07; Erik's own.)
- A frozen handoff is Erik's yes for commits and pushes on its own pass's branch. Merging still needs a yes that names the pull request. (Ruled for CritterCards, 2026-12-07; the option Claude recommended.)
- The rules live in `AGENTS.md`, and `CLAUDE.md` is one line that imports it. (Ruled for CritterCards, 2026-12-07; Erik's own.)
- Alba is pinned at the latest stable 9.x, and Bobcat at the latest stable 1.x. (Ruled for CritterCards, 2026-12-06 and 2026-12-07.)
- WolverineFx and its packages, Marten and CritterWatch follow the newest version on NuGet. Moving any pin stays a ruled step. (Ruled for CritterCards, 2026-12-08 and after.)
- No session of box 1 is spent before the footing pass is looked over. (Ruled for CritterCards, 2026-12-07; the option Claude recommended.)

## Proposed in the footing handoff, and ruled by its freeze

- Box 1 is seven sessions, with the five good states on the state page. (Footing, 2026-12-18.)
- The footing pass runs on Erik's PC. (Footing, 2026-12-18.)
- The pins start at CritterCards' own at its `v2.1.0`, with WolverineFx.Actors and WolverineFx.Grpc added at WolverineFx's version. (Footing, 2026-12-18.)
- Rulings are kept in `docs/rulings/`, one file for each box, not in one file. (Footing, 2026-12-18.)
- Spikes are kept, under `spikes/`, outside the solution, each with a findings note. (Footing, 2026-12-18.)
- There is no `docs/constraints.md`. CritterCards' was never written; the process rules are in `AGENTS.md`. (Footing, 2026-12-18.)
