using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the read model of FreeCab.
/// </summary>
/// <remarks>
/// One cab on shift, with its place in the line of its zone. There is a row for a cab with an offer or a ride too, since it
/// keeps its place in case it loses them, but Dispatch is only told of one with neither. An offer that nobody answers leaves
/// no event, so whoever reads this asks for the cab as it stands now, with <see cref="At" />.
/// </remarks>
public record FreeCab(
    [property: Identity] Guid CabId, int CabNumber, string Zone, DateTimeOffset WaitingSince,
    bool HasRide = false, DateTimeOffset? HoldsUntil = null)
{
    /// <summary>A driver who lets an offer pass goes to the back of the line, from the time the offer was over</summary>
    public FreeCab At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? Back(HoldsUntil!.Value) : this;

    /// <summary>Free, and at the back of the line</summary>
    public FreeCab Back(DateTimeOffset now) => this with { WaitingSince = now, HasRide = false, HoldsUntil = null };
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. The wait goes by the time at which Fleet recorded an
/// event, and never by the time that its sender gave.
/// </summary>
public class FreeCabProjection : SingleStreamProjection<FreeCab, Guid>
{
    public override FreeCab? Evolve(FreeCab? cab, Guid id, IEvent e)
    {
        var now = e.Timestamp;

        // An offer can have passed unanswered since the event before this one. A yes is itself the answer, even one that the
        // cab got to late
        if (e.Data is not OfferAccepted) cab = cab?.At(now);

        return e.Data switch
        {
            ShiftStarted x => new FreeCab(x.CabId, x.CabNumber, x.Zone, now),
            ShiftEnded => null,

            // A cab can be released after its shift, when the shift ended while an offer was open
            _ when cab is null => null,

            // The same zone reported again is no move
            ZoneEntered x when x.Zone != cab.Zone => cab with { Zone = x.Zone, WaitingSince = now },

            OfferReceived x => cab with { HoldsUntil = x.HoldsUntil },
            OfferAccepted => cab with { HasRide = true, HoldsUntil = null },
            OfferDeclined or CustomerDroppedOff or CabReleased { Reason: "Cab can't come" } => cab.Back(now),

            // It lost the ride through no fault of its own
            CabReleased => cab with { HasRide = false, HoldsUntil = null },
            _ => cab
        };
    }
}

/// <summary>
/// Answers Dispatch, which asks for one ride at a time. Two rides that ask at the same instant can get the same cab. The cab
/// then takes one of the two offers.
/// </summary>
public static class CabWantedHandler
{
    public static async Task<CabAnswer> Handle(CabWanted wanted, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var saidNo = wanted.SaidNo.Select(Guid.Parse).ToHashSet();
        var askedAlready = wanted.AskedAlready.Select(Guid.Parse).ToHashSet();
        var now = time.GetUtcNow();

        var cabs = await session.Query<FreeCab>().Where(cab => !cab.HasRide).ToListAsync(token);

        var first = cabs.Select(cab => cab.At(now))
            .Where(cab => cab.HoldsUntil is null && !saidNo.Contains(cab.CabId))
            .OrderBy(cab => askedAlready.Contains(cab.CabId))
            .ThenBy(cab => cab.Zone != wanted.Zone)
            .ThenBy(cab => cab.WaitingSince)
            .ThenBy(cab => cab.CabNumber)
            .FirstOrDefault();

        return first is null ? new CabAnswer() : new CabAnswer
        {
            Cab = new FoundCab
            {
                CabId = first.CabId.ToString(),
                CabNumber = first.CabNumber,
                Zone = first.Zone,
                WaitingSince = first.WaitingSince.ToTimestamp()
            }
        };
    }
}
