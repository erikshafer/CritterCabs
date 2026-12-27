using CritterCabs.Fleet.CabRide;
using JasperFx;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Persistence;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// One of the company's cabs, for its whole life. It is an actor, so it handles its messages one at a time, and what it
/// decides is kept as events on its own stream.
/// </summary>
[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }
    public int CabNumber { get; set; }
    public Guid? TerminalId { get; set; }

    /// <summary>The shift that is open now, and who drives it</summary>
    public Guid? ShiftId { get; set; }

    public Guid? DriverId { get; set; }

    /// <summary>The ride the cab has, from its driver's yes until the drop-off or a release</summary>
    public Guid? RideId { get; set; }

    /// <summary>Dispatch has confirmed that ride. Until then the yes is only a claim</summary>
    public bool Confirmed { get; set; }

    /// <summary>The customer of that ride is in the cab</summary>
    public bool OnBoard { get; set; }

    /// <summary>The last ride that ended with a drop-off, to know its pick-up and its drop-off when they come again</summary>
    public Guid? LastRideId { get; set; }

    /// <summary>The newest offer the cab has had. It stays after its answer, to know the offer when it comes again</summary>
    public Guid? OfferId { get; set; }

    /// <summary>The ride that offer is for. The cab has it only once its driver says yes</summary>
    public Guid? OfferedRideId { get; set; }

    /// <summary>Until when that offer holds, as long as nobody has answered it</summary>
    public DateTimeOffset? OfferHoldsUntil { get; set; }

    /// <summary>The last offer that a driver said no to, to know that no when it comes again</summary>
    public Guid? DeclinedOfferId { get; set; }

    /// <summary>When the newest position of the open shift was sent. The start gives the first one</summary>
    public DateTimeOffset NewestPositionAt { get; set; }

    /// <summary>The shifts that are over, to tell a late message for one from a message for a shift the cab never had</summary>
    public HashSet<Guid> EndedShifts { get; set; } = [];

    public bool Had(Guid shiftId) => ShiftId == shiftId || EndedShifts.Contains(shiftId);

    // Two starts can both pass the endpoint's check while the first waits for the cab. So the cab looks again, and
    // ignores the second, as it ignores a start it has already had
    public ShiftStarted? Handle(StartShift command, [Entity(nameof(StartShift.DriverId))] Driver driver) =>
        ShiftId is not null || Had(command.ShiftId)
            ? null
            : new ShiftStarted(Id, CabNumber, command.ShiftId, driver.Id, driver.DriverNumber, command.Zone, command.SentAt);

    // Positions can arrive in another order than they were sent, or twice. One that is no newer is ignored. A newer one is
    // recorded even when the zone is the same, or an older one that comes after it would be taken for a move
    public ZoneEntered? Handle(EnterZone command) =>
        ShiftId == command.ShiftId && command.SentAt > NewestPositionAt
            ? new ZoneEntered(Id, command.ShiftId, command.Zone, command.SentAt)
            : null;

    // The driver can say yes to a ride while the end waits for the cab. So the cab looks again, and stays on shift for the ride.
    // An offer that is open ends with the shift. Without the no, its ride would wait for the lapse
    public (ShiftEnded?, OutgoingMessages) Handle(EndShift command, TimeProvider time) =>
        ShiftId == command.ShiftId && RideId is null
            ? (new ShiftEnded(Id, command.ShiftId, command.SentAt),
                HasOffer(time.GetUtcNow()) ? [new SendNo(OfferedRideId!.Value, OfferId!.Value, Id)] : [])
            : (null, []);

    // Two offers can both pass the check while the first waits for the cab. So the cab looks again, and says no to the second.
    // Without that no, its ride would wait 36 seconds for the lapse
    public (OfferReceived?, OutgoingMessages) Handle(ReceiveOffer command, TimeProvider time)
    {
        var now = time.GetUtcNow();
        return Ignores(command, now) ? (null, [])
            : WhyNot(command, now) is not null ? (null, [new SendNo(command.RideId, command.OfferId, Id)])
            : (new OfferReceived(Id, command.OfferId, command.RideId, command.Zone, command.HoldsUntil, now), []);
    }

    /// <summary>
    /// Why the cab can't take an offer now. An offer that it has had, or whose time is over, is no refusal. So the repeat of an
    /// offer that the driver said yes to does not come back as "Cab 12 has a ride"
    /// </summary>
    public string? WhyNot(ReceiveOffer offer, DateTimeOffset now) =>
        Ignores(offer, now) ? null
        : ShiftId is null ? $"Cab {CabNumber} is not on shift"
        : RideId is not null ? $"Cab {CabNumber} has a ride"
        : HasOffer(now) ? $"Cab {CabNumber} has another offer"
        : null;

    private bool Ignores(ReceiveOffer offer, DateTimeOffset now) => OfferId == offer.OfferId || OfferTime.IsOver(offer.HoldsUntil, now);

    /// <summary>An offer is open, and its time is not over</summary>
    private bool HasOffer(DateTimeOffset now) => OfferHoldsUntil is not null && !OfferTime.IsOver(OfferHoldsUntil, now);

    // The endpoint has judged the time, by Fleet's clock, and the yes can take 5 seconds more to get here. So the cab looks only
    // whether the offer is still open. It has told Dispatch once the yes is recorded, and not before
    public (OfferAccepted?, OutgoingMessages) Handle(AcceptOffer command, TimeProvider time) =>
        HasOpen(command.OfferId)
            ? (new OfferAccepted(Id, command.OfferId, OfferedRideId!.Value, time.GetUtcNow()), [new SendYes(OfferedRideId.Value, command.OfferId, Id)])
            : (null, []);

    /// <summary>The offer is the cab's newest, and nobody has answered it. Its time can be over</summary>
    public bool HasOpen(Guid offerId) => OfferId == offerId && OfferHoldsUntil is not null;

    /// <summary>The cab has a ride by a yes to this offer</summary>
    public bool HasRideBy(Guid offerId) => OfferId == offerId && RideId is not null;

    // As with a yes, the endpoint has judged the time, and the cab looks only whether the offer is still open
    public (OfferDeclined?, OutgoingMessages) Handle(DeclineOffer command, TimeProvider time) =>
        HasOpen(command.OfferId)
            ? (new OfferDeclined(Id, command.OfferId, OfferedRideId!.Value, time.GetUtcNow()),
                [new SendNo(OfferedRideId.Value, command.OfferId, Id, DriverSaidNo: true)])
            : (null, []);

    /// <summary>
    /// Why the driver can't say no to that offer. One who has said it already is no refusal. So a driver who never got the answer
    /// can send the no again, also when the cab has its next offer by then
    /// </summary>
    public string? WhyNot(DeclineOffer no, DateTimeOffset now) =>
        DeclinedOfferId == no.OfferId ? null
        : HasRideBy(no.OfferId) ? $"Cab {CabNumber} has accepted this ride"
        : HasOpen(no.OfferId) && HasOffer(now) ? null
        : $"This offer is not open to cab {CabNumber}";

    public RideConfirmed? Handle(ConfirmRide command, TimeProvider time) =>
        HasRideBy(command.OfferId) && !Confirmed
            ? new RideConfirmed(Id, command.RideId, command.Address, time.GetUtcNow())
            : null;

    // A customer who is on board has a ride, whatever Dispatch thought when it sent this
    public CabReleased? Handle(ReleaseCab command, TimeProvider time) =>
        HasOpen(command.OfferId) || HasRideBy(command.OfferId) && !OnBoard
            ? new CabReleased(Id, command.RideId, command.Reason, time.GetUtcNow())
            : null;

    // The customer can cancel while the pick-up waits for the cab. So the cab looks again
    public (CustomerPickedUp?, OutgoingMessages) Handle(PickUpCustomer command) =>
        RideId == command.RideId && WhyNot(command) is null && !OnBoard
            ? (new CustomerPickedUp(Id, command.RideId, command.SentAt), [new SendPickUp(command.RideId, Id, command.SentAt)])
            : (null, []);

    /// <summary>
    /// Why the cab can't pick up the customer of that ride. One who is on board already, or out again, is no refusal. So a driver
    /// who never got the answer can send the pick-up again
    /// </summary>
    public string? WhyNot(PickUpCustomer pickUp) =>
        LastRideId == pickUp.RideId ? null
        : RideId != pickUp.RideId ? $"Cab {CabNumber} does not have this ride"
        : !Confirmed ? "Dispatch has not confirmed this ride"
        : null;

    // The driver and the office can both report it, or one of them twice. By then the cab can have its next customer on board
    public (CustomerDroppedOff?, OutgoingMessages) Handle(DropOffCustomer command) =>
        RideId == command.RideId && OnBoard
            ? (new CustomerDroppedOff(Id, command.RideId, command.SentAt), [new SendDropOff(command.RideId, Id, command.SentAt)])
            : (null, []);

    /// <summary>Why the cab can't drop off the customer of that ride. One who is out already is no refusal</summary>
    public string? WhyNot(DropOffCustomer dropOff) =>
        LastRideId == dropOff.RideId ? null
        : RideId != dropOff.RideId ? $"Cab {CabNumber} does not have this ride"
        : !OnBoard ? "The customer is not on board"
        : null;

    public TerminalInstalled? Handle(InstallTerminal command) =>
        TerminalId == command.TerminalId ? null : new TerminalInstalled(Id, command.TerminalId, command.SentAt);

    // Two cabs can both be sent one terminal at the same instant, and both pass the endpoint's check. So can two starts of
    // one driver in two cabs. The unique indexes on the terminal and the driver, set in Program.cs, then let only one cab
    // save its event. The other ends up here, and ignores its message. Wolverine calls this for any message to the cab, and
    // nothing else of the cab's can clash
    public static void OnCommitFailed(DocumentAlreadyExistsException _)
    {
    }

    public void Apply(CabCommissioned e) => CabNumber = e.CabNumber;

    public void Apply(TerminalInstalled e) => TerminalId = e.TerminalId;

    public void Apply(ShiftStarted e) => (ShiftId, DriverId, NewestPositionAt) = (e.ShiftId, e.DriverId, e.StartedAt);

    public void Apply(ZoneEntered e) => NewestPositionAt = e.EnteredAt;

    public void Apply(OfferReceived e) => (OfferId, OfferedRideId, OfferHoldsUntil) = (e.OfferId, e.RideId, e.HoldsUntil);

    public void Apply(OfferAccepted e) => (RideId, OfferHoldsUntil) = (e.RideId, null);

    public void Apply(OfferDeclined e) => (DeclinedOfferId, OfferHoldsUntil) = (e.OfferId, null);

    public void Apply(RideConfirmed _) => Confirmed = true;

    public void Apply(CustomerPickedUp _) => OnBoard = true;

    public void Apply(CabReleased _) => EndRide();

    public void Apply(CustomerDroppedOff e)
    {
        LastRideId = e.RideId;
        EndRide();
    }

    public void Apply(ShiftEnded e)
    {
        EndedShifts.Add(e.ShiftId);
        (ShiftId, DriverId, OfferHoldsUntil) = (null, null, null); // An offer ends with its shift
    }

    private void EndRide() => (RideId, OfferHoldsUntil, Confirmed, OnBoard) = (null, null, false, false);
}
