using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of InstallTerminal.
/// </summary>
public record InstallTerminal(Guid CabId, Guid TerminalId, DateTimeOffset SentAt);

/// <summary>
/// emitted by InstallTerminal.
/// </summary>
public record TerminalInstalled(Guid CabId, Guid TerminalId, DateTimeOffset InstalledAt);

/// <summary>
/// Checks an install against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the
/// cab, which decides.
/// </summary>
public static class InstallTerminalEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, InstallTerminal command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (await session.LoadAsync<Cab>(cabId, token) is null) return Refused(404, "There is no such cab");

        var other = await session.Query<Cab>().FirstOrDefaultAsync(x => x.TerminalId == command.TerminalId && x.Id != cabId, token);
        return other is null
            ? WolverineContinue.NoProblems
            : Refused(409, $"This terminal is installed in cab {other.CabNumber}");
    }

    [WolverinePut("/cabs/{cabId}/terminal")]
    public static (Accepted, InstallTerminal) Put(InstallTerminal command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
