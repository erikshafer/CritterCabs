using CritterCabs.Contracts;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Asks Fleet for the free cab that comes first for one ride. The ride sends it to an ordinary handler, and does not call
/// Fleet itself, so nothing waits for Fleet with the ride in its hands.
/// </summary>
/// <param name="SaidNo">The cabs whose driver said no to this ride. Fleet leaves them out</param>
/// <param name="AskedAlready">The cabs that had an offer of this ride. Fleet puts them last</param>
public record AskForCab(Guid RideId, string Zone, Guid[] SaidNo, Guid[] AskedAlready);

/// <summary>
/// What Fleet said, for the ride. No cab means that none is free, or that Fleet did not answer: the ride looks again either way.
/// </summary>
public record FleetAnswered(Guid RideId, CabFound? Cab);

public record CabFound(Guid CabId, int CabNumber);

public static class AskForCabHandler
{
    // Fleet answers in milliseconds. The ride looks again after 30 seconds, so there is no point in a long wait
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    public static async Task<FleetAnswered> Handle(AskForCab ask, FleetCalls.FleetCallsClient fleet, ILogger logger, CancellationToken token)
    {
        // A record of our own goes on the queue, and the generated class only over the wire. On a queue it would lose its lists
        var wanted = new CabWanted { Zone = ask.Zone };
        wanted.SaidNo.Add(ask.SaidNo.Select(id => id.ToString()));
        wanted.AskedAlready.Add(ask.AskedAlready.Select(id => id.ToString()));

        try
        {
            var answer = await fleet.FindFreeCabAsync(wanted, deadline: DateTime.UtcNow + LongestWait, cancellationToken: token);
            return new FleetAnswered(ask.RideId, answer.Cab is { } cab ? new CabFound(Guid.Parse(cab.CabId), cab.CabNumber) : null);
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            logger.LogWarning(e, "Fleet did not say which cab is free for ride {RideId}", ask.RideId);
            return new FleetAnswered(ask.RideId, null);
        }
    }
}
