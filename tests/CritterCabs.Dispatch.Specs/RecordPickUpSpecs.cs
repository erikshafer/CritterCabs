using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Record the pick-up. Dispatch hears that the customer is on board.
[BobcatFeature("RecordPickUp"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(RecordPickUp), Chapter = "Cab ride")]
public class RecordPickUpSpecs
{
    [Test]
    public void starts_the_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // When RecordPickUp: ride a1, cab 12, Jan 4, 08:10
        // Then RideStarted: ride a1, cab 12, Jan 4, 08:10
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void goes_on_when_a_cancel_crossed_the_pick_up()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:10:01
        // When RecordPickUp: ride a1, cab 12, Jan 4, 08:10
        // Then RideStarted: ride a1, cab 12, Jan 4, 08:10
        // And the cab ignores the release that the cancel sent it
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_pick_up_that_comes_after_the_drop_off()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideCompleted: ride a1, cab 12, Jan 4, 08:25
        // When RecordPickUp: ride a1, cab 12, Jan 4, 08:10
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_cab_that_does_not_have_the_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 7, Jan 4, 08:00:11
        // When RecordPickUp: ride a1, cab 12, Jan 4, 08:10
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // When RecordPickUp: ride a1, cab 12, Jan 4, 08:10
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_dispatch_does_not_know()
    {
        // Given nothing
        // When RecordPickUp: ride a99, cab 12, Jan 4, 08:10
        // Then it is refused: "There is no such ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
