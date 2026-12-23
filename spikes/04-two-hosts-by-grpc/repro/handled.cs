// What ThenHandled says of a message that was invoked, as a gRPC service invokes one. In this folder: dotnet run --file handled.cs
#:property PublishAot=false
#:package Bobcat
#:package WolverineFx
#:package WolverineFx.Bobcat
#:package WolverineFx.RuntimeCompilation

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wolverine;
using Wolverine.Bobcat;
using Wolverine.Tracking;

using var host = await Host.CreateDefaultBuilder()
    .UseEnvironment("Development")
    .ConfigureLogging(x => x.ClearProviders())
    .UseWolverine(opts =>
    {
        opts.ServiceName = "other";
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(CallHandler));
    })
    .StartAsync();

var spec = new Spec(host);
await spec.WhenTracked("a call that works", x => x.InvokeAsync(new Works()));
Print<Works>("Works");
await spec.WhenTracked("a call that is refused, and whose caller catches it", async x =>
{
    try { await x.InvokeAsync(new Throws()); }
    catch (InvalidOperationException) { }
});
Print<Throws>("Throws");

// For comparison, the same message by a queue
await spec.WhenPublished(new Throws());
Print<Throws>("Throws");

void Print<T>(string name)
{
    Console.WriteLine($"{name}: records: {string.Join(", ", spec.LastAct.Session!.AllRecordsInOrder().Select(x => $"{x.MessageEventType} (exception: {x.Exception?.GetType().Name ?? "none"})"))}");
    Console.WriteLine($"{name}: ThenHandled<{name}>() {Says(() => spec.ThenHandled<T>())}; ThenHandled<{name}>(\"other\") {Says(() => spec.ThenHandled<T>("other"))}");
}

static string Says(Action step)
{
    try { step(); return "passes"; }
    catch (SpecificationFailedException) { return "fails"; }
}

public record Works;
public record Throws;

public class CallHandler
{
    public static void Handle(Works message) { }
    public static void Handle(Throws message) => throw new InvalidOperationException("no");
}

public class Spec(IHost host) : WolverineSpec(host);
