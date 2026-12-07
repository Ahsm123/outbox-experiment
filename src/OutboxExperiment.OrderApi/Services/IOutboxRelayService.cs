namespace OutboxExperiment.OrderApi.Services;

public interface IOutboxRelayService
{
    Task RelayUnsentAsync(CancellationToken ct);
}
