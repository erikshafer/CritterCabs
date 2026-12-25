using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Start a shift. A driver takes a cab out.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("StartShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(StartShift), Chapter = "Cab shift")]
public class StartShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task starts_a_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task starts_the_next_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(5, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift2, Driver4, TerminalE12, "Harbour", Jan(5, 6, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
    }

    [Test]
    public async Task refuses_a_second_shift_while_one_is_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenContext<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenPosted(new StartShift(Cab12, Shift2, Driver9, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenRefusedWith("Cab 12 is already on shift");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_driver_who_is_on_shift_in_another_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)),
            new ShiftStarted(Cab7, 7, Shift3, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenRefusedWith("Driver 4 is on shift in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_that_belongs_to_another_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE7, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("This terminal is installed in cab 7");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_that_was_replaced()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new TerminalInstalled(Cab12, TerminalE13, Jan(1, 9, 10)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such terminal");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_terminal_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE99, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such terminal");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab99, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_driver_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver99, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenRefusedWith("There is no such driver");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_fleet_does_not_know()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Moon", Jan(4, 6, 0)));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_second_shift_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenContext<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenReceived(new StartShift(Cab12, Shift2, Driver9, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_driver_who_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        await GivenEventsOn<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new TerminalInstalled(Cab7, TerminalE7, Jan(1, 9, 5)),
            new ShiftStarted(Cab7, 7, Shift3, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 7, 0));

        await WhenReceived(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 7, 0)));

        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_not_start_an_ended_shift_again()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 18, 5));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 6, 0)));

        ThenResponseIs(202);
        ThenHandled<StartShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_time_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new TerminalInstalled(Cab12, TerminalE12, Jan(1, 9, 5)));
        await GivenContext<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        await WhenPosted(new StartShift(Cab12, Shift1, Driver4, TerminalE12, "Harbour", Jan(4, 9, 0)));

        ThenRefusedWith("The sent time is more than 5 minutes ahead");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
