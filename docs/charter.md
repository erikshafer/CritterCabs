# Charter

*Ruled on cards on 2026-12-23. Each ruling is in `docs/rulings/box-1.md`, under "The charter". The line on Aspire and CritterWatch was changed on 2026-12-25, as `docs/rulings/box-3.md` says. The line on a terminal's stream came in on 2026-12-27, as `docs/rulings/box-5.md` says, and the line on the simulator on the same day, as `docs/rulings/box-6.md` says. The terminal's line grew by the driver's commands on 2026-12-28, as the same file says.*

## Purpose

A reference project for the JasperFx Critter Stack: one cab company's dispatch system, modelled with Event Modeling and built one slice at a time. The company is called CritterCabs, the same as the repo. It is one company with its own cabs, not a ride-sharing marketplace.

Its focus is Wolverine's actors and Wolverine's gRPC support for calls between services. Its process is documented as it happens, since blog posts, and ideally a talk, will draw on it.

## Scope

- **One shift and one ride, from start to end.** The office commissions a cab, installs its terminal and onboards a driver, and the cab starts a shift. A customer asks for a ride, and a cab is offered it. The cab accepts, declines or lets the offer lapse, or the ride is cancelled. The cab picks the customer up and drops them off, and in time its shift ends.
- **Two services.** Fleet holds the cab, which is an actor. Dispatch holds the ride, which is a saga.
- **Backend only.** The system is reached over HTTP, with no app and no screen built.
- **A cab's terminal can hold a gRPC stream open to Fleet,** which sends its screen whenever it changes. It came in after v1, with box 5. What its driver does can come in over gRPC too, beside HTTP. That came with box 6.
- **A simulator can play the drivers and the customers,** from outside, to show the company at work and to try it out. It is no app and has no screen. It came in with box 6.
- Anything else is out of scope unless a ruling adds it. A parked item is on the cut list with its trigger. Fares and payment are parked there.

## How v1 is built

- Services send each other everything by gRPC. Each carries its own messages on PostgreSQL queues, in its own database. There is no broker.
- The gRPC contracts are `.proto` files, called through typed clients. Wolverine's gRPC message transport is not used, since it is not durable.
- Each cab is stored as a Marten event stream, on PostgreSQL. One stream covers the cab's whole life.
- Every message to a cab carries the time its sender sent it. That time puts positions in order, within one shift, and nothing else: the cab remembers its newest position and ignores one that is no newer. An offer that comes too late, or after the shift ended, is an ordinary case and not an error.
- Aspire and CritterWatch come in with a pass of their own, right after the first slice that uses both services.

## Exit

V1 exits when a shift and a ride run end to end across both services, from the start of the shift to the drop-off, with every slice's specs green. Its cap is four boxes in all, box 1 included. If v1 reaches the cap before its exit, scope is cut and the cap stays.

## Stages

A slice moves through four stages, in this order:

1. **Modelled.** It is on the canvas.
2. **Declared.** It is in code, with its specs pending.
3. **Handed off.** It is in a frozen handoff.
4. **Green.** Its specs pass.

The canvas is a Claude whiteboard. A board file is written from it, which `critterstack import-event-model` turns into C#. Chapter 1 tries this. If it does not work, the chapter is declared by hand.

## Oracle

- Specs written before the code are the measure of a slice.
- A pass's "Verified" comes from commands its handoff names. The report pastes each command's output, and the look-over reruns the commands before it says merge.
- From the pass that adds the first specs, one GitHub Actions workflow builds the solution and runs the specs on each pull request. It does not run the spikes.
