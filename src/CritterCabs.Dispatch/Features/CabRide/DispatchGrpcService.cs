using CritterCabs.Contracts;
using Wolverine.Grpc;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// Dispatch's side of dispatch.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request. The checks of a call are beside its handler, as in Fleet.
/// </summary>
[WolverineGrpcService]
public abstract class DispatchGrpcService : DispatchCalls.DispatchCallsBase;
