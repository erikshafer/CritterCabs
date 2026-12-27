using Bobcat;
using Bobcat.TUnit;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf.WellKnownTypes;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

// Pick the customer up. The customer gets in.
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[BobcatFeature("PickUpCustomer"), BobcatScenario]
[BobcatSlice(SliceType = typeof(PickUpCustomer), Chapter = "Cab ride")]
public class PickUpCustomerSpecs(FleetHost fleet) : FleetSpec(fleet)
{
    [Test]
    public async Task picks_the_customer_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10, 2));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() });
    }

    [Test]
    public async Task lets_the_office_record_a_pick_up()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        // The terminal is dead, so the office takes the ride's id from its board
        var board = await WhenReading<CabOnShift[]>("/cabs/on-shift");
        await WhenPosted(new PickUpCustomer(Cab12, board!.Single().RideId!.Value, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 8, 10).ToTimestamp() });
    }

    [Test]
    public async Task takes_a_pick_up_whose_time_is_too_far_ahead()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 15, 10)));

        ThenResponseIs(202);
        ThenEventsOn<Cab>(Cab12, new CustomerPickedUp(Cab12, Ride1, Jan(4, 15, 10)));
        ThenDispatchHears(new CabPickUp { RideId = $"{Ride1}", CabId = $"{Cab12}", PickedUpAt = Jan(4, 15, 10).ToTimestamp() });
    }

    [Test]
    public async Task refuses_before_dispatch_has_confirmed()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Dispatch has not confirmed this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_lost()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_the_last_ride_once_the_cab_has_the_next()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 4)),
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 5, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_ride_the_cab_never_had()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("Cab 12 does not have this ride");
        ThenResponseIs(409);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task refuses_a_cab_fleet_does_not_know()
    {
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab99, Ride1, Jan(4, 8, 10)));

        ThenRefusedWith("There is no such cab");
        ThenResponseIs(404);
        ThenNothingCaused();
        ThenNoMessageSent<PickUpCustomer>();
    }

    [Test]
    public async Task ignores_a_pick_up_that_got_past_the_check()
    {
        await GivenEvents<Cab>(Cab12,
            new CabCommissioned(Cab12, 12, Jan(1, 9, 0)),
            new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0)),
            new OfferReceived(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0)),
            new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10)),
            new RideConfirmed(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 11)),
            new CabReleased(Cab12, Ride1, "Customer cancelled", Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenHandled<PickUpCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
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
            new OfferReceived(Cab12, Offer2, Ride2, "Station", Jan(4, 8, 5, 30), Jan(4, 8, 5)),
            new OfferAccepted(Cab12, Offer2, Ride2, Jan(4, 8, 5, 10)),
            new RideConfirmed(Cab12, Ride2, "2 Station Road", Jan(4, 8, 5, 11)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenReceived(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenHandled<PickUpCustomer>();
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
            new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 10)));
        GivenTheTimeIs(Jan(4, 8, 10));

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenHandled<PickUpCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }

    [Test]
    public async Task does_nothing_when_it_comes_again_after_the_drop_off()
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

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenHandled<PickUpCustomer>();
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

        await WhenPosted(new PickUpCustomer(Cab12, Ride1, Jan(4, 8, 10)));

        ThenResponseIs(202);
        ThenHandled<PickUpCustomer>();
        ThenNothingCaused();
        ThenDispatchHearsNothing();
    }
}
