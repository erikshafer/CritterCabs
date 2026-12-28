using CritterCabs.Contracts;

namespace CritterCabs.Simulator;

/// <summary>
/// A customer with a phone, who asks for one ride after another and looks how each one stands. A few cancel, some of them with the
/// cab on its way.
/// </summary>
public class Customer(Company company, Tally tally)
{
    public async Task AskForRidesAsync(CancellationToken closed, CancellationToken stop)
    {
        while (true)
        {
            try { await Task.Delay(Chance.Seconds(1, 20), closed); }
            catch (OperationCanceledException) { return; }

            await RideAsync(stop);
        }
    }

    private async Task RideAsync(CancellationToken stop)
    {
        // One id for the ride, however often the request is sent. A new id for each try would bring two cabs
        var (rideId, zone) = (Guid.CreateVersion7(), Chance.Zone());
        await company.DispatchAsync(HttpMethod.Post, "/rides", new { rideId, zone, address = $"{Random.Shared.Next(1, 100)} {zone} Street" }, stop);
        tally.Asked(rideId);

        var cancelsAt = Chance.Of(4, 6) switch { 0 => "Looking for a cab", 1 => "On the way", _ => null };
        while (true)
        {
            await Task.Delay(Chance.Seconds(1, 2), stop);
            var status = await company.StatusOfAsync(rideId, stop);
            tally.Saw(rideId, status);
            if (Tally.IsOver(status)) return;

            if (status == cancelsAt)
                await company.DispatchAsync(HttpMethod.Post, $"/rides/{rideId}/cancel", new { rideId, reason = CancelReasons.CustomerCancelled }, stop);
        }
    }
}
