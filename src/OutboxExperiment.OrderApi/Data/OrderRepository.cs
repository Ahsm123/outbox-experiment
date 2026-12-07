using Dapper;
using Npgsql;
using OutboxExperiment.OrderApi.Models;

namespace OutboxExperiment.OrderApi.Data;

public sealed class OrderRepository(NpgsqlDataSource dataSource) : IOrderRepository
{
    private const string InsertOrderSql = """
        insert into orders (id, sku, quantity, created_at_utc)
        values (@Id, @Sku, @Quantity, @CreatedAtUtc)
        """;

    public async Task AddAsync(Order order, CancellationToken ct)
    {
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await connection.ExecuteAsync(new CommandDefinition(InsertOrderSql, order, cancellationToken: ct));
    }

    // The order and its event are written in ONE local transaction: either both exist or neither does.
    public async Task AddWithOutboxAsync(Order order, OutboxMessage outboxMessage, CancellationToken ct)
    {
        const string insertOutboxSql = """
            insert into outbox (id, order_id, payload, created_at_utc)
            values (@Id, @OrderId, @Payload::jsonb, @CreatedAtUtc)
            """;

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await connection.ExecuteAsync(
            new CommandDefinition(InsertOrderSql, order, transaction, cancellationToken: ct));
        await connection.ExecuteAsync(
            new CommandDefinition(insertOutboxSql, outboxMessage, transaction, cancellationToken: ct));
        await transaction.CommitAsync(ct);
    }
}
