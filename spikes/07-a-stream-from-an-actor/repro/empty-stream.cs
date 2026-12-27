// A streaming handler that fails before it returns its stream: with a retry rule that matches, the caller gets a stream that ends
// well and empty, and the handler is not run again. No database. In this folder: dotnet run --file empty-stream.cs
#:property PublishAot=false
#:package WolverineFx
#:package WolverineFx.RuntimeCompilation

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wolverine;
using Wolverine.ErrorHandling;

foreach (var withRule in new[] { false, true })
{
    using var host = await Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(x => x.ClearProviders()).UseWolverine(opts =>
    {
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(CountHandler));
        if (withRule) opts.OnException<TimeoutException>().RetryTimes(3);
    }).StartAsync();

    Console.WriteLine(withRule ? "With OnException<TimeoutException>().RetryTimes(3):" : "With no rule:");
    await using var scope = host.Services.CreateAsyncScope();
    var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

    await SayAsync("StreamAsync, fails once ", 1, async () =>
    {
        var got = 0;
        await foreach (var _ in bus.StreamAsync<int>(new CountTo(3))) got++;
        return $"ended well, with {got} of 3 items";
    });
    await SayAsync("InvokeAsync, fails once ", 1, async () => $"answered {await bus.InvokeAsync<int>(new CountOnce(3))}");
}

async Task SayAsync(string what, int failures, Func<Task<string>> call)
{
    (CountHandler.Runs, CountHandler.Failures) = (0, failures);
    string saw;
    try
    {
        saw = await call();
    }
    catch (Exception e)
    {
        saw = $"threw {e.GetType().Name}";
    }

    Console.WriteLine($"  {what}: the caller's call {saw}; the handler ran {CountHandler.Runs} time(s)");
}

public record CountTo(int Last);

public record CountOnce(int Last);

public static class CountHandler
{
    public static int Runs, Failures;

    // It loads something first, and then returns its stream
    public static async Task<IAsyncEnumerable<int>> Handle(CountTo request)
    {
        await LoadAsync();
        return Numbers(request.Last);
    }

    public static async Task<int> Handle(CountOnce request)
    {
        await LoadAsync();
        return request.Last;
    }

    private static async Task LoadAsync()
    {
        await Task.Yield();
        if (++Runs <= Failures) throw new TimeoutException("The database is away");
    }

    private static async IAsyncEnumerable<int> Numbers(int last)
    {
        for (var i = 1; i <= last; i++)
        {
            await Task.Yield();
            yield return i;
        }
    }
}
