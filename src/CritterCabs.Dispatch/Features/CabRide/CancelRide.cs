using CritterCabs.Contracts;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;
using Wolverine.Persistence.EventSourcing;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of CancelRide.
/// </summary>
public record CancelRide(Guid RideId, string Reason);

/// <summary>
/// emitted by CancelRide.
/// consumed by RideStatus.
/// </summary>
public record RideCancelled(Guid RideId, string Reason, DateTimeOffset CancelledAt);

/// <summary>
/// Writes the cancel to the ride itself, and sends the ride no message. So the answer says that the ride is cancelled, and not
/// that somebody will see to it. A message to the ride can be saved in between, such as a yes or a pick-up. Then this runs again
/// from the top, by the rule for two at once in Program.cs, and judges the ride as it is by then.
/// </summary>
public static class CancelRideEndpoint
{
    public static ProblemDetails Validate(Guid rideId, CancelRide command, Ride? ride)
    {
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (!CancelReasons.Has(command.Reason)) return Refused(400, $"There is no reason called {command.Reason}");
        if (ride is null) return Refused(404, "There is no such ride");

        return ride.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [EmptyResponse]
    [WolverinePost("/rides/{rideId}/cancel")]
    public static (RideCancelled?, OutgoingMessages) Post(CancelRide command, [WriteModel] Ride? ride, TimeProvider time) =>
        ride!.Cancel(command.Reason, time.GetUtcNow());

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
