using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Sends an offer to Fleet, which passes it on to the cab. The ride hands it to an ordinary handler, as it does a search.
/// </summary>
public record SendOffer(Guid RideId, Guid OfferId, Guid CabId, string Zone, DateTimeOffset HoldsUntil);

public static class SendOfferHandler
{
    /// <summary>When an offer that didn't reach Fleet is sent again</summary>
    public static readonly TimeSpan NextTry = TimeSpan.FromSeconds(2);

    // An offer is worth sending only until its time is over. Then the ride lets it lapse, and looks for a cab again. It does
    // so too when the cab ignores it
    public static async Task<OutgoingMessages> Handle(
        SendOffer offer, FleetCalls.FleetCallsClient fleet, TimeProvider time, ILogger logger, CancellationToken token)
    {
        var next = new OutgoingMessages();
        var now = time.GetUtcNow();
        if (offer.HoldsUntil <= now) return next;

        try
        {
            var answer = await fleet.OfferRideAsync(new RideOffer
            {
                OfferId = offer.OfferId.ToString(),
                RideId = offer.RideId.ToString(),
                CabId = offer.CabId.ToString(),
                Zone = offer.Zone,
                HoldsUntil = offer.HoldsUntil.ToTimestamp(),
                SentAt = now.ToTimestamp()
            }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);

            if (answer.HasRefusal)
            {
                logger.LogInformation("Fleet refused the offer of ride {RideId}: {Refusal}", offer.RideId, answer.Refusal);
                next.Add(new TurnDownOffer(offer.RideId, offer.OfferId, offer.CabId, "Fleet"));
            }
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            // It may have got there all the same. Fleet knows a repeat by the offer's id
            logger.LogWarning(e, "The offer of ride {RideId} did not reach Fleet", offer.RideId);
            next.Schedule(offer, now + NextTry);
        }

        return next;
    }
}
