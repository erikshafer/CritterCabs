using Marten;
using Wolverine;
using Wolverine.Actors;
using Wolverine.Attributes;

namespace Spike10.Fleet;

public record StartCab(Guid CabId);

// Answered at once, with an event that says which copy recorded it
public record Ping(Guid CabId, int No, DateTimeOffset SentAt);

// Gets the cab stuck, in one of the ways of Trouble.cs. With OnlyAt the cause sits in that copy only, and any other handles the
// message at once. Without it the cause comes along with the message
public record GetStuck(Guid CabId, int No, string Way, string? OnlyAt);

public record GetStuckForFive(Guid CabId, int No, string Way, string? OnlyAt);

// The docs' own answer for long work
public record GetStuckInAStep(Guid CabId, int No, string Way);

// The cab's events
public record CabStarted(Guid CabId);

public record Pinged(int No, string Copy, DateTimeOffset SentAt, DateTimeOffset At);

public record WasStuck(int No, string Copy, DateTimeOffset At);

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }
    public int Handled { get; set; }

    public static CabStarted Start(StartCab command) => new(command.CabId);

    public Pinged Handle(Ping command, Settings settings) => new(command.No, settings.Copy, command.SentAt, DateTimeOffset.UtcNow);

    public Task<WasStuck> Handle(GetStuck command, Trouble trouble, Envelope envelope, IDocumentSession session, CancellationToken token) =>
        trouble.GetIntoAsync(command.Way, command.OnlyAt, command.CabId, command.No, envelope.Attempts, session, token);

    [MessageTimeout(5)]
    public Task<WasStuck> Handle(GetStuckForFive command, Trouble trouble, Envelope envelope, IDocumentSession session, CancellationToken token) =>
        trouble.GetIntoAsync(command.Way, command.OnlyAt, command.CabId, command.No, envelope.Attempts, session, token);

    public Task<WasStuck> Handle(GetStuckInAStep command, Trouble trouble, Envelope envelope, IDocumentSession session, ActorStep step)
    {
        step.ExpectProgressWithin(TimeSpan.FromSeconds(5));
        step.Report(1, 2);
        return trouble.GetIntoAsync(command.Way, null, command.CabId, command.No, envelope.Attempts, session, step.Cancellation);
    }

    public void Apply(CabStarted e) => Id = e.CabId;

    public void Apply(Pinged e) => Handled++;

    public void Apply(WasStuck e) => Handled++;
}
