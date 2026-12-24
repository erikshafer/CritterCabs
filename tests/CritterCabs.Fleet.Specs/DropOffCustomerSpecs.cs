using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Drop the customer off. The customer gets out, and the cab is free again.
[BobcatFeature("DropOffCustomer"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(DropOffCustomer), Chapter = "Cab ride")]
public class DropOffCustomerSpecs
{
    [Test]
    public void drops_the_customer_off()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // When DropOffCustomer: cab 12, ride a1, sent Jan 4, 08:25
        // Then CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
        // And Dispatch is told
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void lets_the_office_record_a_drop_off()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // When DropOffCustomer: cab 12, ride a1, sent Jan 4, 08:25
        // And the office takes the ride id from the board of cabs on shift
        // Then CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_before_the_pick_up()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // When DropOffCustomer: cab 12, ride a1, sent Jan 4, 08:25
        // Then it is refused: "The customer is not on board"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_the_cab_never_had()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // When DropOffCustomer: cab 12, ride a1, sent Jan 4, 08:25
        // Then it is refused: "Cab 12 does not have this ride"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When DropOffCustomer: cab 99, ride a1, sent Jan 4, 08:25
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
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
        // And CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
        // When DropOffCustomer: cab 12, ride a1, sent Jan 4, 08:25
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
