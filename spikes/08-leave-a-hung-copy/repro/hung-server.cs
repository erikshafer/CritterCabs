// A typed client whose server hangs: does it ever try another connection? In this folder: dotnet run --file hung-server.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project ../Contracts
#:package WolverineFx
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation

using System.Net;
using Grpc.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Spike08;
using Wolverine;
using Wolverine.Grpc.Client;

var server = WebApplication.CreateSlimBuilder();
server.Logging.ClearProviders();
server.WebHost.ConfigureKestrel(x => x.Listen(IPAddress.Loopback, 5481, o => o.Protocols = HttpProtocols.Http2));
server.Services.AddGrpc();
await using var serving = server.Build();
serving.MapGrpcService<HangsOnItsFirstConnection>();
await serving.StartAsync();

await CallAsync("as it comes", new HttpClientHandler());
await CallAsync("with pings of 1 second", new SocketsHttpHandler { KeepAlivePingDelay = TimeSpan.FromSeconds(1), KeepAlivePingTimeout = TimeSpan.FromSeconds(1) });

static async Task CallAsync(string what, HttpMessageHandler handler)
{
    HangsOnItsFirstConnection.Hung = null;
    using var caller = await Host.CreateDefaultBuilder()
        .UseEnvironment("Development")
        .ConfigureLogging(x => x.ClearProviders())
        .UseWolverine(opts =>
        {
            opts.Discovery.DisableConventionalDiscovery();
            opts.Services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(o => o.Address = new Uri("http://127.0.0.1:5481"))
                .HttpClientBuilder!.ConfigurePrimaryHttpMessageHandler(() => handler);
        })
        .StartAsync();

    Console.WriteLine($"The client {what}:");
    for (var call = 1; call <= 5; call++)
    {
        using var scope = caller.Services.CreateScope(); // As a handler has. On Wolverine's main the client needs one
        try
        {
            var answer = await scope.ServiceProvider.GetRequiredService<FleetCalls.FleetCallsClient>().AskAsync(new Question { Number = call }, deadline: DateTime.UtcNow.AddSeconds(2));
            Console.WriteLine($"  call {call}: answered over {answer.Copy}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"  call {call}: {e.GetType().Name}, {HangsOnItsFirstConnection.Connections} connection(s) so far");
        }
    }
}

// Stands for two copies behind one address: the one that got the first connection hangs, and any other connection is answered
public class HangsOnItsFirstConnection : FleetCalls.FleetCallsBase
{
    private static readonly HashSet<string> Seen = [];
    public static string? Hung;
    public static int Connections => Seen.Count;

    public override async Task<Answer> Ask(Question question, ServerCallContext context)
    {
        var connection = context.GetHttpContext().Connection.Id;
        lock (Seen)
        {
            if (Hung is null) Seen.Clear();
            Seen.Add(connection);
            Hung ??= connection;
        }

        if (connection == Hung) await Task.Delay(Timeout.Infinite, context.CancellationToken);
        return new Answer { Copy = "another connection" };
    }
}
