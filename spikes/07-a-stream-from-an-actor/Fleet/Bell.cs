using System.Collections.Concurrent;
using System.Threading.Channels;
using Npgsql;

namespace Spike07.Fleet;

// What this copy has done and holds, for the measuring program
public class Counters
{
    private long _reads;
    private int _loads, _cabAsked, _open;

    public long Reads => Interlocked.Read(ref _reads);
    public int Loads => _loads;
    public int CabWasAsked => _cabAsked;
    public int Open => _open;

    public void Read() => Interlocked.Increment(ref _reads);

    public void Loaded() => Interlocked.Increment(ref _loads);

    public void CabAsked() => Interlocked.Increment(ref _cabAsked);

    // Says on the way in and on the way out which terminal's stream it is
    public IDisposable Opened(string terminal)
    {
        Interlocked.Increment(ref _open);
        Out.Tell($"OPENED {terminal}");
        return new Closing(() =>
        {
            Interlocked.Decrement(ref _open);
            Out.Tell($"CLOSED {terminal}");
        });
    }

    private sealed class Closing(Action close) : IDisposable
    {
        public void Dispose() => close();
    }
}

// What this copy says to the measuring program: answers, and news, which start with a !
public static class Out
{
    private static readonly TextWriter Writer = TextWriter.Synchronized(Console.Out);

    // Before the console is set to nothing
    public static void Take() => ArgumentNullException.ThrowIfNull(Writer);

    public static void Answer(string line) => Writer.WriteLine(line);

    public static void Tell(string news) => Writer.WriteLine($"! {DateTimeOffset.UtcNow:O} {news}");
}

// Told: the streams that are open in this process, by cab
public class OpenStreams
{
    private readonly ConcurrentDictionary<Channel<OfferMade>, Guid> _streams = new();

    public ChannelReader<OfferMade> Add(Guid cab, out Action remove)
    {
        var channel = Channel.CreateUnbounded<OfferMade>();
        _streams[channel] = cab;
        remove = () => _streams.TryRemove(channel, out var _);
        return channel.Reader;
    }

    public void Tell(Guid cab, OfferMade offer)
    {
        foreach (var (channel, of) in _streams)
            if (of == cab) channel.Writer.TryWrite(offer);
    }
}

public static class TellTerminalsHandler
{
    public static void Handle(TellTerminals message, OpenStreams streams) => streams.Tell(message.CabId, message.Offer);
}

// Bell: one connection of this copy listens, and wakes the streams of the cab that PostgreSQL names, or all of them when it
// names none. When the connection was away, it wakes them all once, since what was said meanwhile is lost
public class Bell(Settings settings) : BackgroundService
{
    public const string Channel = "offers";
    private const string MartensChannel = "mt_events_appended";
    private readonly ConcurrentDictionary<Ear, Guid> _ears = new();

    // Rings that come while a stream reads are kept as one
    public sealed class Ear(Bell bell) : IDisposable
    {
        private readonly SemaphoreSlim _rung = new(0, 1);

        public void Ring()
        {
            try
            {
                if (_rung.CurrentCount == 0) _rung.Release();
            }
            catch (SemaphoreFullException)
            {
                // Rung by two at once
            }
        }

        public Task WaitAsync(TimeSpan atMost, CancellationToken token) => _rung.WaitAsync(atMost, token);

        public void Dispose() => bell._ears.TryRemove(this, out var _);
    }

    public Ear Listen(Guid cab)
    {
        var ear = new Ear(this);
        _ears[ear] = cab;
        return ear;
    }

    private void Ring(Guid? cab)
    {
        foreach (var (ear, of) in _ears)
            if (cab == null || of == cab) ear.Ring();
    }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        if (settings.Shape is not ("bell" or "screen")) return;

        while (!stop.IsCancellationRequested)
        {
            try
            {
                await using var connection = new NpgsqlConnection(settings.Connection + ";Pooling=false;Keepalive=5");
                connection.Notification += (_, e) => Ring(Guid.TryParse(e.Payload, out var cab) ? cab : null);
                await connection.OpenAsync(stop);
                await using (var listen = new NpgsqlCommand($"listen {(settings.Signal == "marten" ? MartensChannel : Channel)}", connection)) await listen.ExecuteNonQueryAsync(stop);
                Ring(null);
                while (true) await connection.WaitAsync(stop);
            }
            catch (Exception) when (!stop.IsCancellationRequested)
            {
                await Task.Delay(250, CancellationToken.None);
            }
            catch (OperationCanceledException)
            {
                // This copy stops
            }
        }
    }
}
