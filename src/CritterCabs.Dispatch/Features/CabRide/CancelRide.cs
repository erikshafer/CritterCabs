// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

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
