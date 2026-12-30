using System.Text.Json;

namespace Spike10.Fleet;

// Everything that the measuring program hears of this copy, one line each
public static class Out
{
    private static readonly Lock Lock = new();
    private static TextWriter _out = TextWriter.Null;

    // Setting up the tables writes their SQL to the console, so nobody else gets to write there
    public static void Take()
    {
        _out = Console.Out;
        Console.SetOut(TextWriter.Null);
    }

    public static void Tell(string what)
    {
        lock (Lock)
        {
            _out.WriteLine($"{DateTimeOffset.UtcNow:O} {what.ReplaceLineEndings(" ")}");
            _out.Flush();
        }
    }

    public static void Answer(string id, object? answer) => Tell($"ANSWER {id} {JsonSerializer.Serialize(answer)}");
}

// The copy's log, as it would stand on a console
public sealed class Log(LogLevel from) : ILoggerProvider
{
    public ILogger CreateLogger(string category) => new Logger(category, from);

    public void Dispose()
    {
    }

    private class Logger(string category, LogLevel from) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel level) => level >= from && level != LogLevel.None; // Wolverine writes its own commands at None

        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? e, Func<TState, Exception?, string> format)
        {
            if (IsEnabled(level)) Out.Tell($"LOG {level} {category} {format(state, e)}{(e == null ? "" : $" [{e.GetType().Name}: {e.Message}]")}");
        }
    }
}
