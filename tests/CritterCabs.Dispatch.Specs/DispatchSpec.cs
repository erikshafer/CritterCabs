using Bobcat;
using Bobcat.Engine;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Grpc.Core;
using Wolverine.Bobcat.Http;

namespace CritterCabs.Dispatch.Specs;

/// <summary>
/// What every spec of Dispatch shares. They run one at a time, since they have one host, and one clock, between them.
/// </summary>
[NotInParallel("Dispatch")]
public abstract class DispatchSpec(DispatchHost dispatch) : WolverineHttpSpec(dispatch.Host)
{
    /// <summary>Stands in for Fleet, which has specs of its own</summary>
    protected FakeFleet Fleet { get; } = dispatch.Fleet;

    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
    protected NextSave NextSave { get; } = dispatch.NextSave;

    /// <summary>Dispatch's gRPC calls, as Fleet makes them, but in memory</summary>
    protected DispatchCalls.DispatchCallsClient Calls { get; } = dispatch.Calls();

    private RpcException? _refusal;

    [Before(Test)]
    public Task ForgetTheSpecBefore()
    {
        Fleet.Forget();
        (NextSave.Fails, NextSave.Losses) = (null, 0);
        return ResetAsync();
    }

    /// <summary>When a message is due, to the second. The step that comes with Wolverine can't tell 30 seconds from 36</summary>
    [StepText("{message} is due at {due}")]
    protected void ThenDue(object message, DateTimeOffset due)
    {
        using var step = ScenarioRecorder.Step("Then", $"{message.GetType().Name} is due at {due:HH:mm:ss}");
        var found = LastAct.Session!.Scheduled.Envelopes().Where(scheduled => message.Equals(scheduled.Message)).ToArray();
        ScenarioRecorder.RecordCell(new CellResult("due", found.Length == 1 && found[0].ScheduledTime == due ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = $"{due:O}", Actual = found.Length == 0 ? "not scheduled" : string.Join(", ", found.Select(scheduled => $"{scheduled.ScheduledTime:O}"))
        });
    }

    /// <summary>A gRPC call that Dispatch is to refuse. One that it takes is handed in as a message instead, by its spec</summary>
    protected Task WhenCalled(string description, Func<Task> call) => WhenTracked(description, async () =>
    {
        try { await call(); }
        catch (RpcException e) { _refusal = e; }
    });

    [StepText("the call is refused: {reason}")]
    protected void ThenTheCallIsRefused(StatusCode status, string reason)
    {
        using var step = ScenarioRecorder.Step("Then", $"the call is refused: {reason}");
        Check("status", status, _refusal?.StatusCode);
        Check("reason", reason, _refusal?.Status.Detail);
    }

    [StepText("Dispatch asks Fleet {times} times")]
    protected void ThenDispatchAsks(int times)
    {
        using var step = ScenarioRecorder.Step("Then", $"Dispatch asks Fleet {times} times");
        Check("times", times, Fleet.Searches.Count);
    }

    protected static void Check<T>(string name, T expected, object? actual) => ScenarioRecorder.RecordCell(
        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
