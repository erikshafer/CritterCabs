using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Start a shift. A driver takes a cab out.
[BobcatFeature("StartShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(StartShift), Chapter = "Cab shift")]
public class StartShiftSpecs
{
    [Test]
    public void starts_a_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void starts_the_next_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When StartShift: cab 12, shift 2, driver 4, terminal e12, Harbour, sent Jan 5, 06:00
        // Then ShiftStarted: cab 12, shift 2, driver 4, Harbour, Jan 5, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_second_shift_while_one_is_open()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 2, driver 9, terminal e12, Harbour, sent Jan 4, 07:00
        // Then it is refused: "Cab 12 is already on shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_driver_who_is_on_shift_in_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // And ShiftStarted: cab 7, shift 3, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 07:00
        // Then it is refused: "Driver 4 is on shift in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_belongs_to_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // When StartShift: cab 12, shift 1, driver 4, terminal e7, Harbour, sent Jan 4, 06:00
        // Then it is refused: "This terminal is installed in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_was_replaced()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And TerminalInstalled: cab 12, terminal e13, Jan 1, 09:10
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such terminal"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e99, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such terminal"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 99, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_driver_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When StartShift: cab 12, shift 1, driver 99, terminal e12, Harbour, sent Jan 4, 06:00
        // Then it is refused: "There is no such driver"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_zone_fleet_does_not_know()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Moon, sent Jan 4, 06:00
        // Then it is refused: "There is no zone called Moon"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_second_shift_that_got_past_the_check()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift at the cab itself, past the check: cab 12, shift 2, driver 9, terminal e12, Harbour, sent Jan 4, 07:00
        // Then the cab handles it, and nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_not_start_an_ended_shift_again()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 06:00
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_time_too_far_ahead()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And Fleet's clock says Jan 4, 06:00
        // When StartShift: cab 12, shift 1, driver 4, terminal e12, Harbour, sent Jan 4, 09:00
        // Then it is refused: "The sent time is more than 5 minutes ahead"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
