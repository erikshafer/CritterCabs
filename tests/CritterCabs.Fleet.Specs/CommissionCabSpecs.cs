using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Commission a cab. The office commissions one of the company's cabs.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CommissionCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CommissionCab), Chapter = "Cab shift")]
public class CommissionCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task commissions_a_cab()
    {
        GivenTheTimeIs(Jan(1, 9, 0));

        // Fleet makes the cab's id, and answers with it
        var cabId = await WhenPosted<Guid>(new CommissionCab(12, Jan(1, 9, 0)));

        ThenResponseIs(201);
        ThenEventsOn<Cab>(cabId, new CabCommissioned(cabId, 12, Jan(1, 9, 0)));
    }

    [Test]
    public async Task refuses_a_number_that_is_in_use()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 0));

        await WhenPosted(new CommissionCab(12, Jan(1, 9, 0)));

        ThenRefusedWith("There is already a cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
    }
}
