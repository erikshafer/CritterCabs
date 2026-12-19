using System.Collections.Concurrent;
using System.Diagnostics;
using Wolverine;
using Wolverine.Actors;

namespace Spike01;

public record StartShift(Guid CabId);

public record ShiftStarted(Guid CabId);

public record Moved(int No);

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }

    public static ShiftStarted Start(StartShift command) => new(command.CabId);

    public async Task<(Moved, OutgoingMessages)> Handle(Move move, Envelope envelope)
    {
        var run = Trace.Enter(move.CabId, move.No, envelope);
        try
        {
            await Task.Delay(move.TakeMs);
            if (move.Throw) throw new InvalidOperationException($"Move {move.No} was told to throw");

            // An event-sourced actor's return value is an event, so a reply has to go out as a message
            OutgoingMessages messages = [];
            if (move.Reply) messages.Add(new MoveReply { No = move.No, From = "cab" });
            return (new Moved(move.No), messages);
        }
        finally
        {
            run.Left = Stopwatch.GetTimestamp();
        }
    }

    public void Apply(ShiftStarted e) => Id = e.CabId;

    public void Apply(Moved e)
    {
    }
}

// One run of the cab's handler
public class Run
{
    public required int No { get; init; }
    public required int Attempt { get; init; }

    // Wolverine stamps this on a message that was placed on an actor's slot
    public required string? ActorId { get; init; }
    public required long Entered { get; init; }
    public long Left { get; set; }
}

public static class Trace
{
    private static readonly ConcurrentDictionary<Guid, ConcurrentQueue<Run>> Runs = new();

    // A killed host takes its trace with it, so a child host also says when it enters
    public static bool Announce { get; set; }

    public static Run Enter(Guid cab, int no, Envelope envelope)
    {
        var run = new Run
        {
            No = no, Attempt = envelope.Attempts, ActorId = envelope.ActorId, Entered = Stopwatch.GetTimestamp()
        };
        Runs.GetOrAdd(cab, _ => new()).Enqueue(run);
        if (Announce) Console.WriteLine($"ENTER {cab}");
        return run;
    }

    public static Run[] Of(Guid cab) => Runs.TryGetValue(cab, out var runs) ? [.. runs] : [];
}
