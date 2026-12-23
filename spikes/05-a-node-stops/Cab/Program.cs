using JasperFx.Core;
using JasperFx.Resources;
using Marten;
using Spike05.Cabs;
using Wolverine;
using Wolverine.CritterWatch;
using Wolverine.Marten;
using Wolverine.Postgresql;
using Wolverine.Runtime;

// One node of the cab service: <its name> <connection> <own or short> <drain timeout in seconds, or ->
// It reads commands from standard input, since Windows has no signal for a clean stop from outside
if (args is not [var name, var connection, var timing, var drain]) throw new ArgumentException("Four arguments are needed");

var output = Console.Out;
Console.SetOut(TextWriter.Null); // Setting up the tables writes their SQL to the console

using var host = Host.CreateDefaultBuilder().UseEnvironment("Development")
    .ConfigureLogging(logging => logging.ClearProviders().SetMinimumLevel(LogLevel.Information)
        .AddSimpleConsole(o =>
        {
            o.SingleLine = true;
            o.TimestampFormat = "HH:mm:ss.fff ";
            o.UseUtcTimestamp = true;
        }).AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace))
    .UseWolverine(opts =>
    {
        opts.ServiceName = "cabs";
        opts.Durability.Mode = DurabilityMode.Balanced;
        if (timing == "short")
        {
            opts.Durability.HealthCheckPollingTime = 1.Seconds();
            opts.Durability.CheckAssignmentPeriod = 1.Seconds();
            opts.Durability.NodeReassignmentPollingTime = 1.Seconds();
            opts.Durability.ScheduledJobPollingTime = 1.Seconds();
            opts.Durability.StaleNodeTimeout = 3.Seconds();
        }

        if (drain != "-") opts.Durability.DrainTimeout = int.Parse(drain).Seconds();

        opts.Services.AddSingleton(new NodeName(name));
        opts.Services.AddSingleton(new Trace(connection));
        opts.Services.AddMarten(m =>
        {
            m.Connection(connection);
            m.DatabaseSchemaName = "cabs";
            m.DisableNpgsqlLogging = true;
            m.Schema.For<Work>();
        }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = "cabs");
        opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues("cabs", 4)));
        opts.Policies.AutoApplyTransactions();

        // One at a time, so that a second piece of work waits in the queue behind the first
        opts.LocalQueueFor<CallWork>().UseDurableInbox().Sequential();

        opts.AddCritterWatchMonitoring(new Uri("postgresql://critterwatch"), new Uri("postgresql://cabs-control"));
        opts.Services.AddResourceSetupOnStartup();
    }).Build();

await host.StartAsync();
var runtime = host.Services.GetRequiredService<IWolverineRuntime>();
output.WriteLine($"READY {runtime.DurabilitySettings.AssignedNodeNumber}");

CancellationTokenSource? sending = null;
var sender = Task.CompletedTask;
var sent = 0;

while (await Console.In.ReadLineAsync() is { } line) // A closed input means that the measuring program is gone
{
    var words = line.Split(' ');
    var rest = words[1..];
    switch (words[0])
    {
        case "start":
            foreach (var cab in rest) await SendAsync(new StartShift(Guid.Parse(cab)));
            break;
        case "send": // send <first number> <apart, ms> <cabs>
            sent = int.Parse(rest[0]) - 1;
            sending = new CancellationTokenSource();
            sender = Task.Run(() => SendNumberedAsync(int.Parse(rest[1]), rest[2..].Select(Guid.Parse).ToArray(), sending.Token));
            break;
        case "sent":
            output.WriteLine($"SENT {Volatile.Read(ref sent)}");
            break;
        case "halt":
            sending!.Cancel();
            await sender;
            output.WriteLine($"HALTED {sent}");
            break;
        case "move":
            await SendAsync(new Move(Guid.Parse(rest[0]), int.Parse(rest[1]), DateTimeOffset.UtcNow, int.Parse(rest[2])));
            break;
        case "order":
            await SendAsync(new Order(Guid.Parse(rest[0]), int.Parse(rest[1]), int.Parse(rest[2])));
            break;
        case "remind": // remind <cab> <first due, unix ms> <count> <apart, ms> <every, ms>
            var first = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(rest[1]));
            for (var no = 1; no <= int.Parse(rest[2]); no++)
                await SendAsync(new SetRing(Guid.Parse(rest[0]), no, first.AddMilliseconds((no - 1) * int.Parse(rest[3]))));
            await SendAsync(new SetTick(Guid.Parse(rest[0]), int.Parse(rest[4])));
            break;
        case "two":
            await SendAsync(new SetTwo(Guid.Parse(rest[0])));
            break;
        case "stop":
            goto stop;
    }
}

stop:
await host.StopAsync();
output.WriteLine("STOPPED");

async Task SendAsync(object message)
{
    await using var scope = host.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(message);
}

async Task SendNumberedAsync(int apart, Guid[] cabs, CancellationToken token)
{
    var next = DateTimeOffset.UtcNow;
    while (!token.IsCancellationRequested)
    {
        foreach (var cab in cabs) await SendAsync(new Move(cab, sent + 1, DateTimeOffset.UtcNow));
        Interlocked.Increment(ref sent);
        next = next.AddMilliseconds(apart);
        var wait = next - DateTimeOffset.UtcNow;
        if (wait > TimeSpan.Zero) await Task.Delay(wait);
    }
}
