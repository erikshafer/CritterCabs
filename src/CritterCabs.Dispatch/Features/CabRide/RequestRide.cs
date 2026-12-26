using CritterCabs.Contracts;
using JasperFx.Events;
using Marten;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Wolverine.Attributes;
using Wolverine.Http;
using Wolverine.Marten;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RequestRide.
/// </summary>
public record RequestRide(Guid RideId, string Zone, string Address);

/// <summary>
/// emitted by RequestRide.
/// consumed by RideStatus.
/// </summary>
public record RideRequested(Guid RideId, string Zone, string Address, DateTimeOffset RequestedAt);

/// <summary>
/// Starts the ride's stream itself, so the answer says that the ride is saved, and where to see it. The search for a cab is
/// saved with it. Whoever asks makes the ride's id. So a request sent again is the same ride, and gets the same answer.
/// </summary>
public static class RequestRideEndpoint
{
    public static Task<Ride?> LoadAsync(RequestRide command, IQuerySession session, CancellationToken token) =>
        session.LoadAsync<Ride>(command.RideId, token);

    public static ProblemDetails Validate(RequestRide command, Ride? ride)
    {
        // The cab would go to the first address, so another one is refused, and not dropped without a word
        if (ride is not null)
            return command == new RequestRide(ride.Id, ride.Zone, ride.Address)
                ? WolverineContinue.NoProblems
                : Refused(409, $"This ride was already asked for, from {ride.Address} in {ride.Zone}");

        // An id of all zeros is one that the sender forgot to make. Two customers would share it
        if (command.RideId == Guid.Empty) return Refused(400, "A ride needs an id");

        if (!Zones.Has(command.Zone)) return Refused(400, $"There is no zone called {command.Zone}");

        return string.IsNullOrWhiteSpace(command.Address) ? Refused(400, "A ride needs an address") : WolverineContinue.NoProblems;
    }

    // Two at the same instant can both find no ride. Marten then lets only one of them start the stream. The other runs
    // again from the top, and finds the ride
    [RetryNow(typeof(ExistingStreamIdCollisionException), 0)]
    [WolverinePost("/rides")]
    public static (Created, StartStream<Ride>?, FindCab?) Post(RequestRide command, Ride? ride, TimeProvider time)
    {
        var created = TypedResults.Created($"/rides/{command.RideId}");
        if (ride is not null) return (created, null, null);

        var requested = new RideRequested(command.RideId, command.Zone, command.Address, time.GetUtcNow());
        return (created, MartenOps.StartStream<Ride>(command.RideId, requested), new FindCab(command.RideId));
    }

    private static ProblemDetails Refused(int status, string reason) => new() { Status = status, Detail = reason };
}
