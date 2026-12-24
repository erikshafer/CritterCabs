using System.Diagnostics;
using Bobcat;
using Bobcat.TUnit;
using JasperFx.Core;

namespace Spike06.Specs;

// Measure 7, spike 4's measure 4. The other service is stopped before the call, and a new host for it is started 2 seconds later
public abstract class Outage(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1, false), Arguments(2, false), Arguments(3, false), Arguments(1, true), Arguments(2, true), Arguments(3, true)]
    public async Task a_ride_is_offered_while_the_other_service_is_down(int repeat, bool calledBefore)
    {
        DeadLettersFailTheAct = false;
        await GivenACabAndARideAsync();
        if (calledBefore)
        {
            // An earlier ride, so that the client's channel has been used
            var earlier = Guid.NewGuid();
            await Other.GivenEvents<Ride>(earlier, new RideRequested(earlier, "Cy"));
            await GivenReceived(new OfferRide(Cab, earlier));
        }

        await Pair.StopOtherAsync();
        var clock = Stopwatch.StartNew();
        await WhenTracked("a ride is offered, and the other service comes back 2 seconds later", async bus =>
        {
            await bus.PublishAsync(new OfferRide(Cab, Ride));
            await Task.Delay(2.Seconds());
            await Pair.StartAnOtherAsync();
        });
        var took = clock.ElapsedMilliseconds;

        var settled = (await StreamAsync(Pair.Caller, Cab)).OfType<RideSettled>().Where(x => x.RideId == Ride).Select(x => x.Answer);
        Line("7.4", repeat, $"the caller saw {Noted(Pair.Caller, "saw")}, last detail \"{Short(NotesOf(Pair.Caller).Of("detail").LastOrDefault())}\"; the cab's answer: {Join(settled)}; "
            + $"ride: {await EventsAsync(Pair.Other, Ride)}; the act's error: {LastAct.Error?.GetType().Name ?? "none"}; {took} ms", calledBefore ? ", called before" : "");

        ThenHandled<RideAnswer>("caller");
        await ThenEventsOn<Cab>(Cab, calledBefore ? 3 : 1, new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"));
    }

    private static string Short(string? detail)
    {
        var line = (detail ?? "").ReplaceLineEndings(" ");
        return line.Length > 160 ? line[..160] + "…" : line;
    }
}

[BobcatFeature("An outage, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class OutageInMemory(InMemory pair) : Outage(pair);

[BobcatFeature("An outage, in memory, host looked up"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryLookedUp>(Shared = SharedType.None)]
public class OutageInMemoryLookedUp(InMemoryLookedUp pair) : Outage(pair);

[BobcatFeature("An outage, in memory, refusing while down"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryRefusing>(Shared = SharedType.None)]
public class OutageInMemoryRefusing(InMemoryRefusing pair) : Outage(pair);

[BobcatFeature("An outage, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class OutageConnected(Connected pair) : Outage(pair);
