using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Take a cab's no. The driver declined, or Fleet refused the offer. Dispatch looks for the next cab at once.
[BobcatFeature("TurnDownOffer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TurnDownOffer), Chapter = "Cab ride")]
public class TurnDownOfferSpecs
{
    [Test]
    public void moves_on_when_the_driver_declines()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:11
        // When TurnDownOffer: ride a1, offer f1, cab 12, by Driver
        // Then OfferTurnedDown: ride a1, offer f1, cab 12, by Driver, Jan 4, 08:00:11
        // And Dispatch looks for a cab again
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void moves_on_when_fleet_refuses_the_offer()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And the clock says 08:00:11
        // And Fleet refused the offer, and no driver saw it
        // When TurnDownOffer: ride a1, offer f1, cab 12, by Fleet
        // Then OfferTurnedDown: ride a1, offer f1, cab 12, by Fleet, Jan 4, 08:00:11
        // And Dispatch looks for a cab again
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_no_that_comes_after_the_lapse()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:01:06
        // When TurnDownOffer: ride a1, offer f1, cab 12, by Driver
        // Then the ride handles it and records nothing, and it is no refusal
        // And cab 7 keeps its offer
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_a_second_offer_to_the_same_cab_alone()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And RideOffered: ride a1, offer f4, cab 12, holds until Jan 4, 08:01:06
        // When TurnDownOffer: ride a1, offer f1, cab 12, by Driver
        // Then the ride handles it and records nothing, and it is no refusal
        // And the second offer stays open
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferTurnedDown: ride a1, offer f1, cab 12, by Driver, Jan 4, 08:00:11
        // When TurnDownOffer: ride a1, offer f1, cab 12, by Driver
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_dispatch_does_not_know()
    {
        // Given nothing
        // When TurnDownOffer: ride a99, offer f1, cab 12, by Driver
        // Then it is refused: "There is no such ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
