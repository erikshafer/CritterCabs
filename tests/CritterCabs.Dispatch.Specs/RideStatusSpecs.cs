using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// See a ride. The customer and the office see how a ride stands.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RideStatus"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RideStatus), Chapter = "Cab ride")]
public class RideStatusSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task shows_that_dispatch_is_looking_for_a_cab()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Looking for a cab", null, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task says_nothing_of_an_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Looking for a cab", null, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_which_cab_is_on_its_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On the way", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_ride_under_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On board", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_completed_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Dropped off", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_cancelled_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Cancelled", null, "Harbour", "1 Quay Street", "Customer cancelled"));
    }

    [Test]
    public async Task shows_a_ride_that_goes_on_after_a_cancel()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "On board", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_a_completed_ride_whose_cancel_crossed_the_pick_up()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "Dropped off", 12, "Harbour", "1 Quay Street", null));
    }

    [Test]
    public async Task shows_that_no_cab_was_found()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new NoCabFound(Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        var ride = await WhenReading<RideStatus>($"/rides/{Ride1}");

        ThenMatches(ride, new RideStatus(Ride1, "No cab found", null, "Harbour", "1 Quay Street", null));
    }
}
