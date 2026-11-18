using IP.Verification.Application;
using IP.Verification.Application.Authorization;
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
        if (Mode != "IsolatedSql" || IdempotencyRetentionSeconds <= 0) return false;
        try { _ = new IsolatedSqlDatabase(ConnectionString, ExpectedMachine); return true; }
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
            return options.Mode == "Unconfigured" ? new UnconfiguredReportConfigRepository()
                : new SqlReportConfigRepository(new(options.ConnectionString, options.ExpectedMachine),
                    TimeSpan.FromSeconds(options.IdempotencyRetentionSeconds));
        });
        services.AddScoped<ReportConfigurationService>();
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
