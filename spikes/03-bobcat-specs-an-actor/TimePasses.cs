using Bobcat;
using Bobcat.TUnit;
using JasperFx.Core;

namespace Spike03;

[BobcatFeature("Time passes, on Bobcat's shared clock"), BobcatScenario]
#if !CLOCK_IN_PARALLEL
[NotInParallel(SharedClockKey)]
#endif
[ClassDataSource<SharedClockHost>(Shared = CabSpec.Hosts)]
public class SharedClock(SharedClockHost app) : CabSpec(app)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_pickup_is_missed_when_its_deadline_passes(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));
        await WhenTimePasses(16.Minutes());
        var saved = await CountAsync<PickupMissed>(cab);

        ThenHandled<PickupOverdue>();
        ThenEvents(new PickupMissed(cab, "R1"));

        var steps = $"{Says("ThenHandled", ThenHandled<PickupOverdue>)}; {Says("ThenEvents", () => ThenEvents(new PickupMissed(cab, "R1")))}";
        var step = HandledInTheStep<PickupOverdue>(cab);
        Line(5, "A", repeat, $"{step}; {steps}; PickupMissed in the stream: {saved} when the step ended, {await MissedWithinTwoPollsAsync(cab)} within 2.5 s more");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_pickup_is_not_missed_a_second_before_its_deadline(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));
        await WhenTimePasses(15.Minutes() - 1.Seconds());

        ThenNotHandled<PickupOverdue>();
        ThenNoEvents();

        var step = HandledInTheStep<PickupOverdue>(cab);
        Line(5, "A, a second short", repeat, $"{step}; PickupMissed in the stream within 2.5 s more: {await MissedWithinTwoPollsAsync(cab)}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_checks_in_every_minute(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenNoEventsFor<ReportingCab>(cab);
        await WhenReceived(new StartReportingShift(cab));
        await WhenTimePasses(TimeSpan.FromMinutes(3.5));
        var saved = await CountAsync<CheckedIn>(cab);

        ThenEvents(new CheckedIn(cab), new CheckedIn(cab), new CheckedIn(cab));

        var step = HandledInTheStep<CheckIn>(cab);
        await Task.Delay(TwoPolls);
        Line(6, "A", repeat, $"{step}; CheckedIn in the stream: {saved} when the step ended, {await CountAsync<CheckedIn>(cab)} after 2.5 s more");
    }

    // The Given a spec would want: a cab already on shift when the minutes pass
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_given_on_shift_has_no_check_in(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<ReportingCab>(cab, new ReportingShiftStarted(cab));
        await WhenReceived(new ReportPosition(cab));
        Line(6, "A, the shift given as an event", repeat, $"after a message to the cab, the registry has: {await RemindersAsync(cab, DateTimeOffset.UtcNow, "reporting-cab")}");
    }
}

[BobcatFeature("Time passes, on the host's own clock"), BobcatScenario]
[ClassDataSource<OwnClockHost>(Shared = CabSpec.Hosts)]
public class OwnClock(OwnClockHost app) : CabSpec(app)
{
    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_pickup_is_missed_when_its_deadline_passes(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));
        await WhenTracked("16 minutes pass", Pass(16.Minutes()), x => x.WaitForExecutionOf<PickupOverdue>());
        var saved = await CountAsync<PickupMissed>(cab);

        ThenHandled<PickupOverdue>();
        ThenEvents(new PickupMissed(cab, "R1"));

        Line(5, "B", repeat, $"{HandledInTheStep<PickupOverdue>(cab)}; {Says("ThenHandled", ThenHandled<PickupOverdue>)}; "
            + $"{Says("ThenEvents", () => ThenEvents(new PickupMissed(cab, "R1")))}; PickupMissed in the stream when the step ended: {saved}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_pickup_is_not_missed_a_second_before_its_deadline(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenEvents<Cab>(cab, new ShiftStarted(cab, "Ann"));
        await WhenReceived(new HeadToPickup(cab, "R1", 15));

        // There is no message to wait for, so the act waits out two polls of the slots
        await WhenTracked("14 minutes and 59 seconds pass", async () =>
        {
            app.Clock.Advance(15.Minutes() - 1.Seconds());
            await Task.Delay(TwoPolls);
        });

        ThenNotHandled<PickupOverdue>();
        ThenNoEvents();
        Line(5, "B, a second short", repeat, $"{HandledInTheStep<PickupOverdue>(cab)}; PickupMissed in the stream: {await CountAsync<PickupMissed>(cab)}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_checks_in_every_minute(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenNoEventsFor<ReportingCab>(cab);
        await WhenReceived(new StartReportingShift(cab));
        await WhenTracked("3 and a half minutes pass", async () =>
        {
            app.Clock.Advance(TimeSpan.FromMinutes(3.5));
            await Task.Delay(TwoPolls);
        });

        ThenEvents(new CheckedIn(cab), new CheckedIn(cab), new CheckedIn(cab));
        Line(6, "B", repeat, $"{HandledInTheStep<CheckIn>(cab)}; CheckedIn in the stream: {await CountAsync<CheckedIn>(cab)}");
    }

    [Test, Arguments(1), Arguments(2), Arguments(3)]
    public async Task a_cab_checks_in_minute_by_minute(int repeat)
    {
        var cab = Guid.NewGuid();
        await GivenNoEventsFor<ReportingCab>(cab);
        await WhenReceived(new StartReportingShift(cab));
        await WhenTracked("3 and a half minutes pass, one at a time", async () =>
        {
            for (var minute = 1; minute <= 3; minute++)
            {
                app.Clock.Advance(1.Minutes());
                for (var wait = 0; wait < 30 && await CountAsync<CheckedIn>(cab) < minute; wait++) await Task.Delay(100);
            }

            app.Clock.Advance(30.Seconds());
        });

        ThenEvents(new CheckedIn(cab), new CheckedIn(cab), new CheckedIn(cab));
        Line(6, "B, a minute at a time", repeat, $"{HandledInTheStep<CheckIn>(cab)}; CheckedIn in the stream: {await CountAsync<CheckedIn>(cab)}");
    }

    private Func<Task> Pass(TimeSpan time) => () =>
    {
        app.Clock.Advance(time);
        return Task.CompletedTask;
    };
}
