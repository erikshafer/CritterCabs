using Alba;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Grpc.Core;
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

    /// <summary>Stands in for Dispatch, which has specs of its own</summary>
    public FakeDispatch Dispatch { get; } = new();

    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
    public NextSave NextSave { get; } = new();

    /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
    public FleetCalls.FleetCallsClient Calls() => new(Channel());

    /// <summary>The stream that a cab's terminal opens</summary>
    public ScreenStream Watch(string cabId) => new(new TerminalCalls.TerminalCallsClient(Channel()).WatchScreen(new ScreenWanted { CabId = cabId }));

    /// <summary>What a driver does, sent from the cab's terminal</summary>
    public async Task<DriverAnswer> SendAsync(Google.Protobuf.IMessage command)
    {
        var terminal = new TerminalCalls.TerminalCallsClient(Channel());
        return await (command switch
        {
            ShiftStart start => terminal.StartShiftAsync(start),
            ShiftEnd end => terminal.EndShiftAsync(end),
            CabPosition position => terminal.EnterZoneAsync(position),
            DriverYes yes => terminal.AcceptOfferAsync(yes),
            DriverNo no => terminal.DeclineOfferAsync(no),
            DriverPickUp pickUp => terminal.PickUpCustomerAsync(pickUp),
            DriverDropOff dropOff => terminal.DropOffCustomerAsync(dropOff),
            _ => throw new ArgumentOutOfRangeException(nameof(command))
        });
    }

    private GrpcChannel Channel() => GrpcChannel.ForAddress("http://fleet", new() { HttpHandler = Host.GetTestServer().CreateHandler() });

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _host = await AlbaHost.For<Program>(builder => builder
            .UseSetting("ConnectionStrings:Fleet", _postgres.GetConnectionString())
            .UseSetting("Services:Dispatch", "http://dispatch")
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode(); // One node, which owns every slot from the start
                services.ShareClock();
                services.AddSingleton<DispatchCalls.DispatchCallsClient>(Dispatch);
                services.ConfigureMarten(marten => marten.Listeners.Add(NextSave));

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

/// <summary>
/// Lets a save of Marten's fail, as it does when PostgreSQL stops.
/// </summary>
public class NextSave : DocumentSessionListenerBase
{
    /// <summary>What the next save fails with. None, unless a test says so</summary>
    public Exception? Fails { get; set; }

    /// <summary>How many saves fail after that one</summary>
    public int More { get; set; }

    public override Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
    {
        var failure = Fails;
        if (failure is null || More-- <= 0) (Fails, More) = (null, 0);
        return failure is null ? Task.CompletedTask : Task.FromException(failure);
    }
}

/// <summary>
/// What one terminal gets from Fleet, screen by screen.
/// </summary>
public sealed class ScreenStream(AsyncServerStreamingCall<ScreenShown> call) : IDisposable
{
    private Task<bool>? _next;

    /// <summary>The next screen, or null when none comes in time. Then the next call waits on</summary>
    public async Task<ScreenShown?> NextAsync(TimeSpan patience)
    {
        _next ??= call.ResponseStream.MoveNext(CancellationToken.None);
        if (await Task.WhenAny(_next, Task.Delay(patience)) != _next) return null;

        var came = await _next;
        _next = null;
        return came ? call.ResponseStream.Current : throw new InvalidOperationException("The stream has ended");
    }

    public void Dispose() => call.Dispose();
}
