// What a retry below Wolverine's gRPC client sends: the headers of the first try, or fresh ones. In this folder: dotnet run --file retry-headers.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project ../Contracts
#:package WolverineFx
#:package WolverineFx.Grpc
#:package WolverineFx.RuntimeCompilation

using System.Net;
using System.Net.Http.Headers;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.Options;
using Spike08;
using Wolverine;
using Wolverine.Grpc.Client;

using var caller = await Host.CreateDefaultBuilder()
    .UseEnvironment("Development")
    .ConfigureLogging(x => x.ClearProviders())
    .UseWolverine(opts =>
    {
        opts.Discovery.DisableConventionalDiscovery().IncludeType(typeof(CallerHandler));
        opts.Services.AddWolverineGrpcClient<FleetCalls.FleetCallsClient>(o => o.Address = new Uri("http://localhost:1"))
            .HttpClientBuilder!
            .ConfigurePrimaryHttpMessageHandler(() => new FailsOnce())
            .AddHttpMessageHandler(() => new Retry());

        // Up to 7.4.3 a proto-first client's interceptor doesn't see the handler's own context (mended on main by #7018). This one does
        var name = typeof(FleetCalls.FleetCallsClient).FullName!;
        opts.Services.Configure<GrpcClientFactoryOptions>(name, client => client.InterceptorRegistrations.Add(new InterceptorRegistration(
            InterceptorScope.Client,
            services => new WolverineGrpcClientPropagationInterceptor(services, services.GetRequiredService<IOptionsMonitor<WolverineGrpcClientOptions>>(), name))));
    })
    .StartAsync();

await caller.MessageBus().InvokeAsync(new Act());

public record Act;

public class CallerHandler
{
    public static IMessageContext? Context;

    public static async Task Handle(Act act, IMessageContext context, FleetCalls.FleetCallsClient fleet)
    {
        Context = context;
        context.CorrelationId = "before the first try";
        await fleet.AskAsync(new Question { Number = 1 });
    }
}

// As a Polly policy on HttpClientBuilder, which is a DelegatingHandler too
public class Retry : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        var answer = await base.SendAsync(call, token);
        if (answer.IsSuccessStatusCode) return answer;

        CallerHandler.Context!.CorrelationId = "after the first try";
        return await base.SendAsync(call, token);
    }
}

// Plays the server, so that none has to run
public class FailsOnce : HttpMessageHandler
{
    private int _tries;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage call, CancellationToken token)
    {
        Console.WriteLine($"try {++_tries}: the context's correlation id is \"{CallerHandler.Context!.CorrelationId}\", and the call's header says \"{call.Headers.GetValues("correlation-id").Single()}\"");
        if (_tries == 1) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Version = HttpVersion.Version20, RequestMessage = call });

        // An empty message
        var answer = new HttpResponseMessage(HttpStatusCode.OK) { Version = HttpVersion.Version20, RequestMessage = call, Content = new ByteArrayContent(new byte[5]) };
        answer.Content.Headers.ContentType = new MediaTypeHeaderValue("application/grpc");
        answer.TrailingHeaders.Add("grpc-status", "0");
        return Task.FromResult(answer);
    }
}
