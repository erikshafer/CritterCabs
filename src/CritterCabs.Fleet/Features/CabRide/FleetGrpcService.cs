using CritterCabs.Contracts;
using Grpc.Core;
using Wolverine.Grpc;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Fleet's side of fleet.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request. A <c>Validate</c> runs before that, and refuses what no handler could read.
/// </summary>
[WolverineGrpcService]
public abstract class FleetGrpcService : FleetCalls.FleetCallsBase
{
    // A zone that this Fleet doesn't know is no fault. No cab is in it, so one comes from another zone
    public static Status? Validate(CabWanted wanted)
    {
        if (wanted.Zone.Length == 0) return Refused("The ride's zone is missing");

        return wanted.SaidNo.Concat(wanted.AskedAlready).FirstOrDefault(id => !Guid.TryParse(id, out _)) is { } wrong
            ? Refused($"\"{wrong}\" is not a cab's id")
            : null;
    }

    private static Status? Refused(string reason) => new Status(StatusCode.InvalidArgument, reason);
}
