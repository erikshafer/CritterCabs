using System.Runtime.Serialization;
using System.ServiceModel;
using ProtoBuf.Grpc;
using Wolverine.Attributes;

namespace Spike02;

// To the cab. AskInside is shape A, and Ask is shapes B, C and D
public record StartShift(Guid CabId);

public record AskInside(Guid CabId, int No, DoWork Work, bool FailSave = false);

public record Ask(Guid CabId, int No, string Shape, DoWork Work, bool FailSave = false);

// Cascades 20 messages at once, in order
public record AskTwenty(Guid CabId, string Shape, int TakeMs);

public record Nudge(Guid CabId);

public record WorkOutcome(Guid CabId, int No, string Outcome);

// The cab's events
public record ShiftStarted(Guid CabId);

public record Asked(int No, bool FailSave);

public record Learned(int No, string Outcome);

// Shapes B and C: cascaded to a durable local queue, whose handler makes the call
public record CallWork(Guid CabId, int No, KeyAt Key, DoWork Work);

public enum KeyAt
{
    Nowhere,
    Method,
    Handler
}

// Shape D: carried to the other service by Wolverine's gRPC message transport, with WorkDone on the way back
public record WorkOrder(Guid CabId, int No, DoWork Work, int AnswerPort);

public record InlineWorkOrder(Guid CabId, int No, DoWork Work, int AnswerPort);

public record WorkDone(Guid CabId, int No);

// Shapes A, B and C: the other service's contract, with a shim that Wolverine generates
[ServiceContract]
public interface IWorkCalls
{
    Task<WorkReply> Do(DoWork work, CallContext context = default);

    [Deduplicated]
    Task<WorkReply> DoOnce(DoWork work, CallContext context = default);

    // The same, with the key on the message and [Deduplicated] on the handler behind this method
    Task<WorkReply> DoKeyed(KeyedWork work, CallContext context = default);
}

[DataContract]
public class KeyedWork
{
    [DataMember(Order = 1)] public string Key { get; set; } = "";
    [DataMember(Order = 2)] public DoWork Work { get; set; } = new();
}

[DataContract]
public class DoWork
{
    [DataMember(Order = 1)] public Guid CabId { get; set; }
    [DataMember(Order = 2)] public int No { get; set; }
    [DataMember(Order = 3)] public int TakeMs { get; set; }
    [DataMember(Order = 4)] public bool Refuse { get; set; }
    [DataMember(Order = 5)] public bool LoseReply { get; set; }
}

[DataContract]
public class WorkReply
{
    [DataMember(Order = 1)] public int No { get; set; }
}
