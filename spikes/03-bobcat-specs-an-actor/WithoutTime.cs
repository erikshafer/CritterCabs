using System.Diagnostics;
using Bobcat;
using Bobcat.Engine;
using Bobcat.TUnit;
using JasperFx.Core;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Wolverine;

namespace Spike03;

[BobcatFeature("A cab's shift"), BobcatScenario]
[ClassDataSource<SharedClockHost>(Shared = CabSpec.Hosts)]
public class Shift(SharedClockHost app) : CabSpec(app)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_on_shift_accepts_a_ride(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));

        var clock = Stopwatch.StartNew();
        await WhenReceived(new OfferRide(cab, "R1"));
        var took = clock.ElapsedMilliseconds;

        ThenEvents(new RideAccepted(cab, "R1", "Ann"));

        var queue = LastAct.Session?.Executed.Envelopes().FirstOrDefault()?.Destination;
        Line(1, "A", repeat, $"the act appended {Bare(LastAct.NewEvents.Select(x => x.Data), cab)}; {Says("ThenEvents", () => ThenEvents(new RideAccepted(cab, "R1", "Ann")))}; ran on {Trim(queue)}; {took} ms");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_busy_cab_accepts_a_ride_once_it_is_free(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));

        // Ahead of the act in the cab's mailbox, and not part of the spec
        await using var scope = Host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IMessageBus>().SendAsync(new Dawdle(cab, 500));

        var clock = Stopwatch.StartNew();
        await WhenReceived(new OfferRide(cab, "R1"));
        var took = clock.ElapsedMilliseconds;

        ThenEvents(new RideAccepted(cab, "R1", "Ann"));
        Line(1, "A, mailbox busy for 500 ms", repeat, $"the act appended {Bare(LastAct.NewEvents.Select(x => x.Data), cab)}; {took} ms");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_starts_its_shift(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenNoEventsFor<Cab>(cab);
        await WhenReceived(new StartShift(cab, "Ann"));
        ThenEvents(new ShiftStarted(cab, "Ann"));
        Line(1, "A, no events", repeat, $"the act appended {Bare(LastAct.NewEvents.Select(x => x.Data), cab)}; {Says("ThenEvents", () => ThenEvents(new ShiftStarted(cab, "Ann")))}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_off_shift_refuses_a_ride(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new CabCommissioned(cab));
        await RefusesAsync("A", repeat, cab);
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_with_no_events_refuses_a_ride(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenNoEventsFor<Cab>(cab);
        await RefusesAsync("A, no events", repeat, cab);
    }

    private async Task RefusesAsync(string shape, int repeat, Guid cab)
    {
        var clock = Stopwatch.StartNew();
        await WhenReceived(new OfferRide(cab, "R1"));
        var took = clock.ElapsedMilliseconds;

        ThenRefusedWith<CabNotOnShiftException>();
        ThenNoEvents();

        Line(2, shape, repeat, $"the act saw {LastAct.Error?.GetType().Name ?? "no error"}; {Says("ThenRefusedWith", () => ThenRefusedWith<CabNotOnShiftException>())}; "
            + $"{Says("ThenNoEvents", ThenNoEvents)}; tried {LastAct.Attempts} time(s); {Says("ThenDeadLettered", () => ThenDeadLettered<OfferRide>())}; {await DeadLettersAsync()}; {took} ms");
    }

    private async Task<string> DeadLettersAsync()
    {
        var id = LastAct.Session?.AllRecordsInOrder().Select(x => x.Envelope).FirstOrDefault(x => x?.Message is OfferRide)?.Id ?? Guid.Empty;
        await using var connection = new NpgsqlConnection(app.Database.Connection);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"select count(*) from {app.Schema}.wolverine_dead_letters where id = $1", connection);
        command.Parameters.AddWithValue(id);
        return $"rows in wolverine_dead_letters {await command.ExecuteScalarAsync()}";
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_boarding_is_told_to_dispatch(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new BoardPassenger(cab, "R1"));
        ThenEvents(new PassengerBoarded(cab, "R1"));
        ThenMessageSent(new TellDispatch(cab, "R1"));
        Line(3, "A", repeat, $"the act appended {Bare(LastAct.NewEvents.Select(x => x.Data), cab)} and sent {Bare(LastAct.MessagesSent, cab)}; "
            + $"{Says("ThenEvents", () => ThenEvents(new PassengerBoarded(cab, "R1")))}; {Says("ThenMessageSent", () => ThenMessageSent(new TellDispatch(cab, "R1")))}; {Says("ThenHandled", ThenHandled<TellDispatch>)}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
#if !CLOCK_IN_PARALLEL
    [NotInParallel(SharedClockKey)]
#endif
    public async Task a_pickup_has_a_deadline(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        var from = DateTimeOffset.UtcNow;
        await WhenReceived(new HeadToPickup(cab, "R1", 15));

        // What CritterCabs would want to write
        ThenEvents(new HeadedToPickup(cab, "R1"));
        ThenMessageScheduled<PickupOverdue>(15.Minutes());

        var found = await Registry.FindAsync(Uri(cab));
        Line(4, "A", repeat, $"{Says("ThenMessageScheduled", () => ThenMessageScheduled<PickupOverdue>())}; {Says("ThenMessageSent", () => ThenMessageSent<PickupOverdue>())}; "
            + $"{Says("ThenHandled", ThenHandled<PickupOverdue>)}; {Says("ThenNoMessageScheduled", ThenNoMessageScheduled<PickupOverdue>)}; "
            + $"the registry has: {await RemindersAsync(cab, from)}; the cab is {found?.Record.Status.ToString() ?? "not registered"}, in memory: {found?.LoadedOnThisNode}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
#if !CLOCK_IN_PARALLEL
    [NotInParallel(SharedClockKey)]
#endif
    public async Task a_pickup_has_a_deadline_in_the_registry(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));
        await ThenReminderIsSet(cab, "pickup-deadline");
        Line(4, "A, a step of the spike's own", repeat, "the spec reads the reminder from IActorRegistry, and passes");
    }

    // Bobcat has no step for a reminder
    private async Task ThenReminderIsSet(Guid cab, string name)
    {
        using var step = ScenarioRecorder.Step("Then", $"the reminder \"{name}\" is set");
        SpecAssert.Fact((await Registry.RemindersAsync(Uri(cab))).Any(x => x.Name == name), $"the cab has no reminder \"{name}\"");
    }

    private static string Trim(Uri? queue) => queue is null ? "nothing" : $"{queue.Scheme}://{queue.Host.TrimEnd("0123456789".ToCharArray())}";

    // Without the cab's id, which would differ on every line
    private static string Bare(IEnumerable<object> all, Guid cab) => Names(all).Replace($"CabId = {cab}, ", "").Replace(" { ", "(").Replace(" }", ")").Replace(" = ", ": ");
}
