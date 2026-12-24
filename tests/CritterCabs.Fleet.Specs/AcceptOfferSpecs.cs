using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Accept an offer. The driver says yes. The cab is taken from here on, and the ride is its own once Dispatch confirms
// it.
[BobcatFeature("AcceptOffer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(AcceptOffer), Chapter = "Cab ride")]
public class AcceptOfferSpecs
{
    [Test]
    public void accepts_the_offer()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:10
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And Dispatch is told
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_once_the_time_is_over()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:31
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then it is refused: "This offer is not open to cab 12"
        // And nothing is recorded
        // And the sent time does not count
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_an_offer_the_cab_does_not_have()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then it is refused: "This offer is not open to cab 12"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_an_offer_the_driver_declined()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferDeclined: cab 12, offer f1, ride a1, Jan 4, 08:00:05
        // And the clock says 08:00:10
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then it is refused: "This offer is not open to cab 12"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_yes_to_an_earlier_offer_of_the_same_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferReceived: cab 12, offer f4, ride a1, Harbour, holds until Jan 4, 08:01:06, offered Jan 4, 08:00:36
        // And the clock says 08:00:40
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then it is refused: "This offer is not open to cab 12"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When AcceptOffer: cab 99, offer f1, sent Jan 4, 08:00:10
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_yes_that_got_past_the_check()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:00:09
        // And the clock says 08:00:10
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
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
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // When AcceptOffer: cab 12, offer f1, sent Jan 4, 08:00:10
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
