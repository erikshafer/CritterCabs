// As many actors as one slot runs at once, whose handler never returns: the slot's other actors get nothing, and no log names them.
// Needs Docker, and takes about 25 seconds. In this folder: dotnet run --file stuck-actors.cs
#:property PublishAot=false
#:package Testcontainers.PostgreSql
#:package WolverineFx
#:package WolverineFx.Actors
#:package WolverineFx.Marten
#:package WolverineFx.RuntimeCompilation

using System.Collections.Concurrent;
using JasperFx.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Postgresql;

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

var log = new Kept();
using var host = await Host.CreateDefaultBuilder().UseEnvironment("Development")
    .ConfigureLogging(x => x.ClearProviders().AddProvider(log))
    .ConfigureServices(x => x.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(1)))
    .UseWolverine(opts =>
    {
        opts.Durability.Mode = DurabilityMode.Solo;
        opts.Durability.DrainTimeout = TimeSpan.FromSeconds(1); // So that this program can end
        opts.DefaultExecutionTimeout = TimeSpan.FromSeconds(3);
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(Cab));
        opts.PersistMessagesWithPostgresql(postgres.GetConnectionString(), "repro").EnableMessageTransport(t => t.TransportSchemaName("repro_queues").AutoProvision());
        opts.Services.AddResourceSetupOnStartup();
        opts.UseActors(actors =>
        {
            actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues("cabs", 2));
            actors.MaxConcurrentActorsPerSlot = 5; // 50 unless set, and the same comes of it
        });
    }).StartAsync();

var registry = host.Services.GetRequiredService<IActorRegistry>();
var cabs = new List<ActorSnapshot>();
for (var no = 0; no < 40; no++) cabs.Add((await FindAsync(await registry.StartAsync(new Start(Guid.NewGuid()))))!);
var slot = cabs.GroupBy(x => x.Slot).OrderByDescending(x => x.Count()).First().ToArray();
var other = cabs.First(x => x.Slot != slot[0].Slot);

foreach (var stuck in new[] { 4, 5 })
{
    log.Lines.Clear();
    using var gate = Cab.Gate = new SemaphoreSlim(0);
    foreach (var cab in slot.Take(stuck)) await host.MessageBus().SendAsync(new GetStuck(IdOf(cab)));
    await Task.Delay(1000);
    var asked = DateTimeOffset.UtcNow;
    var (same, elsewhere) = (IdOf(slot[10]), IdOf(other));
    await host.MessageBus().SendAsync(new Ping(same));
    await host.MessageBus().SendAsync(new Ping(elsewhere));
    await Task.Delay(8000);
    Console.WriteLine($"{stuck} of the slot's actors never return, and it runs 5 at once:");
    Console.WriteLine($"  an actor of the same slot: {Heard(same, asked)}");
    Console.WriteLine($"  an actor of the other slot: {Heard(elsewhere, asked)}");
    Console.WriteLine($"  the registry says of a stuck one: {(await FindAsync(slot[0].Actor))!.Record.Status}");
    Console.WriteLine($"  logged from Information up in those 9 seconds: {(log.Lines.IsEmpty ? "nothing" : string.Join(" / ", log.Lines))}");
    gate.Release(stuck);
    await Task.Delay(1000);
    Console.WriteLine($"  a second after they returned, the actor of the same slot: {Heard(same, asked)}");
}

await host.StopAsync();

async Task<ActorSnapshot?> FindAsync(Uri actor)
{
    ActorSnapshot? found;
    while ((found = await registry.FindAsync(actor)) == null) await Task.Delay(20); // It's in the registry after its first message
    return found;
}

static Guid IdOf(ActorSnapshot cab) => Guid.Parse(cab.Actor.Segments[^1]);

static string Heard(Guid cab, DateTimeOffset asked) => Cab.Pinged.TryGetValue(cab, out var at) && at >= asked ? $"handled its message after {(at - asked).TotalMilliseconds:0} ms" : "has not handled its message";

public record Start(Guid CabId);

public record GetStuck(Guid CabId);

public record Ping(Guid CabId);

[Actor("cab")]
public class Cab : Actor
{
    public static readonly ConcurrentDictionary<Guid, DateTimeOffset> Pinged = new();
    public static SemaphoreSlim Gate = new(0);

    public Guid Id { get; set; }

    public static Cab Start(Start command) => new() { Id = command.CabId };

    // As code that waits for something that never comes, and takes no token
    public async Task Handle(GetStuck message) => await Gate.WaitAsync();

    public void Handle(Ping message) => Pinged[message.CabId] = DateTimeOffset.UtcNow;
}

public class Kept : ILoggerProvider, ILogger
{
    public readonly ConcurrentQueue<string> Lines = new();
    public ILogger CreateLogger(string category) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => level is >= LogLevel.Information and < LogLevel.None;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? e, Func<TState, Exception?, string> format)
    {
        if (IsEnabled(level)) Lines.Enqueue($"{level}: {format(state, e)}");
    }

    public void Dispose() { }
}
