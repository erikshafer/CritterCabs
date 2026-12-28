using CritterCabs.Fleet.CabShift;
using JasperFx;
using JasperFx.Events;
using Marten;
using Marten.Events.Aggregation;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the read model of TerminalScreen.
/// </summary>
/// <remarks>
/// What the driver of one cab is asked to do now. The zone is the ride's, wherever the cab is. Only an open offer has an offer
/// id and a time it holds until, only a confirmed ride has an address, and only a cab that lost its ride has a notice. An offer
/// that nobody answers leaves no event, so whoever reads this asks for the screen as it stands now, with <see cref="At" />.
/// </remarks>
public record TerminalScreen(
    [property: Identity] Guid CabId, string Status, Guid? OfferId = null, Guid? RideId = null, string? Zone = null,
    string? Address = null, DateTimeOffset? HoldsUntil = null, string? Notice = null)
{
    /// <summary>The offer goes at the very second at which a yes to it is refused</summary>
    public TerminalScreen At(DateTimeOffset now) => OfferTime.IsOver(HoldsUntil, now) ? new TerminalScreen(CabId, "Free") : this;

    /// <summary>The screen of one cab as it stands now. A cab with no row is off shift</summary>
    public static async Task<TerminalScreen> OfAsync(Guid cabId, IQuerySession session, DateTimeOffset now, CancellationToken token) =>
        (await session.LoadAsync<TerminalScreen>(cabId, token))?.At(now) ?? new TerminalScreen(cabId, "Off shift");
}

/// <summary>
/// Keeps one row for each cab on shift, from the cab's own events. Each offer and each end of a ride makes a new row, so nothing
/// of a customer stays for the next one.
/// </summary>
public class TerminalScreenProjection : SingleStreamProjection<TerminalScreen, Guid>
{
    public override TerminalScreen? Evolve(TerminalScreen? screen, Guid id, IEvent e) => e.Data switch
    {
        ShiftStarted x => new TerminalScreen(x.CabId, "Free"),
        ShiftEnded => null,

        // A shift from before Fleet had this view has no row
        _ when screen is null => null,

        OfferReceived x => new TerminalScreen(x.CabId, "Offer", x.OfferId, x.RideId, x.Zone, HoldsUntil: x.HoldsUntil),
        OfferAccepted => screen with { Status = "Waiting", OfferId = null, HoldsUntil = null },
        RideConfirmed x => screen with { Status = "On the way", Address = x.Address },
        CustomerPickedUp => screen with { Status = "On board" },

        // The notice stays until the next offer, or the end of the shift
        CabReleased x => new TerminalScreen(x.CabId, "Free", Notice: x.Reason),
        OfferDeclined or CustomerDroppedOff => new TerminalScreen(screen.CabId, "Free"),
        _ => screen
    };

    /// <summary>Rings for the open streams, though not for a position, which changes nothing here</summary>
    public override ValueTask RaiseSideEffects(IDocumentOperations operations, Guid cabId, IEventSlice<TerminalScreen> slice)
    {
        if (slice.Events().Any(e => e.Data is not ZoneEntered)) ScreenBell.Ring(operations, cabId);
        return default;
    }
}

/// <summary>
/// What one cab's terminal shows, for whoever has the cab's id and asks once. The terminal itself holds a stream open, which is
/// <see cref="ScreenWantedHandler" />.
/// </summary>
public static class TerminalScreenEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(Guid cabId, IQuerySession session, CancellationToken token) =>
        await session.CheckExistsAsync<Cab>(cabId, token)
            ? WolverineContinue.NoProblems
            : new ProblemDetails { Status = 404, Detail = "There is no such cab" };

    [WolverineGet("/cabs/{cabId}/screen")]
    public static Task<TerminalScreen> Get(Guid cabId, IQuerySession session, TimeProvider time, CancellationToken token) =>
        TerminalScreen.OfAsync(cabId, session, time.GetUtcNow(), token);
}
