using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Dispatch.CabRide;
using static CritterCabs.Dispatch.Specs.Known;

namespace CritterCabs.Dispatch.Specs;

// Request a ride. A customer asks the company for a ride, now.
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("RequestRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(RequestRide), Chapter = "Cab ride")]
public class RequestRideSpecs(DispatchHost dispatch) : DispatchSpec(dispatch)
{
    [Test]
    public async Task requests_a_ride()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenEventsOn<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        ThenMessageSent(new FindCab(Ride1));
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "1 Quay Street"));

        ThenResponseIs(201);
        ThenNothingCaused();
        ThenNoMessageSent<FindCab>();
    }

    [Test]
    public async Task refuses_the_same_ride_from_another_address()
    {
        await GivenEvents<Ride>(Ride1, new RideRequested(Ride1, "Harbour", "1 Quay Street", Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenPosted(new RequestRide(Ride1, "Harbour", "7 Quay Street"));

        ThenRefusedWith("This ride was already asked for, from 1 Quay Street in Harbour");
        ThenResponseIs(409);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_zone_dispatch_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Moon", "1 Quay Street"));

        ThenRefusedWith("There is no zone called Moon");
        ThenResponseIs(400);
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_ride_with_no_address()
    {
        GivenTheTimeIs(Jan(4, 8, 0));

        await WhenPosted(new RequestRide(Ride1, "Harbour", ""));

        ThenRefusedWith("A ride needs an address");
        ThenResponseIs(400);
        ThenNothingCaused();
    }
}
