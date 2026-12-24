using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Onboard a driver. The office onboards a driver, by number and with no name.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("OnboardDriver"), BobcatScenario]
[BobcatSlice(SliceType = typeof(OnboardDriver), Chapter = "Cab shift")]
public class OnboardDriverSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task onboards_a_driver()
    {
        GivenTheTimeIs(Jan(1, 9, 0));

        // Fleet makes the driver's id, and answers with it
        var driverId = await WhenPosted<Guid>(new OnboardDriver(4, Jan(1, 9, 0)));

        ThenResponseIs(201);
        ThenEventsOn<Driver>(driverId, new DriverOnboarded(driverId, 4, Jan(1, 9, 0)));
    }

    [Test]
    public async Task refuses_a_number_that_is_in_use()
    {
        await GivenEvents<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 0));

        await WhenPosted(new OnboardDriver(4, Jan(1, 9, 0)));

        ThenRefusedWith("There is already a driver 4");
        ThenResponseIs(409);
        await ThenTheRefusalGives("driverId", Driver4);
        ThenNothingCaused();
    }

    // The other call saves its driver after this one has looked for the number, so the unique index refuses this one
    [Test]
    public async Task refuses_the_second_of_two_at_the_same_instant()
    {
        GivenTheTimeIs(Jan(1, 9, 0));
        WhileActingOn<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));

        await WhenPosted(new OnboardDriver(4, Jan(1, 9, 0)));

        ThenRefusedWith("There is already a driver 4");
        ThenResponseIs(409);
        await ThenTheRefusalGives("driverId", Driver4);
        ThenNothingCaused();
    }
}
