# Spike 3: Bobcat specifies an actor

*Measured on 2026-12-22 (US Central) on Erik's PC, with WolverineFx 7.3.0, Marten 10.5.0, Bobcat 1.5.2, TUnit 1.95.9, SDK 11.0.101 and `postgres:19.0`. The cab is an `EventSourcedActor`, and each host is one node with its own schemas.*

## Question

Can Bobcat's steps specify an event-sourced actor, with given events, when a message, then events, and a reminder that fires when time passes?

## Built

One TUnit project of 84 specs, on `WolverineSpec` and `[BobcatScenario]`. The Then steps say what CritterCabs would want to write, so a spec that fails is a measurement.

- **A, Bobcat's clock.** The host calls `ShareClock()`, and `WhenTimePasses` moves the time.
- **B, the host's own clock.** The host registers its own `TimeProvider` with a public `Advance(TimeSpan)`. The act is a `WhenTracked` step that calls it.
- **C** was not built. The handoff allows it only if neither A nor B handles the reminder inside its step, and B does.

Every spec has a host of its own, and all hosts share one PostgreSQL container. The pairs of measure 7 share a host, since that is what they measure. The specs that move or read Bobcat's clock run one at a time. *Measured* says why.

Run it from the repo root, with Docker running. It takes about 55 seconds:

```sh
dotnet test --project spikes/03-bobcat-specs-an-actor
```

`-p:SharedHost=true` puts all specs of one clock on one host. `BOBCAT_SPEC_CONSOLE_FILE=<file>` writes the rendered specifications to a file. The repro is `repro/reminders.cs`.

**How a spec knew.** In shape B the act waits until Wolverine has handled the reminder's message (`WaitForExecutionOf`). "Not handled" has nothing to wait for, so there the act stays open for 2.5 seconds of real time. That is more than two of the slot's polls, which come once a second. In both shapes "handled in the step" is read from the act's own tracked session, and the event from the cab's stream.

**One thing the specs work around.** Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong. In the first trial TUnit said 2 of 2 passed, while Bobcat's own report said FAILED. The specs' base class has an `[After(Test)]` hook that throws what Bobcat gathered. Without it all 84 specs would be green.

## Measured

**In short.** Every repeat of a measure agreed with the others, apart from the times.

| No. | Measure | Shape | Result |
|---|---|---|---|
| 1 | A cab on shift accepts a ride | A | The act waits for the cab's mailbox, also when an earlier message holds it for 500 ms. `ThenEvents` shows exactly the one event, and the event names the driver from the given shift |
| 1 | A cab with no events starts its shift | A | `ThenEvents` shows exactly the one event |
| 2 | A cab off shift refuses a ride | A | `ThenRefusedWith` and `ThenNoEvents` pass. Tried once, and the message ends in `wolverine_dead_letters` |
| 3 | Boarding is told to dispatch | A | `ThenEvents` and `ThenMessageSent` pass |
| 4 | A one-time reminder is set | A | **No step shows it.** `ThenMessageScheduled` fails. `IActorRegistry` has the reminder, with its name and due time |
| 5 | The deadline passes | A | **Not handled in the step.** The slot's own poll fires it afterwards, within 2.5 seconds |
| 5 | The deadline passes | B | Handled in the step. `ThenHandled` and `ThenEvents` pass |
| 5 | One second short of the deadline | A, B | Nothing is handled |
| 6 | Every minute, for 3.5 minutes | A | **None in the step.** One afterwards |
| 6 | Every minute, for 3.5 minutes | B | **One, not three.** A slot does not make up for the ones it missed |
| 6 | The same, a minute at a time | B | Three. Added by the pass |
| 6 | The shift given as an event | A | **The recurring reminder does not exist.** Wolverine sets it only when a message starts the actor. Added by the pass |
| 7 | One spec after another | A, B | See below |

**Measure 7, one spec after another on one host.** The first spec leaves a cab with a 15-minute deadline. The second gives its cab a shift, offers a ride, and lets 16 minutes pass. Each pair uses a random `Guid`, printed in its lines.

| The second spec's cab | Sees the first's events | In memory when it began | Has the first's reminder | First's reminder in the second's step |
|---|---|---|---|---|
| Same id | Yes, 2 | Yes | Yes | A: no, but just after it. **B: yes** |
| Same id, after `ResetAsync` | No | The registry no longer has the cab, so it cannot say | The registry has none, **but the slot still fires it** | A: no, but just after it. **B: yes** |
| New id | No | No | No, the first cab keeps it | A: no, but just after it. **B: yes, for the first cab** |

In all three the ride was accepted on the second spec's given shift, so old state in memory was not used. The second specs of shape B fail their `ThenNotHandled` step because of the first's reminder. Those of shape A pass, and the reminder fires after the step has ended. Shape B was added to this measure by the pass.

**Measure 8, the whole run again.** After the first full run, the whole run was repeated 20 times in a row with TUnit's default parallelism, and then 5 times one at a time (`-- --maximum-parallel-tests 1`). In all 25 runs, every spec that passed on the first run passed again, and the same 21 failed. The 84 lines were the same too, apart from the times and the cabs' ids. A parallel run took 51 to 63 seconds with its container, and a run one at a time 122 to 125 seconds.

**Why each spec has its own host.** The same specs were run with `-p:SharedHost=true`:

| Run | Specs that share a host and pass with their own | Of those, failed |
|---|---|---|
| In parallel, 3 runs | 36 | 25, in each run |
| One at a time, 1 run | 36 | 5, all in shape B |

- **In parallel**, Wolverine has one active tracked session for each host, so specs that act at the same time take each other's messages. An act then reports no events and no error.
- **One at a time**, a reminder that an earlier spec left is due when a later spec moves the clock. In an earlier trial, the wait for `PickupOverdue` in shape B was satisfied by another cab's, and the step ended before its own cab's was handled.
- **A host for each spec is not enough in shape A.** Bobcat's clock is one for the whole process. In a trial with a host for each spec and no `[NotInParallel]`, a reminder fired a second short of its deadline, because a spec on another host had moved the clock.

**Measure 9, what Bobcat renders.** A specification for each spec, with the same text wherever it is written. `dotnet test` does not show it for a spec that passes. It is in the test's own output, in TUnit's JSON report under `TestResults/`, in the file that `BOBCAT_SPEC_CONSOLE_FILE` names, and as JSON in the folder that `BOBCAT_RESULTS` names. A failed spec also lists the message activity of its acts. This is measure 5's, in shape B, from the first full run:

```text
  a pickup is missed when its deadline passes (repeat: 1) OK
  ────────────────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded ShiftStarted(CabId: #Cab, Driver: "Ann") (9ms)
    ✓ When  HeadToPickup(CabId: #Cab, Ride: "R1", WithinMinutes: 15) is received (91ms)
    ✓ And   16 minutes pass (866ms)
    ✓ Then  PickupOverdue is handled
        ✓ handled: yes
    ✓ And   PickupMissed is emitted
╭───┬──────────────┬─────────────────────────┬─────────╮
│ # │ event        │ values                  │ Verdict │
├───┼──────────────┼─────────────────────────┼─────────┤
│ 1 │ PickupMissed │ CabId: #Cab, Ride: "R1" │   OK    │
╰───┴──────────────┴─────────────────────────┴─────────╯

  Succeeded with Rights: 6, Wrongs: 0, Errors: 0
  Duration: 970ms (steps 966ms)
```

And measure 1's:

```text
  a cab on shift accepts a ride (repeat: 1) OK
  ───────────────────────────────────────────────────
    ✓ Given the Cab stream has already recorded ShiftStarted(CabId: #Cab, Driver: "Ann") (12ms)
    ✓ When  OfferRide(CabId: #Cab, Ride: "R1") is received (559ms)
    ✓ Then  RideAccepted is emitted (1ms)
╭───┬──────────────┬────────────────────────────────────────┬─────────╮
│ # │ event        │ values                                 │ Verdict │
├───┼──────────────┼────────────────────────────────────────┼─────────┤
│ 1 │ RideAccepted │ CabId: #Cab, Ride: "R1", Driver: "Ann" │   OK    │
╰───┴──────────────┴────────────────────────────────────────┴─────────╯

  Succeeded with Rights: 4, Wrongs: 0, Errors: 0
  Duration: 578ms (steps 572ms)
```

**The specs**, as TUnit reported them, the same in all 27 runs: 84 specs, 63 passed, 21 failed and none skipped.

Failed, 21:

- `NewIdB`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `OwnClock`, `a_cab_checks_in_every_minute`: 3
- `SameIdAfterResetB`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `SameIdB`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `SharedClock`, `a_cab_checks_in_every_minute`: 3
- `SharedClock`, `a_pickup_is_missed_when_its_deadline_passes`: 3
- `Shift`, `a_pickup_has_a_deadline`: 3

Passed, 63:

- `NewIdA`, `a_cab_heads_to_a_pickup`: 3
- `NewIdA`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `NewIdB`, `a_cab_heads_to_a_pickup`: 3
- `OwnClock`, `a_cab_checks_in_minute_by_minute`: 3
- `OwnClock`, `a_pickup_is_missed_when_its_deadline_passes`: 3
- `OwnClock`, `a_pickup_is_not_missed_a_second_before_its_deadline`: 3
- `SameIdA`, `a_cab_heads_to_a_pickup`: 3
- `SameIdA`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `SameIdAfterResetA`, `a_cab_heads_to_a_pickup`: 3
- `SameIdAfterResetA`, `then_a_cab_accepts_a_ride_and_time_passes`: 3
- `SameIdAfterResetB`, `a_cab_heads_to_a_pickup`: 3
- `SameIdB`, `a_cab_heads_to_a_pickup`: 3
- `SharedClock`, `a_cab_given_on_shift_has_no_check_in`: 3
- `SharedClock`, `a_pickup_is_not_missed_a_second_before_its_deadline`: 3
- `Shift`, `a_boarding_is_told_to_dispatch`: 3
- `Shift`, `a_busy_cab_accepts_a_ride_once_it_is_free`: 3
- `Shift`, `a_cab_off_shift_refuses_a_ride`: 3
- `Shift`, `a_cab_on_shift_accepts_a_ride`: 3
- `Shift`, `a_cab_starts_its_shift`: 3
- `Shift`, `a_cab_with_no_events_refuses_a_ride`: 3
- `Shift`, `a_pickup_has_a_deadline_in_the_registry`: 3

Skipped: none. The number is the spec's repeats. The classes of measure 7 end in the repeat's number, such as `SameIdA1`.

**Every line** of the last run, as number, shape, repeat and what was measured. The first repeats of a measure include warming up, and the hosts start in parallel.

```text
1 | A | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 125 ms
1 | A | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 73 ms
1 | A | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); ThenEvents passes; ran on local://global-cabs; 285 ms
1 | A, mailbox busy for 500 ms | 1 | the act appended RideAccepted(Ride: R1, Driver: Ann); 619 ms
1 | A, mailbox busy for 500 ms | 2 | the act appended RideAccepted(Ride: R1, Driver: Ann); 649 ms
1 | A, mailbox busy for 500 ms | 3 | the act appended RideAccepted(Ride: R1, Driver: Ann); 673 ms
1 | A, no events | 1 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
1 | A, no events | 2 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
1 | A, no events | 3 | the act appended ShiftStarted(Driver: Ann); ThenEvents passes
2 | A | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 510 ms
2 | A | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 71 ms
2 | A | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 311 ms
2 | A, no events | 1 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 92 ms
2 | A, no events | 2 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 183 ms
2 | A, no events | 3 | the act saw CabNotOnShiftException; ThenRefusedWith passes; ThenNoEvents passes; tried 1 time(s); ThenDeadLettered passes; rows in wolverine_dead_letters 1; 259 ms
3 | A | 1 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
3 | A | 2 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
3 | A | 3 | the act appended PassengerBoarded(Ride: R1) and sent TellDispatch(Ride: R1); ThenEvents passes; ThenMessageSent passes; ThenHandled passes
4 | A | 1 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
4 | A | 2 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
4 | A | 3 | ThenMessageScheduled fails; ThenMessageSent fails; ThenHandled fails; ThenNoMessageScheduled passes; the registry has: pickup-deadline, once, due in 15.0 min; the cab is Active, in memory: True
4 | A, a step of the spike's own | 1 | the spec reads the reminder from IActorRegistry, and passes
4 | A, a step of the spike's own | 2 | the spec reads the reminder from IActorRegistry, and passes
4 | A, a step of the spike's own | 3 | the spec reads the reminder from IActorRegistry, and passes
5 | A | 1 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
5 | A | 2 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
5 | A | 3 | handled in the step 0; ThenHandled fails; ThenEvents fails; PickupMissed in the stream: 0 when the step ended, 1 within 2.5 s more
5 | A, a second short | 1 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A, a second short | 2 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | A, a second short | 3 | handled in the step 0; PickupMissed in the stream within 2.5 s more: 0
5 | B | 1 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
5 | B | 2 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
5 | B | 3 | handled in the step 1; ThenHandled passes; ThenEvents passes; PickupMissed in the stream when the step ended: 1
5 | B, a second short | 1 | handled in the step 0; PickupMissed in the stream: 0
5 | B, a second short | 2 | handled in the step 0; PickupMissed in the stream: 0
5 | B, a second short | 3 | handled in the step 0; PickupMissed in the stream: 0
6 | A | 1 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
6 | A | 2 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
6 | A | 3 | handled in the step 0; CheckedIn in the stream: 0 when the step ended, 1 after 2.5 s more
6 | A, the shift given as an event | 1 | after a message to the cab, the registry has: none
6 | A, the shift given as an event | 2 | after a message to the cab, the registry has: none
6 | A, the shift given as an event | 3 | after a message to the cab, the registry has: none
6 | B | 1 | handled in the step 1; CheckedIn in the stream: 1
6 | B | 2 | handled in the step 1; CheckedIn in the stream: 1
6 | B | 3 | handled in the step 1; CheckedIn in the stream: 1
6 | B, a minute at a time | 1 | handled in the step 3; CheckedIn in the stream: 3
6 | B, a minute at a time | 2 | handled in the step 3; CheckedIn in the stream: 3
6 | B, a minute at a time | 3 | handled in the step 3; CheckedIn in the stream: 3
7 | A, new id, first spec | 1 | cab fcfdf453 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, first spec | 2 | cab 7da3df48 is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, first spec | 3 | cab 45ce030d is left with 2 event(s), 1 reminder(s), in memory
7 | A, new id, second spec | 1 | cab 5d7606e0 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab fcfdf453's stream within 2.5 s more: 1
7 | A, new id, second spec | 2 | cab 029328d6 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 7da3df48's stream within 2.5 s more: 1
7 | A, new id, second spec | 3 | cab b967e43f begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 45ce030d's stream within 2.5 s more: 1
7 | A, same id after ResetAsync, first spec | 1 | cab 4dc53f6d is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, first spec | 2 | cab 3f5e4846 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, first spec | 3 | cab c68f616a is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id after ResetAsync, second spec | 1 | cab 4dc53f6d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 4dc53f6d's stream within 2.5 s more: 1
7 | A, same id after ResetAsync, second spec | 2 | cab 3f5e4846 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 3f5e4846's stream within 2.5 s more: 1
7 | A, same id after ResetAsync, second spec | 3 | cab c68f616a begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab c68f616a's stream within 2.5 s more: 1
7 | A, same id, first spec | 1 | cab ca450f44 is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, first spec | 2 | cab af105edd is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, first spec | 3 | cab 80d19d4e is left with 2 event(s), 1 reminder(s), in memory
7 | A, same id, second spec | 1 | cab ca450f44 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab ca450f44's stream within 2.5 s more: 1
7 | A, same id, second spec | 2 | cab af105edd begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab af105edd's stream within 2.5 s more: 1
7 | A, same id, second spec | 3 | cab 80d19d4e begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 0 time(s), PickupMissed in cab 80d19d4e's stream within 2.5 s more: 1
7 | B, new id, first spec | 1 | cab 2609d8d3 is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, first spec | 2 | cab 2db6c647 is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, first spec | 3 | cab 7539de2b is left with 2 event(s), 1 reminder(s), in memory
7 | B, new id, second spec | 1 | cab fd62a9ba begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 2609d8d3's stream within 2.5 s more: 1
7 | B, new id, second spec | 2 | cab 4c64b90e begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 2db6c647's stream within 2.5 s more: 1
7 | B, new id, second spec | 3 | cab 651e5de1 begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 7539de2b's stream within 2.5 s more: 1
7 | B, same id after ResetAsync, first spec | 1 | cab 73265a0d is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id after ResetAsync, first spec | 2 | cab 229b711c is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id after ResetAsync, first spec | 3 | cab be20b22d is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id after ResetAsync, second spec | 1 | cab 73265a0d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 73265a0d's stream within 2.5 s more: 1
7 | B, same id after ResetAsync, second spec | 2 | cab 229b711c begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 229b711c's stream within 2.5 s more: 1
7 | B, same id after ResetAsync, second spec | 3 | cab be20b22d begins with 0 event(s), 0 reminder(s), not in the registry; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab be20b22d's stream within 2.5 s more: 1
7 | B, same id, first spec | 1 | cab 16c84bb3 is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, first spec | 2 | cab e45560c1 is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, first spec | 3 | cab fdb984eb is left with 2 event(s), 1 reminder(s), in memory
7 | B, same id, second spec | 1 | cab 16c84bb3 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab 16c84bb3's stream within 2.5 s more: 1
7 | B, same id, second spec | 2 | cab e45560c1 begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab e45560c1's stream within 2.5 s more: 1
7 | B, same id, second spec | 3 | cab fdb984eb begins with 2 event(s), 1 reminder(s), in memory; given Ben, the ride is accepted by Ben; 16 minutes pass: the first's reminder is handled in the step 1 time(s), PickupMissed in cab fdb984eb's stream within 2.5 s more: 1
```

## Finding

- **Given events: yes, for what the events carry.** `GivenEvents` puts the cab on shift, and the cab decides on it. It does not set reminders. A deadline or a recurring reminder exists only if a message set it, so a spec about time begins with a When.
- **When a message: yes.** `WhenReceived` goes through the cab's mailbox and waits for it, and a refusal is seen as the domain exception.
- **Then events: yes.** `ThenEvents` shows exactly what the cab appended, and cascaded messages have their own step. No step shows that a reminder was set. A spec can read it from `IActorRegistry`, in a step of our own.
- **A reminder that fires when time passes: yes in shape B, no in shape A.** The measurements support a clock of the host's own, moved inside a `WhenTracked` step. `WhenTimePasses` with `ShareClock()` ends before the reminder is handled.

**To stay apart from the specs before it, a spec of the cab needs a host of its own.** A new cab id is not enough and `ResetAsync` is not enough, because the slot still holds the earlier spec's reminders and fires them when the clock moves. With a host for each spec and shape B, the specs can run in parallel. The hosts can share one PostgreSQL container, each with its own schemas.

## For the model

- A slice about time takes two steps: a When that sets the deadline, and a When in which time passes. Its Given is events only.
- The specs' host takes its `TimeProvider` from a clock with `Advance`, and the cab's handlers ask for `TimeProvider`.
- The specs need three things of our own: a step in which time passes and that waits for a named message, a step that reads a reminder from the registry, and the `[After(Test)]` hook until Bobcat.TUnit is fixed.
- A spec that says "nothing happens before the deadline" costs about 2.5 seconds of real time, unless `ReminderPollingTime` is set lower on the specs' host. That option was read, and not tried.
- To specify a recurring reminder, move the clock one interval at a time.

## For JasperFx

Drafted, and none of them opened. A search of the open and closed issues on 2026-12-22 found none of the three. The first two are shown by `repro/reminders.cs`, which printed the same on three runs:

```text
1. ShareClock: the reminder was handled inside WhenTimePasses: False
   The clock itself: the reminder was handled inside WhenTimePasses: True
2. After ResetAsync the registry has 0 reminders, and 1 was handled when it came due
```

### 1. JasperFx/wolverine: `WhenTimePasses` does not play an actor's reminders on a host that calls `ShareClock()`

> With WolverineFx.Bobcat 7.3.0 and Bobcat 1.5.2, a host that calls `services.ShareClock()` and an actor with a reminder due in 15 minutes, `await WhenTimePasses(16.Minutes())` returns before the reminder is handled. `ThenHandled<T>()` and `ThenEvents(...)` fail. The slot's own poll then fires the reminder, up to a second later and outside the act.
>
> The cause looks like the check in `TrackedSession` that plays reminders only when `DurabilitySettings.Clock` is the same object as the session's clock. `ShareClock()` registers an `AmbientClockTimeProvider`, and `WhenTimePasses` passes the `ControllableTimeProvider` that it reads. They tell the same time, and are two objects. When the host registers that `ControllableTimeProvider` itself, the reminder plays inside the step.
>
> Expected: `WhenTimePasses` plays the reminders on a host set up the way the Bobcat guide says. Repro attached, part 1.

### 2. JasperFx/wolverine: after `ResetAsync()` a slot still fires the reminders it holds in memory

> `WolverineSpec.ResetAsync()` clears the event stores and calls `Admin.ClearAllAsync()`, which deletes the rows of the actor registry and of its reminders. The slots of the running host keep their reminders in memory (`ActorSlotReminders`). After a reset `IActorRegistry.RemindersAsync` returns nothing, and yet the reminder is delivered when it comes due. If the next specification uses the same actor id, that actor handles a reminder nobody set.
>
> Expected: a reset also empties the slots of reminders and of actors in memory, or the documentation says that it does not. Repro attached, part 2.

### 3. JasperFx/bobcat: Bobcat.TUnit reports a specification with wrongs as passed

> `BobcatScenarioAttribute.OnTestEnd` closes the scenario and uses only `ScenarioClose.SkipReason`. It drops `ScenarioClose.Rethrow`, which holds the gathered wrongs, so TUnit reports the test as passed and `dotnet test` exits 0. Bobcat's own report for the same test says FAILED. Seen with Bobcat.TUnit 1.5.2 on TUnit 1.95.9.

Erik's repro for it is <https://github.com/erikshafer/bobcat-tunit-false-green-and-readmodel-wait-repro>. Run on this pass's versions from a copy, its `src/FalseGreen` still shows it: `two_plus_two_is_five` passed.

### A gap, and lines in the documentation

- **No Then step for a reminder.** WolverineFx.Bobcat has no step that says a reminder was set, and its guide does not mention actors. `ThenMessageScheduled` does not see one, and `ThenNoMessageScheduled` passes beside one. This could be a fourth issue.
- **Wolverine, `docs/guide/durability/actors.md`, lines 608 and 609** at `V7.3.0`: "Actor housekeeping stays on the real clock". The source at 7.3.0 judges idle time and the registry's times on the application's clock (GH-6821). Read, and not measured.
- **Wolverine, `docs/guide/testing-with-bobcat.md`, lines 69 to 71**: "the adapter fails the test once at the end". Not on TUnit.
- **The same guide, lines 302 and 303**: an application that uses `ShareClock()` sees the time that `WhenTimePasses` moves. That holds, but its actors' reminders are not played in the step.
- **The same guide, line 1423**: "For real parallelism, use `WolverineScenario`". Specs in parallel on one host lost each other's messages here, so that needs a host for each spec that runs at the same time.
- **`docs/research/wolverine-7-actors-sagas-grpc.md`** is not contradicted. Its line 57 says that Bobcat has `WhenTimePasses`, and that needs the limit above. Its line 61 asks if WolverineFx.Bobcat has steps for actors. It has none.

## Posts

None yet.
