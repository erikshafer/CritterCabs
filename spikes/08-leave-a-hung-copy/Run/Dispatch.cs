using System.Collections.Concurrent;
using Grpc.Core;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Grpc.Client;
using Wolverine.Runtime.Handlers;

namespace Spike08.Run;

// Asks once, as FindFreeCab does. No answer counts as "no cab"
public record Ask(int Number);

// Is sent until it is answered, as an offer, a confirmation and a release are
public record Tell(int Number);

// What the two handlers saw, by the message's number
public class Journal
{
    public ConcurrentDictionary<int, (DateTimeOffset At, bool Answered)> Ended { get; } = new();
    public ConcurrentQueue<(int Number, string Error)> Failures { get; } = new();

    public void Failed(int number, Exception e) => Failures.Enqueue((number, $"{e.GetType().Name} with {((e as RpcException ?? e.InnerException as RpcException)?.StatusCode.ToString() ?? "no status")}"));
}

public static class AskHandler
{
    public static async Task Handle(Ask ask, FleetCalls.FleetCallsClient fleet, Journal journal, CancellationToken token)
    {
        try
        {
            await fleet.AskAsync(new Question { Number = ask.Number }, deadline: DateTime.UtcNow.AddSeconds(5), cancellationToken: token);
            journal.Ended[ask.Number] = (DateTimeOffset.UtcNow, true);
        }
        catch (Exception e) when (!token.IsCancellationRequested)
        {
            journal.Failed(ask.Number, e);
            journal.Ended[ask.Number] = (DateTimeOffset.UtcNow, false);
        }
    }
}

public static class TellHandler
{
    // SendUntilItArrives in Calls.cs
    public static void Configure(HandlerChain chain) => chain.OnException<Exception>(e => e is not (KeyNotFoundException or ArgumentException))
        .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));

    public static async Task Handle(Tell tell, FleetCalls.FleetCallsClient fleet, Journal journal, CancellationToken token)
    {
        try
        {
            await fleet.AskAsync(new Question { Number = tell.Number }, deadline: DateTime.UtcNow.AddSeconds(5), cancellationToken: token);
            journal.Ended[tell.Number] = (DateTimeOffset.UtcNow, true);
        }
        catch (Exception e)
        {
            journal.Failed(tell.Number, e);
            throw;
        }
    }
}

public static class Dispatch
{
    // As AddCallsTo in Calls.cs. Without a handler it is the one that Grpc.Net.Client takes by itself
    public static void AddFleet(this IServiceCollection services, int port, Func<HttpMessageHandler>? handler)
    {
        var client = services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(x => x.Address = new Uri($"http://127.0.0.1:{port}")).HttpClientBuilder!;
        if (handler != null) client.ConfigurePrimaryHttpMessageHandler(handler);

        var name = typeof(FleetCalls.FleetCallsClient).FullName!;
        services.Configure<GrpcClientFactoryOptions>(name, options => options.InterceptorRegistrations.Add(new InterceptorRegistration(
            InterceptorScope.Client,
            provider => new WolverineGrpcClientPropagationInterceptor(provider, provider.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
    }

    public static async Task<IHost> StartAsync(string way, int port, Journal journal)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true, EnvironmentName = Environments.Development });
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton(journal);
        builder.Services.AddFleet(port, () => Ways.Handler(way));
        builder.UseWolverine(opts =>
        {
            opts.ApplicationAssembly = typeof(Dispatch).Assembly;
            opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(AskHandler)).IncludeType(typeof(TellHandler));
        });
        var host = builder.Build();
        await host.StartAsync();
        return host;
    }
}
