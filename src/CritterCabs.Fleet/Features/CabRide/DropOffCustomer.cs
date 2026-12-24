// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DropOffCustomer.
/// </summary>
public record DropOffCustomer(Guid CabId, Guid RideId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DropOffCustomer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record CustomerDroppedOff(Guid CabId, Guid RideId, DateTimeOffset DroppedOffAt);
