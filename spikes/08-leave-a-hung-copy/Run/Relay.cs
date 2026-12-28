using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using Grpc.Net.Client;

namespace Spike08.Run;

// Stands where Aspire's proxy stands: one address, and each new connection goes to one of the copies at random. A copy that
// refuses it is skipped. For Front it also asks each copy every second whether it is well
public sealed class Relay : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, Child.FreePort());
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentDictionary<Passing, byte> _open = new();
    private readonly ConcurrentQueue<Child> _first = new();
    private readonly Dictionary<Child, DateTimeOffset> _answered;
    private readonly Child[] _copies;
    private readonly List<Task> _work = [];
    private readonly bool _asks;

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public Relay(Child[] copies, bool asks)
    {
        (_copies, _asks) = (copies, asks);
        _answered = copies.ToDictionary(x => x, _ => DateTimeOffset.UtcNow);
        _listener.Start();
        _work.Add(AcceptAsync());
        if (!asks) return;
        _work.AddRange(copies.Select(AskAsync));
        _work.Add(CloseTheHungAsync());
    }

    // The next connections go to this copy, and not to any at random
    public void Next(Child copy, int connections)
    {
        for (var connection = 0; connection < connections; connection++) _first.Enqueue(copy);
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (true) _ = PassAsync(await _listener.AcceptTcpClientAsync(_stop.Token));
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task PassAsync(TcpClient caller)
    {
        using (caller)
        {
            caller.NoDelay = true;
            var order = _copies.OrderBy(_ => Random.Shared.Next()).ToList();
            if (_first.TryDequeue(out var first)) order = [first, .. order.Where(x => x != first)];

            foreach (var copy in order.Where(IsWell))
            {
                using var fleet = new TcpClient { NoDelay = true };
                try
                {
                    await fleet.ConnectAsync(IPAddress.Loopback, copy.Port, _stop.Token);
                }
                catch (Exception e) when (e is SocketException or OperationCanceledException)
                {
                    continue;
                }

                var passing = new Passing(copy, caller, fleet);
                _open[passing] = 0;
                try
                {
                    await await Task.WhenAny(caller.GetStream().CopyToAsync(fleet.GetStream(), _stop.Token), fleet.GetStream().CopyToAsync(caller.GetStream(), _stop.Token));
                }
                catch (Exception e) when (e is IOException or OperationCanceledException or ObjectDisposedException or InvalidOperationException)
                {
                    // One side has gone. Now the other hears of it too
                }

                _open.TryRemove(passing, out _);
                return;
            }
        }
    }

    private bool IsWell(Child copy)
    {
        if (!_asks) return true;
        lock (_answered) return DateTimeOffset.UtcNow - _answered[copy] <= TimeSpan.FromSeconds(2);
    }

    // One question each second, whether the last one was answered or not
    private async Task AskAsync(Child copy)
    {
        using var channel = GrpcChannel.ForAddress($"http://127.0.0.1:{copy.Port}", new GrpcChannelOptions { HttpHandler = new HttpClientHandler(), DisposeHttpClient = true });
        var client = new FleetCalls.FleetCallsClient(channel);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        try
        {
            do _ = OnceAsync();
            while (await timer.WaitForNextTickAsync(_stop.Token));
        }
        catch (OperationCanceledException)
        {
        }

        async Task OnceAsync()
        {
            try
            {
                await client.AskAsync(new Question(), deadline: DateTime.UtcNow.AddSeconds(5), cancellationToken: _stop.Token);
                lock (_answered) _answered[copy] = DateTimeOffset.UtcNow;
            }
            catch (Exception)
            {
                // No answer
            }
        }
    }

    private async Task CloseTheHungAsync()
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
        try
        {
            while (await timer.WaitForNextTickAsync(_stop.Token))
                foreach (var passing in _open.Keys.Where(x => !IsWell(x.Copy)))
                {
                    passing.Caller.Dispose();
                    passing.Fleet.Dispose();
                }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await Task.WhenAll(_work);
        _listener.Stop();
    }

    private record Passing(Child Copy, TcpClient Caller, TcpClient Fleet);
}
