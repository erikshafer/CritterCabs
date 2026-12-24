using System.Diagnostics;
using Google.Protobuf.WellKnownTypes;
using Marten;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.Grpc;

namespace Spike06;

public record RideRequested(Guid RideId, string Customer);
public record CabAssigned(Guid RideId, Guid CabId, string Driver);
public record CustomerTold(Guid RideId);
public record RideCancelled(Guid RideId);
public record RideClosed(Guid RideId);

public class Ride
{
    public Guid Id { get; set; }
    public string Customer { get; set; } = "";
    public Guid? CabId { get; set; }
    public bool Cancelled { get; set; }
    public bool Closed { get; set; }

    public static Ride Create(RideRequested e) => new() { Id = e.RideId, Customer = e.Customer };

    public void Apply(CabAssigned e) => CabId = e.CabId;

    public void Apply(RideCancelled e) => Cancelled = true;

    public void Apply(RideClosed e) => Closed = true;
}

// Two ways to write a refusal. Wolverine has a gRPC status for the first one's base class, and none for the second's
public class RideCancelledException(Guid id) : InvalidOperationException($"Ride {id} is cancelled");

public class RideClosedException(Guid id) : Exception($"Ride {id} is closed");

// What the work costs, and whether it asks the caller who drives. A spec changes them on its own host
public class WorkSettings
{
    public TimeSpan Takes { get; set; }
    public bool AsksWhoDrives { get; set; }
}

public record TellCustomer(Guid RideId);
public record CancelRide(Guid RideId);
public record TellCab(Guid CabId, Guid RideId);

public static class RideHandler
{
    // The key is claimed in the transaction that appends the event
    [Deduplicated(ValueSource.InputMember, nameof(AssignCab.Key))]
    public static async Task<(CabAccepted, TellCustomer)> Handle(AssignCab command, IDocumentSession session, CabCalls.CabCallsClient cabs,
        WorkSettings settings, Notes notes, IMessageContext context, CancellationToken token)
    {
        notes.Add("correlation", context.CorrelationId);
        notes.Add("trace", Activity.Current?.TraceId.ToString());
        notes.Add("tenant", context.TenantId);
        notes.Add("key", command.Key);

        var (rideId, cabId) = (Guid.Parse(command.RideId), Guid.Parse(command.CabId));
        var stream = await session.Events.FetchForWriting<Ride>(rideId, token);
        var ride = stream.Aggregate ?? throw new KeyNotFoundException($"There is no ride {command.RideId}");
        if (ride.Cancelled) throw new RideCancelledException(ride.Id);
        if (ride.Closed) throw new RideClosedException(ride.Id);

        try
        {
            await Task.Delay(settings.Takes, token);
            notes.Add("work", "finished");
        }
        catch (OperationCanceledException)
        {
            notes.Add("work", "told to stop");
            throw;
        }

        var driver = settings.AsksWhoDrives ? (await cabs.AskWhoDrivesAsync(new WhoDrives { CabId = command.CabId, SentAt = Now() }, cancellationToken: token)).Name : "";
        stream.AppendOne(new CabAssigned(rideId, cabId, driver));
        return (new CabAccepted { Customer = ride.Customer, Driver = driver }, new TellCustomer(rideId));
    }

    // Work of the other service's own that the call causes, and that is still going on when the caller has its answer
    public static async Task Handle(TellCustomer command, IDocumentSession session)
    {
        await Task.Delay(250);
        session.Events.Append(command.RideId, new CustomerTold(command.RideId));
    }

    public static async Task<TellCab?> Handle(CancelRide command, IDocumentSession session, CancellationToken token)
    {
        var stream = await session.Events.FetchForWriting<Ride>(command.RideId, token);
        stream.AppendOne(new RideCancelled(command.RideId));
        return stream.Aggregate?.CabId is { } cab ? new TellCab(cab, command.RideId) : null;
    }

    // The other service's own call, made as the caller makes its calls
    public static async Task Handle(TellCab message, CabCalls.CabCallsClient cabs, CancellationToken token) =>
        await cabs.RideCancelledAsync(new CabsRideCancelled { CabId = message.CabId.ToString(), RideId = message.RideId.ToString(), SentAt = Now() }, cancellationToken: token);

    private static Timestamp Now() => Timestamp.FromDateTimeOffset(DateTimeOffset.UtcNow);
}

// Wolverine generates the shim from it
[WolverineGrpcService]
public abstract class RideCallsGrpcService : RideCalls.RideCallsBase;
