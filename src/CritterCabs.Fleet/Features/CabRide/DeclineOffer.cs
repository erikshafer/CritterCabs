// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// the command of DeclineOffer.
/// </summary>
public record DeclineOffer(Guid CabId, Guid OfferId, DateTimeOffset SentAt);

/// <summary>
/// emitted by DeclineOffer.
/// consumed by FreeCab, TerminalScreen.
/// </summary>
public record OfferDeclined(Guid CabId, Guid OfferId, Guid RideId, DateTimeOffset DeclinedAt);
