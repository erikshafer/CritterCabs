using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Release a cab. The ride is not this cab's, or no longer: its yes came too late, or the ride was cancelled. The cab
// keeps its place in the zone, unless it can't come.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("ReleaseCab"), BobcatScenario]
[BobcatSlice(SliceType = typeof(ReleaseCab), Chapter = "Cab ride")]
public class ReleaseCabSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task releases_a_cab_whose_yes_came_too_late()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 0, 32));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Too late", Jan(4, 8, 0, 32)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Too late", Jan(4, 8, 0, 32)));
    }

    [Test]
    public async Task releases_a_cab_that_is_on_its_way()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
    }

    [Test]
    public async Task takes_an_open_offer_back()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)));
        GivenTheTimeIs(Jan(4, 8, 0, 20));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));

        ThenEventsOn<Cab>(Cab12, new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 0, 20)));
    }

    [Test]
    public async Task ignores_a_release_once_the_customer_is_on_board()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_a_second_offer_of_the_same_ride_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferReceived(Cab12, Offer4, Ride1, "Harbour", Jan(4, 8, 1, 6), Jan(4, 8, 0, 36)));
        GivenTheTimeIs(Jan(4, 8, 0, 40));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Too late", Jan(4, 8, 0, 37)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
    }

    [Test]
    public async Task leaves_the_next_ride_alone()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Harbour", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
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
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 4));

        await WhenTold(new ReleaseCab(Cab12, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenHandled<ReleaseCab>();
        ThenNothingCaused();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        await WhenCalled(new ReleaseCab(Cab99, Offer1, Ride1, "Customer cancelled", Jan(4, 8, 4)));

        ThenTheCallIsRefused(StatusCode.NotFound, "There is no such cab");
        ThenNothingCaused();
    }

    // The request that a call of Dispatch's brings. See ReceiveOfferSpecs for why the act is not the call itself
    private Task WhenTold(ReleaseCab command) => WhenReceived(Request(command));

    private Task WhenCalled(ReleaseCab command) => WhenCalled("Dispatch calls Fleet", async () => await Calls.ReleaseCabAsync(Request(command)));

    private static CabRelease Request(ReleaseCab command) => new()
    {
        CabId = command.CabId.ToString(), OfferId = command.OfferId.ToString(), RideId = command.RideId.ToString(),
        Reason = command.Reason, SentAt = command.SentAt.ToTimestamp()
    };
}
