using Npgsql;
using Wolverine;

namespace Spike10.Fleet;

// Does what src/CritterCabs.Fleet/Features/CabShift/LeaderWatch.cs does
public class LeaderWatch(Settings settings, WolverineOptions wolverine) : BackgroundService
{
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
                await using var connection = new NpgsqlConnection(settings.Connection);
                await connection.OpenAsync(stop);
                await using var command = new NpgsqlCommand(EndASilentLeader, connection);
                command.Parameters.AddWithValue("silence", wolverine.Durability.StaleNodeTimeout);
                if (await command.ExecuteScalarAsync(stop) is > 0L) Out.Tell("WATCH ended a silent leader's lock");
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                Out.Tell($"WATCH failed {e.GetType().Name}");
            }
            await Task.Delay(TimeSpan.FromSeconds(1), stop);
        }
    }
}
