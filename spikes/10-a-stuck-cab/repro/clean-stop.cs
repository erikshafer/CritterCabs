// A node is stopped cleanly while one of its handlers never returns: how long the stop takes, and when the other node has its slots.
// Needs Docker, and takes about 90 seconds. In this folder: dotnet run --file clean-stop.cs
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

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

using var one = await StartAsync("one"); // The leader
while (Slots(one).Length != 4) await Task.Delay(100);
foreach (var stuck in new[] { false, true })
{
    using var two = await StartAsync("two");
    while (Slots(two).Length != 2 || Slots(one).Length != 2) await Task.Delay(100);
    if (stuck)
    {
        // A group whose messages the second node handles
        Guid group;
        do
        {
            await one.MessageBus().PublishAsync(new Work(group = Guid.NewGuid(), false));
            while (WorkHandler.Last?.Group != group) await Task.Delay(20);
        } while (WorkHandler.Last?.Node != "two");
        await one.MessageBus().PublishAsync(new Work(group, true));
        while (WorkHandler.StuckSlot == null) await Task.Delay(20);
    }

    await Task.Delay(1000);

    Console.WriteLine(stuck ? $"One handler of {WorkHandler.StuckSlot} on node two never returns, and the node is stopped:" : "Nothing is stuck, and node two is stopped:");
    var mine = Slots(one);
    var since = DateTimeOffset.UtcNow;
    string After() => $"  after {(DateTimeOffset.UtcNow - since).TotalSeconds,4:0.0} s";
    var stopping = two.StopAsync();
    var ended = false;
    while (!ended || mine.Length != 4)
    {
        foreach (var taken in Slots(one).Except(mine)) Console.WriteLine($"{After()} {taken} is at node one");
        mine = Slots(one);
        if (!ended && (ended = stopping.IsCompleted)) Console.WriteLine($"{After()} node two has stopped");
        await Task.Delay(50);
    }
}

WorkHandler.Gate.Release();
await one.StopAsync();

static string[] Slots(IHost host) => [.. host.Services.GetRequiredService<IWolverineRuntime>().Endpoints.ActiveListeners()
    .Where(x => x.Uri.ToString().StartsWith("postgresql://repro") && x.Status == Wolverine.Transports.ListeningStatus.Accepting).Select(x => x.Uri.Host).Order()];

Task<IHost> StartAsync(string name) => Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Balanced;
    opts.Durability.HealthCheckPollingTime = TimeSpan.FromSeconds(1);
    opts.Durability.StaleNodeTimeout = TimeSpan.FromSeconds(5);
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
    public static string? StuckSlot;
    public static (Guid Group, string Node)? Last;

    public static async Task Handle(Work work, Node node, Envelope envelope)
    {
        var slot = $"repro{envelope.Destination!.ToString().TrimEnd('/')[^1]}";
        if (work.NeverReturns && node.Name == "two") // Node one handles the same message at once
        {
            StuckSlot = slot;
            await Gate.WaitAsync(); // As code that waits for something that never comes, and takes no token
        }
        else Last = (work.Group, node.Name);
    }
}
