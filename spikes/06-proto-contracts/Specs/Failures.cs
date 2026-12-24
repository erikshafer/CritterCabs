using Bobcat;
using Bobcat.TUnit;
using JasperFx.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Spike06.Specs;

// Measure 7, spike 4's measure 3. What the caller sees when a call fails
public abstract class Failures(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1, true), Arguments(2, true), Arguments(3, true), Arguments(1, false), Arguments(2, false), Arguments(3, false)]
    public async Task the_ride_is_cancelled(int repeat, bool tracksBoth)
    {
        if (tracksBoth) AlsoTrack(Pair.Other);
        await FailsAsync(repeat, "refused, an InvalidOperationException" + (tracksBoth ? ", with AlsoTrack" : ""),
            new RideRequested(Ride, "Bo"), new RideCancelled(Ride));
        if (!tracksBoth) return;

        var records = LastAct.Session!.AllRecordsInOrder().Where(x => x.Message is AssignCab).Select(x => $"{x.MessageEventType} ({x.Exception?.GetType().Name ?? "no exception"})");
        Line("7.3", repeat, $"the refused call's records: {Join(records)}; {Says("ThenHandled<AssignCab>()", ThenHandled<AssignCab>)}; {Says("ThenHandled<AssignCab>(other)", () => ThenHandled<AssignCab>("other"))}; "
            + Says("ThenNotHandled<AssignCab>()", ThenNotHandled<AssignCab>), ", refused, an InvalidOperationException, what the steps say");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public Task the_ride_is_closed(int repeat) =>
        FailsAsync(repeat, "refused, an Exception", new RideRequested(Ride, "Bo"), new RideClosed(Ride));

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public Task there_is_no_such_ride(int repeat) => FailsAsync(repeat, "not found");

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public Task the_deadline_passes(int repeat)
    {
        Settings.Deadline = 500.Milliseconds();
        return FailsAsync(repeat, "deadline passes", new RideRequested(Ride, "Bo"));
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public Task the_caller_cancels(int repeat)
    {
        Settings.GiveUpAfter = 500.Milliseconds();
        return FailsAsync(repeat, "caller cancels", new RideRequested(Ride, "Bo"));
    }

    private CallSettings Settings => Pair.Caller.Services.GetRequiredService<CallSettings>();

    private async Task FailsAsync(int repeat, string failure, params object[] ride)
    {
        DeadLettersFailTheAct = false;
        Pair.Other.Services.GetRequiredService<WorkSettings>().Takes = 2.Seconds();
        await GivenEvents<Cab>(Cab, new ShiftStarted(Cab, "Ann"));
        if (ride.Length > 0) await Other.GivenEvents<Ride>(Ride, ride);

        await WhenReceived(new OfferRide(Cab, Ride));

        ThenEvents(new RideAccepted(Cab, Ride));
        ThenDeadLettered<AskForRide>("caller");

        // The work, if it began, ends within its 2 seconds
        await WithinAsync(NotesOf(Pair.Caller).Of("saw").Any(x => x.Contains("Deadline") || x.Contains("Cancel")) ? 2500.Milliseconds() : TimeSpan.Zero,
            () => Task.FromResult(NotesOf(Pair.Other).Of("work").Length > 0));
        var answer = (await StreamAsync(Pair.Caller, Cab)).OfType<RideSettled>().Select(x => x.Answer.Split('.')[^1]);
        Line("7.3", repeat, $"the caller saw {Noted(Pair.Caller, "saw")}, detail \"{Noted(Pair.Caller, "detail").Replace(Ride.ToString(), "R")}\"; the other service's work: {Noted(Pair.Other, "work")}; "
            + $"the cab's fault: {Join(answer)}; the act's error: {LastAct.Error?.GetType().Name ?? "none"}; ride: {Join((await StreamAsync(Pair.Other, Ride)).Skip(ride.Length).Select(x => x.GetType().Name))}", $", {failure}");
    }
}

[BobcatFeature("A call that fails, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class FailuresInMemory(InMemory pair) : Failures(pair);

[BobcatFeature("A call that fails, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class FailuresConnected(Connected pair) : Failures(pair);

// In memory there is no protocol to get wrong
[BobcatFeature("A call to a service nobody told to speak HTTP/2, over a connection"), BobcatScenario]
[ClassDataSource<ConnectedByDefault>(Shared = SharedType.None)]
public class DefaultProtocols(ConnectedByDefault pair) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_ride_is_offered(int repeat)
    {
        DeadLettersFailTheAct = false;
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));

        Line("7.3", repeat, $"the caller saw {Noted(Pair.Caller, "saw")}, detail \"{NotesOf(Pair.Caller).Of("detail").LastOrDefault()}\"; {await BothAsync()}");
        await ThenEventsOn<Cab>(Cab, 1, new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"));
    }
}
