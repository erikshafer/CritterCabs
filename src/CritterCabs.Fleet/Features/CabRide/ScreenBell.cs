using System.Collections.Concurrent;
using System.Threading.Channels;
using Marten;
using Npgsql;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Rings when a cab's screen has changed, for the open streams in this copy of Fleet. The change can be saved by the other copy,
/// so it is PostgreSQL that passes the ring on, to whoever listens at that moment.
/// </summary>
public class ScreenBell(IConfiguration configuration, ILogger<ScreenBell> log) : BackgroundService
{
    private readonly ConcurrentDictionary<Ear, Guid> _ears = [];

    /// <summary>
    /// Rings once these changes are saved, and not at all if they aren't. It is no "select pg_notify", since the row that a select
    /// gives back can hide that the save has failed (JasperFx/marten issue 6502)
    /// </summary>
    public static void Ring(IDocumentOperations changes, Guid cabId) => changes.QueueSqlCommand($"notify screens, '{cabId}'");

    /// <summary>An ear for the stream of one cab, until it is disposed</summary>
    public Ear Listen(Guid cabId)
    {
        var ear = new Ear(this);
        _ears[ear] = cabId;
        return ear;
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            try
            {
                await ListenToPostgresAsync(stop);
            }
            catch (Exception e) when (!stop.IsCancellationRequested)
            {
                log.LogWarning("Fleet can't hear which screens change, and tries again in a second: {Reason}", e.Message);
                await Task.Delay(TimeSpan.FromSeconds(1), stop);
            }
        }
    }

    private async Task ListenToPostgresAsync(CancellationToken stop)
    {
        // Not from the pool, since it stays open. PostgreSQL is asked every 5 seconds, or a dead connection would look like a quiet one
        var settings = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString("Fleet")) { Pooling = false, KeepAlive = 5 };
        await using var connection = new NpgsqlConnection(settings.ToString());
        connection.Notification += (_, ring) => Wake(Guid.Parse(ring.Payload));
        await connection.OpenAsync(stop);
        await using (var listen = new NpgsqlCommand("listen screens", connection)) await listen.ExecuteNonQueryAsync(stop);

        // What rang while nobody listened is lost, so every stream looks once
        Wake();
        while (true) await connection.WaitAsync(stop);
    }

    private void Wake(Guid? cabId = null)
    {
        foreach (var (ear, cab) in _ears)
            if (cabId is null || cabId == cab) ear.Wake();
    }

    /// <summary>Keeps what rings while its stream is busy, as one ring</summary>
    public sealed class Ear(ScreenBell bell) : IDisposable
    {
        private readonly Channel<bool> _rings = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

        /// <summary>Until it rings, or this much time has passed, or the stream ends</summary>
        public async Task WaitAsync(TimeSpan longest, TimeProvider time, CancellationToken end)
        {
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(end);
            await Task.WhenAny(_rings.Reader.ReadAsync(waiting.Token).AsTask(), Task.Delay(longest, time, waiting.Token));
            await waiting.CancelAsync();
        }

        public void Wake() => _rings.Writer.TryWrite(true);

        public void Dispose() => bell._ears.TryRemove(this, out _);
    }
}
