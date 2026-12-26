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
}
