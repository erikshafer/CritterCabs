using Wolverine;
using Wolverine.Actors;

namespace Spike06;

public record OfferRide(Guid CabId, Guid RideId);
public record RideAnswer(Guid CabId, Guid RideId, string Answer);
public record LoseRide(Guid CabId, Guid RideId);

public record ShiftStarted(Guid CabId, string Driver);
public record RideAccepted(Guid CabId, Guid RideId);
public record RideSettled(Guid CabId, Guid RideId, string Answer);
public record RideLost(Guid CabId, Guid RideId);

// Cascaded to a durable local queue, whose handler makes the call
public record AskForRide(Guid CabId, Guid RideId);

[Actor("cab")]
public partial class Cab : EventSourcedActor
{
    public Guid Id { get; set; }
    public string? Driver { get; set; }

    public (RideAccepted, OutgoingMessages) Handle(OfferRide offer) =>
        (new(offer.CabId, offer.RideId), [new AskForRide(offer.CabId, offer.RideId)]);

    public RideSettled Handle(RideAnswer answer) => new(answer.CabId, answer.RideId, answer.Answer);

    // Wolverine tells an actor when a message it sent ends as a dead letter
    public RideSettled Handle(Fault<AskForRide> fault) => new(fault.Message.CabId, fault.Message.RideId, $"a fault, {fault.Exception.Type}");

    public RideLost Handle(LoseRide lost) => new(lost.CabId, lost.RideId);

    public void Apply(ShiftStarted e) => (Id, Driver) = (e.CabId, e.Driver);

    public void Apply(RideAccepted e)
    {
    }

    public void Apply(RideSettled e)
    {
    }

    public void Apply(RideLost e)
    {
    }
}
