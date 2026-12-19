#:sdk Microsoft.NET.Sdk.Web
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation
#:property PublishAot=false

// A unary call for a saga that does not exist: the caller is told Internal, not NotFound.
// No database and no actor. Run from the repo: dotnet run spikes/01-grpc-into-an-actor/repro/unknown-saga.cs

using System.Runtime.Serialization;
using System.ServiceModel;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProtoBuf.Grpc;
using ProtoBuf.Grpc.Client;
using ProtoBuf.Grpc.Server;
using Wolverine;
using Wolverine.Grpc;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.ListenLocalhost(5398, o => o.Protocols = HttpProtocols.Http2));
builder.Host.UseWolverine(opts => opts.ApplicationAssembly = typeof(Order).Assembly);
builder.Services.AddCodeFirstGrpc();
builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<IOrders>());

var app = builder.Build();
app.UseRouting();
app.MapWolverineGrpcServices();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress("http://localhost:5398");
try
{
    await channel.CreateGrpcService<IOrders>().Ship(new ShipOrder { OrderId = "none" });
    Console.WriteLine("The caller got a reply");
}
catch (RpcException e)
{
    Console.WriteLine($"The caller got {e.StatusCode}: {e.Status.Detail}");
}

await app.StopAsync();

[DataContract]
public class ShipOrder
{
    [DataMember(Order = 1)] public string OrderId { get; set; } = "";
}

[DataContract]
public class Shipped;

[ServiceContract]
public interface IOrders
{
    Task<Shipped> Ship(ShipOrder command, CallContext context = default);
}

public record StartOrder(string OrderId);

public class Order : Saga
{
    public string? Id { get; set; }

    public static Order Start(StartOrder command) => new() { Id = command.OrderId };

    public Shipped Handle(ShipOrder command) => new();
}
