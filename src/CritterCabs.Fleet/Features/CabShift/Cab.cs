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

    /// <summary>The shifts that are over, to tell a late message for one from a message for a shift the cab never had</summary>
    public HashSet<Guid> EndedShifts { get; set; } = [];

    public bool Had(Guid shiftId) => ShiftId == shiftId || EndedShifts.Contains(shiftId);

    // Two starts can both pass the endpoint's check while the first waits for the cab. So the cab looks again, and
    // ignores the second, as it ignores a start it has already had
    public ShiftStarted? Handle(StartShift command, [Entity(nameof(StartShift.DriverId))] Driver driver) =>
        ShiftId is not null || Had(command.ShiftId)
            ? null
            : new ShiftStarted(Id, CabNumber, command.ShiftId, driver.Id, driver.DriverNumber, command.Zone, command.SentAt);

    public void Apply(CabCommissioned e) => CabNumber = e.CabNumber;

    public void Apply(TerminalInstalled e) => TerminalId = e.TerminalId;

    public void Apply(ShiftStarted e) => (ShiftId, DriverId) = (e.ShiftId, e.DriverId);

    public void Apply(ShiftEnded e)
    {
        EndedShifts.Add(e.ShiftId);
        (ShiftId, DriverId) = (null, null);
    }
}
