// Two gaps between WolverineFx.Bobcat and Wolverine's actors. Needs Docker. In this folder: dotnet run --file reminders.cs
#:property PublishAot=false
#:package Bobcat
#:package Marten
#:package Testcontainers.PostgreSql
#:package WolverineFx
#:package WolverineFx.Actors
#:package WolverineFx.Bobcat
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation

using Bobcat.Engine;
using Bobcat.Runtime;
using JasperFx.Core;
using JasperFx.Resources;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Bobcat;
using Wolverine.Marten;
using Wolverine.Postgresql;

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

// Printed at the end, after the schema's SQL
var results = new List<string>();

// 1. WhenTimePasses does not play an actor's reminder when the host's clock is ShareClock's
using (var host = await StartAsync("shared", services => services.ShareClock()))
{
    var spec = new Spec(host);
    results.Add($"1. ShareClock: the reminder was handled inside WhenTimePasses: {await spec.ReminderPlaysAsync()}");
}

// It does play when the host's TimeProvider is the very clock that WhenTimePasses moves
var clock = BobcatClock.Controllable();
using (var host = await StartAsync("same", services => services.AddSingleton<TimeProvider>(clock)))
{
    BobcatClock.Set(clock);
    var spec = new Spec(host);
    results.Add($"   The clock itself: the reminder was handled inside WhenTimePasses: {await spec.ReminderPlaysAsync()}");
}

// 2. ResetAsync deletes the reminder's row, and the slot, which has it in memory, still fires it at an actor with the same id
var own = new OwnClock();
using (var host = await StartAsync("reset", services => services.AddSingleton<TimeProvider>(own)))
{
    var spec = new Spec(host);
    var id = Guid.NewGuid();
    await spec.WhenReceived(new Open(id));
    await spec.ResetAsync();
    var actor = new Uri($"actor://tab/{id}");
    var left = await host.Services.GetRequiredService<IActorRegistry>().RemindersAsync(actor);
    await spec.GivenEvents<Tab>(id, new Opened(id)); // the next specification, with the same id
    own.Offset = 16.Minutes();
    await Task.Delay(2500);
    results.Add($"2. After ResetAsync the registry has {left.Count} reminders, and {Tab.Reminded.Count(x => x == id)} was handled when it came due");
}

foreach (var result in results) Console.WriteLine(result);

async Task<IHost> StartAsync(string schema, Action<IServiceCollection> addClock)
{
    var host = Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
    {
        opts.Durability.Mode = DurabilityMode.Solo;
        opts.Discovery.DisableConventionalDiscovery().IncludeType<Tab>();
        addClock(opts.Services);
        opts.Services.AddMarten(m =>
        {
            m.Connection(postgres.GetConnectionString());
            m.DatabaseSchemaName = schema;
        }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = schema);
        opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues(schema, 4)));
        opts.Services.AddResourceSetupOnStartup();
    }).Build();
    await host.StartAsync();
    return host;
}

public class Spec(IHost host) : WolverineSpec(host)
{
    public async Task<bool> ReminderPlaysAsync()
    {
        var id = Guid.NewGuid();
        await WhenReceived(new Open(id));
        await WhenTimePasses(16.Minutes());
        return LastAct.Session?.Executed.Envelopes().Any(x => x.Message is CloseOverdue) ?? false;
    }
}

public class OwnClock : TimeProvider
{
    public TimeSpan Offset { get; set; }
    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + Offset;
}

public record Open([property: Wolverine.Persistence.Sagas.SagaIdentity] Guid Id);
public record Opened(Guid Id);
public record CloseOverdue;
public record Closed(Guid Id);

[Actor("tab")]
[ActorReminder("close", typeof(CloseOverdue), IntervalSeconds = 900)]
public class Tab : EventSourcedActor
{
    public static readonly System.Collections.Concurrent.ConcurrentBag<Guid> Reminded = [];

    public Guid Id { get; set; }

    public static Opened Start(Open command) => new(command.Id);

    public Closed Handle(CloseOverdue reminder)
    {
        Reminded.Add(Id);
        return new(Id);
    }

    public void Apply(Opened e) => Id = e.Id;

    public void Apply(Closed e)
    {
    }
}
