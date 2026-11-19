using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Api.Tests;

public sealed class HostContractTests
{
    [Fact]
    public async Task Liveness_does_not_claim_business_or_dependency_readiness()
    {
        await using var factory = new IdentityTestFactory();
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/_health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("{\"status\":\"alive\"}", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/v1/verificationPeriods")]
    [InlineData("/__test/failure")]
    public async Task Anonymous_unknown_routes_require_identity(string route)
    {
        await using var factory = new IdentityTestFactory();
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(route);
        await AssertError(response, 401, "UNAUTHENTICATED", "IDENTITY_REQUIRED");
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Development")]
    public async Task Unhandled_exception_never_returns_internal_details(string environment)
    {
        await using var factory = TestFactory(environment);
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/__test/failure");
        var body = await AssertError(response, 500, "INTERNAL", "INTERNAL_ERROR");
        Assert.DoesNotContain("secret-sentinel", body);
        Assert.DoesNotContain("InvalidOperationException", body);
        Assert.DoesNotContain("/private/", body);
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(body);
        var requestInfo = Assert.Single(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(),
            x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.RequestInfo");
        Assert.False(string.IsNullOrWhiteSpace(requestInfo.GetProperty("requestId").GetString()));
    }

    [Fact]
    public async Task Invalid_json_uses_same_error_contract_without_echoing_input()
    {
        await using var factory = TestFactory("Production");
        using var client = factory.CreateClient();
        using var response = await client.PostAsync("/__test/input",
            new StringContent("{\"count\":\"secret-sentinel\"}", Encoding.UTF8, "application/json"));
        var body = await AssertError(response, 400, "INVALID_ARGUMENT", "REQUEST_INVALID");
        Assert.DoesNotContain("secret-sentinel", body);
    }

    private static WebApplicationFactory<Program> TestFactory(string environment) =>
        new IdentityTestFactory().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureServices(services => services.AddControllers()
                .AddApplicationPart(typeof(FaultController).Assembly));
        });

    private static async Task<string> AssertError(HttpResponseMessage response, int code, string status, string reason)
    {
        Assert.Equal(code, (int)response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var error = json.RootElement.GetProperty("error");
        Assert.Equal(code, error.GetProperty("code").GetInt32());
        Assert.Equal(status, error.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("message").GetString()));
        var details = error.GetProperty("details").EnumerateArray().ToArray();
        var info = Assert.Single(details, x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo");
        Assert.Equal(reason, info.GetProperty("reason").GetString());
        Assert.Equal("verification.udb", info.GetProperty("domain").GetString());
        var localized = Assert.Single(details, x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.LocalizedMessage");
        Assert.Equal("zh-TW", localized.GetProperty("locale").GetString());
        return body;
    }
}

// Only injected by TestFactory. No fault endpoint is compiled into the API assembly.
[ApiController]
[AllowAnonymous]
public sealed class FaultController : ControllerBase
{
    [HttpGet("/__test/failure")]
    public IActionResult Fail() => throw new InvalidOperationException("secret-sentinel /private/credentials.json");

    [HttpPost("/__test/input")]
    public IActionResult Input(InputRequest request) => Ok(request);
}

public sealed record InputRequest(int Count);
