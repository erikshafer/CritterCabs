using System.Collections.Concurrent;
using Bobcat;
using Bobcat.TUnit;
using JasperFx.Core;

// TUnit wants [InheritsTests] on the two classes below that only choose the clock. Their own subclasses have it
#pragma warning disable TUnit0030

namespace Spike03;

// Measure 7. The first spec leaves a cab with a deadline. The second runs on the same host, with the same cab's id or a new
// one. A host for each repeat, so that a repeat does not meet the one before it
public abstract class OneAfterAnother(CabHost app, string shape, bool sameId, bool reset, int repeat) : CabSpec(app)
{
    private static readonly ConcurrentDictionary<CabHost, Guid> _first = new();

    protected abstract Task PassAsync(TimeSpan time);

    [Test]
    public async Task a_cab_heads_to_a_pickup()
    {
        var cab = _first[Cabs] = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));
        ThenEvents(new HeadedToPickup(cab, "R1"));
        Line(7, shape + ", first spec", repeat, $"cab {Short(cab)} is left with {await StateAsync(cab)}");
    }

    [Test, DependsOn(nameof(a_cab_heads_to_a_pickup))]
    public async Task then_a_cab_accepts_a_ride_and_time_passes()
    {
        var first = _first[Cabs];
        var cab = sameId ? first : Guid.NewGuid();
        if (reset) await ResetAsync();
        var before = $"cab {Short(cab)} begins with {await StateAsync(cab)}";

        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ben"));
        await WhenReceived(new OfferRide(cab, "R2"));
        ThenEvents(new RideAccepted(cab, "R2", "Ben"));
        var driver = LastAct.NewEvents.Select(x => x.Data).OfType<RideAccepted>().Select(x => x.Driver).SingleOrDefault() ?? "nobody";

        await PassAsync(16.Minutes());
        ThenNotHandled<PickupOverdue>();
        ThenNoEvents();
        var fired = LastAct.Session?.Executed.Envelopes().Count(x => x.Message is PickupOverdue) ?? 0;
        Line(7, shape + ", second spec", repeat, $"{before}; given Ben, the ride is accepted by {driver}; 16 minutes pass: "
            + $"the first's reminder is handled in the step {fired} time(s), PickupMissed in cab {Short(first)}'s stream within 2.5 s more: {await MissedWithinTwoPollsAsync(first)}");
    }

    private static string Short(Guid id) => id.ToString()[^8..];

    private async Task<string> StateAsync(Guid id) =>
        $"{(await StreamAsync(id)).Length} event(s), {(await Registry.RemindersAsync(Uri(id))).Count} reminder(s), {await InMemoryAsync(id)}";
}

public abstract class OnTheSharedClock(SharedClockHost app, string shape, bool sameId, bool reset, int repeat) : OneAfterAnother(app, shape, sameId, reset, repeat)
{
    protected override Task PassAsync(TimeSpan time) => WhenTimePasses(time);
}

public abstract class OnTheHostsClock(OwnClockHost app, string shape, bool sameId, bool reset, int repeat) : OneAfterAnother(app, shape, sameId, reset, repeat)
{
    protected override Task PassAsync(TimeSpan time) => WhenTracked("time passes", async () =>
    {
        app.Clock.Advance(time);
        await Task.Delay(TwoPolls);
    });
}

// A class for each pair on the shared clock, in a fixed order: another pair in between would move the clock for this one too
[BobcatFeature("Same cab id, shared clock, 1"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 1)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdA1(SharedClockHost app) : OnTheSharedClock(app, "A, same id", true, false, 1);

[BobcatFeature("Same cab id, shared clock, 2"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 2)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdA2(SharedClockHost app) : OnTheSharedClock(app, "A, same id", true, false, 2);

[BobcatFeature("Same cab id, shared clock, 3"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 3)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdA3(SharedClockHost app) : OnTheSharedClock(app, "A, same id", true, false, 3);

[BobcatFeature("Same cab id after a reset, shared clock, 1"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 4)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetA1(SharedClockHost app) : OnTheSharedClock(app, "A, same id after ResetAsync", true, true, 1);

[BobcatFeature("Same cab id after a reset, shared clock, 2"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 5)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetA2(SharedClockHost app) : OnTheSharedClock(app, "A, same id after ResetAsync", true, true, 2);

[BobcatFeature("Same cab id after a reset, shared clock, 3"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 6)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetA3(SharedClockHost app) : OnTheSharedClock(app, "A, same id after ResetAsync", true, true, 3);

[BobcatFeature("New cab id, shared clock, 1"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 7)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class NewIdA1(SharedClockHost app) : OnTheSharedClock(app, "A, new id", false, false, 1);

[BobcatFeature("New cab id, shared clock, 2"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 8)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class NewIdA2(SharedClockHost app) : OnTheSharedClock(app, "A, new id", false, false, 2);

[BobcatFeature("New cab id, shared clock, 3"), BobcatScenario, InheritsTests, NotInParallel(SharedClockKey, Order = 9)]
[ClassDataSource<SharedClockHost>(Shared = SharedType.PerClass)]
public class NewIdA3(SharedClockHost app) : OnTheSharedClock(app, "A, new id", false, false, 3);

[BobcatFeature("Same cab id, host's clock, 1"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdB1(OwnClockHost app) : OnTheHostsClock(app, "B, same id", true, false, 1);

[BobcatFeature("Same cab id, host's clock, 2"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdB2(OwnClockHost app) : OnTheHostsClock(app, "B, same id", true, false, 2);

[BobcatFeature("Same cab id, host's clock, 3"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdB3(OwnClockHost app) : OnTheHostsClock(app, "B, same id", true, false, 3);

[BobcatFeature("Same cab id after a reset, host's clock, 1"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetB1(OwnClockHost app) : OnTheHostsClock(app, "B, same id after ResetAsync", true, true, 1);

[BobcatFeature("Same cab id after a reset, host's clock, 2"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetB2(OwnClockHost app) : OnTheHostsClock(app, "B, same id after ResetAsync", true, true, 2);

[BobcatFeature("Same cab id after a reset, host's clock, 3"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class SameIdAfterResetB3(OwnClockHost app) : OnTheHostsClock(app, "B, same id after ResetAsync", true, true, 3);

[BobcatFeature("New cab id, host's clock, 1"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class NewIdB1(OwnClockHost app) : OnTheHostsClock(app, "B, new id", false, false, 1);

[BobcatFeature("New cab id, host's clock, 2"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class NewIdB2(OwnClockHost app) : OnTheHostsClock(app, "B, new id", false, false, 2);

[BobcatFeature("New cab id, host's clock, 3"), BobcatScenario, InheritsTests]
[ClassDataSource<OwnClockHost>(Shared = SharedType.PerClass)]
public class NewIdB3(OwnClockHost app) : OnTheHostsClock(app, "B, new id", false, false, 3);
