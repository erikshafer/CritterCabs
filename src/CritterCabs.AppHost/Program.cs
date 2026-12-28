using Aspire.Hosting.Dotnet;

// Starts the whole company on one PC: PostgreSQL, Fleet, Dispatch and the CritterWatch console. Nothing is kept, so each start
// begins with empty databases
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithImageTag("19.0");

var console = Service("critterwatch", "Console", "CritterWatch").AsCritterWatch();

// Two copies of Fleet share the cabs, and when one dies the other goes on with all of them. Aspire gives them one address, and
// hands each new connection to a copy that runs. A dead one stays dead until someone starts it on the dashboard
var fleet = Service("fleet", "Fleet", "Fleet").WithGrpcPort().WithReplicas(2);

// Each service calls the other. The addresses are known before either runs, so neither waits for the other
var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithGrpcPort();
fleet.WithEnvironment("Services__Dispatch", dispatch.GetEndpoint("grpc"));
dispatch.WithEnvironment("Services__Fleet", fleet.GetEndpoint("grpc"));
ReportsToConsole(fleet);
ReportsToConsole(dispatch);

// Drivers and customers that run the company by themselves, once someone starts them on the dashboard. They know of it what a
// terminal and a customer's phone would. Simulator:Seconds, Simulator:Cabs and Simulator:Customers can be given to this program
var simulator = builder.AddDotnetProject("simulator", "../CritterCabs.Simulator/CritterCabs.Simulator.csproj")
    .WithEnvironment("Simulator__Fleet", fleet.GetEndpoint("http"))
    .WithEnvironment("Simulator__Terminals", fleet.GetEndpoint("grpc"))
    .WithEnvironment("Simulator__Dispatch", dispatch.GetEndpoint("http"))
    .WithExplicitStart();
foreach (var setting in builder.Configuration.GetSection("Simulator").GetChildren()) simulator.WithEnvironment($"Simulator__{setting.Key}", setting.Value);

builder.Build().Run();

// A project, with a database of its own. In Production it would need code that is written ahead, and CritterWatch's actions a licence key
IResourceBuilder<DotnetProjectResource> Service(string name, string project, string database)
{
    var store = postgres.AddDatabase($"{name}-db", name);
    return builder.AddDotnetProject(name, $"../CritterCabs.{project}/CritterCabs.{project}.csproj")
        .WithHttpEndpoint()
        .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
        .WithEnvironment("OTEL_EXPORTER_OTLP_TIMEOUT", "1000") // Or it takes 10 seconds more to stop once the dashboard is gone
        .WithReference(store, connectionName: database)
        .WaitFor(store);
}

// WithCritterWatch draws the line on the dashboard and waits for the console. The two settings are what the service reads
void ReportsToConsole(IResourceBuilder<DotnetProjectResource> service) => service
    .WithHttpHealthCheck("/health")
    .WithCritterWatch(console)
    .WithEnvironment("CritterWatch__Console", console.GetEndpoint("http"))
    .WithEnvironment("CritterWatch__Service", service.GetEndpoint("http"));

static class Ports
{
    // Without TLS, a port takes gRPC only when it speaks nothing but HTTP/2. So a service that is called has two, one for each
    public static IResourceBuilder<DotnetProjectResource> WithGrpcPort(this IResourceBuilder<DotnetProjectResource> service) => service
        .WithHttpEndpoint(name: "grpc")
        .WithEnvironment("Kestrel__Endpoints__Http__Url", $"http://localhost:{service.GetEndpoint("http").Property(EndpointProperty.TargetPort)}")
        .WithEnvironment("Kestrel__Endpoints__Grpc__Url", $"http://localhost:{service.GetEndpoint("grpc").Property(EndpointProperty.TargetPort)}")
        .WithEnvironment("Kestrel__Endpoints__Grpc__Protocols", "Http2");
}
