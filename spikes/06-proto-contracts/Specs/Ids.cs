using System.Diagnostics;
using Bobcat;
using Bobcat.TUnit;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Grpc.Client;

namespace Spike06.Specs;

// Measure 8. What crosses with two calls from two acts, made through one client. Each act has a tenant of its own. A stream
// belongs to one tenant, so the ride is asked for in the tenant that the other service will work in
public abstract class Ids(Pair pair, string settings = "", bool tenantArrives = false) : PairSpec(pair)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task two_acts_through_one_client(int repeat)
    {
        AlsoTrack(Pair.Other);
        (Guid Cab, Guid Ride, string Tenant)[] acts = [(Cab, Ride, "north"), (Guid.NewGuid(), Guid.NewGuid(), "south")];
        var correlations = new List<string?>();
        foreach (var (cab, ride, tenant) in acts)
        {
            await ForTenant(tenant).GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
            await (tenantArrives ? Other.ForTenant(tenant) : Other).GivenEvents<Ride>(ride, new RideRequested(ride, "Bo"));
            // TUnit runs a test in one trace. Outside a test each act has its own
            Activity.Current = null;
            await WhenReceived(new OfferRide(cab, ride), options: new DeliveryOptions { TenantId = tenant });
            correlations.Add(LastAct.CorrelationId);
        }

        var (caller, other) = (NotesOf(Pair.Caller), NotesOf(Pair.Other));
        for (var act = 0; act < 2; act++)
        {
            var sent = caller.Of("correlation")[act];
            var arrived = other.Of("correlation")[act];
            var what = arrived == correlations[act] ? "the act's"
                : arrived == caller.Of("trace")[0] ? "not the act's, but the trace id of the first act"
                : arrived == caller.Of("trace")[act] ? "not the act's, but its trace id"
                : "not the act's, and nothing the caller's handler had";
            Line("8", $"{Pair.Shape}{settings}, act {act + 1}", repeat.ToString(), $"correlation id {(sent == arrived ? "the same" : "different")}, {what} (act {correlations[act]}, caller {sent}, other service {arrived}); "
                + $"tenant id at the caller {caller.Of("tenant")[act]}, at the other service {other.Of("tenant")[act]}; "
                + $"trace id {(caller.Of("trace")[0] == caller.Of("trace")[1] ? "one for both acts, " : "")}{(caller.Of("trace")[act] == other.Of("trace")[act] ? "the same" : "different")}; key {(other.Of("key")[act] == $"{acts[act].Ride}|{acts[act].Cab}" ? "the same" : "different")}");
        }
    }

    // The other service believes the tenant that a call names. Wolverine does not by default, whatever the contract
    public static void TrustTheTenant(IServiceCollection services) => services.AddWolverineGrpc(grpc => grpc.TrustTenantIdHeader = true);

    // Wolverine's own interceptor a second time, made for each client and not once for the channel
    public static void PropagateForEachClient(IServiceCollection services)
    {
        For<RideCalls.RideCallsClient>();
        For<CabCalls.CabCallsClient>();

        void For<TClient>()
        {
            var name = typeof(TClient).FullName!;
            services.Configure<GrpcClientFactoryOptions>(name, o => o.InterceptorRegistrations.Add(new InterceptorRegistration(InterceptorScope.Client,
                sp => new WolverineGrpcClientPropagationInterceptor(sp, sp.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
        }
    }
}

public class InMemoryTrusting : InMemory
{
    protected override void AlsoConfigure(IServiceCollection services) => Ids.TrustTheTenant(services);
}

public class ConnectedTrusting : Connected
{
    protected override void AlsoConfigure(IServiceCollection services) => Ids.TrustTheTenant(services);
}

public class InMemoryForEachClient : InMemoryTrusting
{
    protected override void AlsoConfigure(IServiceCollection services)
    {
        base.AlsoConfigure(services);
        Ids.PropagateForEachClient(services);
    }
}

public class ConnectedForEachClient : ConnectedTrusting
{
    protected override void AlsoConfigure(IServiceCollection services)
    {
        base.AlsoConfigure(services);
        Ids.PropagateForEachClient(services);
    }
}

[BobcatFeature("Two acts through one client, in memory"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemory>(Shared = SharedType.None)]
public class IdsInMemory(InMemory pair) : Ids(pair);

[BobcatFeature("Two acts through one client, over a connection"), BobcatScenario, InheritsTests]
[ClassDataSource<Connected>(Shared = SharedType.None)]
public class IdsConnected(Connected pair) : Ids(pair);

[BobcatFeature("Two acts through one client, in memory, tenant trusted"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryTrusting>(Shared = SharedType.None)]
public class IdsInMemoryTrusting(InMemoryTrusting pair) : Ids(pair, ", tenant header trusted");

[BobcatFeature("Two acts through one client, over a connection, tenant trusted"), BobcatScenario, InheritsTests]
[ClassDataSource<ConnectedTrusting>(Shared = SharedType.None)]
public class IdsConnectedTrusting(ConnectedTrusting pair) : Ids(pair, ", tenant header trusted");

[BobcatFeature("Two acts through one client, in memory, an interceptor for each client"), BobcatScenario, InheritsTests]
[ClassDataSource<InMemoryForEachClient>(Shared = SharedType.None)]
public class IdsInMemoryForEachClient(InMemoryForEachClient pair) : Ids(pair, ", tenant header trusted, interceptor for each client", true);

[BobcatFeature("Two acts through one client, over a connection, an interceptor for each client"), BobcatScenario, InheritsTests]
[ClassDataSource<ConnectedForEachClient>(Shared = SharedType.None)]
public class IdsConnectedForEachClient(ConnectedForEachClient pair) : Ids(pair, ", tenant header trusted, interceptor for each client", true);
