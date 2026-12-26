using System.Net;
using System.Net.Http.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using CritterCabs.Contracts;
using CritterCabs.Dispatch.CabRide;
using Grpc.Net.Client;
using TUnit.Core.Interfaces;

namespace CritterCabs.EndToEnd.Specs;

/// <summary>
/// The whole company as Aspire starts it, with no service's settings given here. It is the settings in the AppHost that are
/// tested: what the services do is held by the other tests.
/// </summary>
[ClassDataSource<Company>(Shared = SharedType.PerTestSession)]
public class WholeCompany(Company company)
{
    [Test]
    public async Task Dispatch_takes_a_ride()
    {
        using var dispatch = company.App.CreateHttpClient("dispatch", "http");
        var ride = Guid.CreateVersion7();

        var answer = await dispatch.PostAsJsonAsync("/rides", new RequestRide(ride, "Harbour", "Pier 7"));

        await Assert.That(answer.StatusCode).IsEqualTo(HttpStatusCode.Created);
        await Assert.That((await dispatch.GetFromJsonAsync<RideStatus>($"/rides/{ride}"))!.Status).IsEqualTo("Looking for a cab");
    }

    [Test]
    public async Task Fleet_answers_over_both_its_ports()
    {
        using var office = company.App.CreateHttpClient("fleet", "http");
        using var channel = GrpcChannel.ForAddress(company.App.GetEndpoint("fleet", "grpc"));

        await Assert.That(await office.GetStringAsync("/cabs/on-shift")).IsEqualTo("[]");
        await Assert.That((await new FleetCalls.FleetCallsClient(channel).FindFreeCabAsync(new CabWanted { Zone = "Harbour" })).Cab).IsNull();
    }

    /// <summary>
    /// The console asks each service about the messages it has given up on. It has to have heard from the service to ask, and the
    /// service has to hear the question
    /// </summary>
    [Test]
    public async Task CritterWatch_and_both_services_hear_each_other()
    {
        using var console = company.App.CreateHttpClient("critterwatch", "http");

        await Assert.That(async () => (await console.GetFromJsonAsync<Answers>("/api/critterwatch/dlq/groups"))!.Services
                .Where(service => service.DatabasesAnswered == 1).Select(service => service.ServiceName))
            .Eventually(services => services.IsEquivalentTo(["Dispatch", "Fleet"]), TimeSpan.FromSeconds(30));
    }

    private record Answers(Answer[] Services);

    private record Answer(string ServiceName, int DatabasesAnswered);
}

public class Company : IAsyncInitializer, IAsyncDisposable
{
    private DistributedApplication? _app;

    public DistributedApplication App => _app!;

    public async Task InitializeAsync()
    {
        using var patience = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.CritterCabs_AppHost>(patience.Token);
        _app = await builder.BuildAsync(patience.Token);
        await _app.StartAsync(patience.Token);
        await Task.WhenAll(new[] { "fleet", "dispatch" }.Select(service => _app.ResourceNotifications.WaitForResourceHealthyAsync(service, WaitBehavior.StopOnResourceUnavailable, patience.Token)));
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null) await _app.DisposeAsync();
    }
}
