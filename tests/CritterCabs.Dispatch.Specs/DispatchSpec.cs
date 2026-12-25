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
    [Before(Test)]
    public Task ForgetTheSpecBefore() => ResetAsync();

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
