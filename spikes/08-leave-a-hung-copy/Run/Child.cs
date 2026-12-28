using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Spike08.Run;

// A call that a copy ran, and whether its caller had gone by then
public record Ran(int Number, DateTimeOffset At, bool CallerIsGone, string CorrelationId);

// One copy of the small Fleet, a process of its own. It ends when it is told to, when it is killed, or when this program's end
// closes its input
public sealed class Child : IAsyncDisposable
{
    public static readonly string Spike = Path.GetFullPath(Path.Combine(Here(), ".."));
    private static readonly HashSet<int> Ports = [];
    private readonly Process _process;
    private readonly ConcurrentQueue<Ran> _ran = new();
    private readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private string _hang = "";

    public string Name { get; }
    public int Port { get; }
    public Ran[] Ran => [.. _ran];

    private Child(string name, int port, Process process) => (Name, Port, _process) = (name, port, process);

    public static async Task<Child> StartAsync(string name)
    {
        var port = FreePort();
        var info = new ProcessStartInfo("dotnet", [Path.Combine(Spike, "Fleet", "bin", "Debug", "net11.0", "Fleet.dll"), name, $"{port}"])
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, WorkingDirectory = Path.Combine(Spike, "Fleet")
        };
        var child = new Child(name, port, Process.Start(info)!);
        Leash.Add(child._process);
        child._process.OutputDataReceived += (_, e) =>
        {
            if (e.Data == "ready") child._ready.TrySetResult();
            else if (e.Data?.Split(' ') is ["ran", var number, var at, var caller, var correlationId])
                child._ran.Enqueue(new Ran(int.Parse(number), DateTimeOffset.Parse(at, CultureInfo.InvariantCulture), caller == "gone", correlationId));
        };
        child._process.BeginOutputReadLine();
        await child._ready.Task.WaitAsync(TimeSpan.FromSeconds(60));
        return child;
    }

    // "still", "stuck" or "starved"
    public void Hang(string how)
    {
        _hang = how;
        if (how == "still") StandStill.Stop(_process.Id);
        else Tell(how);
    }

    public void GoOn()
    {
        if (_hang == "still") StandStill.GoOn(_process.Id);
        else Tell("go-on");
    }

    public void Tell(string order)
    {
        _process.StandardInput.WriteLine(order);
        _process.StandardInput.Flush();
    }

    public void Kill() => _process.Kill();

    public async ValueTask DisposeAsync()
    {
        if (!_process.HasExited) _process.Kill();
        await _process.WaitForExitAsync();
        StandStill.Forget(_process.Id);
        _process.Dispose();
    }

    // Below the ports that the system hands out by itself, and never the same one twice
    public static int FreePort()
    {
        lock (Ports)
            while (true)
            {
                var port = Random.Shared.Next(20000, 45000);
                if (!Ports.Add(port)) continue;
                try
                {
                    using var listener = new TcpListener(IPAddress.Loopback, port);
                    listener.Start();
                    return port;
                }
                catch (SocketException)
                {
                    // Taken by someone else
                }
            }
    }

    private static string Here([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}
