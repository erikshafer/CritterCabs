using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Put the offer to the cab. Dispatch's offer reaches the cab, which holds it until its time is over.
[BobcatFeature("ReceiveOffer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ReceiveOffer), Chapter = "Cab ride")]
public class ReceiveOfferSpecs
{
    [Test]
    public void puts_the_offer_to_a_free_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And the clock says 08:00:00
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void takes_an_offer_once_the_last_one_is_over()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:59:30, offered Jan 4, 07:59
        // And the clock says 08:00:00
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void puts_a_second_offer_of_the_same_ride_to_the_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:36
        // When ReceiveOffer: cab 12, offer f4, ride a1, Harbour, holds until Jan 4, 08:01:06, sent Jan 4, 08:00:36
        // Then OfferReceived: cab 12, offer f4, ride a1, Harbour, holds until Jan 4, 08:01:06, offered Jan 4, 08:00:36
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_that_is_not_on_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 07:50
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then it is refused: "Cab 12 is not on shift"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_that_has_a_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:59:30, offered Jan 4, 07:59
        // And OfferAccepted: cab 12, offer f2, ride a2, Jan 4, 07:59:10
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then it is refused: "Cab 12 has a ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_that_has_another_offer()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 08:00:20, offered Jan 4, 07:59:50
        // And the clock says 08:00:00
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then it is refused: "Cab 12 has another offer"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When ReceiveOffer: cab 99, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_an_offer_whose_time_is_over()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And the clock says 08:01:00
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_an_offer_that_got_past_the_check()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 08:00:29, offered Jan 4, 07:59:59
        // And the clock says 08:00:00
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // And the message reaches the cab itself
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:05
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_when_it_comes_again_after_the_yes()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And the clock says 08:00:15
        // When ReceiveOffer: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, sent Jan 4, 08:00
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
