using System.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Wolverine;
using Wolverine.CritterWatch;
using Wolverine.Http.Transport;

namespace CritterCabs.ServiceDefaults;

/// <summary>
/// What each service does so that it can be watched. It reports only where its settings name an address, which the AppHost
/// gives. Without one, as in the specs, a service runs as it would without this.
/// </summary>
public static class Defaults
{
    private const string Console = "CritterWatch:Console";
    private const string Service = "CritterWatch:Service";

    /// <summary>Whether it answers, and its logs, traces and measurements for Aspire's dashboard</summary>
    public static void AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks();

        if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is null) return;

        builder.Logging.AddFilter("System.Net.Http.HttpClient.Wolverine", LogLevel.Warning); // Four lines for each report to CritterWatch
        builder.Logging.AddOpenTelemetry(logging => logging.IncludeFormattedMessage = true);
        builder.AddOpenTelemetry()
            .WithTracing(tracing => tracing
                .AddSource("Microsoft.AspNetCore", "System.Net.Http", "Wolverine")
                .SetSampler(new ParentBasedSampler(new StartsWithARequest())))
            .WithMetrics(metrics => metrics
                .AddMeter("Microsoft.AspNetCore.*", "System.Net.Http", "System.Runtime", "Wolverine*"))
            .UseOtlpExporter();
    }

    /// <summary>
    /// The service reports to CritterWatch over HTTP. It has a database of its own, and a queue there is one that the console
    /// can't reach.
    /// </summary>
    public static void ReportToCritterWatch(this WolverineOptions opts, IConfiguration configuration)
    {
        if (configuration[Console] is not { } console) return;

        var service = configuration[Service]
                      ?? throw new InvalidOperationException($"A service that reports to CritterWatch needs its own address, named {Service}");
        opts.UseHttpTransport();
        opts.AddCritterWatchMonitoring(
            new Uri(new Uri(console), "/_wolverine/batch/critterwatch"),
            new Uri(new Uri(service), "/_wolverine/batch/critterwatch-control"));
    }

    /// <summary>Where Aspire asks whether the service answers, and where CritterWatch's commands come in</summary>
    public static void MapDefaultEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health");
        if (app.Configuration[Console] is not null) app.MapWolverineHttpTransportEndpoints();
    }

    // A trace starts with a request from outside, and holds all that comes of it. Without this, most of them would be reports
    // to CritterWatch and Wolverine's own housekeeping
    private class StartsWithARequest : Sampler
    {
        public override SamplingResult ShouldSample(in SamplingParameters parameters) => new(
            parameters.Kind == ActivityKind.Server && !IsHousekeeping(parameters.Tags) ? SamplingDecision.RecordAndSample : SamplingDecision.Drop);

        // Nothing comes of a look, such as the one a customer's phone takes every second. The dashboard would soon hold little else
        private static bool IsHousekeeping(IEnumerable<KeyValuePair<string, object?>>? tags) =>
            tags is not null && tags.Any(tag => tag switch
            {
                { Key: "http.request.method", Value: "GET" } => true,
                { Key: "url.path", Value: string path } => path.StartsWith("/_wolverine"),
                _ => false
            });
    }
}
