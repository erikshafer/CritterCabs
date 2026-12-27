using JasperFx;
using JasperFx.CodeGeneration;
using Wolverine.Configuration;
using Wolverine.ErrorHandling;
using Wolverine.Persistence.Sagas;
using Wolverine.Runtime.Handlers;

namespace CritterCabs.Fleet.CabShift;

/// <summary>
/// Two copies of Fleet can hold one cab for a moment, when one of them stood still and was taken for dead. Only one can save. The
/// other handles its message again, with the cab as it is then, until it works.
/// <para>
/// Wolverine gives an actor's message one more try, and the next clash puts it with the dead letters, a driver's yes too. That
/// rule comes before any in Program.cs, so this one has to be set on the cab's messages themselves. It can go to Program.cs once
/// JasperFx/wolverine issue 7023 is fixed.
/// </para>
/// </summary>
public class TryAgainAfterAClash : IHandlerPolicy
{
    public void Apply(IReadOnlyList<HandlerChain> chains, GenerationRules rules, IServiceContainer container)
    {
        foreach (var chain in chains.OfType<SagaChain>().Where(chain => chain.SagaType == typeof(Cab)))
            chain.OnException<ConcurrencyException>()
                .RetryWithCooldown(TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250), TimeSpan.FromSeconds(1))
                .Then.ScheduleRetryIndefinitely(TimeSpan.FromSeconds(5));
    }
}
