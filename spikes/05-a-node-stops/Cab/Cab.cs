using Marten;
using Wolverine;
using Wolverine.Actors;

namespace Spike05.Cabs;

public record StartShift(Guid CabId);

// A numbered message. One that takes time also says when its handler starts
public record Move(Guid CabId, int No, DateTimeOffset SentAt, int TakeMs = 0);

// The cab hands work on: the message it cascades goes to a durable local queue
public record Order(Guid CabId, int No, int WorkMs);

public record CallWork(Guid CabId, int No, int WorkMs);

// Each asks for one reminder, since a handler that sets two fails on Marten. SetTwo shows that
public record SetRing(Guid CabId, int No, DateTimeOffset DueAt);

public record SetTick(Guid CabId, int EveryMs);

public record SetTwo(Guid CabId);

public record Rings(int No, DateTimeOffset DueAt);

public record Ticks;

// The cab's events. Each says which node handled it, which message caused it, and when
public record ShiftStarted(Guid CabId, string Node);

public record Moved(int No, string Node, Guid MessageId, DateTimeOffset SentAt, DateTimeOffset At, int Attempt);

public record Ordered(int No, string Node, Guid MessageId, DateTimeOffset At);

public record ReminderSet;

public record Rang(int No, DateTimeOffset DueAt, string Node, DateTimeOffset At);

public record Ticked(string Node, DateTimeOffset At);

// This process's name in the run, such as A
public record NodeName(string Name);

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }

    public static ShiftStarted Start(StartShift command, NodeName node) => new(command.CabId, node.Name);

    public async Task<Moved> Handle(Move move, NodeName node, Envelope envelope, Trace trace)
    {
        if (move.TakeMs > 0)
        {
            await trace.AddAsync(move.CabId, move.No, node.Name, "started");
            await Task.Delay(move.TakeMs);
            await trace.AddAsync(move.CabId, move.No, node.Name, "finished");
        }

        return new Moved(move.No, node.Name, envelope.Id, move.SentAt, DateTimeOffset.UtcNow, envelope.Attempts);
    }

    public (Ordered, OutgoingMessages) Handle(Order order, NodeName node, Envelope envelope) =>
        (new Ordered(order.No, node.Name, envelope.Id, DateTimeOffset.UtcNow), [new CallWork(order.CabId, order.No, order.WorkMs)]);

    public ReminderSet Handle(SetRing command)
    {
        ScheduleReminder($"ring-{command.No}", new Rings(command.No, command.DueAt), command.DueAt);
        return new ReminderSet();
    }

    public ReminderSet Handle(SetTick command)
    {
        ScheduleReminder("tick", new Ticks(), TimeSpan.FromMilliseconds(command.EveryMs));
        return new ReminderSet();
    }

    public ReminderSet Handle(SetTwo command)
    {
        ScheduleReminder("first", new Ticks(), DateTimeOffset.UtcNow.AddHours(1));
        ScheduleReminder("second", new Ticks(), DateTimeOffset.UtcNow.AddHours(1));
        return new ReminderSet();
    }

    public Rang Handle(Rings ring, NodeName node) => new(ring.No, ring.DueAt, node.Name, DateTimeOffset.UtcNow);

    public Ticked Handle(Ticks tick, NodeName node) => new(node.Name, DateTimeOffset.UtcNow);

    public void Apply(ShiftStarted e) => Id = e.CabId;

    public void Apply(Moved e)
    {
    }

    public void Apply(Ordered e)
    {
    }

    public void Apply(ReminderSet e)
    {
    }

    public void Apply(Rang e)
    {
    }

    public void Apply(Ticked e)
    {
    }
}

// One row for each time the work was done and saved, so that work done twice is two rows
public class Work
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CabId { get; set; }
    public int No { get; set; }
    public string Node { get; set; } = "";
    public DateTimeOffset At { get; set; }
}

public static class CallWorkHandler
{
    public static async Task Handle(CallWork message, NodeName node, Trace trace, IDocumentSession session)
    {
        await trace.AddAsync(message.CabId, message.No, node.Name, "work started");
        await Task.Delay(message.WorkMs);
        session.Store(new Work { CabId = message.CabId, No = message.No, Node = node.Name, At = DateTimeOffset.UtcNow });
    }
}
