using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// See the cabs on shift. The office sees every cab at work now.
[BobcatFeature("CabOnShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CabOnShift), Chapter = "Cab shift")]
public class CabOnShiftSpecs
{
    [Test]
    public void lists_each_cab_on_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Station, Jan 4, 06:00
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00
        // And CabOnShift: cab 7, shift 3, driver 9, Station, since Jan 4, 06:00
        // And no other row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_the_newest_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        // Then CabOnShift: cab 12, shift 1, driver 4, Old Town, since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_whose_shift_ended()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // Then CabOnShift has no row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
