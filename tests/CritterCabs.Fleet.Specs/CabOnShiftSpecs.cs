using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// See the cabs on shift. The office sees every cab at work now, and which of them are free.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CabOnShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CabOnShift), Chapter = "Cab shift")]
public class CabOnShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task lists_each_cab_on_shift()
    {
        await GivenDriver4();
        await GivenEvents<Driver>(Driver9, new DriverOnboarded(Driver9, 9, Jan(1, 9, 0)));
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenEvents<Cab>(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Station", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 6, 0));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board,
            new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null),
            new CabOnShift(Cab7, 7, Shift3, 9, "Station", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_the_newest_zone()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 6, 20)));
        GivenTheTimeIs(Jan(4, 6, 20));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Old Town", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task leaves_out_a_cab_whose_shift_ended()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board);
    }

    [Test]
    public async Task leaves_out_a_cab_released_after_its_shift()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 18, 0, 10)));
        GivenTheTimeIs(Jan(4, 18, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board);
    }

    [Test]
    public async Task shows_an_open_offer()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Offer", null, Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task shows_an_offer_no_more_once_its_time_is_over()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_after_a_no()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_waiting_after_a_yes()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Waiting", Ride1, null));
    }

    [Test]
    public async Task shows_a_cab_with_a_ride()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "On the way", Ride1, null));
    }

    [Test]
    public async Task shows_a_customer_on_board()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "On board", Ride1, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_after_the_drop_off()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    [Test]
    public async Task shows_a_cab_as_free_again_when_it_lost_its_ride()
    {
        await GivenDriver4();
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");

        ThenTheBoardShows(board, new CabOnShift(Cab12, 12, Shift1, 4, "Harbour", Jan(4, 6, 0), "Free", null, null));
    }

    private Task GivenDriver4() => GivenEvents<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));

    // A bare array would match its cabs in any order
    private void ThenTheBoardShows(CabOnShift[]? board, params CabOnShift[] cabs) => ThenMatches(board, Expect.Exactly(cabs));
}
