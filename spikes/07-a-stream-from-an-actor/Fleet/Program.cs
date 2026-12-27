using System.Diagnostics;
using System.Net;
using JasperFx;
using JasperFx.Events.Projections;
using JasperFx.Resources;
using Marten;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Trace;
using Spike07;
using Spike07.Fleet;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.Grpc;
using Wolverine.Marten;
using Wolverine.Postgresql;
using Wolverine.Postgresql.Transport;
using Wolverine.Runtime;

// One copy of a small Fleet. It reads commands from standard input, since Windows has no signal for a clean stop from outside
var settings = Settings.Read();
var isCommand = args.Length > 0;
Out.Take();
if (!isCommand) Console.SetOut(TextWriter.Null); // Setting up the tables writes their SQL to the console

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, EnvironmentName = "Development" });
builder.Logging.ClearProviders().SetMinimumLevel(settings.Tells ? LogLevel.Information : LogLevel.Warning)
    .AddSimpleConsole(o =>
    {
        o.SingleLine = true;
        o.TimestampFormat = "HH:mm:ss.fff ";
        o.UseUtcTimestamp = true;
    }).AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

builder.WebHost.ConfigureKestrel(kestrel =>
{
    kestrel.Listen(IPAddress.Loopback, settings.Port, listen => listen.Protocols = HttpProtocols.Http2);
    if (!settings.Pings) return;
    kestrel.Limits.Http2.KeepAlivePingDelay = TimeSpan.FromSeconds(5);
    kestrel.Limits.Http2.KeepAlivePingTimeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddMarten(marten =>
{
    marten.Connection(settings.Connection);
    marten.DatabaseSchemaName = "fleet";
    marten.DisableNpgsqlLogging = true;
    if (settings.Shape == "screen") marten.Projections.Snapshot<Screen>(SnapshotLifecycle.Inline);
    if (settings.Signal == "marten") marten.Events.UseListenNotifyForEventAppends = true;
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    // As in src/CritterCabs.Fleet/Program.cs
    opts.ServiceName = "Fleet";
    opts.UseActors(actors => actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("cabs", 4)));
    opts.Transports.GetOrCreate<PostgresqlTransport>().EnableQueueNotifications = true;
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(5);
    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);
    opts.Policies.AutoApplyTransactions();
    opts.Policies.UseDurableLocalQueues();

    if (settings.Rule == "fleet")
        opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
            .Or<OperationCanceledException>()
            .RetryWithCooldown(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(1500), TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3))
            .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));
    if (settings.Rule == "any") opts.OnAnyException().RetryTimes(3);
});

if (settings.Tells)
    builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing
        .AddSource("Microsoft.AspNetCore", "Wolverine")
        .AddProcessor(new SimpleActivityExportProcessor(new SaysWhenExported())));

if (settings.StopLimit > 0) builder.Services.Configure<HostOptions>(host => host.ShutdownTimeout = TimeSpan.FromSeconds(settings.StopLimit));
builder.Services.AddSingleton(settings);
builder.Services.AddSingleton<Counters>();
builder.Services.AddSingleton<OpenStreams>();
builder.Services.AddSingleton<Endings>();
builder.Services.AddSingleton<Bell>();
builder.Services.AddHostedService(services => services.GetRequiredService<Bell>());
builder.Services.AddGrpc();
builder.Services.AddWolverineGrpc();
builder.Services.AddResourceSetupOnStartup();

var app = builder.Build();
app.MapWolverineGrpcServices();
if (isCommand) return await app.RunJasperFxCommands(args);

await app.StartAsync();
var counters = app.Services.GetRequiredService<Counters>();
Out.Answer($"READY {app.Services.GetRequiredService<IWolverineRuntime>().DurabilitySettings.AssignedNodeNumber}");

CancellationTokenSource? sending = null;
var sender = Task.CompletedTask;
var sent = 0;

while (await Console.In.ReadLineAsync() is { } line) // A closed input means that the measuring program is gone
{
    var words = line.Split(' ');
    var rest = words[1..];
    switch (words[0])
    {
        case "start": // start <cabs>
            foreach (var cab in rest) await SendAsync(new StartShift(Guid.Parse(cab)));
            break;
        case "send": // send <apart, ms> <cabs>
            sending = new CancellationTokenSource();
            sender = Task.Run(() => SendOffersAsync(int.Parse(rest[0]), [.. rest[1..].Select(Guid.Parse)], sending.Token));
            break;
        case "halt":
            sending!.Cancel();
            await sender;
            Out.Answer($"HALTED {sent}");
            break;
        case "offer": // offer <no> <cabs>, one to each at the same instant
            await Task.WhenAll(rest[1..].Select(cab => SendAsync(new MakeOffer(Guid.Parse(cab), int.Parse(rest[0]), DateTimeOffset.UtcNow))));
            break;
        case "withdraw":
            await SendAsync(new WithdrawOffer(Guid.Parse(rest[1]), int.Parse(rest[0])));
            break;
        case "busy": // busy <ms> <cab>
            await SendAsync(new BeBusy(Guid.Parse(rest[1]), int.Parse(rest[0])));
            break;
        case "positions": // positions <cabs>, each once a second
            sending = new CancellationTokenSource();
            sender = Task.Run(() => SendPositionsAsync([.. rest.Select(Guid.Parse)], sending.Token));
            break;
        case "stats": // stats [collect]
            if (rest is ["collect"])
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }

            Out.Answer($"STATS {counters.Reads} {counters.Loads} {counters.CabWasAsked} {counters.Open} {GC.GetTotalMemory(false)} {Process.GetCurrentProcess().WorkingSet64}");
            break;
        case "alone": // alone <before or inside> <cab>, with no gRPC in between
            Out.Answer($"ALONE {await AloneAsync(rest[0], rest[1])}");
            break;
        case "stop":
            goto stop;
    }
}

stop:
await app.StopAsync();
return 0;

async Task SendAsync(object message)
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(message);
}

// Sends the same numbered offer to every cab, and goes on trying while the database is away
async Task SendOffersAsync(int apart, Guid[] cabs, CancellationToken token)
{
    var next = DateTimeOffset.UtcNow;
    while (!token.IsCancellationRequested)
    {
        foreach (var cab in cabs)
        {
            while (true)
            {
                try
                {
                    await SendAsync(new MakeOffer(cab, sent + 1, DateTimeOffset.UtcNow));
                    break;
                }
                catch (Exception) when (!token.IsCancellationRequested)
                {
                    await Task.Delay(100, CancellationToken.None);
                }
            }
        }

        Interlocked.Increment(ref sent);
        next = next.AddMilliseconds(apart);
        var wait = next - DateTimeOffset.UtcNow;
        if (wait > TimeSpan.Zero) await Task.Delay(wait, CancellationToken.None);
        else next = DateTimeOffset.UtcNow; // It does not make up for the time that the database was away
    }
}

// Spread over the second, as cabs' own clocks would be
async Task SendPositionsAsync(Guid[] cabs, CancellationToken token) =>
    await Task.WhenAll(cabs.Select(async (cab, i) =>
    {
        await Task.Delay(i * 1000 / cabs.Length, CancellationToken.None);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (!token.IsCancellationRequested)
        {
            await SendAsync(new SendPosition(cab));
            await timer.WaitForNextTickAsync(CancellationToken.None);
        }
    }));

async Task<string> AloneAsync(string where, string cab)
{
    await using var scope = app.Services.CreateAsyncScope();
    var got = 0;
    try
    {
        object request = where == "before" ? new LoadsBefore { CabId = cab } : new LoadsInside { CabId = cab };
        await foreach (var _ in scope.ServiceProvider.GetRequiredService<IMessageBus>().StreamAsync<Offer>(request)) got++;
        return $"ended well with {got} offer{(got == 1 ? "" : "s")}";
    }
    catch (Exception e)
    {
        return $"{e.GetType().Name} after {got} offer{(got == 1 ? "" : "s")}";
    }
}

// Says when a trace's span comes out, which is when an exporter gets it
public class SaysWhenExported : BaseExporter<Activity>
{
    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var span in batch)
            if (span.DisplayName.Contains("DriverTerminal") || span.OperationName.Contains("streaming"))
                Out.Tell($"SPAN {span.OperationName.Replace(' ', '_')} {span.Duration.TotalSeconds:0.00} {span.Status} {span.Events.Count()}");
        return ExportResult.Success;
    }
}
