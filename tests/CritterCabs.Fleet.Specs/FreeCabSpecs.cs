using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Fleet.CabRide;

namespace CritterCabs.Fleet.Specs;

// Find a free cab. Dispatch asks for the free cab that has waited longest in the ride's zone, or in any zone if that
// one is empty. A cab that was asked already comes last, and one whose driver said no is left out.
[BobcatFeature("FreeCab"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(FreeCab), Chapter = "Cab ride")]
public class FreeCabSpecs
{
    [Test]
    public void finds_the_cab_that_has_waited_longest_in_the_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 12, Harbour, waiting since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void counts_waiting_from_when_the_cab_entered_the_zone()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Station, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And ZoneEntered: cab 12, shift 1, Harbour, Jan 4, 07:00
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void keeps_its_place_when_it_reports_the_same_zone_again()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And ZoneEntered: cab 12, shift 1, Harbour, Jan 4, 07:00
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 12, Harbour, waiting since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void looks_in_the_other_zones_when_the_zone_is_empty()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Station, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Airport, Jan 4, 06:30
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 12, Station, waiting since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_whose_driver_said_no_to_this_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // And it names cab 12 as one that said no
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void looks_for_a_cab_that_was_not_asked_yet_first()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Airport, Jan 4, 06:30
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // And it names cab 12 as asked already
        // Then FreeCab: cab 7, Airport, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void finds_a_cab_that_was_asked_already_when_no_other_is_free()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f1, ride a1, Harbour, holds until Jan 4, 08:00:30, offered Jan 4, 08:00
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:36
        // And it names cab 12 as asked already
        // Then FreeCab: cab 12, Harbour, waiting since Jan 4, 08:00:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_with_a_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:59:30, offered Jan 4, 07:59
        // And OfferAccepted: cab 12, offer f2, ride a2, Jan 4, 07:59:10
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void leaves_out_a_cab_with_an_open_offer()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 08:00:20, offered Jan 4, 07:59:50
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void sends_a_cab_to_the_back_after_a_no_or_a_lapse()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:59:20, offered Jan 4, 07:58:50
        // And OfferDeclined: cab 12, offer f2, ride a2, Jan 4, 07:59
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void finds_a_cab_again_after_its_drop_off()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And OfferReceived: cab 12, offer f3, ride a3, Harbour, holds until Jan 4, 07:30:30, offered Jan 4, 07:30
        // And OfferAccepted: cab 12, offer f3, ride a3, Jan 4, 07:30:10
        // And RideConfirmed: cab 12, ride a3, 1 Quay Street, Jan 4, 07:30:11
        // And CustomerPickedUp: cab 12, ride a3, Jan 4, 07:35
        // And CustomerDroppedOff: cab 12, ride a3, Jan 4, 07:50
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 12, Harbour, waiting since Jan 4, 07:50
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void keeps_a_cab_s_place_when_it_loses_a_ride()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:58:30, offered Jan 4, 07:58
        // And OfferAccepted: cab 12, offer f2, ride a2, Jan 4, 07:58:20
        // And CabReleased: cab 12, ride a2, Customer cancelled, Jan 4, 07:59
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 12, Harbour, waiting since Jan 4, 06:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void sends_a_cab_that_can_t_come_to_the_back()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And CabCommissioned: cab 7, Jan 1, 09:00
        // And ShiftStarted: cab 7, shift 3, driver 9, Harbour, Jan 4, 06:30
        // And OfferReceived: cab 12, offer f2, ride a2, Harbour, holds until Jan 4, 07:58:30, offered Jan 4, 07:58
        // And OfferAccepted: cab 12, offer f2, ride a2, Jan 4, 07:58:20
        // And CabReleased: cab 12, ride a2, Cab can't come, Jan 4, 07:59
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab: cab 7, Harbour, waiting since Jan 4, 06:30
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void finds_no_cab()
    {
        // Given CabCommissioned: cab 12, Jan 1, 09:00
        // And ShiftStarted: cab 12, shift 1, driver 4, Harbour, Jan 4, 06:00
        // And ShiftEnded: cab 12, shift 1, Jan 4, 07:50
        // And Fleet recorded each event at the time it carries
        // When Dispatch asks for a cab in Harbour at 08:00:00
        // Then FreeCab has no row
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
