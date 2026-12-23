using Bobcat;
using Bobcat.Engine;
using JasperFx.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Bobcat;

namespace Spike06.Specs;

// What every spec here shares. Its own steps act on the caller, and Other's on the other service
public abstract class PairSpec : WolverineSpec
{
    protected PairSpec(Pair pair) : base(pair.Caller)
    {
        Pair = pair;
        Other = new WolverineScenario(pair.Other);
        Timeout = Other.Timeout = 15.Seconds();
    }

    protected Pair Pair { get; }
    protected WolverineScenario Other { get; }
    protected Guid Cab { get; } = Guid.NewGuid();
    protected Guid Ride { get; } = Guid.NewGuid();

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }

    protected void Line(string measure, int repeat, string what, string shape = "") => Line(measure, Pair.Shape + shape, repeat.ToString(), what);

    public static void Line(string measure, string shape, string repeat, string what)
    {
        lock (typeof(PairSpec))
        {
            // Not Console, which TUnit keeps for the test's own output
            using var output = new StreamWriter(Console.OpenStandardOutput());
            output.WriteLine($"{measure} | {shape} | {repeat} | {what}");
        }
    }

    protected async Task GivenACabAndARideAsync()
    {
        await GivenEvents<Cab>(Cab, new ShiftStarted(Cab, "Ann"));
        await Other.GivenEvents<Ride>(Ride, new RideRequested(Ride, "Bo"));
    }

    // Whether a Then step passes. It runs on a thread the recorded spec does not reach, so that a step tried for a line is
    // not part of the spec, and a wrong is thrown
    protected static string Says(string step, Action then)
    {
        var passes = true;
        var thread = new Thread(() =>
        {
            try
            {
                then();
            }
            catch (Exception)
            {
                passes = false;
            }
        });
        thread.UnsafeStart();
        thread.Join();
        return $"{step} {(passes ? "passes" : "fails")}";
    }

    protected static Notes NotesOf(IHost host) => host.Services.GetRequiredService<Notes>();

    protected static string Noted(IHost host, string what) => Join(NotesOf(host).Of(what));

    protected static async Task<object[]> StreamAsync(IHost host, Guid id)
    {
        await using var session = host.Services.GetRequiredService<IDocumentStore>().LightweightSession();
        return [.. (await session.Events.FetchStreamAsync(id)).Select(x => x.Data)];
    }

    // The names of a stream's events, after those the spec put there
    protected static async Task<string> EventsAsync(IHost host, Guid id) => Join((await StreamAsync(host, id)).Skip(1).Select(x => x.GetType().Name));

    protected async Task<string> BothAsync() => $"cab: {await EventsAsync(Pair.Caller, Cab)}; ride: {await EventsAsync(Pair.Other, Ride)}";

    protected static async Task<bool> WithinAsync(TimeSpan time, Func<Task<bool>> condition)
    {
        for (var until = DateTime.UtcNow + time; DateTime.UtcNow < until; await Task.Delay(50))
            if (await condition()) return true;
        return await condition();
    }

    protected static string Join(IEnumerable<string> names) => string.Join(", ", names) is { Length: > 0 } all ? all : "none";
}
