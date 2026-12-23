// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of CommissionCab.
/// </summary>
public record CommissionCab(int CabNumber, DateTimeOffset SentAt);

/// <summary>
/// emitted by CommissionCab.
/// </summary>
public record CabCommissioned(Guid CabId, int CabNumber, DateTimeOffset CommissionedAt);
