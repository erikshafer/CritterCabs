using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// Which connections LeaderWatch ends. That a leader which hangs then loses its cabs is held by the tests of the whole company,
/// where Wolverine names the connection.
/// </summary>
[ClassDataSource<FleetHost>(Shared = SharedType.PerTestSession)]
public class SilentLeader(FleetHost fleet)
{
    private const string Name = "wolverine-advisory-lock:a-spec";
    private readonly string _database = fleet.Host.Services.GetRequiredService<IConfiguration>().GetConnectionString("Fleet")!;

    [Test]
    public async Task Only_a_leader_that_is_silent_for_5_seconds_loses_its_lock()
    {
        await using var silent = await ConnectAsync(Name, holdsALock: true);
        await using var well = await ConnectAsync(Name, holdsALock: true);
        await using var another = await ConnectAsync("something-else", holdsALock: true);
        await using var withNoLock = await ConnectAsync(Name, holdsALock: false);
        await using var busy = await ConnectAsync(Name, holdsALock: true);
        var answer = RunAsync(busy, "select pg_sleep(10)");
        var clock = Stopwatch.StartNew();

        // One that is well speaks every second
        while (clock.Elapsed < TimeSpan.FromSeconds(15) && await IsOpenAsync(silent))
        {
            await RunAsync(well, "select 1");
            await Task.Delay(TimeSpan.FromSeconds(0.5));
        }

        await Assert.That(clock.Elapsed).IsBetween(TimeSpan.FromSeconds(4.5), TimeSpan.FromSeconds(14));
        await Assert.That(await IsOpenAsync(silent)).IsFalse();
        await Assert.That(await IsOpenAsync(well)).IsTrue();

        // The others have been silent for as long, and one of them still waits for an answer. A second look ends none of them
        await answer;
        await Assert.That(await IsOpenAsync(another)).IsTrue();
        await Assert.That(await IsOpenAsync(withNoLock)).IsTrue();
    }

    private async Task<NpgsqlConnection> ConnectAsync(string name, bool holdsALock)
    {
        var connection = new NpgsqlConnection(new NpgsqlConnectionStringBuilder(_database) { ApplicationName = name, Pooling = false }.ToString());
        await connection.OpenAsync();
        if (holdsALock) await RunAsync(connection, $"select pg_advisory_lock({Random.Shared.NextInt64()})");
        return connection;
    }

    /// <summary>Asked over a connection of its own, or the question would break the silence</summary>
    private async Task<bool> IsOpenAsync(NpgsqlConnection connection)
    {
        await using var asking = new NpgsqlConnection(_database);
        await asking.OpenAsync();
        return await RunAsync(asking, $"select count(*) from pg_stat_activity where pid = {connection.ProcessID}") is 1L;
    }

    private static async Task<object?> RunAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }
}
