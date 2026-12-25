using CritterCabs.Fleet.CabRide;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the read model of CabOnShift.
/// </summary>
/// <remarks>
/// One cab at work now. Only a cab that said yes has a ride, and only an open offer has a time it holds until. An offer that
/// nobody answers leaves no event, so whoever reads this asks for the cab as it stands now, with <see cref="At" />.
/// </remarks>
public record CabOnShift(
    [property: Identity] Guid CabId, int CabNumber, Guid ShiftId, int DriverNumber, string Zone, DateTimeOffset Since,
    string Status, Guid? RideId, DateTimeOffset? HoldsUntil)
{
    public CabOnShift Free() => this with { Status = "Free", RideId = null, HoldsUntil = null };

    /// <summary>A cab is free again once its offer's time is over</summary>
    public CabOnShift At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? Free() : this;
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. No row is left once it returns null.
/// </summary>
public class CabOnShiftProjection : SingleStreamProjection<CabOnShift, Guid>
{
    public override CabOnShift? Evolve(CabOnShift? cab, Guid id, IEvent e) => e.Data switch
    {
        ShiftStarted x => new CabOnShift(x.CabId, x.CabNumber, x.ShiftId, x.DriverNumber, x.Zone, x.StartedAt, "Free", null, null),
        ShiftEnded => null,

        // A cab can be released after its shift, when the shift ended while an offer was open
        _ when cab is null => null,

        ZoneEntered x => cab with { Zone = x.Zone },
        OfferReceived x => cab with { Status = "Offer", HoldsUntil = x.HoldsUntil },
        OfferAccepted x => cab with { Status = "Waiting", RideId = x.RideId, HoldsUntil = null },
        RideConfirmed => cab with { Status = "On the way" },
        CustomerPickedUp => cab with { Status = "On board" },
        OfferDeclined or CabReleased or CustomerDroppedOff => cab.Free(),
        _ => cab
    };
}

/// <summary>
/// The office's board: every cab at work now, by zone.
/// </summary>
public static class CabsOnShiftEndpoint
{
    [WolverineGet("/cabs/on-shift")]
    public static async Task<IEnumerable<CabOnShift>> Get(IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var cabs = await session.Query<CabOnShift>().OrderBy(cab => cab.Zone).ThenBy(cab => cab.CabNumber).ToListAsync(token);
        var now = time.GetUtcNow();

        return cabs.Select(cab => cab.At(now));
    }
}
