using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Take a cab's no. The driver declined, or Fleet refused the offer. Dispatch looks for the next cab at once.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("TurnDownOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(TurnDownOffer), Chapter = "Cab ride")]
public class TurnDownOfferSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task moves_on_when_the_driver_declines()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}", DriverSaidNo = true });

        ThenEventsOn<Ride>(Ride1, new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        ThenMessageSent(new FindCab(Ride1, Offer1));
        ThenDispatchAsks(1);
    }

    [Test]
    public async Task moves_on_when_fleet_refuses_the_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });

        ThenEventsOn<Ride>(Ride1, new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
        ThenMessageSent(new FindCab(Ride1, Offer1));
        ThenDispatchAsks(1);
    }

    [Test]
    public async Task ignores_a_no_that_comes_after_the_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task leaves_a_second_offer_to_the_same_cab_alone()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 13));

        await WhenReceived(new TurnDownOffer(Ride1, Offer1, Cab12, "Driver"));

        ThenHandled<TurnDownOffer>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakeNoAsync(new CabNo { RideId = $"{Ride99}", OfferId = $"{Offer1}", CabId = $"{Cab12}" }));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }
}
