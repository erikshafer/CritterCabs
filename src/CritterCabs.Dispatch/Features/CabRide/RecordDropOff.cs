using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RecordDropOff.
/// </summary>
public record RecordDropOff(Guid RideId, Guid CabId, DateTimeOffset DroppedOffAt);

/// <summary>
/// emitted by RecordDropOff.
/// consumed by RideStatus.
/// </summary>
public record RideCompleted(Guid RideId, Guid CabId, DateTimeOffset CompletedAt);

/// <summary>
/// Sends a cab's drop-off on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
/// ride.
/// </summary>
public static class CabDropOffHandler
{
    public static void Validate(CabDropOff dropOff)
    {
        Calls.CheckIds(dropOff.RideId, dropOff.CabId);
        Calls.CheckTime(dropOff.DroppedOffAt, "The time of the drop-off");
    }

    public static async Task<(Empty, RecordDropOff)> Handle(CabDropOff dropOff, IDocumentSession session, CancellationToken token)
    {
        var command = new RecordDropOff(Guid.Parse(dropOff.RideId), Guid.Parse(dropOff.CabId), dropOff.DroppedOffAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}
