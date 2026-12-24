using Bobcat;
using CritterCabs.Dispatch.CabRide;
using JasperFx.Events.EventModeling;

[assembly: EventModelName("Dispatch")]

namespace CritterCabs.Dispatch.Specs;

public class EventModelAudit
{
    // Fails when a spec here is not in the model, when the model has a spec that is not here, or when the two put a spec
    // on different slices
    [Test]
    public async Task The_model_and_the_specs_name_the_same_specs()
    {
        var model = new EventModelBuilder();
        new CabRideModel().Configure(model);

        var audit = SpecIdentityAudit.Compare(model.Build("Dispatch"), typeof(EventModelAudit).Assembly);

        await Assert.That(audit.Drifted).IsFalse().Because(audit.Report());
    }
}
