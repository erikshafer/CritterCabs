// Imported from an event model by `critterstack import-event-model`.
//
// A stub has only the fields the model names, typed from what it declares or from its
// example values, plus an Id where the model names no identity. Add the rest as the
// behaviour takes shape. Nothing regenerates this file, so your edits are safe.

using System;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// the command of TurnDownOffer.
/// </summary>
public record TurnDownOffer(Guid RideId, Guid OfferId, Guid CabId, string TurnedDownBy);

/// <summary>
/// emitted by TurnDownOffer.
/// </summary>
public record OfferTurnedDown(Guid RideId, Guid OfferId, Guid CabId, string TurnedDownBy, DateTimeOffset TurnedDownAt);
