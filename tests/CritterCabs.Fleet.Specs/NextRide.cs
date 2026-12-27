using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using JasperFx.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Runtime;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// A cab keeps nothing of its last ride for the next one. Otherwise the next driver would get no address, or could not be
/// released. No slice says so, since each is about one ride, so this is a test and not a spec of the Event Model.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class NextRide(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task A_cab_s_next_ride_is_confirmed_and_released_as_the_first_was()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 5)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 20)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 30, 30), Jan(4, 8, 30)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 30, 10)));
        GivenTheTimeIs(Jan(4, 8, 30, 11));

        var bus = new MessageBus(AlbaHost.Services.GetRequiredService<IWolverineRuntime>());
        await bus.PublishAsync(new ConfirmRide(Cab12, Offer2, Ride2, "2 Quay Street", Jan(4, 8, 30, 11)));
        await bus.PublishAsync(new ReleaseCab(Cab12, Offer2, Ride2, "Customer cancelled", Jan(4, 8, 30, 11)));

        await Assert.That(LastEventsAsync).Eventually(events => events.IsEqualTo("RideConfirmed, CabReleased"), 10.Seconds());
    }

    private async Task<string> LastEventsAsync()
    {
        await using var session = AlbaHost.Services.GetRequiredService<IDocumentStore>().QuerySession();
        return string.Join(", ", (await session.Events.FetchStreamAsync(Cab12)).Skip(9).Select(e => e.EventType.Name));
    }
}
