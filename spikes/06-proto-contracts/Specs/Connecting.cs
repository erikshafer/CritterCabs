using Bobcat;
using Bobcat.TUnit;
using Microsoft.Extensions.DependencyInjection;

namespace Spike06.Specs;

// Measure 6. Two ways to connect the .proto clients in memory, each with either host started first, and a call back inside a call
public abstract class Connecting(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task each_service_reaches_the_other(int repeat)
    {
        AlsoTrack(Pair.Other);
        Pair.Other.Services.GetRequiredService<WorkSettings>().AsksWhoDrives = true;
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));

        var driver = (await StreamAsync(Pair.Other, Ride)).OfType<CabAssigned>().Select(x => x.Driver);
        Line("6", repeat, $"the caller saw {Noted(Pair.Caller, "saw")}; the driver the other service was told: {Join(driver)}; {await BothAsync()}");
        await ThenEventsOn<Cab>(Cab, 1, new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"));
    }
}

[BobcatFeature("Connected by the channel's handler"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class ConnectingByChannel(InMemory pair) : Connecting(pair);

[BobcatFeature("Connected by the channel's handler, other service first"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryOtherFirst>(Shared = SharedType.None)]
public class ConnectingByChannelOtherFirst(InMemoryOtherFirst pair) : Connecting(pair);

[BobcatFeature("Connected by the primary handler"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryByHttpClient>(Shared = SharedType.None)]
public class ConnectingByHttpClient(InMemoryByHttpClient pair) : Connecting(pair);

[BobcatFeature("Connected by the primary handler, other service first"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryByHttpClientOtherFirst>(Shared = SharedType.None)]
public class ConnectingByHttpClientOtherFirst(InMemoryByHttpClientOtherFirst pair) : Connecting(pair);
