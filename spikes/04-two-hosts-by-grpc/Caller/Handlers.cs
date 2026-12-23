using System.Diagnostics;
using Grpc.Core;
using Marten;
using ProtoBuf.Grpc;
using Wolverine;

namespace Spike04;

// How long a call may take, and when the caller gives up on it by itself. A spec changes them on its own host
public class CallSettings
{
    public TimeSpan? Deadline { get; set; }
    public TimeSpan? GiveUpAfter { get; set; }
}

public static class AskForRideHandler
{
    public static async Task<RideAnswer> Handle(AskForRide ask, IRideCalls rides, CallSettings settings, Notes notes,
        IMessageContext context, CancellationToken token)
    {
        using var cancel = CancellationTokenSource.CreateLinkedTokenSource(token);
        if (settings.GiveUpAfter is { } after) cancel.CancelAfter(after);
        DateTime? deadline = settings.Deadline is { } within ? DateTime.UtcNow + within : null;

        notes.Add("correlation", context.CorrelationId);
        notes.Add("trace", Activity.Current?.TraceId.ToString());
        try
        {
            // The ride and the cab are the key, so a cab that asks twice sends the same one
            await rides.Assign(new AssignCab { Key = $"{ask.RideId}|{ask.CabId}", RideId = ask.RideId, CabId = ask.CabId },
                new CallContext(new CallOptions(deadline: deadline, cancellationToken: cancel.Token)));
            return new(ask.CabId, ask.RideId, "assigned");
        }
        catch (Exception e)
        {
            var status = ((e as RpcException) ?? e.InnerException as RpcException)?.Status;
            notes.Add("saw", $"{e.GetType().Name} ({status?.StatusCode.ToString() ?? "no status"})");
            notes.Add("detail", status?.Detail);
            if (status?.StatusCode == StatusCode.AlreadyExists) return new(ask.CabId, ask.RideId, "claimed before");
            throw;
        }
    }
}

public static class CabCallsHandler
{
    public static async Task<Driver> Handle(WhoDrives question, IQuerySession session, CancellationToken token)
    {
        var events = await session.Events.FetchStreamAsync(question.CabId, token: token);
        return new Driver { Name = events.Select(x => x.Data).OfType<ShiftStarted>().Last().Driver };
    }

    // The request is not the cab's own message, so the shim's invoke does not run beside the cab's mailbox
    public static (Acknowledged, LoseRide) Handle(CabsRideCancelled news) => (new(), new(news.CabId, news.RideId));
}
