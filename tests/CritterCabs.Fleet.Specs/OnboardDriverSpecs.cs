using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Onboard a driver. The office onboards a driver, by number and with no name.
[BobcatFeature("OnboardDriver"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(OnboardDriver), Chapter = "Cab shift")]
public class OnboardDriverSpecs
{
    [Test]
    public void onboards_a_driver()
    {
        // Given nothing
        // When OnboardDriver: driver 4, sent Jan 1, 09:00
        // Then DriverOnboarded: driver 4, Jan 1, 09:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_number_that_is_in_use()
    {
        // Given DriverOnboarded: driver 4, Jan 1, 09:00
        // When OnboardDriver: driver 4, sent Jan 1, 09:00
        // Then it is refused: "There is already a driver 4"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
