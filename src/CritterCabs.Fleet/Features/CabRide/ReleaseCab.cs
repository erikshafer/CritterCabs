// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ReleaseCab.
/// </summary>
public record ReleaseCab(Guid CabId, Guid OfferId, Guid RideId, string Reason, DateTimeOffset SentAt);

/// <summary>
/// emitted by ReleaseCab.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record CabReleased(Guid CabId, Guid RideId, string Reason, DateTimeOffset ReleasedAt);
