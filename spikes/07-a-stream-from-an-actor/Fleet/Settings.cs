namespace Spike07.Fleet;

// What one copy is told by its environment, as SPIKE_<name>
public record Settings(string Copy, string Connection, int Port, string Shape, string Signal, bool Ends, bool Pings, string Rule, bool Tells, int StopLimit)
{
    public static Settings Read() => new(
        Text("COPY", "A"),
        Text("CONNECTION", "Host=127.0.0.1;Database=none;Username=none"), // codegen-preview needs no database
        int.Parse(Text("PORT", "5470")),
        Text("SHAPE", "bell"), // told, look, bell or screen: what the cab does with a new offer, beside recording it
        Text("SIGNAL", "own"), // own: the cab's NOTIFY with its id. marten: UseListenNotifyForEventAppends
        Text("ENDS", "no") == "yes", // Whether an open stream ends by itself once this copy begins to stop
        Text("PINGS", "no") == "yes", // Whether this copy sends keep-alive pings, every 5 seconds
        Text("RULE", "fleet"), // fleet: Fleet's rule for NpgsqlException. none. any: a retry rule that matches every error
        Text("TELLS", "no") == "yes", // Whether it logs all that a default host logs, and says when a trace comes out
        int.Parse(Text("STOPLIMIT", "0"))); // HostOptions.ShutdownTimeout in seconds, or 0 for .NET's own 30

    private static string Text(string name, string otherwise) => Environment.GetEnvironmentVariable($"SPIKE_{name}") ?? otherwise;
}
