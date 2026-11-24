using System.Text;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.Tests;

public sealed class ReportCheckCommandsApiTests
{
    private const string Name = "verificationPeriods/p115/schoolVerifications/s01/reportChecks/c1";
    private const string ETag = "\"AAAAAAAAAAE=\"";
    private static FakeAccessSource Access(string operation = "respond", BusinessRole role = BusinessRole.School)
        => new() { Grants = [new(role, operation == "respond" ? VerificationOperation.RespondReportCheck : VerificationOperation.WithdrawReportCheck, Name, true)] };
    private static string Body(string operation = "respond", string? comment = "問題\r\n𠮷")
        => operation == "respond" ? JsonSerializer.Serialize(new { etag = ETag, dataRevision = "原版:1", comment, requestId = Guid.NewGuid() })
            : JsonSerializer.Serialize(new { etag = ETag, requestId = Guid.NewGuid() });

    [Theory]
    [InlineData("respond")][InlineData("withdraw")]
    public async Task Product_route_uses_verified_actor_and_canonical_resource_without_claiming_read_permission(string operation)
    {
        var access = Access(operation); var probe = new Probe();
        using var response = await Run(access, probe, Body(operation), operation);
        var json = await Check(response, 200); Assert.Equal(2, access.Calls); Assert.Equal(1, probe.Calls);
        Assert.Equal(Name, probe.Request!.Command.Name); Assert.Equal(ETag, probe.Request.Command.ETag);
        Assert.Equal(IdentityTestFactory.Subject, probe.Actor!.Subject.ToString()); Assert.Equal("legacy-user-1", probe.Actor.LegacyUserKey);
        Assert.Equal(Name, json.GetProperty("name").GetString()); Assert.Equal("first", json.GetProperty("section").GetString());
        Assert.Equal("1", json.GetProperty("responseRevision").GetString()); Assert.Empty(json.GetProperty("allowedActions").EnumerateArray());
        Assert.Equal(operation == "respond" ? "COMPLETED" : "PENDING", json.GetProperty("state").GetString());
        Assert.Equal(operation == "respond", json.TryGetProperty("currentResponse", out _));
        Assert.False(json.TryGetProperty("actor", out _)); Assert.False(json.TryGetProperty("requirementRevision", out _));
    }

    [Theory]
    [InlineData("null")][InlineData("\"\"")][InlineData("\" \\r\\n \"")]
    public async Task Optional_comment_preserves_empty_and_whitespace_without_actor_override(string comment)
    {
        var probe = new Probe(); var body = "{\"etag\":" + JsonSerializer.Serialize(ETag) + ",\"dataRevision\":\"原版:1\",\"comment\":" + comment
            + ",\"actor\":\"spoof\",\"school\":\"s02\",\"name\":\"other\",\"state\":\"COMPLETED\",\"allowedActions\":[\"Admin\"]}";
        using var response = await Run(Access(), probe, body); await Check(response, 200);
        Assert.Equal(JsonSerializer.Deserialize<string?>(comment) ?? "", probe.Request!.Command.Comment); Assert.Equal(Name, probe.Request.Command.Name);
    }
    [Fact]
    public async Task Missing_comment_and_request_id_support_quick_check_but_do_not_invent_replay_id()
    {
        var probe = new Probe(); using var response = await Run(Access(), probe, JsonSerializer.Serialize(new { etag = ETag, dataRevision = "原版:1" }));
        await Check(response, 200); Assert.Equal("", probe.Request!.Command.Comment); Assert.Null(probe.Request.RequestId);
    }
    [Fact]
    public async Task Withdraw_ignores_unrecognized_body_fields_without_writing_response_content()
    {
        var probe = new Probe(); using var response = await Run(Access("withdraw"), probe,
            JsonSerializer.Serialize(new { etag = ETag, dataRevision = "spoof", comment = "overwrite", actor = "spoof" }), "withdraw");
        await Check(response, 200); Assert.Null(probe.Request!.Command.Comment); Assert.Null(probe.Request.Command.DataRevision);
    }

    [Theory]
    [InlineData("{}")] [InlineData("null")] [InlineData("[]")] [InlineData("{bad-json")]
    [InlineData("{\"etag\":1,\"dataRevision\":\"d\"}")]
    [InlineData("{\"etag\":\"bad\",\"dataRevision\":\"d\"}")]
    public async Task Invalid_body_is_safe_400_without_repository(string body)
    { var probe = new Probe(); using var response = await Run(Access(), probe, body); await Check(response, 400, "REQUEST_INVALID"); Assert.Equal(0, probe.Calls); }
    [Theory]
    [InlineData("?actor=spoof")][InlineData("?requestId=11111111-1111-4111-8111-111111111111")][InlineData("?etag=bad")]
    public async Task Custom_commands_reject_query_fields(string query)
    { var probe = new Probe(); using var response = await Run(Access(), probe, Body(), query: query); await Check(response, 400, "REQUEST_INVALID"); Assert.Equal(0, probe.Calls); }
    [Theory]
    [InlineData("comment-long")][InlineData("comment-type")][InlineData("data-missing")][InlineData("data-null")][InlineData("data-empty")]
    [InlineData("id-invalid")][InlineData("id-zero")][InlineData("id-v1")][InlineData("id-object")][InlineData("comment-emoji")]
    public async Task Input_binding_and_application_validation_do_not_reach_storage(string variant)
    {
        var data = new Dictionary<string, object?> { ["etag"] = ETag, ["dataRevision"] = "原版:1" };
        switch (variant)
        {
            case "comment-long": data["comment"] = string.Concat(Enumerable.Repeat("𠮷", 201)); break;
            case "comment-type": data["comment"] = 1; break;
            case "comment-emoji": data["comment"] = "\u554F\u984C\U0001F600"; break;
            case "data-missing": data.Remove("dataRevision"); break;
            case "data-null": data["dataRevision"] = null; break;
            case "data-empty": data["dataRevision"] = " "; break;
            case "id-invalid": data["requestId"] = "bad"; break;
            case "id-zero": data["requestId"] = Guid.Empty; break;
            case "id-v1": data["requestId"] = "11111111-1111-1111-8111-111111111111"; break;
            case "id-object": data["requestId"] = new { value = Guid.NewGuid() }; break;
        }
        var probe = new Probe(); using var response = await Run(Access(), probe, JsonSerializer.Serialize(data)); await Check(response, 400, "REQUEST_INVALID"); Assert.Equal(0, probe.Calls);
    }
    [Theory]
    [InlineData("comment")][InlineData("dataRevision")]
    public async Task Malformed_unicode_json_string_is_client_error_not_server_failure(string field)
    {
        var body = "{\"etag\":" + JsonSerializer.Serialize(ETag) + ",\"dataRevision\":\"d\",\"" + field + "\":\"\\ud800\"}";
        var probe = new Probe(); using var response = await Run(Access(), probe, body); await Check(response, 400, "REQUEST_INVALID"); Assert.Equal(0, probe.Calls);
    }

    [Theory]
    [InlineData("respond", BusinessRole.SystemAdministrator)][InlineData("respond", BusinessRole.DataProvider)][InlineData("respond", BusinessRole.Workgroup)]
    [InlineData("withdraw", BusinessRole.SystemAdministrator)][InlineData("withdraw", BusinessRole.DataProvider)][InlineData("withdraw", BusinessRole.Workgroup)]
    public async Task Non_school_role_cannot_proxy_even_with_explicit_operation(string operation, BusinessRole role)
    { var probe = new Probe(); using var response = await Run(Access(operation, role), probe, "{bad-json", operation, "?actor=spoof"); await Check(response, 403, "ACCESS_DENIED"); Assert.Equal(0, probe.Calls); }
    [Theory]
    [InlineData("other-school")][InlineData("other-check")][InlineData("read")][InlineData("other-operation")][InlineData("no-token")]
    public async Task Scope_and_operation_denial_precede_malformed_body(string variant)
    {
        var access = Access(); var grant = access.Grants[0];
        if (variant == "other-school") access.Schools = ["s02"];
        if (variant == "other-check") access.Grants = [grant with { ResourceName = Name.Replace("c1", "c2") }];
        if (variant == "read") access.Grants = [grant with { Operation = VerificationOperation.ReadReportCheck }];
        if (variant == "other-operation") access.Grants = [grant with { Operation = VerificationOperation.WithdrawReportCheck }];
        var probe = new Probe(); using var response = await Run(access, probe, "{bad-json", authenticated: variant != "no-token");
        await Check(response, variant == "no-token" ? 401 : 403, variant == "no-token" ? "IDENTITY_REQUIRED" : "ACCESS_DENIED"); Assert.Equal(0, probe.Calls);
    }
    [Fact]
    public async Task Revocation_between_filter_and_application_stops_receipt_lookup()
    {
        var access = new RevokeAccess(); var probe = new Probe(); using var response = await Run(access, probe, Body());
        await Check(response, 403, "ACCESS_DENIED"); Assert.Equal(2, access.Calls); Assert.Equal(0, probe.Calls);
    }

    [Theory]
    [InlineData(PreUploadCheckWriteStatus.Committed, 200, null, null)]
    [InlineData(PreUploadCheckWriteStatus.Replayed, 200, null, null)]
    [InlineData(PreUploadCheckWriteStatus.NotFound, 404, "NOT_FOUND", "RESOURCE_NOT_FOUND")]
    [InlineData(PreUploadCheckWriteStatus.DataUnavailable, 503, "UNAVAILABLE", "REPORT_CHECK_DATA_UNAVAILABLE")]
    [InlineData(PreUploadCheckWriteStatus.VersionConflict, 409, "ABORTED", "ETAG_MISMATCH")]
    [InlineData(PreUploadCheckWriteStatus.DataRevisionConflict, 400, "FAILED_PRECONDITION", "DATA_REVISION_CHANGED")]
    [InlineData(PreUploadCheckWriteStatus.RequestIdReused, 400, "INVALID_ARGUMENT", "REQUEST_ID_REUSED")]
    [InlineData(PreUploadCheckWriteStatus.PeriodNotOpen, 400, "FAILED_PRECONDITION", "PERIOD_NOT_OPEN")]
    [InlineData(PreUploadCheckWriteStatus.PeriodClosed, 400, "FAILED_PRECONDITION", "PERIOD_CLOSED")]
    [InlineData(PreUploadCheckWriteStatus.ReportClosed, 400, "FAILED_PRECONDITION", "REPORT_CONFIG_CLOSED")]
    [InlineData(PreUploadCheckWriteStatus.PostUploadPolicyRequired, 400, "FAILED_PRECONDITION", "CHECK_LOCKED")]
    [InlineData(PreUploadCheckWriteStatus.CheckNotCompleted, 400, "FAILED_PRECONDITION", "CHECK_NOT_COMPLETED")]
    public async Task Atomic_outcomes_map_to_documented_resource_or_canonical_error(PreUploadCheckWriteStatus result, int code, string? status, string? reason)
    { using var response = await Run(Access(), new Probe { Status = result }, Body()); await Check(response, code, reason, status); }

    [Theory]
    [InlineData("unconfigured", 503, "PERSISTENCE_UNAVAILABLE")][InlineData("persistence", 503, "PERSISTENCE_UNAVAILABLE")]
    [InlineData("access", 503, "ACCESS_SOURCE_UNAVAILABLE")][InlineData("unexpected", 500, "INTERNAL_ERROR")]
    [InlineData("bad-receipt", 500, "INTERNAL_ERROR")]
    public async Task Dependency_failure_and_invalid_result_are_safe_errors(string fault, int code, string reason)
    {
        var access = Access(); access.Unavailable = fault == "access"; var probe = fault == "unconfigured" ? null : new Probe { Fault = fault };
        using var response = await Run(access, probe, Body()); await Check(response, code, reason);
        if (fault == "access") Assert.Equal(0, probe!.Calls);
    }

    private static async Task<HttpResponseMessage> Run(IAccessGrantSource access, Probe? probe, string body, string operation = "respond", string query = "", bool authenticated = true)
    {
        await using var identity = new IdentityTestFactory();
        await using var factory = identity.WithWebHostBuilder(b => b.ConfigureServices(s =>
        { s.RemoveAll<IAccessGrantSource>(); s.AddSingleton(access); if (probe is not null) { s.RemoveAll<IPreUploadCheckRepository>(); s.AddSingleton<IPreUploadCheckRepository>(probe); } }));
        using var client = factory.CreateClient(); if (authenticated) client.DefaultRequestHeaders.Authorization = new("Bearer", identity.Token());
        var response = await client.PostAsync("/v1/" + Name + ":" + operation + query, new StringContent(body, Encoding.UTF8, "application/json"));
        await response.Content.LoadIntoBufferAsync(); return response;
    }
    private static async Task<JsonElement> Check(HttpResponseMessage response, int code, string? reason = null, string? status = null)
    {
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(code, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text);
        using var json = JsonDocument.Parse(text); var root = json.RootElement;
        if (code != 200)
        {
            var error = root.GetProperty("error"); Assert.Equal(code, error.GetProperty("code").GetInt32()); if (status is not null) Assert.Equal(status, error.GetProperty("status").GetString());
            var details = error.GetProperty("details").EnumerateArray().ToArray();
            Assert.Contains(details, x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && (reason is null || x.GetProperty("reason").GetString() == reason));
            Assert.Contains(details, x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.LocalizedMessage" && x.GetProperty("locale").GetString() == "zh-TW");
            Assert.False(root.TryGetProperty("name", out _));
        }
        return root.Clone();
    }
    private sealed class RevokeAccess : IAccessGrantSource
    {
        public int Calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], ++Calls == 1 ? [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Name, true)] : []));
    }
    private sealed class Probe : IPreUploadCheckRepository
    {
        public int Calls; public VerificationActor? Actor; public PreUploadCheckWrite? Request; public string? Fault;
        public PreUploadCheckWriteStatus Status = PreUploadCheckWriteStatus.Committed;
        public Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request, CancellationToken cancellationToken)
        {
            Calls++; Actor = actor; Request = request;
            if (Fault == "persistence") throw new VerificationPersistenceUnavailableException();
            if (Fault == "unexpected") throw new InvalidOperationException("secret-sentinel");
            var respond = request.Command.Operation == PreUploadCheckOperation.Respond;
            return Task.FromResult(new PreUploadCheckWriteResult(Status, Fault == "bad-receipt" ? null : new(1, request.Command.Operation,
                new(Name, "verificationPeriods/p115/reportConfigs/r1", request.Command.DataRevision ?? "原版:1", 1,
                    respond ? CheckProgressState.Completed : CheckProgressState.Pending, respond ? Name + "/responses/1" : null, "\"AAAAAAAAAAI=\""),
                2, actor, DateTimeOffset.UtcNow)));
        }
    }
}
