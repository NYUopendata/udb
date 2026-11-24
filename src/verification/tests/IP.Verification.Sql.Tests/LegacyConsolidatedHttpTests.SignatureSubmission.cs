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
        var (status, json) = await u.Post(await u.SummaryEtag(), Guid.NewGuid(), name: "核章🧪.pdf");
        var group = await u.Group();
        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal("REQUEST_INVALID", Reason(json));
        Assert.Equal("0|", group.Log);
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

        public Upload(CheckWriteFixture fixture, bool failSecondSave = false, DirectoryInfo? root = null, bool ownRoot = false)
        {
            f = fixture; this.failSecondSave = failSecondSave;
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
                ["VerificationSignatures:DependencyTimeoutSeconds"] = "10"
            });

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
