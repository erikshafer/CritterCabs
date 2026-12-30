using Npgsql;
using Wolverine;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// Frees the cabs of a copy of Fleet that hangs, when it is the leader. Only the leader hands out the cabs, and it is the leader for
/// as long as it holds a lock in PostgreSQL. A process that stands still keeps its connection open, and with it the lock, so nobody
/// else could hand out its cabs. A leader that is well speaks on that connection every second. So each copy looks every second, and
/// ends the connection once it has been silent for as long as makes a copy count as dead. The other copy then becomes the leader.
/// <para>
/// This goes once Wolverine does it by itself. It knows the connection only by the name that Wolverine gives it.
/// </para>
/// </summary>
public class LeaderWatch(IConfiguration configuration, WolverineOptions wolverine, ILogger<LeaderWatch> log) : BackgroundService
{
    // Dispatch and the console have such locks too, each in its own database
    private const string EndASilentLeader = """
        select count(pg_terminate_backend(pid)) from pg_stat_activity
        where datname = current_database() and application_name like 'wolverine-advisory-lock:%'
          and state = 'idle' and state_change < clock_timestamp() - @silence
          and pid in (select pid from pg_locks where locktype = 'advisory' and granted)
        """;

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NpgsqlConnection(configuration.GetConnectionString("Fleet"));
                await connection.OpenAsync(stop);
                await using var command = new NpgsqlCommand(EndASilentLeader, connection);
                command.Parameters.AddWithValue("silence", wolverine.Durability.StaleNodeTimeout);
                if (await command.ExecuteScalarAsync(stop) is > 0L) log.LogWarning("The copy of Fleet that hands out the cabs was silent for too long, and has lost its lock");
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogWarning("Fleet can't see whether the copy that hands out the cabs is well, and tries again in a second: {Reason}", e.Message);
            }
            await Task.Delay(TimeSpan.FromSeconds(1), stop);
        }
    }
}
