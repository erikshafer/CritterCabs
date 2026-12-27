using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Marten;
using Wolverine.Runtime.Handlers;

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
        Calls.CheckIds(offer.CabId, offer.OfferId, offer.RideId);
        if (offer.Zone.Length == 0) throw new ArgumentException("The ride's zone is missing");
        Calls.CheckTime(offer.HoldsUntil, "The time until which the offer holds");
        Calls.CheckTime(offer.SentAt, "The sent time");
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

/// <summary>
/// Tells Dispatch that a cab does not take an offer.
/// </summary>
/// <param name="DriverSaidNo">Not set when another offer was there first, or when the shift ended. Then the cab can be asked again</param>
public record SendNo(Guid RideId, Guid OfferId, Guid CabId, bool DriverSaidNo = false);

public static class SendNoHandler
{
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendNo no, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakeNoAsync(new CabNo
        {
            RideId = no.RideId.ToString(),
            OfferId = no.OfferId.ToString(),
            CabId = no.CabId.ToString(),
            DriverSaidNo = no.DriverSaidNo
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
