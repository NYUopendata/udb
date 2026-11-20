using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class VerificationPersistenceOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public string ConnectionString { get; set; } = "";
    public string ExpectedMachine { get; set; } = "";
    public int IdempotencyRetentionSeconds { get; set; }

    public bool IsValid()
    {
        if (Mode == "Unconfigured") return true;
        if (Mode is not ("IsolatedSql" or "LegacyConsolidatedSql") || IdempotencyRetentionSeconds <= 0) return false;
        try
        {
            if (Mode == "LegacyConsolidatedSql") _ = new LegacyConsolidatedSqlDatabase(ConnectionString, ExpectedMachine);
            else _ = new IsolatedSqlDatabase(ConnectionString, ExpectedMachine);
            return true;
        }
        catch (InvalidOperationException) { return false; }
    }
}

internal static class PersistenceRegistration
{
    public static IServiceCollection AddVerificationPersistence(this IServiceCollection services)
    {
        services.AddOptions<VerificationPersistenceOptions>().BindConfiguration("VerificationPersistence")
            .Validate(o => o.IsValid(), "Invalid isolated verification persistence configuration.").ValidateOnStart();
        services.TryAddScoped<IReportConfigRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode == "LegacyConsolidatedSql") return new LegacyConsolidatedReportConfigRepository(
                new(options.ConnectionString, options.ExpectedMachine), TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
            return options.Mode != "IsolatedSql" ? new UnconfiguredReportConfigRepository()
                : new SqlReportConfigRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<IReportConfigCreationRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode == "LegacyConsolidatedSql") return new LegacyConsolidatedCreationRepository(
                new(options.ConnectionString, options.ExpectedMachine), TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
            return options.Mode != "IsolatedSql" ? new UnconfiguredReportConfigCreationRepository()
                : new SqlReportConfigCreationRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<IReportConfigUpdateRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode == "LegacyConsolidatedSql") return new LegacyConsolidatedUpdateRepository(
                new(options.ConnectionString, options.ExpectedMachine));
            return options.Mode != "IsolatedSql" ? new UnconfiguredReportConfigUpdateRepository()
                : new SqlReportConfigUpdateRepository(new(options.ConnectionString, options.ExpectedMachine));
        });
        services.TryAddScoped<IStageRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredStageRepository()
                : new SqlStageRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<IConfigurationListRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredConfigurationListRepository()
                : new SqlConfigurationListRepository(new(options.ConnectionString, options.ExpectedMachine));
        });
        services.AddSignatureEvidence();
        services.TryAddScoped<ISchoolProgressReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredSchoolProgressReadRepository()
                : new SqlSchoolProgressReadRepository(new(options.ConnectionString, options.ExpectedMachine),
                    provider.GetRequiredService<ISignatureEvidenceVerifier>());
        });
        services.TryAddScoped<ISchoolProgressListRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredSchoolProgressListRepository()
                : new SqlSchoolProgressReadRepository(new(options.ConnectionString, options.ExpectedMachine),
                    provider.GetRequiredService<ISignatureEvidenceVerifier>());
        });
        services.TryAddScoped<IReportCheckReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            if (options.Mode == "LegacyConsolidatedSql") return new LegacyConsolidatedCheckReadRepository(
                new(options.ConnectionString, options.ExpectedMachine));
            return options.Mode != "IsolatedSql" ? new UnconfiguredReportCheckReadRepository()
                : new SqlReportCheckReadRepository(new(options.ConnectionString, options.ExpectedMachine));
        });
        services.TryAddScoped<IVerificationSummaryReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredVerificationSummaryReadRepository()
                : new SqlVerificationSummaryReadRepository(new(options.ConnectionString, options.ExpectedMachine));
        });
        services.TryAddScoped<ICheckResponseReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredCheckResponseReadRepository()
                : new SqlCheckResponseReadRepository(new(options.ConnectionString, options.ExpectedMachine));
        });
        services.TryAddScoped<IPreUploadCheckRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredPreUploadCheckRepository()
                : new SqlPreUploadCheckRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<IReportGroupOrderingSource, UnconfiguredReportGroupOrderingSource>();
        services.TryAddScoped<IReportCheckListRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            var progress = provider.GetRequiredService<IOptions<SchoolProgressOptions>>().Value;
            return options.Mode != "IsolatedSql" || progress.Mode == "Unconfigured" ? new UnconfiguredReportCheckListRepository()
                : new SqlReportCheckListRepository(new(options.ConnectionString, options.ExpectedMachine),
                    provider.GetRequiredService<IReportGroupOrderingSource>(),
                    new(TimeSpan.FromSeconds(progress.MaximumSnapshotAgeSeconds)), provider.GetRequiredService<TimeProvider>());
        });
        services.TryAddScoped<IInitialSchoolAssignmentRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredInitialSchoolAssignmentRepository()
                : new SqlInitialSchoolAssignmentRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<ISchoolApplicabilityChangeRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode != "IsolatedSql" ? new UnconfiguredSchoolApplicabilityChangeRepository()
                : new SqlSchoolApplicabilityChangeRepository(new(options.ConnectionString, options.ExpectedMachine),
                    provider.GetRequiredService<ResourceAuthorizer>(), TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.TryAddScoped<IPeriodCatalog, UnconfiguredPeriodCatalog>();
        services.AddScoped<StageConfigurationService>();
        services.TryAddScoped<IConfigurationCatalog>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.Mode == "LegacyConsolidatedSql"
                ? new LegacyConsolidatedConfigurationCatalog(new(options.ConnectionString, options.ExpectedMachine))
                : new UnconfiguredConfigurationCatalog();
        });
        services.AddScoped<ReportConfigCreationService>();
        services.AddScoped<ReportConfigurationService>();
        services.AddScoped<ReportConfigUpdateService>();
        services.AddScoped<ReportCheckCommandService>();
        return services;
    }
}

internal sealed class UnconfiguredReportConfigRepository : IReportConfigRepository
{
    public Task<ReportConfigSnapshot?> ReadAsync(string name, CancellationToken cancellationToken = default)
        => throw new VerificationPersistenceUnavailableException();
    public Task<ConfigCloseResult> CloseAsync(VerificationActor actor, CloseReportConfig request, CancellationToken cancellationToken = default)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredReportConfigCreationRepository : IReportConfigCreationRepository
{
    public Task<ConfigCreateResult?> FindReplayAsync(VerificationActor actor, ReportConfigCreationWrite request, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<ConfigCreateResult> CreateAsync(VerificationActor actor, ReportConfigCreationWrite request, string catalogRevision, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredStageRepository : IStageRepository
{
    public Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request, string catalogRevision, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredConfigurationListRepository : IConfigurationListRepository
{
    public Task<IReadOnlyList<StageSnapshot>> ReadStagesAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<IReadOnlyList<ReportConfigSnapshot>> ReadConfigsAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredSchoolProgressReadRepository : ISchoolProgressReadRepository
{
    public Task<SchoolProgressReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredSchoolProgressListRepository : ISchoolProgressListRepository
{
    public Task<SchoolProgressListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> readableSchoolNames, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredInitialSchoolAssignmentRepository : IInitialSchoolAssignmentRepository
{
    public Task<InitialSchoolAssignmentResult?> FindReplayAsync(VerificationActor actor, InitializeSchoolAssignments request, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<InitialSchoolAssignmentResult> CreateAsync(VerificationActor actor, InitialSchoolAssignmentWrite write, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredSchoolApplicabilityChangeRepository : ISchoolApplicabilityChangeRepository
{
    public Task<SchoolApplicabilityChangeResult?> FindReplayAsync(VerificationActor actor, ChangeSchoolApplicability request, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
    public Task<SchoolApplicabilityChangeResult> ChangeAsync(VerificationActor actor, SchoolApplicabilityChangeWrite write, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredReportCheckReadRepository : IReportCheckReadRepository
{
    public Task<ReportCheckReadSnapshot?> ReadAsync(string name, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredReportCheckListRepository : IReportCheckListRepository
{
    public Task<ReportCheckListSnapshot?> ReadAsync(string parent, IReadOnlyList<string> names, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredReportConfigUpdateRepository : IReportConfigUpdateRepository
{
    public Task<ConfigUpdateResult> UpdateAsync(VerificationActor actor, ReportConfigUpdateWrite request, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredPreUploadCheckRepository : IPreUploadCheckRepository
{
    public Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request, CancellationToken cancellationToken = default)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredCheckResponseReadRepository : ICheckResponseReadRepository
{
    public Task<CheckResponseReadSnapshot?> ReadAsync(string parent, CheckResponseWindow window, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}

internal sealed class UnconfiguredVerificationSummaryReadRepository : IVerificationSummaryReadRepository
{
    public Task<VerificationSummaryReadSnapshot?> ReadAsync(string schoolName, CancellationToken cancellationToken)
        => throw new VerificationPersistenceUnavailableException();
}
