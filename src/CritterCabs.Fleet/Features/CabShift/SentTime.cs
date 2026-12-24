namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// The time a sender puts on its message. One too far ahead of Fleet's clock comes from a clock that is wrong. A position
/// with such a time would have the cab ignore every one after it, until that time came.
/// </summary>
public static class SentTime
{
    public const string TooFarAhead = "The sent time is more than 5 minutes ahead";

    private static readonly TimeSpan FurthestAhead = TimeSpan.FromMinutes(5);

    public static bool IsTooFarAhead(DateTimeOffset sentAt, TimeProvider time) => sentAt > time.GetUtcNow() + FurthestAhead;
}
