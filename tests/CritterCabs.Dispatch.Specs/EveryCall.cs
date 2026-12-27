using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every gRPC call refuses, whichever slice it belongs to: a request that no handler could read. A new call adds a
/// test here.
/// </summary>
[ClassDataSource<DispatchHost>(Shared = SharedType.PerTestSession)]
[NotInParallel("Dispatch")]
public class EveryCall(DispatchHost dispatch)
{
    private const string Id = "01a2dfb6-5c00-7000-8000-0000000000a1";

    [Test]
    [Arguments("", Id, Id, "")]
    [Arguments(Id, "f1", Id, "f1")]
    [Arguments(Id, Id, "12", "12")]
    public async Task An_answer_to_an_offer_that_can_t_be_read_is_refused(string ride, string offer, string cab, string wrong)
    {
        var yes = await Assert.That(async () => await dispatch.Calls().TakeYesAsync(new CabYes { RideId = ride, OfferId = offer, CabId = cab })).Throws<RpcException>();
        var no = await Assert.That(async () => await dispatch.Calls().TakeNoAsync(new CabNo { RideId = ride, OfferId = offer, CabId = cab })).Throws<RpcException>();

        await Assert.That(new[] { yes!.Status, no!.Status }.Select(status => (status.StatusCode, status.Detail)))
            .IsEquivalentTo(Enumerable.Repeat((StatusCode.InvalidArgument, $"\"{wrong}\" is not an id"), 2));
    }

    [Test]
    [Arguments("", Id, "1970", "\"\" is not an id")]
    [Arguments(Id, "12", "1970", "\"12\" is not an id")]
    [Arguments(Id, Id, "", "The time of the pick-up is missing")]
    [Arguments(Id, Id, "broken", "The time of the pick-up can't be read")]
    public async Task A_pick_up_that_can_t_be_read_is_refused(string ride, string cab, string at, string reason)
    {
        var pickUp = new CabPickUp { RideId = ride, CabId = cab, PickedUpAt = Time(at) };

        var refusal = await Assert.That(async () => await dispatch.Calls().TakePickUpAsync(pickUp)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    [Test]
    [Arguments("", Id, "1970", "\"\" is not an id")]
    [Arguments(Id, "12", "1970", "\"12\" is not an id")]
    [Arguments(Id, Id, "", "The time of the drop-off is missing")]
    [Arguments(Id, Id, "broken", "The time of the drop-off can't be read")]
    public async Task A_drop_off_that_can_t_be_read_is_refused(string ride, string cab, string at, string reason)
    {
        var dropOff = new CabDropOff { RideId = ride, CabId = cab, DroppedOffAt = Time(at) };

        var refusal = await Assert.That(async () => await dispatch.Calls().TakeDropOffAsync(dropOff)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }

    // A time that no clock gives. A call from another program can hold one
    private static Timestamp? Time(string kind) => kind switch { "" => null, "broken" => new Timestamp { Nanos = -1 }, _ => new Timestamp() };
}
