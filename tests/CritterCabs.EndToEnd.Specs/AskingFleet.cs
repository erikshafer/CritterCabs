using CritterCabs.Dispatch.CabRide;
using CritterCabs.Fleet.CabShift;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.Runtime;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// Dispatch asks Fleet for a free cab, over a real connection. What Fleet answers is held by the specs of Find a free cab.
/// Here it is what crosses.
/// </summary>
[ClassDataSource<BothServices>(Shared = SharedType.PerTestSession)]
[NotInParallel]
public class AskingFleet(BothServices services)
{
    private readonly Guid _ride = Guid.CreateVersion7();

    [Before(Test)]
    public async Task ForgetTheCabs()
    {
        await Store.Advanced.ResetAllData();
        services.CorrelationIds.Clear();
    }

    [Test]
    public async Task The_answer_names_the_cab()
    {
        var cab = await StartShiftAsync(12, "Harbour");

        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [], []))).IsEqualTo(new FleetAnswered(_ride, new CabFound(cab, 12)));
    }

    [Test]
    public async Task Both_lists_of_cabs_arrive()
    {
        var saidNo = await StartShiftAsync(12, "Harbour");
        var askedAlready = await StartShiftAsync(7, "Harbour");
        var other = await StartShiftAsync(9, "Airport");

        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [saidNo], [askedAlready])))
            .IsEqualTo(new FleetAnswered(_ride, new CabFound(other, 9)));
        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [saidNo, other], [askedAlready])))
            .IsEqualTo(new FleetAnswered(_ride, new CabFound(askedAlready, 7)));
    }

    [Test]
    public async Task No_free_cab_is_an_answer_too() =>
        await Assert.That(await AskAsync(new AskForCab(_ride, "Harbour", [], []))).IsEqualTo(new FleetAnswered(_ride, null));

    // One call can't show it, since the first id is right and then sticks (spike 6)
    [Test]
    public async Task Each_call_carries_the_correlation_id_of_its_own_message()
    {
        await AskAsync(new AskForCab(_ride, "Harbour", [], []), "one");
        await AskAsync(new AskForCab(_ride, "Harbour", [], []), "two");

        await Assert.That(services.CorrelationIds.ToArray()).IsEquivalentTo(["one", "two"]);
    }

    private IDocumentStore Store => services.Fleet.Services.GetRequiredService<IDocumentStore>();

    private Task<FleetAnswered> AskAsync(AskForCab ask, string? correlationId = null)
    {
        var bus = new MessageBus(services.Dispatch.Services.GetRequiredService<IWolverineRuntime>());
        if (correlationId is not null) bus.CorrelationId = correlationId;
        return bus.InvokeAsync<FleetAnswered>(ask)!;
    }

    private async Task<Guid> StartShiftAsync(int number, string zone)
    {
        var cab = Guid.CreateVersion7();
        await using var session = Store.LightweightSession();
        session.Events.StartStream<Cab>(cab,
            new CabCommissioned(cab, number, DateTimeOffset.UtcNow),
            new ShiftStarted(cab, number, Guid.CreateVersion7(), Guid.CreateVersion7(), number, zone, DateTimeOffset.UtcNow));
        await session.SaveChangesAsync();
        return cab;
    }
}
