using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Find a free cab. Dispatch asks for the free cab that has waited longest in the ride's zone, or in any zone if that
// one is empty. A cab that was asked already comes last, and one whose driver said no is left out.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("FreeCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FreeCab), Chapter = "Cab ride")]
public class FreeCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task finds_the_cab_that_has_waited_longest_in_the_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task looks_in_the_ride_s_own_zone_first()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task counts_waiting_from_when_the_cab_entered_the_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task counts_waiting_by_fleet_s_own_clock()
    {
        // Cab 12's terminal says that its shift began first. Fleet recorded it half an hour after cab 7's
        await GivenRecorded(Cab12, Jan(1, 9, 0), new CabCommissioned(Cab12, 12, Jan(1, 9, 0)));
        await GivenRecorded(Cab12, Jan(4, 7, 0), new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task counts_waiting_by_fleet_s_own_clock_after_a_move()
    {
        // Cab 12's terminal says that it came to Harbour first. Fleet recorded that half an hour after cab 7's start
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)));
        await GivenRecorded(Cab12, Jan(4, 7, 0), new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 6, 10)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task keeps_its_place_when_it_reports_the_same_zone_again()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task looks_in_the_other_zones_when_the_zone_is_empty()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Station", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Airport", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Station", Jan(4, 6, 0)));
    }

    [Test]
    public async Task leaves_out_a_cab_whose_driver_said_no_to_this_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour", saidNo: Cab12);

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_no_cab_when_the_only_free_one_said_no()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        var cab = await WhenDispatchAsks("Harbour", saidNo: Cab12, askedAlready: Cab12);

        ThenNoCabIsFound(cab);
    }

    [Test]
    public async Task looks_for_a_cab_that_was_not_asked_yet_first()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Airport", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab7, 7, "Airport", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_a_cab_that_was_asked_already_when_no_other_is_free()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task finds_a_cab_at_the_second_its_offer_s_time_is_over()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        var cab = await WhenDispatchAsks("Harbour", askedAlready: Cab12);

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 8, 0, 30)));
    }

    [Test]
    public async Task leaves_out_a_cab_with_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 59, 10)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task leaves_out_a_cab_with_an_open_offer()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task sends_a_cab_to_the_back_after_a_no_or_a_lapse()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 20), Jan(4, 7, 58, 50)),
            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task finds_a_cab_again_after_its_drop_off()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferAccepted(Cab12, Offer3, Ride3, Jan(4, 7, 30, 10)),
            new RideConfirmed(Cab12, Ride3, "1 Quay Street", Jan(4, 7, 30, 11)),
            new CustomerPickedUp(Cab12, Ride3, Jan(4, 7, 35)),
            new CustomerDroppedOff(Cab12, Ride3, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 7, 50)));
    }

    [Test]
    public async Task counts_waiting_by_fleet_s_own_clock_after_a_drop_off()
    {
        // Cab 12's terminal says that it was free before cab 7 was there. Fleet recorded the drop-off at 7:50
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferAccepted(Cab12, Offer3, Ride3, Jan(4, 7, 30, 10)),
            new RideConfirmed(Cab12, Ride3, "1 Quay Street", Jan(4, 7, 30, 11)),
            new CustomerPickedUp(Cab12, Ride3, Jan(4, 7, 35)));
        await GivenRecorded(Cab12, Jan(4, 7, 50), new CustomerDroppedOff(Cab12, Ride3, Jan(4, 6, 20)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_when_it_loses_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Customer cancelled", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_after_a_yes_that_got_to_the_cab_late()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 33)),
            new CabReleased(Cab12, Ride2, "Too late", Jan(4, 7, 58, 37)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task counts_from_a_lapse_when_it_then_loses_a_ride()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer3, Ride3, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Customer cancelled", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task sends_a_cab_that_can_t_come_to_the_back()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)),
            new CabReleased(Cab12, Ride2, "Cab can't come", Jan(4, 7, 59)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab7, 7, "Harbour", Jan(4, 6, 30)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_after_a_no_show_in_another_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 30, 30), Jan(4, 7, 30)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 30, 10)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 40)),
            new CabReleased(Cab12, Ride2, "No-show", Jan(4, 7, 50)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_after_a_no_to_a_ride_in_another_zone()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 58, 10)),
            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 58, 20)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task keeps_a_cab_s_place_after_a_no_to_a_ride_in_another_zone_also_when_it_got_to_the_cab_late()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Airport", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 58, 30), Jan(4, 7, 58)),
            new ZoneEntered(Cab12, Shift1, "Harbour", Jan(4, 7, 58, 10)),
            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 58, 33)));
        await GivenCab(Cab7,
            new CabCommissioned(Cab7, 7, Jan(1, 9, 0)),
            new ShiftStarted(Cab7, 7, Shift3, Driver9, 9, "Harbour", Jan(4, 6, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenMatches(cab, new FreeCab(Cab12, 12, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task finds_no_cab()
    {
        await GivenCab(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        var cab = await WhenDispatchAsks("Harbour");

        ThenNoCabIsFound(cab);
    }

    // Fleet recorded each event at the time it carries
    private async Task GivenCab(Guid cab, params object[] events)
    {
        foreach (var e in events) await GivenRecorded(cab, TimeIn(e), e);
    }

    // The wait goes by the time at which Fleet records an event, so the clock says that time first
    private Task GivenRecorded(Guid cab, DateTimeOffset at, object e)
    {
        GivenTheTimeIs(at);
        return GivenEventsOn<Cab>(cab, e);
    }

    private static DateTimeOffset TimeIn(object e) => e switch
    {
        CabCommissioned x => x.CommissionedAt,
        ShiftStarted x => x.StartedAt,
        ZoneEntered x => x.EnteredAt,
        OfferReceived x => x.OfferedAt,
        OfferAccepted x => x.AcceptedAt,
        OfferDeclined x => x.DeclinedAt,
        RideConfirmed x => x.ConfirmedAt,
        CustomerPickedUp x => x.PickedUpAt,
        CustomerDroppedOff x => x.DroppedOffAt,
        CabReleased x => x.ReleasedAt,
        ShiftEnded x => x.EndedAt,
        _ => throw new ArgumentOutOfRangeException(nameof(e), e, "This event carries no time")
    };

    [StepText("Dispatch asks for a cab in {zone}")]
    private async Task<FreeCab?> WhenDispatchAsks(string zone, Guid? saidNo = null, Guid? askedAlready = null)
    {
        using var step = ScenarioRecorder.Step("When", $"Dispatch asks for a cab in {zone}"
            + (saidNo is null ? "" : ", and names a cab that said no") + (askedAlready is null ? "" : ", and names a cab that was asked already"));
        var wanted = new CabWanted { Zone = zone };
        if (saidNo is { } no) wanted.SaidNo.Add(no.ToString());
        if (askedAlready is { } asked) wanted.AskedAlready.Add(asked.ToString());

        var cab = (await Calls.FindFreeCabAsync(wanted)).Cab;
        return cab is null ? null : new FreeCab(Guid.Parse(cab.CabId), cab.CabNumber, cab.Zone, cab.WaitingSince.ToDateTimeOffset());
    }

    [StepText("no cab is found")]
    private static void ThenNoCabIsFound(FreeCab? cab)
    {
        using var step = ScenarioRecorder.Step("Then", "no cab is found");
        ScenarioRecorder.RecordCell(new CellResult("cab", cab is null ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = "none", Actual = cab?.ToString() ?? "none"
        });
    }
}
