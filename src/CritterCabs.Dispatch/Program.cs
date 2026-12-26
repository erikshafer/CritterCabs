using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.ServiceDefaults;
using Grpc.Net.ClientFactory;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Microsoft.Extensions.Options;
using Wolverine;
using Wolverine.Grpc.Client;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddMarten(marten =>
{
    marten.Connection(builder.Configuration.GetConnectionString("Dispatch")
                      ?? throw new InvalidOperationException("Dispatch needs a PostgreSQL connection string named Dispatch"));
    marten.DatabaseSchemaName = "dispatch";

    // Wolverine registers this by itself once the ride handles a message. Until then the endpoint needs it, to know a ride
    // that was asked for already
    marten.Projections.Snapshot<Ride>(SnapshotLifecycle.Inline);

    // The customer's view is saved together with the ride's events, so it never lags behind the ride
    marten.Projections.Add<RideStatusProjection>(ProjectionLifecycle.Inline);
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "Dispatch"; // The name of its Event Model too

    // A message that Dispatch sends itself is saved until it is handled. In memory, a ride's search would end with the process
    opts.Policies.UseDurableLocalQueues();

    // A handler's work and the messages it sends are saved together
    opts.Policies.AutoApplyTransactions();

    opts.ReportToCritterWatch(builder.Configuration);
});

// The client that asks Fleet. The address is read here and not with the first call, or Dispatch would start without one and
// lose each ride's search to the dead letters
var fleet = new Uri(builder.Configuration["Services:Fleet"]
                    ?? throw new InvalidOperationException("Dispatch needs Fleet's address, named Services:Fleet"));
builder.Services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(client => client.Address = fleet);

// WolverineFx.Grpc 7.4.2 makes a .proto client's interceptor once, so every call would carry the correlation id of the first.
// This one is made for each handler. It goes once Wolverine does that itself (spikes/06-proto-contracts/FINDINGS.md)
var fleetCalls = typeof(FleetCalls.FleetCallsClient).FullName!;
builder.Services.Configure<GrpcClientFactoryOptions>(fleetCalls, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
    InterceptorScope.Client,
    services => new WolverineGrpcClientPropagationInterceptor(
        services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), fleetCalls))));

builder.Services.AddWolverineHttp();

// A command that leaves a field out is refused, and not read as an empty id
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
app.MapDefaultEndpoints();
return await app.RunJasperFxCommands(args);

public partial class Program;
