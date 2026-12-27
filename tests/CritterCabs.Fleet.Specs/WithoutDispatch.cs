using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using JasperFx;
using JasperFx.Core;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine;
using Wolverine.Configuration;
using Wolverine.Runtime;
using Wolverine.Runtime.Handlers;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// A driver's yes is not lost when Dispatch does not answer, when PostgreSQL is away, or when Fleet itself stops. No slice says
/// so, so these are tests and not specs of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class WithoutDispatch(FleetHost fleet) : FleetSpec(fleet)
{
    private static readonly NpgsqlException Away = new("Exception while reading from stream", new EndOfStreamException());

    // In the dead letters, the cab would have the ride until the office cancels it
    [Test]
    public async Task A_yes_that_does_not_reach_Dispatch_is_sent_again()
    {
        GivenTheTimeIs(Jan(4, 8, 0, 10));
        Dispatch.Fails = new RpcException(new Status(StatusCode.Unavailable, "Dispatch is down"));

        await PublishAsync(new SendYes(Ride1, Offer1, Cab12));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), 5.Seconds());
        GivenTheTimeIs(Jan(4, 8, 0, 11));
        await Assert.That(() => Dispatch.Yeses.Count).Eventually(yeses => yeses.IsEqualTo(1), 20.Seconds());
    }

    // The first answer is the one to a wrong call. The same call would be refused for ever
    [Test]
    [Arguments(typeof(SendYes))]
    [Arguments(typeof(SendNo))]
    [Arguments(typeof(SendPickUp))]
    [Arguments(typeof(SendDropOff))]
    public async Task What_a_cab_says_is_sent_until_Dispatch_has_answered(Type message)
    {
        var handlers = AlbaHost.Services.GetRequiredService<HandlerGraph>();
        handlers.HandlerFor(message); // It gets its rules here, unless a message has come before
        var chain = handlers.ChainFor(message)!;

        await Assert.That(TriesAgain(chain, new KeyNotFoundException("There is no such ride"))).IsFalse();
        await Assert.That(TriesAgain(chain, new ArgumentException("\"f1\" is not an id"))).IsFalse();
        foreach (var failure in new Exception[] { new RpcException(Status.DefaultCancelled), new TimeoutException(), new OperationCanceledException(), Away })
            await Assert.That(TriesAgain(chain, failure)).IsTrue().Because(failure.GetType().Name);

        static bool TriesAgain(HandlerChain chain, Exception failure) =>
            chain.Failures.Any(rule => rule.TryCreateContinuation(failure, new Envelope { Attempts = 10_000 }, out _));
    }

    // The driver says yes and ends the shift 2 seconds later. If the yes had to wait for a later try, the end would pass it, and
    // the yes would be ignored
    [Test]
    public async Task A_yes_keeps_its_turn_while_the_database_is_away()
    {
        await GivenAnOfferAsync();
        (NextSave.Fails, NextSave.More) = (Away, 2);

        await PublishAsync(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));
        await PublishAsync(new EndShift(Cab12, Shift1, Jan(4, 8, 0, 12)));
        await PublishAsync(new EnterZone(Cab12, Shift1, "Station", Jan(4, 8, 0, 14)));

        await Assert.That(LastEventsAsync).Eventually(events => events.IsEqualTo("OfferAccepted, ZoneEntered"), 20.Seconds());
    }

    // A message is stopped after a minute, also one that the PC slept through. And another copy of Fleet can hold the same cab for
    // a moment, and save first
    [Test]
    [Arguments("PostgreSQL is away")]
    [Arguments("It took a minute")]
    [Arguments("Another copy was first")]
    public async Task A_yes_waits_for_as_long_as_it_can_t_be_saved(string why)
    {
        await GivenAnOfferAsync();
        (NextSave.Fails, NextSave.More) = (why switch
        {
            "It took a minute" => new OperationCanceledException(),
            "Another copy was first" => new ConcurrencyException(typeof(Cab), Cab12),
            _ => Away
        }, 5);

        await PublishAsync(new AcceptOffer(Cab12, Offer1, Jan(4, 8, 0, 10)));

        await Assert.That(CountAsync).Eventually(count => count.IsEqualTo((1, 0)), 20.Seconds());
    }

    // In memory, it would end with the process. The second is for a save that PostgreSQL finished, and could not say so
    [Test]
    public async Task What_a_cab_says_is_saved()
    {
        var queue = new MessageBus(Runtime).PreviewSubscriptions(new SendYes(Ride1, Offer1, Cab12)).Single().Destination!;

        await Assert.That(Runtime.Endpoints.EndpointFor(queue)!.Mode).IsEqualTo(EndpointMode.Durable);
        await Assert.That(Runtime.Options.Durability.InboxStaleTime).IsEqualTo(1.Minutes());
    }

    [Test]
    public async Task Fleet_without_Dispatch_s_address_does_not_start() =>
        await Assert.That(async () => await Alba.AlbaHost.For<Program>(builder => builder.UseSetting("ConnectionStrings:Fleet", "Host=nowhere")))
            .Throws<InvalidOperationException>().WithMessage("Dispatch's address is missing. It is the setting Services:Dispatch");

    private IWolverineRuntime Runtime => AlbaHost.Services.GetRequiredService<IWolverineRuntime>();

    private async Task GivenAnOfferAsync()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 10));
    }

    private async Task<string> LastEventsAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        return string.Join(", ", (await session.Events.FetchStreamAsync(Cab12)).Skip(3).Select(e => e.EventType.Name));
    }

    // Not with a step: that would wait until the message is handled
    private Task PublishAsync(object message) => new MessageBus(Runtime).PublishAsync(message).AsTask();

    private async Task<(int Waiting, int Dead)> CountAsync()
    {
        var counts = await Runtime.Storage.Admin.FetchCountsAsync();
        return (counts.Scheduled, counts.DeadLetter);
    }
}
