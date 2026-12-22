using Wolverine;
using Wolverine.Actors;
using Wolverine.Persistence.Sagas;

namespace Spike03;

public record StartShift(Guid CabId, string Driver);
public record OfferRide(Guid CabId, string Ride);
public record BoardPassenger(Guid CabId, string Ride);
public record HeadToPickup(Guid CabId, string Ride, int WithinMinutes);
public record Dawdle(Guid CabId, int Milliseconds);

public record CabCommissioned(Guid CabId);
public record ShiftStarted(Guid CabId, string Driver);
public record RideAccepted(Guid CabId, string Ride, string Driver);
public record PassengerBoarded(Guid CabId, string Ride);
public record HeadedToPickup(Guid CabId, string Ride);
public record PickupMissed(Guid CabId, string Ride);

public record TellDispatch(Guid CabId, string Ride);

// A reminder's message is always for the actor that set it, so it needs no id
public record PickupOverdue(string Ride);

public class CabNotOnShiftException(Guid cabId) : Exception($"Cab {cabId} is not on shift");

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }
    public string? Driver { get; set; }

    public static ShiftStarted Start(StartShift command) => new(command.CabId, command.Driver);

    // The driver comes from the shift, so the event shows which state the decision was made on
    public RideAccepted Handle(OfferRide offer) => new(offer.CabId, offer.Ride, Driver ?? throw new CabNotOnShiftException(Id));

    public static void NotFound(OfferRide offer) => throw new CabNotOnShiftException(offer.CabId);

    public (PassengerBoarded, OutgoingMessages) Handle(BoardPassenger command) =>
        (new(command.CabId, command.Ride), [new TellDispatch(command.CabId, command.Ride)]);

    public HeadedToPickup Handle(HeadToPickup command, TimeProvider time)
    {
        ScheduleReminder("pickup-deadline", new PickupOverdue(command.Ride), time.GetUtcNow().AddMinutes(command.WithinMinutes));
        return new(command.CabId, command.Ride);
    }

    public PickupMissed Handle(PickupOverdue overdue) => new(Id, overdue.Ride);

    // Holds the mailbox, to see if a spec's act waits for it
    public Task Handle(Dawdle dawdle) => Task.Delay(dawdle.Milliseconds);

    public void Apply(CabCommissioned e) => Id = e.CabId;

    public void Apply(ShiftStarted e) => (Id, Driver) = (e.CabId, e.Driver);

    public void Apply(RideAccepted e)
    {
    }

    public void Apply(PassengerBoarded e)
    {
    }

    public void Apply(HeadedToPickup e)
    {
    }

    public void Apply(PickupMissed e)
    {
    }
}

public static class TellDispatchHandler
{
    public static void Handle(TellDispatch message)
    {
    }
}

public record StartReportingShift([property: SagaIdentity] Guid CabId);
public record ReportPosition([property: SagaIdentity] Guid CabId);
public record PositionReported(Guid CabId);
public record ReportingShiftStarted(Guid CabId);
public record CheckIn;
public record CheckedIn(Guid CabId);

// A cab with a recurring reminder. It is an actor of its own, so that the deadline is measured without it
[Actor("reporting-cab")]
[ActorReminder("check-in", typeof(CheckIn), IntervalSeconds = 60)]
public class ReportingCab : EventSourcedActor
{
    public Guid Id { get; set; }
    public int CheckIns { get; set; }

    public static ReportingShiftStarted Start(StartReportingShift command) => new(command.CabId);

    public PositionReported Handle(ReportPosition command) => new(command.CabId);

    public CheckedIn Handle(CheckIn reminder) => new(Id);

    public void Apply(ReportingShiftStarted e) => Id = e.CabId;

    public void Apply(PositionReported e)
    {
    }

    public void Apply(CheckedIn e) => CheckIns++;
}
