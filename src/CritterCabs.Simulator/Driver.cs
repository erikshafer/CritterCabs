using CritterCabs.Contracts;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace CritterCabs.Simulator;

/// <summary>
/// One driver, who drives one cab. The driver goes by the terminal's screen alone, and does what it asks for. An answer says only
/// that a command is saved, so what doesn't show on the screen within 2 seconds is sent again.
/// </summary>
public class Driver(Company company, Tally tally, int number)
{
    private static readonly TimeSpan BeforeItIsSentAgain = TimeSpan.FromSeconds(2);

    private readonly Guid _terminalId = Guid.CreateVersion7();
    private Guid _cabId, _driverId, _shiftId;
    private Terminal _terminal = null!;

    /// <summary>The driver goes home after this many rides, and comes back for another shift</summary>
    private int _ridesLeft;

    /// <summary>A start has been sent, and the screen doesn't show it yet. It can still count</summary>
    private bool _starting;

    /// <summary>What the driver has made up their mind to do about the screen as it is</summary>
    private int _mind;

    public async Task WorkAsync(CancellationToken home, CancellationToken stop)
    {
        // The office's part. An earlier run may have done it already, and the refusal then gives the id
        _cabId = await IdAsync("/cabs", new { cabNumber = number, sentAt = Now }, "cabId");
        _driverId = await IdAsync("/drivers", new { driverNumber = number, sentAt = Now }, "driverId");
        await company.FleetAsync(HttpMethod.Put, $"/cabs/{_cabId}/terminal", new { cabId = _cabId, terminalId = _terminalId, sentAt = Now }, stop);

        // It may also have left the cab on shift
        if (await company.ShiftOfAsync(_cabId, stop) is { } shiftId) TakeShift(shiftId);

        using var off = CancellationTokenSource.CreateLinkedTokenSource(stop);
        _terminal = new Terminal(company.Terminals, _cabId, tally);
        var watching = _terminal.WatchAsync(off.Token);

        ScreenShown? screen = null;
        while (screen is not { Status: "Off shift" } || _starting || !home.IsCancellationRequested)
        {
            var next = await _terminal.NextAsync(screen, BeforeItIsSentAgain, stop);
            var isNew = !Equals(next, screen);
            if (isNew && screen is { Status: "On board" }) tally.DroppedOff(number, screen);

            screen = next;
            if (screen is not null) await DoAsync(screen, isNew, home.IsCancellationRequested, stop);
        }

        await off.CancelAsync();
        await watching;

        async Task<Guid> IdAsync(string path, object command, string id)
        {
            var answer = await company.FleetAsync(HttpMethod.Post, path, command, stop);
            return (answer.IsYes ? answer.Body : answer.Body.GetProperty(id)).GetGuid();
        }
    }

    private async Task DoAsync(ScreenShown screen, bool isNew, bool home, CancellationToken stop)
    {
        var leaves = home || _ridesLeft <= 0;
        switch (screen.Status)
        {
            case "Off shift":
                if (isNew)
                {
                    _starting = false;
                    TakeShift(Guid.CreateVersion7());
                    await Task.Delay(Chance.Seconds(0, 5), stop);
                }
                if (home && !_starting) break;

                _starting = true;
                await SendAsync(new ShiftStart
                {
                    CabId = $"{_cabId}", ShiftId = $"{_shiftId}", DriverId = $"{_driverId}", TerminalId = $"{_terminalId}", Zone = Chance.Zone(), SentAt = Now.ToTimestamp()
                }, (fleet, start, options) => fleet.StartShiftAsync(start, options));
                break;

            case "Free":
                _starting = false;
                if (isNew && screen.HasNotice) tally.LostRide(number, screen);
                if (leaves)
                    await SendAsync(new ShiftEnd { CabId = $"{_cabId}", ShiftId = $"{_shiftId}", SentAt = Now.ToTimestamp() }, (fleet, end, options) => fleet.EndShiftAsync(end, options));
                else if (isNew)
                    await SendAsync(new CabPosition { CabId = $"{_cabId}", ShiftId = $"{_shiftId}", Zone = Chance.Zone(), SentAt = Now.ToTimestamp() }, (fleet, position, options) => fleet.EnterZoneAsync(position, options));
                break;

            case "Offer":
                if (isNew)
                {
                    _mind = leaves ? 1 : Chance.Of(80, 15); // Yes, no, or no answer at all
                    await Task.Delay(Chance.Seconds(0.5, 3), stop);
                    if (!_terminal.Shows(screen)) break;
                    tally.Answered(number, screen, _mind);
                }
                if (_mind == 0)
                    await SendAsync(new DriverYes { CabId = $"{_cabId}", OfferId = screen.OfferId, SentAt = Now.ToTimestamp() }, (fleet, yes, options) => fleet.AcceptOfferAsync(yes, options));
                else if (_mind == 1)
                    await SendAsync(new DriverNo { CabId = $"{_cabId}", OfferId = screen.OfferId, SentAt = Now.ToTimestamp() }, (fleet, no, options) => fleet.DeclineOfferAsync(no, options));
                break;

            case "On the way":
                if (isNew)
                {
                    tally.OnTheWay(number, screen);
                    _mind = Chance.Of(93, 4); // The customer is there, or isn't, or the cab breaks down
                    await _terminal.NextAsync(screen, Chance.Seconds(2, 8), stop);
                    if (!_terminal.Shows(screen)) break; // The customer has cancelled
                }
                if (_mind == 0)
                    await SendAsync(new DriverPickUp { CabId = $"{_cabId}", RideId = screen.RideId, SentAt = Now.ToTimestamp() }, (fleet, pickUp, options) => fleet.PickUpCustomerAsync(pickUp, options));
                else await CancelAsync(_mind == 1 ? CancelReasons.NoShow : CancelReasons.CabCantCome); // The driver calls the office
                break;

            case "On board":
                if (isNew)
                {
                    tally.OnBoard(number, screen);
                    await Task.Delay(Chance.Seconds(3, 12), stop);
                    _ridesLeft--;
                }
                await SendAsync(new DriverDropOff { CabId = $"{_cabId}", RideId = screen.RideId, SentAt = Now.ToTimestamp() }, (fleet, dropOff, options) => fleet.DropOffCustomerAsync(dropOff, options));
                break;
        }

        async Task SendAsync<TCommand>(TCommand command, Func<TerminalCalls.TerminalCallsClient, TCommand, CallOptions, AsyncUnaryCall<DriverAnswer>> call)
        {
            var answer = await _terminal.SendAsync(command, call, stop);
            if (answer.HasRefusal) tally.Refused(answer.Refusal);
        }

        async Task CancelAsync(string reason)
        {
            var answer = await company.DispatchAsync(HttpMethod.Post, $"/rides/{screen.RideId}/cancel", new { rideId = screen.RideId, reason }, stop);
            if (!answer.IsYes) tally.Refused(answer.Reason);
        }
    }

    private void TakeShift(Guid shiftId) => (_shiftId, _ridesLeft) = (shiftId, Random.Shared.Next(3, 8));

    private static DateTimeOffset Now => DateTimeOffset.UtcNow;
}
