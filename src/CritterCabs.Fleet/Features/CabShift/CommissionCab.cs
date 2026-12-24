using JasperFx;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of CommissionCab.
/// </summary>
public record CommissionCab(int CabNumber, DateTimeOffset SentAt);

/// <summary>
/// emitted by CommissionCab.
/// </summary>
public record CabCommissioned(Guid CabId, int CabNumber, DateTimeOffset CommissionedAt);

/// <summary>
/// Starts the cab's stream itself, and does not send the command on, since there is no cab yet to send it to. So the
/// answer says that the cab is saved, and which id Fleet gave it.
/// </summary>
public static class CommissionCabEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(CommissionCab command, IQuerySession session, CancellationToken token) =>
        await InUseAsync(command, session, token) ?? WolverineContinue.NoProblems;

    [WolverinePost("/cabs")]
    public static (Created<Guid>, StartStream<Cab>) Post(CommissionCab command)
    {
        var cabId = Guid.CreateVersion7();
        return (TypedResults.Created($"/cabs/{cabId}", cabId),
            MartenOps.StartStream<Cab>(cabId, new CabCommissioned(cabId, command.CabNumber, command.SentAt)));
    }

    // Two at the same instant can both pass the check. The unique index on the number, set in Program.cs, then lets only
    // one of them be saved
    public static async Task<ProblemDetails> OnCommitFailedAsync(
        DocumentAlreadyExistsException e, CommissionCab command, IQuerySession session, CancellationToken token) =>
        await InUseAsync(command, session, token) ?? throw e;

    // The refusal gives the cab's id too. So an office that never got the answer to its first call sends it again
    private static async Task<ProblemDetails?> InUseAsync(CommissionCab command, IQuerySession session, CancellationToken token) =>
        await session.Query<Cab>().FirstOrDefaultAsync(x => x.CabNumber == command.CabNumber, token) is { } cab
            ? new() { Status = 409, Detail = $"There is already a cab {cab.CabNumber}", Extensions = { ["cabId"] = cab.Id } }
            : null;
}
