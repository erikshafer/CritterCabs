using System.Diagnostics;
using System.Net;
using JasperFx.Resources;
using Marten;
using Npgsql;
using Spike10.Fleet;
using Wolverine;
using Wolverine.Actors;
using Wolverine.ErrorHandling;
using Wolverine.Marten;
using Wolverine.Postgresql;
using Wolverine.Postgresql.Transport;
using Wolverine.Runtime;
using Wolverine.Runtime.Agents;

// One copy of a small Fleet. It takes its orders from standard input, "<id> <order> <words>", and ends when that does
var settings = Settings.Read();
Out.Take();

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders().SetMinimumLevel(settings.Tells ? LogLevel.Information : LogLevel.Warning)
    .AddProvider(new Log(settings.Tells ? LogLevel.Information : LogLevel.Warning));
builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, settings.Port));

builder.Services.AddMarten(marten =>
{
    marten.Connection(settings.Connection);
    marten.DatabaseSchemaName = "fleet";
    marten.DisableNpgsqlLogging = true;
}).IntegrateWithWolverine();

builder.Host.UseWolverine(opts =>
{
    // As in src/CritterCabs.Fleet/Program.cs
    opts.ServiceName = "Fleet";
    opts.UseActors(actors =>
    {
        actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("cabs", 4));
        if (settings.Limit > 0) actors.MaxConcurrentActorsPerSlot = settings.Limit;
    });
    opts.Transports.GetOrCreate<PostgresqlTransport>().EnableQueueNotifications = true;
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(5);
    opts.Durability.InboxStaleTime = TimeSpan.FromMinutes(1);
    opts.Policies.Add<TryAgainAfterAClash>();
    opts.Policies.AutoApplyTransactions();
    opts.Policies.UseDurableLocalQueues();
    if (settings.Timeout > 0) opts.DefaultExecutionTimeout = TimeSpan.FromSeconds(settings.Timeout);

    if (settings.Rule == "fleet")
        opts.OnException<NpgsqlException>(e => e.IsTransient).OrInner<NpgsqlException>(e => e.IsTransient)
            .Or<OperationCanceledException>()
            .RetryWithCooldown(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(400), TimeSpan.FromMilliseconds(1500), TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3))
            .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5));
});

builder.Services.AddSingleton(settings);
builder.Services.AddSingleton<Trouble>();
builder.Services.AddSingleton<IActorProgressObserver, Observer>();
builder.Services.AddHostedService<LeaderWatch>();
builder.Services.AddHealthChecks();
builder.Services.AddResourceSetupOnStartup();

var meters = new Meters();
var app = builder.Build();
app.MapHealthChecks("/health");
await app.StartAsync();

var trouble = app.Services.GetRequiredService<Trouble>();
var registry = app.Services.GetRequiredService<IActorRegistry>();
var runtime = app.Services.GetRequiredService<IWolverineRuntime>();

// A thread of its own, so that it hears "let-go" also when the thread pool has none left
new Thread(() =>
{
    while (Console.In.ReadLine() is { } line)
    {
        var words = line.Split(' ');
        if (words[1] == "let-go")
        {
            trouble.LetGo();
            Out.Answer(words[0], "let go");
        }
        else _ = Task.Run(() => ObeyAsync(words[0], words[1], words[2..]));
    }

    Environment.Exit(0);
}) { IsBackground = true }.Start();

Out.Tell($"READY {runtime.DurabilitySettings.AssignedNodeNumber}");
await app.WaitForShutdownAsync();
Out.Tell("STOPPED");
return 0;

async Task ObeyAsync(string id, string order, string[] rest)
{
    var clock = Stopwatch.StartNew();
    try
    {
        Out.Answer(id, order switch
        {
            "start" => await AllAsync(rest, cab => new StartCab(cab)), // start <cabs>
            "ping" => await AllAsync(rest[1..], cab => new Ping(cab, int.Parse(rest[0]), DateTimeOffset.UtcNow)), // ping <no> <cabs>
            "stick" => await AllAsync(rest[4..], cab => Stick(cab, rest)), // stick <no> <way> <copy or any> <seconds or 0 or step> <cabs>
            "flood" => await FloodAsync(Guid.Parse(rest[2]), int.Parse(rest[0]), int.Parse(rest[1])), // flood <first no> <how many> <cab>
            "meters" => meters.Read(),
            "find" => await FindAsync(Guid.Parse(rest[0])),
            "pause" => Say(await registry.PauseAsync(Uri(rest[0]), "It is stuck")),
            "resume" => Say(await registry.ResumeAsync(Uri(rest[0]))),
            "end" => Say(await registry.StopAsync(Uri(rest[0]))),
            "passivate" => Say(await registry.PassivateAsync(Uri(rest[0]))),
            "cancel-step" => Say(await registry.CancelStepAsync(Uri(rest[0]))),
            "progress" => await registry.ProgressAsync(Uri(rest[0])),
            "pin" => await PinAsync(int.Parse(rest[0]), int.Parse(rest[1])), // pin <slot, from 0> <node>
            "stop" => Stop(),
            _ => throw new ArgumentOutOfRangeException(nameof(order), order, null)
        });
    }
    catch (Exception e)
    {
        Out.Answer(id, $"{e.GetType().Name} after {clock.Elapsed.TotalSeconds:0.0} s: {e.Message}");
    }

    string Say(ActorControlResult result) => $"{result.Outcome} after {clock.Elapsed.TotalSeconds:0.0} s";

    async Task<string> PinAsync(int slot, int node)
    {
        var restrictions = new AgentRestrictions();
        restrictions.PinAgent(new Uri($"wolverine-listener://postgresql/cabs{slot + 1}"), node);
        await runtime.Agents.ApplyRestrictionsAsync(restrictions, CancellationToken.None);
        return $"no error after {clock.Elapsed.TotalSeconds:0.0} s";
    }
}

static object Stick(Guid cab, string[] rest)
{
    var (no, way, onlyAt) = (int.Parse(rest[0]), rest[1], rest[2] == "any" ? null : rest[2]);
    return rest[3] switch
    {
        "5" => new GetStuckForFive(cab, no, way, onlyAt),
        "step" => new GetStuckInAStep(cab, no, way),
        _ => new GetStuck(cab, no, way, onlyAt)
    };
}

string Stop()
{
    _ = app.StopAsync();
    return "stopping";
}

static Uri Uri(string cab) => ActorIdentity.UriFor("cab", Guid.Parse(cab));

async Task<int> AllAsync(string[] cabs, Func<Guid, object> message)
{
    await Task.WhenAll(cabs.Select(cab => SendAsync(message(Guid.Parse(cab)))));
    return cabs.Length;
}

async Task<int> FloodAsync(Guid cab, int first, int count)
{
    foreach (var some in Enumerable.Range(first, count).Chunk(20)) await Task.WhenAll(some.Select(no => SendAsync(new Ping(cab, no, DateTimeOffset.UtcNow))));
    return count;
}

async Task SendAsync(object message)
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(message);
}

// The cab as the registry has it, and its place in the list that the docs say to look at for stuck actors
async Task<object?> FindAsync(Guid cab)
{
    var found = await registry.FindAsync(Uri($"{cab}"));
    if (found == null) return null;
    var list = await registry.QuerySnapshotsAsync(new ActorQuery { Alias = "cab", OrderBy = ActorQueryOrder.LastActivityAscending, PageSize = 1000 });
    return new { Status = $"{found.Record.Status}", found.Record.LastActivity, found.LoadedOnThisNode, found.OwningNodeNumber, Place = list.Actors.ToList().FindIndex(x => x.Record.Uri == found.Record.Uri) + 1, Of = list.TotalCount };
}
