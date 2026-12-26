using CritterCabs.Contracts;
using Wolverine.Grpc;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Fleet's side of fleet.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request.
/// </summary>
/// <remarks>
/// What no handler could read is refused by a <c>Validate</c> beside the handler, with an <see cref="ArgumentException" />, which
/// Wolverine answers as InvalidArgument. WolverineFx.Grpc 7.4.2 runs a <c>Validate</c> in this class before every call, whatever
/// request it is for, so with two calls there can be none here.
/// </remarks>
[WolverineGrpcService]
public abstract class FleetGrpcService : FleetCalls.FleetCallsBase;
