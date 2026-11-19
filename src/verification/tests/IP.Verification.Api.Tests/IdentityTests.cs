using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Api.Tests;

public sealed class IdentityTests
{
    [Fact]
    public async Task Valid_signed_token_requires_active_session_and_preserves_subject_and_legacy_key()
    {
        await using var factory = new IdentityTestFactory(true);
        using var client = factory.CreateClient();
        var token = factory.Token();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        using var response = await client.GetAsync("/__test/identity");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(IdentityTestFactory.Subject, json.RootElement.GetProperty("subject").GetString());
        Assert.Equal("legacy-user-1", json.RootElement.GetProperty("userKey").GetString());
        Assert.Equal(1, factory.SessionCalls);
        Assert.True(factory.ForwardedExpectedToken);
        Assert.Equal("https://identity.example.invalid/auth/api/v1/auth/session", factory.LastSessionUri);
        Assert.Equal(HttpMethod.Get, factory.LastSessionMethod);
        Assert.DoesNotContain(factory.Logs, line => line.Contains(token, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("cookie")]
    [InlineData("query")]
    [InlineData("issuer")]
    [InlineData("audience")]
    [InlineData("expired")]
    [InlineData("future")]
    [InlineData("signature")]
    [InlineData("algorithm")]
    [InlineData("unsigned")]
    [InlineData("no-expiry")]
    [InlineData("subject-missing")]
    [InlineData("subject-duplicate")]
    [InlineData("subject-empty")]
    [InlineData("version-missing")]
    [InlineData("version-duplicate")]
    [InlineData("version-empty")]
    [InlineData("user-missing")]
    [InlineData("user-duplicate")]
    public async Task Rejects_invalid_identity_before_session_lookup(string variant)
    {
        await using var factory = new IdentityTestFactory(true);
        using var client = factory.CreateClient();
        var token = factory.Token(variant);
        var route = "/__test/identity";
        if (variant == "cookie") client.DefaultRequestHeaders.Add("Cookie", "auth_token=" + token);
        else if (variant == "query") route += "?access_token=" + token;
        else if (variant != "missing") client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        using var response = await client.GetAsync(route);
        await AssertError(response, 401, "UNAUTHENTICATED", token);
        Assert.Equal("Bearer", Assert.Single(response.Headers.WwwAuthenticate).Scheme);
        Assert.Equal(0, factory.SessionCalls);
        Assert.DoesNotContain(factory.Logs, line => line.Contains(token, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(401, 401, "UNAUTHENTICATED")]
    [InlineData(403, 503, "UNAVAILABLE")]
    [InlineData(200, 503, "UNAVAILABLE")]
    [InlineData(302, 503, "UNAVAILABLE")]
    [InlineData(500, 503, "UNAVAILABLE")]
    [InlineData(0, 503, "UNAVAILABLE")]
    [InlineData(-1, 503, "UNAVAILABLE")]
    public async Task Session_revocation_or_dependency_failure_never_accepts_offline_signature(int reply, int code, string status)
    {
        await using var factory = new IdentityTestFactory(true) { SessionReply = reply };
        using var client = factory.CreateClient();
        var token = factory.Token();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        using var response = await client.GetAsync("/__test/identity");
        await AssertError(response, code, status, token);
        Assert.Equal(1, factory.SessionCalls);
    }

    [Fact]
    public async Task Revocation_is_observed_on_next_request_without_session_cache()
    {
        await using var factory = new IdentityTestFactory(true);
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", factory.Token());
        using var first = await client.GetAsync("/__test/identity");
        factory.SessionReply = 401;
        using var second = await client.GetAsync("/__test/identity");
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(2, factory.SessionCalls);
    }

    [Fact]
    public async Task Authenticated_actor_without_required_policy_receives_safe_forbidden()
    {
        await using var factory = new IdentityTestFactory(true);
        using var client = factory.CreateClient();
        var token = factory.Token();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        using var response = await client.GetAsync("/__test/denied");
        await AssertError(response, 403, "PERMISSION_DENIED", token);
    }

    [Fact]
    public async Task Authenticated_unknown_route_returns_404_after_identity_validation()
    {
        await using var factory = new IdentityTestFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", factory.Token());
        using var response = await client.GetAsync("/v1/not-implemented");
        await AssertError(response, 404, "NOT_FOUND", "secret-sentinel");
    }

    [Theory]
    [InlineData("Identity:Issuer", "")]
    [InlineData("Identity:Audience", "")]
    [InlineData("Identity:Profile", "InMemory")]
    [InlineData("Identity:PublicKeyPem", "invalid")]
    [InlineData("Identity:SessionEndpoint", "http://identity.example.invalid/session")]
    [InlineData("Identity:SessionEndpoint", "https://user:secret@example.invalid/session")]
    [InlineData("Identity:SessionEndpoint", "https://example.invalid/session?token=secret")]
    [InlineData("Identity:SessionEndpoint", "https://example.invalid/session#fragment")]
    [InlineData("Identity:SessionTimeoutSeconds", "0")]
    public async Task Invalid_security_configuration_prevents_startup(string key, string value)
    {
        await using var factory = new IdentityTestFactory { OverrideKey = key, OverrideValue = value };
        var error = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());
        Assert.DoesNotContain("user:secret", error.Message);
        Assert.DoesNotContain("token=secret", error.Message);
    }

    [Fact]
    public async Task Session_transport_disables_redirects_and_shared_cookies()
    {
        await using var factory = new IdentityTestFactory(stubSession: false);
        using var client = factory.CreateClient();
        var handler = factory.Services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler("IdentitySession");
        var primary = PrimaryHandler(handler);
        Assert.False(primary.AllowAutoRedirect);
        Assert.False(primary.UseCookies);
    }

    private static HttpClientHandler PrimaryHandler(HttpMessageHandler handler) => handler switch
    {
        HttpClientHandler primary => primary,
        DelegatingHandler { InnerHandler: { } inner } => PrimaryHandler(inner),
        _ => throw new InvalidOperationException("IdentitySession has no expected primary HTTP handler.")
    };

    private static async Task AssertError(HttpResponseMessage response, int code, string status, string token)
    {
        Assert.Equal(code, (int)response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(token, body);
        Assert.DoesNotContain("secret-sentinel", body);
        Assert.DoesNotContain("InvalidOperationException", body);
        using var json = JsonDocument.Parse(body);
        Assert.Equal(code, json.RootElement.GetProperty("error").GetProperty("code").GetInt32());
        Assert.Equal(status, json.RootElement.GetProperty("error").GetProperty("status").GetString());
        var details = json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray().ToArray();
        Assert.Contains(details, d => d.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo");
        Assert.Contains(details, d => d.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.LocalizedMessage");
    }
}

internal sealed class IdentityTestFactory(bool endpoints = false, bool stubSession = true) : WebApplicationFactory<Program>
{
    internal const string Subject = "11111111-1111-1111-1111-111111111111";
    private readonly RSA key = RSA.Create(2048);
    public int SessionReply { get; set; } = 204;
    public int SessionCalls;
    public ConcurrentQueue<string> Logs { get; } = new();
    public bool ForwardedExpectedToken { get; private set; }
    public string? LastSessionUri { get; private set; }
    public HttpMethod? LastSessionMethod { get; private set; }
    public string? OverrideKey { get; init; }
    public string? OverrideValue { get; init; }
    private string? expectedToken;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.AddProvider(new CaptureLoggerProvider(Logs)));
        builder.ConfigureAppConfiguration((_, config) =>
        {
            var values = new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb",
                ["Identity:Issuer"] = "https://identity.example.invalid",
                ["Identity:Audience"] = "verification-tests",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(),
                ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["Identity:SessionTimeoutSeconds"] = "2"
            };
            if (OverrideKey is not null) values[OverrideKey] = OverrideValue;
            config.AddInMemoryCollection(values);
        });
        builder.ConfigureServices(services =>
        {
            if (endpoints) services.AddControllers().AddApplicationPart(typeof(IdentityProbeController).Assembly);
            services.AddAuthorization(options => options.AddPolicy("test-denied", p => p.RequireAssertion(_ => false)));
            if (stubSession) services.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new SessionHandler(this));
        });
    }

    public string Token(string variant = "valid")
    {
        var claims = new List<Claim>
        {
            new("sub", variant == "subject-empty" ? Guid.Empty.ToString() : Subject),
            new("auth_ver", variant == "version-empty" ? Guid.Empty.ToString() : "22222222-2222-2222-2222-222222222222"),
            new("user_key", "legacy-user-1"), new("name", "display-not-an-identifier")
        };
        foreach (var (prefix, claim) in new[] { ("subject", "sub"), ("version", "auth_ver"), ("user", "user_key") })
        {
            if (variant == prefix + "-missing") claims.RemoveAll(c => c.Type == claim);
            if (variant == prefix + "-duplicate") claims.Add(new(claim, claims.Single(c => c.Type == claim).Value));
        }
        using var otherKey = RSA.Create(2048);
        SecurityKey signingKey = new RsaSecurityKey(variant == "signature" ? otherKey : key);
        var algorithm = SecurityAlgorithms.RsaSha256;
        if (variant == "algorithm") { signingKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64)); algorithm = SecurityAlgorithms.HmacSha256; }
        var now = DateTime.UtcNow;
        var jwt = new JwtSecurityToken(variant == "issuer" ? "https://wrong.example.invalid" : "https://identity.example.invalid",
            variant == "audience" ? "another-service" : "verification-tests", claims,
            variant == "future" ? now.AddMinutes(5) : now.AddMinutes(-10),
            variant == "no-expiry" ? null : variant == "expired" ? now.AddMinutes(-1) : now.AddMinutes(10),
            variant == "unsigned" ? null : new(signingKey, algorithm));
        return expectedToken = new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) key.Dispose();
    }

    private sealed class SessionHandler(IdentityTestFactory owner) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref owner.SessionCalls);
            owner.LastSessionUri = request.RequestUri?.AbsoluteUri;
            owner.LastSessionMethod = request.Method;
            owner.ForwardedExpectedToken = request.Headers.Authorization?.Scheme == "Bearer" &&
                request.Headers.Authorization.Parameter == owner.expectedToken;
            if (owner.SessionReply == 0) throw new HttpRequestException("secret-sentinel");
            if (owner.SessionReply == -1) throw new TaskCanceledException("secret-sentinel timeout");
            return Task.FromResult(new HttpResponseMessage((HttpStatusCode)owner.SessionReply)
            {
                Content = new StringContent("secret-sentinel never read dependency body")
            });
        }
    }

    private sealed class CaptureLoggerProvider(ConcurrentQueue<string> logs) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new CaptureLogger(logs);
        public void Dispose() { }

        private sealed class CaptureLogger(ConcurrentQueue<string> logs) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => true;
            public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter) => logs.Enqueue(formatter(state, exception) + exception?.ToString());
        }
    }
}

// Test assembly only. These are probes, not product API operations.
[ApiController]
public sealed class IdentityProbeController : ControllerBase
{
    [HttpGet("/__test/identity")]
    public IActionResult Identity() => Ok(new { subject = User.FindFirst("sub")?.Value, userKey = User.FindFirst("user_key")?.Value });

    [Authorize(Policy = "test-denied")]
    [HttpGet("/__test/denied")]
    public IActionResult Denied() => Ok();
}
