using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Enter a zone. The cab says which zone it has driven into.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("EnterZone"), BobcatScenario]
[BobcatSlice(SliceType = typeof(EnterZone), Chapter = "Cab shift")]
public class EnterZoneSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task records_a_new_zone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
    }

    [Test]
    public async Task ignores_an_older_position()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 6, 30));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_position_after_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 5));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Station", Jan(4, 18, 5)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_position_from_an_earlier_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
        GivenTheTimeIs(Jan(5, 6, 10));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Station", Jan(5, 6, 10)));

        ThenResponseIs(202);
        ThenHandled<EnterZone>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab99, Shift1, "Station", Jan(4, 6, 20)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Moon", Jan(4, 6, 20)));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_shift_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift2, "Station", Jan(4, 6, 20)));

        ThenRefusedWith("Cab 12 has no such shift");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_time_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 20));

        await WhenPosted(new EnterZone(Cab12, Shift1, "Old Town", Jan(4, 9, 20)));

        ThenRefusedWith("The sent time is more than 5 minutes ahead");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
