// Whose code answers when a proto stub overrides a call itself. In this folder: dotnet run --file stub-override.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project Protos
#:package WolverineFx
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation

using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Repro;
using Wolverine;
using Wolverine.Grpc;

var server = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
server.Logging.ClearProviders().AddSimpleConsole(x => x.SingleLine = true).SetMinimumLevel(LogLevel.Warning);
server.WebHost.ConfigureKestrel(x => x.ListenLocalhost(5462, o => o.Protocols = HttpProtocols.Http2));
server.Host.UseWolverine(opts => opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(HelloHandler)));
server.Services.AddGrpc();
server.Services.AddWolverineGrpc();
await using var serving = server.Build();
serving.UseRouting();
serving.MapWolverineGrpcServices();
await serving.StartAsync();
Console.WriteLine("started, with every warning and error above this line");

using var channel = GrpcChannel.ForAddress("http://localhost:5462");
Console.WriteLine($"answered by {(await new Greeter.GreeterClient(channel).GreetAsync(new Hello())).Text}");

[WolverineGrpcService]
public abstract class GreeterGrpcService : Greeter.GreeterBase
{
    public override Task<Greeting> Greet(Hello request, ServerCallContext context) => Task.FromResult(new Greeting { Text = "the stub's own override" });
}

public class HelloHandler
{
    public static Greeting Handle(Hello request) => new() { Text = "the Wolverine handler" };
}
