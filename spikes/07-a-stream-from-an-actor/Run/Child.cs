using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Spike07.Run;

// Something a copy said by itself, and when
public record News(DateTimeOffset At, string What);

public record Stats(long Reads, int Loads, int CabAsked, int Open, long Heap, long WorkingSet);

// One copy of the small Fleet, a process of its own. It ends when it is told to, when it is killed, or when this program's
// end closes its input
public sealed class Child : IAsyncDisposable
{
    private static readonly string Folder = Path.GetFullPath(Path.Combine(Here(), ".."));
    private static readonly string Program = Path.Combine(Folder, "Fleet", "bin", "Debug", "net11.0", "Fleet.dll");
    private readonly Process _process;
    private readonly ConcurrentQueue<TaskCompletionSource<string>> _asked = new();

    public string Name { get; }
    public int Port { get; }

    // Wolverine's number for this node
    public int Number { get; private set; }
    public ConcurrentQueue<News> News { get; } = new();

    // What it logged, line by line
    public ConcurrentQueue<string> Log { get; } = new();

    private Child(string name, int port, Process process) => (Name, Port, _process) = (name, port, process);

    public static async Task BuildAsync()
    {
        var info = new ProcessStartInfo("dotnet", ["build", Path.Combine(Folder, "Fleet"), "--nologo", "-v", "q"]) { RedirectStandardOutput = true };
        using var build = Process.Start(info)!;
        var output = await build.StandardOutput.ReadToEndAsync();
        await build.WaitForExitAsync();
        if (build.ExitCode != 0) throw new InvalidOperationException($"Fleet did not build: {output}");
    }

    public static async Task<Child> StartAsync(string name, string connection, Dictionary<string, string> settings)
    {
        var port = FreePort();
        var info = new ProcessStartInfo("dotnet", [Program])
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Path.GetDirectoryName(Program)!
        };
        foreach (var (key, value) in settings) info.Environment[$"SPIKE_{key}"] = value;
        info.Environment["SPIKE_COPY"] = name;
        info.Environment["SPIKE_CONNECTION"] = $"{connection};Application Name={name}";
        info.Environment["SPIKE_PORT"] = $"{port}";

        var child = new Child(name, port, Process.Start(info)!);
        child._process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data != null) child.Log.Enqueue(e.Data);
        };
        child._process.OutputDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            if (e.Data.StartsWith("! ") && e.Data.Split(' ', 3) is [_, var at, var what])
                child.News.Enqueue(new News(DateTimeOffset.Parse(at, CultureInfo.InvariantCulture), what));
            else if (child._asked.TryDequeue(out var asked)) asked.TrySetResult(e.Data);
        };
        child._process.EnableRaisingEvents = true;
        child._process.Exited += (_, _) =>
        {
            while (child._asked.TryDequeue(out var asked)) asked.TrySetException(new InvalidOperationException($"{name} has ended"));
        };

        var ready = child.Expect();
        child._process.BeginOutputReadLine();
        child._process.BeginErrorReadLine();
        try
        {
            child.Number = int.Parse((await ready.WaitAsync(TimeSpan.FromSeconds(120))).Split(' ')[1]);
            return child;
        }
        catch (Exception e)
        {
            await child.DisposeAsync();
            throw new InvalidOperationException($"{name} did not start. {string.Join(Environment.NewLine, child.Log.TakeLast(30))}", e);
        }
    }

    private Task<string> Expect()
    {
        var answer = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        _asked.Enqueue(answer);
        return answer.Task;
    }

    public void Tell(string line)
    {
        _process.StandardInput.WriteLine(line);
        _process.StandardInput.Flush();
    }

    public async Task<string> AskAsync(string line, int seconds = 60)
    {
        var answer = Expect();
        Tell(line);
        return (await answer.WaitAsync(TimeSpan.FromSeconds(seconds))).Split(' ', 2)[1];
    }

    public async Task<Stats> StatsAsync(bool collect = false)
    {
        var x = (await AskAsync(collect ? "stats collect" : "stats")).Split(' ');
        return new Stats(long.Parse(x[0]), int.Parse(x[1]), int.Parse(x[2]), int.Parse(x[3]), long.Parse(x[4]), long.Parse(x[5]));
    }

    // When a terminal's stream began or ended in this copy
    public DateTimeOffset[] Times(string what, string terminal) => [.. News.Where(x => x.What == $"{what} {terminal}").Select(x => x.At)];

    public async Task<DateTimeOffset> ExitedAsync(int seconds = 120)
    {
        await _process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(seconds));
        return _process.ExitTime;
    }

    public void Kill() => _process.Kill();

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (!_process.HasExited) _process.Kill();
            await _process.WaitForExitAsync();
        }
        catch (InvalidOperationException)
        {
            // It had already ended
        }

        _process.Dispose();
    }

    public static int FreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static string Here([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
}
