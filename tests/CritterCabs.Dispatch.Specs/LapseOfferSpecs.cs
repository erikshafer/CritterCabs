using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Let an offer lapse. Nobody answered in 30 seconds. Dispatch waits 6 more, for a yes that is still on its way, and
// then looks for a cab again.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("LapseOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(LapseOffer), Chapter = "Cab ride")]
public class LapseOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task lets_the_offer_lapse_after_36_seconds()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenEventsOn<Ride>(Ride1, new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        ThenMessageSent(new FindCab(Ride1, Offer1));
    }

    [Test]
    public async Task does_nothing_once_the_ride_is_assigned()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_the_next_cab_s_offer_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 0, 41)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_a_second_offer_to_the_same_cab_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 1)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 0, 32)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_once_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNothingCaused();
    }
}
