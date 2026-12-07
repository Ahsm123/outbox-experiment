using Dapper;
using Npgsql;
using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Data;

public sealed class OutboxRepository(NpgsqlDataSource dataSource) : IOutboxRepository
{
    public async Task<IReadOnlyList<OutboxMessage>> GetUnsentAsync(CancellationToken ct)
    {
        const string sql = """
            select o.id, o.order_id, o.payload::text, o.created_at_utc, o.sent_at_utc
            from outbox o
            where o.sent_at_utc is null
            order by o.created_at_utc
            """;

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        var messages = await connection.QueryAsync<OutboxMessage>(new CommandDefinition(sql, cancellationToken: ct));
        return messages.ToList();
    }

    public async Task MarkSentAsync(Guid id, CancellationToken ct)
    {
        const string sql = """
            update outbox
            set sent_at_utc = now()
            where id = @id
            """;

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await connection.ExecuteAsync(new CommandDefinition(sql, new { id }, cancellationToken: ct));
    }
}
