using System.Security.Claims;
using IP.Verification.Application.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using IP.Verification.Api.Transport;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Api.Security;

internal static class IdentityRegistration
{
    private static readonly object SessionUnavailable = new();

    public static IServiceCollection AddVerificationIdentity(this IServiceCollection services)
    {
        services.TryAddScoped<IAccessGrantSource, UnconfiguredAccessGrantSource>();
        services.AddScoped<ResourceAuthorizer>();
        services.AddSingleton<IValidateOptions<IdentityOptions>, IdentityOptionsValidator>();
        services.AddOptions<IdentityOptions>().BindConfiguration("Identity").ValidateOnStart();
        services.AddScoped<IdentitySessionClient>();
        services.AddHttpClient("IdentitySession", (provider, client) =>
        {
            client.Timeout = TimeSpan.FromSeconds(provider.GetRequiredService<IOptions<IdentityOptions>>().Value.SessionTimeoutSeconds);
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false
        }).RemoveAllLoggers();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<IdentityOptions>>((jwt, settings) =>
            {
                var identity = settings.Value;
                jwt.MapInboundClaims = false;
                jwt.SaveToken = false;
                jwt.IncludeErrorDetails = false;
                jwt.TokenValidationParameters = new()
                {
                    ValidateIssuer = true, ValidIssuer = identity.Issuer,
                    ValidateAudience = true, ValidAudience = identity.Audience,
                    IgnoreTrailingSlashWhenValidatingAudience = false,
                    ValidateLifetime = true, RequireExpirationTime = true, ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true, RequireSignedTokens = true,
                    IssuerSigningKey = identity.CreateValidationKey(),
                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    NameClaimType = "name", RoleClaimType = "role"
                };
                jwt.Events = new()
                {
                    OnTokenValidated = async context =>
                    {
                        if (!HasUniqueGuid(context.Principal!, "sub") || !HasUniqueGuid(context.Principal!, "auth_ver") ||
                            !HasUniqueValue(context.Principal!, "user_key"))
                        {
                            context.Fail("Identity claims are invalid.");
                            return;
                        }
                        // JwtBearer has already validated this exact Authorization bearer token.
                        var header = context.Request.Headers.Authorization.ToString();
                        var token = header["Bearer ".Length..].Trim();
                        var session = await context.HttpContext.RequestServices.GetRequiredService<IdentitySessionClient>()
                            .CheckAsync(token, context.HttpContext.RequestAborted);
                        if (session == SessionState.Active) return;
                        if (session == SessionState.Unavailable) context.HttpContext.Items[SessionUnavailable] = true;
                        context.Fail("Identity session could not be accepted.");
                    },
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        var unavailable = context.HttpContext.Items.ContainsKey(SessionUnavailable);
                        context.Response.StatusCode = unavailable ? 503 : 401;
                        context.Response.Headers.CacheControl = "no-store";
                        if (!unavailable) context.Response.Headers.WWWAuthenticate = "Bearer";
                        await context.Response.WriteAsJsonAsync(unavailable ? ApiErrors.IdentityUnavailable() : ApiErrors.Unauthenticated());
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = 403;
                        context.Response.Headers.CacheControl = "no-store";
                        await context.Response.WriteAsJsonAsync(ApiErrors.PermissionDenied());
                    }
                };
            });
        services.AddAuthorization(options => options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser().Build());
        return services;
    }

    private static bool HasUniqueGuid(ClaimsPrincipal principal, string type)
    {
        var values = principal.FindAll(type).ToArray();
        return values.Length == 1 && Guid.TryParseExact(values[0].Value, "D", out var id) && id != Guid.Empty;
    }

    private static bool HasUniqueValue(ClaimsPrincipal principal, string type)
    {
        var values = principal.FindAll(type).ToArray();
        return values.Length == 1 && !string.IsNullOrWhiteSpace(values[0].Value);
    }
}
