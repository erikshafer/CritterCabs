using System.Diagnostics;

namespace Spike02;

// A host in a process of its own, so that it can be killed and started again on the same database and ports
public sealed class Child : IAsyncDisposable
{
    private readonly Process _process;

    private Child(Process process) => _process = process;

    public static async Task<Child> StartAsync(string role, string connection, string schema, string? hold, Ports ports, params string[] asks)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { RedirectStandardOutput = true };
        if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet") info.ArgumentList.Add(typeof(Child).Assembly.Location);
        string[] all = ["serve", role, connection, schema, hold ?? "-", $"{ports.Calls}", $"{ports.Orders}", $"{ports.InlineOrders}", .. asks];
        foreach (var arg in all) info.ArgumentList.Add(arg);

        var process = Process.Start(info)!;
        var ready = new TaskCompletionSource();
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data == null) ready.TrySetException(new InvalidOperationException("The child host stopped before it was ready"));
            else if (e.Data == "READY") ready.TrySetResult();
        };
        process.BeginOutputReadLine();
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(60));
        return new Child(process);
    }

    public void Kill()
    {
        _process.Kill();
        _process.WaitForExit();
    }

    public ValueTask DisposeAsync()
    {
        if (!_process.HasExited) Kill();
        _process.Dispose();
        return ValueTask.CompletedTask;
    }
}
