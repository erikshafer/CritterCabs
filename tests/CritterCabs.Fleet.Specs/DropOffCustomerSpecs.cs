using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Drop the customer off. The customer gets out, and the cab is free again.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("DropOffCustomer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(DropOffCustomer), Chapter = "Cab ride")]
public class DropOffCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task drops_the_customer_off()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25, 2));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 8, 25).ToTimestamp() });
    }

    [Test]
    public async Task lets_the_office_record_a_drop_off()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        // The terminal is dead, so the office takes the ride's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new DropOffCustomer(Cab12, board!.Single().RideId!.Value, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 8, 25).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_drop_off_whose_time_is_before_the_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 7, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 7, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 7, 25).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_drop_off_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 15, 25)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 15, 25)));
        ThenDispatchHears(new CabDropOff { RideId = $"{Ride1}", CabId = $"{Cab12}", DroppedOffAt = Jan(4, 15, 25).ToTimestamp() });
    }

    [Test]
    public async Task refuses_before_the_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("The customer is not on board");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab99, Ride1, Jan(4, 8, 25)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<DropOffCustomer>();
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
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 26, 30), Jan(4, 8, 26)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 26, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 26, 11)),
            new CustomerPickedUp(Cab12, Ride2, Jan(4, 8, 30)));
        GivenTheTimeIs(Jan(4, 8, 30));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenHandled<DropOffCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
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
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)));
        GivenTheTimeIs(Jan(4, 8, 25));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenHandled<DropOffCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_when_it_comes_again_after_the_shift_s_end()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)),
            new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 25)),
            new ShiftEnded(Cab12, Shift1, Jan(4, 14, 0)));
        GivenTheTimeIs(Jan(4, 14, 5));

        await WhenPosted(new DropOffCustomer(Cab12, Ride1, Jan(4, 8, 25)));

        ThenResponseIs(202);
        ThenHandled<DropOffCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
