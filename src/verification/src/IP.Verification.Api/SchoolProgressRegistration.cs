using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class SchoolProgressOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumSnapshotAgeSeconds { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumSnapshotAgeSeconds > 0;
}
public sealed record SchoolProgressRuntime(SchoolProgressReadService? Service);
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
            return new(new(provider.GetRequiredService<ResourceAuthorizer>(), provider.GetRequiredService<ISchoolProgressReadRepository>(),
                new(TimeSpan.FromSeconds(o.MaximumSnapshotAgeSeconds)), provider.GetRequiredService<TimeProvider>()));
        });
        return services;
    }
}
