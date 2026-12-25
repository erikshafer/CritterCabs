namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// When an offer is over: at the very second it holds until. Whatever judges an offer in Fleet asks here, so that the
/// office's board, the search for a free cab and the cab itself agree on that second.
/// </summary>
public static class OfferTime
{
    public static bool IsOver(DateTimeOffset? holdsUntil, DateTimeOffset now) => holdsUntil <= now;
}
