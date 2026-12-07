using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using Serilog;

namespace OutboxExperiment.ServiceDefaults.Experiment;

public sealed class CrashInjector(ExperimentSettings settings, NpgsqlDataSource dataSource, ILogger<CrashInjector> logger)
{
    public async Task CrashIfConfiguredAsync(CrashPoint point, Guid orderId, CancellationToken ct)
    {
        if (settings.CrashAt != point)
        {
            return;
        }
        
        const string sql = """
            insert into crash_log (crash_point, order_id)
            values (@crashPoint, @orderId)
            on conflict do nothing
            """;

        await using var connection = await dataSource.OpenConnectionAsync(ct);
        var inserted = await connection.ExecuteAsync(
            new CommandDefinition(sql, new { crashPoint = point.ToString(), orderId }, cancellationToken: ct));
        if (inserted == 0)
        {
            return;
        }

        logger.LogWarning("Injected crash at {CrashPoint} for order {OrderId}", point, orderId);
        Log.CloseAndFlush();

        Environment.FailFast($"Injected crash at {point} for order {orderId}");
    }
}
