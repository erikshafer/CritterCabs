using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using static CritterCabs.Fleet.Specs.Known;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// The seven commands of a driver over gRPC. What each does, and what it refuses, is held by the specs of its slice, which send it over
/// HTTP. Here it is that the second way in leads to the same cab, with the same check. A new call adds itself to the lists.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class EveryDriverCall(FleetHost fleet) : FleetSpec(fleet)
{
    private readonly FleetHost _fleet = fleet;
    private IDocumentStore Store => _fleet.Host.Services.GetRequiredService<IDocumentStore>();

    private static readonly CabCommissioned Commissioned = new(Cab12, 12, Jan(1, 9, 0));
    private static readonly TerminalInstalled Installed = new(Cab12, TerminalE12, Jan(1, 9, 5));
    private static readonly ShiftStarted Started = new(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 6, 0));
    private static readonly OfferReceived Offered = new(Cab12, Offer1, Ride1, "Harbour", Jan(4, 8, 0, 30), Jan(4, 8, 0));
    private static readonly OfferAccepted Accepted = new(Cab12, Offer1, Ride1, Jan(4, 8, 0, 5));
    private static readonly RideConfirmed Confirmed = new(Cab12, Ride1, "1 Quay Street", Jan(4, 8, 0, 6));
    private static readonly CustomerPickedUp PickedUp = new(Cab12, Ride1, Jan(4, 8, 0, 8));

    /// <summary>What the cab has recorded, the command, and what the cab records then. It is ten seconds past eight</summary>
    public static IEnumerable<Func<(object[], IMessage, object)>> Taken() =>
    [
        () => ([Commissioned, Installed], Start, new ShiftStarted(Cab12, 12, Shift1, Driver4, 4, "Harbour", Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started], End, new ShiftEnded(Cab12, Shift1, Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started], Position, new ZoneEntered(Cab12, Shift1, "Old Town", Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started, Offered], Yes, new OfferAccepted(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10))),
        () => ([Commissioned, Started, Offered], No, new OfferDeclined(Cab12, Offer1, Ride1, Jan(4, 8, 0, 10))),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed], PickUp, new CustomerPickedUp(Cab12, Ride1, Jan(4, 8, 0, 9))),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed, PickedUp], DropOff, new CustomerDroppedOff(Cab12, Ride1, Jan(4, 8, 0, 9))),
    ];

    public static IEnumerable<Func<(object[], IMessage, string)>> Refused() =>
    [
        () => ([Commissioned], Start, "There is no such terminal"),
        () => ([Commissioned, Started, Offered, Accepted], End, "Cab 12 has a ride"),
        () => ([Commissioned], Position, "Cab 12 has no such shift"),
        () => ([Commissioned, Started], Yes, "This offer is not open to cab 12"),
        () => ([Commissioned, Started, Offered, Accepted], No, "Cab 12 has accepted this ride"),
        () => ([Commissioned, Started, Offered, Accepted], PickUp, "Dispatch has not confirmed this ride"),
        () => ([Commissioned, Started, Offered, Accepted, Confirmed], DropOff, "The customer is not on board"),
    ];

    public static IEnumerable<Func<IMessage>> Commands() => [() => Start, () => End, () => Position, () => Yes, () => No, () => PickUp, () => DropOff];

    [Before(Test)]
    public void ItIsTenSecondsPastEight() => GivenTheTimeIs(Jan(4, 8, 0, 10));

    [Test]
    [MethodDataSource(nameof(Taken))]
    public async Task A_command_gets_to_the_cab(object[] before, IMessage command, object recorded)
    {
        await SaveAsync(before);

        var answer = await _fleet.SendAsync(command);

        await Assert.That(answer).IsEqualTo(new DriverAnswer());
        await Assert.That(RecordedAsync).Eventually(events => events.IsEquivalentTo([.. before, recorded]), TimeSpan.FromSeconds(5));
    }

    [Test]
    [MethodDataSource(nameof(Refused))]
    public async Task A_refusal_comes_in_the_answer(object[] before, IMessage command, string reason)
    {
        await SaveAsync(before);

        var answer = await _fleet.SendAsync(command);

        await Assert.That(answer).IsEqualTo(new DriverAnswer { Refusal = reason });
        await Task.Delay(TimeSpan.FromSeconds(0.5)); // A command that went on to the cab all the same would be there by now
        await Assert.That(await RecordedAsync()).IsEquivalentTo(before);
    }

    [Test]
    [MethodDataSource(nameof(Commands))]
    public async Task A_cab_that_Fleet_does_not_know_is_a_refusal_too(IMessage command) =>
        await Assert.That(await _fleet.SendAsync(command)).IsEqualTo(new DriverAnswer { Refusal = "There is no such cab" });

    // The answer says that the yes is saved. So when it isn't, there is none, and the terminal sends it again
    [Test]
    public async Task A_command_that_can_t_be_saved_has_no_answer()
    {
        await SaveAsync(Commissioned, Started, Offered);
        NextSave.Fails = new InvalidDataException("lost");

        var failure = await Assert.That(async () => await _fleet.SendAsync(Yes)).Throws<RpcException>();

        await Assert.That(failure!.StatusCode).IsEqualTo(StatusCode.Internal);
        await Task.Delay(TimeSpan.FromSeconds(1));
        await Assert.That(await RecordedAsync()).IsEquivalentTo(new object[] { Commissioned, Started, Offered });
    }

    private static readonly Timestamp Sent = Jan(4, 8, 0, 9).ToTimestamp();

    private static ShiftStart Start => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", DriverId = $"{Driver4}", TerminalId = $"{TerminalE12}", Zone = "Harbour", SentAt = Sent };
    private static ShiftEnd End => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", SentAt = Sent };
    private static CabPosition Position => new() { CabId = $"{Cab12}", ShiftId = $"{Shift1}", Zone = "Old Town", SentAt = Sent };
    private static DriverYes Yes => new() { CabId = $"{Cab12}", OfferId = $"{Offer1}", SentAt = Sent };
    private static DriverNo No => new() { CabId = $"{Cab12}", OfferId = $"{Offer1}", SentAt = Sent };
    private static DriverPickUp PickUp => new() { CabId = $"{Cab12}", RideId = $"{Ride1}", SentAt = Sent };
    private static DriverDropOff DropOff => new() { CabId = $"{Cab12}", RideId = $"{Ride1}", SentAt = Sent };

    private async Task SaveAsync(params object[] events)
    {
        await using var session = Store.LightweightSession();
        session.Events.StartStream<Driver>(Driver4, new DriverOnboarded(Driver4, 4, Jan(1, 9, 0)));
        session.Events.StartStream<Cab>(Cab12, events);
        await session.SaveChangesAsync();
    }

    private async Task<object[]> RecordedAsync()
    {
        await using var session = Store.QuerySession();
        return [.. (await session.Events.FetchStreamAsync(Cab12)).Select(x => x.Data)];
    }
}
