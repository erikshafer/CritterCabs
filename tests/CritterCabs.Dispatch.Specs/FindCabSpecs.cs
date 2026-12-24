using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Offer the ride to a cab. Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free
// it looks again in 30 seconds. After 10 minutes it looks no more.
[BobcatFeature("FindCab"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(FindCab), Chapter = "Cab ride")]
public class FindCabSpecs
{
    [Test]
    public void offers_the_ride_to_the_cab_fleet_finds()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And the clock says 08:00:00
        // When FindCab: ride a1
        // And Fleet finds cab 12
        // Then RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void offers_it_to_the_next_cab_after_a_no()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferTurnedDown: ride a1, offer f1, cab 12, by Driver, Jan 4, 08:00:11
        // And the clock says 08:00:11
        // When FindCab: ride a1
        // And Dispatch names cab 12 as one that said no, and Fleet finds cab 7
        // Then RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:00:41
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void offers_it_to_the_next_cab_after_a_lapse()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And the clock says 08:00:36
        // When FindCab: ride a1
        // And Dispatch names cab 12 as asked already, and Fleet finds cab 7
        // Then RideOffered: ride a1, offer f7, cab 7, holds until Jan 4, 08:01:06
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void offers_it_to_the_same_cab_again_when_no_other_is_free()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferLapsed: ride a1, offer f1, cab 12, Jan 4, 08:00:36
        // And the clock says 08:00:36
        // When FindCab: ride a1
        // And Dispatch names cab 12 as asked already, and Fleet finds cab 12
        // Then RideOffered: ride a1, offer f4, cab 12, holds until Jan 4, 08:01:06
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void can_ask_a_cab_again_after_fleet_refused()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // And OfferTurnedDown: ride a1, offer f1, cab 12, by Fleet, Jan 4, 08:00:11
        // And the clock says 08:00:41
        // When FindCab: ride a1
        // And Dispatch names cab 12 as asked already, and not as one that said no
        // And Fleet finds cab 12
        // Then RideOffered: ride a1, offer f4, cab 12, holds until Jan 4, 08:01:11
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void looks_again_when_no_cab_is_free()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And the clock says 08:00:00
        // When FindCab: ride a1
        // And Fleet finds no cab
        // Then nothing is recorded, and FindCab is due again at 08:00:30
        // And the same goes when Fleet does not answer
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void gives_up_after_10_minutes()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And the clock says 08:10:00
        // When FindCab: ride a1
        // Then NoCabFound: ride a1, Jan 4, 08:10
        // And Dispatch does not ask Fleet any more, so a cab that is free makes no difference
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_while_an_offer_is_open()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideOffered: ride a1, offer f1, cab 12, holds until Jan 4, 08:00:30
        // When FindCab: ride a1
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void stops_looking_when_the_ride_is_cancelled()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // And RideCancelled: ride a1, Customer cancelled, Jan 4, 08:00:20
        // When FindCab: ride a1
        // Then the ride handles it and records nothing, and it is no refusal
        // And Dispatch looks no more
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
