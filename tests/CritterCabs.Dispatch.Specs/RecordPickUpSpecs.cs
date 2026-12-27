using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Record the pick-up. Dispatch hears that the customer is on board.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RecordPickUp"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RecordPickUp), Chapter = "Cab ride")]
public class RecordPickUpSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task starts_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10, 5));

        await WhenReceived(PickUp(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
    }

    [Test]
    public async Task goes_on_when_a_cancel_crossed_the_pick_up()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        await WhenReceived(PickUp(Ride1));

        ThenEventsOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
    }

    [Test]
    public async Task ignores_a_pick_up_that_comes_after_the_drop_off()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_a_cab_that_does_not_have_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(PickUp(Ride1));

        ThenHandled<RecordPickUp>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakePickUpAsync(PickUp(Ride99)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }

    // The request that a call of Fleet's brings. See ReceiveOfferSpecs in Fleet for why the act is not the call itself
    private static CabPickUp PickUp(Guid ride) => new() { RideId = $"{ride}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() };
}
