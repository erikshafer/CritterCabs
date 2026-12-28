using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of AcceptOffer.
/// </summary>
public record AcceptOffer(Guid CabId, Guid OfferId, DateTimeOffset SentAt);

/// <summary>
/// emitted by AcceptOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferAccepted(Guid CabId, Guid OfferId, Guid RideId, DateTimeOffset AcceptedAt);

/// <summary>
/// Checks a yes against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab, which
/// decides. Whether the yes is in time goes by Fleet's clock at this moment, and never by the time that the terminal gave.
/// </summary>
public static class AcceptOfferEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid offerId, AcceptOffer command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.OfferId != offerId) return Refused(400, "The address and the command name two offers");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A yes that comes again is no refusal. The cab ignores it
        return cab.HasRideBy(offerId) || cab.HasOpen(offerId) && !OfferTime.IsOver(cab.OfferHoldsUntil, time.GetUtcNow())
            ? WolverineContinue.NoProblems
            : Refused(409, $"This offer is not open to cab {cab.CabNumber}");
    }

    [WolverinePost("/cabs/{cabId}/offers/{offerId}/accept")]
    public static (Accepted, AcceptOffer) Post(AcceptOffer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same yes over gRPC, with the same check.
/// </summary>
public static class DriverYesHandler
{
    public static void Validate(DriverYes yes)
    {
        Calls.CheckIds(yes.CabId, yes.OfferId);
        Calls.CheckTime(yes.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, AcceptOffer?)> Handle(DriverYes yes, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var command = new AcceptOffer(Guid.Parse(yes.CabId), Guid.Parse(yes.OfferId), yes.SentAt.ToDateTimeOffset());
        return (await AcceptOfferEndpoint.ValidateAsync(command.CabId, command.OfferId, command, session, time, token)).AnswerTo(command);
    }
}

/// <summary>
/// Tells Dispatch that a driver said yes. The cab hands it to an ordinary handler, so nothing waits for Dispatch with the cab in
/// its hands.
/// </summary>
public record SendYes(Guid RideId, Guid OfferId, Guid CabId);

public static class SendYesHandler
{
    // Dispatch answers every yes, and the cab has the ride until it does
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendYes yes, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakeYesAsync(new CabYes
        {
            RideId = yes.RideId.ToString(),
            OfferId = yes.OfferId.ToString(),
            CabId = yes.CabId.ToString()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
