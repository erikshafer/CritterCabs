using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Assign the ride. A cab's yes reaches Dispatch, which alone decides who has the ride.
[BobcatFeature("AssignRide"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(AssignRide), Chapter = "Cab ride")]
public class AssignRideSpecs
{
    [Test]
    public void assigns_the_ride_to_the_cab_that_says_yes()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:11
        // When AssignRide: ride a1, offer f1, cab 12
        // Then RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // And Dispatch confirms the ride to cab 12
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void takes_a_yes_that_was_on_its_way_for_5_seconds()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:34
        // When AssignRide: ride a1, offer f1, cab 12
        // Then RideAssigned: ride a1, cab 12, Jan 4, 08:00:34
        // And Dispatch confirms the ride to cab 12
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_yes_that_comes_after_the_lapse()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // When AssignRide: ride a1, offer f1, cab 12
        // Then the ride records nothing, and Dispatch releases cab 12: Too late
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_the_ride_with_the_cab_that_has_it()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:01:06
        // And RideAssigned: ride a1, cab 7, Jan 4, 08:00:46
        // When AssignRide: ride a1, offer f1, cab 12
        // Then the ride records nothing, and Dispatch releases cab 12: Too late
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_yes_to_an_earlier_offer_to_the_same_cab()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And RideOffered: ride a1, offer f4, cab 12, holds until Jan 4, 08:01:06
        // When AssignRide: ride a1, offer f1, cab 12
        // Then the ride records nothing, and Dispatch releases cab 12 from the first offer: Too late
        // And the second stays open
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_yes_to_a_cancelled_ride()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:00:08
        // When AssignRide: ride a1, offer f1, cab 12
        // Then the ride records nothing, and Dispatch releases cab 12: Customer cancelled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // When AssignRide: ride a1, offer f1, cab 12
        // Then the ride handles it and records nothing, and it is no refusal
        // And cab 12 is not released
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_dispatch_does_not_know()
    {
        // Given nothing
        // When AssignRide: ride a99, offer f1, cab 12
        // Then it is refused: "There is no such ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
