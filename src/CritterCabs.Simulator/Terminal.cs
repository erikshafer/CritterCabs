using CritterCabs.Contracts;
using Grpc.Core;
using Grpc.Net.Client;

namespace CritterCabs.Simulator;

/// <summary>
/// The terminal of one cab. It holds a gRPC stream open to Fleet, and does what terminal.proto asks of it: it pings, calls again
/// after every end, and gives up on a call that brings no screen within 2 seconds.
/// </summary>
public class Terminal(Uri fleet, Guid cabId, Tally tally)
{
    private volatile ScreenShown? _screen;
    private volatile TaskCompletionSource _changed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Whether this is still what the terminal shows</summary>
    public bool Shows(ScreenShown screen) => screen.Equals(_screen);

    /// <summary>What the terminal shows, as soon as it differs from the last, and otherwise once the time is over</summary>
    public async Task<ScreenShown?> NextAsync(ScreenShown? last, TimeSpan patience, CancellationToken token)
    {
        var changed = _changed.Task;
        if (Equals(_screen, last))
        {
            try { await changed.WaitAsync(patience, token); }
            catch (TimeoutException) { }
        }
        return _screen;
    }

    public async Task WatchAsync(CancellationToken off)
    {
        while (!off.IsCancellationRequested)
        {
            using var channel = GrpcChannel.ForAddress(fleet, new()
            {
                HttpHandler = new SocketsHttpHandler { KeepAlivePingDelay = TimeSpan.FromSeconds(5), KeepAlivePingTimeout = TimeSpan.FromSeconds(5) },
                DisposeHttpClient = true // Without it each call that ends leaves its connection open
            });
            using var silent = CancellationTokenSource.CreateLinkedTokenSource(off);
            silent.CancelAfter(TimeSpan.FromSeconds(2));
            try
            {
                using var call = new TerminalCalls.TerminalCallsClient(channel).WatchScreen(new() { CabId = $"{cabId}" }, cancellationToken: silent.Token);
                for (var first = true; await call.ResponseStream.MoveNext(CancellationToken.None); first = false)
                {
                    silent.CancelAfter(Timeout.InfiniteTimeSpan);
                    if (first) tally.StreamOpened();
                    _screen = call.ResponseStream.Current;
                    var changed = _changed;
                    _changed = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    changed.SetResult();
                }
            }
            catch (RpcException) { }

            await Task.Delay(TimeSpan.FromSeconds(0.2), CancellationToken.None);
        }
    }
}
