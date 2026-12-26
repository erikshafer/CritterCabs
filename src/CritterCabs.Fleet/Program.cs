using CritterCabs.Fleet.CabRide;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Http;
using Wolverine.Marten;
using Wolverine.Postgresql;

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

    // An endpoint saves the message it sends to a cab before it answers
    opts.Policies.AutoApplyTransactions();

    opts.ReportToCritterWatch(builder.Configuration);
});

builder.Services.AddWolverineHttp();

// Dispatch calls by gRPC
builder.Services.AddGrpc();
builder.Services.AddWolverineGrpc();

// A command that leaves a field out is refused, and not read as an empty id or the year 1
builder.Services.ConfigureSystemTextJsonForWolverineOrMinimalApi(json => json.SerializerOptions.RespectRequiredConstructorParameters = true);

builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineEndpoints();
app.MapDefaultEndpoints();
app.MapWolverineGrpcServices();
return await app.RunJasperFxCommands(args);

public partial class Program;
