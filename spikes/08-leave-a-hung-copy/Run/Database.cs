using System.Net;
using System.Net.Sockets;
using System.Threading.Channels;

namespace Spike08.Run;

// Stands for the database that both copies share. It does one thing at a time, for about 1/14 of a second, and first come is first
// served. When it takes a question back, a caller that has left the line costs nothing
public sealed class Database : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, Child.FreePort());
    private readonly Channel<TcpClient> _line = Channel.CreateUnbounded<TcpClient>();
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _work;
    private DateTimeOffset _backAt;
    private int _worked;

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;
    public int Worked => _worked;

    public Database(bool takesBack)
    {
        _listener.Start();
        _work = Task.WhenAll(LetInAsync(), WorkAsync(takesBack));
    }

    public void Away(TimeSpan time) => _backAt = DateTimeOffset.UtcNow + time;

    // Everybody gets into the line, however long it is. The system by itself would refuse whoever comes after some 200
    private async Task LetInAsync()
    {
        try
        {
            while (true) _line.Writer.TryWrite(await _listener.AcceptTcpClientAsync(_stop.Token));
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task WorkAsync(bool takesBack)
    {
        try
        {
            while (true)
            {
                using var caller = await _line.Reader.ReadAsync(_stop.Token);
                if (_backAt - DateTimeOffset.UtcNow is { Ticks: > 0 } away) await Task.Delay(away, _stop.Token);
                if (takesBack && caller.Client.Poll(0, SelectMode.SelectRead)) continue; // It never says anything, so it has gone

                await Task.Delay(60, _stop.Token);
                _worked++;
                try { await caller.GetStream().WriteAsync(new byte[1], _stop.Token); }
                catch (IOException) { }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        await _work;
        _listener.Stop();
        while (_line.Reader.TryRead(out var caller)) caller.Dispose();
    }
}
