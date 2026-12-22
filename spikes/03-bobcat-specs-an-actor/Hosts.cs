using Bobcat.Runtime;
using JasperFx.Resources;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;
using Wolverine.Marten;
using Wolverine.Postgresql;

namespace Spike03;

public class Database : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("postgres:19.0").WithCommand("-c", "max_connections=500").Build();

    public string Connection => _postgres.GetConnectionString();

    public Task InitializeAsync() => _postgres.StartAsync();

    public ValueTask DisposeAsync() => _postgres.DisposeAsync();
}

// Shape B's clock. A tracked session, or a spec, moves it with Advance
public class CabClock : TimeProvider
{
    private long _ticks = DateTimeOffset.UtcNow.UtcTicks;

    public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref _ticks), TimeSpan.Zero);

    public void Advance(TimeSpan by) => Interlocked.Add(ref _ticks, by.Ticks);
}

public abstract class CabHost : IAsyncInitializer, IAsyncDisposable
{
    private static int _hosts;
    private IHost? _host;

    public string Schema { get; } = "cabs" + Interlocked.Increment(ref _hosts);

    [ClassDataSource<Database>(Shared = SharedType.PerTestSession)]
    public required Database Database { get; init; }

    public IHost Host => _host!;

    protected abstract void AddClock(IServiceCollection services);

    public async Task InitializeAsync()
    {
        _host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder().UseEnvironment("Development")
            .ConfigureLogging(x => x.ClearProviders())
            .UseWolverine(opts =>
            {
                opts.ApplicationAssembly = typeof(CabHost).Assembly;
                opts.Durability.Mode = DurabilityMode.Solo; // one node
                opts.Discovery.DisableConventionalDiscovery().IncludeType<Cab>().IncludeType<ReportingCab>()
                    .IncludeType(typeof(TellDispatchHandler));
                AddClock(opts.Services);
                opts.Services.AddMarten(m =>
                {
                    m.Connection(Database.Connection);
                    m.DatabaseSchemaName = Schema;
                    m.DisableNpgsqlLogging = true;
                }).IntegrateWithWolverine(x =>
                {
                    x.MessageStorageSchemaName = Schema;
                    x.TransportSchemaName = Schema + "_queues";
                });
                opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues(Schema, 4)));
                opts.Services.AddResourceSetupOnStartup();
                opts.Policies.UseDurableLocalQueues();
            }).Build();
        await _host.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is null) return;
        await _host.StopAsync();
        _host.Dispose();
    }
}

public class SharedClockHost : CabHost
{
    protected override void AddClock(IServiceCollection services) => services.ShareClock();
}

public class OwnClockHost : CabHost
{
    public CabClock Clock { get; } = new();

    protected override void AddClock(IServiceCollection services) => services.AddSingleton<TimeProvider>(Clock);
}
