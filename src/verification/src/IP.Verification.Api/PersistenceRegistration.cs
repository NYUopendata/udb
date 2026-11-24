using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

// Single persistence path: legacy tables plus reviewed enhancement columns and a few new tables.
// Capabilities not yet migrated to that path stay unconfigured and fail closed.
internal sealed class VerificationPersistenceOptions
{
    public const string Legacy = "LegacyConsolidatedSql";
    public string Mode { get; set; } = "Unconfigured";
    public string ConnectionString { get; set; } = "";
    public string ExpectedMachine { get; set; } = "";
    public int IdempotencyRetentionSeconds { get; set; }

    public bool IsLegacy => Mode == Legacy;

    public bool IsValid()
    {
        if (Mode == "Unconfigured") return true;
        if (Mode != Legacy || IdempotencyRetentionSeconds <= 0) return false;
        try
        {
            _ = new LegacyConsolidatedSqlDatabase(ConnectionString, ExpectedMachine);
            return true;
        }
        catch (InvalidOperationException) { return false; }
    }

    public LegacyConsolidatedSqlDatabase Database() => new(ConnectionString, ExpectedMachine);
    public TimeSpan Retention => TimeSpan.FromSeconds(IdempotencyRetentionSeconds);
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
            return options.IsLegacy ? new LegacyConsolidatedReportConfigRepository(options.Database(), options.Retention)
                : new UnconfiguredReportConfigRepository();
        });
        services.TryAddScoped<IReportConfigCreationRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedCreationRepository(options.Database(), options.Retention)
                : new UnconfiguredReportConfigCreationRepository();
        });
        services.TryAddScoped<IReportConfigUpdateRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedUpdateRepository(options.Database())
                : new UnconfiguredReportConfigUpdateRepository();
        });
        services.TryAddScoped<IReportCheckReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedCheckReadRepository(options.Database())
                : new UnconfiguredReportCheckReadRepository();
        });
        services.TryAddScoped<IConfigurationCatalog>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedConfigurationCatalog(options.Database())
                : new UnconfiguredConfigurationCatalog();
        });
        services.TryAddScoped<IPreUploadCheckRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedPreUploadCheckRepository(options.Database(), options.Retention)
                : new UnconfiguredPreUploadCheckRepository();
        });
        services.TryAddScoped<IVerificationSummaryReadRepository>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return options.IsLegacy ? new LegacyConsolidatedSummaryReadRepository(options.Database())
                : new UnconfiguredVerificationSummaryReadRepository();
        });
        // Not yet migrated to the legacy path.
        services.TryAddScoped<IStageRepository, UnconfiguredStageRepository>();
        services.TryAddScoped<IConfigurationListRepository, UnconfiguredConfigurationListRepository>();
        services.AddSignatureEvidence();
        services.TryAddScoped<ISchoolProgressReadRepository, UnconfiguredSchoolProgressReadRepository>();
        services.TryAddScoped<ISchoolProgressListRepository, UnconfiguredSchoolProgressListRepository>();
        services.TryAddScoped<ICheckResponseReadRepository, UnconfiguredCheckResponseReadRepository>();
        services.TryAddScoped<IReportGroupOrderingSource, UnconfiguredReportGroupOrderingSource>();
        services.TryAddScoped<IReportCheckListRepository, UnconfiguredReportCheckListRepository>();
        services.TryAddScoped<IInitialSchoolAssignmentRepository, UnconfiguredInitialSchoolAssignmentRepository>();
        services.TryAddScoped<ISchoolApplicabilityChangeRepository, UnconfiguredSchoolApplicabilityChangeRepository>();
        services.TryAddScoped<IPeriodCatalog, UnconfiguredPeriodCatalog>();
        services.AddScoped<StageConfigurationService>();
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
