using System.Diagnostics;
using Bobcat;
using Bobcat.Engine;
using JasperFx.Core;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Wolverine.Actors;
using Wolverine.Bobcat;

namespace Spike03;

// What every spec here shares: its cab's stream and reminders, read past Bobcat's steps, and the line it prints
public abstract class CabSpec(CabHost app) : WolverineSpec(app.Host)
{
    // A host for each spec. With -p:SharedHost=true all specs of one clock share a host, as Bobcat's documentation advises
#if SHARED_HOST
    public const SharedType Hosts = SharedType.PerTestSession;
#else
    public const SharedType Hosts = SharedType.None;
#endif

    // For specs that move Bobcat's shared clock, which is one clock for the whole process. -p:ClockInParallel=true takes
    // [NotInParallel] off them, apart from measure 7's
    protected const string SharedClockKey = "Bobcat's clock";

    // More than two polls of the slots, which look for due reminders once a second of real time
    protected static readonly TimeSpan TwoPolls = 2500.Milliseconds();

    protected CabHost Cabs => app;

    protected IActorRegistry Registry => Host.Services.GetRequiredService<IActorRegistry>();

    protected static Uri Uri(Guid id, string alias = "cab") => new($"actor://{alias}/{id}");

#if RESET_FIRST
    // With -p:ResetFirst=true. Measure 7's specs arrange their own resets
    [Before(Test)]
    public Task ResetFirst() => this is OneAfterAnother ? Task.CompletedTask : ResetAsync();
#endif

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }

    protected static void Line(int measure, string shape, int repeat, string what)
    {
        lock (typeof(CabSpec))
        {
            // Not Console, which TUnit keeps for the test's own output
            using var output = new StreamWriter(Console.OpenStandardOutput());
            output.WriteLine($"{measure} | {shape} | {repeat} | {what}");
        }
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

    protected async Task<object[]> StreamAsync(Guid id)
    {
        await using var session = Host.Services.GetRequiredService<IDocumentStore>().LightweightSession();
        return [.. (await session.Events.FetchStreamAsync(id)).Select(x => x.Data)];
    }

    protected async Task<int> CountAsync<T>(Guid id) => (await StreamAsync(id)).OfType<T>().Count();

    // How often a message was handled inside the last step, for this cab and for any other
    protected string HandledInTheStep<T>(Guid id)
    {
        var all = LastAct.Session?.Executed.Envelopes().Where(x => x.Message is T).ToArray() ?? [];
        var own = all.Count(x => x.SagaId == id.ToString());
        return $"handled in the step {own}" + (all.Length > own ? $" (and {all.Length - own} for other cabs)" : "");
    }

    protected async Task<string> RemindersAsync(Guid id, DateTimeOffset from, string alias = "cab")
    {
        var reminders = await Registry.RemindersAsync(Uri(id, alias));
        return reminders.Count == 0
            ? "none"
            : string.Join(", ", reminders.Select(x => $"{x.Name}, {(x.IsOnce ? "once" : "every " + x.Interval)}, due in {(x.NextDue - from).TotalMinutes:0.0} min"));
    }

    protected async Task<string> InMemoryAsync(Guid id) =>
        await Registry.FindAsync(Uri(id)) is { } found ? (found.LoadedOnThisNode ? "in memory" : "not in memory") : "not in the registry";

    // Waits for the cab to miss its pickup, for two polls at most, and says how often it did
    protected async Task<int> MissedWithinTwoPollsAsync(Guid id)
    {
        for (var wait = Stopwatch.StartNew(); wait.Elapsed < TwoPolls && await CountAsync<PickupMissed>(id) == 0;) await Task.Delay(100);
        return await CountAsync<PickupMissed>(id);
    }

    protected static string Names(IEnumerable<object> events) => string.Join(", ", events) is { Length: > 0 } names ? names : "none";
}
