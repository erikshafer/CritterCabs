namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of FindCab.
/// </summary>
/// <param name="After">
/// The ride's last offer when this look was planned, or none before the first. Each look plans the next, so a look that is planned
/// before an offer is out of date after it. Otherwise each no would leave the ride with one more row of looks
/// </param>
public record FindCab(Guid RideId, Guid? After = null);

/// <summary>
/// emitted by FindCab.
/// consumed by RideStatus.
/// </summary>
public record RideOffered(Guid RideId, Guid OfferId, Guid CabId, int CabNumber, DateTimeOffset HoldsUntil);

/// <summary>
/// emitted by FindCab.
/// consumed by RideStatus.
/// </summary>
public record NoCabFound(Guid RideId, DateTimeOffset GaveUpAt);
