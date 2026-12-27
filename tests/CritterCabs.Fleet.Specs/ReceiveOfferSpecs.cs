using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Put the offer to the cab. Dispatch's offer reaches the cab, which holds it until its time is over.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ReceiveOffer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReceiveOffer), Chapter = "Cab ride")]
public class ReceiveOfferSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    private RideOffer? _request;

    [Test]
    public async Task puts_the_offer_to_a_free_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task takes_an_offer_once_the_last_one_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task takes_an_offer_at_the_second_the_last_one_s_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0), Jan(4, 7, 59, 30)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 7, 59, 59)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task takes_the_next_offer_right_after_a_no()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)),
            new OfferDeclined(Cab12, Offer2, Ride2, Jan(4, 7, 59, 59)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task puts_a_second_offer_of_the_same_ride_to_the_cab()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));

        await WhenOffered(new ReceiveOffer(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
    }

    [Test]
    public async Task takes_an_offer_on_a_new_shift_whatever_the_last_one_left_open()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 59, 55)),
            new ShiftStarted(Cab12, 12, Shift2, Driver4, 4, "Harbour", Jan(4, 7, 59, 58)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenEventsOn<Cab>(Cab12, new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
    }

    [Test]
    public async Task refuses_a_cab_that_is_not_on_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 7, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 is not on shift");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_that_has_a_ride()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 7, 59, 30), Jan(4, 7, 59)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 7, 59, 10)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 has a ride");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_that_has_another_offer()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 20), Jan(4, 7, 59, 50)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("Cab 12 has another offer");
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenOffered(new ReceiveOffer(Cab99, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        await ThenFleetRefuses("There is no such cab");
        ThenNothingCaused();
    }

    [Test]
    public async Task ignores_an_offer_whose_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 1));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task ignores_an_offer_at_the_second_its_time_is_over()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task ignores_an_offer_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 0, 29), Jan(4, 7, 59, 59)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenReceived(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task says_no_to_an_offer_that_gets_to_the_cab_just_after_its_shift()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenReceived(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHears(new CabNo { RideId = $"{Ride1}", OfferId = $"{Offer1}", CabId = $"{Cab12}" });
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 5));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_when_it_comes_again_after_the_yes()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 15));

        await WhenOffered(new ReceiveOffer(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));

        ThenHandled<ReceiveOffer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    // The request that a call of Dispatch's brings. The act is not the call itself, since Wolverine 7.4.2 stamps a call with the
    // machine's clock and not the spec's, and then takes all it causes for older than the act
    private Task WhenOffered(ReceiveOffer offer) => WhenReceived(_request = new RideOffer
    {
        OfferId = offer.OfferId.ToString(), RideId = offer.RideId.ToString(), CabId = offer.CabId.ToString(), Zone = offer.Zone,
        HoldsUntil = offer.HoldsUntil.ToTimestamp(), SentAt = offer.SentAt.ToTimestamp()
    });

    // The call itself, with the same offer. Only for a refusal, since an offer that is not refused goes on to the cab
    [StepText("Fleet refuses the offer: {reason}")]
    private async Task ThenFleetRefuses(string reason)
    {
        using var step = ScenarioRecorder.Step("Then", $"Fleet refuses the offer: {reason}");
        var actual = (await Calls.OfferRideAsync(_request)).Refusal;
        ScenarioRecorder.RecordCell(new CellResult("reason", actual == reason ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = reason, Actual = actual
        });
    }
}
