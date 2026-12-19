#:sdk Microsoft.NET.Sdk.Web
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation
#:property PublishAot=false

// A unary call whose handler returns nothing: the handler succeeds, and the caller is told the call was cancelled.
// No database and no actor. Run from the repo: dotnet run spikes/01-grpc-into-an-actor/repro/no-reply.cs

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
builder.WebHost.ConfigureKestrel(k => k.ListenLocalhost(5399, o => o.Protocols = HttpProtocols.Http2));
builder.Host.UseWolverine(opts => opts.ApplicationAssembly = typeof(Note).Assembly);
builder.Services.AddCodeFirstGrpc();
builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<INotes>());

var app = builder.Build();
app.UseRouting();
app.MapWolverineGrpcServices();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress("http://localhost:5399");
try
{
    await channel.CreateGrpcService<INotes>().Take(new Note { Text = "hello" });
    Console.WriteLine("The caller got a reply");
}
catch (RpcException e)
{
    Console.WriteLine($"The caller got {e.StatusCode}: {e.Status.Detail}");
}

Console.WriteLine($"The handler finished {NoteHandler.Finished} time(s)");

await using (var scope = app.Services.CreateAsyncScope())
{
    var reply = await scope.ServiceProvider.GetRequiredService<IMessageBus>().InvokeAsync<Taken>(new Note());
    Console.WriteLine($"InvokeAsync<Taken>() on the bus returned {(reply == null ? "null" : "a reply")}");
}

await app.StopAsync();

[DataContract]
public class Note
{
    [DataMember(Order = 1)] public string Text { get; set; } = "";
}

[DataContract]
public class Taken;

[ServiceContract]
public interface INotes
{
    Task<Taken> Take(Note note, CallContext context = default);
}

public static class NoteHandler
{
    public static int Finished;

    public static void Handle(Note note) => Finished++;
}
