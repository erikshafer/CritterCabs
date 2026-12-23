// What a typed client carries of the handler that calls: a proto-first client beside a code-first one. In this folder: dotnet run --file propagation.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project Protos
#:package WolverineFx
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation

using System.Diagnostics;
using System.ServiceModel;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProtoBuf;
using ProtoBuf.Grpc.Server;
using Repro;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Grpc.Client;

var server = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
server.Logging.ClearProviders();
server.WebHost.ConfigureKestrel(x => x.ListenLocalhost(5461, o => o.Protocols = HttpProtocols.Http2));
server.Host.UseWolverine(opts => opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(ServerHandler)));
server.Services.AddGrpc();
server.Services.AddCodeFirstGrpc();
server.Services.AddWolverineGrpc(grpc => grpc.TrustTenantIdHeader = true);
await using var serving = server.Build();
serving.UseRouting();
serving.MapWolverineGrpcServices();
await serving.StartAsync();

using var caller = await Host.CreateDefaultBuilder()
    .UseEnvironment("Development")
    .ConfigureLogging(x => x.ClearProviders())
    .UseWolverine(opts =>
    {
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(CallerHandler));
        opts.Services.AddWolverineGrpcClient<Greeter.GreeterClient>(o => o.Address = new Uri("http://localhost:5461"));
        opts.Services.AddWolverineGrpcClient<ICodeFirstGreeter>(o => o.Address = new Uri("http://localhost:5461"));
    })
    .StartAsync();

foreach (var tenant in new[] { "north", "south" })
{
    // Each message starts a trace of its own
    Activity.Current = null;
    await caller.MessageBus().InvokeAsync(new Act(), new DeliveryOptions { TenantId = tenant });
}

public record Act;

public class CallerHandler
{
    public static async Task Handle(Act act, IMessageContext context, Greeter.GreeterClient proto, ICodeFirstGreeter codeFirst)
    {
        Console.WriteLine($"caller's handler:      correlation id {context.CorrelationId}, tenant {context.TenantId}");
        Console.WriteLine($"  proto-first client:  {(await proto.GreetAsync(new Hello())).Text}");
        Console.WriteLine($"  code-first client:   {(await codeFirst.Greet(new CodeFirstHello())).Text}");
    }
}

[ServiceContract, WolverineGrpcService]
public interface ICodeFirstGreeter
{
    Task<CodeFirstGreeting> Greet(CodeFirstHello request, ProtoBuf.Grpc.CallContext context = default);
}

[ProtoContract]
public class CodeFirstHello;

[ProtoContract]
public class CodeFirstGreeting
{
    [ProtoMember(1)] public string Text { get; set; } = "";
}

[WolverineGrpcService]
public abstract class GreeterGrpcService : Greeter.GreeterBase;

public class ServerHandler
{
    public static Greeting Handle(Hello request, IMessageContext context) => new() { Text = Says(context) };

    public static CodeFirstGreeting Handle(CodeFirstHello request, IMessageContext context) => new() { Text = Says(context) };

    private static string Says(IMessageContext context) => $"correlation id {context.CorrelationId}, tenant {context.TenantId}";
}
