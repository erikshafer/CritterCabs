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
/// the command of PickUpCustomer.
/// </summary>
public record PickUpCustomer(Guid CabId, Guid RideId, DateTimeOffset SentAt);

/// <summary>
/// emitted by PickUpCustomer.
/// consumed by TerminalScreen.
/// </summary>
public record CustomerPickedUp(Guid CabId, Guid RideId, DateTimeOffset PickedUpAt);

/// <summary>
/// Checks a pick-up against what Fleet has saved, so that a refusal comes back in the same call, and then sends it to the cab,
/// which decides. The sent time is taken as it is, since a customer who is on board has a ride, whatever the terminal's clock says.
/// </summary>
public static class PickUpCustomerEndpoint
{
    public static async Task<ProblemDetails> ValidateAsync(
        Guid cabId, Guid rideId, PickUpCustomer command, IQuerySession session, CancellationToken token)
    {
        if (command.CabId != cabId) return Refused(400, "The address and the command name two cabs");
        if (command.RideId != rideId) return Refused(400, "The address and the command name two rides");
        if (await session.LoadAsync<Cab>(cabId, token) is not { } cab) return Refused(404, "There is no such cab");

        return cab.WhyNot(command) is { } reason ? Refused(409, reason) : WolverineContinue.NoProblems;
    }

    [WolverinePost("/cabs/{cabId}/rides/{rideId}/pick-up")]
    public static (Accepted, PickUpCustomer) Post(PickUpCustomer command) => (TypedResults.Accepted((string?)null), command);

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}

/// <summary>
/// The same pick-up over gRPC, with the same check.
/// </summary>
public static class DriverPickUpHandler
{
    public static void Validate(DriverPickUp pickUp)
    {
        Calls.CheckIds(pickUp.CabId, pickUp.RideId);
        Calls.CheckTime(pickUp.SentAt, "The sent time");
    }

    public static async Task<(DriverAnswer, PickUpCustomer?)> Handle(DriverPickUp pickUp, IQuerySession session, CancellationToken token)
    {
        var command = new PickUpCustomer(Guid.Parse(pickUp.CabId), Guid.Parse(pickUp.RideId), pickUp.SentAt.ToDateTimeOffset());
        return (await PickUpCustomerEndpoint.ValidateAsync(command.CabId, command.RideId, command, session, token)).AnswerTo(command);
    }
}

/// <summary>
/// Tells Dispatch that the customer is on board. The cab hands it to an ordinary handler, as it does a yes.
/// </summary>
public record SendPickUp(Guid RideId, Guid CabId, DateTimeOffset PickedUpAt);

public static class SendPickUpHandler
{
    // Nobody else tells Dispatch, and the customer would read "On the way" for the whole ride
    public static void Configure(HandlerChain chain) => chain.SendUntilItArrives();

    public static async Task Handle(SendPickUp pickUp, DispatchCalls.DispatchCallsClient dispatch, CancellationToken token) =>
        await dispatch.TakePickUpAsync(new CabPickUp
        {
            RideId = pickUp.RideId.ToString(),
            CabId = pickUp.CabId.ToString(),
            PickedUpAt = pickUp.PickedUpAt.ToTimestamp()
        }, deadline: DateTime.UtcNow + Calls.LongestWait, cancellationToken: token);
}
