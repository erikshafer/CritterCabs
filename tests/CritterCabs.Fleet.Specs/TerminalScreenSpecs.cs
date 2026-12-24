using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// See the terminal. The driver sees what the cab is asked to do now.
[BobcatFeature("TerminalScreen"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(TerminalScreen), Chapter = "Cab ride")]
public class TerminalScreenSpecs
{
    [Test]
    public void shows_an_offer_by_its_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:05
        // Then TerminalScreen: cab 12, status Offer, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30
        // And there is no address yet
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_an_offer_no_more_once_its_time_is_over()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And the clock says 08:00:31
        // Then TerminalScreen: cab 12, status Free
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void asks_the_driver_to_wait_after_a_yes()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // Then TerminalScreen: cab 12, status Waiting, ride a1, Harbour
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_the_address_once_the_ride_is_confirmed()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // Then TerminalScreen: cab 12, status On the way, ride a1, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void says_why_a_ride_is_gone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        // Then TerminalScreen: cab 12, status Free, notice Customer cancelled
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_customer_on_board()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // Then TerminalScreen: cab 12, status On board, ride a1, Harbour, 1 Quay Street
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_the_cab_as_free_after_the_drop_off()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // And CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
        // Then TerminalScreen: cab 12, status Free
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_cab_that_is_off_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 07:50
        // Then TerminalScreen: cab 12, status Off shift
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
