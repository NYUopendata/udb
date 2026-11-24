using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed class BatchExecutionOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumOperationsPerScan { get; set; }
    public int PollIntervalMilliseconds { get; set; }
}
internal static class BatchExecutionRegistration
{
    public static IServiceCollection AddBatchExecution(this IServiceCollection services)
    {
        services.AddOptions<BatchExecutionOptions>().BindConfiguration("VerificationBatchExecution")
            .Validate(o => o.Mode == "Unconfigured" || o.Mode == "Enabled" && o.MaximumOperationsPerScan > 0 && o.PollIntervalMilliseconds > 0,
                "Invalid batch execution configuration.")
            .Validate<IOptions<BatchOperationOptions>, IOptions<VerificationPersistenceOptions>, IServiceProviderIsService>((o, batch, storage, registered) =>
                o.Mode == "Unconfigured" || batch.Value.Mode == "Enabled" && storage.Value.IsLegacy
                && registered.IsService(typeof(IBatchActorResolver)), "Batch execution requires configured storage, admission policy and a current actor resolver.")
            .ValidateOnStart();
        // Batch journals are not yet migrated to the legacy persistence path.
        services.TryAddScoped<IBatchWorkSource, UnconfiguredBatchWorkSource>();
        services.TryAddScoped<IBatchItemRunner, UnconfiguredBatchItemRunner>();
        services.AddScoped<BatchExecutionService>();
        services.AddHostedService<BatchExecutionHost>();
        return services;
    }
}

internal sealed class UnconfiguredBatchWorkSource : IBatchWorkSource
{
    public Task<BatchWorkPage> ReadAsync(BatchWorkCursor? after, int limit, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredBatchItemRunner : IBatchItemRunner
{
    public Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request,
        CancellationToken cancellationToken = default) => throw new VerificationPersistenceUnavailableException();
}
