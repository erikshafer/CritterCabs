using System.Runtime.Serialization;
using System.ServiceModel;
using ProtoBuf.Grpc;
using Wolverine;

namespace Spike01;

// The actor's own message
[DataContract]
public class Move
{
    [DataMember(Order = 1)] public Guid CabId { get; set; }
    [DataMember(Order = 2)] public int No { get; set; }
    [DataMember(Order = 3)] public int TakeMs { get; set; }
    [DataMember(Order = 4)] public bool Throw { get; set; }
    [DataMember(Order = 5)] public bool Reply { get; set; }
}

[DataContract]
public class MoveReply
{
    [DataMember(Order = 1)] public int No { get; set; }
    [DataMember(Order = 2)] public string From { get; set; } = "";
}

// Shape A. Wolverine generates the shim, and the request is the actor's own message
[ServiceContract]
public interface IForwardCalls
{
    Task<MoveReply> Forward(Move move, CallContext context = default);
}

// Shape B. The service class is written by hand: it sends, then replies
[ServiceContract]
public interface ISendCalls
{
    Task<MoveReply> Send(Move move, CallContext context = default);
}

public class SendCallsGrpcService(IMessageBus bus) : ISendCalls
{
    public async Task<MoveReply> Send(Move move, CallContext context = default)
    {
        await bus.SendAsync(move);
        return new MoveReply { No = move.No, From = "service" };
    }
}

// Shape C. The request has an ordinary handler, which replies and cascades the actor's message
[DataContract]
public class HandOver
{
    [DataMember(Order = 1)] public Move Move { get; set; } = new();
}

[ServiceContract]
public interface IHandOverCalls
{
    Task<MoveReply> HandOver(HandOver request, CallContext context = default);
}

public static class HandOverHandler
{
    public static (MoveReply, Move) Handle(HandOver request) =>
        (new MoveReply { No = request.Move.No, From = "handler" }, request.Move);
}
