using Aspire.Hosting.Dotnet;

// Starts the whole company on one PC: PostgreSQL, Fleet, Dispatch and the CritterWatch console. Nothing is kept, so each start
// begins with empty databases
var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithImageTag("19.0");

var console = Service("critterwatch", "Console", "CritterWatch").AsCritterWatch();

// Without TLS, a port takes gRPC only when it speaks nothing but HTTP/2. So Fleet has two, one for each
var fleet = Service("fleet", "Fleet", "Fleet").WithHttpEndpoint(name: "grpc");
fleet
    .WithEnvironment("Kestrel__Endpoints__Http__Url", $"http://localhost:{fleet.GetEndpoint("http").Property(EndpointProperty.TargetPort)}")
    .WithEnvironment("Kestrel__Endpoints__Grpc__Url", $"http://localhost:{fleet.GetEndpoint("grpc").Property(EndpointProperty.TargetPort)}")
    .WithEnvironment("Kestrel__Endpoints__Grpc__Protocols", "Http2");
ReportsToConsole(fleet);

var dispatch = Service("dispatch", "Dispatch", "Dispatch").WithEnvironment("Services__Fleet", fleet.GetEndpoint("grpc"));
ReportsToConsole(dispatch);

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
