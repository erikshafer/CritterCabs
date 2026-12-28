using Bobcat;
using Bobcat.Runtime;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the terminal, over the stream that the terminal holds open. What the screen shows is held by TerminalScreenSpecs. Here it is
// when it comes.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TerminalScreen"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TerminalScreen), Chapter = "Cab ride")]
public class WatchScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    // Shorter than the 5 seconds after which a stream looks by itself, so what comes in time was told
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(3);

    private readonly FleetHost _fleet = fleet;
    private ScreenStream? _stream;

    [After(Test)]
    public void Close() => _stream?.Dispose();

    [Test]
    public async Task sends_the_screen_at_once_when_a_terminal_starts_to_watch()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        WhenTheTerminalStartsToWatch();

        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });
    }

    [Test]
    public async Task sends_an_offer_as_soon_as_the_cab_has_it()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });

        await GivenEvents<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });
    }

    [Test]
    public async Task sends_the_cab_as_free_at_the_second_its_offer_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 29));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown
        {
            Status = "Offer", OfferId = $"{Offer1}", RideId = $"{Ride1}", Zone = "Harbour", HoldsUntil = Jan(4, 8, 0, 30).ToTimestamp()
        });

        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });
    }

    [Test]
    public async Task sends_the_end_of_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 7, 50));
        WhenTheTerminalStartsToWatch();
        await ThenTheTerminalGets(new ScreenShown { Status = "Free" });

        await GivenEvents<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));

        await ThenTheTerminalGets(new ScreenShown { Status = "Off shift" });
    }

    [StepText("the terminal of cab 12 starts to watch")]
    private void WhenTheTerminalStartsToWatch()
    {
        using var step = ScenarioRecorder.Step("When", "the terminal of cab 12 starts to watch");
        _stream = _fleet.Watch($"{Cab12}");
    }

    [StepText("the terminal gets a screen")]
    private async Task ThenTheTerminalGets(ScreenShown screen)
    {
        using var step = ScenarioRecorder.Step("Then", $"the terminal gets a screen: {screen.Status}");
        Check("screen", screen, await _stream!.NextAsync(Patience));
    }
}
