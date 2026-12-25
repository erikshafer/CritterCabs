using JasperFx;
using JasperFx.Events;
using Marten.Events.Aggregation;
using Wolverine.Http;
using Wolverine.Persistence;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the read model of RideStatus.
/// </summary>
/// <remarks>
/// A ride has a cab number once a cab is assigned, and keeps it. Only a cancelled ride has a reason.
/// </remarks>
public record RideStatus([property: Identity] Guid RideId, string Status, int? CabNumber, string Zone, string Address, string? Reason);

/// <summary>
/// Keeps one row for each ride, from the ride's own events. An offer changes nothing here, since no cab is on its way yet.
/// </summary>
public class RideStatusProjection : SingleStreamProjection<RideStatus, Guid>
{
    public override RideStatus? Evolve(RideStatus? ride, Guid id, IEvent e) => e.Data switch
    {
        RideRequested x => new RideStatus(x.RideId, "Looking for a cab", null, x.Zone, x.Address, null),
        _ when ride is null => null,

        RideAssigned x => ride with { Status = "On the way", CabNumber = x.CabNumber },

        // A ride can start, or even end, after a cancel, when the cancel crossed the pick-up
        RideStarted => ride with { Status = "On board", Reason = null },
        RideCompleted => ride with { Status = "Dropped off", Reason = null },

        RideCancelled x => ride with { Status = "Cancelled", Reason = x.Reason },
        NoCabFound => ride with { Status = "No cab found" },
        _ => ride
    };
}

/// <summary>
/// How one ride stands, for whoever has its id.
/// </summary>
public static class RideStatusEndpoint
{
    [WolverineGet("/rides/{rideId}")]
    public static RideStatus Get(
        [Entity("rideId", OnMissing = OnMissing.ProblemDetailsWith404, MissingMessage = "There is no such ride")] RideStatus ride) => ride;
}
