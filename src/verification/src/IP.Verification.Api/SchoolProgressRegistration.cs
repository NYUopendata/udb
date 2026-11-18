using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class SchoolProgressOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumSnapshotAgeSeconds { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumSnapshotAgeSeconds > 0;
}
public sealed record SchoolProgressRuntime(SchoolProgressReadService? Service, SchoolProgressListService? ListService = null,
    ReportCheckReadService? CheckService = null, ReportCheckListService? CheckListService = null, CheckResponseReadService? HistoryService = null, VerificationSummaryReadService? SummaryService = null);
internal static class SchoolProgressRegistration
{
    public static IServiceCollection AddSchoolProgress(this IServiceCollection services)
    {
        services.AddOptions<SchoolProgressOptions>().BindConfiguration("VerificationProgress")
            .Validate(o => o.IsValid(), "Invalid school progress configuration.").ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<SchoolProgressRuntime>(provider =>
        {
            var o = provider.GetRequiredService<IOptions<SchoolProgressOptions>>().Value;
            if (o.Mode == "Unconfigured") return new(null);
            var authorizer = provider.GetRequiredService<ResourceAuthorizer>();
            var clock = provider.GetRequiredService<TimeProvider>();
            var freshness = new SchoolProgressReadPolicy(TimeSpan.FromSeconds(o.MaximumSnapshotAgeSeconds));
            var pagination = provider.GetRequiredService<IOptions<ConfigurationListOptions>>().Value;
            SchoolProgressListService? list = pagination.Mode == "Unconfigured" ? null : new(authorizer,
                provider.GetRequiredService<ISchoolProgressListRepository>(),
                new AesPageTokenCodec(Convert.FromBase64String(pagination.TokenKeyBase64)),
                new(pagination.DefaultPageSize, pagination.MaximumPageSize, TimeSpan.FromSeconds(pagination.TokenLifetimeSeconds)), freshness, clock);
            ReportCheckListService? checks = pagination.Mode == "Unconfigured" ? null : new(authorizer,
                provider.GetRequiredService<IReportCheckListRepository>(),
                new AesPageTokenCodec(Convert.FromBase64String(pagination.TokenKeyBase64)),
                new(pagination.DefaultPageSize, pagination.MaximumPageSize, TimeSpan.FromSeconds(pagination.TokenLifetimeSeconds)), freshness, clock);
            CheckResponseReadService? history = pagination.Mode == "Unconfigured" ? null : new(authorizer,
                provider.GetRequiredService<ICheckResponseReadRepository>(),
                new AesPageTokenCodec(Convert.FromBase64String(pagination.TokenKeyBase64)),
                new(pagination.DefaultPageSize, pagination.MaximumPageSize, TimeSpan.FromSeconds(pagination.TokenLifetimeSeconds)), freshness, clock);
            return new(new(authorizer, provider.GetRequiredService<ISchoolProgressReadRepository>(), freshness, clock), list,
                new(authorizer, provider.GetRequiredService<IReportCheckReadRepository>(), freshness, clock), checks, history,
                new(authorizer, provider.GetRequiredService<IVerificationSummaryReadRepository>(), freshness, clock));
        });
        return services;
    }
}
