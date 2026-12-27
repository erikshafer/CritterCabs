using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Accept an offer. The driver says yes. The cab is taken from here on, and the ride is its own once Dispatch confirms
// it.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("AcceptOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(AcceptOffer), Chapter = "Cab ride")]
public class AcceptOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task accepts_the_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        ThenDispatchHears(new CabYes { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task takes_a_yes_that_gets_to_the_cab_after_the_offer_s_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 33));

        await WhenReceived(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 28)));

        ThenEventsOn<Cab>(Cab12, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 33)));
        ThenDispatchHears(new CabYes { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task refuses_once_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 31));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_at_the_second_the_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_cab_does_not_have()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_an_offer_the_driver_declined()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 5)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_after_the_end_of_the_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 5)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_yes_to_an_earlier_offer_of_the_same_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("This offer is not open to cab 12");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenPosted(new AcceptOffer(Cab99, Offer1, Jan(4, 8, 0, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<AcceptOffer>();
    }

    [Test]
    public async Task ignores_a_yes_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 9)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenHandled<AcceptOffer>();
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
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 15));

        await WhenPosted(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        ThenResponseIs(202);
        ThenHandled<AcceptOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
