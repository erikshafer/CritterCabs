// Whether what a service adds to a client's HTTP pipeline still runs in each of measure 6's two ways. Not a repro of a bug. In this folder: dotnet run --file pipeline.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project Protos

#pragma warning disable ASP0000 // a small program, with one provider for each way

using System.Net;
using Grpc.Core;
using Grpc.Net.ClientFactory;
using Repro;

foreach (var way in new[] { "the channel's handler", "the primary handler" })
{
    var (added, end) = (0, 0);
    var services = new ServiceCollection();

    // The service's own, such as a retry
    services.AddGrpcClient<Greeter.GreeterClient>(o => o.Address = new Uri("http://other"))
        .AddHttpMessageHandler(() => new Counting(() => added++));

    // The specs', on top of it
    var name = typeof(Greeter.GreeterClient).Name;
    if (way == "the channel's handler")
        services.Configure<GrpcClientFactoryOptions>(name, o => o.ChannelOptionsActions.Add(channel => channel.HttpHandler = new End(() => end++)));
    else
        services.AddHttpClient(name).ConfigurePrimaryHttpMessageHandler(() => new End(() => end++));

    await using var provider = services.BuildServiceProvider();
    try
    {
        await provider.GetRequiredService<Greeter.GreeterClient>().GreetAsync(new Hello());
    }
    catch (RpcException)
    {
    }

    Console.WriteLine($"{way}: the spec's handler was called {end} time(s), and the service's own {added} time(s)");
}

// Stands for the other host's test server
public class End(Action called) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        called();
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound) { RequestMessage = request, Version = HttpVersion.Version20 });
    }
}

public class Counting(Action called) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        called();
        return base.SendAsync(request, token);
    }
}
