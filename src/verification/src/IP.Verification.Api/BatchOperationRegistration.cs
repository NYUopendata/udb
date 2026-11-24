using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class BatchOperationOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumItems { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumItems > 0;
}
public sealed record BatchOperationListRuntime(BatchOperationListService? Service);
internal static class BatchOperationRegistration
{
    public static IServiceCollection AddBatchOperations(this IServiceCollection services)
    {
        services.AddOptions<BatchOperationOptions>().BindConfiguration("VerificationBatch")
            .Validate(o => o.IsValid(), "Invalid batch operation configuration.").ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        // Batch journals are not yet migrated to the legacy persistence path.
        services.TryAddScoped<IBatchRespondRepository, UnconfiguredBatchRespondRepository>();
        services.TryAddScoped<IBatchOperationListRepository, UnconfiguredBatchOperationListRepository>();
        services.AddScoped<BatchOperationListRuntime>(provider =>
        {
            var policy = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            if (policy.Mode == "Unconfigured") return new(null);
            return new(new(provider.GetRequiredService<IP.Verification.Application.Authorization.ResourceAuthorizer>(),
                provider.GetRequiredService<IBatchOperationListRepository>(), new AesPageTokenCodec(Convert.FromBase64String(policy.TokenKeyBase64)),
                new(policy.DefaultPageSize, policy.MaximumPageSize, TimeSpan.FromSeconds(policy.TokenLifetimeSeconds)),
                provider.GetRequiredService<TimeProvider>()));
        });
        services.AddScoped<BatchRespondService>();
        return services;
    }
}
internal sealed class UnconfiguredBatchRespondRepository : IBatchRespondRepository
{
    public Task<BatchAdmissionResult> AdmitAsync(IP.Verification.Application.Authorization.VerificationActor actor,
        BatchRespondRequest request, CancellationToken cancellationToken = default) => throw new VerificationPersistenceUnavailableException();
    public Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredBatchOperationListRepository : IBatchOperationListRepository
{
    public Task<BatchOperationListRead> ReadAsync(string parent, BatchOperationWindow window, CancellationToken cancellationToken = default)
        => throw new VerificationPersistenceUnavailableException();
}
