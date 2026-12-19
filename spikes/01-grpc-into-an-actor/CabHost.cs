using JasperFx.Resources;
using Marten;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProtoBuf.Grpc.Server;
using Wolverine;
using Wolverine.Grpc;
using Wolverine.Marten;
using Wolverine.Postgresql;

namespace Spike01;

public static class CabHost
{
    // Setting up the tables writes their SQL to the console, which would bury the measurements
    public static async Task StartQuietlyAsync(this WebApplication app)
    {
        var console = Console.Out;
        Console.SetOut(TextWriter.Null);
        try
        {
            await app.StartAsync();
        }
        finally
        {
            Console.SetOut(console);
        }
    }

    public static WebApplication Build(string connection, string schema, int port)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Development", ApplicationName = typeof(CabHost).Assembly.GetName().Name
        });
        if (Environment.GetEnvironmentVariable("SPIKE_LOG") == null) builder.Logging.ClearProviders();
        else builder.Logging.SetMinimumLevel(LogLevel.Warning);
        builder.WebHost.ConfigureKestrel(k => k.ListenLocalhost(port, o => o.Protocols = HttpProtocols.Http2));

        builder.Host.UseWolverine(opts =>
        {
            opts.ApplicationAssembly = typeof(CabHost).Assembly;
            opts.Durability.Mode = DurabilityMode.Solo; // one node
            opts.Services.AddMarten(m =>
            {
                m.Connection(connection);
                m.DatabaseSchemaName = schema;
                m.DisableNpgsqlLogging = true;
            }).IntegrateWithWolverine(x =>
            {
                x.MessageStorageSchemaName = schema;
                x.TransportSchemaName = schema + "_queues";
            });
            opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues("cabs", 4)));
            opts.Services.AddResourceSetupOnStartup();
        });

        builder.Services.AddCodeFirstGrpc();
        builder.Services.AddWolverineGrpc(grpc =>
        {
            grpc.IncludeCodeFirstContract<IForwardCalls>();
            grpc.IncludeCodeFirstContract<IHandOverCalls>();
        });

        var app = builder.Build();
        app.UseRouting();
        app.MapWolverineGrpcServices();
        return app;
    }
}
