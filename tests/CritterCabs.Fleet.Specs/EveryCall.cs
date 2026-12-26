using CritterCabs.Contracts;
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
    [Test]
    [Arguments("", "01a2d07a-3680-7000-8000-000000000c12", "01a2d07a-3680-7000-8000-000000000c12", "The ride's zone is missing")]
    [Arguments("Harbour", "12", "01a2d07a-3680-7000-8000-000000000c12", "\"12\" is not a cab's id")]
    [Arguments("Harbour", "01a2d07a-3680-7000-8000-000000000c12", "", "\"\" is not a cab's id")]
    public async Task A_search_that_can_t_be_read_is_refused(string zone, string saidNo, string askedAlready, string reason)
    {
        var wanted = new CabWanted { Zone = zone, SaidNo = { saidNo }, AskedAlready = { askedAlready } };

        var refusal = await Assert.That(async () => await fleet.Calls().FindFreeCabAsync(wanted)).Throws<RpcException>();

        await Assert.That(refusal!.StatusCode).IsEqualTo(StatusCode.InvalidArgument);
        await Assert.That(refusal.Status.Detail).IsEqualTo(reason);
    }
}
