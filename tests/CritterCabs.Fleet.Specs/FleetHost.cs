using Alba;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Grpc.Net.Client;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Fleet as it runs, on a PostgreSQL of its own, with the clock that the specs move. All specs share one.
/// </summary>
public class FleetHost : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private IAlbaHost? _host;

    public IAlbaHost Host => _host!;

    /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
    public FleetCalls.FleetCallsClient Calls() => new(GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() }));

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Fleet", _postgres.GetConnectionString())
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode(); // One node, which owns every slot from the start
                services.ShareClock();

                // Marten has a clock of its own for the time at which it records an event
                services.ConfigureMarten((provider, marten) => marten.Events.TimeProvider = provider.GetRequiredService<TimeProvider>());
            }));
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null) await _host.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
