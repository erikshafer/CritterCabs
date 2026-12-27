using System.Runtime.CompilerServices;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine;
using Wolverine.Actors;

namespace Spike07.Fleet;

public record StartShift(Guid CabId);

public record MakeOffer(Guid CabId, int No, DateTimeOffset SentAt);

// The offer is over before its time, as when the ride goes to another cab
public record WithdrawOffer(Guid CabId, int No);

public record SendPosition(Guid CabId);

// Keeps the cab's mailbox busy
public record BeBusy(Guid CabId, int Ms);

// The cab's own message whose handler returns a stream
public record StreamFromCab(Guid CabId);

// What the cab cascades in the shape Told
public record TellTerminals(Guid CabId, OfferMade Offer);

// The cab's events
public record ShiftStarted(Guid CabId);

public record OfferMade(int No, string Copy, DateTimeOffset SentAt, DateTimeOffset RecordedAt, DateTimeOffset HoldsUntil);

public record OfferWithdrawn(int No);

public record PositionSent(DateTimeOffset At);

public record WasBusy(DateTimeOffset From, DateTimeOffset Until);

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public static readonly TimeSpan OfferHolds = TimeSpan.FromSeconds(30);

    public Guid Id { get; set; }
    public int LastOffer { get; set; }

    public static ShiftStarted Start(StartShift command) => new(command.CabId);

    public (OfferMade, OutgoingMessages) Handle(MakeOffer command, Settings settings, IDocumentSession session)
    {
        var now = DateTimeOffset.UtcNow;
        var offer = new OfferMade(command.No, settings.Copy, command.SentAt, now, now + OfferHolds);
        Ring(settings, session);
        return (offer, settings.Shape == "told" ? [new TellTerminals(command.CabId, offer)] : []);
    }

    public OfferWithdrawn Handle(WithdrawOffer command, Settings settings, IDocumentSession session)
    {
        Ring(settings, session);
        return new OfferWithdrawn(command.No);
    }

    public PositionSent Handle(SendPosition command, Settings settings, IDocumentSession session)
    {
        Ring(settings, session);
        return new PositionSent(DateTimeOffset.UtcNow);
    }

    public async Task<WasBusy> Handle(BeBusy command)
    {
        var from = DateTimeOffset.UtcNow;
        await Task.Delay(command.Ms);
        return new WasBusy(from, DateTimeOffset.UtcNow);
    }

    // Measure 1
    public IAsyncEnumerable<Offer> Handle(StreamFromCab command, Settings settings, Counters counters)
    {
        counters.CabAsked();
        return Three(LastOffer, settings.Copy);

        static async IAsyncEnumerable<Offer> Three(int last, string copy, [EnumeratorCancellation] CancellationToken token = default)
        {
            for (var no = last + 1; no <= last + 3; no++)
            {
                yield return new Offer { No = no, SentBy = copy, RecordedAt = Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow) };
                await Task.Delay(100, token);
            }
        }
    }

    // It goes out when the cab's events are saved, or not at all. A select of pg_notify would return a row, which Marten
    // reads as the answer to its own next command
    private void Ring(Settings settings, IDocumentSession session)
    {
        if (settings is { Shape: "bell" or "screen", Signal: "own" }) session.QueueSqlCommand($"notify {Bell.Channel}, '{Id}'");
    }

    public void Apply(ShiftStarted e) => Id = e.CabId;

    public void Apply(OfferMade e) => LastOffer = e.No;

    public void Apply(OfferWithdrawn e)
    {
    }

    public void Apply(PositionSent e)
    {
    }

    public void Apply(WasBusy e)
    {
    }
}

// What the terminal shows, saved together with the cab's events
public class Screen
{
    public Guid Id { get; set; }
    public int Offer { get; set; }
    public DateTimeOffset HoldsUntil { get; set; }

    public static Screen Create(ShiftStarted e) => new() { Id = e.CabId };

    public void Apply(OfferMade e) => (Offer, HoldsUntil) = (e.No, e.HoldsUntil);

    public void Apply(OfferWithdrawn e)
    {
        if (Offer == e.No) Offer = 0;
    }
}
