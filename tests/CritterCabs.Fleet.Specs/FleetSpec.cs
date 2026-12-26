using System.Text.Json.Nodes;
using Bobcat;
using Bobcat.Engine;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Wolverine.Bobcat.Http;

namespace CritterCabs.Fleet.Specs;

/// <summary>
/// What every spec of Fleet shares. They run one at a time, since they have one host, and one clock, between them.
/// </summary>
[NotInParallel("Fleet")]
public abstract class FleetSpec(FleetHost fleet) : WolverineHttpSpec(fleet.Host)
{
    /// <summary>Fleet's gRPC calls, as Dispatch makes them, but in memory</summary>
    protected FleetCalls.FleetCallsClient Calls { get; } = fleet.Calls();

    [Before(Test)]
    public Task ForgetTheSpecBefore() => ResetAsync();

    /// <summary>A refusal that carries an id. The steps that come with Wolverine check only its reason and its status</summary>
    [StepText("the refusal gives the {name} {id}")]
    protected async Task ThenTheRefusalGives(string name, Guid id)
    {
        using var step = ScenarioRecorder.Step("Then", $"the refusal gives the {name}");
        var given = (await LastResponse!.ReadAsJsonAsync<JsonObject>())?[name]?.ToString();
        ScenarioRecorder.RecordCell(new CellResult(name, given == id.ToString() ? ResultStatus.success : ResultStatus.failed)
        {
            Expected = id.ToString(), Actual = given
        });
    }

    // Bobcat.TUnit 1.5.2 does not fail a test whose steps found a wrong, so the spec does (JasperFx/bobcat#991)
    [After(Test)]
    public void FailOnAWrongStep()
    {
        if (ScenarioRecorder.Current?.GatheredFailures() is { Length: > 0 } failures) throw new SpecAssertionException(failures);
    }
}
