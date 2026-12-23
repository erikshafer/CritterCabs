using CritterWatch.Services.Hosting;
using Wolverine;
using Wolverine.Postgresql;

// The CritterWatch console: <connection> <port>. In Development it needs no licence key
if (args is not [var connection, var port]) throw new ArgumentException("Two arguments are needed");

var output = Console.Out;
Console.SetOut(TextWriter.Null); // Setting up the tables writes their SQL to the console

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders().AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.WebHost.UseUrls($"http://127.0.0.1:{port}");
builder.AddCritterWatch(connection, opts =>
{
    // Without this line the console stays empty, and says nothing about it
    if (Environment.GetEnvironmentVariable("SPIKE_NO_LISTENER") == null) opts.ListenToPostgresqlQueue("critterwatch");
});

var app = builder.Build();
app.UseCritterWatch();
await app.StartAsync();
output.WriteLine("READY");

while (await Console.In.ReadLineAsync() is { } line && line != "stop")
{
}

await app.StopAsync();
