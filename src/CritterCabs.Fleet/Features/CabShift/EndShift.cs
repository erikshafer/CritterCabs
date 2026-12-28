using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of EndShift.
/// </summary>
public record EndShift(Guid CabId, Guid ShiftId, DateTimeOffset SentAt);

/// <summary>
/// emitted by EndShift.
/// consumed by CabOnShift.
/// </summary>
public record ShiftEnded(Guid CabId, Guid ShiftId, DateTimeOffset EndedAt);

/// <summary>
/// Checks an end against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides. The sent time is not checked, so that a wrong clock can't keep a shift open.
/// </summary>
public static class EndShiftEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid shiftId, EndShift command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.ShiftId != shiftId) return Refused(400, "The address and the command name two shifts");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");
        if (!cab.Had(shiftId)) return Refused(404, $"Cab {cab.CabNumber} has no such shift");

        // An end that comes again is no refusal, even when the cab has a ride in its next shift. The cab ignores it
        return cab.ShiftId == shiftId && cab.RideId is not null
            ? Refused(409, $"Cab {cab.CabNumber} has a ride")
            : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/shifts/{shiftId}/end")]
    public static (Accepted, EndShift) Post(EndShift command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same end over gRPC, with the same check.
/// </summary>
public static class ShiftEndHandler
{
    public static void Validate(ShiftEnd end)
    {
        Calls.CheckIds(end.CabId, end.ShiftId);
        Calls.CheckTime(end.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, EndShift?)> Handle(ShiftEnd end, IQuerySession session, CancellationToken token)
    {
        var command = new EndShift(Guid.Parse(end.CabId), Guid.Parse(end.ShiftId), end.SentAt.ToDateTimeOffset());
        return (await EndShiftEndpoint.ValidateAsync(command.CabId, command.ShiftId, command, session, token)).AnswerTo(command);
    }
}
