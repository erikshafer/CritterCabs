using System.Collections.Concurrent;
using System.Diagnostics;

namespace Spike01;

// A cab host in a process of its own, so that it can be killed and started again on the same database
public sealed class Child : IAsyncDisposable
{
    private readonly Process _process;
    private readonly ConcurrentQueue<string> _lines = new();

    public Client Client { get; }

    private Child(Process process, int port)
    {
        _process = process;
        Client = new Client(port);
    }

    public static async Task<Child> StartAsync(string connection, string schema, Guid? cabToStart)
    {
        var port = Measures.FreePort();
        var info = new ProcessStartInfo(Environment.ProcessPath!) { RedirectStandardOutput = true };
        if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet") info.ArgumentList.Add(typeof(Child).Assembly.Location);
        foreach (var arg in new[] { "serve", connection, schema, port.ToString(), cabToStart?.ToString() ?? "-" }) info.ArgumentList.Add(arg);

        var child = new Child(Process.Start(info)!, port);
        var ready = new TaskCompletionSource();
        child._process.OutputDataReceived += (_, e) =>
        {
            if (e.Data == null) ready.TrySetException(new InvalidOperationException("The child host stopped before it was ready"));
            else if (e.Data == "READY") ready.TrySetResult();
            else child._lines.Enqueue(e.Data);
        };
        child._process.BeginOutputReadLine();
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(60));
        return child;
    }

    public bool HasEntered(Guid cab) => _lines.Contains($"ENTER {cab}");

    public void Kill()
    {
        _process.Kill();
        _process.WaitForExit();
    }

    public ValueTask DisposeAsync()
    {
        Client.Dispose();
        if (!_process.HasExited) Kill();
        _process.Dispose();
        return ValueTask.CompletedTask;
    }
}
