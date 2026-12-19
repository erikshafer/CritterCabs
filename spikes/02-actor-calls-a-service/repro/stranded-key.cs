#:sdk Microsoft.NET.Sdk.Web
#:package WolverineFx.Grpc
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation
#:property PublishAot=false

// A [Deduplicated] gRPC method whose process dies in the handler. The retry, with the same key, is refused as a duplicate,
// though the work was never done. Give it an empty PostgreSQL database, and run it twice:
// dotnet run stranded-key.cs "<connection string>"
// The first run kills itself in the handler. The second makes the same call again.

using System.Diagnostics;
using System.Runtime.Serialization;
using System.ServiceModel;
using Grpc.Core;
using Grpc.Net.Client;
using JasperFx.Resources;
using Marten;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProtoBuf.Grpc;
using ProtoBuf.Grpc.Client;
using ProtoBuf.Grpc.Server;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.Grpc;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(k => k.ListenLocalhost(5397, o => o.Protocols = HttpProtocols.Http2));
builder.Host.UseWolverine(opts =>
{
    opts.ApplicationAssembly = typeof(Order).Assembly;
    opts.Durability.Mode = DurabilityMode.Solo;
    opts.Services.AddMarten(m =>
    {
        m.Connection(args[0]);
        m.DisableNpgsqlLogging = true;
    }).IntegrateWithWolverine();
    opts.Policies.AutoApplyTransactions();
    opts.Services.AddResourceSetupOnStartup();
});
builder.Services.AddCodeFirstGrpc();
builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<IOrders>());

var app = builder.Build();
app.UseRouting();
app.MapWolverineGrpcServices();
var console = Console.Out;
Console.SetOut(TextWriter.Null); // the tables' SQL
await app.StartAsync();
Console.SetOut(console);

var store = app.Services.GetRequiredService<IDocumentStore>();
await using var session = store.LightweightSession();
var first = await session.LoadAsync<Attempt>(1) == null;
if (first)
{
    session.Store(new Attempt { Id = 1 });
    await session.SaveChangesAsync();
    OrderHandler.Die = true;
    Console.WriteLine("First run: the handler will kill this process");
}

using var channel = GrpcChannel.ForAddress("http://localhost:5397");
try
{
    var key = new Metadata { { "idempotency-key", "order-1" } };
    await channel.CreateGrpcService<IOrders>().Place(new PlaceOrder { No = 1 }, new CallContext(new CallOptions(key)));
    Console.WriteLine("The caller got a reply");
}
catch (RpcException e)
{
    Console.WriteLine($"The caller got {e.StatusCode}: {e.Status.Detail}");
}

Console.WriteLine($"Orders saved: {await session.Query<Order>().CountAsync()}");
await app.StopAsync();

public class Attempt
{
    public int Id { get; set; }
}

public class Order
{
    public Guid Id { get; set; }
    public int No { get; set; }
}

[DataContract]
public class PlaceOrder
{
    [DataMember(Order = 1)] public int No { get; set; }
}

[DataContract]
public class Placed
{
    [DataMember(Order = 1)] public int No { get; set; }
}

[ServiceContract]
public interface IOrders
{
    [Deduplicated]
    Task<Placed> Place(PlaceOrder command, CallContext context = default);
}

public static class OrderHandler
{
    public static bool Die;

    public static Placed Handle(PlaceOrder command, IDocumentSession session)
    {
        if (Die) Process.GetCurrentProcess().Kill();
        session.Store(new Order { No = command.No });
        return new Placed { No = command.No };
    }
}
