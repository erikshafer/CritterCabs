using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of AssignRide.
/// </summary>
public record AssignRide(Guid RideId, Guid OfferId, Guid CabId);

/// <summary>
/// emitted by AssignRide.
/// consumed by RideStatus.
/// </summary>
public record RideAssigned(Guid RideId, Guid CabId, int CabNumber, DateTimeOffset AssignedAt);

/// <summary>
/// Sends a cab's yes on to the ride, which decides. The call is answered once that message is saved, and does not wait for the
/// ride.
/// </summary>
public static class CabYesHandler
{
    public static void Validate(CabYes yes) => Calls.CheckIds(yes.RideId, yes.OfferId, yes.CabId);

    public static async Task<(Empty, AssignRide)> Handle(CabYes yes, IDocumentSession session, CancellationToken token)
    {
        var command = new AssignRide(Guid.Parse(yes.RideId), Guid.Parse(yes.OfferId), Guid.Parse(yes.CabId));

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}

/// <summary>
/// Tells the cab that the ride is its own, and where the customer waits.
/// </summary>
public record SendConfirmation(Guid RideId, Guid OfferId, Guid CabId, string Address);

/// <summary>
/// Tells the cab that the ride is not its own, or no longer.
/// </summary>
public record SendRelease(Guid RideId, Guid OfferId, Guid CabId, string Reason);

/// <summary>
/// Brings Dispatch's word to Fleet. The ride hands it to an ordinary handler, as it does an offer.
/// </summary>
public static class TellCabHandler
{
    // The cab waits for this, and nobody sends it again. So it has no last second, as an offer has
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendConfirmation message, FleetCalls.FleetCallsClient fleet, TimeProvider time, CancellationToken token) =>
        await fleet.ConfirmRideAsync(new RideConfirmation
        {
            CabId = message.CabId.ToString(),
            OfferId = message.OfferId.ToString(),
            RideId = message.RideId.ToString(),
            Address = message.Address,
            SentAt = time.GetUtcNow().ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);

    public static async Task Handle(SendRelease message, FleetCalls.FleetCallsClient fleet, TimeProvider time, CancellationToken token) =>
        await fleet.ReleaseCabAsync(new CabRelease
        {
            CabId = message.CabId.ToString(),
            OfferId = message.OfferId.ToString(),
            RideId = message.RideId.ToString(),
            Reason = message.Reason,
            SentAt = time.GetUtcNow().ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
