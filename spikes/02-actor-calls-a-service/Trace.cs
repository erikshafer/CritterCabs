using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Npgsql;

namespace Spike02;

public record Step(Guid Cab, int No, string What, DateTime At);

// What each host did and when, kept in a table of its own so that it outlives a killed process
public static class Trace
{
    private static readonly ConcurrentDictionary<string, bool> Seen = new();
    private static NpgsqlDataSource _source = null!;

    // Where this process stops and waits to be killed, or null
    public static string? HoldAt { get; set; }

    public static async Task UseAsync(string connection, bool create)
    {
        _source = NpgsqlDataSource.Create(connection);
        if (create) await QueryAsync("create table trace (id bigserial primary key, at timestamptz default clock_timestamp(), cab uuid, no int, what text)", Guid.Empty, _ => 0);
    }

    public static bool FirstTime(string what) => Seen.TryAdd(what, true);

    public static async Task AddAsync(Guid cab, int no, string what)
    {
        await using var command = _source.CreateCommand("insert into trace (cab, no, what) values ($1, $2, $3)");
        command.Parameters.AddWithValue(cab);
        command.Parameters.AddWithValue(no);
        command.Parameters.AddWithValue(what);
        await command.ExecuteNonQueryAsync();
    }

    // Says that it has got here, and in a process that is to be killed here, waits for that
    public static async Task HoldAsync(Guid cab, int no, string what)
    {
        await AddAsync(cab, no, what);
        if (HoldAt == what) await Task.Delay(Timeout.Infinite);
    }

    public static Task<List<Step>> OfAsync(Guid cab) =>
        QueryAsync("select no, what, at from trace where cab = $1 order by id", cab, r => new Step(cab, r.GetInt32(0), r.GetString(1), r.GetDateTime(2)));

    public static async Task<List<T>> QueryAsync<T>(string sql, Guid cab, Func<NpgsqlDataReader, T> read)
    {
        await using var command = _source.CreateCommand(sql);
        if (sql.Contains("$1")) command.Parameters.AddWithValue(cab);
        List<T> rows = [];
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) rows.Add(read(reader));
        return rows;
    }
}

public static class Net
{
    // Not localhost, which is two addresses. Windows tries a closed port here for 2 seconds before it gives up, and would
    // try both for 4, which hides a short outage
    public const string Here = "127.0.0.1";

    private static readonly ConcurrentDictionary<int, bool> Given = new();

    public static int FreePort()
    {
        while (true)
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            if (Given.TryAdd(port, true)) return port;
        }
    }

    public static void Quiet(ILoggingBuilder logging)
    {
        logging.ClearProviders();
        if (Environment.GetEnvironmentVariable("SPIKE_LOG") != null) logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace).SetMinimumLevel(LogLevel.Warning);
    }
}
