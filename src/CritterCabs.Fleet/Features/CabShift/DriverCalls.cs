using CritterCabs.Contracts;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// What a driver's seven calls over gRPC have in common. Each is the second way in to a command that has an endpoint too, and its
/// handler stands below that endpoint, with the same check. Wolverine saves the command for the cab before the call is answered.
/// </summary>
public static class DriverCalls
{
    /// <summary>The answer to the terminal, and the command for the cab unless the check refused it</summary>
    public static (DriverAnswer, TCommand?) AnswerTo<TCommand>(this ProblemDetails check, TCommand command) where TCommand : class =>
        check == WolverineContinue.NoProblems ? (new DriverAnswer(), command) : (new DriverAnswer { Refusal = check.Detail }, null);
}
