// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the stream started by RequestRide.
/// the aggregate behind FindCab, AssignRide, TurnDownOffer, LapseOffer, RecordPickUp, RecordDropOff, CancelRide.
/// </summary>
public class Ride { public Guid Id { get; set; } }
