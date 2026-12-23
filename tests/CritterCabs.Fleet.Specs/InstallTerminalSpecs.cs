using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// Install a terminal. The office installs a cab's terminal, so that no other cab can use it.
[BobcatFeature("InstallTerminal"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(InstallTerminal), Chapter = "Cab shift")]
public class InstallTerminalSpecs
{
    [Test]
    public void installs_a_cab_s_terminal()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // When InstallTerminal: cab 12, terminal e12, sent Jan 1, 09:05
        // Then TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void replaces_a_cab_s_terminal()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e13, sent Jan 1, 09:05
        // Then TerminalInstalled: cab 12, terminal e13, Jan 1, 09:05
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_terminal_that_belongs_to_another_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And TerminalInstalled: cab 7, terminal e7, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e7, sent Jan 1, 09:05
        // Then it is refused: "This terminal is installed in cab 7"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And TerminalInstalled: cab 12, terminal e12, Jan 1, 09:05
        // When InstallTerminal: cab 12, terminal e12, sent Jan 1, 09:05
        // Then the cab handles it, and nothing is recorded
        // And it is not refused
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When InstallTerminal: cab 99, terminal e12, sent Jan 1, 09:05
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
