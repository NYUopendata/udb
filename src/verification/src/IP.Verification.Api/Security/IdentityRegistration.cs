using IP.Verification.Application.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Security;

internal static class IdentityRegistration
{
    public static IServiceCollection AddVerificationIdentity(this IServiceCollection services)
    {
        var callbacks = new IdentityCallbacks();
        services.TryAddScoped<IAccessGrantSource, UnconfiguredAccessGrantSource>();
        services.AddScoped<ResourceAuthorizer>();
        services.AddSingleton<IValidateOptions<IdentityOptions>, IdentityOptionsValidator>();
        services.AddOptions<IdentityOptions>().BindConfiguration("Identity").ValidateOnStart();
        services.AddScoped<IdentitySessionClient>();
        services.AddHttpClient("IdentitySession", callbacks.ConfigureSessionClient)
            .ConfigurePrimaryHttpMessageHandler(callbacks.CreateSessionHandler).RemoveAllLoggers();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<IdentityOptions>>(callbacks.ConfigureJwt);
        services.AddAuthorization(callbacks.ConfigureAuthorization);
        return services;
    }
}
