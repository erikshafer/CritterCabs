using Npgsql;

namespace Spike05.Cabs;

// What a handler did and when, in a table of its own and outside the handler's transaction, so that a run that never
// finished or never saved is seen too
public sealed class Trace(string connection)
{
    private readonly NpgsqlDataSource _source = NpgsqlDataSource.Create(connection);

    public async Task AddAsync(Guid cab, int no, string node, string what)
    {
        await using var command = _source.CreateCommand("insert into trace (at, cab, no, node, what) values ($1, $2, $3, $4, $5)");
        command.Parameters.AddWithValue(DateTimeOffset.UtcNow);
        command.Parameters.AddWithValue(cab);
        command.Parameters.AddWithValue(no);
        command.Parameters.AddWithValue(node);
        command.Parameters.AddWithValue(what);
        await command.ExecuteNonQueryAsync();
    }
}
