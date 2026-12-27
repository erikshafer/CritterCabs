// What a host logs and traces when a client closes its server stream, and how long the host takes to stop while one is open.
// No database. It takes about 35 seconds. In this folder: dotnet run --file open-stream.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project ../Contracts
#:package WolverineFx
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Spike07;
using Wolverine;
using Wolverine.Grpc;

var log = new Kept();
using var listener = new ActivityListener
{
    ShouldListenTo = source => source.Name == "Wolverine",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
    ActivityStopped = span => Console.WriteLine($"  the span {span.OperationName} came out after {span.Duration.TotalSeconds:0.0} s, with status {span.Status} {span.StatusDescription}")
};
ActivitySource.AddActivityListener(listener);

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders().AddProvider(log);
builder.WebHost.ConfigureKestrel(x => x.Listen(IPAddress.Loopback, 5471, listen => listen.Protocols = HttpProtocols.Http2));
builder.Host.UseWolverine(opts => opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(OpenHandler)));
builder.Services.AddGrpc();
builder.Services.AddWolverineGrpc();
await using var app = builder.Build();
app.MapWolverineGrpcServices();
await app.StartAsync();

using var channel = GrpcChannel.ForAddress("http://127.0.0.1:5471");
var client = new DriverTerminal.DriverTerminalClient(channel);

Console.WriteLine("The client closes its stream after 2 s:");
log.Lines.Clear();
using (var call = client.Bell(new OffersByBell()))
{
    await call.ResponseStream.MoveNext(CancellationToken.None);
    await Task.Delay(2000);
}

await Task.Delay(500);
foreach (var line in log.Lines) Console.WriteLine($"  {line}");

Console.WriteLine("The host stops while a stream is open:");
using var open = client.Bell(new OffersByBell());
await open.ResponseStream.MoveNext(CancellationToken.None);
var clock = Stopwatch.StartNew();
await app.StopAsync();
Console.WriteLine($"  StopAsync took {clock.Elapsed.TotalSeconds:0.0} s");

[WolverineGrpcService]
public abstract class DriverTerminalStub : DriverTerminal.DriverTerminalBase;

public class OpenHandler
{
    public static async IAsyncEnumerable<Offer> Handle(OffersByBell request, [EnumeratorCancellation] CancellationToken token)
    {
        yield return new Offer { No = 1 };
        await Task.Delay(Timeout.Infinite, token);
    }

    // The other calls of the contract, which are not used here
    public static async IAsyncEnumerable<Offer> Handle(OffersAsTold request) { await Task.Yield(); yield break; }
    public static async IAsyncEnumerable<Offer> Handle(OffersByLooking request) { await Task.Yield(); yield break; }
    public static async IAsyncEnumerable<ScreenAsItStands> Handle(ScreenByBell request) { await Task.Yield(); yield break; }
    public static async IAsyncEnumerable<Offer> Handle(OffersFromTheCab request) { await Task.Yield(); yield break; }
    public static async IAsyncEnumerable<Offer> Handle(LoadsBefore request) { await Task.Yield(); yield break; }
    public static async IAsyncEnumerable<Offer> Handle(LoadsInside request) { await Task.Yield(); yield break; }
}

// Keeps what is logged as a warning or worse
public class Kept : ILoggerProvider, ILogger
{
    public ConcurrentQueue<string> Lines { get; } = new();

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel level) => level >= LogLevel.Warning;

    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? e, Func<TState, Exception?, string> format)
    {
        if (IsEnabled(level)) Lines.Enqueue($"{level}: {format(state, e)}{(e == null ? "" : $", with a stack trace of {e.ToString().Split('\n').Length - 1} lines")}");
    }

    public void Dispose()
    {
    }
}
