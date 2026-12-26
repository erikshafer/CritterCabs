using Bobcat;
using Bobcat.Engine;
using Bobcat.Runtime;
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

    [Before(Test)]
    public Task ForgetTheSpecBefore()
    {
        Fleet.Forget();
        NextSave.Fails = null;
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

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
