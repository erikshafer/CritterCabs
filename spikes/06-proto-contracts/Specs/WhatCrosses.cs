using Alba;
using Bobcat;
using Bobcat.TUnit;

namespace Spike06.Specs;

// Measure 7, spike 4's measure 5. What crosses with a call, and a second call with the same key
public abstract class WhatCrosses(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_call_carries_its_ids(int repeat)
    {
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));

        var (caller, other) = (NotesOf(Pair.Caller), NotesOf(Pair.Other));
        Line("7.5", repeat, $"correlation id {Same("correlation")}, and {(other.Of("correlation").Single() == LastAct.CorrelationId ? "the act's" : "not the act's")}; "
            + $"trace id {Same("trace")}; key {(other.Of("key").Single() == $"{Ride}|{Cab}" ? "the same" : "different")}");

        string Same(string id) => caller.Of(id).Single() == other.Of(id).Single() ? "the same" : $"different ({caller.Of(id).Single()} at the caller, {other.Of(id).Single()} at the other service)";
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_ride_is_offered_twice(int repeat)
    {
        AlsoTrack(Pair.Other);
        await GivenACabAndARideAsync();
        await GivenReceived(new OfferRide(Cab, Ride));
        await WhenReceived(new OfferRide(Cab, Ride));

        await ThenEventsOn<Cab>(Cab, 3, new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "claimed before"));
        await Other.ThenEventsOn<Ride>(Ride, 1, new CabAssigned(Ride, Cab, ""), new CustomerTold(Ride));

        Line("7.5", repeat, $"the second caller saw {Noted(Pair.Caller, "saw")}, detail \"{Noted(Pair.Caller, "detail")}\"; ride: {await EventsAsync(Pair.Other, Ride)}; "
            + $"the act's error: {LastAct.Error?.GetType().Name ?? "none"}", ", same key twice");
    }
}

[BobcatFeature("What crosses with a call, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class WhatCrossesInMemory(InMemory pair) : WhatCrosses(pair);

[BobcatFeature("What crosses with a call, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class WhatCrossesConnected(Connected pair) : WhatCrosses(pair);

// Measure 7, spike 4's measure 6. An act by HTTP, which only the caller in memory can be given by Alba
[BobcatFeature("A ride offered over HTTP, in memory"), BobcatScenario]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class ByHttp(InMemory pair) : PairSpec(pair)
{
    [Test, Arguments(1, true), Arguments(2, true), Arguments(3, true), Arguments(1, false), Arguments(2, false), Arguments(3, false)]
    public async Task a_ride_is_offered_over_http(int repeat, bool tracksBoth)
    {
        if (tracksBoth) AlsoTrack(Pair.Other);
        await GivenACabAndARideAsync();

        await WhenTracked("a ride is offered over HTTP", () => ((IAlbaHost)Pair.Caller).Scenario(x =>
        {
            x.Post.Url($"/cabs/{Cab}/offers/{Ride}");
            x.StatusCodeShouldBe(202);
        }));
        var atTheEnd = await BothAsync();

        ThenCaused(new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"));
        if (tracksBoth) await Other.ThenEventsOn<Ride>(Ride, 1, new CabAssigned(Ride, Cab, ""), new CustomerTold(Ride));

        Line("7.6", repeat, $"when the act ended, {atTheEnd}; {Says("ThenEvents(RideAccepted)", () => ThenEvents(new RideAccepted(Cab, Ride)))}; "
            + $"{Says("ThenMessageSent<OfferRide>", () => ThenMessageSent<OfferRide>())}; {Says("ThenCaused<CabAssigned>", ThenCaused<CabAssigned>)}", tracksBoth ? ", with AlsoTrack" : "");
    }
}
