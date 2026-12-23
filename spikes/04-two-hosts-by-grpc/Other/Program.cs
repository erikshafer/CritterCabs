using JasperFx;
using JasperFx.Resources;
using Marten;
using ProtoBuf.Grpc.Server;
using Spike04;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Grpc.Client;
using Wolverine.Marten;

// The service that the caller calls. It keeps the rides
var builder = WebApplication.CreateBuilder(args);
var schema = builder.Configuration["Schema"] ?? "other";

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "other";
    opts.Durability.Mode = DurabilityMode.Solo; // one node
    opts.Services.AddMarten(m =>
    {
        m.Connection(builder.Configuration.GetConnectionString("postgres")!);
        m.DatabaseSchemaName = schema;
        m.DisableNpgsqlLogging = true;
    }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = schema);
    opts.Services.AddResourceSetupOnStartup();
    opts.Policies.AutoApplyTransactions();
    opts.Policies.UseDurableLocalQueues();
});

builder.Services.AddSingleton<Notes>();
builder.Services.AddSingleton<WorkSettings>();
builder.Services.AddWolverineGrpcClient<ICabCalls>(o => o.Address = new Uri(builder.Configuration["Services:Caller"] ?? "http://caller"));
builder.Services.AddCodeFirstGrpc();
builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<IRideCalls>());

var app = builder.Build();
app.UseRouting();
app.MapWolverineGrpcServices();
return await app.RunJasperFxCommands(args);
