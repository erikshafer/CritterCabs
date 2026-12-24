using JasperFx;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of OnboardDriver.
/// </summary>
public record OnboardDriver(int DriverNumber, DateTimeOffset SentAt);

/// <summary>
/// emitted by OnboardDriver.
/// </summary>
public record DriverOnboarded(Guid DriverId, int DriverNumber, DateTimeOffset OnboardedAt);

/// <summary>
/// Starts the driver's stream itself. A driver is not an actor, so there is no mailbox to send the command to, and the
/// answer says that the driver is saved, and which id Fleet gave it.
/// </summary>
public static class OnboardDriverEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(OnboardDriver command, IQuerySession session, CancellationToken token) =>
        await session.Query<Driver>().AnyAsync(x => x.DriverNumber == command.DriverNumber, token) ? InUse(command) : WolverineContinue.NoProblems;

    [WolverinePost("/drivers")]
    public static (Created<Guid>, StartStream<Driver>) Post(OnboardDriver command)
    {
        var driverId = Guid.CreateVersion7();
        return (TypedResults.Created($"/drivers/{driverId}", driverId),
            MartenOps.StartStream<Driver>(driverId, new DriverOnboarded(driverId, command.DriverNumber, command.SentAt)));
    }

    // Two at the same instant can both pass the check. The unique index on the number, set in Program.cs, then lets only
    // one of them be saved
    public static ProblemDetails OnCommitFailed(DocumentAlreadyExistsException _, OnboardDriver command) => InUse(command);

    private static ProblemDetails InUse(OnboardDriver command) =>
        new() { Status = 409, Detail = $"There is already a driver {command.DriverNumber}" };
}
