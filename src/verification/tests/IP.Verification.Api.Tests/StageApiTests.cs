using System.Text;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class StageApiTests
{
    private const string Parent = "verificationPeriods/p115";
    private const string Name = Parent + "/stages/first";
    private static string Body(string open = "2027-01-01T08:00:00+08:00", string close = "2027-02-01T00:00:00Z") => JsonSerializer.Serialize(new
    { openTime = open, closeTime = close, name = "verificationPeriods/spoof/stages/second", actor = "spoof", audience = "spoof", requiresSignature = false, requestId = "body-ignored", createTime = "2000-01-01T00:00:00Z" });

    [Theory]
    [InlineData("first", "SCHOOL", true)]
    [InlineData("second", "INTERNAL", false)]
    public async Task Create_uses_route_query_and_trusted_actor_and_returns_fixed_stage_policy(string stage, string audience, bool signature)
    {
        var repo = new Repo(); var id = Guid.NewGuid();
        var json = await Run(new(), repo, Body(), 200, query: "verificationStageId=" + stage + "&requestId=" + id);
        Assert.Equal(Parent + "/stages/" + stage, json.GetProperty("name").GetString());
        Assert.Equal("2027-01-01T00:00:00Z", json.GetProperty("openTime").GetString());
        Assert.Equal(audience, json.GetProperty("audience").GetString()); Assert.Equal(signature, json.GetProperty("requiresSignature").GetBoolean());
        Assert.Equal(json.GetProperty("createTime").GetString(), json.GetProperty("updateTime").GetString());
        Assert.Equal(id, repo.Write!.RequestId); Assert.Equal("legacy-user-1", repo.Actor!.LegacyUserKey);
        Assert.Equal(IdentityTestFactory.Subject, repo.Actor.Subject.ToString()); Assert.Equal(TimeSpan.Zero, repo.Write.OpenTime.Offset);
        Assert.False(json.TryGetProperty("requestId", out _)); Assert.False(json.TryGetProperty("actor", out _));
        Assert.False(json.TryGetProperty("state", out _)); Assert.Equal(1, repo.Writes);
    }

    [Theory]
    [InlineData("2027-01-01T00:00:00Z")]
    [InlineData("2027-01-01T00:00:00.1234567Z")]
    [InlineData("2026-12-31T19:00:00-05:00")]
    public async Task Supported_explicit_instants_are_preserved_without_rounding(string open)
    {
        var repo = new Repo(); var json = await Run(new(), repo, Body(open), 200);
        Assert.Equal(DateTimeOffset.Parse(open), DateTimeOffset.Parse(json.GetProperty("openTime").GetString()!));
        Assert.Null(repo.Write!.RequestId);
    }

    [Theory]
    [InlineData("2027-01-01")]
    [InlineData("2027-01-01T00:00:00")]
    [InlineData("2027-01-01 00:00:00Z")]
    [InlineData("2027-01-01T00:00Z")]
    [InlineData("2027-02-30T00:00:00Z")]
    [InlineData("2027-01-01T24:00:00Z")]
    [InlineData("2027-01-01T00:00:60Z")]
    [InlineData("2027-01-01T00:00:00+25:00")]
    [InlineData("2027-01-01T00:00:00+0800")]
    [InlineData("2027-01-01T00:00:00.12345678Z")]
    [InlineData("2027-01-01T00:00:00.Z")]
    [InlineData(" 2027-01-01T00:00:00Z")]
    [InlineData("2027-01-01T00:00:00Z\n")]
    public async Task Missing_zone_invalid_date_or_unrepresentable_precision_is_rejected(string open)
    {
        var repo = new Repo(); var catalog = new Catalog();
        await Run(catalog, repo, Body(open), 400, "REQUEST_INVALID");
        Assert.Equal(0, repo.ReceiptReads); Assert.Equal(0, repo.Writes); Assert.Equal(0, catalog.Calls);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{bad-json")]
    [InlineData("{\"openTime\":\"2027-01-01T00:00:00Z\"}")]
    [InlineData("{\"openTime\":null,\"closeTime\":\"2027-02-01T00:00:00Z\"}")]
    [InlineData("{\"openTime\":1,\"closeTime\":\"2027-02-01T00:00:00Z\"}")]
    [InlineData("{\"openTime\":\"2027-01-01T08:00:00+08:00\",\"closeTime\":\"2027-01-01T00:00:00Z\"}")]
    public async Task Required_fields_and_strict_time_order_are_validated(string body)
    { var repo = new Repo(); await Run(new(), repo, body, 400, "REQUEST_INVALID"); Assert.Equal(0, repo.Writes); }

    [Theory]
    [InlineData("")]
    [InlineData("verificationStageId=")]
    [InlineData("verificationStageId=third")]
    [InlineData("verificationStageId=First")]
    [InlineData("verificationStageId=first&verificationStageId=second")]
    [InlineData("verificationStageId=first&requestId=")]
    [InlineData("verificationStageId=first&requestId=00000000-0000-0000-0000-000000000000")]
    [InlineData("verificationStageId=first&requestId=%2011111111-1111-4111-8111-111111111111")]
    [InlineData("verificationStageId=first&requestId=11111111-1111-4111-8111-111111111111&requestId=22222222-2222-4222-8222-222222222222")]
    public async Task Fixed_stage_id_is_required_and_query_ids_are_unambiguous(string query)
    { var repo = new Repo(); await Run(new(), repo, Body(), 400, "REQUEST_INVALID", query); Assert.Equal(0, repo.Writes); }

    [Theory]
    [InlineData("none", 403)]
    [InlineData("school", 403)]
    [InlineData("other-period", 403)]
    [InlineData("config-create", 403)]
    [InlineData("source-failure", 503)]
    public async Task Authorization_precedes_body_validation_and_dependencies(string variant, int status)
    {
        var source = Source(); var grant = source.Grants[0];
        source.Grants = variant switch
        {
            "school" => [grant with { Role = BusinessRole.School }],
            "other-period" => [grant with { ResourceName = "verificationPeriods/p114" }],
            "config-create" => [grant with { Operation = VerificationOperation.CreateReportConfig }],
            "none" => [], _ => source.Grants
        }; source.Unavailable = variant == "source-failure";
        var repo = new Repo(); var catalog = new Catalog();
        await Run(catalog, repo, "{bad-json", status, source: source);
        Assert.Equal(0, repo.ReceiptReads); Assert.Equal(0, catalog.Calls); Assert.Equal(0, repo.Writes);
    }

    [Theory]
    [InlineData("missing", 404, "CATALOG_REFERENCE_NOT_FOUND")]
    [InlineData("inactive", 400, "CATALOG_NOT_ELIGIBLE")]
    [InlineData("unavailable", 503, "CATALOG_UNAVAILABLE")]
    public async Task Catalog_errors_leave_repository_without_creation(string variant, int status, string reason)
    { var repo = new Repo(); await Run(new() { Variant = variant }, repo, Body(), status, reason); Assert.Equal(0, repo.Writes); }

    [Theory]
    [InlineData(false, 403, "ACCESS_DENIED")]
    [InlineData(true, 409, "STAGE_EXISTS")]
    public async Task Existing_stage_is_disclosed_only_with_read_capability(bool readable, int status, string reason)
    {
        var source = Source(); if (readable) source.Grants = [.. source.Grants, new(BusinessRole.SystemAdministrator, VerificationOperation.ReadVerificationStage, Name, true)];
        await Run(new(), new() { Status = StageCreateStatus.AlreadyExists }, Body(), status, reason, source: source);
    }

    [Theory]
    [InlineData(BusinessRole.School, "first", 200)]
    [InlineData(BusinessRole.School, "second", 403)]
    [InlineData(BusinessRole.Workgroup, "second", 200)]
    public async Task Get_observes_participation_and_does_not_invent_unknown_creation_metadata(BusinessRole role, string stage, int status)
    {
        var name = Parent + "/stages/" + stage; var source = new FakeAccessSource { Grants = [new(role, VerificationOperation.ReadVerificationStage, name, true)] };
        var repo = new Repo { ReadResult = new(name, DateTimeOffset.Parse("2027-01-01T00:00:00Z"), DateTimeOffset.Parse("2027-02-01T00:00:00Z"), "\"AAAAAAAAAAE=\"", null) };
        var result = await Run(new(), repo, "", status, source: source, get: name);
        if (status == 200) { Assert.Equal(name, result.GetProperty("name").GetString()); Assert.False(result.TryGetProperty("createTime", out _)); Assert.False(result.TryGetProperty("updateTime", out _)); }
        Assert.Equal(status == 200 ? 1 : 0, repo.Reads);
    }

    [Fact]
    public async Task Authorized_missing_get_is_404()
    { await Run(new(), new(), "", 404, "RESOURCE_NOT_FOUND", source: new() { Grants = [new(BusinessRole.Workgroup, VerificationOperation.ReadVerificationStage, Name, true)] }, get: Name); }
    [Fact]
    public async Task Unconfigured_storage_rejects_create()
        => await Run(new(), null, Body(), 503, "PERSISTENCE_UNAVAILABLE");
    [Fact]
    public async Task Unconfigured_catalog_rejects_create()
        => await Run(null, new(), Body(), 503, "CATALOG_UNAVAILABLE");
    [Fact]
    public async Task Missing_identity_stops_before_repository()
    { var repo = new Repo(); await Run(new(), repo, Body(), 401, "IDENTITY_REQUIRED", authenticated: false); Assert.Equal(0, repo.ReceiptReads); }
    [Fact]
    public async Task Unexpected_sql_error_is_safe()
        => await Run(new(), new() { Crash = true }, Body(), 500, "INTERNAL_ERROR");
    [Fact]
    public async Task Request_id_reuse_is_standard_invalid_argument()
        => await Run(new(), new() { Status = StageCreateStatus.RequestIdReused }, Body(), 400, "REQUEST_ID_REUSED");

    private static FakeAccessSource Source() => new() { Grants = [new(BusinessRole.SystemAdministrator, VerificationOperation.CreateVerificationStage, Parent, true)] };
    private static async Task<JsonElement> Run(Catalog? catalog, Repo? repo, string body, int expected, string? reason = null,
        string query = "verificationStageId=first", FakeAccessSource? source = null, string? get = null, bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        {
            s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(source ?? Source());
            if (repo is not null) { s.RemoveAll<IStageRepository>(); s.AddSingleton<IStageRepository>(repo); }
            if (catalog is not null) { s.RemoveAll<IPeriodCatalog>(); s.AddSingleton<IPeriodCatalog>(catalog); }
        }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        using var response = get is null ? await client.PostAsync("/v1/" + Parent + "/stages?" + query, new StringContent(body, Encoding.UTF8, "application/json")) : await client.GetAsync("/v1/" + get);
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(expected, (int)response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore); Assert.DoesNotContain("secret-sentinel", text);
        using var json = JsonDocument.Parse(text);
        if (expected != 200 && reason is not null) Assert.Contains(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(), x =>
            x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
        return json.RootElement.Clone();
    }
    private sealed class Catalog : IPeriodCatalog
    {
        public string Variant = "ok"; public int Calls;
        public Task<PeriodCatalogEntry?> FindAsync(string name, CancellationToken cancellationToken)
        { Calls++; if (Variant == "unavailable") throw new CatalogUnavailableException(); return Task.FromResult<PeriodCatalogEntry?>(Variant == "missing" ? null : new(name, "period-v1", Variant != "inactive")); }
    }
    private sealed class Repo : IStageRepository
    {
        public int Reads; public int ReceiptReads; public int Writes; public bool Crash;
        public StageCreateStatus Status = StageCreateStatus.Committed; public VerificationActor? Actor; public StageCreationWrite? Write; public StageSnapshot? ReadResult;
        public Task<StageSnapshot?> ReadAsync(string name, CancellationToken cancellationToken) { Reads++; return Task.FromResult(ReadResult); }
        public Task<StageCreateResult?> FindReplayAsync(VerificationActor actor, StageCreationWrite request, CancellationToken cancellationToken) { ReceiptReads++; return Task.FromResult<StageCreateResult?>(null); }
        public Task<StageCreateResult> CreateAsync(VerificationActor actor, StageCreationWrite request, string revision, CancellationToken cancellationToken)
        {
            Writes++; Actor = actor; Write = request; if (Crash) throw new InvalidOperationException("secret-sentinel");
            return Task.FromResult(new StageCreateResult(Status, new(request.Name, request.OpenTime, request.CloseTime, "\"AAAAAAAAAAE=\"", DateTimeOffset.Parse("2026-11-18T00:00:00Z"))));
        }
    }
}
