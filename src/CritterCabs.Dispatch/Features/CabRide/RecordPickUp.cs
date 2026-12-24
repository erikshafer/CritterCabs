// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of RecordPickUp.
/// </summary>
public record RecordPickUp(Guid RideId, Guid CabId, DateTimeOffset PickedUpAt);

/// <summary>
/// emitted by RecordPickUp.
/// consumed by RideStatus.
/// </summary>
public record RideStarted(Guid RideId, Guid CabId, DateTimeOffset StartedAt);
