using System.Net;
using System.Net.Sockets;

namespace Spike07.Run;

// Stands between a terminal and one copy of Fleet, and passes bytes on. While it is silent it passes nothing, not even that
// a side has closed, and closes nothing itself. What comes meanwhile waits, and goes on afterwards, as TCP would send it again
public sealed class Relay : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly List<Gate> _connections = [];
    private readonly Gate _all = new();
    private readonly Task _accepting;

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public Relay(int to)
    {
        _listener.Start();
        _accepting = Task.Run(async () =>
        {
            try
            {
                while (true) _ = PassAsync(await _listener.AcceptTcpClientAsync(_stop.Token), to);
            }
            catch (OperationCanceledException)
            {
            }
        });
    }

    // As in a tunnel: nothing gets through, on a new connection either
    public void GoSilent() => _all.Close();

    public void SpeakAgain() => _all.Open();

    // As when something on the way has forgotten the connection: the ones that are open are dead for good, and a new one works
    public void ForgetConnections()
    {
        lock (_connections)
            foreach (var connection in _connections) connection.Close();
    }

    private async Task PassAsync(TcpClient terminal, int to)
    {
        var gate = new Gate();
        lock (_connections) _connections.Add(gate);
        using (terminal)
        using (var fleet = new TcpClient())
        {
            try
            {
                terminal.NoDelay = fleet.NoDelay = true;
                await _all.WaitAsync(_stop.Token);
                await fleet.ConnectAsync(IPAddress.Loopback, to, _stop.Token);
                await await Task.WhenAny(CopyAsync(terminal.GetStream(), fleet.GetStream(), gate), CopyAsync(fleet.GetStream(), terminal.GetStream(), gate));
            }
            catch (Exception e) when (e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
            {
                // One side has gone. Now the other hears of it too
            }
        }
    }

    private async Task CopyAsync(NetworkStream from, NetworkStream to, Gate gate)
    {
        var buffer = new byte[16384];
        while (true)
        {
            int read;
            try
            {
                read = await from.ReadAsync(buffer, _stop.Token);
            }
            catch (IOException)
            {
                read = 0;
            }

            await gate.WaitAsync(_stop.Token);
            await _all.WaitAsync(_stop.Token);
            if (read == 0) return;
            await to.WriteAsync(buffer.AsMemory(0, read), _stop.Token);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _accepting;
        _listener.Stop();
    }

    private sealed class Gate
    {
        private volatile TaskCompletionSource _open = Opened();

        private static TaskCompletionSource Opened()
        {
            var open = new TaskCompletionSource();
            open.SetResult();
            return open;
        }

        public void Close() => _open = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Open() => _open.TrySetResult();

        public Task WaitAsync(CancellationToken token) => _open.Task.WaitAsync(token);
    }
}
