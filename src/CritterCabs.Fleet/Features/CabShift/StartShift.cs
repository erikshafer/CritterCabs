using CritterCabs.Contracts;
using CritterCabs.ServiceDefaults;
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
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, StartShift command, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        // A terminal that got no answer sends its start again. The cab has had it, and ignores it
        if (cab.Had(command.ShiftId)) return WolverineContinue.NoProblems;

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");
        if (SentTime.IsTooFarAhead(command.SentAt, time)) return Refused(400, SentTime.TooFarAhead);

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

    [WolverinePost("/cabs/{cabId}/shifts")]
    public static (Accepted, StartShift) Post(StartShift command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same start over gRPC, with the same check.
/// </summary>
public static class ShiftStartHandler
{
    public static void Validate(ShiftStart start)
    {
        Calls.CheckIds(start.CabId, start.ShiftId, start.DriverId, start.TerminalId);
        if (start.Zone.Length == 0) throw new ArgumentException("The cab's zone is missing");
        Calls.CheckTime(start.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, StartShift?)> Handle(ShiftStart start, IQuerySession session, TimeProvider time, CancellationToken token)
    {
        var command = new StartShift(Guid.Parse(start.CabId), Guid.Parse(start.ShiftId), Guid.Parse(start.DriverId),
            Guid.Parse(start.TerminalId), start.Zone, start.SentAt.ToDateTimeOffset());
        return (await StartShiftEndpoint.ValidateAsync(command.CabId, command, session, time, token)).AnswerTo(command);
    }
}
