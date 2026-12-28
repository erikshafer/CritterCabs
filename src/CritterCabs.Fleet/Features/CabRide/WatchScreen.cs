using System.Runtime.CompilerServices;
using CritterCabs.Contracts;
using CritterCabs.Fleet.CabShift;
using CritterCabs.ServiceDefaults;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine.Grpc;

namespace CritterCabs.Fleet.CabRide;

/// <summary>
/// Fleet's side of terminal.proto. Wolverine writes the class that takes the calls, and hands each one to the handler of its
/// request.
/// </summary>
[WolverineGrpcService]
public abstract class TerminalGrpcService : TerminalCalls.TerminalCallsBase;

/// <summary>
/// Sends the screen of one cab as it stands, and again whenever it changes. The stream can be open in the copy of Fleet that
/// doesn't have the cab, so it reads what the cab has saved, and doesn't ask the cab.
/// </summary>
public static class ScreenWantedHandler
{
    /// <summary>A stream looks this often by itself, since a ring can get lost with the connection to PostgreSQL</summary>
    public static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(5);

    public static void Validate(ScreenWanted wanted) => Calls.CheckIds(wanted.CabId);

    // One method that yields, with every look at the database inside it. If this looked first and then returned a stream, a
    // database that is away would give the terminal an empty stream and no error (JasperFx/wolverine issue 7052)
    public static async IAsyncEnumerable<ScreenShown> Handle(ScreenWanted wanted, ScreenBell bell, IDocumentStore store,
        TimeProvider time, IHostApplicationLifetime fleet, [EnumeratorCancellation] CancellationToken terminal)
    {
        var cabId = Guid.Parse(wanted.CabId);

        // Before the first look, or a change between the two would be missed
        using var ear = bell.Listen(cabId);

        // A copy of Fleet that stops waits for its open calls, for half a minute. So a stream ends by itself, and its terminal calls
        // the other copy
        using var end = CancellationTokenSource.CreateLinkedTokenSource(terminal, fleet.ApplicationStopping);

        await using (var session = store.QuerySession())
        {
            if (!await session.CheckExistsAsync<Cab>(cabId, terminal)) throw new KeyNotFoundException("There is no such cab");
        }

        TerminalScreen? shown = null;
        while (!end.IsCancellationRequested)
        {
            var now = time.GetUtcNow();
            TerminalScreen screen;
            await using (var session = store.QuerySession()) screen = await TerminalScreen.OfAsync(cabId, session, now, terminal);
            if (screen != shown) yield return ToMessage(shown = screen);

            // Nothing rings when an offer's time is over
            var wait = screen.HoldsUntil - now is { } left && left < LongestWait ? left : LongestWait;
            await ear.WaitAsync(wait, time, end.Token);
        }
    }

    private static ScreenShown ToMessage(TerminalScreen screen)
    {
        var message = new ScreenShown { Status = screen.Status, HoldsUntil = screen.HoldsUntil?.ToTimestamp() };

        // A text field in a gRPC message can't be set to null
        if (screen.OfferId is { } offerId) message.OfferId = offerId.ToString();
        if (screen.RideId is { } rideId) message.RideId = rideId.ToString();
        if (screen.Zone is { } zone) message.Zone = zone;
        if (screen.Address is { } address) message.Address = address;
        if (screen.Notice is { } notice) message.Notice = notice;
        return message;
    }
}
