using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed record UnlockGrantRuntime(UnlockGrantCreationService? Service, UnlockGrantReadService? Reads);
internal static class UnlockGrantRegistration
{
    public static IServiceCollection AddUnlockGrants(this IServiceCollection services)
    {
        services.AddScoped<UnlockGrantRuntime>(provider =>
        {
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            var progress = provider.GetRequiredService<IOptions<SchoolProgressOptions>>().Value;
            var signatures = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            var lists = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            if (sql.Mode != "IsolatedSql" || progress.Mode != "Enabled") return new(null, null);
            var database = new IsolatedSqlDatabase(sql.ConnectionString, sql.ExpectedMachine);
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            var freshness = new SchoolProgressReadPolicy(TimeSpan.FromSeconds(progress.MaximumSnapshotAgeSeconds));
            var clock = provider.GetRequiredService<TimeProvider>();
            var create = signatures.Mode == "IsolatedLocal" ? new UnlockGrantCreationService(authorizer,
                provider.GetRequiredService<ISchoolProgressReadRepository>(),
                new SqlUnlockGrantCreationRepository(database, authorizer, TimeSpan.FromSeconds(sql.IdempotencyRetentionSeconds)),
                freshness, clock) : null;
            var reads = lists.Mode == "Enabled" ? new UnlockGrantReadService(authorizer,
                new SqlUnlockGrantReadRepository(database),
                new AesPageTokenCodec(Convert.FromBase64String(lists.TokenKeyBase64)),
                new ConfigurationListPolicy(lists.DefaultPageSize, lists.MaximumPageSize,
                    TimeSpan.FromSeconds(lists.TokenLifetimeSeconds)), freshness, clock) : null;
            return new(create, reads);
        });
        return services;
    }
}
