// Whether a Validate method runs on a service class written by hand over a .proto file's base class. In this folder: dotnet run --file validate.cs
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
server.WebHost.ConfigureKestrel(x => x.ListenLocalhost(5464, o => o.Protocols = HttpProtocols.Http2));
server.Host.UseWolverine();
server.Services.AddGrpc();
server.Services.AddWolverineGrpc();
await using var serving = server.Build();
serving.UseRouting();
serving.MapWolverineGrpcServices();
await serving.StartAsync();
Console.WriteLine("started, with every warning and error above this line");

using var channel = GrpcChannel.ForAddress("http://localhost:5464");
try
{
    Console.WriteLine($"answered by {(await new Greeter.GreeterClient(channel).GreetAsync(new Hello())).Text}");
}
catch (RpcException e)
{
    Console.WriteLine($"refused with {e.StatusCode}");
}

// Mapped for its name. With [WolverineGrpcService] on it, Wolverine asks for an abstract class
public class GreeterGrpcService : Greeter.GreeterBase
{
    public static Status? Validate(Hello request) => new Status(StatusCode.InvalidArgument, "always refused");

    public override Task<Greeting> Greet(Hello request, ServerCallContext context) => Task.FromResult(new Greeting { Text = "the service, and Validate did not run" });
}
