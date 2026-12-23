using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Commission a cab. The office commissions one of the company's cabs.
[BobcatFeature("CommissionCab"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CommissionCab), Chapter = "Cab shift")]
public class CommissionCabSpecs
{
    [Test]
    public void commissions_a_cab()
    {
        // Given nothing
        // When CommissionCab: cab 12, sent Jan 1, 09:00
        // Then CabCommissioned: cab 12, Jan 1, 09:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_number_that_is_in_use()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // When CommissionCab: cab 12, sent Jan 1, 09:00
        // Then it is refused: "There is already a cab 12"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
