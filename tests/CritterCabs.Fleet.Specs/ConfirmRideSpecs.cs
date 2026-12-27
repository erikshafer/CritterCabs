using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Confirm the ride to the cab. The cab learns that the ride is its own, and where to go.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ConfirmRide"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ConfirmRide), Chapter = "Cab ride")]
public class ConfirmRideSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task gives_the_cab_the_address()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenEventsOn<Cab>(Cab12, new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
    }

    [Test]
    public async Task ignores_a_confirmation_that_comes_after_the_release()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenHandled<ConfirmRide>();
        ThenNothingCaused();
    }

    [Test]
    public async Task does_nothing_the_second_time()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 0, 11));

        await WhenTold(new ConfirmRide(Cab12, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenHandled<ConfirmRide>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await WhenCalled(new ConfirmRide(Cab99, Offer1, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such cab");
        ThenNothingCaused();
    }

    // The request that a call of Dispatch's brings. See ReceiveOfferSpecs for why the act is not the call itself
    private Task WhenTold(ConfirmRide command) => WhenReceived(Request(command));

    private Task WhenCalled(ConfirmRide command) => WhenCalled("Dispatch calls Fleet", async () => await Calls.ConfirmRideAsync(Request(command)));

    private static RideConfirmation Request(ConfirmRide command) => new()
    {
        CabId = command.CabId.ToString(), OfferId = command.OfferId.ToString(), RideId = command.RideId.ToString(),
        Address = command.Address, SentAt = command.SentAt.ToTimestamp()
    };
}
