using Alba;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// Dispatch as it runs, on a PostgreSQL of its own, with the clock that the specs move. All specs share one.
/// </summary>
public class DispatchHost : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private IAlbaHost? _host;

    public IAlbaHost Host => _host!;

    /// <summary>Stands in for Fleet, which has specs of its own</summary>
    public FakeFleet Fleet { get; } = new();

    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
    public NextSave NextSave { get; } = new();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Dispatch", _postgres.GetConnectionString())
            .UseSetting("Services:Fleet", "http://fleet")
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode();
                services.ShareClock();
                services.AddSingleton<FleetCalls.FleetCallsClient>(Fleet);
                services.ConfigureMarten(marten => marten.Listeners.Add(NextSave));
            }));
    }

    public async ValueTask DisposeAsync()
    {
        if (_host is not null) await _host.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}

/// <summary>
/// Lets a save of Marten's fail, as it does when PostgreSQL stops.
/// </summary>
public class NextSave : DocumentSessionListenerBase
{
    /// <summary>What the next save fails with. None, unless a test says so</summary>
    public Exception? Fails { get; set; }

    public override Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
    {
        var failure = Fails;
        Fails = null;
        return failure is null ? Task.CompletedTask : Task.FromException(failure);
    }
}
