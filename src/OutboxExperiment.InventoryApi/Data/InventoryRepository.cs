using System.Data;
using Dapper;
using Npgsql;

namespace OutboxExperiment.InventoryApi.Data;

public sealed class InventoryRepository(NpgsqlDataSource dataSource) : IInventoryRepository
{
    private const string UpdateStockSql = """
        update stock
        set quantity = quantity - @quantity
        where sku = @sku
        """;

    private const string InsertReservationSql = """
        insert into reservations (order_id, sku, quantity)
        values (@orderId, @sku, @quantity)
        """;

    public async Task ReserveAsync(Guid orderId, string sku, int quantity, CancellationToken ct)
    {
        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        await ReserveInTransactionAsync(connection, transaction, orderId, sku, quantity, ct);
        await transaction.CommitAsync(ct);
    }

    // The message ID and the reservation are written in ONE local transaction. If they were separate,
    // a crash between them would give either a lost or a duplicate reservation: dual write again.
    public async Task<bool> ReserveOnceAsync(Guid messageId, Guid orderId, string sku, int quantity, CancellationToken ct)
    {
        const string insertProcessedSql = """
            insert into processed_messages (message_id)
            values (@messageId)
            on conflict (message_id) do nothing
            """;

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);

        var inserted = await connection.ExecuteAsync(
            new CommandDefinition(insertProcessedSql, new { messageId }, transaction, cancellationToken: ct));
        if (inserted == 0)
        {
            // Already processed: a duplicate delivery. Nothing is reserved.
            await transaction.CommitAsync(ct);
            return false;
        }

        await ReserveInTransactionAsync(connection, transaction, orderId, sku, quantity, ct);
        await transaction.CommitAsync(ct);
        return true;
    }

    private static async Task ReserveInTransactionAsync(
        IDbConnection connection, IDbTransaction transaction, Guid orderId, string sku, int quantity, CancellationToken ct)
    {
        await connection.ExecuteAsync(
            new CommandDefinition(UpdateStockSql, new { sku, quantity }, transaction, cancellationToken: ct));
        await connection.ExecuteAsync(
            new CommandDefinition(InsertReservationSql, new { orderId, sku, quantity }, transaction, cancellationToken: ct));
    }
}
