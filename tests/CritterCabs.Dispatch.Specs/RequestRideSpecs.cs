using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;

namespace CritterCabs.Dispatch.Specs;

// Request a ride. A customer asks the company for a ride, now.
[BobcatFeature("RequestRide"), BobcatScenario(Lifecycle = Lifecycle.Acceptance)]
[BobcatSlice(SliceType = typeof(RequestRide), Chapter = "Cab ride")]
public class RequestRideSpecs
{
    [Test]
    public void requests_a_ride()
    {
        // Given the clock says 08:00:00
        // When RequestRide: ride a1, Harbour, 1 Quay Street
        // Then RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void does_nothing_the_second_time()
    {
        // Given RideRequested: ride a1, Harbour, 1 Quay Street, Jan 4, 08:00
        // When RequestRide: ride a1, Harbour, 1 Quay Street
        // Then the ride handles it and records nothing, and it is no refusal
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_zone_dispatch_does_not_know()
    {
        // Given nothing
        // When RequestRide: ride a1, Moon, 1 Quay Street
        // Then it is refused: "There is no zone called Moon"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }

    [Test]
    public void refuses_a_ride_with_no_address()
    {
        // Given nothing
        // When RequestRide: ride a1, Harbour, no address
        // Then it is refused: "A ride needs an address"
        // And nothing is recorded
        throw new NotImplementedException("Pending: declared before the behaviour it describes.");
    }
}
