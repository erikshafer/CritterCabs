using Grpc.Core;
using JasperFx.Core;
using JasperFx.Resources;
using Marten;
using Marten.Services;
using ProtoBuf.Grpc;
using Wolverine;
using Wolverine.Actors;
using Wolverine.ErrorHandling;
using Wolverine.Grpc;
using Wolverine.Grpc.Client;
using Wolverine.Marten;
using Wolverine.Postgresql;

namespace Spike02;

[Actor("cab")]
public class Cab : EventSourcedActor
{
    public Guid Id { get; set; }

    public static ShiftStarted Start(StartShift command) => new(command.CabId);

    // Shape A
    public async Task<(Asked, Learned)> Handle(AskInside ask, IWorkCalls calls)
    {
        await Trace.AddAsync(ask.CabId, ask.No, "cab entered");
        await Calls.MakeAsync(() => calls.Do(ask.Work), ask.Work);
        return (new Asked(ask.No, ask.FailSave), new Learned(ask.No, "done"));
    }

    // Shapes B, C and D
    public async Task<(Asked, OutgoingMessages)> Handle(Ask ask, Answers answers)
    {
        await Trace.AddAsync(ask.CabId, ask.No, "cab entered");
        return (new Asked(ask.No, ask.FailSave), [Cascaded(ask, answers)]);
    }

    public (Asked, OutgoingMessages) Handle(AskTwenty ask, Answers answers) =>
        (new Asked(0, false), [.. Enumerable.Range(1, 20).Select(no =>
            Cascaded(new Ask(ask.CabId, no, ask.Shape, new DoWork { CabId = ask.CabId, No = no, TakeMs = ask.TakeMs }), answers))]);

    private static object Cascaded(Ask ask, Answers answers) =>
        ask.Shape switch
        {
            "B" => new CallWork(ask.CabId, ask.No, KeyAt.Nowhere, ask.Work),
            "C" => new CallWork(ask.CabId, ask.No, KeyAt.Method, ask.Work),
            "C, key in the handler" => new CallWork(ask.CabId, ask.No, KeyAt.Handler, ask.Work),
            "D" => new WorkOrder(ask.CabId, ask.No, ask.Work, answers.Port),
            _ => new InlineWorkOrder(ask.CabId, ask.No, ask.Work, answers.Port)
        };

    public Learned Handle(WorkOutcome outcome) => new(outcome.No, outcome.Outcome);

    // Wolverine tells an actor when a message it sent ends as a dead letter
    public Learned Handle(Fault<CallWork> fault) => new(fault.Message.No, "a fault, " + fault.Exception.Type);

    public Learned Handle(Fault<WorkOrder> fault) => new(fault.Message.No, "a fault, " + fault.Exception.Type);

    public Learned Handle(Fault<InlineWorkOrder> fault) => new(fault.Message.No, "a fault, " + fault.Exception.Type);

    public Task Handle(Nudge nudge) => Trace.AddAsync(nudge.CabId, 0, "nudged");

    public void Apply(ShiftStarted e) => Id = e.CabId;

    public void Apply(Asked e)
    {
    }

    public void Apply(Learned e)
    {
    }
}

// The port where this caller listens for the answers to shape D
public record Answers(int Port);

public static class Calls
{
    public static async Task MakeAsync(Func<Task<WorkReply>> call, DoWork work)
    {
        await Trace.AddAsync(work.CabId, work.No, "calling");
        try
        {
            await call();
        }
        catch (Exception e)
        {
            var status = ((e as RpcException) ?? e.InnerException as RpcException)?.StatusCode;
            await Trace.AddAsync(work.CabId, work.No, $"saw {e.GetType().Name} ({status})");
            throw;
        }

        await Trace.HoldAsync(work.CabId, work.No, "replied");
    }
}

public static class CallWorkHandler
{
    public static async Task<WorkOutcome> Handle(CallWork message, IWorkCalls calls, Envelope envelope)
    {
        // A retry is the same message, so it sends the same key
        var key = envelope.Id.ToString();
        try
        {
            await Calls.MakeAsync(() => message.Key switch
            {
                KeyAt.Method => calls.DoOnce(message.Work, new CallContext(new CallOptions(new Metadata { { "idempotency-key", key } }))),
                KeyAt.Handler => calls.DoKeyed(new KeyedWork { Key = key, Work = message.Work }),
                _ => calls.Do(message.Work)
            }, message.Work);
            return new(message.CabId, message.No, "done");
        }
        catch (RpcException e) when (e.StatusCode == StatusCode.AlreadyExists)
        {
            return new(message.CabId, message.No, "refused as a duplicate");
        }
    }
}

public static class WorkDoneHandler
{
    public static WorkOutcome Handle(WorkDone message) => new(message.CabId, message.No, "done");
}

public class SaveFailedException() : Exception("Told to fail the save");

// Sees each save of the cab's events, just before it and just after it. It runs before Wolverine sends what was cascaded
public class Saves : DocumentSessionListenerBase
{
    public override async Task BeforeSaveChangesAsync(IDocumentSession session, CancellationToken token)
    {
        foreach (var stream in session.PendingChanges.Streams())
        foreach (var asked in stream.Events.Select(x => x.Data).OfType<Asked>().Where(x => x.FailSave))
        {
            if (!Trace.FirstTime($"save {stream.Id} {asked.No}")) continue;
            await Trace.AddAsync(stream.Id, asked.No, "save failed");
            throw new SaveFailedException();
        }
    }

    public override async Task AfterCommitAsync(IDocumentSession session, IChangeSet commit, CancellationToken token)
    {
        foreach (var stream in commit.GetStreams())
        foreach (var data in stream.Events.Select(x => x.Data))
        {
            if (data is Learned learned) await Trace.AddAsync(stream.Id, learned.No, "learned");
            if (data is Asked asked) await Trace.HoldAsync(stream.Id, asked.No, "saved");
        }
    }
}

public record Ports(int Calls, int Orders, int InlineOrders)
{
    public static Ports Free() => new(Net.FreePort(), Net.FreePort(), Net.FreePort());
}

public static class Caller
{
    public static IHost Build(string connection, string schema, Ports other)
    {
        var answers = Net.FreePort();
        return Host.CreateDefaultBuilder().UseEnvironment("Development").ConfigureLogging(Net.Quiet).UseWolverine(opts =>
        {
            opts.ApplicationAssembly = typeof(Caller).Assembly;
            opts.Durability.Mode = DurabilityMode.Solo; // one node
            opts.Discovery.DisableConventionalDiscovery().IncludeType<Cab>().IncludeType(typeof(CallWorkHandler))
                .IncludeType(typeof(WorkDoneHandler));
            opts.Services.AddMarten(m =>
            {
                m.Connection(connection);
                m.DatabaseSchemaName = schema;
                m.DisableNpgsqlLogging = true;
                m.Listeners.Add(new Saves());
            }).IntegrateWithWolverine(x =>
            {
                x.MessageStorageSchemaName = schema;
                x.TransportSchemaName = schema + "_queues";
            });
            opts.UseActors(actors => actors.GlobalPartitioned(t => t.UseShardedPostgresqlQueues("cabs", 4)));
            opts.Services.AddResourceSetupOnStartup();
            opts.Services.AddSingleton(new Answers(answers));
            opts.Services.AddWolverineGrpcClient<IWorkCalls>(o => o.Address = new Uri($"http://{Net.Here}:{other.Calls}"));

            opts.Policies.UseDurableLocalQueues();
            opts.PublishMessage<WorkOrder>().ToGrpcEndpoint(Net.Here, other.Orders);
            opts.PublishMessage<InlineWorkOrder>().ToGrpcEndpoint(Net.Here, other.InlineOrders).SendInline();
            opts.ListenAtGrpcPort(answers);

            // A call that may work next time is tried again, for up to 7 seconds. Any other failure is not
            opts.OnException<RpcException>(e => e.StatusCode is StatusCode.Unavailable or StatusCode.Internal or StatusCode.Unknown)
                .Or<OperationCanceledException>().Or<TimeoutException>()
                .RetryWithCooldown(250.Milliseconds(), 500.Milliseconds(), 1.Seconds(), 2.Seconds(), 3.Seconds());
            opts.OnException<SaveFailedException>().RetryTimes(2);
        }).Build();
    }
}
