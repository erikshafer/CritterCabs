using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// End a shift. The driver brings the cab back.
[BobcatFeature("EndShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(EndShift), Chapter = "Cab shift")]
public class EndShiftSpecs
{
    [Test]
    public void ends_the_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void lets_the_office_end_a_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // And the office sends it, with the shift id from CabOnShift
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ends_a_shift_whose_last_position_has_a_later_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Station, Jan 4, 18:03
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_shift_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EndShift: cab 12, shift 2, sent Jan 4, 18:00
        // Then it is refused: "Cab 12 has no such shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_the_next_shift_alone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // And ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        // When EndShift: cab 12, shift 1, sent Jan 4, 18:00
        // Then the cab handles it, nothing is recorded, and shift 2 goes on
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When EndShift: cab 99, shift 1, sent Jan 4, 18:00
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
