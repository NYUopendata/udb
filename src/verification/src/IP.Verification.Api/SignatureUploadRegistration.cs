using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record SignatureUploadRuntime(SignatureUploadService? Service, TimeSpan OperationTimeout);
public sealed record SignatureAttachmentDeletionRuntime(LegacyConsolidatedSignatureAttachmentDeletionRepository? Repository,
    TimeSpan OperationTimeout);
public sealed record SignatureHistoryRuntime(LegacyConsolidatedSignatureSubmissionHistoryRepository? Repository,
    TimeSpan OperationTimeout, SignatureHistoryListService? ListService = null);
internal static class SignatureUploadRegistration
{
    public static IServiceCollection AddSignatureUploads(this IServiceCollection services)
    {
        services.AddScoped<SignatureUploadRuntime>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (storage.Mode == "Unconfigured" || !sql.IsLegacy) return new(null, TimeSpan.Zero);
            var database = sql.Database();
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            var files = provider.GetRequiredService<ISignatureFileStore>();
            var timeout = TimeSpan.FromSeconds(storage.DependencyTimeoutSeconds);
            return new(new(authorizer, new LegacyConsolidatedSignatureUploadRequestJournal(database, sql.Retention),
                new(authorizer, new LegacyConsolidatedSignatureUploadJournal(database), files, timeout),
                new LegacyConsolidatedSignatureSubmissionRepository(database, authorizer, files, timeout)), timeout);
        });
        services.TryAddScoped<ISignatureFileContentDeleter>(provider =>
            provider.GetRequiredService<ISignatureFileStore>() as ISignatureFileContentDeleter
            ?? new UnconfiguredSignatureFileContentDeleter());
        services.AddScoped<SignatureAttachmentDeletionRuntime>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (storage.Mode == "Unconfigured" || !sql.IsLegacy) return new(null, TimeSpan.Zero);
            var timeout = TimeSpan.FromSeconds(storage.DependencyTimeoutSeconds);
            var deleter = provider.GetRequiredService<ISignatureFileContentDeleter>();
            if (deleter is UnconfiguredSignatureFileContentDeleter) return new(null, timeout);
            return new(new(sql.Database(), provider.GetRequiredService<ResourceAuthorizer>(), deleter, timeout), timeout);
        });
        services.AddScoped<SignatureHistoryRuntime>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (storage.Mode == "Unconfigured" || !sql.IsLegacy) return new(null, TimeSpan.Zero);
            var timeout = TimeSpan.FromSeconds(storage.DependencyTimeoutSeconds);
            var repository = new LegacyConsolidatedSignatureSubmissionHistoryRepository(sql.Database(),
                provider.GetRequiredService<ISignatureFileStore>(), timeout);
            var pagination = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            SignatureHistoryListService? list = pagination.Mode == "Unconfigured" ? null : new(
                provider.GetRequiredService<ResourceAuthorizer>(), repository,
                new AesPageTokenCodec(Convert.FromBase64String(pagination.TokenKeyBase64)),
                new(pagination.DefaultPageSize, pagination.MaximumPageSize,
                    TimeSpan.FromSeconds(pagination.TokenLifetimeSeconds)),
                provider.GetRequiredService<TimeProvider>());
            return new(repository, timeout, list);
        });
        services.AddHostedService<SignatureAttachmentCleanupWorker>();
        return services;
    }
}

internal sealed class UnconfiguredSignatureFileContentDeleter : ISignatureFileContentDeleter
{
    public Task DeleteAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
        => throw new IOException("Signature content deletion is not configured.");
}
