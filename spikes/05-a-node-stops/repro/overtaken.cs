// After a slot moves, a message sent on its new owner overtakes the ones still in the slot's queue. Needs Docker.
// In this folder: dotnet run --file overtaken.cs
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
var two = await StartAsync("two");
string[] Slots(IHost host) => [.. host.Services.GetRequiredService<IWolverineRuntime>().Endpoints.ActiveListeners()
    .Select(x => x.Uri.ToString()).Where(x => x.StartsWith("postgresql://repro")).Order()];
while (Slots(one).Length != 1 || Slots(two).Length != 1) await Task.Delay(200);

// A group whose messages the first node handles
Guid group;
do
{
    group = Guid.NewGuid();
    await two.MessageBus().PublishAsync(new Step(group, 0));
    while (!StepHandler.Handled.Any(x => x.Group == group)) await Task.Delay(50);
} while (StepHandler.Handled.Last(x => x.Group == group).Node != "one");

// One sender on the second node, which goes on while the first stops cleanly
var stopping = one.StopAsync();
for (var no = 1; no <= 1500; no++)
{
    await two.MessageBus().PublishAsync(new Step(group, no));
    await Task.Delay(5);
}

await stopping;
while (StepHandler.Handled.Count(x => x.Group == group) < 1501) await Task.Delay(100);

var order = StepHandler.Handled.Where(x => x.Group == group).ToArray();
var highest = 0;
var late = new List<(int No, int After)>();
foreach (var (_, no, _) in order)
{
    if (no < highest) late.Add((no, highest));
    highest = Math.Max(highest, no);
}

Console.WriteLine($"Handled {order.Length} of 1501, {late.Count} of them after a later one");
if (late.Count > 0) Console.WriteLine($"The first of those: {late[0].No} came after {late[0].After}. The order there: {string.Join(' ', order.SkipWhile(x => x.No != late[0].No).Take(12).Select(x => x.No))}");
await two.StopAsync();

Task<IHost> StartAsync(string name) => Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Balanced;
    opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(StepHandler));
    opts.Services.AddSingleton(new Node(name));
    opts.PersistMessagesWithPostgresql(postgres.GetConnectionString(), "repro").EnableMessageTransport(t => t.TransportSchemaName("repro_queues").AutoProvision());
    opts.Services.AddResourceSetupOnStartup();
    opts.MessagePartitioning.ByMessage<Step>(x => x.Group.ToString()).GlobalPartitioned(topology =>
    {
        topology.UseShardedPostgresqlQueues("repro", 2);
        topology.Message<Step>();
    });
}).StartAsync();

public record Node(string Name);

public record Step(Guid Group, int No);

public static class StepHandler
{
    public static readonly ConcurrentQueue<(Guid Group, int No, string Node)> Handled = new();

    public static void Handle(Step step, Node node) => Handled.Enqueue((step.Group, step.No, node.Name));
}
