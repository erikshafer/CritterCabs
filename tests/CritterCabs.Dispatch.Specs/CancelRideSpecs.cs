using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Cancel a ride. The customer or the office cancels, until the pick-up. The reason says why: Customer cancelled,
// No-show, or Cab can't come.
[BobcatFeature("CancelRide"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CancelRide), Chapter = "Cab ride")]
public class CancelRideSpecs
{
    [Test]
    public void cancels_while_dispatch_looks_for_a_cab()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And the clock says 08:04:00
        // When CancelRide: ride a1, Customer cancelled
        // Then RideCancelled: ride a1, Customer cancelled, Jan 4, 08:04
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void takes_an_open_offer_back()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:20
        // When CancelRide: ride a1, Customer cancelled
        // Then RideCancelled: ride a1, Customer cancelled, Jan 4, 08:00:20
        // And Dispatch releases cab 12: Customer cancelled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void frees_the_cab_that_is_on_its_way()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And the clock says 08:04:00
        // When CancelRide: ride a1, Customer cancelled
        // Then RideCancelled: ride a1, Customer cancelled, Jan 4, 08:04
        // And Dispatch releases cab 12: Customer cancelled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void records_a_no_show()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And the clock says 08:15:00
        // When CancelRide: ride a1, No-show
        // Then RideCancelled: ride a1, No-show, Jan 4, 08:15
        // And Dispatch releases cab 12: No-show
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_once_the_customer_is_on_board()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // When CancelRide: ride a1, Customer cancelled
        // Then it is refused: "The customer is on board"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_that_is_over()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // And RideCompleted: ride a1, cab 12, Jan 4, 08:25
        // When CancelRide: ride a1, Customer cancelled
        // Then it is refused: "The ride is over"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_reason_dispatch_does_not_know()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // When CancelRide: ride a1, Rain
        // Then it is refused: "There is no reason called Rain"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:04
        // When CancelRide: ride a1, Customer cancelled
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_dispatch_does_not_know()
    {
        // Given nothing
        // When CancelRide: ride a99, Customer cancelled
        // Then it is refused: "There is no such ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
