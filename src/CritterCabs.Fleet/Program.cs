using CritterCabs.Contracts;
using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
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
using Wolverine.Postgresql;
using Wolverine.Postgresql.Transport;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

builder.Services.AddMarten(marten =>
{
    marten.Connection(builder.Configuration.GetConnectionString("Fleet")
                      ?? throw new InvalidOperationException("Fleet needs a PostgreSQL connection string named Fleet"));
    marten.DatabaseSchemaName = "fleet";

    // CritterWatch links a message to the events it caused by these two, and a request to all of its events, in both services
    marten.Events.MetadataConfig.CorrelationIdEnabled = true;
    marten.Events.MetadataConfig.CausationIdEnabled = true;

    // Wolverine keeps the cab's snapshot itself, since the cab is an actor
    marten.Projections.Snapshot<Driver>(SnapshotLifecycle.Inline);

    // The office's board is saved together with the cab's events, so it never lags behind the cab
    marten.Projections.Add<CabOnShiftProjection>(ProjectionLifecycle.Inline);

    // So is which of them are free, or Dispatch could find a cab that has just taken an offer
    marten.Projections.Add<FreeCabProjection>(ProjectionLifecycle.Inline);

    // And what each cab's terminal shows, or a driver could see an offer that the cab no longer has
    marten.Projections.Add<TerminalScreenProjection>(ProjectionLifecycle.Inline);

    // No two cabs share a number, and no two drivers do, even when both are saved at the same instant
    marten.Schema.For<Cab>().UniqueIndex(cab => cab.CabNumber);
    marten.Schema.For<Driver>().UniqueIndex(driver => driver.DriverNumber);

    // Nor do two cabs share a terminal. Any number of cabs can have none
    marten.Schema.For<Cab>().UniqueIndex(cab => cab.TerminalId!);

    // Nor a driver. A cab has one only while it is on shift
    marten.Schema.For<Cab>().UniqueIndex(cab => cab.DriverId!);
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    opts.ServiceName = "Fleet"; // The name of its Event Model too

    // A cab lives in one of these slots, which one node owns at a time, and handles its messages one by one
    opts.UseActors(actors => actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("cabs", 4)));

    // Each copy of Fleet has some of the slots. A message for a cab in the other copy waits in a queue, where that copy looks every
    // 5 seconds. With this, PostgreSQL tells it at once
    opts.Transports.GetOrCreate<PostgresqlTransport>().EnableQueueNotifications = true;

    // Each copy says every second that it is alive. One that has said nothing for 5 seconds counts as dead, and the other takes its
    // cabs. By default that takes a minute, and an offer holds for half of one. A copy that only stood still can come back and
    // save nothing wrong, since the cab's stream has moved on
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(5);
    opts.Policies.Add<TryAgainAfterAClash>();

    // An endpoint saves the message it sends to a cab before it answers
    opts.Policies.AutoApplyTransactions();

    // And what a cab has for Dispatch is saved until Dispatch has answered. In memory, it would end with the process
    opts.Policies.UseDurableLocalQueues();

    // PostgreSQL can stop between saving a message and saying so. Nobody handles that message then, until it is this old. The
    // default is an hour. One that waits its turn, or takes long, is not touched
    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);

    // A message that fails since the database is away is handled once it is back. For the first 8 seconds it stays with its cab,
    // and the cab's next messages wait behind it. After that they can pass it. Wolverine stops a message after a minute, also one
    // that the PC slept through, and that one is handled again too
    opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
        .Or<OperationCanceledException>()
        .RetryWithCooldown(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(1500), TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3))
        .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));

    opts.ReportToCritterWatch(builder.Configuration);
});

builder.Services.AddWolverineHttp();

// Dispatch and Fleet call each other by gRPC
builder.Services.AddGrpc();
builder.Services.AddWolverineGrpc();
builder.AddCallsTo<DispatchCalls.DispatchCallsClient>("Dispatch");

// When the copy that hands out the cabs hangs, the other one takes that over
builder.Services.AddHostedService<LeaderWatch>();

// A terminal holds a stream open for as long as it is on. Without the pings, one that lost its network would keep its stream here
// for ever, since nothing says that it is gone
builder.Services.AddSingleton<ScreenBell>();
builder.Services.AddHostedService(services => services.GetRequiredService<ScreenBell>());
builder.WebHost.ConfigureKestrel(kestrel =>
    (kestrel.Limits.Http2.KeepAlivePingDelay, kestrel.Limits.Http2.KeepAlivePingTimeout) = (TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5)));

// A command that leaves a field out is refused, and not read as an empty id or the year 1
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
app.MapDefaultEndpoints();
app.MapWolverineGrpcServices();
return await app.RunJasperFxCommands(args);

public partial class Program;
