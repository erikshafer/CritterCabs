using System.Text.Json.Nodes;
using Bobcat;
using Bobcat.Engine;
using Bobcat.Runtime;
using CritterCabs.Contracts;
using Grpc.Core;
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

    /// <summary>Stands in for Dispatch, which has specs of its own</summary>
    protected FakeDispatch Dispatch { get; } = fleet.Dispatch;

    /// <summary>Lets a save fail, as it does when PostgreSQL stops</summary>
    protected NextSave NextSave { get; } = fleet.NextSave;

    private RpcException? _refusal;

    [Before(Test)]
    public Task ForgetTheSpecBefore()
    {
        Dispatch.Forget();
        (NextSave.Fails, NextSave.More) = (null, 0);
        return ResetAsync();
    }

    /// <summary>A gRPC call that Fleet is to refuse. One that it takes is handed in as a message instead, by its spec</summary>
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

    [StepText("Dispatch hears yes")]
    protected void ThenDispatchHears(CabYes yes)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch hears yes");
        Check("yes", yes, Dispatch.Yeses.Count == 1 ? Dispatch.Yeses[0] : null);
        Check("noes", 0, Dispatch.Nos.Count);
    }

    [StepText("Dispatch hears no")]
    protected void ThenDispatchHears(CabNo no)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch hears no");
        Check("no", no, Dispatch.Nos.Count == 1 ? Dispatch.Nos[0] : null);
        Check("yeses", 0, Dispatch.Yeses.Count);
    }

    [StepText("Dispatch hears of the pick-up")]
    protected void ThenDispatchHears(CabPickUp pickUp)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch hears of the pick-up");
        Check("pick-up", pickUp, Dispatch.PickUps.Count == 1 ? Dispatch.PickUps[0] : null);
        Check("yeses and noes", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count);
    }

    [StepText("Dispatch hears of the drop-off")]
    protected void ThenDispatchHears(CabDropOff dropOff)
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch hears of the drop-off");
        Check("drop-off", dropOff, Dispatch.DropOffs.Count == 1 ? Dispatch.DropOffs[0] : null);
        Check("yeses, noes and pick-ups", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count);
    }

    [StepText("Dispatch hears nothing")]
    protected void ThenDispatchHearsNothing()
    {
        using var step = ScenarioRecorder.Step("Then", "Dispatch hears nothing");
        Check("yeses, noes, pick-ups and drop-offs", 0, Dispatch.Yeses.Count + Dispatch.Nos.Count + Dispatch.PickUps.Count + Dispatch.DropOffs.Count);
    }

    protected static void Check<T>(string name, T expected, object? actual) => ScenarioRecorder.RecordCell(
        new CellResult(name, Equals(expected, actual) ? ResultStatus.success : ResultStatus.failed) { Expected = $"{expected}", Actual = $"{actual}" });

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
