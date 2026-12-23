using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Spike05.Run;

// A process of its own: a node of the cab service, or the console. It ends when it is told to, when it is killed, or
// when this program's end closes its input
public sealed class Child : IAsyncDisposable
{
    private static readonly string? LogFolder = Environment.GetEnvironmentVariable("SPIKE_LOG");
    private readonly Process _process;
    private readonly ConcurrentQueue<TaskCompletionSource<string>> _asked = new();
    private readonly ConcurrentQueue<string> _lastErrors = new();

    public string Name { get; }

    // Wolverine's number for a node
    public int Number { get; private set; }

    private Child(string name, Process process)
    {
        Name = name;
        _process = process;
    }

    public static async Task<Child> StartAsync(string program, string name, string stage, params string[] args)
    {
        var info = new ProcessStartInfo("dotnet")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Path.GetDirectoryName(program)!
        };
        info.ArgumentList.Add(program);
        foreach (var arg in args) info.ArgumentList.Add(arg);

        var child = new Child(name, Process.Start(info)!);
        var log = LogFolder == null ? null : TextWriter.Synchronized(new StreamWriter(Path.Combine(LogFolder, $"{stage}-{name}.log")) { AutoFlush = true });
        child._process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data == null) return;
            log?.WriteLine(e.Data);
            child._lastErrors.Enqueue(e.Data);
            if (child._lastErrors.Count > 30) child._lastErrors.TryDequeue(out var _);
        };
        child._process.OutputDataReceived += (_, e) =>
        {
            if (e.Data != null && child._asked.TryDequeue(out var asked)) asked.TrySetResult(e.Data);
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
            var words = (await ready.WaitAsync(TimeSpan.FromSeconds(120))).Split(' ');
            if (words.Length > 1) child.Number = int.Parse(words[1]);
            return child;
        }
        catch (Exception e)
        {
            await child.DisposeAsync();
            throw new InvalidOperationException($"{stage}: {name} did not start. {string.Join(Environment.NewLine, child._lastErrors)}", e);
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

    public async Task<int> AskAsync(string line)
    {
        var answer = Expect();
        Tell(line);
        return int.Parse((await answer.WaitAsync(TimeSpan.FromSeconds(60))).Split(' ')[1]);
    }

    public Task ExitedAsync() => _process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(120));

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
}
