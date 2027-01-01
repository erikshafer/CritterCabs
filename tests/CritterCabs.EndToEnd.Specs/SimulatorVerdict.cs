using CritterCabs.Contracts;
using CritterCabs.Simulator;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>What the simulator says at the end of a day. The day itself is run in <see cref="SimulatedDay"/>.</summary>
public class SimulatorVerdict
{
    [Test]
    [Arguments("Dropped off", true)]
    [Arguments("No cab found", false)]
    [Arguments("Cancelled", false)]
    public async Task All_is_well_only_when_a_customer_was_driven(string status, bool isWell)
    {
        var tally = new Tally();
        foreach (var (rideId, end) in new[] { (Guid.NewGuid(), "No cab found"), (Guid.NewGuid(), status) })
        {
            tally.Asked(rideId);
            tally.Saw(rideId, end);
        }
        await Assert.That(tally.Verdict()).IsEqualTo(isWell);
    }

    [Test]
    public async Task A_ride_in_two_cabs_is_said_at_once_and_when_the_day_is_stopped()
    {
        var tally = new Tally();
        var screen = new ScreenShown { RideId = $"{Guid.NewGuid()}" };
        tally.OnBoard(1, screen);
        await Assert.That(tally.Stopped()).IsTrue();

        tally.OnBoard(2, screen);
        await Assert.That(TestContext.Current!.GetStandardOutput()).Contains($"WRONG: Ride {screen.RideId} is in cab 1 and in cab 2");
        await Assert.That(tally.Stopped()).IsFalse();
    }

    [Test]
    public async Task A_day_without_a_ride_is_not_well() => await Assert.That(new Tally().Verdict()).IsFalse();
}
