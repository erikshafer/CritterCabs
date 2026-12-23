using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Alba;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine.Grpc.Client;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace Spike04.Specs;

public class Database : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder("postgres:19.0").WithCommand("-c", "max_connections=1000").Build();

    // A trace id crosses only where someone listens, as a service's telemetry would
    private readonly ActivityListener _listener = new()
    {
        ShouldListenTo = _ => true,
        Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData
    };

    // A database for each pair. In one database every host's setup of its tables waits for the same advisory lock, whatever
    // its schemas, so pairs that start at once would start one after another
    public async Task<string> ForPairAsync(int number)
    {
        await using var connection = new NpgsqlConnection(_postgres.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"create database pair{number}", connection);
        await command.ExecuteNonQueryAsync();
        return new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = $"pair{number}" }.ToString();
    }

    public Task InitializeAsync()
    {
        ActivitySource.AddActivityListener(_listener);
        return _postgres.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _postgres.DisposeAsync();
        _listener.Dispose();
    }
}

// The two services, started for one spec. What the shapes share is only where a service keeps its data
public abstract class Pair : IAsyncInitializer, IAsyncDisposable
{
    private static readonly ConcurrentDictionary<string, bool> Seen = [];
    private static int _pairs, _starting;
    private readonly int _number = Interlocked.Increment(ref _pairs);
    private IHost? _caller, _other;
    private string? _connection;
    private readonly List<string> _stops = [];
    private bool _callerIsUp, _otherIsUp, _isFirst;

    [ClassDataSource<Database>(Shared = SharedType.PerTestSession)]
    public required Database Database { get; init; }

    public abstract string Shape { get; }
    public IHost Caller => _caller!;

    // Once it is stopped, the stopped host, until another is started
    public IHost Other => _other!;
    public bool OtherIsUp => _otherIsUp;
    public string Started { get; private set; } = "";

    protected virtual bool OtherFirst => false;

    protected abstract Task<IHost> StartCallerAsync();
    protected abstract Task<IHost> StartOtherAsync();
    protected abstract Task DisposeAsync(IHost host);

    protected void Configure(IWebHostBuilder builder, string service)
    {
        builder.UseSetting("Schema", service);
        builder.UseSetting("ConnectionStrings:postgres", _connection);
        builder.ConfigureLogging(x => x.ClearProviders());
    }

    public async Task InitializeAsync()
    {
        _isFirst = Seen.TryAdd(Shape, true);
        var atOnce = Interlocked.Increment(ref _starting);
        _connection = await Database.ForPairAsync(_number);
        var clock = Stopwatch.StartNew();
        if (OtherFirst) await StartAnOtherAsync();
        _caller = await StartCallerAsync();
        _callerIsUp = true;
        if (!OtherFirst) await StartAnOtherAsync();
        Started = $"started in {clock.ElapsedMilliseconds} ms as pair {_number} of the run, {Math.Max(atOnce, _starting) - 1} others starting";
        Interlocked.Decrement(ref _starting);
    }

    public async Task StartAnOtherAsync() => (_other, _otherIsUp) = (await StartOtherAsync(), true);

    public Task<string> StopCallerAsync() => StopAsync("caller", Caller, ref _callerIsUp);

    public Task<string> StopOtherAsync() => StopAsync("other service", Other, ref _otherIsUp);

    // Says how long the stop took. It is a hang after 40 seconds, since a host gives itself 30
    private Task<string> StopAsync(string name, IHost host, ref bool isUp)
    {
        if (!isUp) return Task.FromResult("");
        isUp = false;
        return TimeAsync();

        async Task<string> TimeAsync()
        {
            var clock = Stopwatch.StartNew();
            var how = "stopped";
            try
            {
                await DisposeAsync(host).WaitAsync(TimeSpan.FromSeconds(40));
            }
            catch (Exception e)
            {
                how = $"threw {e.GetType().Name}";
            }

            _stops.Add($"{name} {how} in {clock.ElapsedMilliseconds} ms");
            return _stops[^1];
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopCallerAsync();
        await StopOtherAsync();
        if (_isFirst) PairSpec.Line(7, $"{Shape}, first pair of this shape", "1", $"{Started}; {string.Join(", then ", _stops)}");
        GC.SuppressFinalize(this);
    }
}

// Shape A. Each client's channel gets the other host's test server as its handler, looked up on the client's first call
public class InMemory : Pair
{
    public override string Shape => "A";

    protected override async Task<IHost> StartCallerAsync() => await AlbaHost.For<Cab>(x =>
    {
        Configure(x, "caller");
        CallsBy<IRideCalls>(x, ToOther);
    });

    protected override async Task<IHost> StartOtherAsync() => await AlbaHost.For<Ride>(x =>
    {
        Configure(x, "other");
        CallsBy<ICabCalls>(x, () => ((IAlbaHost)Caller).Server.CreateHandler());
    });

    protected virtual HttpMessageHandler ToOther() => ((IAlbaHost)Other).Server.CreateHandler();

    private static void CallsBy<TContract>(IWebHostBuilder builder, Func<HttpMessageHandler> handler) =>
        builder.ConfigureServices(services => services.Configure<WolverineGrpcCodeFirstClientOptions>(typeof(TContract).FullName!,
            o => o.ChannelConfigurations.Add(channel => channel.HttpHandler = handler())));

    protected override async Task DisposeAsync(IHost host) => await ((IAlbaHost)host).DisposeAsync();
}

public class InMemoryOtherFirst : InMemory
{
    public override string Shape => "A, other service started first";
    protected override bool OtherFirst => true;
}

// Measure 4's changes to shape A. The first looks the other service's host up again on every call
public class InMemoryLookedUp : InMemory
{
    public override string Shape => "A, host looked up on each call";

    protected override HttpMessageHandler ToOther() => new Lookup(this);

    protected virtual void BeforeACall()
    {
    }

    private class Lookup(InMemoryLookedUp pair) : HttpMessageHandler
    {
        private readonly ConcurrentDictionary<IHost, HttpMessageInvoker> _invokers = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            pair.BeforeACall();
            return _invokers.GetOrAdd(pair.Other, x => new(((IAlbaHost)x).Server.CreateHandler())).SendAsync(request, token);
        }
    }
}

// The second also refuses while the other service is stopped, as a closed port does
public class InMemoryRefusing : InMemoryLookedUp
{
    public override string Shape => "A, host looked up on each call, refusing while it is down";

    protected override void BeforeACall()
    {
        if (!OtherIsUp) throw new HttpRequestException(HttpRequestError.ConnectionError, "The other service is stopped", new SocketException((int)SocketError.ConnectionRefused));
    }
}

// Shape B. Kestrel on ports the system picks, HTTP/2 without TLS. Each service is told the other's address by its configuration
public class Connected : Pair
{
    private readonly Dictionary<IHost, IAsyncDisposable> _factories = [];
    private int _otherPort;

    public override string Shape => "B";
    protected virtual HttpProtocols Protocols => HttpProtocols.Http2;

    protected override async Task<IHost> StartCallerAsync()
    {
        var host = await StartAsync<Cab>("caller", 0);
        if (OtherIsUp) Introduce(host, Other);
        return host;
    }

    protected override async Task<IHost> StartOtherAsync()
    {
        // A service that comes back has the address it had
        var host = await StartAsync<Ride>("other", _otherPort);
        _otherPort = AddressOf(host).Port;
        if (Caller is { } caller) Introduce(caller, host);
        return host;
    }

    private static void Introduce(IHost caller, IHost other)
    {
        caller.Services.GetRequiredService<IConfiguration>()["Services:Other"] = AddressOf(other).ToString();
        other.Services.GetRequiredService<IConfiguration>()["Services:Caller"] = AddressOf(caller).ToString();
    }

    private static Uri AddressOf(IHost host) =>
        new(host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());

    private async Task<IHost> StartAsync<T>(string service, int port) where T : class
    {
        JasperFxEnvironment.AutoStartHost = true; // as Alba does
        var factory = new KestrelFactory<T>(x => Configure(x, service), port, Protocols);

        // Without the spec's async context, as Alba starts a host
        Task starting;
        using (ExecutionContext.SuppressFlow()) starting = Task.Run(factory.StartServer);
        await starting;
        lock (_factories) _factories[factory.Host!] = factory;
        return factory.Host!;
    }

    protected override async Task DisposeAsync(IHost host)
    {
        await host.StopAsync();
        await _factories[host].DisposeAsync();
    }

    private class KestrelFactory<T> : WebApplicationFactory<T> where T : class
    {
        private readonly Action<IWebHostBuilder> _configure;

        public KestrelFactory(Action<IWebHostBuilder> configure, int port, HttpProtocols protocols)
        {
            _configure = configure;
            UseKestrel(x => x.Listen(IPAddress.Loopback, port, listen => listen.Protocols = protocols));
        }

        public IHost? Host { get; private set; }

        protected override void ConfigureWebHost(IWebHostBuilder builder) => _configure(builder);

        protected override IHost CreateHost(IHostBuilder builder) => Host = base.CreateHost(builder);
    }
}

public class ConnectedOtherFirst : Connected
{
    public override string Shape => "B, other service started first";
    protected override bool OtherFirst => true;
}

// What the services would run on if nobody configured Kestrel. Without TLS it then speaks HTTP/1.1 only
public class ConnectedByDefault : Connected
{
    public override string Shape => "B, Kestrel's default protocols";
    protected override HttpProtocols Protocols => HttpProtocols.Http1AndHttp2;
}
