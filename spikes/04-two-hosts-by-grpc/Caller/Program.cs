using Grpc.Core;
using JasperFx;
using JasperFx.Core;
using JasperFx.Resources;
using Marten;
using ProtoBuf.Grpc.Server;
using Spike04;
using Wolverine;
using Wolverine.Actors;
using Wolverine.ErrorHandling;
using Wolverine.Grpc;
using Wolverine.Grpc.Client;
using Wolverine.Marten;
using Wolverine.Postgresql;

// The service that holds the cab, and calls the other one
var builder = WebApplication.CreateBuilder(args);
var schema = builder.Configuration["Schema"] ?? "caller";

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "caller";
    opts.Durability.Mode = DurabilityMode.Solo; // one node
    opts.Services.AddMarten(m =>
    {
        m.Connection(builder.Configuration.GetConnectionString("postgres")!);
        m.DatabaseSchemaName = schema;
        m.DisableNpgsqlLogging = true;
    }).IntegrateWithWolverine(x =>
    {
        x.MessageStorageSchemaName = schema;
        x.TransportSchemaName = schema + "_queues";
    });
    opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues(schema, 4)));
    opts.Services.AddResourceSetupOnStartup();
    opts.Policies.AutoApplyTransactions();
    opts.Policies.UseDurableLocalQueues();

    // Only a call that never reached the other service is tried again, for up to 8 seconds
    opts.OnException<RpcException>(e => e.StatusCode == StatusCode.Unavailable)
        .RetryWithCooldown(250.Milliseconds(), 500.Milliseconds(), 1.Seconds(), 2.Seconds(), 4.Seconds());
});

builder.Services.AddSingleton<Notes>();
builder.Services.AddSingleton<CallSettings>();
builder.Services.AddWolverineGrpcClient<IRideCalls>(o => o.Address = new Uri(builder.Configuration["Services:Other"] ?? "http://other"));
builder.Services.AddCodeFirstGrpc();
builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<ICabCalls>());

var app = builder.Build();
app.UseRouting();
app.MapWolverineGrpcServices();
app.MapPost("/cabs/{cab:guid}/offers/{ride:guid}", async (Guid cab, Guid ride, IMessageBus bus) =>
{
    await bus.PublishAsync(new OfferRide(cab, ride));
    return Results.Accepted();
});
return await app.RunJasperFxCommands(args);
