using System.Collections.Concurrent;
using Grpc.Core;

namespace Spike08.Run;

// One call, as Dispatch sees it: when it was made, how long it took, which copy answered or what went wrong
public record Call(int Number, DateTimeOffset At, TimeSpan Took, string? Copy, string? Error);

// Ten calls a second, whether the last ones were answered or not
public static class Traffic
{
    public static async Task<Call[]> RunAsync(FleetCalls.FleetCallsClient fleet, double seconds, int firstNumber)
    {
        var (start, calls) = (DateTimeOffset.UtcNow, new List<Task<Call>>());
        for (var call = 0; call < seconds * 10; call++)
        {
            var wait = start.AddMilliseconds(call * 100) - DateTimeOffset.UtcNow;
            if (wait > TimeSpan.Zero) await Task.Delay(wait);
            calls.Add(OnceAsync(fleet, firstNumber + call));
        }

        return await Task.WhenAll(calls);
    }

    public static async Task<Call> OnceAsync(FleetCalls.FleetCallsClient fleet, int number)
    {
        var at = DateTimeOffset.UtcNow;
        try
        {
            var answer = await fleet.AskAsync(new Question { Number = number }, deadline: DateTime.UtcNow.AddSeconds(5));
            return new Call(number, at, DateTimeOffset.UtcNow - at, answer.Copy, null);
        }
        catch (RpcException e)
        {
            Details.AddOrUpdate($"{e.StatusCode}: {e.Status.Detail}", 1, (_, times) => times + 1);
            return new Call(number, at, DateTimeOffset.UtcNow - at, null, $"{e.StatusCode}");
        }
    }

    // What the errors said, over the whole run
    public static readonly ConcurrentDictionary<string, int> Details = new();
}
