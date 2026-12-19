using Grpc.Core;
using Grpc.Core.Interceptors;
using JasperFx.Resources;
using Marten;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using ProtoBuf.Grpc.Server;
using Wolverine;
using Wolverine.Attributes;
using Wolverine.Grpc;
using Wolverine.Marten;

namespace Spike02;

// One row for each piece of work done, so that work done twice is two rows
public class Work
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CabId { get; set; }
    public int No { get; set; }
}

public class WorkRefusedException() : InvalidOperationException("This work is refused for good");

public static class WorkHandler
{
    public static async Task<WorkReply> Handle(DoWork work, IDocumentSession session)
    {
        await DoAsync(work, session);
        return new WorkReply { No = work.No };
    }

    // Here the key is claimed in the same transaction that saves the work
    [Deduplicated(ValueSource.InputMember, nameof(KeyedWork.Key))]
    public static async Task<WorkReply> Handle(KeyedWork work, IDocumentSession session)
    {
        await DoAsync(work.Work, session);
        return new WorkReply { No = work.Work.No };
    }

    public static async Task<object> Handle(WorkOrder order, IDocumentSession session)
    {
        await DoAsync(order.Work, session);
        return Answer(order.CabId, order.No, order.AnswerPort);
    }

    public static async Task<object> Handle(InlineWorkOrder order, IDocumentSession session)
    {
        await DoAsync(order.Work, session);
        return Answer(order.CabId, order.No, order.AnswerPort);
    }

    private static object Answer(Guid cab, int no, int port) =>
        new WorkDone(cab, no).ToDestination(new Uri($"grpc://{Net.Here}:{port}"));

    private static async Task DoAsync(DoWork work, IDocumentSession session)
    {
        await Trace.AddAsync(work.CabId, work.No, "work entered");
        if (work.Refuse) throw new WorkRefusedException();
        await Task.Delay(work.TakeMs);
        await Trace.HoldAsync(work.CabId, work.No, "working");
        session.Store(new Work { CabId = work.CabId, No = work.No });
    }
}

// Loses a reply: once the method has finished, its work saved and its key kept, the call's stream is reset
public class LoseReply : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request, ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        var reply = await continuation(request, context);
        var work = request as DoWork ?? (request as KeyedWork)?.Work;
        if (work?.LoseReply == true && Trace.FirstTime($"reply {work.CabId} {work.No}"))
        {
            await Trace.AddAsync(work.CabId, work.No, "reply lost");
            context.GetHttpContext().Abort();
        }

        return reply;
    }
}

public static class Other
{
    public static IHost Build(string connection, string schema, Ports ports)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Development", ApplicationName = typeof(Other).Assembly.GetName().Name
        });
        Net.Quiet(builder.Logging);
        builder.WebHost.ConfigureKestrel(k => k.ListenLocalhost(ports.Calls, o => o.Protocols = HttpProtocols.Http2));
        builder.Host.UseWolverine(opts =>
        {
            opts.ApplicationAssembly = typeof(Other).Assembly;
            opts.Durability.Mode = DurabilityMode.Solo;
            opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(WorkHandler));
            opts.Services.AddMarten(m =>
            {
                m.Connection(connection);
                m.DatabaseSchemaName = schema;
                m.DisableNpgsqlLogging = true;
                m.Schema.For<Work>();
            }).IntegrateWithWolverine(x => x.MessageStorageSchemaName = schema);
            opts.Policies.AutoApplyTransactions();
            opts.Services.AddResourceSetupOnStartup();
            opts.ListenAtGrpcPort(ports.Orders);
            opts.ListenAtGrpcPort(ports.InlineOrders).ProcessInline();
        });
        builder.Services.AddCodeFirstGrpc(o => o.Interceptors.Add<LoseReply>());
        builder.Services.AddWolverineGrpc(grpc => grpc.IncludeCodeFirstContract<IWorkCalls>());

        var app = builder.Build();
        app.UseRouting();
        app.MapWolverineGrpcServices();
        return app;
    }
}
