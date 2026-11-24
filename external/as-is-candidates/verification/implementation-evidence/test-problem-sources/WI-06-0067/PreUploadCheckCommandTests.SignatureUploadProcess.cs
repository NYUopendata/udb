using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task UploadProcess_kill_after_first_blob_restarts_with_original_manifest_and_completes_exactly_once()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        using var key = RSA.Create(2048); var input = UploadProcessInput(u, key) with { SignaturePause = "first-file" };
        var body = UploadHttpBody(request).ToJsonString(); PreparedSignatureUpload manifest;
        await using (var child = await HttpCrashChild.Start(input, "signature-first-file-kill"))
        {
            using var client = child.Client(key, input.Actor); var pending = UploadHttpPost(client, u, body, request.RequestId);
            var saved = await UploadCheckpoint(child.SignatureFileSaved.Task, pending);
            manifest = await UploadProcessManifest(u, input);
            Assert.Equal(manifest.Files[0].Id.ToString("N"), saved);
            Assert.Single(Directory.GetFiles(u.Root, "*.blob")); Assert.False(await u.Locked());
            Assert.Equal(0, await u.F.Count("SignatureSubmission"));
            Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, input.Parent)).GetProperty("progressState").GetString());
            Assert.False(pending.IsCompleted); await child.KillAsync();
            await Assert.ThrowsAsync<HttpRequestException>(() => pending);
        }
        await using var next = await HttpCrashChild.Start(input with { SignaturePause = null }, "signature-first-file-restart");
        using var resumed = next.Client(key, input.Actor);
        var resource = await UploadHttpPost(resumed, u, body, request.RequestId);
        await AssertUploadProcessCommitted(u, input, manifest, resource);
        Assert.Equal("COMPLETED", (await HistoryHttp(resumed, input.Parent)).GetProperty("progressState").GetString());
        var facts = await u.F.Facts();
        Assert.Equal(resource.ToString(), (await UploadHttpPost(resumed, u, body, request.RequestId)).ToString());
        Assert.Equal(facts, await u.F.Facts()); await next.StopAsync();
    }

    [Fact]
    public async Task UploadProcess_kill_after_sql_commit_before_response_replays_original_submission_without_new_effects()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        using var key = RSA.Create(2048); var input = UploadProcessInput(u, key) with { SignaturePause = "response" };
        var body = UploadHttpBody(request).ToJsonString(); PreparedSignatureUpload manifest; string facts; Guid submission; DateTime created;
        await using (var child = await HttpCrashChild.Start(input, "signature-committed-kill"))
        {
            using var client = child.Client(key, input.Actor); var pending = UploadHttpPost(client, u, body, request.RequestId);
            Assert.Equal("before-response", await UploadCheckpoint(child.SignatureCommitted.Task, pending));
            manifest = await UploadProcessManifest(u, input);
            Assert.True(await u.Locked()); Assert.Equal(1, await u.F.Count("SignatureSubmission"));
            submission = (Guid)(await u.F.Scalar("SELECT SubmissionId FROM verification.SignatureSubmission WHERE PeriodId=@p"))!;
            created = (DateTime)(await u.F.Scalar("SELECT CreatedAtUtc FROM verification.SignatureSubmission WHERE PeriodId=@p"))!;
            facts = await u.F.Facts(); Assert.False(pending.IsCompleted); await child.KillAsync();
            await Assert.ThrowsAsync<HttpRequestException>(() => pending);
        }
        await using var next = await HttpCrashChild.Start(input with { SignaturePause = null }, "signature-committed-restart");
        using var resumed = next.Client(key, input.Actor);
        var resource = await UploadHttpPost(resumed, u, body, request.RequestId);
        Assert.Equal(input.Parent + "/signatureSubmissions/" + submission.ToString("N"), resource.GetProperty("name").GetString());
        Assert.Equal(new DateTimeOffset(DateTime.SpecifyKind(created, DateTimeKind.Utc)), resource.GetProperty("createTime").GetDateTimeOffset());
        await AssertUploadProcessCommitted(u, input, manifest, resource);
        Assert.Equal(facts, await u.F.Facts());
        Assert.Equal("COMPLETED", (await HistoryHttp(resumed, input.Parent)).GetProperty("progressState").GetString());
        await next.StopAsync();
    }

    [Fact]
    public async Task UploadProcess_kestrel_rejects_known_and_chunked_oversize_bodies_but_accepts_legacy_group_boundary()
    {
        await using var u = await UploadAppFixture.Create(); var request = await u.Request();
        using var key = RSA.Create(2048); var input = UploadProcessInput(u, key);
        await using var child = await HttpCrashChild.Start(input, "signature-transport");
        using var client = child.Client(key, input.Actor); var before = await u.F.Facts();
        var oversized = Enumerable.Repeat((byte)' ', 6_291_457).ToArray();
        foreach (var chunked in new[] { false, true })
        {
            using HttpContent content = chunked ? new UploadHttpStreamingContent(oversized) : new ByteArrayContent(oversized);
            content.Headers.ContentType = new("application/json");
            using var message = new HttpRequestMessage(HttpMethod.Post, UploadHttpUrl(u)) { Content = content, Version = HttpVersion.Version11, VersionPolicy = HttpVersionPolicy.RequestVersionExact };
            if (chunked) message.Headers.TransferEncodingChunked = true;
            else message.Headers.ExpectContinue = true;
            using var response = await client.SendAsync(message);
            await UploadHttpResult(response, 413, "SIGNATURE_REQUEST_TOO_LARGE");
        }
        Assert.Equal(before, await u.F.Facts()); Assert.Equal(0, await u.F.Count("SignatureUploadAttempt"));
        Assert.Empty(Directory.Exists(u.Root) ? Directory.GetFileSystemEntries(u.Root) : []);
        request = request with { Files = [new("one", "x/test", new byte[4_194_390]), new("2", "x/test", new byte[1]),
            new("3", "x/test", new byte[1]), new("4", "x/test", new byte[1]), new("5", "x/test", new byte[1])] };
        var resource = await UploadHttpPost(client, u, UploadHttpBody(request).ToJsonString(), request.RequestId);
        Assert.Equal(4_194_394, resource.GetProperty("files").EnumerateArray().Sum(x => x.GetProperty("sizeBytes").GetInt32()));
        await AssertUploadProcessCommitted(u, input, await UploadProcessManifest(u, input), resource);
        Assert.Equal("COMPLETED", (await HistoryHttp(client, input.Parent)).GetProperty("progressState").GetString());
        await child.StopAsync();
    }

    private static HttpProcessInput UploadProcessInput(UploadAppFixture u, RSA key)
        => new(SummaryParent(u.F), u.F.Actor with { Issuer = "https://identity.example.invalid" }, key.ExportSubjectPublicKeyInfoPem(),
            true, [], null, false, "Current", u.Root);

    private static async Task<string> UploadCheckpoint(Task<string> checkpoint, Task<JsonElement> pending)
    {
        var first = await Task.WhenAny(checkpoint, pending).WaitAsync(TimeSpan.FromSeconds(20));
        // Surface early HTTP failures instead of masking them as a checkpoint timeout.
        if (first == pending) { await pending; Assert.Fail("Upload returned before the requested process checkpoint."); }
        return await checkpoint;
    }

    private static async Task<PreparedSignatureUpload> UploadProcessManifest(UploadAppFixture u, HttpProcessInput input)
    {
        var id = (Guid)(await u.F.Scalar("SELECT AttemptId FROM verification.SignatureUploadAttempt WHERE PeriodId=@p"))!;
        return (await new SqlSignatureUploadJournal(u.F.Db).FindAsync(input.Actor, input.Parent, id, default))!;
    }

    private static async Task AssertUploadProcessCommitted(UploadAppFixture u, HttpProcessInput input, PreparedSignatureUpload original, JsonElement resource)
    {
        Assert.True(await u.Locked()); Assert.Equal(1, await u.F.Count("SignatureSubmission"));
        Assert.Equal(1, await u.F.Count("SignatureUploadAttempt"));
        Assert.Equal(original.AttemptId, await u.F.Scalar("SELECT AttemptId FROM verification.SignatureSubmission WHERE PeriodId=@p"));
        Assert.Equal(1, await u.F.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@p AND SubmittedRequirementRevision IS NOT NULL"));
        Assert.Equal(1, await u.F.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName='verificationPeriods/'+@p+'/schoolVerifications/s1' AND Operation='CreateSignatureSubmission'"));
        Assert.Equal(input.Actor.Issuer, resource.GetProperty("actor").GetProperty("issuer").GetString());
        Assert.Equal(input.Actor.Subject.ToString("D"), resource.GetProperty("actor").GetProperty("subject").GetString());
        Assert.Equal(original.Files.Select(x => x.Id.ToString("N")), resource.GetProperty("files").EnumerateArray().Select(x => x.GetProperty("attachmentId").GetString()));
        Assert.Equal(original.Files.Count, Directory.GetFiles(u.Root, "*.blob").Length); Assert.Empty(Directory.GetFiles(u.Root, "*.tmp"));
        foreach (var file in original.Files)
            Assert.NotNull(await u.Disk.ReadAsync(new(file.Id, file.File.SizeBytes, file.File.Sha256), default));
    }
}
