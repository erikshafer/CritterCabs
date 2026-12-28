using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Http;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DropOffCustomer.
/// </summary>
public record DropOffCustomer(Guid CabId, Guid RideId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DropOffCustomer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record CustomerDroppedOff(Guid CabId, Guid RideId, DateTimeOffset DroppedOffAt);

/// <summary>
/// Checks a drop-off against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The sent time is taken as it is, even one before the pick-up, or a wrong clock would keep the cab from its next
/// ride.
/// </summary>
public static class DropOffCustomerEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid rideId, DropOffCustomer command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/rides/{rideId}/drop-off")]
    public static (Accepted, DropOffCustomer) Post(DropOffCustomer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same drop-off over gRPC, with the same check.
/// </summary>
public static class DriverDropOffHandler
{
    public static void Validate(DriverDropOff dropOff)
    {
        Calls.CheckIds(dropOff.CabId, dropOff.RideId);
        Calls.CheckTime(dropOff.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, DropOffCustomer?)> Handle(DriverDropOff dropOff, IQuerySession session, CancellationToken token)
    {
        var command = new DropOffCustomer(Guid.Parse(dropOff.CabId), Guid.Parse(dropOff.RideId), dropOff.SentAt.ToDateTimeOffset());
        return (await DropOffCustomerEndpoint.ValidateAsync(command.CabId, command.RideId, command, session, token)).AnswerTo(command);
    }
}

/// <summary>
/// Tells Dispatch that the ride is over. The cab hands it to an ordinary handler, as it does a pick-up.
/// </summary>
public record SendDropOff(Guid RideId, Guid CabId, DateTimeOffset DroppedOffAt);

public static class SendDropOffHandler
{
    // Nobody else tells Dispatch, and the customer would read "On board" for ever
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendDropOff dropOff, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakeDropOffAsync(new CabDropOff
        {
            RideId = dropOff.RideId.ToString(),
            CabId = dropOff.CabId.ToString(),
            DroppedOffAt = dropOff.DroppedOffAt.ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
