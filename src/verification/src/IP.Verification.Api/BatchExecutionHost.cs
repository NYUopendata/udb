using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

// All work is awaited under host lifetime, never the HTTP request lifetime. The
// durable journal is the queue; process memory contains only a disposable scan position.
internal sealed class BatchExecutionHost(IServiceScopeFactory scopes, IOptions<BatchExecutionOptions> settings,
    TimeProvider clock, ILogger<BatchExecutionHost> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = settings.Value;
        if (options.Mode != "Enabled") return;
        BatchWorkCursor? cursor = null;
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                BatchWorkPage page;
                await using (var scope = scopes.CreateAsyncScope())
                    page = await scope.ServiceProvider.GetRequiredService<IBatchWorkSource>().ReadAsync(cursor, options.MaximumOperationsPerScan, stoppingToken);
                cursor = page.NextCursor;
                if (page.UnavailableCount > 0) logger.LogWarning("Batch discovery found {Count} unverifiable journals.", page.UnavailableCount);
                foreach (var candidate in page.Candidates)
                {
                    stoppingToken.ThrowIfCancellationRequested();
                    try
                    {
                        await using var scope = scopes.CreateAsyncScope();
                        var identity = await scope.ServiceProvider.GetRequiredService<IBatchActorResolver>()
                            .ResolveAsync(candidate.OriginalActor.Issuer, candidate.OriginalActor.Subject, stoppingToken);
                        var actor = identity.Actor;
                        if (identity.Status != BatchActorStatus.Current || actor is null
                            || actor.Issuer != candidate.OriginalActor.Issuer || actor.Subject != candidate.OriginalActor.Subject
                            || string.IsNullOrWhiteSpace(actor.LegacyUserKey)) continue;
                        var result = await scope.ServiceProvider.GetRequiredService<BatchExecutionService>().ExecuteAsync(actor, candidate.Name, stoppingToken);
                        if (result.Outcome != BatchExecutionOutcome.Finished)
                            logger.LogInformation("Batch execution deferred with outcome {Outcome}.", result.Outcome);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { throw; }
                    catch (Exception) { logger.LogWarning("Batch execution interrupted; durable state will be revalidated before further work."); }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
            catch (Exception) { logger.LogWarning("Batch discovery unavailable; no completion inferred."); }
            try { await Task.Delay(TimeSpan.FromMilliseconds(options.PollIntervalMilliseconds), clock, stoppingToken); }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
        }
    }
}
