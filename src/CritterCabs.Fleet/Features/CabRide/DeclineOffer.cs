using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DeclineOffer.
/// </summary>
public record DeclineOffer(Guid CabId, Guid OfferId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DeclineOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferDeclined(Guid CabId, Guid OfferId, Guid RideId, DateTimeOffset DeclinedAt);

/// <summary>
/// Checks a no against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab, which
/// decides. Whether the no is in time goes by Fleet's clock at this moment, as it does for a yes.
/// </summary>
public static class DeclineOfferEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid offerId, DeclineOffer command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.OfferId != offerId) return Refused(400, "The address and the command name two offers");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command, time.GetUtcNow()) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/offers/{offerId}/decline")]
    public static (Accepted, DeclineOffer) Post(DeclineOffer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same no over gRPC, with the same check.
/// </summary>
public static class DriverNoHandler
{
    public static void Validate(DriverNo no)
    {
        Calls.CheckIds(no.CabId, no.OfferId);
        Calls.CheckTime(no.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, DeclineOffer?)> Handle(DriverNo no, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var command = new DeclineOffer(Guid.Parse(no.CabId), Guid.Parse(no.OfferId), no.SentAt.ToDateTimeOffset());
        return (await DeclineOfferEndpoint.ValidateAsync(command.CabId, command.OfferId, command, session, time, token)).AnswerTo(command);
    }
}
