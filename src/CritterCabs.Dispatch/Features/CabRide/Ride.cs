using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// One ride, from the customer's request to its end. It is a saga whose state is its own stream of events.
/// </summary>
/// <remarks>
/// A message that comes twice, or too late, finds that the ride has moved on, and changes nothing. A handler returns its
/// messages in <see cref="OutgoingMessages" />, since Wolverine saves anything else as an event.
/// </remarks>
public class Ride : EventSourcedSaga
{
    /// <summary>How long a driver has to answer an offer</summary>
    public static readonly TimeSpan OfferHolds = TimeSpan.FromSeconds(30);

    /// <summary>How much longer Dispatch waits, for a yes that was given in time and is still on its way</summary>
    public static readonly TimeSpan LateYes = TimeSpan.FromSeconds(6);

    /// <summary>When Dispatch looks again, if the ride has no offer by then</summary>
    public static readonly TimeSpan NextLook = TimeSpan.FromSeconds(30);

    /// <summary>How long after the request Dispatch looks no more</summary>
    public static readonly TimeSpan LongestSearch = TimeSpan.FromMinutes(10);

    public Guid Id { get; set; }
    public string Zone { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTimeOffset RequestedAt { get; set; }

    /// <summary>The ride needs a cab, and no offer is open</summary>
    public bool Looking { get; set; }

    /// <summary>The offer that is open</summary>
    public RideOffered? Offer { get; set; }

    /// <summary>The cabs that had an offer of this ride. They are asked again only when no other is free</summary>
    public HashSet<Guid> AskedAlready { get; set; } = [];

    /// <summary>The cabs whose own driver said no. They are not asked again</summary>
    public HashSet<Guid> SaidNo { get; set; } = [];

    public (NoCabFound?, OutgoingMessages) Handle(FindCab _, TimeProvider time)
    {
        if (!Looking) return (null, []);

        var now = time.GetUtcNow();
        if (now - RequestedAt >= LongestSearch) return (new NoCabFound(Id, now), []);

        // The next look is saved together with the question. The answer can get lost, and nobody else would look then
        var next = new OutgoingMessages { new AskForCab(Id, Zone, [.. SaidNo], [.. AskedAlready]) };
        next.Schedule(new FindCab(Id), now + NextLook);
        return (null, next);
    }

    public (RideOffered?, OutgoingMessages) Handle(FleetAnswered answer, TimeProvider time)
    {
        var next = new OutgoingMessages();
        if (!Looking) return (null, next);

        var now = time.GetUtcNow();
        if (answer.Cab is not { } cab) return (null, next);

        var offer = new RideOffered(Id, Guid.CreateVersion7(), cab.CabId, cab.CabNumber, now + OfferHolds);
        next.Add(new SendOffer(Id, offer.OfferId, offer.CabId, Zone, offer.HoldsUntil));
        next.Schedule(new LapseOffer(Id, offer.OfferId), offer.HoldsUntil + LateYes);
        return (offer, next);
    }

    // The timer of an offer runs on after its answer. So it names its offer, and an answered one is no longer open
    public (OfferLapsed?, OutgoingMessages) Handle(LapseOffer command, TimeProvider time) =>
        Offer is { } offer && offer.OfferId == command.OfferId
            ? (new OfferLapsed(Id, offer.OfferId, offer.CabId, time.GetUtcNow()), [new FindCab(Id)])
            : (null, []);

    public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);

    public void Apply(RideOffered e)
    {
        AskedAlready.Add(e.CabId);
        (Looking, Offer) = (false, e);
    }

    public void Apply(OfferLapsed _) => LookAgain();

    public void Apply(OfferTurnedDown e)
    {
        if (e.TurnedDownBy == "Driver") SaidNo.Add(e.CabId);
        LookAgain();
    }

    public void Apply(RideAssigned _) => StopLooking();

    public void Apply(RideCancelled _) => StopLooking();

    public void Apply(NoCabFound _) => StopLooking();

    private void LookAgain() => (Looking, Offer) = (true, null);

    private void StopLooking() => (Looking, Offer) = (false, null);
}
