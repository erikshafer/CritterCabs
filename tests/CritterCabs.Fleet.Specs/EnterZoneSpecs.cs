using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Enter a zone. The cab says which zone it has driven into.
[BobcatFeature("EnterZone"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(EnterZone), Chapter = "Cab shift")]
public class EnterZoneSpecs
{
    [Test]
    public void records_a_new_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_an_older_position()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Harbour, Jan 4, 06:30
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 06:20
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_position_after_the_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When EnterZone: cab 12, shift 1, Station, sent Jan 4, 18:05
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_position_from_an_earlier_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // And ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        // When EnterZone: cab 12, shift 1, Station, sent Jan 5, 06:10
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When EnterZone: cab 99, shift 1, Station, sent Jan 4, 06:20
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_zone_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 1, Moon, sent Jan 4, 06:20
        // Then it is refused: "There is no zone called Moon"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_shift_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When EnterZone: cab 12, shift 2, Station, sent Jan 4, 06:20
        // Then it is refused: "Cab 12 has no such shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_time_too_far_ahead()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And Fleet's clock says Jan 4, 06:20
        // When EnterZone: cab 12, shift 1, Old Town, sent Jan 4, 09:20
        // Then it is refused: "The sent time is more than 5 minutes ahead"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
