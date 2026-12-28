using System.Globalization;
using System.Net;
using System.Net.Sockets;
using Grpc.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Spike08;

// One copy of a small Fleet: Fleet <name> <port>. It takes its orders from standard input, and says on standard output which
// calls it ran. It ends when its input does
var (name, port) = (args[0], int.Parse(args[1]));

var builder = WebApplication.CreateSlimBuilder();
builder.Logging.ClearProviders();
builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, port, listen => listen.Protocols = HttpProtocols.Http2));
builder.Services.AddGrpc();
builder.Services.AddSingleton(new Copy(name));

var app = builder.Build();
app.MapGrpcService<Calls>();
await app.StartAsync();

// A thread of its own, so that it hears "go on" also when the thread pool has none left
new Thread(() =>
{
    while (Console.In.ReadLine() is { } order)
    {
        var copy = app.Services.GetRequiredService<Copy>();
        switch (order.Split(' '))
        {
            case ["stuck"]: copy.Lock(); break;
            case ["starved"]: copy.Starve(); break;
            case ["go-on"]: copy.GoOn(); break;
            case ["slow", var milliseconds]: copy.Slow = int.Parse(milliseconds); break;
            case ["database", var database]: copy.Database = int.Parse(database); break;
            case ["stop"]: _ = app.StopAsync(); break;
        }
    }

    Environment.Exit(0);
}) { IsBackground = true }.Start();

Console.WriteLine("ready");
await app.WaitForShutdownAsync();

public class Copy(string name)
{
    private static readonly Lock Output = new();
    private volatile TaskCompletionSource? _lock;
    private ManualResetEventSlim? _starving;

    public string Name => name;
    public volatile int Slow;

    // The port of the database that both copies share, in the one case that has one
    public volatile int Database;

    // The lock that every handler waits for
    public Task Unlocked => _lock?.Task ?? Task.CompletedTask;

    public void Lock() => _lock = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

    // Blocks each thread that the pool has, and lets it make no more
    public void Starve()
    {
        var starving = _starving = new ManualResetEventSlim();
        var threads = Environment.ProcessorCount;
        ThreadPool.SetMinThreads(threads, threads);
        ThreadPool.SetMaxThreads(threads, threads);
        for (var thread = 0; thread < threads; thread++) ThreadPool.UnsafeQueueUserWorkItem(_ => starving.Wait(), null);
    }

    public void GoOn()
    {
        Interlocked.Exchange(ref _lock, null)?.SetResult();
        if (_starving is null) return;
        ThreadPool.SetMaxThreads(1000, 1000);
        _starving.Set();
    }

    public void Ran(int number, bool callerIsGone, string correlationId)
    {
        lock (Output) Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"ran {number} {DateTimeOffset.UtcNow:O} {(callerIsGone ? "gone" : "there")} {correlationId}"));
    }
}

public class Calls(Copy copy) : FleetCalls.FleetCallsBase
{
    public override async Task<Answer> Ask(Question question, ServerCallContext context)
    {
        await copy.Unlocked;
        if (question.Number > 0) copy.Ran(question.Number, context.CancellationToken.IsCancellationRequested, context.RequestHeaders.GetValue("correlation-id") ?? "-");
        if (copy.Slow > 0) await Task.Delay(copy.Slow);
        if (copy.Database > 0) await WaitForDatabaseAsync(copy.Database, context.CancellationToken);
        return new Answer { Copy = copy.Name };
    }

    // Waits its turn, and leaves the line once its caller has gone, as a query does that was given the call's token
    private static async Task WaitForDatabaseAsync(int port, CancellationToken token)
    {
        using var database = new TcpClient();
        await database.ConnectAsync(IPAddress.Loopback, port, token);
        await database.GetStream().ReadExactlyAsync(new byte[1], token);
    }
}
