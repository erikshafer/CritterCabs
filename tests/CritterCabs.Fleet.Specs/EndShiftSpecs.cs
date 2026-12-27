using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// End a shift. The driver brings the cab back.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("EndShift"), BobcatScenario]
[BobcatSlice(SliceType = typeof(EndShift), Chapter = "Cab shift")]
public class EndShiftSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task ends_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task lets_the_office_end_a_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        // The office takes the shift's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new EndShift(Cab12, board!.Single().ShiftId, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_a_shift_whose_last_position_has_a_later_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 18, 3)));
        GivenTheTimeIs(Jan(4, 18, 3));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task takes_an_end_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 15, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task refuses_a_shift_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift2, Jan(4, 18, 0)));

        ThenRefusedWith("Cab 12 has no such shift");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenHandled<EndShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_the_next_shift_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)));
        GivenTheTimeIs(Jan(5, 6, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenHandled<EndShift>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab99, Shift1, Jan(4, 18, 0)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_an_end_while_the_cab_has_a_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 30), Jan(4, 17, 59)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 17, 59, 10)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenRefusedWith("Cab 12 has a ride");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task ends_the_shift_once_the_ride_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_the_shift_after_the_cab_lost_its_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
    }

    [Test]
    public async Task ends_the_shift_while_an_offer_is_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task tells_dispatch_nothing_of_an_offer_whose_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 55), Jan(4, 17, 59, 25)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)));
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task goes_by_fleet_s_clock_whether_an_offer_is_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 18, 0, 20), Jan(4, 17, 59, 50)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0, 25)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task leaves_the_next_shift_s_offer_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 18, 0)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(5, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(5, 6, 1, 30), Jan(5, 6, 1)));
        GivenTheTimeIs(Jan(5, 6, 1, 5));

        await WhenPosted(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenResponseIs(202);
        ThenHandled<EndShift>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task ignores_an_end_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 17, 59, 30), Jan(4, 17, 59)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 17, 59, 10)));
        GivenTheTimeIs(Jan(4, 18, 0));

        await WhenReceived(new EndShift(Cab12, Shift1, Jan(4, 18, 0)));

        ThenHandled<EndShift>();
        ThenNothingCaused();
    }
}
