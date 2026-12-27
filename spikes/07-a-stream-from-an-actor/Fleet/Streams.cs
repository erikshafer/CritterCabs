using System.Runtime.CompilerServices;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine;
using Wolverine.Grpc;

namespace Spike07.Fleet;

// Wolverine generates the service
[WolverineGrpcService]
public abstract class DriverTerminalStub : DriverTerminal.DriverTerminalBase;

// Whether an open stream should go on: until its terminal closes it, and, where the settings say so, until this copy stops
public class Endings(Settings settings, IHostApplicationLifetime lifetime)
{
    public CancellationTokenSource For(CancellationToken terminal) =>
        settings.Ends ? CancellationTokenSource.CreateLinkedTokenSource(terminal, lifetime.ApplicationStopping) : CancellationTokenSource.CreateLinkedTokenSource(terminal);
}

public static class Offers
{
    public static Offer From(OfferMade offer, long version, string copy) => new()
    {
        No = offer.No, Version = version, RecordedBy = offer.Copy, SentBy = copy, SentAt = Timestamp.FromDateTimeOffset(offer.SentAt),
        RecordedAt = Timestamp.FromDateTimeOffset(offer.RecordedAt), HoldsUntil = Timestamp.FromDateTimeOffset(offer.HoldsUntil)
    };
}

public class ToldHandler
{
    public static async IAsyncEnumerable<Offer> Handle(OffersAsTold request, OpenStreams streams, Endings endings, Counters counters, Settings settings,
        [EnumeratorCancellation] CancellationToken terminal)
    {
        using var ending = endings.For(terminal);
        using var open = counters.Opened(request.Terminal);
        var offers = streams.Add(Guid.Parse(request.CabId), out var remove);
        try
        {
            while (true)
            {
                OfferMade offer;
                try
                {
                    offer = await offers.ReadAsync(ending.Token);
                }
                catch (OperationCanceledException) when (!terminal.IsCancellationRequested)
                {
                    yield break; // This copy stops
                }

                yield return Offers.From(offer, 0, settings.Copy);
            }
        }
        finally
        {
            remove();
        }
    }
}

public class LookHandler
{
    public static IAsyncEnumerable<Offer> Handle(OffersByLooking request, IDocumentStore store, Endings endings, Counters counters, Settings settings, CancellationToken terminal) =>
        AfterCursor.StreamAsync(Guid.Parse(request.CabId), request.Terminal, request.After, store, endings, counters, settings,
            token => Task.Delay(TimeSpan.FromSeconds(1), token), terminal);
}

public class BellHandler
{
    public static async IAsyncEnumerable<Offer> Handle(OffersByBell request, Bell bell, IDocumentStore store, Endings endings, Counters counters, Settings settings,
        [EnumeratorCancellation] CancellationToken terminal)
    {
        using var ear = bell.Listen(Guid.Parse(request.CabId)); // Before the first read, so that nothing falls in between
        await foreach (var offer in AfterCursor.StreamAsync(Guid.Parse(request.CabId), request.Terminal, request.After, store, endings, counters, settings,
                           token => ear.WaitAsync(TimeSpan.FromSeconds(5), token), terminal))
            yield return offer;
    }
}

// Look and Bell: read the cab's events after the cursor, wait, and read again
public static class AfterCursor
{
    public static async IAsyncEnumerable<Offer> StreamAsync(Guid cab, string name, long after, IDocumentStore store, Endings endings, Counters counters, Settings settings,
        Func<CancellationToken, Task> waitAsync, [EnumeratorCancellation] CancellationToken terminal)
    {
        using var ending = endings.For(terminal);
        using var open = counters.Opened(name);
        while (true)
        {
            counters.Read();
            IReadOnlyList<JasperFx.Events.IEvent> events;
            await using (var session = store.QuerySession()) events = await session.Events.FetchStreamAsync(cab, fromVersion: after + 1, token: terminal);
            foreach (var e in events)
            {
                if (e.Data is OfferMade offer) yield return Offers.From(offer, e.Version, settings.Copy);
                after = e.Version;
            }

            try
            {
                await waitAsync(ending.Token);
            }
            catch (OperationCanceledException) when (!terminal.IsCancellationRequested)
            {
                yield break; // This copy stops
            }
        }
    }
}

// The fourth shape: the screen on opening, and again whenever it changes, also when an offer's time is over
public class ScreenHandler
{
    public static async IAsyncEnumerable<ScreenAsItStands> Handle(ScreenByBell request, Bell bell, IDocumentStore store, Endings endings, Counters counters, Settings settings,
        [EnumeratorCancellation] CancellationToken terminal)
    {
        var cab = Guid.Parse(request.CabId);
        using var ear = bell.Listen(cab);
        using var ending = endings.For(terminal);
        using var open = counters.Opened(request.Terminal);
        int? shown = null;
        while (true)
        {
            counters.Read();
            Screen? screen;
            await using (var session = store.QuerySession()) screen = await session.LoadAsync<Screen>(cab, terminal);
            var left = screen is { Offer: > 0 } ? screen.HoldsUntil - DateTimeOffset.UtcNow : TimeSpan.Zero;
            var offer = left > TimeSpan.Zero ? screen!.Offer : 0;
            if (offer != shown)
            {
                yield return new ScreenAsItStands { Offer = offer, HoldsUntil = offer == 0 ? null : Timestamp.FromDateTimeOffset(screen!.HoldsUntil), SentBy = settings.Copy };
                shown = offer;
            }

            try
            {
                await ear.WaitAsync(offer != 0 && left < TimeSpan.FromSeconds(5) ? left : TimeSpan.FromSeconds(5), ending.Token);
            }
            catch (OperationCanceledException) when (!terminal.IsCancellationRequested)
            {
                yield break;
            }
        }
    }
}

// Measure 1: an ordinary handler that hands the question on to the cab
public class AskTheCabHandler
{
    public static IAsyncEnumerable<Offer> Handle(OffersFromTheCab request, IMessageBus bus, CancellationToken terminal) =>
        bus.StreamAsync<Offer>(new StreamFromCab(Guid.Parse(request.CabId)), terminal);
}

// Measure 5
public class LoadBeforeHandler
{
    public static async Task<IAsyncEnumerable<Offer>> Handle(LoadsBefore request, IDocumentStore store, Counters counters, Settings settings, CancellationToken terminal)
    {
        counters.Loaded();
        var last = await LoadInsideHandler.LastOfferAsync(request.CabId, store, terminal);
        return OneAsync(last, settings.Copy);
    }

    private static async IAsyncEnumerable<Offer> OneAsync(int last, string copy)
    {
        await Task.Yield();
        yield return new Offer { No = last, SentBy = copy };
    }
}

public class LoadInsideHandler
{
    public static async IAsyncEnumerable<Offer> Handle(LoadsInside request, IDocumentStore store, Counters counters, Settings settings, [EnumeratorCancellation] CancellationToken terminal)
    {
        counters.Loaded();
        yield return new Offer { No = await LastOfferAsync(request.CabId, store, terminal), SentBy = settings.Copy };
    }

    public static async Task<int> LastOfferAsync(string cab, IDocumentStore store, CancellationToken token)
    {
        await using var session = store.QuerySession();
        return (await session.Events.AggregateStreamAsync<Cab>(Guid.Parse(cab), token: token))?.LastOffer ?? 0;
    }
}
