using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Offer the ride to a cab. Dispatch asks Fleet for a free cab and offers it the ride for 30 seconds. With no cab free
// it looks again in 30 seconds. After 10 minutes it looks no more.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("FindCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(FindCab), Chapter = "Cab ride")]
public class FindCabSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task offers_the_ride_to_the_cab_fleet_finds()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 0, 30), after: null);
    }

    [Test]
    public async Task offers_it_to_the_next_cab_after_a_no()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenDispatchNames(saidNo: [Cab12], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 0, 41), after: Offer1);
    }

    [Test]
    public async Task offers_it_to_the_next_cab_after_a_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab7, 7, until: Jan(4, 8, 1, 6), after: Offer1);
    }

    [Test]
    public async Task offers_it_to_the_same_cab_again_when_no_other_is_free()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 6), after: Offer1);
    }

    [Test]
    public async Task can_ask_a_cab_again_after_fleet_refused()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 41));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenDispatchNames(saidNo: [], askedAlready: [Cab12]);
        await ThenTheRideIsOffered(Cab12, 12, until: Jan(4, 8, 1, 11), after: Offer1);
    }

    // Fleet that does not answer has no cab free either. WithoutFleet holds that
    [Test]
    public async Task looks_again_when_no_cab_is_free()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenReceived(new FindCab(Ride1));

        ThenNothingCaused();
        ThenDue(new FindCab(Ride1), Jan(4, 8, 0, 30));
    }

    [Test]
    public async Task still_looks_a_second_before_the_10_minutes_are_over()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 9, 59));

        await WhenReceived(new FindCab(Ride1));

        ThenNothingCaused();
        ThenDispatchAsks(1);
        ThenDue(new FindCab(Ride1), Jan(4, 8, 10, 29));
    }

    [Test]
    public async Task gives_up_after_10_minutes()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 10));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenEventsOn<Ride>(Ride1, new NoCabFound(Ride1, Jan(4, 8, 10)));
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_while_an_offer_is_open()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task does_nothing_once_a_cab_has_the_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 41));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    [Test]
    public async Task stops_looking_when_the_ride_is_cancelled()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenDispatchAsks(0);
    }

    // Each look plans the next one, and so does the look that follows the offer. Without this the ride would have two rows of looks
    [Test]
    public async Task ignores_a_look_planned_before_the_last_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Fleet", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 30));
        GivenFleetFinds(Cab7, 7);

        await WhenReceived(new FindCab(Ride1));

        ThenHandled<FindCab>();
        ThenNothingCaused();
        ThenNoMessageScheduled<FindCab>();
        ThenDispatchAsks(0);
    }

    // Fleet leaves such a cab out. But an answer from before the no can be held up, and come after it
    [Test]
    public async Task ignores_an_answer_that_names_a_cab_whose_driver_said_no()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferTurnedDown(Ride1, Offer1, Cab12, "Driver", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 12));
        GivenFleetFinds(Cab12, 12);

        await WhenReceived(new FindCab(Ride1, Offer1));

        ThenHandled<FleetAnswered>();
        ThenNothingCaused();
        ThenNoMessageSent<SendOffer>();
        ThenDue(new FindCab(Ride1, Offer1), Jan(4, 8, 0, 42));
    }

    [StepText("Fleet finds cab {number}")]
    private void GivenFleetFinds(Guid cab, int number)
    {
        using var step = ScenarioRecorder.Step("Given", $"Fleet finds cab {number}");
        Fleet.FreeCab = new FoundCab { CabId = cab.ToString(), CabNumber = number, Zone = "Harbour", WaitingSince = Jan(4, 6, 0).ToTimestamp() };
    }

    [StepText("Dispatch names the cabs that said no, and the ones it asked already")]
    private void ThenDispatchNames(Guid[] saidNo, Guid[] askedAlready)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch names the cabs that said no, and the ones it asked already");
        Check("said no", string.Join(", ", saidNo), string.Join(", ", Fleet.Searches.Single().SaidNo));
        Check("asked already", string.Join(", ", askedAlready), string.Join(", ", Fleet.Searches.Single().AskedAlready));
    }

    // Dispatch makes the offer's id. So the spec takes it from the event, and looks for it in the offer and in its timer
    private async Task ThenTheRideIsOffered(Guid cab, int number, DateTimeOffset until, Guid? after)
    {
        ThenEventsOn<Ride>(Ride1, Expect.Value(new RideOffered(Ride1, Guid.Empty, cab, number, until)).Ignoring(offered => offered.OfferId));

        var offer = await NewOfferIdAsync();
        ThenMessageSent(new SendOffer(Ride1, offer, cab, "Harbour", until));
        ThenDue(new LapseOffer(Ride1, offer), until.AddSeconds(6));
        ThenDue(new FindCab(Ride1, after), until); // Out of date once there is an offer. Without one it is what goes on with the ride
        ThenFleetGets(new RideOffer
        {
            OfferId = offer.ToString(), RideId = Ride1.ToString(), CabId = cab.ToString(), Zone = "Harbour",
            HoldsUntil = until.ToTimestamp(), SentAt = until.AddSeconds(-30).ToTimestamp()
        });
    }

    [StepText("Fleet gets the offer")]
    private void ThenFleetGets(RideOffer offer)
    {
        using var step = ScenarioRecorder.Step("Then", "Fleet gets the offer");
        Check("offer", offer, Fleet.Offers.Count == 1 ? Fleet.Offers[0] : null);
    }

    private async Task<Guid> NewOfferIdAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        var id = (await session.Events.FetchStreamAsync(Ride1)).Select(e => e.Data).OfType<RideOffered>().Last().OfferId;

        using var step = ScenarioRecorder.Step("Then", "the offer has an id of its own");
        Check("new id", true, id != Guid.Empty && id != Offer1 && id != Ride1);
        return id;
    }
}
