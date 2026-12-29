using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Wolverine.ErrorHandling;
using Wolverine.Grpc.Client;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// What each service does to call the other, by gRPC.
/// </summary>
public static class Calls
{
    /// <summary>The other service answers in milliseconds, and each call is made again later, so there is no point in a long wait</summary>
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    /// <summary>
    /// A client of the other service. Its address is read here and not with the first call, or this service would start without
    /// one and lose each message for the other to the dead letters.
    /// </summary>
    /// <param name="inCopies">Whether the other service runs in several copies. Then a call leaves one that hangs</param>
    public static void AddCallsTo<TClient>(this IHostApplicationBuilder builder, string service, bool inCopies = false) where TClient : ClientBase
    {
        var address = new Uri(builder.Configuration[$"Services:{service}"]
                              ?? throw new InvalidOperationException($"{service}'s address is missing. It is the setting Services:{service}"));

        // With the handler that Grpc.Net.Client takes by itself, two first calls at the same instant can leave this service with a
        // client that never connects, until it starts again (grpc/grpc-dotnet issue 2777). Neither of these two has anything that
        // both calls would change
        builder.Services.AddWolverineGrpcClient<TClient>(client => client.Address = address)
            .HttpClientBuilder!.ConfigurePrimaryHttpMessageHandler(() => inCopies ? new AsksAgain() : new HttpClientHandler());

        // WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the
        // first. This one is made for each handler. It goes once Wolverine does that itself (spikes/06-proto-contracts/FINDINGS.md)
        var name = typeof(TClient).FullName!;
        builder.Services.Configure<GrpcClientFactoryOptions>(name, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
            InterceptorScope.Client,
            services => new WolverineGrpcClientPropagationInterceptor(
                services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
    }

    /// <summary>
    /// For the handler of a message that somebody waits for: it makes its call again until the other service has answered, however
    /// long that takes. What the other refuses goes to the dead letters, since the same call would be refused again.
    /// </summary>
    public static void SendUntilItArrives(this HandlerChain chain) =>
        chain.OnException<Exception>(e => e is not (KeyNotFoundException or ArgumentException))
            .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));

    /// <summary>Refuses a call with an id that can't be read</summary>
    public static void CheckIds(params ReadOnlySpan<string> ids)
    {
        foreach (var id in ids)
            if (!Guid.TryParse(id, out _)) throw new ArgumentException($"\"{id}\" is not an id");
    }

    /// <summary>
    /// Refuses a call with a time that is missing or can't be read. Without this, one that can't be read fails in the handler, and
    /// its sender takes that for a failure that passes, and calls again for ever
    /// </summary>
    public static void CheckTime(Timestamp? time, string name)
    {
        if (time is null) throw new ArgumentException($"{name} is missing");

        try { time.ToDateTimeOffset(); }
        catch (InvalidOperationException) { throw new ArgumentException($"{name} can't be read"); }
    }
}
