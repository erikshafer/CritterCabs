using CritterCabs.Dispatch.CabRide;
using Marten.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine.Runtime;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What a ride does with two messages at the same instant, with one message twice, and with one that can't be saved. No slice
/// says so, so these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
public class TwiceOrAtOnce(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    // Only one of the two is saved. The other is handled again, with the ride as it is then
    [Test]
    public async Task A_lapse_loses_to_a_cancellation()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        WhileActingOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 36)));

        await WhenReceived(new LapseOffer(Ride1, Offer1));

        ThenHandled<LapseOffer>();
        ThenNotDeadLettered<LapseOffer>();
        ThenNothingCaused();
    }

    // Only one of the two is saved here too, and the endpoint runs again. The cab would keep the ride otherwise
    [Test]
    public async Task A_cancel_that_loses_to_a_yes_frees_the_cab()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        WhileActingOn<Ride>(Ride1, new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 11)));
        ThenDispatchReleasesCab12("Customer cancelled", sentAt: Jan(4, 8, 0, 11));
    }

    // The customer is on board, and hears it
    [Test]
    public async Task A_cancel_that_loses_to_a_pick_up_is_refused()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));
        WhileActingOn<Ride>(Ride1, new RideStarted(Ride1, Cab12, Jan(4, 8, 10)));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenRefusedWith("The customer is on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    // The offer is over by then, so there is no cab to tell
    [Test]
    public async Task A_cancel_that_loses_to_a_lapse_still_counts()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        WhileActingOn<Ride>(Ride1, new OfferLapsed(Ride1, Offer1, Cab12, Jan(4, 8, 0, 36)));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenEventsOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 0, 36)));
        ThenDispatchTellsNoCab();
    }

    // The customer taps twice
    [Test]
    public async Task The_second_of_two_cancels_changes_nothing()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)),
            new RideAssigned(Ride1, Cab12, 12, Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 4));
        WhileActingOn<Ride>(Ride1, new RideCancelled(Ride1, "Customer cancelled", Jan(4, 8, 4)));

        await WhenPosted(new CancelRide(Ride1, "Customer cancelled"));

        ThenResponseIs(204);
        ThenNothingCaused();
        ThenDispatchTellsNoCab();
    }

    // It can lose to another message, be tried again and lose to the next. After four in a row it is tried again every
    // 5 seconds. In the dead letters, a yes would leave its cab claimed
    [Test]
    public async Task A_yes_that_loses_four_times_is_taken_later()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        NextSave.Losses = 4;

        await PublishAsync(new AssignRide(Ride1, Offer1, Cab12));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
        GivenTheTimeIs(Jan(4, 8, 0, 16));
        await Assert.That(() => Fleet.Confirmations.Count).Eventually(confirmations => confirmations.IsEqualTo(1), TimeSpan.FromSeconds(20));
        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((0, 0)), TimeSpan.FromSeconds(5));
    }

    // Or a second cab would come to the same door
    [Test]
    public async Task An_answer_of_Fleet_s_that_comes_twice_makes_one_offer()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 1));

        await WhenReceived(new FleetAnswered(Ride1, new CabFound(Cab7, 7)));

        ThenHandled<FleetAnswered>();
        ThenNothingCaused();
    }

    // In the dead letters, the timer would leave its ride with an open offer for ever. A message is stopped after a minute, also
    // one that the PC slept through
    [Test]
    [Arguments("PostgreSQL is away")]
    [Arguments("PostgreSQL is away, says Marten")]
    [Arguments("It took a minute")]
    public async Task A_lapse_waits_for_as_long_as_it_can_t_be_saved(string why)
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        var away = new NpgsqlException("Exception while reading from stream", new EndOfStreamException());
        NextSave.Fails = why switch
        {
            "It took a minute" => new OperationCanceledException(),
            "PostgreSQL is away, says Marten" => new MartenCommandException(new NpgsqlCommand(), away),
            _ => away
        };

        await PublishAsync(new LapseOffer(Ride1, Offer1));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(5));
    }

    // Each try counts, also one that failed since the database was away. In the dead letters, a yes would leave its cab claimed
    [Test]
    public async Task A_yes_that_waited_for_the_database_can_still_lose_and_is_taken_later()
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        var now = Jan(4, 8, 0, 11);
        GivenTheTimeIs(now);
        NextSave.Fails = new NpgsqlException("away", new EndOfStreamException());
        await PublishAsync(new AssignRide(Ride1, Offer1, Cab12));

        for (var outage = 1; outage <= 5; outage++)
        {
            await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
            if (outage < 5) NextSave.Fails = new NpgsqlException("away", new EndOfStreamException());
            else NextSave.Losses = 1;
            GivenTheTimeIs(now = now.AddSeconds(6));
            await Assert.That(() => NextSave is { Fails: null, Losses: 0 }).Eventually(tried => tried.IsTrue(), TimeSpan.FromSeconds(20));
        }

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(10));
        GivenTheTimeIs(now.AddSeconds(6));
        await Assert.That(() => Fleet.Confirmations.Count).Eventually(confirmations => confirmations.IsEqualTo(1), TimeSpan.FromSeconds(20));
        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((0, 0)), TimeSpan.FromSeconds(5));
    }

    private IWolverineRuntime Runtime => AlbaHost.Services.GetRequiredService<IWolverineRuntime>();

    // Not with a step: that would wait until the message is handled
    private Task PublishAsync(object message) => new MessageBus(Runtime).PublishAsync(message).AsTask();

    private async Task<(int Waiting, int Dead)> CountAsync()
    {
        var counts = await Runtime.Storage.Admin.FetchCountsAsync();
        return (counts.Scheduled, counts.DeadLetter);
    }
}
