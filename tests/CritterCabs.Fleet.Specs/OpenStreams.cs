using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What a stream to a terminal does when something goes wrong, and what it leaves out. What it sends is held by the specs of See
/// the terminal.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class OpenStreams(FleetHost fleet) : FleetSpec(fleet)
{
    private readonly FleetHost _fleet = fleet;
    private IDocumentStore Store => _fleet.Host.Services.GetRequiredService<IDocumentStore>();

    // At a set time, since the offer here would be over by the real clock one day
    [Before(Test)]
    public Task ACabOnShift()
    {
        GivenTheTimeIs(Jan(4, 8, 0));
        return SaveAsync(
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
    }

    [Test]
    public async Task A_cab_that_Fleet_does_not_know_is_not_found()
    {
        using var stream = _fleet.Watch($"{Cab99}");

        var refusal = await Assert.That(async () => { await stream.NextAsync(TimeSpan.FromSeconds(3)); }).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.NotFound);
        await Assert.That(refusal.Status.Detail).IsEqualTo("There is no such cab");
    }

    [Test]
    public async Task A_screen_that_has_not_changed_is_not_sent_again()
    {
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Free");

        await using var session = Store.LightweightSession();
        session.Events.Append(Cab12, new ZoneEntered(Cab12, Shift1, "Station", Jan(4, 7, 40)));
        ScreenBell.Ring(session, Cab12); // Which a position doesn't do by itself
        await session.SaveChangesAsync();

        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(1))).IsNull();
    }

    // The specs send no screen with either
    [Test]
    public async Task The_address_and_the_notice_come_too()
    {
        await SaveAsync(Offer, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)), new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(3)))
            .IsEqualTo(new ScreenShown { Status = "On the way", RideId = $"{Ride1}", Zone = "Harbour", Address = "1 Quay Street" });

        await SaveAsync(new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        await Assert.That(await stream.NextAsync(TimeSpan.FromSeconds(3))).IsEqualTo(new ScreenShown { Status = "Free", Notice = "Customer cancelled" });
    }

    // The offer is saved while nobody listens. Fleet listens again after a second, and then every stream looks
    [Test]
    public async Task An_offer_comes_though_the_connection_to_PostgreSQL_was_cut()
    {
        using var stream = _fleet.Watch($"{Cab12}");
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Free");

        await using var session = Store.QuerySession();
        var cut = await session.QueryAsync<bool>("select pg_terminate_backend(pid) from pg_stat_activity where query = 'listen screens'");
        await SaveAsync(Offer);

        await Assert.That(cut).IsEquivalentTo([true]);
        await Assert.That((await stream.NextAsync(TimeSpan.FromSeconds(3)))?.Status).IsEqualTo("Offer");
    }

    // With a bell that listens to nothing
    [Test]
    public async Task An_offer_comes_within_5_seconds_though_its_ring_is_lost()
    {
        await using var screens = Screens(new Lifetime()).GetAsyncEnumerator();
        await Assert.That(await screens.MoveNextAsync()).IsTrue();

        await SaveAsync(Offer);

        await Assert.That(await screens.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(7))).IsTrue();
        await Assert.That(screens.Current.Status).IsEqualTo("Offer");
    }

    // The stream waits for the second at which the offer is over, but no longer than 5 seconds at a time
    [Test]
    public async Task A_change_during_an_offer_comes_within_5_seconds_though_its_ring_is_lost()
    {
        await SaveAsync(Offer);
        await using var screens = Screens(new Lifetime()).GetAsyncEnumerator();
        await Assert.That(await screens.MoveNextAsync()).IsTrue();

        await SaveAsync(new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0)));

        await Assert.That(await screens.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(7))).IsTrue();
        await Assert.That(screens.Current).IsEqualTo(new ScreenShown { Status = "Free", Notice = "Customer cancelled" });
    }

    // Or a copy of Fleet that is told to stop would wait half a minute for the terminals
    [Test]
    public async Task A_stream_ends_when_Fleet_stops()
    {
        var fleet = new Lifetime();
        await using var screens = Screens(fleet).GetAsyncEnumerator();
        await Assert.That(await screens.MoveNextAsync()).IsTrue();

        fleet.StopApplication();

        await Assert.That(await screens.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(1))).IsFalse();
    }

    private static OfferReceived Offer => new(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0));

    private IAsyncEnumerable<ScreenShown> Screens(Lifetime fleet)
    {
        var bell = new ScreenBell(new ConfigurationBuilder().Build(), NullLogger<ScreenBell>.Instance);
        return ScreenWantedHandler.Handle(new ScreenWanted { CabId = $"{Cab12}" }, bell, Store, _fleet.Host.Services.GetRequiredService<TimeProvider>(), fleet, CancellationToken.None);
    }

    private async Task SaveAsync(params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.Append(Cab12, events);
        await session.SaveChangesAsync();
    }

    private class Lifetime : IHostApplicationLifetime
    {
        private readonly CancellationTokenSource _stopping = new();

        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopping => _stopping.Token;
        public CancellationToken ApplicationStopped => CancellationToken.None;
        public void StopApplication() => _stopping.Cancel();
    }
}
