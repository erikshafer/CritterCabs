// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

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
