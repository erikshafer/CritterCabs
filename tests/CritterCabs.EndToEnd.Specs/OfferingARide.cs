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
using Wolverine;
using Wolverine.Runtime;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A customer's request in Dispatch ends as an offer in a cab of Fleet, the driver's yes goes back, and Dispatch's answer to it
/// comes. So do the pick-up and the drop-off. A no sends the ride to the next cab, and a cancel frees the cab. What each side does
/// with these is held by the specs of the slices. Here it is what crosses.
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

    [Test]
    public async Task A_yes_gets_the_ride_and_the_customer_s_address()
    {
        await SayYesAsync();

        var confirmed = (RideConfirmed)await NextInFleetAsync();
        var assigned = (RideAssigned)(await EventsAsync(Dispatch, _ride)).Last().Data;

        await Assert.That(confirmed).IsEqualTo(new RideConfirmed(_cab, _ride, "1 Quay Street", confirmed.ConfirmedAt));
        await Assert.That(assigned).IsEqualTo(new RideAssigned(_ride, _cab, 12, assigned.AssignedAt));
        await Assert.That(_fleet[^2..].Select(e => e.CorrelationId).Append((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).Distinct().Count()).IsEqualTo(1);
    }

    [Test]
    public async Task A_yes_that_comes_too_late_frees_the_cab()
    {
        var offer = (RideOffered)_dispatch.Last().Data;
        await new MessageBus(services.Dispatch.Services.GetRequiredService<IWolverineRuntime>()).InvokeAsync(new LapseOffer(_ride, offer.OfferId));

        await SayYesAsync();

        var released = (CabReleased)await NextInFleetAsync();
        await Assert.That(released).IsEqualTo(new CabReleased(_cab, _ride, "Too late", released.ReleasedAt));
    }

    [Test]
    public async Task A_no_sends_the_ride_to_the_next_cab()
    {
        var next = Guid.CreateVersion7();
        await using var session = Fleet.LightweightSession();
        session.Events.StartStream<Cab>(next,
            new CabCommissioned(next, 7, DateTimeOffset.UtcNow),
            new ShiftStarted(next, 7, Guid.CreateVersion7(), Guid.CreateVersion7(), 9, "Harbour", DateTimeOffset.UtcNow));
        await session.SaveChangesAsync();
        var offer = ((OfferReceived)_fleet.Last().Data).OfferId;
        using var terminal = services.Terminal();

        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/offers/{offer}/decline", new DeclineOffer(_cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();

        await Assert.That(async () => (await EventsAsync(Fleet, next)).Last().Data is OfferReceived received ? received.RideId : Guid.Empty)
            .Eventually(ride => ride.IsEqualTo(_ride), TimeSpan.FromSeconds(20));
        var turnedDown = (await EventsAsync(Dispatch, _ride)).Select(e => e.Data).OfType<OfferTurnedDown>().Single();
        await Assert.That(turnedDown).IsEqualTo(new OfferTurnedDown(_ride, offer, _cab, "Driver", turnedDown.TurnedDownAt));
    }

    [Test]
    [Arguments(false, "Customer cancelled")]
    [Arguments(true, "Cab can't come")]
    public async Task A_cancel_frees_the_cab(bool hasTheRide, string why)
    {
        if (hasTheRide)
        {
            await SayYesAsync();
            await NextInFleetAsync();
        }

        using var customer = services.Dispatch.GetTestClient();
        (await customer.PostAsJsonAsync($"/rides/{_ride}/cancel", new CancelRide(_ride, why))).EnsureSuccessStatusCode();

        await Assert.That(async () => (await EventsAsync(Fleet, _cab)).Last().Data is CabReleased released ? released.Reason : "")
            .Eventually(reason => reason.IsEqualTo(why), TimeSpan.FromSeconds(20));
        await Assert.That(await LastInDispatchAsync()).IsTypeOf<RideCancelled>();
    }

    [Test]
    public async Task A_pick_up_starts_the_ride()
    {
        var sentAt = await PickUpAsync();

        var pickedUp = (await EventsAsync(Fleet, _cab)).Last();
        await Assert.That(pickedUp.Data).IsEqualTo(new CustomerPickedUp(_cab, _ride, sentAt));
        await Assert.That((await EventsAsync(Dispatch, _ride)).Last().CorrelationId).IsEqualTo(pickedUp.CorrelationId);
    }

    [Test]
    public async Task A_drop_off_completes_the_ride()
    {
        await PickUpAsync();
        var sentAt = DateTimeOffset.UtcNow;
        using var terminal = services.Terminal();

        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/rides/{_ride}/drop-off", new DropOffCustomer(_cab, _ride, sentAt))).EnsureSuccessStatusCode();

        await Assert.That(LastInDispatchAsync).Eventually(last => last.IsEqualTo(new RideCompleted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
        await Assert.That((await EventsAsync(Fleet, _cab)).Last().Data).IsEqualTo(new CustomerDroppedOff(_cab, _ride, sentAt));
    }

    /// <summary>Goes on once Dispatch has it. Gives the time that the terminal sent</summary>
    private async Task<DateTimeOffset> PickUpAsync()
    {
        await SayYesAsync();
        await NextInFleetAsync();
        var sentAt = DateTimeOffset.UtcNow;
        using var terminal = services.Terminal();
        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/rides/{_ride}/pick-up", new PickUpCustomer(_cab, _ride, sentAt))).EnsureSuccessStatusCode();

        await Assert.That(LastInDispatchAsync).Eventually(last => last.IsEqualTo(new RideStarted(_ride, _cab, sentAt)), TimeSpan.FromSeconds(20));
        return sentAt;
    }

    private async Task<object> LastInDispatchAsync() => (await EventsAsync(Dispatch, _ride)).Last().Data;

    private async Task SayYesAsync()
    {
        var offer = ((OfferReceived)_fleet.Last().Data).OfferId;
        using var terminal = services.Terminal();
        (await terminal.PostAsJsonAsync($"/cabs/{_cab}/offers/{offer}/accept", new AcceptOffer(_cab, offer, DateTimeOffset.UtcNow))).EnsureSuccessStatusCode();
    }

    /// <summary>What the cab has after its driver's yes</summary>
    private async Task<object> NextInFleetAsync()
    {
        await Assert.That(async () => (_fleet = await EventsAsync(Fleet, _cab)).Length).Eventually(events => events.IsEqualTo(5), TimeSpan.FromSeconds(20));
        return _fleet.Last().Data;
    }

    private IDocumentStore Dispatch => services.Dispatch.Services.GetRequiredService<IDocumentStore>();
    private IDocumentStore Fleet => services.Fleet.Services.GetRequiredService<IDocumentStore>();

    private static async Task<IEvent[]> EventsAsync(IDocumentStore store, Guid stream)
    {
        await using var session = store.QuerySession();
        return [.. await session.Events.FetchStreamAsync(stream)];
    }
}
