using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Spike10.Run;

// One line that a copy said by itself: STUCK, TOKEN, THREW, LEFT, LOG, STEP or WATCH
public record Said(DateTimeOffset At, string Kind, string Text)
{
    private string[] Words => Text.Split(' ');
    public Guid Cab => Guid.Parse(Words[0]);
    public int No => int.Parse(Words[1]);
}

// One copy of the small Fleet, a process of its own. It ends when it is told to, when it is killed, or when this program's end
// closes its input
public sealed class Child : IAsyncDisposable
{
    public static readonly string Spike = Path.GetFullPath(Path.Combine(Here(), ".."));
    private static readonly HashSet<int> Ports = [];
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(5) };
    private readonly Process _process;
    private readonly int _port;
    private readonly ConcurrentQueue<Said> _said = new();
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _asked = new();
    private readonly TaskCompletionSource<int> _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _orders;

    public string Name { get; }
    public int Number { get; private set; } // Of its node in Wolverine
    public Said[] All => [.. _said];

    private Child(string name, int port, Process process) => (Name, _port, _process) = (name, port, process);

    public static async Task<Child> StartAsync(string name, string connection, Dictionary<string, string> settings, nint? processors = null)
    {
        var port = FreePort();
        var info = new ProcessStartInfo("dotnet", [Path.Combine(Spike, "Fleet", "bin", "Debug", "net11.0", "Fleet.dll")])
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Path.Combine(Spike, "Fleet")
        };
        info.Environment["SPIKE_COPY"] = name;
        info.Environment["SPIKE_CONNECTION"] = connection;
        info.Environment["SPIKE_PORT"] = $"{port}";
        foreach (var (key, value) in settings) info.Environment[key.StartsWith("DOTNET_") ? key : $"SPIKE_{key}"] = value;

        var child = new Child(name, port, Process.Start(info)!);
        Leash.Add(child._process);
        if (processors != null && (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())) child._process.ProcessorAffinity = processors.Value;
        child._process.OutputDataReceived += (_, e) => child.Hear(e.Data);
        child._process.ErrorDataReceived += (_, e) => { if (e.Data != null) Console.Error.WriteLine($"{name}: {e.Data}"); };
        child._process.BeginOutputReadLine();
        child._process.BeginErrorReadLine();
        child.Number = await child._ready.Task.WaitAsync(TimeSpan.FromSeconds(120));
        return child;
    }

    private void Hear(string? line)
    {
        if (line?.Split(' ', 3) is not [var at, var kind, var text])
            return;
        if (kind == "READY") _ready.TrySetResult(int.Parse(text));
        else if (kind == "ANSWER")
        {
            var parts = text.Split(' ', 2);
            if (_asked.TryRemove(int.Parse(parts[0]), out var asked)) asked.TrySetResult(JsonDocument.Parse(parts[1]).RootElement);
        }
        else _said.Enqueue(new Said(DateTimeOffset.Parse(at, CultureInfo.InvariantCulture), kind, text));
    }

    // What it said of that kind about a cab, or about all
    public Said[] Of(string kind, Guid? cab = null) => [.. _said.Where(x => x.Kind == kind && (cab == null || x.Cab == cab))];

    public async Task<JsonElement> AskAsync(string order, int seconds = 30)
    {
        var id = Interlocked.Increment(ref _orders);
        var asked = _asked[id] = new(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_process)
        {
            _process.StandardInput.WriteLine($"{id} {order}");
            _process.StandardInput.Flush();
        }

        try { return await asked.Task.WaitAsync(TimeSpan.FromSeconds(seconds)); }
        catch (TimeoutException) { return JsonSerializer.SerializeToElement($"no answer after {seconds} s"); }
    }

    public async Task<string> HealthAsync()
    {
        try { return await Http.GetStringAsync($"http://127.0.0.1:{_port}/health"); }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException) { return "no answer"; }
    }

    public bool HasEnded => _process.HasExited;

    public Task EndsAsync() => _process.WaitForExitAsync();

    public void Kill() => _process.Kill();

    public async ValueTask DisposeAsync()
    {
        if (!_process.HasExited) _process.Kill();
        await _process.WaitForExitAsync();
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
