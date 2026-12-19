#:sdk Microsoft.NET.Sdk.Web
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation
#:property PublishAot=false

// The gRPC message transport refuses durable mode when it is asked for by name, and quietly stays buffered when a policy
// asks for it. No database: dotnet run not-durable.cs

using Wolverine;
using Wolverine.Grpc;
using Wolverine.Runtime;

await TryAsync("UseDurableOutbox()", opts => opts.PublishMessage<Note>().ToGrpcEndpoint("localhost", 5396).UseDurableOutbox());
await TryAsync("UseDurableOutboxOnAllSendingEndpoints()", opts =>
{
    opts.PublishMessage<Note>().ToGrpcEndpoint("localhost", 5396);
    opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
});

static async Task TryAsync(string name, Action<WolverineOptions> configure)
{
    try
    {
        using var host = Host.CreateDefaultBuilder().UseEnvironment("Development")
            .ConfigureLogging(x => x.AddFilter(level => level >= LogLevel.Warning)).UseWolverine(configure).Build();
        await host.StartAsync();
        var endpoint = host.Services.GetRequiredService<IWolverineRuntime>().Options.Transports.AllEndpoints()
            .Single(x => x.Uri.Scheme == "grpc");
        Console.WriteLine($"{name}: accepted, and the endpoint is {endpoint.Mode}");
        await host.StopAsync();
    }
    catch (Exception e)
    {
        Console.WriteLine($"{name}: {e.GetType().Name}: {e.Message}");
    }
}

public record Note(string Text);
