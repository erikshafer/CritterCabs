using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Alba;
using Grpc.Net.ClientFactory;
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
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace Spike06.Specs;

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
    private static int _pairs;
    private readonly int _number = Interlocked.Increment(ref _pairs);
    private IHost? _caller, _other;
    private string? _connection;
    private bool _callerIsUp, _otherIsUp;

    [ClassDataSource<Database>(Shared = SharedType.PerTestSession)]
    public required Database Database { get; init; }

    public abstract string Shape { get; }
    public IHost Caller => _caller!;

    // Once it is stopped, the stopped host, until another is started
    public IHost Other => _other!;
    public bool OtherIsUp => _otherIsUp;
    public string Connection => _connection!;
    public virtual Uri CallerAddress => throw new NotSupportedException("In memory a service has no address");

    protected virtual bool OtherFirst => false;

    protected abstract Task<IHost> StartCallerAsync();
    protected abstract Task<IHost> StartOtherAsync();
    protected abstract Task DisposeAsync(IHost host);

    // What a measure adds to a service, apart from its shape
    protected virtual void AlsoConfigure(IServiceCollection services)
    {
    }

    protected void Configure(IWebHostBuilder builder, string service)
    {
        builder.UseSetting("Schema", service);
        builder.UseSetting("ConnectionStrings:postgres", _connection);
        builder.ConfigureLogging(x => x.ClearProviders());
        builder.ConfigureServices(AlsoConfigure);
    }

    public async Task InitializeAsync()
    {
        _connection = await Database.ForPairAsync(_number);
        if (OtherFirst) await StartAnOtherAsync();
        _caller = await StartCallerAsync();
        _callerIsUp = true;
        if (!OtherFirst) await StartAnOtherAsync();
    }

    public async Task StartAnOtherAsync() => (_other, _otherIsUp) = (await StartOtherAsync(), true);

    public Task StopOtherAsync() => StopAsync(Other, ref _otherIsUp);

    // It is a hang after 40 seconds, since a host gives itself 30
    private Task StopAsync(IHost host, ref bool isUp)
    {
        if (!isUp) return Task.CompletedTask;
        isUp = false;
        return DisposeAsync(host).WaitAsync(TimeSpan.FromSeconds(40));
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync(Caller, ref _callerIsUp);
        await StopOtherAsync();
        GC.SuppressFinalize(this);
    }
}

// In memory. Each client's channel gets the other host's test server as its handler, looked up on the client's first call
public class InMemory : Pair
{
    public override string Shape => "In memory";

    protected override async Task<IHost> StartCallerAsync() => await AlbaHost.For<Cab>(x =>
    {
        Configure(x, "caller");
        CallsBy<RideCalls.RideCallsClient>(x, ToOther);
    });

    protected override async Task<IHost> StartOtherAsync() => await AlbaHost.For<Ride>(x =>
    {
        Configure(x, "other");
        CallsBy<CabCalls.CabCallsClient>(x, () => ((IAlbaHost)Caller).Server.CreateHandler());
    });

    protected virtual HttpMessageHandler ToOther() => ((IAlbaHost)Other).Server.CreateHandler();

    // The channel's handler, as the client's own ConfigureChannel would set it
    protected virtual void CallsBy<TClient>(IWebHostBuilder builder, Func<HttpMessageHandler> handler) where TClient : class =>
        builder.ConfigureServices(services => services.Configure<GrpcClientFactoryOptions>(typeof(TClient).FullName!,
            o => o.ChannelOptionsActions.Add(channel => channel.HttpHandler = handler())));

    protected override async Task DisposeAsync(IHost host) => await ((IAlbaHost)host).DisposeAsync();
}

public class InMemoryOtherFirst : InMemory
{
    public override string Shape => "In memory, other service started first";
    protected override bool OtherFirst => true;
}

// Measure 6's second way: the primary handler of the client's named HTTP client
public class InMemoryByHttpClient : InMemory
{
    public override string Shape => "In memory, by the primary handler";

    protected override void CallsBy<TClient>(IWebHostBuilder builder, Func<HttpMessageHandler> handler) =>
        builder.ConfigureServices(services => services.AddHttpClient(typeof(TClient).FullName!).ConfigurePrimaryHttpMessageHandler(handler));
}

public class InMemoryByHttpClientOtherFirst : InMemoryByHttpClient
{
    public override string Shape => "In memory, by the primary handler, other service started first";
    protected override bool OtherFirst => true;
}

// Spike 4's measure 4, and its changes to the shape. The first looks the other service's host up again on every call
public class InMemoryLookedUp : InMemory
{
    public override string Shape => "In memory, host looked up on each call";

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
    public override string Shape => "In memory, host looked up on each call, refusing while it is down";

    protected override void BeforeACall()
    {
        if (!OtherIsUp) throw new HttpRequestException(HttpRequestError.ConnectionError, "The other service is stopped", new SocketException((int)SocketError.ConnectionRefused));
    }
}

// Connected. Kestrel on ports the system picks, HTTP/2 without TLS. Each service is told the other's address by its configuration
public class Connected : Pair
{
    private readonly Dictionary<IHost, IAsyncDisposable> _factories = [];
    private int _otherPort;

    public override string Shape => "Connected";
    protected virtual HttpProtocols Protocols => HttpProtocols.Http2;
    public override Uri CallerAddress => AddressOf(Caller);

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
    public override string Shape => "Connected, other service started first";
    protected override bool OtherFirst => true;
}

// What the services would run on if nobody configured Kestrel. Without TLS it then speaks HTTP/1.1 only
public class ConnectedByDefault : Connected
{
    public override string Shape => "Connected, Kestrel's default protocols";
    protected override HttpProtocols Protocols => HttpProtocols.Http1AndHttp2;
}
