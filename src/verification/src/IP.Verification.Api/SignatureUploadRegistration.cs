using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record SignatureUploadRuntime(SignatureUploadService? Service, TimeSpan OperationTimeout);
internal static class SignatureUploadRegistration
{
    public static IServiceCollection AddSignatureUploads(this IServiceCollection services)
    {
        services.AddScoped<SignatureUploadRuntime>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            if (storage.Mode == "Unconfigured") return new(null, TimeSpan.Zero);
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            var database = new IsolatedSqlDatabase(sql.ConnectionString, sql.ExpectedMachine);
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            var files = provider.GetRequiredService<ISignatureFileStore>();
            var timeout = TimeSpan.FromSeconds(storage.DependencyTimeoutSeconds);
            return new(new(authorizer, new SqlSignatureUploadRequestJournal(database, TimeSpan.FromSeconds(sql.IdempotencyRetentionSeconds)),
                new(authorizer, new SqlSignatureUploadJournal(database), files, timeout),
                new SqlSignatureSubmissionRepository(database, authorizer, files, timeout)), timeout);
        });
        return services;
    }
}
