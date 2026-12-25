using Wolverine;

namespace CritterCabs.Dispatch.CabRide;

/// <summary>
/// One ride, from the customer's request to its end. It is a saga whose state is its own stream of events.
/// </summary>
public class Ride : EventSourcedSaga
{
    public Guid Id { get; set; }
    public string Zone { get; set; } = "";
    public string Address { get; set; } = "";

    public void Apply(RideRequested e) => (Id, Zone, Address) = (e.RideId, e.Zone, e.Address);
}
