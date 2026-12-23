using System.Diagnostics;
using Bobcat;
using Bobcat.TUnit;

namespace Spike06.Specs;

// Measure 7, spike 4's measure 1. One slice across two services
public abstract class OneSlice(Pair pair) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task an_offered_ride_is_assigned_to_the_cab(int repeat)
    {
        AlsoTrack(Pair.Other);
        await GivenACabAndARideAsync();

        var clock = Stopwatch.StartNew();
        await WhenReceived(new OfferRide(Cab, Ride));
        var (took, atTheEnd) = (clock.ElapsedMilliseconds, await BothAsync());

        ThenEvents(new RideAccepted(Cab, Ride));
        ThenMessageSent(new AskForRide(Cab, Ride));
        ThenHandled<AskForRide>("caller");
        ThenHandled<AssignCab>();
        await Other.ThenEventsOn<Ride>(Ride, 1, new CabAssigned(Ride, Cab, ""), new CustomerTold(Ride));
        await Other.ThenAggregate<Ride>(Ride, Specify<Ride>().With(x => x.CabId, Cab));
        ThenHandled<RideAnswer>("caller");
        await ThenEventsOn<Cab>(Cab, 1, new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"));

        Report(repeat, ", with AlsoTrack", took, atTheEnd);
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task an_offered_ride_is_assigned_and_only_the_caller_is_tracked(int repeat)
    {
        await GivenACabAndARideAsync();

        var clock = Stopwatch.StartNew();
        await WhenReceived(new OfferRide(Cab, Ride));
        var (took, atTheEnd) = (clock.ElapsedMilliseconds, await BothAsync());

        ThenEvents(new RideAccepted(Cab, Ride));
        Report(repeat, "", took, atTheEnd);
    }

    // What Bobcat's documentation offers for a message another service handles
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task the_other_service_handles_the_call(int repeat)
    {
        AlsoTrack(Pair.Other);
        await GivenACabAndARideAsync();
        await WhenReceived(new OfferRide(Cab, Ride));

        var records = LastAct.Session!.AllRecordsInOrder().Where(x => x.Envelope?.Message is AssignCab).Select(x => $"{x.MessageEventType} by {x.ServiceName}");
        Line("7.1", repeat, $"the call's records: {Join(records)}", ", ThenHandled(by) as a step of the spec");
        ThenHandled<AssignCab>("other");
    }

    private void Report(int repeat, string shape, long took, string atTheEnd)
    {
        string[] says =
        [
            Says("ThenEvents(RideAccepted)", () => ThenEvents(new RideAccepted(Cab, Ride))),
            Says("ThenEvents(RideAccepted, RideSettled)", () => ThenEvents(new RideAccepted(Cab, Ride), new RideSettled(Cab, Ride, "assigned"))),
            Says("ThenCaused<RideSettled>", ThenCaused<RideSettled>),
            Says("ThenCaused<CabAssigned>", ThenCaused<CabAssigned>),
            Says("ThenCaused<CustomerTold>", ThenCaused<CustomerTold>),
            Says("ThenMessageSent<AskForRide>", () => ThenMessageSent<AskForRide>()),
            Says("ThenMessageSent<AssignCab>", () => ThenMessageSent<AssignCab>()),
            Says("ThenMessageSent<RideAnswer>", () => ThenMessageSent<RideAnswer>()),
            Says("ThenMessageSent<TellCustomer>", () => ThenMessageSent<TellCustomer>()),
            Says("ThenHandled<AskForRide>()", ThenHandled<AskForRide>),
            Says("ThenHandled<AskForRide>(caller)", () => ThenHandled<AskForRide>("caller")),
            Says("ThenHandled<AssignCab>()", ThenHandled<AssignCab>),
            Says("ThenHandled<AssignCab>(other)", () => ThenHandled<AssignCab>("other")),
            Says("ThenHandled<TellCustomer>()", ThenHandled<TellCustomer>),
            Says("ThenHandled<TellCustomer>(other)", () => ThenHandled<TellCustomer>("other")),
            Says("ThenHandled<RideAnswer>()", ThenHandled<RideAnswer>),
            Says("ThenHandled<RideAnswer>(caller)", () => ThenHandled<RideAnswer>("caller"))
        ];
        Line("7.1", repeat, $"when the act ended, {atTheEnd}; {took} ms; {string.Join("; ", says)}", shape);
    }
}

[BobcatFeature("One slice across two services, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class OneSliceInMemory(InMemory pair) : OneSlice(pair);

[BobcatFeature("One slice across two services, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class OneSliceConnected(Connected pair) : OneSlice(pair);
