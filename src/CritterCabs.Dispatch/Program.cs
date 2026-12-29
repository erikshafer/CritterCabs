using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.ServiceDefaults;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Npgsql;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Grpc;
using Wolverine.Http;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddMarten(marten =>
{
    marten.Connection(builder.Configuration.GetConnectionString("Dispatch")
                      ?? throw new InvalidOperationException("Dispatch needs a PostgreSQL connection string named Dispatch"));
    marten.DatabaseSchemaName = "dispatch";

    // CritterWatch links a message to the events it caused by these two, and a request to all of its events, in both services
    marten.Events.MetadataConfig.CorrelationIdEnabled = true;
    marten.Events.MetadataConfig.CausationIdEnabled = true;

    // Wolverine keeps the ride's snapshot itself, since the ride is a saga. The customer's view is saved together with the
    // ride's events, so it never lags behind the ride
    marten.Projections.Add<RideStatusProjection>(ProjectionLifecycle.Inline);
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "Dispatch"; // The name of its Event Model too

    // A message that Dispatch sends itself is saved until it is handled. In memory, a ride's search would end with the process
    opts.Policies.UseDurableLocalQueues();

    // PostgreSQL can stop between saving a message and saying so. Nobody handles that message then, until it is this old. The
    // default is an hour. One that waits its turn, or takes long, is not touched
    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);

    // A handler's work and the messages it sends are saved together
    opts.Policies.AutoApplyTransactions();

    // Two messages can reach a ride at the same instant, and only one is saved. The other is handled again, with the ride as it
    // is then. Without this it would go to the dead letters, and the ride would wait for a cab that nobody looks for. In a crowd
    // it can lose each of the first four tries, so it is tried again every 5 seconds. A try that failed for another reason counts too
    opts.OnException<ConcurrencyException>().RetryWithCooldown(
        TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1))
        .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(5));

    // A message that fails since the database is away is handled once it is back, however long that takes. In the dead letters,
    // the timer of an offer or of a search would leave its ride with no next step. So is one that Wolverine stopped after a minute,
    // as it does with a message that the PC slept through
    opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
        .Or<OperationCanceledException>()
        .ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));

    opts.ReportToCritterWatch(builder.Configuration);
});

builder.Services.AddWolverineHttp();

// Dispatch and Fleet call each other by gRPC. Fleet runs in two copies, and one can hang
builder.Services.AddGrpc();
builder.Services.AddWolverineGrpc();
builder.AddCallsTo<FleetCalls.FleetCallsClient>("Fleet", inCopies: true);

// A command that leaves a field out is refused, and not read as an empty id
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
app.MapDefaultEndpoints();
app.MapWolverineGrpcServices();
return await app.RunJasperFxCommands(args);

public partial class Program;
