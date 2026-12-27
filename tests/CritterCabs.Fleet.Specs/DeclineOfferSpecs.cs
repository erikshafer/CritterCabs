using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Decline an offer. The driver says no.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("DeclineOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DeclineOffer), Chapter = "Cab ride")]
public class DeclineOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task declines_the_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });
    }

    [Test]
    public async Task takes_a_no_that_gets_to_the_cab_after_the_offer_s_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 33));

        await WhenReceived(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 28)));

        ThenEventsOn<Cab>(Cab12, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 33)));
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });
    }

    [Test]
    public async Task refuses_once_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_no_at_the_second_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_driver_accepted()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("Cab 12 has accepted this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_cab_does_not_have()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_no_to_an_earlier_offer_of_the_same_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new DeclineOffer(Cab99, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<DeclineOffer>();
    }

    [Test]
    public async Task leaves_the_next_offer_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 41), Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 12));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task ignores_a_no_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_when_it_comes_again_after_the_shift_s_end()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 12)));
        GivenTheTimeIs(Jan(4, 8, 0, 14));

        await WhenPosted(new DeclineOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<DeclineOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
