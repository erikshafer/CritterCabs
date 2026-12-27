// An event-sourced actor whose handler returns an IAsyncEnumerable: Wolverine appends the enumerable itself as an event, which
// Marten can't save. Needs Docker. In this folder: dotnet run --file stream-from-an-actor.cs
#:property PublishAot=false
#:package Testcontainers.PostgreSql
#:package WolverineFx
#:package WolverineFx.Actors
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation

using JasperFx.Resources;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Marten;
using Wolverine.Postgresql;

var output = Console.Out;
Console.SetOut(TextWriter.Null); // Setting up the tables writes their SQL to the console

// Open on 127.0.0.1 only, where Testcontainers by itself would open it on every address
await using var postgres = new PostgreSqlBuilder("postgres:19.0").WithLogger(NullLogger.Instance)
    .WithCreateParameterModifier(x =>
    {
        foreach (var binding in x.HostConfig!.PortBindings.Values.SelectMany(y => y)) binding.HostIP = "127.0.0.1";
    }).Build();
await postgres.StartAsync();

using var host = await Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Solo;
    opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(Counter));
    opts.UseActors(actors => actors.GlobalPartitioned(slots => slots.UseShardedPostgresqlQueues("repro", 2)));
    opts.Services.AddMarten(postgres.GetConnectionString()).IntegrateWithWolverine();
    opts.Services.AddResourceSetupOnStartup();
}).StartAsync();

var id = Guid.NewGuid();
await using var scope = host.Services.CreateAsyncScope();
var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
await bus.SendAsync(new StartCounter(id));
while (await EventsAsync() == 0) await Task.Delay(100);

try
{
    var got = 0;
    await foreach (var _ in bus.StreamAsync<int>(new CountFrom(id))) got++;
    output.WriteLine($"The caller got {got} of 3 items");
}
catch (Exception e)
{
    output.WriteLine($"The caller got {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
}

output.WriteLine($"Events saved: {await EventsAsync()}, the start's among them");
await host.StopAsync();

async Task<int> EventsAsync()
{
    await using var session = host.Services.GetRequiredService<IDocumentStore>().QuerySession();
    return (await session.Events.FetchStreamAsync(id)).Count;
}

public record StartCounter(Guid CounterId);

public record CountFrom(Guid CounterId);

public record CounterStarted(Guid Id);

[Actor("counter")]
public class Counter : EventSourcedActor
{
    public Guid Id { get; set; }

    public static CounterStarted Start(StartCounter command) => new(command.CounterId);

    public async IAsyncEnumerable<int> Handle(CountFrom command)
    {
        for (var i = 1; i <= 3; i++)
        {
            await Task.Yield();
            yield return i;
        }
    }

    public void Apply(CounterStarted e) => Id = e.Id;
}
