using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class InitialSchoolAssignmentOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumSourceAgeSeconds { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumSourceAgeSeconds > 0;
}
public sealed record InitialSchoolAssignmentRuntime(InitialSchoolAssignmentService? Service);
internal static class InitialSchoolAssignmentRegistration
{
    public static IServiceCollection AddInitialSchoolAssignments(this IServiceCollection services)
    {
        services.AddOptions<InitialSchoolAssignmentOptions>().BindConfiguration("VerificationInitialization")
            .Validate(o => o.IsValid(), "Invalid initial school assignment configuration.").ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IInitialSchoolAssignmentSource, UnconfiguredInitialSchoolAssignmentSource>();
        services.AddScoped<InitialSchoolAssignmentRuntime>(provider =>
        {
            var o = provider.GetRequiredService<IOptions<InitialSchoolAssignmentOptions>>().Value;
            return o.Mode == "Unconfigured" ? new(null) : new(new(
                provider.GetRequiredService<ResourceAuthorizer>(), provider.GetRequiredService<IInitialSchoolAssignmentSource>(),
                provider.GetRequiredService<IInitialSchoolAssignmentRepository>(), new(TimeSpan.FromSeconds(o.MaximumSourceAgeSeconds)),
                provider.GetRequiredService<TimeProvider>()));
        });
        return services;
    }
}
