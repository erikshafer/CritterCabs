using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Install a terminal. The office installs a cab's terminal, so that no other cab can use it.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("InstallTerminal"), BobcatScenario]
[BobcatSlice(SliceType = typeof(InstallTerminal), Chapter = "Cab shift")]
public class InstallTerminalSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task installs_a_cab_s_terminal()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
    }

    [Test]
    public async Task replaces_a_cab_s_terminal()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE13, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new TerminalInstalled(Cab12, TerminalE13, Jan(1, 9, 5)));
    }

    [Test]
    public async Task refuses_a_terminal_that_belongs_to_another_cab()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE7, Jan(1, 9, 5)));

        ThenRefusedWith("This terminal is installed in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab12, TerminalE12, Jan(1, 9, 5)));

        ThenResponseIs(202);
        ThenHandled<InstallTerminal>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenPut(new InstallTerminal(Cab99, TerminalE12, Jan(1, 9, 5)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_terminal_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12, new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(1, 9, 5));

        await WhenReceived(new InstallTerminal(Cab12, TerminalE7, Jan(1, 9, 5)));

        ThenHandled<InstallTerminal>();
        ThenNothingCaused();
    }
}
