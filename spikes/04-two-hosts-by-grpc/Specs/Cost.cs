using Bobcat;
using Bobcat.TUnit;
using JasperFx.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Spike04.Specs;

// Measure 7. What a pair costs. These run alone, after the others, so that nothing else is in the times
public abstract class Cost(Pair pair) : PairSpec(pair)
{
    [Test, NotInParallel, Arguments(1, true), Arguments(2, true), Arguments(3, true), Arguments(1, false), Arguments(2, false), Arguments(3, false)]
    public async Task a_pair_is_stopped(int repeat, bool callerFirst)
    {
        AlsoTrack(Pair.Other);
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));
        ThenHandled<RideAnswer>("caller");
        await StopAsync(repeat, callerFirst, "");
    }

    // The order matters most while a call is under way
    [Test, Arguments(1, true), Arguments(2, true), Arguments(3, true), Arguments(1, false), Arguments(2, false), Arguments(3, false)]
    public async Task a_pair_is_stopped_during_a_call(int repeat, bool callerFirst)
    {
        Pair.Other.Services.GetRequiredService<WorkSettings>().Takes = 3.Seconds();
        await GivenACabAndARideAsync();
        await using (var scope = Pair.Caller.Services.CreateAsyncScope())
            await scope.ServiceProvider.GetRequiredService<Wolverine.IMessageBus>().PublishAsync(new OfferRide(Cab, Ride));
        await WithinAsync(5.Seconds(), () => Task.FromResult(NotesOf(Pair.Other).Of("key").Length > 0));
        await StopAsync(repeat, callerFirst, ", during a call");
    }

    private async Task StopAsync(int repeat, bool callerFirst, string when)
    {
        var (caller, other) = (NotesOf(Pair.Caller), NotesOf(Pair.Other));
        var stops = callerFirst
            ? $"{await Pair.StopCallerAsync()}, then {await Pair.StopOtherAsync()}"
            : $"{await Pair.StopOtherAsync()}, then {await Pair.StopCallerAsync()}";
        Line(7, repeat, $"{Pair.Started}; {stops}; the caller saw {Join(caller.Of("saw"))}; the other service's work: {Join(other.Of("work"))}",
            when + (callerFirst ? ", caller stopped first" : ", other service stopped first"));
    }
}

[BobcatFeature("What a pair costs, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class CostInMemory(InMemory pair) : Cost(pair);

[BobcatFeature("What a pair costs, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class CostConnected(Connected pair) : Cost(pair);
