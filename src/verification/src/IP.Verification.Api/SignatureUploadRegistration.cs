using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record SignatureUploadRuntime(SignatureUploadService? Service, TimeSpan OperationTimeout);
public sealed record SignatureAttachmentDeletionRuntime(SqlSignatureAttachmentDeletionRepository? Repository,
    TimeSpan OperationTimeout);
public sealed record SignatureHistoryRuntime(SqlSignatureSubmissionHistoryRepository? Repository,
    TimeSpan OperationTimeout, SignatureHistoryListService? ListService = null);
internal static class SignatureUploadRegistration
{
    public static IServiceCollection AddSignatureUploads(this IServiceCollection services)
    {
        // Signature upload, deletion and history are not yet migrated to the legacy persistence path.
        services.AddScoped<SignatureUploadRuntime>(_ => new(null, TimeSpan.Zero));
        services.TryAddScoped<ISignatureFileContentDeleter>(provider =>
            provider.GetRequiredService<ISignatureFileStore>() as ISignatureFileContentDeleter
            ?? new UnconfiguredSignatureFileContentDeleter());
        services.AddScoped<SignatureAttachmentDeletionRuntime>(_ => new(null, TimeSpan.Zero));
        services.AddScoped<SignatureHistoryRuntime>(_ => new(null, TimeSpan.Zero));
        services.AddHostedService<SignatureAttachmentCleanupWorker>();
        return services;
    }
}

internal sealed class UnconfiguredSignatureFileContentDeleter : ISignatureFileContentDeleter
{
    public Task DeleteAsync(StoredSignatureFile expected, CancellationToken cancellationToken)
        => throw new IOException("Signature content deletion is not configured.");
}
