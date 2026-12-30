namespace Spike10.Fleet;

// What one copy is told by its environment, as SPIKE_<name>
public record Settings(string Copy, string Connection, int Port, string Rule, int Timeout, int Limit, bool Tells)
{
    public static Settings Read() => new(
        Text("COPY", "A"),
        Text("CONNECTION", "Host=127.0.0.1;Database=none;Username=none"),
        int.Parse(Text("PORT", "5480")),
        Text("RULE", "fleet"), // fleet: Fleet's rule for NpgsqlException and OperationCanceledException. none: without it
        int.Parse(Text("TIMEOUT", "0")), // DefaultExecutionTimeout in seconds, or 0 for Wolverine's own 60
        int.Parse(Text("LIMIT", "0")), // MaxConcurrentActorsPerSlot, or 0 for Wolverine's own 50
        Text("TELLS", "no") == "yes"); // Whether its log is at Information, and not at Warning

    private static string Text(string name, string otherwise) => Environment.GetEnvironmentVariable($"SPIKE_{name}") ?? otherwise;
}
