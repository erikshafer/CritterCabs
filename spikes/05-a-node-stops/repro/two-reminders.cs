// An actor's handler that sets two reminders always fails on Marten. Needs Docker. In this folder: dotnet run --file two-reminders.cs
#:property PublishAot=false
#:package Marten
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
using Npgsql;
using Testcontainers.PostgreSql;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Marten;
using Wolverine.Postgresql;

await using var postgres = new PostgreSqlBuilder("postgres:19.0").Build();
await postgres.StartAsync();

using var host = await Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
{
    opts.Durability.Mode = DurabilityMode.Solo;
    opts.Discovery.DisableConventionalDiscovery().IncludeType<Tab>();
    opts.Services.AddMarten(m =>
    {
        m.Connection(postgres.GetConnectionString());
        m.DatabaseSchemaName = "tabs";
    }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = "tabs");
    opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues("tabs", 4)));
    opts.Services.AddResourceSetupOnStartup();
}).StartAsync();

var results = new List<string>();
foreach (var count in new[] { 1, 2 })
{
    var id = Guid.NewGuid();
    await host.MessageBus().SendAsync(new Open(id, count));
    await Task.Delay(5000);
    var reminders = await host.Services.GetRequiredService<IActorRegistry>().RemindersAsync(new Uri($"actor://tab/{id}"));
    results.Add($"A handler that sets {count}: {reminders.Count} kept");
}

await using var source = NpgsqlDataSource.Create(postgres.GetConnectionString());
await using var reader = await source.CreateCommand("select message_type, exception_message from tabs.wolverine_dead_letters").ExecuteReaderAsync();
while (await reader.ReadAsync()) results.Add($"Dead letter: {reader.GetString(0)}, {reader.GetString(1).Split('\n').Last(x => x.Contains("42601")).Trim()}");
foreach (var result in results) Console.WriteLine(result);

public record Open(Guid TabId, int Count);

public record Opened(Guid TabId);

public record Remind;

[Actor("tab")]
public class Tab : EventSourcedActor
{
    public Guid Id { get; set; }

    public Opened Start(Open command)
    {
        for (var no = 1; no <= command.Count; no++) ScheduleReminder($"reminder {no}", new Remind(), TimeSpan.FromHours(1));
        return new Opened(command.TabId);
    }

    public void Handle(Remind reminder)
    {
    }

    public void Apply(Opened e) => Id = e.TabId;
}
