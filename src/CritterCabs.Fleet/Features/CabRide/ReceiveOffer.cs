using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using Marten;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ReceiveOffer.
/// </summary>
public record ReceiveOffer(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset SentAt);

/// <summary>
/// emitted by ReceiveOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferReceived(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset OfferedAt);

/// <summary>
/// Checks an offer against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The answer goes out once that message is saved, and does not wait for the cab.
/// </summary>
public static class RideOfferHandler
{
    public static void Validate(RideOffer offer)
    {
        if (new[] { offer.CabId, offer.OfferId, offer.RideId }.FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong)
            throw new ArgumentException($"\"{wrong}\" is not an id");

        if (offer.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
        if (offer.HoldsUntil is null || offer.SentAt is null) throw new ArgumentException("An offer needs both of its times");
    }

    public static async Task<(OfferAnswer, ReceiveOffer?)> Handle(RideOffer offer, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var command = new ReceiveOffer(Guid.Parse(offer.CabId), Guid.Parse(offer.OfferId), Guid.Parse(offer.RideId),
            offer.Zone, offer.HoldsUntil.ToDateTimeOffset(), offer.SentAt.ToDateTimeOffset());

        return await session.LoadAsync<Cab>(command.CabId, token) switch
        {
            null => (Refused("There is no such cab"), null),
            var cab when cab.WhyNot(command, time.GetUtcNow()) is { } reason => (Refused(reason), null),
            _ => (new OfferAnswer(), command)
        };
    }

    private static OfferAnswer Refused(string reason) => new() { Refusal = reason };
}
