using System.Collections.Concurrent;
using System.Net;
using Alba;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabShift;
using Grpc.Core;
using Grpc.Core.Interceptors;
using JasperFx.CommandLine;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Testcontainers.PostgreSql;
using TUnit.Core.Interfaces;
using Wolverine;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// Dispatch and Fleet as they run, each with a database of its own. Fleet listens on a real port, since an outage and a
/// deadline look different in memory. Dispatch starts after it, so Fleet's calls find Dispatch in memory. All tests here share
/// the two.
/// </summary>
public class BothServices : IAsyncInitializer, IAsyncDisposable
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:19.0").Build();
    private readonly FleetOnAPort _fleet;
    private IAlbaHost? _dispatch;

    public BothServices() => _fleet = new(() => _dispatch!.GetTestServer().CreateHandler());

    public IHost Dispatch => _dispatch!;
    public IHost Fleet => _fleet.Host!;

    /// <summary>The correlation id of each call that came to Fleet, in order</summary>
    public ConcurrentQueue<string> CorrelationIds => _fleet.CorrelationIds;

    /// <summary>What a cab's terminal calls</summary>
    public HttpClient Terminal() => new()
    {
        BaseAddress = _fleet.Address,
        DefaultRequestVersion = HttpVersion.Version20, // The port speaks nothing else, since it takes gRPC
        DefaultVersionPolicy = HttpVersionPolicy.RequestVersionExact
    };

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        JasperFxEnvironment.AutoStartHost = true; // As Alba does, so that Fleet's commands start it

        _fleet.Database = await DatabaseAsync("fleet");
        await Task.Run(_fleet.StartServer);

        var database = await DatabaseAsync("dispatch");
        _dispatch = await AlbaHost.For<Ride>(builder => builder
            .UseSetting("ConnectionStrings:Dispatch", database)
            .UseSetting("Services:Fleet", $"{_fleet.Address}")
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services => services.RunWolverineInSoloMode()));
    }

    public async ValueTask DisposeAsync()
    {
        if (_dispatch is not null) await _dispatch.DisposeAsync();
        await _fleet.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    private async Task<string> DatabaseAsync(string name)
    {
        await _postgres.ExecScriptAsync($"create database {name}");
        return new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = name }.ToString();
    }

    private class FleetOnAPort : WebApplicationFactory<Cab>
    {
        private readonly Func<HttpMessageHandler> _toDispatch;

        public FleetOnAPort(Func<HttpMessageHandler> toDispatch)
        {
            _toDispatch = toDispatch;
            UseKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0, port => port.Protocols = HttpProtocols.Http2));
        }

        public string? Database { get; set; }
        public IHost? Host { get; private set; }
        public Uri Address => new(Host!.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single());
        public ConcurrentQueue<string> CorrelationIds { get; } = [];

        protected override void ConfigureWebHost(IWebHostBuilder builder) => builder
            .UseSetting("ConnectionStrings:Fleet", Database)
            .UseSetting("Services:Dispatch", "http://dispatch")
            .ConfigureLogging(logging => logging.ClearProviders())
            .ConfigureServices(services =>
            {
                services.RunWolverineInSoloMode();
                services.AddHttpClient(typeof(DispatchCalls.DispatchCallsClient).FullName!).ConfigurePrimaryHttpMessageHandler(_toDispatch);
                services.AddSingleton(new NotesCorrelationIds(CorrelationIds));
                services.AddGrpc(grpc => grpc.Interceptors.Add<NotesCorrelationIds>());
            });

        protected override IHost CreateHost(IHostBuilder builder) => Host = base.CreateHost(builder);
    }

    private class NotesCorrelationIds(ConcurrentQueue<string> ids) : Interceptor
    {
        public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> next)
        {
            ids.Enqueue(context.RequestHeaders.GetValue("correlation-id") ?? "none");
            return next(request, context);
        }
    }
}
