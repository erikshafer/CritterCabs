using Aspire.Hosting.ApplicationModel;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// The simulator plays the drivers and the customers for a short while, as when someone starts it on Aspire's dashboard. It says
/// itself whether every ride has ended as it should, and its exit code is 0 only then.
/// </summary>
[ClassDataSource<ShortDay>(Shared = SharedType.PerClass)]
public class SimulatedDay(ShortDay company)
{
    [Test]
    public async Task Every_ride_ends_though_a_copy_of_Fleet_dies()
    {
        var start = await company.App.ResourceCommands.ExecuteCommandAsync("simulator", KnownResourceCommands.StartCommand);
        await Assert.That(start.Success).IsTrue();
        await company.App.ResourceNotifications.WaitForResourceAsync("simulator", KnownResourceStates.Running).WaitAsync(TimeSpan.FromSeconds(30));

        // By then the first rides are on their way
        await Task.Delay(TimeSpan.FromSeconds(15));
        await company.KillACopyOfFleetAsync();

        var end = await company.App.ResourceNotifications.WaitForResourceAsync("simulator", now => now.Snapshot.ExitCode is not null)
            .WaitAsync(TimeSpan.FromMinutes(20)); // Longer than the simulator itself waits, so that it can say what is wrong
        await Assert.That(end.Snapshot.ExitCode).IsEqualTo(0);
    }
}

public class ShortDay : Company
{
    protected override string[] Settings => ["--Simulator:Seconds=25"];
}
