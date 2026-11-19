using System.Security.Claims;
using IP.Verification.Api.Transport;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Api.Security;

// Named framework adapters own HTTP/options mutation; validation rules remain unchanged.
internal sealed class IdentityCallbacks
{
    private readonly object sessionUnavailable = new();

    public void ConfigureSessionClient(IServiceProvider provider, HttpClient client) =>
        client.Timeout = TimeSpan.FromSeconds(provider.GetRequiredService<IOptions<IdentityOptions>>().Value.SessionTimeoutSeconds);

    public HttpMessageHandler CreateSessionHandler() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };

    public void ConfigureAuthorization(AuthorizationOptions options) =>
        options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

    public void ConfigureJwt(JwtBearerOptions jwt, IOptions<IdentityOptions> settings)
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
            OnTokenValidated = TokenValidated,
            OnChallenge = Challenge,
            OnForbidden = Forbidden
        };
    }

    private async Task TokenValidated(TokenValidatedContext context)
    {
        if (!HasUniqueGuid(context.Principal!, "sub") || !HasUniqueGuid(context.Principal!, "auth_ver") ||
            !HasUniqueValue(context.Principal!, "user_key"))
        {
            context.Fail("Identity claims are invalid.");
            return;
        }
        // JwtBearer already validated this exact Authorization bearer token.
        var header = context.Request.Headers.Authorization.ToString();
        var token = header["Bearer ".Length..].Trim();
        var session = await context.HttpContext.RequestServices.GetRequiredService<IdentitySessionClient>()
            .CheckAsync(token, context.HttpContext.RequestAborted);
        if (session == SessionState.Active) return;
        if (session == SessionState.Unavailable) context.HttpContext.Items[sessionUnavailable] = true;
        context.Fail("Identity session could not be accepted.");
    }

    private async Task Challenge(JwtBearerChallengeContext context)
    {
        context.HandleResponse();
        var unavailable = context.HttpContext.Items.ContainsKey(sessionUnavailable);
        context.Response.StatusCode = unavailable ? 503 : 401;
        context.Response.Headers.CacheControl = "no-store";
        if (!unavailable) context.Response.Headers.WWWAuthenticate = "Bearer";
        await context.Response.WriteAsJsonAsync(unavailable ? ApiErrors.IdentityUnavailable() : ApiErrors.Unauthenticated());
    }

    private async Task Forbidden(ForbiddenContext context)
    {
        context.Response.StatusCode = 403;
        context.Response.Headers.CacheControl = "no-store";
        await context.Response.WriteAsJsonAsync(ApiErrors.PermissionDenied());
    }

    private bool HasUniqueGuid(ClaimsPrincipal principal, string type)
    {
        var values = principal.FindAll(type).ToArray();
        return values.Length == 1 && Guid.TryParseExact(values[0].Value, "D", out var id) && id != Guid.Empty;
    }

    private bool HasUniqueValue(ClaimsPrincipal principal, string type)
    {
        var values = principal.FindAll(type).ToArray();
        return values.Length == 1 && !string.IsNullOrWhiteSpace(values[0].Value);
    }
}
