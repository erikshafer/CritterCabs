// A node that stops cleanly is ejected as dead while a handler is still draining, and the message runs again beside it. Needs Docker.
// In this folder: dotnet run --file drained-twice.cs
#:property PublishAot=false
#:package Testcontainers.PostgreSql
#:package WolverineFx
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation

using System.Collections.Concurrent;
using JasperFx.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.Runtime;

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

var one = await StartAsync("one");
string[] Slots(IHost host) => [.. host.Services.GetRequiredService<IWolverineRuntime>().Endpoints.ActiveListeners()
    .Select(x => x.Uri.ToString()).Where(x => x.StartsWith("postgresql://repro")).Order()];
while (Slots(one).Length != 2) await Task.Delay(200);
var two = await StartAsync("two");
while (Slots(two).Length != 1) await Task.Delay(200);

// A group whose messages the second node handles. The first is the leader, and a leader that stops is not ejected
Guid group;
do
{
    group = Guid.NewGuid();
    await one.MessageBus().PublishAsync(new Work(group, 0));
    while (!WorkHandler.Seen.Any(x => x.Group == group && x.What == "ends")) await Task.Delay(50);
} while (WorkHandler.Seen.Last(x => x.Group == group).Node != "two");

// Twelve seconds of work, well within DrainTimeout's 30, and the node is told to stop while it runs
await one.MessageBus().PublishAsync(new Work(group, 12));
while (!WorkHandler.Seen.Any(x => x.Group == group && x.Seconds == 12)) await Task.Delay(50);
var stop = DateTimeOffset.UtcNow;
await two.StopAsync();
Console.WriteLine($"Node two had stopped after {(DateTimeOffset.UtcNow - stop).TotalSeconds:0.0} s");
await Task.Delay(TimeSpan.FromSeconds(15));

foreach (var (_, _, node, what, at) in WorkHandler.Seen.Where(x => x.Group == group && x.Seconds == 12))
    Console.WriteLine($"{what} on node {node} at {(at - stop).TotalSeconds:+0.0;-0.0} s");
await one.StopAsync();

Task<IHost> StartAsync(string name) => Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders())
    .ConfigureServices(x => x.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromMinutes(1))).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Balanced;
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.CheckAssignmentPeriod = TimeSpan.FromSeconds(1);
    opts.Durability.NodeReassignmentPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(3);
    opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(WorkHandler));
    opts.Services.AddSingleton(new Node(name));
    opts.PersistMessagesWithPostgresql(postgres.GetConnectionString(), "repro").EnableMessageTransport(t => t.TransportSchemaName("repro_queues").AutoProvision());
    opts.Services.AddResourceSetupOnStartup();
    opts.MessagePartitioning.ByMessage<Work>(x => x.Group.ToString()).GlobalPartitioned(topology =>
    {
        topology.UseShardedPostgresqlQueues("repro", 2);
        topology.Message<Work>();
    });
}).StartAsync();

public record Node(string Name);

public record Work(Guid Group, int Seconds);

public static class WorkHandler
{
    public static readonly ConcurrentQueue<(Guid Group, int Seconds, string Node, string What, DateTimeOffset At)> Seen = new();

    public static async Task Handle(Work work, Node node)
    {
        Seen.Enqueue((work.Group, work.Seconds, node.Name, "starts", DateTimeOffset.UtcNow));
        await Task.Delay(TimeSpan.FromSeconds(work.Seconds));
        Seen.Enqueue((work.Group, work.Seconds, node.Name, "ends", DateTimeOffset.UtcNow));
    }
}
