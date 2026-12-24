using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// See a ride. The customer and the office see how a ride stands.
[BobcatFeature("RideStatus"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(RideStatus), Chapter = "Cab ride")]
public class RideStatusSpecs
{
    [Test]
    public void shows_that_dispatch_is_looking_for_a_cab()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // Then RideStatus: ride a1, status Looking for a cab, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void says_nothing_of_an_offer()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // Then RideStatus: ride a1, status Looking for a cab, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_which_cab_is_on_its_way()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // Then RideStatus: ride a1, status On the way, cab 12, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_ride_under_way()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // Then RideStatus: ride a1, status On board, cab 12, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_completed_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And RideStarted: ride a1, cab 12, Jan 4, 08:10
        // And RideCompleted: ride a1, cab 12, Jan 4, 08:25
        // Then RideStatus: ride a1, status Dropped off, cab 12, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_cancelled_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:04
        // Then RideStatus: ride a1, status Cancelled, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_that_no_cab_was_found()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And NoCabFound: ride a1, Jan 4, 08:10
        // Then RideStatus: ride a1, status No cab found, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
