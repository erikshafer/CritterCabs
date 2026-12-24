using System.Collections.Concurrent;
using System.Diagnostics;
using Grpc.Core;
using Wolverine;
using Wolverine.Grpc;

namespace Spike06;

// The cab's own message. A class of the .proto file cannot be it, since its id is text and the cab's is a Guid
public record Move(Guid CabId, int No, int TakeMs, bool Throw, DateTimeOffset SentAt);

public record Moved(int No, DateTimeOffset SentAt);

public partial class Cab
{
    public async Task<Moved> Handle(Move move, Envelope envelope)
    {
        var run = Trace.Enter(move, envelope);
        try
        {
            await Task.Delay(move.TakeMs);
            if (move.Throw) throw new InvalidOperationException($"Move {move.No} was told to throw");
            return new Moved(move.No, move.SentAt);
        }
        finally
        {
            run.Left = Stopwatch.GetTimestamp();
        }
    }

    public void Apply(Moved e)
    {
    }
}

// Whether a bad request is refused by the code that reads it. A spec changes it on its own host
public class MoveSettings
{
    public bool Checks { get; set; }
}

public static class MoveRequests
{
    public static string? Problem(this MoveCab request) =>
        !Guid.TryParse(request.CabId, out _) ? $"cab_id is not a GUID: '{request.CabId}'"
        : request.SentAt is null ? "sent_at is not set"
        : null;

    public static Move ToMove(this MoveCab request, MoveSettings settings)
    {
        // Wolverine's table has InvalidArgument for an ArgumentException, and Internal for what the parsing throws
        if (settings.Checks && request.Problem() is { } problem) throw new ArgumentException(problem);
        return new(Guid.Parse(request.CabId), request.No, request.TakeMs, request.Throw, request.SentAt.ToDateTimeOffset());
    }
}

// Hand over
[WolverineGrpcService]
public abstract class HandOverCallsGrpcService : HandOverCalls.HandOverCallsBase;

[WolverineGrpcService]
public abstract class HandOverValidatedCallsGrpcService : HandOverValidatedCalls.HandOverValidatedCallsBase
{
    public static Status? Validate(MoveCab request) => request.Problem() is { } problem ? new Status(StatusCode.InvalidArgument, problem) : null;
}

public static class MoveCabHandler
{
    public static (MoveReply, Move) Handle(MoveCab request, MoveSettings settings) =>
        (new MoveReply { No = request.No, From = "handler" }, request.ToMove(settings));
}

// Send
public class SendCallsGrpcService(IMessageBus bus, MoveSettings settings) : SendCalls.SendCallsBase
{
    public override async Task<MoveReply> Send(MoveCab request, ServerCallContext context)
    {
        await bus.SendAsync(request.ToMove(settings));
        return new MoveReply { No = request.No, From = "service" };
    }
}

public class SendValidatedCallsGrpcService(IMessageBus bus, MoveSettings settings) : SendValidatedCalls.SendValidatedCallsBase
{
    public static Status? Validate(MoveCab request) => request.Problem() is { } problem ? new Status(StatusCode.InvalidArgument, problem) : null;

    public override async Task<MoveReply> Send(MoveCab request, ServerCallContext context)
    {
        await bus.SendAsync(request.ToMove(settings));
        return new MoveReply { No = request.No, From = "service" };
    }
}

// One run of the cab's handler
public class Run
{
    public required Move Move { get; init; }
    public required int Attempt { get; init; }

    // Wolverine stamps this on a message that was placed on an actor's slot
    public required string? ActorId { get; init; }
    public required long Entered { get; init; }
    public long Left { get; set; }
}

public static class Trace
{
    private static readonly ConcurrentDictionary<Guid, ConcurrentQueue<Run>> Runs = new();

    public static Run Enter(Move move, Envelope envelope)
    {
        var run = new Run { Move = move, Attempt = envelope.Attempts, ActorId = envelope.ActorId, Entered = Stopwatch.GetTimestamp() };
        Runs.GetOrAdd(move.CabId, _ => new()).Enqueue(run);
        return run;
    }

    public static Run[] Of(Guid cab) => Runs.TryGetValue(cab, out var runs) ? [.. runs] : [];
}
