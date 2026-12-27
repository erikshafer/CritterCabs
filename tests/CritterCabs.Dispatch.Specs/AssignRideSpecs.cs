using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Assign the ride. A cab's yes reaches Dispatch, which alone decides who has the ride.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("AssignRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(AssignRide), Chapter = "Cab ride")]
public class AssignRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task assigns_the_ride_to_the_cab_that_says_yes()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenEventsOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        ThenDispatchConfirms(sentAt: Jan(4, 8, 0, 11));
    }

    [Test]
    public async Task takes_a_yes_that_was_on_its_way_for_5_seconds()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 34));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenEventsOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 34)));
        ThenDispatchConfirms(sentAt: Jan(4, 8, 0, 34));
    }

    [Test]
    public async Task ignores_a_yes_that_comes_after_the_lapse()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 38));
    }

    [Test]
    public async Task leaves_the_ride_with_the_cab_that_has_it()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 46)));
        GivenTheTimeIs(Jan(4, 8, 0, 48));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 48));
    }

    [Test]
    public async Task ignores_a_yes_to_an_earlier_offer_to_the_same_cab()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer4, Cab12, 12, Jan(4, 8, 1, 6)));
        GivenTheTimeIs(Jan(4, 8, 0, 38));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 0, 38));
    }

    [Test]
    public async Task ignores_a_yes_to_a_cancelled_ride()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 8)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 10));
    }

    [Test]
    public async Task tells_a_late_cab_only_that_it_is_too_late()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)),
            new RideOffered(Ride1, Offer7, Cab7, 7, Jan(4, 8, 1, 6)),
            new RideAssigned(Ride1, Cab7, 7, Jan(4, 8, 0, 46)),
            new RideCancelled(Ride1, "Cab can't come", Jan(4, 8, 2)));
        GivenTheTimeIs(Jan(4, 8, 2, 2));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchReleasesCab12("Too late", sentAt: Jan(4, 8, 2, 2));
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 13));

        await WhenReceived(Yes(Ride1, Offer1, Cab12));

        ThenHandled<AssignRide>();
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    [Test]
    public async Task refuses_a_ride_dispatch_does_not_know()
    {
        await WhenCalled("Fleet calls Dispatch", async () => await Calls.TakeYesAsync(Yes(Ride99, Offer1, Cab12)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such ride");
        ThenNothingCaused();
    }

    // The request that a call of Fleet's brings. See ReceiveOfferSpecs in Fleet for why the act is not the call itself
    private static CabYes Yes(Guid ride, Guid offer, Guid cab) => new() { RideId = $"{ride}", OfferId = $"{offer}", CabId = $"{cab}" };

    [StepText("Dispatch confirms the ride to cab 12")]
    private void ThenDispatchConfirms(DateTimeOffset sentAt)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch confirms the ride to cab 12");
        Check("confirmation", new RideConfirmation
        {
            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Address = "1 Quay Street", SentAt = sentAt.ToTimestamp()
        }, Fleet.Confirmations.Count == 1 ? Fleet.Confirmations[0] : null);
        Check("releases", 0, Fleet.Releases.Count);
    }

    [StepText("Dispatch releases cab 12: {reason}")]
    private void ThenDispatchReleasesCab12(string reason, DateTimeOffset sentAt)
    {
        using var step = ScenarioRecorder.Step("Then", $"Dispatch releases cab 12: {reason}");
        Check("release", new CabRelease
        {
            CabId = $"{Cab12}", OfferId = $"{Offer1}", RideId = $"{Ride1}", Reason = reason, SentAt = sentAt.ToTimestamp()
        }, Fleet.Releases.Count == 1 ? Fleet.Releases[0] : null);
        Check("confirmations", 0, Fleet.Confirmations.Count);
    }

    [StepText("Dispatch tells no cab anything")]
    private void ThenDispatchTellsNoCab()
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch tells no cab anything");
        Check("confirmations and releases", 0, Fleet.Confirmations.Count + Fleet.Releases.Count);
    }
}
