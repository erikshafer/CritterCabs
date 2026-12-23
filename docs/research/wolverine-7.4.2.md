# The move to WolverineFx 7.4.2 and Marten 10.7.0

*Measured on 2026-12-23 (US Central) in a cloud container on Linux with four cores, with SDK 11.0.101 and `postgres:19.0`. Nothing was run on Erik's PC. The spikes' own notes keep their measurements as they were.*

## What changed for CritterCabs

- **Wolverine 7.4.2** is small. Of what it changes, only one point touches how this repo uses it: messages that a "before" method returns beside a stop are no longer lost when something else reads another value of the same return ([#6907](https://github.com/JasperFx/wolverine/issues/6907)). It needs Marten 10.7.0 or later.
- **Marten 10.7.0** stamps an event with the right instant when the database session is not on UTC ([#6418](https://github.com/JasperFx/marten/issues/6418)). It can also write an aggregate's JSON by its natural key. The function that appends events changes, so a database made on 10.6.0 needs its schema applied again.

## The spikes on the new versions

| Spike | Result |
|---|---|
| 1 | Every outcome as in its note, with 7.3.0's two fixes |
| 2 | Every outcome as in its note, with 7.3.0's changes. Measure 7 ran out of retries in the full run, as it had in this container before, and matched with `-- only 7` |
| 3 | 66 pass and 18 fail, as on 7.4.1 |
| 4 | 126 pass and the same 21 fail as on 7.4.1, run beside it |
| 5 | Nothing lost and nothing saved twice, as in its note. The times are of the same size, on a slower machine. Messages came late in more runs than on Erik's PC, and about as often as with 7.4.1 in this container |
| 6 | 195 pass and the same 21 fail as on 7.4.1, run beside it. Its code is in a pull request that is not merged yet |

The repros of the spikes print what their notes give for the newest version each names. So the Wolverine issues drafted there and not opened still hold. CritterWatch did not move and was not looked at again.

Two more checks. Chapter 1's code builds with no warning, and its specs give 1 passed and 42 skipped, as before. The two unique indexes in `docs/event-model/README.md`, on Marten alone, refuse the second cab and the second terminal in each of 25 rounds, as on 10.6.0.

**One case that spike 5's note does not show.** On Wolverine's own timings, a killed node can hold about 50 messages that it had taken in and not yet handled. They come back after everything else, by up to 753 places. It was seen in 2 of 3 kills of a node that is not the leader on 7.4.2, and in 1 of 3 on 7.4.1. The container is slow, so the cab had handled nothing yet when its node was killed. It is the second cause named in the note's issue 2.

## Two findings in Wolverine

Both are the same on 7.4.1, so neither came with this move. A search of JasperFx/wolverine's issues on 2026-12-23 found neither. Both are drafted, each with a small repro, and not opened.

1. **An instance `Validate` on an event-sourced saga or actor runs after the handler and the commit.** `Before` and `Authorize` go by the same rule. Told to stop, it stops nothing. On a message that starts the saga, the caller gets a `NullReferenceException` with the start already saved. A static `Validate` runs first, as it should.
2. **Messages that a middleware's `Before` returns are lost when the middleware also has a `Finally`,** whether it stops the handler or not.

**For the first slice.** The cab ignores a second start that gets past the endpoint's check. Until the first finding is fixed, that check belongs inside the cab's handler, and not in a `Validate` on the cab.
