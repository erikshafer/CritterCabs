using Bobcat;
using Bobcat.TUnit;
using Microsoft.Extensions.DependencyInjection;

namespace Spike06.Specs;

// Measure 7, spike 4's measure 2 (a). The other service calls the caller back while it handles the first call
public abstract class CallBack(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task the_other_service_asks_the_caller_who_drives(int repeat)
    {
        AlsoTrack(Pair.Other);
        Pair.Other.Services.GetRequiredService<WorkSettings>().AsksWhoDrives = true;
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));

        ThenHandled<WhoDrives>();
        await Other.ThenEventsOn<Ride>(Ride, 1, new CabAssigned(Ride, Cab, "Ann"), new CustomerTold(Ride));

        var driver = (await StreamAsync(Pair.Other, Ride)).OfType<CabAssigned>().Select(x => x.Driver);
        Line("7.2", repeat, $"(a) the driver the other service was told: {Join(driver)}; {await BothAsync()}");
    }
}

[BobcatFeature("A call back inside a call, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class CallBackInMemory(InMemory pair) : CallBack(pair);

[BobcatFeature("A call back inside a call, in memory, other service first"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryOtherFirst>(Shared = SharedType.None)]
public class CallBackInMemoryOtherFirst(InMemoryOtherFirst pair) : CallBack(pair);

[BobcatFeature("A call back inside a call, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class CallBackConnected(Connected pair) : CallBack(pair);

[BobcatFeature("A call back inside a call, over a connection, other service first"), BobcatScenario, InheritsTests]
[ClassDataSource<ConnectedOtherFirst>(Shared = SharedType.None)]
public class CallBackConnectedOtherFirst(ConnectedOtherFirst pair) : CallBack(pair);

// Measure 7, spike 4's measure 2 (b). The other service starts a call of its own, and it reaches the cab through its mailbox
public abstract class OwnCall(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1, true), Arguments(2, true), Arguments(3, true), Arguments(1, false), Arguments(2, false), Arguments(3, false)]
    public async Task a_cancelled_ride_is_lost_to_its_cab(int repeat, bool tracksBoth)
    {
        if (tracksBoth) Other.AlsoTrack(Pair.Caller);
        await GivenEvents<Cab>(Cab, new ShiftStarted(Cab, "Ann"));
        await Other.GivenEvents<Ride>(Ride, new RideRequested(Ride, "Bo"), new CabAssigned(Ride, Cab, "Ann"));

        await Other.WhenReceived(new CancelRide(Ride));
        var atTheEnd = await EventsAsync(Pair.Caller, Cab);

        Other.ThenEvents(new RideCancelled(Ride));
        if (tracksBoth)
        {
            Other.ThenHandled<LoseRide>("caller");
            await ThenEventsOn<Cab>(Cab, 1, new RideLost(Cab, Ride));
        }

        var by = Other.LastAct.Session!.Executed.Envelopes().Where(x => x.Message is LoseRide).Select(x => $"{x.Destination}".Replace(x.Destination!.Segments[^1], "") + "…").Distinct();
        await WithinAsync(TimeSpan.FromSeconds(3), async () => await EventsAsync(Pair.Caller, Cab) != "none");
        Line("7.2", repeat, $"(b) when the act ended, cab: {atTheEnd}; later, cab: {await EventsAsync(Pair.Caller, Cab)}; "
            + $"{Says("ThenHandled<LoseRide>(caller)", () => Other.ThenHandled<LoseRide>("caller"))}; LoseRide came by {Join(by)}", tracksBoth ? ", with AlsoTrack" : "");
    }
}

[BobcatFeature("A call of the other service's own, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class OwnCallInMemory(InMemory pair) : OwnCall(pair);

[BobcatFeature("A call of the other service's own, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class OwnCallConnected(Connected pair) : OwnCall(pair);
