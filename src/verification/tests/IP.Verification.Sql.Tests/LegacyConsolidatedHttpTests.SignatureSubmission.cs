using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace IP.Verification.Sql.Tests;

// Complete signature group upload over HTTP on the legacy tables (WI-11 core on the single persistence path).
public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Http_upload_commits_group_to_legacy_signature_file_and_log_tables()
    {
        var f = new CheckWriteFixture("SUBMITOK"); await using var u = new Upload(f); var etag = await u.SummaryEtag();
        var (status, json) = await u.Post(etag, Guid.NewGuid());
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("CURRENT", json.GetProperty("state").GetString());
        Assert.Equal("2|Y|current|1", group.Signature);
        Assert.Equal("1|1", group.Log);
        Assert.Equal("2|SignatureFile|Y", group.Files);
    }

    [Fact]
    public async Task Same_upload_request_replays_without_new_legacy_rows()
    {
        var f = new CheckWriteFixture("SUBMITREPLAY"); await using var u = new Upload(f); var etag = await u.SummaryEtag(); var id = Guid.NewGuid();
        var (_, first) = await u.Post(etag, id); var before = await u.Group();
        var (status, replay) = await u.Post(etag, id);
        var after = await u.Group();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(first.GetProperty("name").GetString(), replay.GetProperty("name").GetString());
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Upload_with_outdated_summary_is_rejected_without_legacy_rows()
    {
        var f = new CheckWriteFixture("SUBMITOUTDATED"); await using var u = new Upload(f); var old = await u.SummaryEtag();
        await f.Repository().ExecuteAsync(f.Actor, f.Respond(await f.ETag(), "總表之後修改", Guid.NewGuid()));
        var (status, json) = await u.Post(old, Guid.NewGuid());
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("SUMMARY_OUTDATED", Reason(json));
        Assert.Equal("0|", group.Log);
    }

    [Fact]
    public async Task Re_upload_at_same_revision_without_unlock_moves_current_and_keeps_first_group()
    {
        var f = new CheckWriteFixture("SUBMITREUPLOAD"); await using var u = new Upload(f); var etag = await u.SummaryEtag();
        var (_, first) = await u.Post(etag, Guid.NewGuid());
        var (status, second) = await u.Post(etag, Guid.NewGuid());
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.NotEqual(first.GetProperty("name").GetString(), second.GetProperty("name").GetString());
        Assert.Equal("2|1,1", group.Log);
        Assert.Equal("3|Y|current|1", group.Signature);
    }

    [Fact]
    public async Task Editing_a_check_after_upload_invalidates_the_committed_group()
    {
        var f = new CheckWriteFixture("SUBMITEDIT"); await using var u = new Upload(f); await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var edit = await f.Repository().ExecuteAsync(f.Actor, f.Respond(await f.ETag(), "上傳後修改", Guid.NewGuid()));
        var submission = await f.Submission();
        Assert.Equal(Application.Persistence.PreUploadCheckWriteStatus.Committed, edit.Status);
        // The group signed revision 1 and is kept; the school now requires revision 2 and must re-upload.
        Assert.Equal("1|2|1", submission);
    }

    [Fact]
    public async Task File_name_the_legacy_column_cannot_hold_is_rejected_not_altered()
    {
        var f = new CheckWriteFixture("SUBMITBADNAME"); await using var u = new Upload(f);
        var (status, json) = await u.Post(await u.SummaryEtag(), Guid.NewGuid(), name: "核章𠮷.pdf");
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("REQUEST_INVALID", Reason(json));
        Assert.Equal("0|", group.Log);
    }

    // Business rule (2026-11-24): file names must not contain emoji. Rejected at the request boundary, before any
    // attempt is reserved. Written as escapes so no emoji character appears in source.
    [Fact]
    public async Task File_name_with_emoji_is_rejected_before_any_attempt_is_reserved()
    {
        var f = new CheckWriteFixture("SUBMITEMOJINAME"); await using var u = new Upload(f);
        var (status, json) = await u.Post(await u.SummaryEtag(), Guid.NewGuid(), name: "\u6838\u7AE0\U0001F9EA.pdf");
        var group = await u.Group(); var attempts = await f.Attempts();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("REQUEST_INVALID", Reason(json));
        Assert.Equal("0|", group.Log);
        Assert.Equal(0, attempts);
    }

    [Fact]
    public async Task Upload_for_school_with_incomplete_checks_is_rejected()
    {
        var f = new CheckWriteFixture("SUBMITINCOMPLETE"); await using var u = new Upload(f);
        var (status, json) = await u.Post("\"summary-v1." + new string('0', 64) + "\"", Guid.NewGuid());
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("CHECKS_INCOMPLETE", Reason(json));
        Assert.Equal("0|", group.Log);
    }

    // WI-11-A02: whichever of withdrawal and upload commits first, the old signature and new check are never both valid.
    [Fact]
    public async Task Withdrawal_first_rejects_upload_bound_to_the_earlier_summary()
    {
        var f = new CheckWriteFixture("SUBMITWITHDRAWFIRST"); await using var u = new Upload(f); var old = await u.SummaryEtag();
        await f.Repository().ExecuteAsync(f.Actor, f.Withdraw(await f.ETag(), Guid.NewGuid()));
        var (status, _) = await u.Post(old, Guid.NewGuid());
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("0|", group.Log);
    }

    [Fact]
    public async Task Withdrawal_after_upload_commits_and_invalidates_the_group()
    {
        var f = new CheckWriteFixture("SUBMITTHENWITHDRAW"); await using var u = new Upload(f); await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var withdraw = await f.Repository().ExecuteAsync(f.Actor, f.Withdraw(await f.ETag(), Guid.NewGuid()));
        var submission = await f.Submission();
        Assert.Equal(Application.Persistence.PreUploadCheckWriteStatus.Committed, withdraw.Status);
        Assert.Equal("1|2|1", submission);
    }

    // WI-11-A01: a second-file storage failure never yields a valid signature; the attempt and failed file are traceable.
    [Fact]
    public async Task Second_file_storage_failure_records_attempt_without_any_submission()
    {
        var f = new CheckWriteFixture("SUBMITFILEFAIL"); await using var u = new Upload(f, failSecondSave: true);
        var (status, json) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var group = await u.Group(); var attempts = await f.Attempts(); var failure = await u.LastObservation();
        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("SIGNATURE_FILES_UNAVAILABLE", Reason(json));
        Assert.Equal("0|", group.Log);
        Assert.Equal("1|N||1", group.Signature);
        Assert.Equal(1, attempts);
        Assert.Equal("Unavailable|second", failure);
    }

    [Fact]
    public async Task Retry_after_second_file_failure_commits_exactly_one_group()
    {
        var f = new CheckWriteFixture("SUBMITFILERETRY"); var root = Directory.CreateTempSubdirectory("wi06-signatures-"); var id = Guid.NewGuid();
        await using (var failing = new Upload(f, failSecondSave: true, root: root)) await failing.Post(await failing.SummaryEtag(), id);
        await using var u = new Upload(f, root: root, ownRoot: true);
        var (status, _) = await u.Post(await u.SummaryEtag(), id);
        var group = await u.Group(); var attempts = await f.Attempts();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("1|1", group.Log);
        Assert.Equal("2|SignatureFile|Y", group.Files);
        Assert.Equal(1, attempts);
    }

    private sealed record GroupFacts(string Signature, string Log, string Files);

    private sealed class UnavailableDeleter : Application.Persistence.ISignatureFileContentDeleter
    {
        public Task DeleteAsync(Application.Persistence.StoredSignatureFile expected, CancellationToken cancellationToken)
            => throw new IOException("Synthetic signature content store outage.");
    }

    // Signature history on the legacy tables: SIGNATURE_LOG + attempt manifest + SYS_B_FILE members and tombstones.
    // The checkpoint keeps its upper bound: a submission committed while paging is not mixed into the walk.
    [Fact]
    public async Task History_pages_oldest_first_on_a_stable_checkpoint_and_marks_only_the_current_group()
    {
        var f = new CheckWriteFixture("HISTPAGE"); await using var u = new Upload(f); var etag = await u.SummaryEtag();
        var (_, first) = await u.Post(etag, Guid.NewGuid()); var (_, second) = await u.Post(etag, Guid.NewGuid());
        var (_, third) = await u.Post(etag, Guid.NewGuid());
        var (status, page1) = await u.Get(f.SchoolName + "/signatureSubmissions?pageSize=1");
        await u.Post(etag, Guid.NewGuid());
        var (status2, page2) = await u.Get(f.SchoolName + "/signatureSubmissions?pageSize=1&pageToken="
            + Uri.EscapeDataString(page1.GetProperty("nextPageToken").GetString()!));
        var (status3, page3) = await u.Get(f.SchoolName + "/signatureSubmissions?pageSize=1&pageToken="
            + Uri.EscapeDataString(page2.GetProperty("nextPageToken").GetString()!));
        var (_, all) = await u.Get(f.SchoolName + "/signatureSubmissions?pageSize=10");
        var walked = new[] { page1, page2, page3 }.Select(x => x.GetProperty("signatureSubmissions")[0]).ToArray();
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (status, status2, status3));
        Assert.Equal(new[] { first, second, third }.Select(x => x.GetProperty("name").GetString()),
            walked.Select(x => x.GetProperty("name").GetString()));
        Assert.Equal(new[] { false, false, false }, walked.Select(x => x.GetProperty("isCurrentPointer").GetBoolean()));
        Assert.Equal(etag, walked[2].GetProperty("summaryEtag").GetString());
        Assert.Equal("", page3.GetProperty("nextPageToken").GetString());
        Assert.Equal(4, all.GetProperty("signatureSubmissions").GetArrayLength());
        Assert.True(all.GetProperty("signatureSubmissions")[3].GetProperty("isCurrentPointer").GetBoolean());
    }

    // Prototype parity: deleted content is never served even while its clean-up is still pending.
    [Fact]
    public async Task History_never_serves_deleted_content_while_clean_up_is_pending()
    {
        var f = new CheckWriteFixture("HISTPENDING"); await using var u = new Upload(f, failDelete: true);
        var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var (deleted, _) = await u.Delete(group, 0, Guid.NewGuid());
        var (status, list) = await u.Get(f.SchoolName + "/signatureSubmissions?pageSize=10");
        var gone = await u.Download(group, 0); var kept = await u.Download(group, 1); var blob = u.BlobExists(group, 0);
        var listed = list.GetProperty("signatureSubmissions")[0].GetProperty("files")[0];
        Assert.Equal((HttpStatusCode.Accepted, HttpStatusCode.OK), (deleted, status));
        Assert.True(blob);
        Assert.True(listed.GetProperty("deleted").GetBoolean());
        Assert.Equal(group.GetProperty("files")[0].GetProperty("sha256").GetString(), listed.GetProperty("sha256").GetString());
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.OK), (gone.Status, kept.Status));
    }

    // The attempt manifest itself cannot be altered from the product account (append-only grants, see the upload
    // journal tests), so only stored content corruption is reachable here.
    [Fact]
    public async Task History_rejects_a_corrupt_blob_without_serving_bytes()
    {
        var f = new CheckWriteFixture("HISTCORRUPT"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        await System.IO.File.WriteAllBytesAsync(Path.Combine(u.Root.FullName,
            group.GetProperty("files")[0].GetProperty("attachmentId").GetString() + ".blob"), [9, 9]);
        var (blob, blobJson) = await u.Get(group.GetProperty("name").GetString()! + "/attachments/"
            + group.GetProperty("files")[0].GetProperty("attachmentId").GetString());
        var (other, _) = await u.Download(group, 1);
        Assert.Equal(HttpStatusCode.InternalServerError, blob);
        Assert.Equal("SIGNATURE_FILES_INVALID", Reason(blobJson));
        Assert.Equal(HttpStatusCode.OK, other);
    }

    // A deletion can commit while bytes are being read; the reader rechecks and discards them.
    [Fact]
    public async Task History_discards_bytes_when_a_deletion_commits_during_the_file_read()
    {
        var f = new CheckWriteFixture("HISTRACE"); await using var u = new Upload(f, failDelete: true);
        var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var gate = new ReadGate(new LocalSignatureFileStore(u.Root.FullName));
        var name = group.GetProperty("name").GetString()!.Split("/signatureSubmissions/");
        var reading = new LegacyConsolidatedSignatureSubmissionHistoryRepository(f.Database, gate, TimeSpan.FromSeconds(10))
            .ReadAttachmentAsync(name[0], Guid.ParseExact(name[1], "N"),
                Guid.ParseExact(group.GetProperty("files")[0].GetProperty("attachmentId").GetString()!, "N"));
        HttpStatusCode deleted;
        try { await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10)); (deleted, _) = await u.Delete(group, 0, Guid.NewGuid()); }
        finally { gate.Release.TrySetResult(); }
        var result = await reading;
        Assert.Equal(HttpStatusCode.Accepted, deleted);
        Assert.Equal(Application.Persistence.SignatureAttachmentContentStatus.Deleted, result.Status);
        Assert.Null(result.Content);
    }

    private sealed class ReadGate(Application.Persistence.ISignatureFileStore inner) : Application.Persistence.ISignatureFileStore
    {
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task<Application.Persistence.StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct)
            => inner.SaveAsync(id, bytes, ct);
        public async Task<byte[]?> ReadAsync(Application.Persistence.StoredSignatureFile expected, CancellationToken ct)
        { Entered.TrySetResult(); await Release.Task.WaitAsync(ct); return await inner.ReadAsync(expected, ct); }
    }

    [Fact]
    public async Task History_reports_a_deleted_file_and_serves_only_the_remaining_content()
    {
        var f = new CheckWriteFixture("HISTDELETED"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        await u.Delete(group, 0, Guid.NewGuid());
        var (status, detail) = await u.Get(group.GetProperty("name").GetString()!);
        var gone = await u.Download(group, 0); var kept = await u.Download(group, 1);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.False(detail.GetProperty("isCurrentPointer").GetBoolean());
        Assert.Equal((true, false), (detail.GetProperty("files")[0].GetProperty("deleted").GetBoolean(),
            detail.GetProperty("files")[1].GetProperty("deleted").GetBoolean()));
        Assert.Equal(HttpStatusCode.NotFound, gone.Status);
        Assert.Equal((HttpStatusCode.OK, "%PDF-1.4 second"), (kept.Status, System.Text.Encoding.UTF8.GetString(kept.Content)));
    }

    [Fact]
    public async Task History_fails_closed_when_a_file_row_disagrees_with_the_manifest()
    {
        var f = new CheckWriteFixture("HISTTAMPER"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        await u.Execute("""
            UPDATE TOP (1) x SET CONTENT_SHA256=0x00 FROM dbo.SYS_B_FILE x
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s ON s.CURRENT_SUBMISSION_KEY=x.SIGNATURE_SUBMISSION_KEY
            WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school
            """);
        var (status, json) = await u.Get(group.GetProperty("name").GetString()!);
        var (download, _) = await u.Download(group, 1);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("SIGNATURE_DATA_UNAVAILABLE", Reason(json));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, download);
    }

    [Fact]
    public async Task Current_period_have_file_without_a_managed_submission_is_an_anomaly()
    {
        var f = new CheckWriteFixture("HISTUNMANAGED"); await using var u = new Upload(f);
        await u.Execute("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE SET HAVE_FILE=N'Y' WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'");
        var (status, json) = await u.Get(f.SchoolName + "/signatureSubmissions");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("SIGNATURE_DATA_UNAVAILABLE", Reason(json));
    }

    // Single attachment deletion (ruling: content removed, summary and deletion record kept, signature invalid at once).
    [Fact]
    public async Task Deleting_one_file_removes_content_keeps_tombstone_and_leaves_group_incomplete()
    {
        var f = new CheckWriteFixture("DELDONE"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var (status, json) = await u.Delete(group, 0, Guid.NewGuid());
        var deletions = await u.Deletions(group); var facts = await u.Group(); var blob = u.BlobExists(group, 0);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("1|1|1", deletions);
        Assert.False(blob);
        Assert.Equal("2|Y|current|1", facts.Signature);
        Assert.NotEqual(JsonValueKind.Undefined, json.ValueKind);
    }

    [Fact]
    public async Task Same_deletion_request_replays_without_another_tombstone()
    {
        var f = new CheckWriteFixture("DELREPLAY"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid()); var id = Guid.NewGuid();
        await u.Delete(group, 0, id);
        var (status, _) = await u.Delete(group, 0, id);
        var deletions = await u.Deletions(group);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("1|1|1", deletions);
    }

    [Fact]
    public async Task Deleting_the_last_file_clears_have_file_like_the_old_system()
    {
        var f = new CheckWriteFixture("DELLAST"); await using var u = new Upload(f); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        await u.Delete(group, 0, Guid.NewGuid());
        var (status, _) = await u.Delete(group, 1, Guid.NewGuid());
        var deletions = await u.Deletions(group); var facts = await u.Group();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("0|2|2", deletions);
        Assert.Equal("3|N|current|1", facts.Signature);
    }

    [Fact]
    public async Task Superseded_group_files_cannot_be_deleted()
    {
        var f = new CheckWriteFixture("DELNOTCURRENT"); await using var u = new Upload(f); var etag = await u.SummaryEtag();
        var (_, first) = await u.Post(etag, Guid.NewGuid()); await u.Post(etag, Guid.NewGuid());
        var (status, json) = await u.Delete(first, 0, Guid.NewGuid());
        var deletions = await u.Deletions(first); var blob = u.BlobExists(first, 0);
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("SIGNATURE_ATTACHMENT_NOT_CURRENT", Reason(json));
        Assert.Equal("2|0|0", deletions);
        Assert.True(blob);
    }

    [Fact]
    public async Task Content_store_outage_keeps_invalidation_and_a_pending_tombstone()
    {
        var f = new CheckWriteFixture("DELCLEANUP"); await using var u = new Upload(f, failDelete: true); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var (status, _) = await u.Delete(group, 0, Guid.NewGuid());
        var deletions = await u.Deletions(group); var blob = u.BlobExists(group, 0);
        Assert.Equal(HttpStatusCode.Accepted, status);
        Assert.Equal("1|1|0", deletions);
        Assert.True(blob);
    }

    [Fact]
    public async Task Pending_clean_up_is_completed_by_reconciliation()
    {
        var f = new CheckWriteFixture("DELRECONCILE"); await using var u = new Upload(f, failDelete: true); var (_, group) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        await u.Delete(group, 0, Guid.NewGuid());
        var completed = await new LegacyConsolidatedSignatureAttachmentDeletionRepository(f.Database,
            new(new Application.Authorization.UnconfiguredAccessGrantSource()), new LocalSignatureFileStore(u.Root.FullName), TimeSpan.FromSeconds(10))
            .ReconcilePendingAsync(100);
        var deletions = await u.Deletions(group); var blob = u.BlobExists(group, 0);
        Assert.True(completed >= 1);
        Assert.Equal("1|1|1", deletions);
        Assert.False(blob);
    }

    [Fact]
    public async Task Re_upload_after_deletion_needs_no_unlock_and_restores_a_complete_current_group()
    {
        var f = new CheckWriteFixture("DELREUPLOAD"); await using var u = new Upload(f); var etag = await u.SummaryEtag();
        var (_, first) = await u.Post(etag, Guid.NewGuid()); await u.Delete(first, 0, Guid.NewGuid());
        var (status, second) = await u.Post(await u.SummaryEtag(), Guid.NewGuid());
        var deletions = await u.Deletions(second); var facts = await u.Group();
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("2|0|0", deletions);
        Assert.Equal("3|Y|current|1", facts.Signature);
    }

    // Fails only the second save of an upload run, leaving the first file stored.
    private sealed class FailingSecondSave(LocalSignatureFileStore inner) : Application.Persistence.ISignatureFileStore
    {
        private int saves;
        public Task<Application.Persistence.StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
            => Interlocked.Increment(ref saves) == 2 ? throw new IOException("Synthetic second file storage failure.")
                : inner.SaveAsync(id, content, cancellationToken);
        public Task<byte[]?> ReadAsync(Application.Persistence.StoredSignatureFile expected, CancellationToken cancellationToken)
            => inner.ReadAsync(expected, cancellationToken);
    }

    private sealed class Upload : IAsyncDisposable
    {
        private readonly CheckWriteFixture f;
        private readonly DirectoryInfo root;
        private readonly bool ownsRoot;
        private readonly bool failSecondSave;
        private readonly Host host;
        private readonly Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> app;
        private readonly HttpClient client;

        private readonly bool failDelete;
        public DirectoryInfo Root => root;

        public Upload(CheckWriteFixture fixture, bool failSecondSave = false, DirectoryInfo? root = null, bool ownRoot = false, bool failDelete = false)
        {
            f = fixture; this.failSecondSave = failSecondSave; this.failDelete = failDelete;
            ownsRoot = root is null || ownRoot; this.root = root ?? Directory.CreateTempSubdirectory("wi06-signatures-");
            host = new Host(new Grants(f.ConfigName), new LegacyConsolidatedReportConfigRepository(f.Database, TimeSpan.FromMinutes(5)), f.User, configured: true);
            app = host.WithWebHostBuilder(Configure);
            client = app.CreateClient(); client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        }

        private void Configure(IWebHostBuilder builder)
        {
            f.Configure(builder);
            builder.ConfigureAppConfiguration(Settings);
            if (failSecondSave) builder.ConfigureServices(FailSecondSave);
            if (failDelete) builder.ConfigureServices(FailDelete);
        }
        private void FailDelete(Microsoft.Extensions.DependencyInjection.IServiceCollection services)
        {
            Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions.RemoveAll<Application.Persistence.ISignatureFileContentDeleter>(services);
            Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<Application.Persistence.ISignatureFileContentDeleter>(
                services, new UnavailableDeleter());
        }

        public async Task<(HttpStatusCode Status, JsonElement Json)> Delete(JsonElement submission, int file, Guid requestId)
        {
            var name = submission.GetProperty("name").GetString()!;
            var attachment = submission.GetProperty("files")[file].GetProperty("attachmentId").GetString();
            using var response = await client.DeleteAsync("/v1/" + name + "/attachments/" + attachment + "?requestId=" + requestId);
            var text = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(text.Length == 0 ? "{}" : text);
            return (response.StatusCode, json.RootElement.Clone());
        }

        public bool BlobExists(JsonElement submission, int file)
            => System.IO.File.Exists(Path.Combine(root.FullName, submission.GetProperty("files")[file].GetProperty("attachmentId").GetString() + ".blob"));

        // "<active members>|<tombstones>|<cleaned tombstones>" for a submission group.
        public async Task<string> Deletions(JsonElement submission)
        {
            var id = Guid.ParseExact(submission.GetProperty("name").GetString()!.Split('/')[^1], "N");
            await using var c = await f.Database.OpenAsync();
            using var command = new SqlCommand("""
                SELECT CONCAT((SELECT COUNT(*) FROM dbo.SYS_B_FILE WHERE SIGNATURE_SUBMISSION_KEY=@id AND ACTIVE='Y'),'|',
                    (SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG WHERE SIGNATURE_SUBMISSION_KEY=@id AND DELETION_KEY IS NOT NULL),'|',
                    (SELECT COUNT(*) FROM dbo.SYS_B_FILE_LOG WHERE SIGNATURE_SUBMISSION_KEY=@id AND DELETION_KEY IS NOT NULL
                        AND CONTENT_DELETED_AT_UTC IS NOT NULL AND CONTENT_STORAGE_KEY IS NULL))
                """, c);
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
            return (string)(await command.ExecuteScalarAsync())!;
        }
        private void FailSecondSave(Microsoft.Extensions.DependencyInjection.IServiceCollection services)
        {
            Microsoft.Extensions.DependencyInjection.Extensions.ServiceCollectionDescriptorExtensions.RemoveAll<Application.Persistence.ISignatureFileStore>(services);
            Microsoft.Extensions.DependencyInjection.ServiceCollectionServiceExtensions.AddSingleton<Application.Persistence.ISignatureFileStore>(
                services, new FailingSecondSave(new LocalSignatureFileStore(root.FullName)));
        }

        // "<outcome>|<first|second>" of the latest storage observation, relative to the attempt's file order.
        public async Task<string> LastObservation()
        {
            await using var c = await f.Database.OpenAsync();
            using var command = new SqlCommand("""
                SELECT TOP(1) JSON_VALUE(l.REASON_JSON,'$.outcome'),
                    CASE WHEN JSON_VALUE(l.REASON_JSON,'$.failedFileId')=JSON_VALUE(a.MANIFEST_JSON,'$.files[1].id') THEN 'second'
                         WHEN JSON_VALUE(l.REASON_JSON,'$.failedFileId')=JSON_VALUE(a.MANIFEST_JSON,'$.files[0].id') THEN 'first' END
                FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG l
                JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT a ON a.ATTEMPT_KEY=l.ATTEMPT_KEY
                WHERE a.PERIOD_KEY=@period AND a.UNIVERSITY_KEY=@school ORDER BY l.RPT_SEQ DESC
                """, c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = f.Period;
            command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = f.School;
            await using var r = await command.ExecuteReaderAsync();
            return await r.ReadAsync() ? r.GetString(0) + "|" + (r.IsDBNull(1) ? "" : r.GetString(1)) : "";
        }
        private void Settings(WebHostBuilderContext context, IConfigurationBuilder config)
            => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = "IsolatedLocal", ["VerificationSignatures:RootPath"] = root.FullName,
                ["VerificationSignatures:DependencyTimeoutSeconds"] = "10",
                ["VerificationLists:Mode"] = "Enabled", ["VerificationLists:DefaultPageSize"] = "1",
                ["VerificationLists:MaximumPageSize"] = "10", ["VerificationLists:TokenLifetimeSeconds"] = "300",
                ["VerificationLists:TokenKeyBase64"] = Convert.ToBase64String(new byte[32])
            });

        public async Task<(HttpStatusCode Status, JsonElement Json)> Get(string path)
        {
            using var response = await client.GetAsync("/v1/" + path);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return (response.StatusCode, json.RootElement.Clone());
        }

        public async Task<(HttpStatusCode Status, byte[] Content)> Download(JsonElement submission, int file)
        {
            var name = submission.GetProperty("name").GetString()!;
            var attachment = submission.GetProperty("files")[file].GetProperty("attachmentId").GetString();
            using var response = await client.GetAsync("/v1/" + name + "/attachments/" + attachment);
            return (response.StatusCode, await response.Content.ReadAsByteArrayAsync());
        }

        public async Task Execute(string sql)
        {
            await using var c = await f.Database.OpenAsync();
            using var command = new SqlCommand(sql, c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = f.Period;
            command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = f.School;
            await command.ExecuteNonQueryAsync();
        }

        public async Task<string> SummaryEtag()
        {
            using var response = await client.GetAsync("/v1/" + f.SchoolName + "/summary");
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("etag").GetString()!;
        }

        public async Task<(HttpStatusCode Status, JsonElement Json)> Post(string summaryEtag, Guid requestId, string name = "核章.pdf")
        {
            var body = new
            {
                signatureRequirementRevision = "1", summaryEtag,
                files = new[] { new { displayName = name, contentType = "application/pdf", content = Convert.ToBase64String("%PDF-1.4 fixture"u8.ToArray()) },
                                new { displayName = "附件二.pdf", contentType = "application/pdf", content = Convert.ToBase64String("%PDF-1.4 second"u8.ToArray()) } }
            };
            using var response = await client.PostAsJsonAsync("/v1/" + f.SchoolName + "/signatureSubmissions?requestId=" + requestId, body);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return (response.StatusCode, json.RootElement.Clone());
        }

        // Signature: "<serial>|<HAVE_FILE>|current|<requirement>"; Log: "<submissions>|<signed revisions>";
        // Files: "<rows>|<FILE_ID suffix>|<ACTIVE>" for the current group.
        public async Task<GroupFacts> Group()
        {
            await using var c = await f.Database.OpenAsync();
            using var command = new SqlCommand("""
                SELECT CONCAT(s.AUDIT_SIGNATURE_SERIAL_KEY,'|',s.HAVE_FILE,'|',CASE WHEN s.CURRENT_SUBMISSION_KEY IS NOT NULL THEN 'current' END,'|',s.REQUIREMENT_REVISION),
                    (SELECT CONCAT(COUNT(*),'|',STRING_AGG(CONVERT(varchar(20),g.REQUIREMENT_REVISION),','))
                     FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG g WHERE g.PERIOD_KEY=s.PERIOD_KEY AND g.UNIVERSITY_KEY=s.UNIVERSITY_KEY
                        AND g.SIGNATURE_ATTEMPT_KEY IS NOT NULL),
                    (SELECT CONCAT(COUNT(*),'|',MAX(SUBSTRING(x.FILE_ID,CHARINDEX('-',x.FILE_ID)+1,50)),'|',MAX(x.ACTIVE))
                     FROM dbo.SYS_B_FILE x WHERE x.SIGNATURE_SUBMISSION_KEY=s.CURRENT_SUBMISSION_KEY AND x.DATA_KEY=s.AUDIT_SIGNATURE_KEY)
                FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s
                WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school AND s.SECTION=N'First'
                """, c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = f.Period;
            command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = f.School;
            await using var r = await command.ExecuteReaderAsync();
            await r.ReadAsync();
            return new(r.GetString(0), r.GetString(1), r.GetString(2));
        }

        public async ValueTask DisposeAsync()
        {
            client.Dispose(); await app.DisposeAsync(); await host.DisposeAsync();
            if (ownsRoot) root.Delete(true);
        }
    }
}
