using System.Net;
using System.Net.Sockets;
using Alba;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.ServiceDefaults;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Wolverine;
using Wolverine.Configuration;
using Wolverine.Runtime;
using Wolverine.Runtime.Handlers;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// A ride goes on when Fleet does not answer, and when Dispatch itself stops. No slice says so, so these are tests and not
/// specs of the Event Model.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class WithoutFleet(DispatchHost dispatch)
{
    private static readonly AskForCab Ask = new(Ride1, "Harbour", [], []);

    [Test]
    public async Task Fleet_that_is_down_has_no_cab()
    {
        using var port = new TcpListener(IPAddress.Loopback, 0);
        port.Start();
        var address = port.LocalEndpoint;
        port.Stop(); // Nobody listens there now

        await Assert.That(await AskAsync(address)).IsEqualTo(new FleetAnswered(Ride1, null));
    }

    [Test]
    public async Task Fleet_that_says_nothing_has_no_cab()
    {
        using var port = new TcpListener(IPAddress.Loopback, 0);
        port.Start(); // It takes the call and never answers

        await Assert.That(await AskAsync(port.LocalEndpoint).WaitAsync(Calls.LongestWait * 2)).IsEqualTo(new FleetAnswered(Ride1, null));
    }

    // It is worth sending only until its time is over. Then the ride lets it lapse
    [Test]
    [Arguments(29, true)]
    [Arguments(30, false)]
    [Arguments(31, false)]
    public async Task An_offer_that_does_not_reach_Fleet_is_sent_again_until_its_time_is_over(int second, bool again)
    {
        var offer = new SendOffer(Ride1, Offer1, Cab12, "Harbour", Jan(4, 8, 0, 30));
        using var channel = GrpcChannel.ForAddress("http://127.0.0.1:1"); // Nobody listens there

        var next = await SendOfferHandler.Handle(offer, new FleetCalls.FleetCallsClient(channel), new StoppedAt(Jan(4, 8, 0, second)), NullLogger.Instance, CancellationToken.None);

        await Assert.That(next.Select(message => message is DeliveryMessage<SendOffer> later ? (later.Message, later.Options.ScheduledTime) : default))
            .IsEquivalentTo(again ? [(offer, Jan(4, 8, 0, second + 2))] : Array.Empty<(SendOffer, DateTimeOffset?)>());
    }

    // The ride looks for the next cab at once
    [Test]
    public async Task An_offer_that_Fleet_refuses_is_a_no()
    {
        var offer = new SendOffer(Ride1, Offer1, Cab12, "Harbour", Jan(4, 8, 0, 30));
        var fleet = new FakeFleet { Refuses = "Cab 12 has another offer" };

        var next = await SendOfferHandler.Handle(offer, fleet, new StoppedAt(Jan(4, 8, 0)), NullLogger.Instance, CancellationToken.None);

        await Assert.That(next.Single()).IsEqualTo(new TurnDownOffer(Ride1, Offer1, Cab12, "Fleet"));
    }

    // The cab waits for either, and nobody else would send it again. The first two are what Fleet refuses, and would refuse for ever
    [Test]
    [Arguments(typeof(SendConfirmation))]
    [Arguments(typeof(SendRelease))]
    public async Task What_Dispatch_tells_a_cab_is_sent_until_Fleet_has_answered(Type message)
    {
        var handlers = dispatch.Host.Services.GetRequiredService<HandlerGraph>();
        handlers.HandlerFor(message); // It gets its rules here, unless a message has come before
        var chain = handlers.ChainFor(message)!;

        await Assert.That(TriesAgain(chain, new KeyNotFoundException("There is no such cab"))).IsFalse();
        await Assert.That(TriesAgain(chain, new ArgumentException("\"12\" is not an id"))).IsFalse();
        foreach (var failure in new Exception[] { new RpcException(Status.DefaultCancelled), new TimeoutException(), new OperationCanceledException(), new NpgsqlException() })
            await Assert.That(TriesAgain(chain, failure)).IsTrue().Because(failure.GetType().Name);

        static bool TriesAgain(HandlerChain chain, Exception failure) =>
            chain.Failures.Any(rule => rule.TryCreateContinuation(failure, new Envelope { Attempts = 10_000 }, out _));
    }

    private class StoppedAt(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    // It would answer customers, and lose each ride's search to the dead letters
    [Test]
    public async Task Dispatch_without_Fleet_s_address_does_not_start() =>
        await Assert.That(async () => await AlbaHost.For<Program>(builder => builder.UseSetting("ConnectionStrings:Dispatch", "Host=nowhere")))
            .Throws<InvalidOperationException>().WithMessage("Fleet's address is missing. It is the setting Services:Fleet");

    // In memory, it would end with the process. The second is for a save that PostgreSQL finished, and could not say so
    [Test]
    public async Task A_message_that_Dispatch_sends_itself_is_saved()
    {
        var runtime = dispatch.Host.Services.GetRequiredService<IWolverineRuntime>();

        var queue = new MessageBus(runtime).PreviewSubscriptions(Ask).Single().Destination!;

        await Assert.That(runtime.Endpoints.EndpointFor(queue)!.Mode).IsEqualTo(EndpointMode.Durable);
        await Assert.That(runtime.Options.Durability.InboxStaleTime).IsEqualTo(TimeSpan.FromMinutes(1));
    }

    private static async Task<FleetAnswered> AskAsync(EndPoint address)
    {
        using var channel = GrpcChannel.ForAddress($"http://{address}");
        return await AskForCabHandler.Handle(Ask, new FleetCalls.FleetCallsClient(channel), NullLogger.Instance, CancellationToken.None);
    }
}
