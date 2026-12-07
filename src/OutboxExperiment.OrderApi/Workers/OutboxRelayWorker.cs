using OutboxExperiment.OrderApi.Services;

namespace OutboxExperiment.OrderApi.Workers;

// Polling relay: every second, publish what is in the outbox and not yet sent.
public sealed class OutboxRelayWorker(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        do
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var relay = scope.ServiceProvider.GetRequiredService<IOutboxRelayService>();
            await relay.RelayUnsentAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
