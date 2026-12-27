using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ConfirmRide.
/// </summary>
public record ConfirmRide(Guid CabId, Guid OfferId, Guid RideId, string Address, DateTimeOffset SentAt);

/// <summary>
/// emitted by ConfirmRide.
/// consumed by TerminalScreen.
/// </summary>
public record RideConfirmed(Guid CabId, Guid RideId, string Address, DateTimeOffset ConfirmedAt);

/// <summary>
/// Sends Dispatch's word on to the cab, which decides. The call is answered once that message is saved, and does not wait for
/// the cab.
/// </summary>
public static class RideConfirmationHandler
{
    public static void Validate(RideConfirmation confirmation)
    {
        Calls.CheckIds(confirmation.CabId, confirmation.OfferId, confirmation.RideId);
        if (confirmation.Address.Length == 0) throw new ArgumentException("The ride's address is missing");
        if (confirmation.SentAt is null) throw new ArgumentException("The sent time is missing");
    }

    public static async Task<(Empty, ConfirmRide)> Handle(RideConfirmation confirmation, IDocumentSession session, CancellationToken token)
    {
        var command = new ConfirmRide(Guid.Parse(confirmation.CabId), Guid.Parse(confirmation.OfferId),
            Guid.Parse(confirmation.RideId), confirmation.Address, confirmation.SentAt.ToDateTimeOffset());

        if (!await session.CheckExistsAsync<Cab>(command.CabId, token)) throw new KeyNotFoundException("There is no such cab");
        return (new Empty(), command);
    }
}
