using JasperFx;
using JasperFx.CodeGeneration;
using Wolverine.Configuration;
using Wolverine.ErrorHandling;
using Wolverine.Persistence.Sagas;
using Wolverine.Runtime.Handlers;

namespace Spike10.Fleet;

// As src/CritterCabs.Fleet/Features/CabShift/TryAgainAfterAClash.cs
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
