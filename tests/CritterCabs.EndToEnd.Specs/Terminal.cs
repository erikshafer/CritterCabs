using CritterCabs.Contracts;
using Grpc.Core;
using Grpc.Net.Client;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// A cab's terminal, as far as its screen goes. It holds a stream open to Fleet, and opens another whenever that one ends, breaks or
/// stays silent, as terminal.proto asks of it.
/// </summary>
public sealed class Terminal : IAsyncDisposable
{
    private readonly CancellationTokenSource _off = new();
    private readonly Task _watching;
    private volatile ScreenShown? _screen;

    public Terminal(Uri fleet, Guid cabId) => _watching = WatchAsync(fleet, new ScreenWanted { CabId = $"{cabId}" });

    /// <summary>How many streams have brought a screen</summary>
    public int Streams { get; private set; }

    /// <summary>The first screen from now on with this status. One that is there already counts</summary>
    public async Task<ScreenShown> UntilAsync(string status, TimeSpan patience)
    {
        await Assert.That(() => _screen?.Status).Eventually(now => now.IsEqualTo(status), patience);
        return _screen!;
    }

    private async Task WatchAsync(Uri fleet, ScreenWanted wanted)
    {
        while (!_off.IsCancellationRequested)
        {
            // The pings tell when the other end is gone
            using var channel = GrpcChannel.ForAddress(fleet, new()
            {
                HttpHandler = new SocketsHttpHandler { KeepAlivePingDelay = TimeSpan.FromSeconds(5), KeepAlivePingTimeout = TimeSpan.FromSeconds(5) }
            });
            using var silent = CancellationTokenSource.CreateLinkedTokenSource(_off.Token);
            silent.CancelAfter(TimeSpan.FromSeconds(2));
            try
            {
                using var call = new TerminalCalls.TerminalCallsClient(channel).WatchScreen(wanted, cancellationToken: silent.Token);
                for (var first = true; await call.ResponseStream.MoveNext(CancellationToken.None); first = false)
                {
                    silent.CancelAfter(Timeout.InfiniteTimeSpan);
                    if (first) Streams++;
                    _screen = call.ResponseStream.Current;
                }
            }
            catch (RpcException) { }

            await Task.Delay(TimeSpan.FromSeconds(0.2));
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _off.CancelAsync();
        await _watching;
        _off.Dispose();
    }
}
