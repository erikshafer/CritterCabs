using CritterCabs.Contracts;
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
    [Arguments(Id, "", Id, "Harbour", true, "\"\" is not an id")]
    [Arguments("f1", Id, Id, "Harbour", true, "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Harbour", true, "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", true, "The ride's zone is missing")]
    [Arguments(Id, Id, Id, "Harbour", false, "An offer needs both of its times")]
    public async Task An_offer_that_can_t_be_read_is_refused(string offer, string cab, string ride, string zone, bool holds, string reason)
    {
        var now = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow);
        var wanted = new RideOffer { OfferId = offer, CabId = cab, RideId = ride, Zone = zone, HoldsUntil = holds ? now : null, SentAt = now };

        var refusal = await Assert.That(async () => await fleet.Calls().OfferRideAsync(wanted)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("", Id, Id, "Pier 7", true, "\"\" is not an id")]
    [Arguments(Id, "f1", Id, "Pier 7", true, "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Pier 7", true, "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", true, "The ride's address is missing")]
    [Arguments(Id, Id, Id, "Pier 7", false, "The sent time is missing")]
    public async Task A_confirmation_that_can_t_be_read_is_refused(string cab, string offer, string ride, string address, bool sent, string reason)
    {
        var confirmation = new RideConfirmation { CabId = cab, OfferId = offer, RideId = ride, Address = address, SentAt = sent ? new Timestamp() : null };

        var refusal = await Assert.That(async () => await fleet.Calls().ConfirmRideAsync(confirmation)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("", Id, Id, "Too late", true, "\"\" is not an id")]
    [Arguments(Id, "f1", Id, "Too late", true, "\"f1\" is not an id")]
    [Arguments(Id, Id, "a1", "Too late", true, "\"a1\" is not an id")]
    [Arguments(Id, Id, Id, "", true, "The reason is missing")]
    [Arguments(Id, Id, Id, "Too late", false, "The sent time is missing")]
    public async Task A_release_that_can_t_be_read_is_refused(string cab, string offer, string ride, string why, bool sent, string reason)
    {
        var release = new CabRelease { CabId = cab, OfferId = offer, RideId = ride, Reason = why, SentAt = sent ? new Timestamp() : null };

        var refusal = await Assert.That(async () => await fleet.Calls().ReleaseCabAsync(release)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }
}
