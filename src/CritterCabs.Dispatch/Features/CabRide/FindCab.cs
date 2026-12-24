// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of FindCab.
/// </summary>
public record FindCab(Guid RideId);

/// <summary>
/// emitted by FindCab.
/// consumed by RideStatus.
/// </summary>
public record RideOffered(Guid RideId, Guid OfferId, Guid CabId, int CabNumber, DateTimeOffset HoldsUntil);

/// <summary>
/// emitted by FindCab.
/// consumed by RideStatus.
/// </summary>
public record NoCabFound(Guid RideId, DateTimeOffset GaveUpAt);
