using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Cancel a ride. The customer or the office cancels, until the pick-up. The reason says why: Customer cancelled,
// No-show, or Cab can't come.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("CancelRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(CancelRide), Chapter = "Cab ride")]
public class CancelRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task cancels_while_dispatch_looks_for_a_cab()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task takes_an_open_offer_back()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 20));
    }

    [Test]
    public async Task frees_the_cab_that_is_on_its_way()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 4));
    }

    [Test]
    public async Task records_a_no_show()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 15));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "No-show", Jan(4, 8, 15)));
        ThenDispatchReleasesCab12("No-show", sentAt: Jan(4, 8, 15));
    }

    [Test]
    public async Task refuses_a_no_show_before_a_cab_has_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenRefusedWith("No cab has this ride yet");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_once_the_customer_is_on_board()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 12));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The customer is on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_second_cancel_once_the_customer_got_in_all_the_same()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 10, 1)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10, 5));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The customer is on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_that_is_over()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideStarted(Ride1, Cab12, Jan(4, 8, 10)),
            new RideCompleted(Ride1, Cab12, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 30));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The ride is over");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_that_no_cab_was_found_for()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new NoCabFound(Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 11));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The ride is over");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_reason_dispatch_does_not_know()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride1, "Rain"));

        ThenRefusedWith("There is no reason called Rain");
        ThenResponseIs(400);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_another_reason_once_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 5));

        await WhenPosted(new CancelRide(Ride1, "No-show"));

        ThenRefusedWith("This ride was already cancelled: Customer cancelled");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4, 5));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenPosted(new CancelRide(Ride99, "Customer cancelled"));

        ThenRefusedWith("There is no such ride");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }
}
