using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RecordPickUp.
/// </summary>
public record RecordPickUp(Guid RideId, Guid CabId, DateTimeOffset PickedUpAt);

/// <summary>
/// emitted by RecordPickUp.
/// consumed by RideStatus.
/// </summary>
public record RideStarted(Guid RideId, Guid CabId, DateTimeOffset StartedAt);

/// <summary>
/// Sends a cab's pick-up on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
/// ride.
/// </summary>
public static class CabPickUpHandler
{
    public static void Validate(CabPickUp pickUp)
    {
        Calls.CheckIds(pickUp.RideId, pickUp.CabId);
        if (pickUp.PickedUpAt is null) throw new ArgumentException("The time of the pick-up is missing");
    }

    public static async Task<(Empty, RecordPickUp)> Handle(CabPickUp pickUp, IDocumentSession session, CancellationToken token)
    {
        var command = new RecordPickUp(Guid.Parse(pickUp.RideId), Guid.Parse(pickUp.CabId), pickUp.PickedUpAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}
