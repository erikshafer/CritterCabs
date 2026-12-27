using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the terminal. The driver sees what the cab is asked to do now.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TerminalScreen"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TerminalScreen), Chapter = "Cab ride")]
public class TerminalScreenSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task shows_a_cab_as_free_once_its_shift_has_started()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_an_offer_by_its_zone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer1, Ride1, "Harbour", HoldsUntil: Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_the_ride_s_zone_wherever_the_cab_is()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 7, 40)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 8, 0, 3)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer1, Ride1, "Harbour", HoldsUntil: Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_an_offer_no_more_once_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_an_offer_no_more_at_the_second_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_an_offer_no_more_after_a_no()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task asks_the_driver_to_wait_after_a_yes()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Waiting", RideId: Ride1, Zone: "Harbour"));
    }

    [Test]
    public async Task shows_the_address_once_the_ride_is_confirmed()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "On the way", RideId: Ride1, Zone: "Harbour", Address: "1 Quay Street"));
    }

    [Test]
    public async Task says_why_a_ride_is_gone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
    }

    [Test]
    public async Task says_why_an_offer_was_taken_back()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 9)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
    }

    [Test]
    public async Task goes_on_saying_why_in_another_zone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 8, 6)));
        GivenTheTimeIs(Jan(4, 8, 6));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free", Notice: "Customer cancelled"));
    }

    [Test]
    public async Task shows_the_next_offer_with_nothing_of_the_last_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)));
        GivenTheTimeIs(Jan(4, 8, 5, 5));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Offer", Offer2, Ride2, "Station", HoldsUntil: Jan(4, 8, 5, 30)));
    }

    [Test]
    public async Task shows_a_customer_on_board()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "On board", RideId: Ride1, Zone: "Harbour", Address: "1 Quay Street"));
    }

    [Test]
    public async Task shows_the_cab_as_free_after_the_drop_off()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Free"));
    }

    [Test]
    public async Task shows_a_cab_that_is_off_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 7, 50));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Off shift"));
    }

    [Test]
    public async Task shows_a_cab_that_had_no_shift_yet_as_off_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        var screen = await WhenReading<TerminalScreen>($"/cabs/{Cab12}/screen");

        ThenMatches(screen, new TerminalScreen(Cab12, "Off shift"));
    }
}
