using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Record the drop-off. Dispatch hears that the ride is done.
[BobcatFeature("RecordDropOff"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(RecordDropOff), Chapter = "Cab ride")]
public class RecordDropOffSpecs
{
    [Test]
    public void completes_the_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // When RecordDropOff: ride a1, cab 12, Jan 4, 08:25
        // Then RideCompleted: ride a1, cab 12, Jan 4, 08:25
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void completes_a_ride_whose_pick_up_has_not_come_yet()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // When RecordDropOff: ride a1, cab 12, Jan 4, 08:25
        // Then RideCompleted: ride a1, cab 12, Jan 4, 08:25
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void completes_a_ride_whose_cancel_crossed_the_pick_up()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:10:01
        // When RecordDropOff: ride a1, cab 12, Jan 4, 08:25
        // Then RideCompleted: ride a1, cab 12, Jan 4, 08:25
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_cab_that_does_not_have_the_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 7, Jan 4, 08:00:11
        // When RecordDropOff: ride a1, cab 12, Jan 4, 08:25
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
        // And RideCompleted: ride a1, cab 12, Jan 4, 08:25
        // When RecordDropOff: ride a1, cab 12, Jan 4, 08:25
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_dispatch_does_not_know()
    {
        // Given nothing
        // When RecordDropOff: ride a99, cab 12, Jan 4, 08:25
        // Then it is refused: "There is no such ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
