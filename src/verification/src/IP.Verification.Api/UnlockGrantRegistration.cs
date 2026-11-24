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
        // Unlock grants are not yet migrated to the legacy persistence path; endpoints stay unavailable.
        services.AddScoped<UnlockGrantRuntime>(_ => new(null, null));
        return services;
    }
}
