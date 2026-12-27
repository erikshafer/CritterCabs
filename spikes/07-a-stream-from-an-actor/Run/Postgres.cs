using Docker.DotNet.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Spike07.Run;

// A PostgreSQL of this program's own. Its port is fixed, since one that Docker picks is another after a stop and a start,
// and it is open on 127.0.0.1 only, where Testcontainers by itself would open it on every address
public sealed class Postgres : IAsyncDisposable
{
    private readonly PostgreSqlContainer _container;

    // 127.0.0.1 and not "localhost", which on Windows is tried as ::1 first
    public string Connection { get; }

    private Postgres(PostgreSqlContainer container, int port)
    {
        _container = container;
        Connection = new NpgsqlConnectionStringBuilder { Host = "127.0.0.1", Port = port, Database = "postgres", Username = "postgres", Password = "postgres" }.ConnectionString;
    }

    public static async Task<Postgres> StartAsync()
    {
        var port = Child.FreePort();
        var container = new PostgreSqlBuilder("postgres:19.0").WithLogger(NullLogger.Instance)
            .WithDatabase("postgres").WithUsername("postgres").WithPassword("postgres")
            .WithPortBinding(port, PostgreSqlBuilder.PostgreSqlPort)
            .WithCreateParameterModifier(x =>
            {
                foreach (var binding in x.HostConfig!.PortBindings.Values.SelectMany(y => y)) binding.HostIP = "127.0.0.1";
            })
            .WithCommand("-c", "max_connections=1000").Build();
        await container.StartAsync();
        return new Postgres(container, port);
    }

    public Task StopAsync() => _container.StopAsync();

    public Task StartAgainAsync() => _container.StartAsync();

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}
