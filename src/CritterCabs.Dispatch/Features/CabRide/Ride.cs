using CritterCabs.Contracts;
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

    /// <summary>The newest offer, open or not</summary>
    public Guid? LastOffer { get; set; }

    /// <summary>The offer that is open</summary>
    public RideOffered? Offer { get; set; }

    /// <summary>The offer that the ride's cab said yes to</summary>
    public Guid? AssignedOffer { get; set; }

    /// <summary>The cab that has the ride. A cancel leaves it here, since the customer can have got in just before</summary>
    public Guid? CabId { get; set; }

    /// <summary>The customer has got in, and perhaps out again</summary>
    public bool Started { get; set; }

    /// <summary>The customer is out again, so the ride is over</summary>
    public bool Completed { get; set; }

    /// <summary>Why the ride was cancelled. The customer can have got in all the same</summary>
    public string? Cancelled { get; set; }

    /// <summary>Dispatch looks no more, and no cab was found</summary>
    public bool GaveUp { get; set; }

    /// <summary>The cabs that had an offer of this ride. They are asked again only when no other is free</summary>
    public HashSet<Guid> AskedAlready { get; set; } = [];

    /// <summary>The cabs whose own driver said no. They are not asked again</summary>
    public HashSet<Guid> SaidNo { get; set; } = [];

    public (NoCabFound?, OutgoingMessages) Handle(FindCab command, TimeProvider time)
    {
        if (!Looking || command.After != LastOffer) return (null, []);

        var now = time.GetUtcNow();
        if (now - RequestedAt >= LongestSearch) return (new NoCabFound(Id, now), []);

        // The next look is saved together with the question. The answer can get lost, and nobody else would look then
        var next = new OutgoingMessages { new AskForCab(Id, Zone, [.. SaidNo], [.. AskedAlready]) };
        next.Schedule(new FindCab(Id, LastOffer), now + NextLook);
        return (null, next);
    }

    public (RideOffered?, OutgoingMessages) Handle(FleetAnswered answer, TimeProvider time)
    {
        var next = new OutgoingMessages();
        if (!Looking) return (null, next);

        var now = time.GetUtcNow();

        // An answer that was held up can name a cab whose driver has said no since. The look that came after that no has an answer of its own
        if (answer.Cab is not { } cab || SaidNo.Contains(cab.CabId)) return (null, next);

        var offer = new RideOffered(Id, Guid.CreateVersion7(), cab.CabId, cab.CabNumber, now + OfferHolds);
        next.Add(new SendOffer(Id, offer.OfferId, offer.CabId, Zone, offer.HoldsUntil));
        next.Schedule(new LapseOffer(Id, offer.OfferId), offer.HoldsUntil + LateYes);
        return (offer, next);
    }

    // The timer of an offer runs on after its answer. So it names its offer, and an answered one is no longer open
    public (OfferLapsed?, OutgoingMessages) Handle(LapseOffer command, TimeProvider time) =>
        Offer is { } offer && offer.OfferId == command.OfferId
            ? (new OfferLapsed(Id, offer.OfferId, offer.CabId, time.GetUtcNow()), [new FindCab(Id, offer.OfferId)])
            : (null, []);

    // Every yes is answered, or its cab would wait for ever. Only the ride's own cab is told nothing, when its yes comes again.
    // The reason of a cancel is about the ride's own cab when there was one, such as "Cab can't come". Any other cab is only too late
    public (RideAssigned?, OutgoingMessages) Handle(AssignRide command, TimeProvider time) =>
        Offer is { } offer && offer.OfferId == command.OfferId
            ? (new RideAssigned(Id, offer.CabId, offer.CabNumber, time.GetUtcNow()), [new SendConfirmation(Id, offer.OfferId, offer.CabId, Address)])
        : AssignedOffer == command.OfferId ? (null, [])
        : (null, [new SendRelease(Id, command.OfferId, command.CabId, CabId is null && Cancelled is { } reason ? reason : "Too late")]);

    // A no can come after the lapse, or twice. Then its offer is no longer open
    public (OfferTurnedDown?, OutgoingMessages) Handle(TurnDownOffer command, TimeProvider time) =>
        Offer is { } offer && offer.OfferId == command.OfferId
            ? (new OfferTurnedDown(Id, offer.OfferId, offer.CabId, command.TurnedDownBy, time.GetUtcNow()), [new FindCab(Id, offer.OfferId)])
            : (null, []);

    // It can come twice, and after the drop-off. It can cross a cancel too, and then the ride goes on, with the customer on board
    public RideStarted? Handle(RecordPickUp command) =>
        CabId == command.CabId && !Started ? new RideStarted(Id, command.CabId, command.PickedUpAt) : null;

    // It can come twice, and before the pick-up, since the two calls don't keep their order. It can cross a cancel too
    public RideCompleted? Handle(RecordDropOff command) =>
        CabId == command.CabId && !Completed ? new RideCompleted(Id, command.CabId, command.DroppedOffAt) : null;

    /// <summary>
    /// Why the ride can't be cancelled. The same cancel again is no refusal, so whoever never got the answer can send it again. It is
    /// one once the customer has got in all the same, since the ride goes on then
    /// </summary>
    public string? WhyNot(CancelRide cancel) =>
        Completed || GaveUp ? "The ride is over"
        : Started ? "The customer is on board"
        : Cancelled == cancel.Reason ? null
        : Cancelled is not null ? $"This ride was already cancelled: {Cancelled}"
        : CabId is null && cancel.Reason != CancelReasons.CustomerCancelled ? "No cab has this ride yet"
        : null;

    // The cab that has the ride is released, or the one that has an offer of it. An offer can still be on its way then, and get to
    // the cab after this. A yes to it is answered with the reason
    public (RideCancelled?, OutgoingMessages) Cancel(string reason, DateTimeOffset now) =>
        Cancelled is not null ? (null, [])
        : (new RideCancelled(Id, reason, now),
            Offer is { } offer ? [new SendRelease(Id, offer.OfferId, offer.CabId, reason)]
            : CabId is { } cab ? [new SendRelease(Id, AssignedOffer!.Value, cab, reason)]
            : []);

    public void Apply(RideRequested e) => (Id, Zone, Address, RequestedAt, Looking) = (e.RideId, e.Zone, e.Address, e.RequestedAt, true);

    public void Apply(RideOffered e)
    {
        AskedAlready.Add(e.CabId);
        (Looking, Offer, LastOffer) = (false, e, e.OfferId);
    }

    public void Apply(OfferLapsed _) => LookAgain();

    public void Apply(OfferTurnedDown e)
    {
        if (e.TurnedDownBy == "Driver") SaidNo.Add(e.CabId);
        LookAgain();
    }

    public void Apply(RideAssigned e)
    {
        (AssignedOffer, CabId) = (Offer?.OfferId, e.CabId);
        StopLooking();
    }

    public void Apply(RideStarted _) => Started = true;

    public void Apply(RideCompleted _) => (Started, Completed) = (true, true);

    public void Apply(RideCancelled e)
    {
        Cancelled = e.Reason;
        StopLooking();
    }

    public void Apply(NoCabFound _)
    {
        GaveUp = true;
        StopLooking();
    }

    private void LookAgain() => (Looking, Offer) = (true, null);

    private void StopLooking() => (Looking, Offer) = (false, null);
}
