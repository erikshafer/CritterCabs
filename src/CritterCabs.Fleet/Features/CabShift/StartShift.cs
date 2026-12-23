// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// the command of StartShift.
/// </summary>
public record StartShift(Guid CabId, Guid ShiftId, Guid DriverId, Guid TerminalId, string Zone, DateTimeOffset SentAt);

/// <summary>
/// emitted by StartShift.
/// consumed by CabOnShift.
/// </summary>
public record ShiftStarted(Guid CabId, int CabNumber, Guid ShiftId, Guid DriverId, int DriverNumber, string Zone, DateTimeOffset StartedAt);
