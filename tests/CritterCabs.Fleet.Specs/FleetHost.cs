using Alba;
using Bobcat.Runtime;
using Microsoft.AspNetCore.Hosting;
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
            }));
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null) await _host.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
