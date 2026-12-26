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

    // In the dead letters, the timer would leave its ride with an open offer for ever
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task A_lapse_waits_for_a_database_that_is_away(bool marten)
    {
        await GivenEvents<Ride>(Ride1,
            new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)),
            new RideOffered(Ride1, Offer1, Cab12, 12, Jan(4, 8, 0, 30)));
        GivenTheTimeIs(Jan(4, 8, 0, 36));
        var away = new NpgsqlException("Exception while reading from stream", new EndOfStreamException());
        NextSave.Fails = marten ? new MartenCommandException(new NpgsqlCommand(), away) : away;

        // Not with a step: that would wait until the message is handled
        var runtime = AlbaHost.Services.GetRequiredService<IWolverineRuntime>();
        await new MessageBus(runtime).PublishAsync(new LapseOffer(Ride1, Offer1));

        await Assert.That(async () => await CountAsync()).Eventually(count => count.IsEqualTo((1, 0)), TimeSpan.FromSeconds(5));

        async Task<(int Waiting, int Dead)> CountAsync()
        {
            var counts = await runtime.Storage.Admin.FetchCountsAsync();
            return (counts.Scheduled, counts.DeadLetter);
        }
    }
}
