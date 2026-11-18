namespace IP.Verification.Api;

// Replays durable deletion intents after a request disconnect, process crash, or storage outage.
internal sealed class SignatureAttachmentCleanupWorker(IServiceScopeFactory scopes,
    ILogger<SignatureAttachmentCleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    var runtime = scope.ServiceProvider.GetRequiredService<SignatureAttachmentDeletionRuntime>();
                    if (runtime.Repository is not null)
                        await runtime.Repository.ReconcilePendingAsync(20, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception error)
                {
                    // The pending rows remain authoritative and will be retried on the next tick.
                    logger.LogWarning("Signature attachment cleanup reconciliation failed ({ErrorType}).",
                        error.GetType().Name);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
}
