// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of ReceiveOffer.
/// </summary>
public record ReceiveOffer(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset SentAt);

/// <summary>
/// emitted by ReceiveOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferReceived(Guid CabId, Guid OfferId, Guid RideId, string Zone, DateTimeOffset HoldsUntil, DateTimeOffset OfferedAt);
