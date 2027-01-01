using System.Runtime.InteropServices;
using CritterCabs.Simulator;
using Microsoft.Extensions.Configuration;

// Plays the drivers and the customers, against services that run already. It knows of them only their addresses
var settings = new ConfigurationBuilder().AddEnvironmentVariables().AddCommandLine(args).Build().GetSection("Simulator");
Uri Address(string name) => new(settings[name] ?? throw new InvalidOperationException($"An address is missing. It is the setting Simulator:{name}"));

var company = new Company(Address("Fleet"), Address("Terminals"), Address("Dispatch"));

// Without a time it goes on until someone stops it, and says at once when it sees something wrong. With one it sees every ride to
// its end, sends the drivers home, and says whether all was well
var time = settings.GetValue<double?>("Seconds") is { } seconds ? TimeSpan.FromSeconds(seconds) : Timeout.InfiniteTimeSpan;
var day = new Day(company, settings.GetValue<int?>("Cabs") ?? 20, settings.GetValue<int?>("Customers") ?? 25);

using var stop = new CancellationTokenSource();
using var interrupted = PosixSignalRegistration.Create(PosixSignal.SIGINT, Stop);
using var terminated = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Stop);

try
{
    return await day.RunAsync(time, stop.Token) ? 0 : 1;
}
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    return day.Stopped() ? 0 : 1; // The rides that are open stay open. The next run takes the cabs over as they are
}

void Stop(PosixSignalContext signal)
{
    signal.Cancel = true;
    stop.Cancel();
}
