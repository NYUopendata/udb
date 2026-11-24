using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task UploadHttp_create_ignores_output_fields_returns_actual_actor_and_metadata_locks_and_replays_original_resource()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        await using var host = UploadHttpHost(u); using var client = host.Client(); var school = SummaryParent(u.F);
        Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
        var body = UploadHttpBody(request); body["name"] = "forged/name"; body["actor"] = "forged"; body["state"] = "SUPERSEDED"; body["createTime"] = false;
        foreach (var file in body["files"]!.AsArray()) { file!["attachmentId"] = "forged-id"; file["sizeBytes"] = -1; file["sha256"] = "forged-hash"; }
        var result = await UploadHttpPost(client, u, body.ToJsonString(), request.RequestId);
        Assert.StartsWith(school + "/signatureSubmissions/", result.GetProperty("name").GetString());
        Assert.Equal("CURRENT", result.GetProperty("state").GetString()); Assert.Equal("3", result.GetProperty("signatureRequirementRevision").GetString());
        Assert.Equal("https://identity.example.invalid", result.GetProperty("actor").GetProperty("issuer").GetString());
        Assert.Equal(u.F.Actor.Subject.ToString("D"), result.GetProperty("actor").GetProperty("subject").GetString());
        Assert.False(result.TryGetProperty("summaryEtag", out _)); Assert.False(result.TryGetProperty("requestId", out _)); Assert.False(result.TryGetProperty("attemptId", out _));
        var files = result.GetProperty("files").EnumerateArray().ToArray(); Assert.Equal(2, files.Length);
        Assert.Equal("核章一.bin", files[0].GetProperty("displayName").GetString()); Assert.Equal(2, files[0].GetProperty("sizeBytes").GetInt32());
        Assert.Equal(Convert.ToHexString(SHA256.HashData(u.Bytes[0])), files[0].GetProperty("sha256").GetString());
        Assert.All(files, f => { Assert.False(f.TryGetProperty("content", out _)); Assert.True(Guid.TryParseExact(f.GetProperty("attachmentId").GetString(), "N", out _)); });
        Assert.DoesNotContain(u.Root, result.ToString()); Assert.True(await u.Locked());
        Assert.Equal("COMPLETED", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
        var before = await u.F.Facts();
        Assert.Equal(result.ToString(), (await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId)).ToString());
        var changed = UploadHttpBody(request); changed["summaryEtag"] = "different";
        await UploadHttpPost(client, u, changed.ToJsonString(), request.RequestId, 400, "REQUEST_ID_REUSED");
        var withdraw = await u.F.Write(PreUploadCheckOperation.Withdraw);
        using var accepted = await client.PostAsJsonAsync("/v1/" + u.F.Name + ":withdraw", new { etag = withdraw.Command.ETag, requestId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
        Assert.NotEqual(before, await u.F.Facts()); Assert.Equal(1, await u.F.Count("SignatureSubmission")); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadHttp_optional_request_id_accepts_exact_legacy_group_limit_five_files_and_int64_requirement()
    {
        await using var u = await UploadAppFixture.Create();
        await u.F.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=9223372036854775807 WHERE PeriodId=@p AND SchoolId='s1'");
        var request = await u.Request(); request = request with { RequestId = null, Files = [
            new("../opaque.html", "text/html", new byte[4_194_390]), new("2", "x/test", new byte[1]), new("3", "x/test", new byte[1]),
            new("4", "x/test", new byte[1]), new("5", "x/test", new byte[1])] };
        await using var host = UploadHttpHost(u); using var client = host.Client(); var body = UploadHttpBody(request).ToJsonString();
        var result = await UploadHttpPost(client, u, body, null);
        Assert.Equal("9223372036854775807", result.GetProperty("signatureRequirementRevision").GetString());
        Assert.Equal(4_194_394, result.GetProperty("files").EnumerateArray().Sum(x => x.GetProperty("sizeBytes").GetInt32()));
        Assert.Equal(5, Directory.GetFiles(u.Root, "*.blob").Length);
        var replacement = await UploadHttpPost(client, u, body, null);
        Assert.NotEqual(result.GetProperty("name").GetString(), replacement.GetProperty("name").GetString());
        Assert.Equal(2, await u.F.Count("SignatureUploadAttempt")); Assert.Equal(2, await u.F.Count("SignatureSubmission"));
    }

    [Fact]
    public async Task UploadHttp_malformed_or_oversized_decoded_groups_are_rejected_before_any_reservation()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        await using var host = UploadHttpHost(u); using var client = host.Client(); var before = await u.F.Facts();
        var valid = UploadHttpBody(request).ToJsonString();
        var bad = new List<string> { "{", "null", "{}", valid[..^1] + ",\"summaryEtag\":" + JsonSerializer.Serialize(request.SummaryEtag) + "}" };
        JsonObject Copy() => UploadHttpBody(request);
        var body = Copy(); body["requestId"] = Guid.NewGuid().ToString(); bad.Add(body.ToJsonString());
        body = Copy(); body["files"]![0]!["content"] = "invalid-base64!"; bad.Add(body.ToJsonString());
        body = Copy(); body["files"]![0]!["content"] = ""; bad.Add(body.ToJsonString());
        body = Copy(); body["files"] = new JsonArray(); bad.Add(body.ToJsonString());
        body = Copy(); body["files"]![0]!["unknown"] = true; bad.Add(body.ToJsonString());
        bad.Add(UploadHttpBody(request with { Files = Enumerable.Range(0, 6).Select(x => new SignatureGroupFile(x.ToString(), "x/test", new byte[1])).ToArray() }).ToJsonString());
        bad.Add(UploadHttpBody(request with { Files = [new("one", "x/test", new byte[4_194_395])] }).ToJsonString());
        bad.Add(UploadHttpBody(request with { Files = [new("one", "x/test", new byte[2_097_197]), new("two", "x/test", new byte[2_097_198])] }).ToJsonString());
        foreach (var invalid in bad) await UploadHttpPost(client, u, invalid, request.RequestId, 400, "REQUEST_INVALID");
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(0, await u.F.Count("SignatureUploadAttempt")); Assert.Empty(Directory.Exists(u.Root) ? Directory.GetFileSystemEntries(u.Root) : []);
    }

    [Fact]
    public async Task UploadHttp_authorization_precedes_body_parsing_and_ingress_bounds_apply_without_content_length()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        await using var host = UploadHttpHost(u); using var client = host.Client(); var before = await u.F.Facts();
        using (var anonymous = host.CreateClient()) await UploadHttpPost(anonymous, u, "{", null, 401, "IDENTITY_REQUIRED");
        using (var denied = await client.PostAsync(UploadHttpUrl(u).Replace("/s1/", "/s2/"), new StringContent("{")))
            await UploadHttpResult(denied, 403, "ACCESS_DENIED");
        foreach (var query in new[] { "?requestId=", "?requestId=bad", "?requestId=" + Guid.Empty, "?requestId=" + request.RequestId + "&requestId=" + request.RequestId, "?actor=forged" })
        {
            using var response = await client.PostAsync(UploadHttpUrl(u) + query, new StringContent(UploadHttpBody(request).ToJsonString(), Encoding.UTF8, "application/json"));
            await UploadHttpResult(response, 400, "REQUEST_INVALID");
        }
        using (var wrongMedia = await client.PostAsync(UploadHttpUrl(u), new StringContent("{}", Encoding.UTF8, "text/plain")))
            await UploadHttpResult(wrongMedia, 415, "SIGNATURE_MEDIA_TYPE_UNSUPPORTED");
        var oversized = Enumerable.Repeat((byte)' ', 6_291_457).ToArray();
        foreach (var streaming in new[] { false, true })
        {
            using HttpContent content = streaming ? new UploadHttpStreamingContent(oversized) : new ByteArrayContent(oversized);
            content.Headers.ContentType = new("application/json");
            using var response = await client.PostAsync(UploadHttpUrl(u), content);
            await UploadHttpResult(response, 413, "SIGNATURE_REQUEST_TOO_LARGE");
        }
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(0, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadHttp_second_file_failure_stays_yellow_and_same_request_retry_commits_original_group()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var calls = 0;
        var store = new UploadAppFileHook(u.Disk, (id, ct) => ++calls == 2 ? Task.FromException(new IOException("Synthetic file failure")) : Task.CompletedTask);
        await using var host = UploadHttpHost(u, store: store); using var client = host.Client();
        await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId, 503, "SIGNATURE_FILES_UNAVAILABLE");
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Single(Directory.GetFiles(u.Root, "*.blob"));
        Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
        var id = await u.F.Scalar("SELECT AttemptId FROM verification.SignatureUploadAttempt WHERE PeriodId=@p");
        await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.True(await u.Locked()); Assert.Equal(id, await u.F.Scalar("SELECT AttemptId FROM verification.SignatureSubmission WHERE PeriodId=@p"));
        Assert.Equal("COMPLETED", (await HistoryHttp(client, SummaryParent(u.F))).GetProperty("progressState").GetString());
    }

    [Fact]
    public async Task UploadHttp_final_sql_failure_is_sanitized_and_retry_recovers_after_confirmed_rollback()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        await using var host = UploadHttpHost(u); using var client = host.Client();
        await u.F.Execute("CREATE TRIGGER verification.wi11_http_fault ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateSignatureSubmission') THROW 51050,'PRIVATE_SYNTHETIC_PATH',1; END");
        try
        {
            var error = await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId, 500, "INTERNAL_ERROR");
            Assert.DoesNotContain("PRIVATE_SYNTHETIC_PATH", error.ToString());
        }
        finally { await u.F.Execute("DROP TRIGGER verification.wi11_http_fault"); }
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission")); Assert.Equal(2, Directory.GetFiles(u.Root, "*.blob").Length);
        await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.Equal(1, await u.F.Count("SignatureSubmission")); Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
    }

    [Fact]
    public async Task UploadHttp_unconfigured_storage_and_stale_summary_do_not_fabricate_success()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var before = await u.F.Facts();
        await using (var disabled = UploadHttpHost(u, enabled: false))
        { using var client = disabled.Client(); await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId, 503, "SIGNATURE_UPLOAD_UNAVAILABLE"); }
        await using var host = UploadHttpHost(u); using var active = host.Client();
        var stale = UploadHttpBody(request); stale["summaryEtag"] = "stale";
        await UploadHttpPost(active, u, stale.ToJsonString(), request.RequestId, 400, "SUMMARY_OUTDATED");
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(0, await u.F.Count("SignatureUploadAttempt")); Assert.Empty(Directory.Exists(u.Root) ? Directory.GetFileSystemEntries(u.Root) : []);
    }

    [Fact]
    public async Task UploadHttp_dependency_deadline_is_unavailable_without_completion_and_same_request_recovers()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request(); var calls = 0;
        var store = new UploadAppFileHook(u.Disk, async (id, ct) => { if (++calls == 1) await Task.Delay(Timeout.Infinite, ct); });
        await using var host = UploadHttpHost(u, store: store, timeout: 2); using var client = host.Client();
        await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId, 503, "SIGNATURE_UPLOAD_UNAVAILABLE");
        Assert.False(await u.Locked()); Assert.Equal(0, await u.F.Count("SignatureSubmission"));
        await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.Equal(1, await u.F.Count("SignatureUploadAttempt")); Assert.Equal(1, await u.F.Count("SignatureSubmission"));
    }

    private static JsonObject UploadHttpBody(SignatureUploadRequest request) => new()
    {
        ["signatureRequirementRevision"] = request.SignatureRequirementRevision.ToString(CultureInfo.InvariantCulture), ["summaryEtag"] = request.SummaryEtag,
        ["files"] = new JsonArray(request.Files.Select(f => (JsonNode)new JsonObject
            { ["displayName"] = f.DisplayName, ["contentType"] = f.ContentType, ["content"] = Convert.ToBase64String(f.Content.Span) }).ToArray())
    };
    private static string UploadHttpUrl(UploadAppFixture u) => "/v1/" + SummaryParent(u.F) + "/signatureSubmissions";
    private static async Task<JsonElement> UploadHttpPost(HttpClient client, UploadAppFixture u, string body, Guid? requestId, int status = 200, string? reason = null)
    {
        using var response = await client.PostAsync(UploadHttpUrl(u) + (requestId is null ? "" : "?requestId=" + requestId), new StringContent(body, Encoding.UTF8, "application/json"));
        return await UploadHttpResult(response, status, reason);
    }
    private static async Task<JsonElement> UploadHttpResult(HttpResponseMessage response, int status, string? reason)
    {
        var text = await response.Content.ReadAsStringAsync(); Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text);
        using var json = JsonDocument.Parse(text);
        if (reason is not null) Assert.Contains(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(),
            x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
        return json.RootElement.Clone();
    }
    private static HistoryHttpHost UploadHttpHost(UploadAppFixture u, bool enabled = true, ISignatureFileStore? store = null, int timeout = 5)
        => new(u.F, new CommandAccess(u.F.Name), configure: b =>
        {
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = enabled ? "IsolatedLocal" : "Unconfigured", ["VerificationSignatures:RootPath"] = u.Root,
                ["VerificationSignatures:DependencyTimeoutSeconds"] = timeout.ToString(CultureInfo.InvariantCulture)
            }));
            b.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>(); services.AddSingleton<IAccessGrantSource>(new UploadHttpAccess(u.F));
                if (store is not null) { services.RemoveAll<ISignatureFileStore>(); services.AddSingleton(store); }
            });
        });
    private sealed class UploadHttpAccess(Fixture f) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct) => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"], [
            new(BusinessRole.School, VerificationOperation.UploadSignature, SummaryParent(f), true),
            new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, SummaryParent(f), true),
            new(BusinessRole.School, VerificationOperation.WithdrawReportCheck, f.Name, true)]));
    }
    private sealed class UploadHttpStreamingContent(byte[] bytes) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => stream.WriteAsync(bytes).AsTask();
        protected override bool TryComputeLength(out long length) { length = 0; return false; }
    }
}
