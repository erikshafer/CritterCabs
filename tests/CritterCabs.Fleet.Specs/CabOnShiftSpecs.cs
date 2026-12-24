using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabShift;

namespace CritterCabs.Fleet.Specs;

// See the cabs on shift. The office sees every cab at work now, and which of them are free.
[BobcatFeature("CabOnShift"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(CabOnShift), Chapter = "Cab shift")]
public class CabOnShiftSpecs
{
    [Test]
    public void lists_each_cab_on_shift()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And DriverOnboarded: driver 9, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Station, Jan 4, 06:00
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
        // And CabOnShift: cab 7, shift 3, driver 9, Station, since Jan 4, 06:00, status Free
        // And no other row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_the_newest_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ZoneEntered: cab 12, shift 1, Old Town, Jan 4, 06:20
        // Then CabOnShift: cab 12, shift 1, driver 4, Old Town, since Jan 4, 06:00, status Free
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_whose_shift_ended()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 18:00
        // Then CabOnShift has no row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_cab_with_a_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status On the way, ride a1
        // And the office takes the ride id from here, to cancel the ride or to record its drop-off
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_customer_on_board()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status On board, ride a1
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_cab_as_free_again_after_the_drop_off()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CustomerPickedUp: cab 12, ride a1, Jan 4, 08:10
        // And CustomerDroppedOff: cab 12, ride a1, Jan 4, 08:25
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void shows_a_cab_as_free_again_when_it_lost_its_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And DriverOnboarded: driver 4, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And OfferAccepted: cab 12, offer f1, ride a1, Jan 4, 08:00:10
        // And RideConfirmed: cab 12, ride a1, 1 Quay Street, Jan 4, 08:00:11
        // And CabReleased: cab 12, ride a1, Customer cancelled, Jan 4, 08:04
        // Then CabOnShift: cab 12, shift 1, driver 4, Harbour, since Jan 4, 06:00, status Free
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
