using CritterCabs.Contracts;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of EnterZone.
/// </summary>
public record EnterZone(Guid CabId, Guid ShiftId, string Zone, DateTimeOffset SentAt);

/// <summary>
/// emitted by EnterZone.
/// consumed by CabOnShift.
/// </summary>
public record ZoneEntered(Guid CabId, Guid ShiftId, string Zone, DateTimeOffset EnteredAt);

/// <summary>
/// Checks a position against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class EnterZoneEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid shiftId, EnterZone command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.ShiftId != shiftId) return Refused(400, "The address and the command name two shifts");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A shift that is over is no refusal. A position can come late, and the cab ignores it
        if (!cab.Had(shiftId)) return Refused(404, $"Cab {cab.CabNumber} has no such shift");

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");

        return SentTime.IsTooFarAhead(command.SentAt, time)
            ? Refused(400, SentTime.TooFarAhead)
            : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/shifts/{shiftId}/zones")]
    public static (Accepted, EnterZone) Post(EnterZone command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
