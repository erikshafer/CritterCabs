using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of TurnDownOffer.
/// </summary>
public record TurnDownOffer(Guid RideId, Guid OfferId, Guid CabId, string TurnedDownBy);

/// <summary>
/// emitted by TurnDownOffer.
/// </summary>
public record OfferTurnedDown(Guid RideId, Guid OfferId, Guid CabId, string TurnedDownBy, DateTimeOffset TurnedDownAt);

/// <summary>
/// Sends a cab's no on to the ride, as the yes in <see cref="CabYesHandler" />.
/// </summary>
public static class CabNoHandler
{
    public static void Validate(CabNo no) => Calls.CheckIds(no.RideId, no.OfferId, no.CabId);

    public static async Task<(Empty, TurnDownOffer)> Handle(CabNo no, IDocumentSession session, CancellationToken token)
    {
        var command = new TurnDownOffer(Guid.Parse(no.RideId), Guid.Parse(no.OfferId), Guid.Parse(no.CabId),
            no.DriverSaidNo ? "Driver" : "Fleet");

        if (!await session.CheckExistsAsync<Ride>(command.RideId, token)) throw new KeyNotFoundException("There is no such ride");
        return (new Empty(), command);
    }
}
