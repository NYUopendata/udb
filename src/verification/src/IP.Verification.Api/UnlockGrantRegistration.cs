using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record UnlockGrantRuntime(UnlockGrantCreationService? Service);
internal static class UnlockGrantRegistration
{
    public static IServiceCollection AddUnlockGrants(this IServiceCollection services)
    {
        services.AddScoped<UnlockGrantRuntime>(provider =>
        {
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            var progress = provider.GetRequiredService<IOptions<SchoolProgressOptions>>().Value;
            var signatures = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            if (sql.Mode != "IsolatedSql" || progress.Mode != "Enabled" || signatures.Mode != "IsolatedLocal")
                return new(null);
            var database = new IsolatedSqlDatabase(sql.ConnectionString, sql.ExpectedMachine);
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            return new(new(authorizer, provider.GetRequiredService<ISchoolProgressReadRepository>(),
                new SqlUnlockGrantCreationRepository(database, authorizer, TimeSpan.FromSeconds(sql.IdempotencyRetentionSeconds)),
                new SchoolProgressReadPolicy(TimeSpan.FromSeconds(progress.MaximumSnapshotAgeSeconds)),
                provider.GetRequiredService<TimeProvider>()));
        });
        return services;
    }
}
