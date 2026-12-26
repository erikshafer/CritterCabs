using System.Net.Http.Json;
using Alba;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Runtime;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A customer's request in Dispatch ends as an offer in a cab of Fleet. What each side does with it is held by the specs of the
/// two slices. Here it is what crosses.
/// </summary>
[ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
[NotInParallel]
public class OfferingARide(BothServices services)
{
    private readonly Guid _ride = Guid.CreateVersion7();
    private readonly Guid _cab = Guid.CreateVersion7();
    private IEvent[] _dispatch = [];
    private IEvent[] _fleet = [];

    [Before(Test)]
    public async Task RequestARide()
    {
        await Fleet.Advanced.ResetAllData();
        await using var session = Fleet.LightweightSession();
        session.Events.StartStream<Cab>(_cab,
            new CabCommissioned(_cab, 12, DateTimeOffset.UtcNow),
            new ShiftStarted(_cab, 12, Guid.CreateVersion7(), Guid.CreateVersion7(), 4, "Harbour", DateTimeOffset.UtcNow));
        await session.SaveChangesAsync();

        using var dispatch = services.Dispatch.GetTestClient();
        (await dispatch.PostAsJsonAsync("/rides", new RequestRide(_ride, "Harbour", "1 Quay Street"))).EnsureSuccessStatusCode();

        await Assert.That(async () => (_fleet = await EventsAsync(Fleet, _cab)).Length).Eventually(events => events.IsEqualTo(3), TimeSpan.FromSeconds(20));
        _dispatch = await EventsAsync(Dispatch, _ride);
    }

    // Its messages, that is. Or the ride would look for a cab again while another test asks Fleet
    [After(Test)]
    public Task ForgetTheRide() => services.Dispatch.Services.GetRequiredService<IWolverineRuntime>().Storage.Admin.ClearAllAsync();

    [Test]
    public async Task The_cab_gets_the_offer_that_Dispatch_made()
    {
        var made = (RideOffered)_dispatch.Last().Data;
        var received = (OfferReceived)_fleet.Last().Data;

        await Assert.That(made).IsEqualTo(new RideOffered(_ride, made.OfferId, _cab, 12, made.HoldsUntil));
        await Assert.That(received).IsEqualTo(new OfferReceived(_cab, made.OfferId, _ride, "Harbour", received.HoldsUntil, received.OfferedAt));
        await Assert.That(received.HoldsUntil).IsEqualTo(made.HoldsUntil).Within(TimeSpan.FromMilliseconds(1));
    }

    [Test]
    public async Task Every_event_says_which_request_it_belongs_to_and_which_message_caused_it()
    {
        var offered = _dispatch.Last();
        var received = _fleet.Last();

        await Assert.That(offered.CorrelationId).IsNotNullOrEmpty();
        await Assert.That(new[] { _dispatch.First().CorrelationId, received.CorrelationId }).IsEquivalentTo([offered.CorrelationId, offered.CorrelationId]);
        await Assert.That(offered.CausationId).IsNotNullOrEmpty();
        await Assert.That(received.CausationId).IsNotNullOrEmpty().And.IsNotEqualTo(offered.CausationId);
    }

    private IDocumentStore Dispatch => services.Dispatch.Services.GetRequiredService<IDocumentStore>();
    private IDocumentStore Fleet => services.Fleet.Services.GetRequiredService<IDocumentStore>();

    private static async Task<IEvent[]> EventsAsync(IDocumentStore store, Guid stream)
    {
        await using var session = store.QuerySession();
        return [.. await session.Events.FetchStreamAsync(stream)];
    }
}
