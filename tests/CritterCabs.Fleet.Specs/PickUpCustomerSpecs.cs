using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Pick the customer up. The customer gets in.
[BobcatFeature("PickUpCustomer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(PickUpCustomer), Chapter = "Cab ride")]
public class PickUpCustomerSpecs
{
    [Test]
    public void picks_the_customer_up()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
        // Then CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // And Dispatch is told
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_before_dispatch_has_confirmed()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
        // Then it is refused: "Dispatch has not confirmed this ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_the_cab_lost()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
        // Then it is refused: "Cab 12 does not have this ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
        // Then it is refused: "Cab 12 does not have this ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When PickUpCustomer: cab 99, ride a1, sent Jan 4, 08:10
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_pick_up_that_got_past_the_check()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:10
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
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
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // When PickUpCustomer: cab 12, ride a1, sent Jan 4, 08:10
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
