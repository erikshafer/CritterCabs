// A slot is pinned away from a node on which one handler never returns: how long its slots, and a slot that moves the other way, belong to nobody.
// Needs Docker, and takes about 100 seconds. In this folder: dotnet run --file moved-slots.cs
#:property PublishAot=false
#:package Testcontainers.PostgreSql
#:package WolverineFx
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation

using JasperFx.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Postgresql;
using Wolverine.Runtime;
using Wolverine.Runtime.Agents;

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

using var one = await StartAsync("one"); // The leader
while (Slots(one).Length != 4) await Task.Delay(100);
using var two = await StartAsync("two");
while (Slots(two).Length != 2 || Slots(one).Length != 2) await Task.Delay(100);

foreach (var stuck in new[] { false, true })
{
    // A group whose messages the second node handles, and the slot that it is in
    Guid group;
    do
    {
        await one.MessageBus().PublishAsync(new Work(group = Guid.NewGuid(), false));
        while (WorkHandler.Last?.Group != group) await Task.Delay(20);
    } while (WorkHandler.Last?.Node != "two");
    var slot = WorkHandler.Last!.Value.Slot;
    if (stuck)
    {
        await one.MessageBus().PublishAsync(new Work(group, true));
        while (WorkHandler.StuckOn == null) await Task.Delay(20);
    }

    await Task.Delay(1000);

    Console.WriteLine(stuck ? $"One handler on node {WorkHandler.StuckOn} never returns, and its slot is pinned to node one:" : "Nothing is stuck, and a slot of node two is pinned to node one:");
    var before = Owners();
    var since = DateTimeOffset.UtcNow;
    var runtime = one.Services.GetRequiredService<IWolverineRuntime>();
    var node = runtime.DurabilitySettings.AssignedNodeNumber;
    var pinning = PinAsync(runtime, new Uri($"wolverine-listener://postgresql/{slot}"), node);
    while (DateTimeOffset.UtcNow - since < TimeSpan.FromSeconds(stuck ? 70 : 10))
    {
        var now = Owners();
        foreach (var moved in now.Keys.Where(x => now[x] != before[x]))
            Console.WriteLine($"  after {(DateTimeOffset.UtcNow - since).TotalSeconds,4:0.0} s {moved}{(moved == slot ? ", the pinned one," : "")} belongs to {now[moved]}");
        before = now;
        await Task.Delay(50);
    }

    await pinning;
}

WorkHandler.Gate.Release();
await Task.WhenAll(one.StopAsync(), two.StopAsync());

static async Task PinAsync(IWolverineRuntime runtime, Uri slot, int node)
{
    var restrictions = new AgentRestrictions();
    restrictions.PinAgent(slot, node);
    try
    {
        await runtime.Agents.ApplyRestrictionsAsync(restrictions, CancellationToken.None);
    }
    catch (Exception e)
    {
        Console.WriteLine($"  the call to pin it threw {e.GetType().Name}");
    }
}

static string[] Slots(IHost host) => [.. host.Services.GetRequiredService<IWolverineRuntime>().Endpoints.ActiveListeners()
    .Where(x => x.Uri.ToString().StartsWith("postgresql://repro") && x.Status == Wolverine.Transports.ListeningStatus.Accepting).Select(x => x.Uri.Host).Order()];

Dictionary<string, string> Owners()
{
    var (first, second) = (Slots(one), Slots(two));
    return Enumerable.Range(1, 4).Select(x => $"repro{x}").ToDictionary(x => x, x => first.Contains(x) ? "node one" : second.Contains(x) ? "node two" : "nobody");
}

Task<IHost> StartAsync(string name) => Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Balanced;
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(WorkHandler));
    opts.Services.AddSingleton(new Node(name));
    opts.PersistMessagesWithPostgresql(postgres.GetConnectionString(), "repro").EnableMessageTransport(t => t.TransportSchemaName("repro_queues").AutoProvision());
    opts.Services.AddResourceSetupOnStartup();
    opts.MessagePartitioning.ByMessage<Work>(x => x.Group.ToString()).GlobalPartitioned(topology =>
    {
        topology.UseShardedPostgresqlQueues("repro", 4);
        topology.Message<Work>();
    });
}).StartAsync();

public record Node(string Name);

public record Work(Guid Group, bool NeverReturns);

public static class WorkHandler
{
    public static readonly SemaphoreSlim Gate = new(0);
    public static string? StuckOn;
    public static (Guid Group, string Node, string Slot)? Last;

    public static async Task Handle(Work work, Node node, Envelope envelope)
    {
        if (work.NeverReturns)
        {
            StuckOn = node.Name;
            await Gate.WaitAsync(); // As code that waits for something that never comes, and takes no token
        }
        else Last = (work.Group, node.Name, $"repro{envelope.Destination!.ToString().TrimEnd('/')[^1]}");
    }
}
