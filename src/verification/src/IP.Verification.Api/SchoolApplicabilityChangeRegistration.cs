using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class SchoolApplicabilityChangeOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumSourceAgeSeconds { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumSourceAgeSeconds > 0;
}

public sealed record SchoolApplicabilityChangeRuntime(SchoolApplicabilityChangeService? Service);

internal static class SchoolApplicabilityChangeRegistration
{
    public static IServiceCollection AddSchoolApplicabilityChanges(this IServiceCollection services)
    {
        services.AddOptions<SchoolApplicabilityChangeOptions>().BindConfiguration("VerificationApplicability")
            .Validate(o => o.IsValid(), "Invalid school applicability change configuration.").ValidateOnStart();
        services.TryAddScoped<ISchoolApplicabilitySource, UnconfiguredSchoolApplicabilitySource>();
        services.AddScoped<SchoolApplicabilityChangeRuntime>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<SchoolApplicabilityChangeOptions>>().Value;
            return options.Mode == "Unconfigured" ? new(null) : new(new(
                provider.GetRequiredService<ResourceAuthorizer>(),
                provider.GetRequiredService<ISchoolApplicabilitySource>(),
                provider.GetRequiredService<ISchoolApplicabilityChangeRepository>(),
                new(TimeSpan.FromSeconds(options.MaximumSourceAgeSeconds)),
                provider.GetRequiredService<TimeProvider>()));
        });
        return services;
    }
}
