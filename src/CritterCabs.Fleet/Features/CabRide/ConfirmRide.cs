// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ConfirmRide.
/// </summary>
public record ConfirmRide(Guid CabId, Guid OfferId, Guid RideId, string Address, DateTimeOffset SentAt);

/// <summary>
/// emitted by ConfirmRide.
/// consumed by TerminalScreen.
/// </summary>
public record RideConfirmed(Guid CabId, Guid RideId, string Address, DateTimeOffset ConfirmedAt);
