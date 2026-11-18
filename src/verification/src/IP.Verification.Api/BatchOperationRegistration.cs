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
internal static class BatchOperationRegistration
{
    public static IServiceCollection AddBatchOperations(this IServiceCollection services)
    {
        services.AddOptions<BatchOperationOptions>().BindConfiguration("VerificationBatch")
            .Validate(o => o.IsValid(), "Invalid batch operation configuration.").ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IBatchRespondRepository>(provider =>
        {
            var batch = provider.GetRequiredService<IOptions<BatchOperationOptions>>().Value;
            var storage = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return batch.Mode == "Unconfigured" || storage.Mode == "Unconfigured" ? new UnconfiguredBatchRespondRepository()
                : new SqlBatchRespondRepository(new(storage.ConnectionString, storage.ExpectedMachine),
                    new(batch.MaximumItems, TimeSpan.FromSeconds(storage.IdempotencyRetentionSeconds)));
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
