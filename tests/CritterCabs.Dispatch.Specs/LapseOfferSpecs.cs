using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Let an offer lapse. Nobody answered in 30 seconds. Dispatch waits 6 more, for a yes that is still on its way, and
// then looks for a cab again.
[BobcatFeature("LapseOffer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(LapseOffer), Chapter = "Cab ride")]
public class LapseOfferSpecs
{
    [Test]
    public void lets_the_offer_lapse_after_36_seconds()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:36
        // When LapseOffer: ride a1, offer f1
        // Then OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And Dispatch looks for a cab again
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_once_the_ride_is_assigned()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideAssigned: ride a1, cab 12, Jan 4, 08:00:11
        // When LapseOffer: ride a1, offer f1
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_the_next_cab_s_offer_alone()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferTurnedDown: ride a1, offer f1, cab 12, by Driver, Jan 4, 08:00:11
        // And RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:00:41
        // When LapseOffer: ride a1, offer f1
        // Then the ride handles it and records nothing, and it is no refusal
        // And cab 7 keeps its offer
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_a_second_offer_to_the_same_cab_alone()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferTurnedDown: ride a1, offer f1, cab 12, by Fleet, Jan 4, 08:00:01
        // And RideOffered: ride a1, offer f4, cab 12, holds until Jan 4, 08:00:32
        // When LapseOffer: ride a1, offer f1
        // Then the ride handles it and records nothing, and it is no refusal
        // And the second offer stays open
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_once_the_ride_is_cancelled()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:00:20
        // When LapseOffer: ride a1, offer f1
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
