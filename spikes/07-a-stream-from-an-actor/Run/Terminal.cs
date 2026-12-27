using System.Net.Sockets;
using Grpc.Core;
using Grpc.Net.Client;

namespace Spike07.Run;

public record Arrival(DateTimeOffset At, Offer Offer);

public record Shown(DateTimeOffset At, int Offer, string By);

// One stream that the terminal had, from its request to its end
public record Try(string Copy, DateTimeOffset From, DateTimeOffset? Until, string How);

// A driver's terminal. When its stream ends or breaks, it opens a new one at the other copy after 0.1 seconds. It keeps the
// version of the last event it had, and what it has had is kept here for the measures
public sealed class Terminal : IAsyncDisposable
{
    private readonly CancellationTokenSource _close = new();
    private readonly Task _loop;
    private readonly GrpcChannel[] _channels;
    private readonly List<Arrival> _arrivals = [];
    private readonly List<Shown> _screens = [];
    private readonly List<Try> _tries = [];

    public string Name { get; }
    public string Shape { get; }
    public Guid Cab { get; }
    public string First { get; }
    public long Cursor { get; private set; }

    public Terminal(string name, string shape, Guid cab, (string Name, int Port)[] copies, bool pings, long after)
    {
        (Name, Shape, Cab, First, Cursor) = (name, shape, cab, copies[0].Name, after);
        _channels = [.. copies.Select(x => GrpcChannel.ForAddress($"http://127.0.0.1:{x.Port}", new GrpcChannelOptions
        {
            DisposeHttpClient = true,
            HttpHandler = new SocketsHttpHandler
            {
                UseProxy = false,
                KeepAlivePingDelay = pings ? TimeSpan.FromSeconds(5) : Timeout.InfiniteTimeSpan,
                KeepAlivePingTimeout = pings ? TimeSpan.FromSeconds(5) : TimeSpan.FromSeconds(20)
            }
        }))];
        _loop = Task.Run(async () =>
        {
            for (var no = 0; !_close.IsCancellationRequested; no++)
            {
                await OneStreamAsync(_channels[no % copies.Length], copies[no % copies.Length].Name);
                await Task.Delay(100);
            }
        });
    }

    public Arrival[] Arrivals
    {
        get
        {
            lock (_arrivals) return [.. _arrivals];
        }
    }

    public Shown[] Screens
    {
        get
        {
            lock (_screens) return [.. _screens];
        }
    }

    public Try[] Tries
    {
        get
        {
            lock (_tries) return [.. _tries];
        }
    }

    private async Task OneStreamAsync(GrpcChannel channel, string copy)
    {
        lock (_tries) _tries.Add(new Try(copy, DateTimeOffset.UtcNow, null, "open"));
        string how;
        try
        {
            var client = new DriverTerminal.DriverTerminalClient(channel);
            if (Shape == "screen")
            {
                using var screens = client.Screen(new ScreenByBell { CabId = $"{Cab}", Terminal = Name }, cancellationToken: _close.Token);
                await foreach (var screen in screens.ResponseStream.ReadAllAsync(_close.Token))
                    lock (_screens) _screens.Add(new Shown(DateTimeOffset.UtcNow, screen.Offer, screen.SentBy));
            }
            else
            {
                using var offers = Shape switch
                {
                    "told" => client.Told(new OffersAsTold { CabId = $"{Cab}", Terminal = Name }, cancellationToken: _close.Token),
                    "look" => client.Look(new OffersByLooking { CabId = $"{Cab}", Terminal = Name, After = Cursor }, cancellationToken: _close.Token),
                    _ => client.Bell(new OffersByBell { CabId = $"{Cab}", Terminal = Name, After = Cursor }, cancellationToken: _close.Token)
                };
                await foreach (var offer in offers.ResponseStream.ReadAllAsync(_close.Token))
                {
                    lock (_arrivals) _arrivals.Add(new Arrival(DateTimeOffset.UtcNow, offer));
                    Cursor = Math.Max(Cursor, offer.Version);
                }
            }

            how = "ended well";
        }
        catch (RpcException e)
        {
            how = $"{e.StatusCode}";
        }
        catch (Exception e) when (e is OperationCanceledException or IOException or SocketException)
        {
            how = e.GetType().Name;
        }

        lock (_tries) _tries[^1] = _tries[^1] with { Until = DateTimeOffset.UtcNow, How = _close.IsCancellationRequested ? "closed" : how };
    }

    // The driver switches it off
    public async Task CloseAsync()
    {
        await _close.CancelAsync();
        await _loop;
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAsync();
        foreach (var channel in _channels) channel.Dispose();
    }
}
