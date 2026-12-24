using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Release a cab. The ride is not this cab's, or no longer: its yes came too late, or the ride was cancelled. The cab
// keeps its place in the zone, unless it can't come.
[BobcatFeature("ReleaseCab"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(ReleaseCab), Chapter = "Cab ride")]
public class ReleaseCabSpecs
{
    [Test]
    public void releases_a_cab_whose_yes_came_too_late()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // When ReleaseCab: cab 12, offer f1, ride a1, Too late, sent Jan 4, 08:00:32
        // Then CabReleased: cab 12, ride a1, Too late, Jan 4, 08:00:32
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void releases_a_cab_that_is_on_its_way()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // When ReleaseCab: cab 12, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:04
        // Then CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void takes_an_open_offer_back()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:20
        // When ReleaseCab: cab 12, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:00:20
        // Then CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:00:20
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void ignores_a_release_once_the_customer_is_on_board()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // When ReleaseCab: cab 12, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:04
        // Then the cab handles it and records nothing, and it is no refusal
        // And the ride goes on
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_a_second_offer_of_the_same_ride_alone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferReceived: cab 12, offer f4, ride a1, Harbour, holds until Jan 4, 08:01:06, offered Jan 4, 08:00:36
        // And the clock says 08:00:40
        // When ReleaseCab: cab 12, offer f1, ride a1, Too late, sent Jan 4, 08:00:37
        // Then the cab handles it and records nothing, and it is no refusal
        // And the second offer stays open
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_the_next_ride_alone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 08:05:30, offered Jan 4, 08:05
        // And OfferAccepted: cab 12, offer f2, ride a2, Jan 4, 08:05:10
        // When ReleaseCab: cab 12, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:04
        // Then the cab handles it and records nothing, and it is no refusal
        // And the cab keeps ride 2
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
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        // When ReleaseCab: cab 12, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:04
        // Then the cab handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_cab_fleet_does_not_know()
    {
        // Given nothing
        // When ReleaseCab: cab 99, offer f1, ride a1, Customer cancelled, sent Jan 4, 08:04
        // Then it is refused: "There is no such cab"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
