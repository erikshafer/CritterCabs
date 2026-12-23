using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of StartShift.
/// </summary>
public record StartShift(Guid CabId, Guid ShiftId, Guid DriverId, Guid TerminalId, string Zone, DateTimeOffset SentAt);

/// <summary>
/// emitted by StartShift.
/// consumed by CabOnShift.
/// </summary>
public record ShiftStarted(Guid CabId, int CabNumber, Guid ShiftId, Guid DriverId, int DriverNumber, string Zone, DateTimeOffset StartedAt);

/// <summary>
/// Checks a start against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class StartShiftEndpoint
{
    private static readonly TimeSpan FurthestAhead = TimeSpan.FromMinutes(5);

    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, StartShift command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A terminal that got no answer sends its start again. The cab has had it, and ignores it
        if (cab.Had(command.ShiftId)) return WolverineContinue.NoProblems;

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");
        if (command.SentAt > time.GetUtcNow() + FurthestAhead) return Refused(400, "The sent time is more than 5 minutes ahead");

        if (await session.LoadAsync<Driver>(command.DriverId, token) is not { } driver) return Refused(400, "There is no such driver");

        if (cab.TerminalId != command.TerminalId)
        {
            var owner = await session.Query<Cab>().FirstOrDefaultAsync(x => x.TerminalId == command.TerminalId, token);
            return owner is null
                ? Refused(400, "There is no such terminal")
                : Refused(409, $"This terminal is installed in cab {owner.CabNumber}");
        }

        if (cab.ShiftId is not null) return Refused(409, $"Cab {cab.CabNumber} is already on shift");

        var driven = await session.Query<Cab>().FirstOrDefaultAsync(x => x.DriverId == command.DriverId, token);
        return driven is null
            ? WolverineContinue.NoProblems
            : Refused(409, $"Driver {driver.DriverNumber} is on shift in cab {driven.CabNumber}");
    }

    // The address says which cab it is, whatever the command says
    [WolverinePost("/cabs/{cabId}/shifts")]
    public static (Accepted, StartShift) Post(Guid cabId, StartShift command) =>
        (TypedResults.Accepted((string?)null), command with { CabId = cabId });

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
