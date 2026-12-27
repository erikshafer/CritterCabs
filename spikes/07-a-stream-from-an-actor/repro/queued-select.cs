// QueueSqlCommand with a statement that returns a row, beside an appended event. Needs Docker.
// In this folder: dotnet run --file queued-select.cs
#:property PublishAot=false
#:package Marten
#:package Testcontainers.PostgreSql

using JasperFx.Events.Projections;
using Marten;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.PostgreSql;

// Open on 127.0.0.1 only, where Testcontainers by itself would open it on every address
await using var postgres = new PostgreSqlBuilder("postgres:19.0").WithLogger(NullLogger.Instance)
    .WithCreateParameterModifier(x =>
    {
        foreach (var binding in x.HostConfig!.PortBindings.Values.SelectMany(y => y)) binding.HostIP = "127.0.0.1";
    }).Build();
await postgres.StartAsync();

await using var store = DocumentStore.For(opts =>
{
    opts.Connection(postgres.GetConnectionString());
    opts.DisableNpgsqlLogging = true;
    opts.Projections.Snapshot<Cab>(SnapshotLifecycle.Inline);
});
await store.Storage.ApplyAllConfiguredChangesToDatabaseAsync();

foreach (var sql in new[] { "notify offers, 'cab 12'", "select pg_notify('offers', 'cab 12')", "select 1" })
{
    var id = Guid.NewGuid();
    await using (var session = store.LightweightSession()) await SaveAsync(session, id, new Started(), null);

    await using var second = store.LightweightSession();
    await SaveAsync(second, id, new Offered(1), sql);
    await using var query = store.QuerySession();
    Console.WriteLine($"  the stream now has {(await query.Events.FetchStreamAsync(id)).Count} of 2 events");
}

static async Task SaveAsync(IDocumentSession session, Guid id, object @event, string? sql)
{
    // As Wolverine's aggregate handlers do it
    var stream = await session.Events.FetchForWriting<Cab>(id);
    if (sql != null) session.QueueSqlCommand(sql);
    stream.AppendOne(@event);
    try
    {
        await session.SaveChangesAsync();
        if (sql != null) Console.WriteLine($"{sql}: saved");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{sql}: {e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
    }
}

public record Started;

public record Offered(int No);

public class Cab
{
    public Guid Id { get; set; }
    public int Last { get; set; }

    public void Apply(Started e)
    {
    }

    public void Apply(Offered e) => Last = e.No;
}
