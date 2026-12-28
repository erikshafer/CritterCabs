using CritterCabs.Contracts;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every gRPC call refuses, whichever slice it belongs to: a request that no handler could read. A new call adds a
/// test here.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Fleet")]
public class EveryCall(FleetHost fleet)
{
    private const string Id = "01a2d07a-3680-7000-8000-000000000c12";

    [Test]
    [Arguments("", Id, Id, "The ride's zone is missing")]
    [Arguments("Harbour", "12", Id, "\"12\" is not a cab's id")]
    [Arguments("Harbour", Id, "", "\"\" is not a cab's id")]
    public async Task A_search_that_can_t_be_read_is_refused(string zone, string saidNo, string askedAlready, string reason)
    {
        var wanted = new CabWanted { Zone = zone, SaidNo = { saidNo }, AskedAlready = { askedAlready } };

        var refusal = await Assert.That(async () => await fleet.Calls().FindFreeCabAsync(wanted)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments(Id, "", Id, "Harbour", "1970", "1970", "\"\" is not an id")]
    [Arguments("f1", Id, Id, "Harbour", "1970", "1970", "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Harbour", "1970", "1970", "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", "1970", "1970", "The ride's zone is missing")]
    [Arguments(Id, Id, Id, "Harbour", "", "1970", "The time until which the offer holds is missing")]
    [Arguments(Id, Id, Id, "Harbour", "broken", "1970", "The time until which the offer holds can't be read")]
    [Arguments(Id, Id, Id, "Harbour", "1970", "", "The sent time is missing")]
    [Arguments(Id, Id, Id, "Harbour", "1970", "broken", "The sent time can't be read")]
    public async Task An_offer_that_can_t_be_read_is_refused(string offer, string cab, string ride, string zone, string holds, string sent, string reason)
    {
        var wanted = new RideOffer { OfferId = offer, CabId = cab, RideId = ride, Zone = zone, HoldsUntil = Time(holds), SentAt = Time(sent) };

        var refusal = await Assert.That(async () => await fleet.Calls().OfferRideAsync(wanted)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("", Id, Id, "Pier 7", "1970", "\"\" is not an id")]
    [Arguments(Id, "f1", Id, "Pier 7", "1970", "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Pier 7", "1970", "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", "1970", "The ride's address is missing")]
    [Arguments(Id, Id, Id, "Pier 7", "", "The sent time is missing")]
    [Arguments(Id, Id, Id, "Pier 7", "broken", "The sent time can't be read")]
    public async Task A_confirmation_that_can_t_be_read_is_refused(string cab, string offer, string ride, string address, string sent, string reason)
    {
        var confirmation = new RideConfirmation { CabId = cab, OfferId = offer, RideId = ride, Address = address, SentAt = Time(sent) };

        var refusal = await Assert.That(async () => await fleet.Calls().ConfirmRideAsync(confirmation)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("", Id, Id, "Too late", "1970", "\"\" is not an id")]
    [Arguments(Id, "f1", Id, "Too late", "1970", "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Too late", "1970", "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", "1970", "The reason is missing")]
    [Arguments(Id, Id, Id, "Too late", "", "The sent time is missing")]
    [Arguments(Id, Id, Id, "Too late", "broken", "The sent time can't be read")]
    public async Task A_release_that_can_t_be_read_is_refused(string cab, string offer, string ride, string why, string sent, string reason)
    {
        var release = new CabRelease { CabId = cab, OfferId = offer, RideId = ride, Reason = why, SentAt = Time(sent) };

        var refusal = await Assert.That(async () => await fleet.Calls().ReleaseCabAsync(release)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("")]
    [Arguments("12")]
    public async Task A_terminal_whose_cab_s_id_can_t_be_read_is_refused(string cab)
    {
        using var stream = fleet.Watch(cab);

        var refusal = await Assert.That(async () => { await stream.NextAsync(TimeSpan.FromSeconds(3)); }).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo($"\"{cab}\" is not an id");
    }

    [Test]
    [MethodDataSource(typeof(EveryDriverCall), nameof(EveryDriverCall.Commands))]
    public async Task A_command_of_a_driver_that_can_t_be_read_is_refused(IMessage command)
    {
        foreach (var field in command.Descriptor.Fields.InDeclarationOrder())
        {
            (object? Value, string Reason)[] wrongs = field.Name switch
            {
                "sent_at" => [(null, "The sent time is missing"), (Time("broken"), "The sent time can't be read")],
                "zone" => [("", "The cab's zone is missing")],
                _ => [("", "\"\" is not an id"), ("12", "\"12\" is not an id")]
            };
            foreach (var (value, reason) in wrongs)
            {
                var broken = command.Descriptor.Parser.ParseFrom(command.ToByteArray());
                field.Accessor.SetValue(broken, value);

                var refusal = await Assert.That(async () => await fleet.SendAsync(broken)).Throws<RpcException>().Because($"{field.Name} is \"{value}\"");

                await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
                await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
            }
        }
    }

    // A time that no clock gives. A call from another program can hold one
    private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
}
