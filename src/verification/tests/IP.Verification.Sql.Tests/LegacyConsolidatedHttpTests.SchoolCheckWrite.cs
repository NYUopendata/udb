using System.Data;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Sql.Tests;

// School check Respond/Withdraw on the legacy tables (WI-06-A01/A02). Every scenario owns its own
// period, report and school seeded by the guarded runner; each test performs one action.
public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Respond_adds_legacy_result_history_and_requirement_in_one_transaction()
    {
        var f = new CheckWriteFixture("RESPOND"); var etag = await f.ETag();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Respond(etag, "第一次回覆", Guid.NewGuid()));
        var facts = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.Committed, result.Status);
        Assert.Equal("COMPLETED|1|" + facts.ResultKey, facts.Check);
        Assert.Equal($"{facts.ResultKey}|1|已檢核|第一次回覆|Y|{f.User}|7", facts.Results);
        Assert.Equal($"Add|RESPONDED|1|1|Y|{etag[1..^1]}|{facts.Version}|2|{f.Actor.Issuer}", facts.History);
        Assert.Equal("2|1", facts.Requirement);
        Assert.Equal("\"" + facts.Version + "\"", result.Receipt!.Resource.ETag);
    }

    [Fact]
    public async Task Same_request_replays_original_receipt_without_new_legacy_rows()
    {
        var f = new CheckWriteFixture("REPLAY"); var request = f.Respond(await f.ETag(), "原回覆", Guid.NewGuid());
        var first = await f.Repository().ExecuteAsync(f.Actor, request); var before = await f.Facts();
        var replay = await f.Repository().ExecuteAsync(f.Actor, request);
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.Replayed, replay.Status);
        Assert.Equal(JsonSerializer.Serialize(first.Receipt), JsonSerializer.Serialize(replay.Receipt));
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Same_request_id_with_changed_comment_is_rejected_without_writes()
    {
        var f = new CheckWriteFixture("REUSED"); var etag = await f.ETag(); var id = Guid.NewGuid();
        await f.Repository().ExecuteAsync(f.Actor, f.Respond(etag, "原回覆", id)); var before = await f.Facts();
        var reused = await f.Repository().ExecuteAsync(f.Actor, f.Respond(etag, "改過的回覆", id));
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.RequestIdReused, reused.Status);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Stale_etag_after_committed_response_is_version_conflict_and_keeps_first_result()
    {
        var f = new CheckWriteFixture("CONFLICT"); var old = await f.ETag();
        await f.Repository().ExecuteAsync(f.Actor, f.Respond(old, "先提交的回覆", Guid.NewGuid())); var before = await f.Facts();
        var late = await f.Repository().ExecuteAsync(f.Actor, f.Respond(old, "較晚的回覆", Guid.NewGuid()));
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.VersionConflict, late.Status);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task History_write_failure_rolls_back_result_check_requirement_and_sequence()
    {
        var f = new CheckWriteFixture("FAULT"); var before = await f.Facts(); var sequence = await f.Sequence();
        var error = await Record.ExceptionAsync(() => f.Repository().ExecuteAsync(f.Actor, f.Respond(before.Version, "故障", Guid.NewGuid(), quoted: false)));
        var after = await f.Facts(); var sequenceAfter = await f.Sequence();
        Assert.Equal(51063, Assert.IsType<SqlException>(error).Number);
        Assert.Equal(before, after);
        Assert.Equal(sequence, sequenceAfter);
    }

    [Fact]
    public async Task Retry_after_history_failure_commits_exactly_once()
    {
        var f = new CheckWriteFixture("FAULTRETRY"); var request = f.Respond(await f.ETag(), "重試", Guid.NewGuid());
        var fault = await Record.ExceptionAsync(() => f.Repository().ExecuteAsync(f.Actor, request)); await f.Disarm();
        var retry = await f.Repository().ExecuteAsync(f.Actor, request);
        var facts = await f.Facts();
        Assert.IsType<SqlException>(fault);
        Assert.Equal(PreUploadCheckWriteStatus.Committed, retry.Status);
        Assert.Equal($"{facts.ResultKey}|1|已檢核|重試|Y|{f.User}|7", facts.Results);
        Assert.Equal("2|1", facts.Requirement);
        Assert.StartsWith("Add|RESPONDED|1|1|Y|", facts.History);
    }

    [Fact]
    public async Task Concurrent_identical_requests_commit_once_and_replay_once()
    {
        var f = new CheckWriteFixture("RACE"); var request = f.Respond(await f.ETag(), "並行", Guid.NewGuid());
        var results = await Task.WhenAll(f.Repository().ExecuteAsync(f.Actor, request), f.Repository().ExecuteAsync(f.Actor, request));
        var facts = await f.Facts();
        Assert.Equal(new[] { PreUploadCheckWriteStatus.Committed, PreUploadCheckWriteStatus.Replayed }, results.Select(x => x.Status).Order());
        Assert.Equal($"{facts.ResultKey}|1|已檢核|並行|Y|{f.User}|7", facts.Results);
        Assert.Equal("2|1", facts.Requirement);
    }

    [Fact]
    public async Task Withdraw_deactivates_result_with_serial_and_records_delete_history()
    {
        var f = new CheckWriteFixture("WITHDRAW"); var etag = await f.ETag();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Withdraw(etag, Guid.NewGuid()));
        var facts = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.Committed, result.Status);
        Assert.Equal("PENDING|1|", facts.Check);
        Assert.Equal($"{f.Form}|2|Correct|fixture|N|{f.User}|7", facts.Results);
        Assert.Equal($"Delete|WITHDRAWN|1|2|N|{etag[1..^1]}|{facts.Version}|2|{f.Actor.Issuer}", facts.History);
        Assert.Equal("2|1", facts.Requirement);
    }

    [Fact]
    public async Task Signed_school_edit_invalidates_managed_submission_and_keeps_its_history()
    {
        var f = new CheckWriteFixture("SIGNEDMANAGED"); var etag = await f.ETag();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Respond(etag, "修改已核章的檢核", Guid.NewGuid()));
        var facts = await f.Facts(); var submission = await f.Submission();
        Assert.Equal(PreUploadCheckWriteStatus.Committed, result.Status);
        Assert.Equal("2|1", facts.Requirement);
        // The submission signed revision 1 and is kept; the school now requires revision 2, so it is no longer current.
        Assert.Equal("1|2|1", submission);
    }

    [Fact]
    public async Task Dangling_submission_pointer_fails_closed_without_writes()
    {
        var f = new CheckWriteFixture("SIGNEDDANGLING"); var before = await f.Facts();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Respond(before.Version, "指向不存在的核章", Guid.NewGuid(), quoted: false));
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.DataUnavailable, result.Status);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Old_system_signature_in_current_period_is_data_anomaly_and_fails_closed()
    {
        var f = new CheckWriteFixture("SIGNED"); var before = await f.Facts();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Respond(before.Version, "已核章學校", Guid.NewGuid(), quoted: false));
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.DataUnavailable, result.Status);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Comment_exceeding_legacy_utf16_width_is_rejected_not_truncated()
    {
        var f = new CheckWriteFixture("CAPACITY"); var before = await f.Facts();
        var result = await f.Repository().ExecuteAsync(f.Actor, f.Respond(before.Version, string.Concat(Enumerable.Repeat("𠮷", 200)), null, quoted: false));
        var after = await f.Facts();
        Assert.Equal(PreUploadCheckWriteStatus.InvalidRequest, result.Status);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Http_respond_uses_configured_legacy_repository()
    {
        var f = new CheckWriteFixture("HTTP"); var etag = await f.ETag();
        await using var host = new Host(new Grants(f.ConfigName), new LegacyConsolidatedReportConfigRepository(f.Database, TimeSpan.FromMinutes(5)), f.User, configured: true);
        await using var app = host.WithWebHostBuilder(f.Configure);
        using var client = app.CreateClient(); client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PostAsJsonAsync("/v1/" + f.Name + ":respond", new { etag, dataRevision = "data-v1", comment = "HTTP回覆", requestId = Guid.NewGuid() });
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var facts = await f.Facts();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("COMPLETED", json.RootElement.GetProperty("state").GetString());
        Assert.Equal("\"" + facts.Version + "\"", json.RootElement.GetProperty("etag").GetString());
        Assert.Equal($"{facts.ResultKey}|1|已檢核|HTTP回覆|Y|{f.User}|7", facts.Results);
    }

    [Fact]
    public async Task Http_stale_etag_returns_conflict_without_overwriting()
    {
        var f = new CheckWriteFixture("HTTPCONFLICT"); var old = await f.ETag();
        await f.Repository().ExecuteAsync(f.Actor with { Issuer = "https://identity.example.invalid", Subject = HostSubject },
            f.Respond(old, "先提交", Guid.NewGuid())); var before = await f.Facts();
        await using var host = new Host(new Grants(f.ConfigName), new LegacyConsolidatedReportConfigRepository(f.Database, TimeSpan.FromMinutes(5)), f.User, configured: true);
        await using var app = host.WithWebHostBuilder(f.Configure);
        using var client = app.CreateClient(); client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.PostAsJsonAsync("/v1/" + f.Name + ":respond", new { etag = old, dataRevision = "data-v1", comment = "覆蓋嘗試" });
        var after = await f.Facts();
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(before, after);
    }

    private static readonly Guid HostSubject = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private sealed record CheckFacts(string Check, string? ResultKey, string Version, string Results, string History, string Requirement);

    private sealed class CheckWriteFixture(string scenario) : IAccessGrantSource
    {
        private readonly string period = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_PERIOD") ?? throw new InvalidOperationException("Owned fixture required.");
        private readonly string school = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_SCHOOL") ?? throw new InvalidOperationException("Owned fixture required.");
        public string Form { get; } = Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_FORM") ?? throw new InvalidOperationException("Owned fixture required.");
        public string User { get; } = Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CATALOG") ?? throw new InvalidOperationException("Catalog required.");
        public LegacyConsolidatedSqlDatabase Database { get; } = new(
            Environment.GetEnvironmentVariable("VERIFICATION_CONSOLIDATED_CONNECTION") ?? throw new InvalidOperationException("Connection required."),
            Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? throw new InvalidOperationException("Machine required."));
        public VerificationActor Actor => new("https://identity.example.invalid/wi06", Guid.Parse("33333333-3333-4333-8333-333333333333"), User);
        public string ConfigName => $"verificationPeriods/{Encode(period)}/reportConfigs/{Encode(Form)}";
        public string Period => period;
        public string School => school;
        public string SchoolName => $"verificationPeriods/{Encode(period)}/schoolVerifications/{Encode(school)}";
        public string Name => SchoolName + $"/reportChecks/{Encode(Form)}";
        public LegacyConsolidatedPreUploadCheckRepository Repository() => new(Database, TimeSpan.FromMinutes(5));
        public PreUploadCheckWrite Respond(string etag, string comment, Guid? requestId, bool quoted = true)
            => new(new(PreUploadCheckOperation.Respond, Name, quoted ? etag : "\"" + etag + "\"", "data-v1", comment), requestId);
        public PreUploadCheckWrite Withdraw(string etag, Guid? requestId) => new(new(PreUploadCheckOperation.Withdraw, Name, etag), requestId);
        public async Task<string> ETag() => "\"" + (await Facts()).Version + "\"";

        public async Task<CheckFacts> Facts()
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand("""
                SELECT CONCAT(u.CHECK_STATUS,'|',u.RESPONSE_REVISION,'|',u.CURRENT_RESULT_KEY), u.CURRENT_RESULT_KEY,
                    CONVERT(varchar(20),CAST(u.ROW_VERSION AS varbinary(8)),2),
                    (SELECT STRING_AGG(CONCAT(r.AUDIT_RESULT_KEY,'|',r.AUDIT_RESULT_SERIAL_KEY,'|',r.ERROR_ID,'|',r.COMMENT,'|',r.ACTIVE,'|',r.TRX_USER_KEY,'|',r.TRX_USER_SERIAL_KEY),';')
                     FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT r WHERE r.QA_OPENDATA_STAT_KEY=@form AND r.UNIVERSITY_KEY=@school),
                    (SELECT STRING_AGG(CONCAT(l.TRX_MODE,'|',l.EVENT_TYPE,'|',l.RESPONSE_REVISION,'|',l.AUDIT_RESULT_SERIAL_KEY,'|',l.ACTIVE,'|',
                        CONVERT(varchar(20),l.BEFORE_VERSION,2),'|',CONVERT(varchar(20),l.AFTER_VERSION,2),'|',l.REQUIREMENT_REVISION,'|',l.ACTOR_ISSUER),';')
                     FROM dbo.QA_OPENDATA_STAT_AUDIT_RESULT_LOG l WHERE l.QA_OPENDATA_STAT_KEY=@form AND l.UNIVERSITY_KEY=@school AND l.AFTER_VERSION IS NOT NULL),
                    (SELECT CONCAT(s.REQUIREMENT_REVISION,'|',s.AUDIT_SIGNATURE_SERIAL_KEY) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s
                     WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school AND s.SECTION=N'First')
                FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_UNIVERSITY u WHERE u.QA_OPENDATA_STAT_KEY=@form AND u.UNIVERSITY_KEY=@school
                """, c);
            command.Parameters.Add("@form", SqlDbType.NVarChar, 12).Value = Form;
            command.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            await using var r = await command.ExecuteReaderAsync();
            if (!await r.ReadAsync()) throw new InvalidOperationException("Fixture check row is missing.");
            var hex = r.GetString(2);
            return new(r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1), Convert.ToBase64String(Convert.FromHexString(hex)),
                r.IsDBNull(3) ? "" : r.GetString(3), r.IsDBNull(4) ? "" : Base64Versions(r.GetString(4)), r.GetString(5));
        }

        // History rows store versions as hex; compare them in the same base64 form as ETags.
        private static string Base64Versions(string rows) => string.Join(';', rows.Split(';').Select(Row));
        private static string Row(string row)
        {
            var parts = row.Split('|');
            parts[5] = Convert.ToBase64String(Convert.FromHexString(parts[5]));
            parts[6] = Convert.ToBase64String(Convert.FromHexString(parts[6]));
            return string.Join('|', parts);
        }

        // "<signed revision>|<school revision>|<submission records>" for the school's current submission pointer.
        public async Task<string> Submission()
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand("""
                SELECT CONCAT(MAX(g.REQUIREMENT_REVISION),'|',MAX(s.REQUIREMENT_REVISION),'|',COUNT(g.RPT_SEQ))
                FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE s
                LEFT JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG g ON g.SIGNATURE_SUBMISSION_KEY=s.CURRENT_SUBMISSION_KEY
                WHERE s.PERIOD_KEY=@period AND s.UNIVERSITY_KEY=@school AND s.SECTION=N'First'
                """, c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            command.Parameters.Add("@school", SqlDbType.VarChar, 12).Value = school;
            return (string)(await command.ExecuteScalarAsync())!;
        }

        public async Task<string> SignatureRow() => await Scalar("""
            SELECT CONCAT(AUDIT_SIGNATURE_SERIAL_KEY,'|',HAVE_FILE,'|',CURRENT_SUBMISSION_KEY,'|',REQUIREMENT_REVISION,'|',CONVERT(varchar(20),CAST(ROW_VERSION AS varbinary(8)),2))
            FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school AND SECTION=N'First'
            """) as string ?? "";
        public async Task<int> Attempts() => Convert.ToInt32(await Scalar(
            "SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school"));
        public async Task<int> Observations() => Convert.ToInt32(await Scalar("""
            SELECT COUNT(*) FROM dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT_LOG l
            JOIN dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT a ON a.ATTEMPT_KEY=l.ATTEMPT_KEY
            WHERE a.PERIOD_KEY=@period AND a.UNIVERSITY_KEY=@school
            """));
        // Runs a scoped statement with the product account, filtered to this fixture's school.
        public async Task ExecuteAsProduct(string statement)
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand(statement + " WHERE PERIOD_KEY=@period AND UNIVERSITY_KEY=@school", c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school;
            await command.ExecuteNonQueryAsync();
        }
        private async Task<object?> Scalar(string sql)
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand(sql, c);
            command.Parameters.Add("@period", SqlDbType.NVarChar, 12).Value = period;
            command.Parameters.Add("@school", SqlDbType.NVarChar, 50).Value = school;
            return await command.ExecuteScalarAsync();
        }

        public async Task<long> Sequence()
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'", c);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }

        public async Task Disarm()
        {
            await using var c = await Database.OpenAsync();
            using var command = new SqlCommand("UPDATE dbo.SYS_SEQ SET NOW_VALUE=0 WHERE ID=@toggle AND NOW_VALUE=1", c);
            command.Parameters.Add("@toggle", SqlDbType.VarChar, 20).Value =
                Environment.GetEnvironmentVariable("VERIFICATION_SCHOOL_" + scenario + "_TOGGLE") ?? throw new InvalidOperationException("Owned fault switch required.");
            if (await command.ExecuteNonQueryAsync() != 1) throw new InvalidOperationException("Fault switch was not armed.");
        }

        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration(ConfigureSettings);
            builder.ConfigureServices(ConfigureAccess);
        }
        private void ConfigureSettings(WebHostBuilderContext context, IConfigurationBuilder config)
            => config.AddInMemoryCollection(new Dictionary<string, string?> { ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "30" });
        private void ConfigureAccess(IServiceCollection services)
        {
            services.RemoveAll<IAccessGrantSource>();
            services.AddSingleton<IAccessGrantSource>(this);
        }
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [Encode(school)],
                [new(BusinessRole.School, VerificationOperation.RespondReportCheck, Name, true),
                 new(BusinessRole.School, VerificationOperation.ReadReportCheck, Name, true),
                 new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, SchoolName, true),
                 new(BusinessRole.School, VerificationOperation.UploadSignature, SchoolName, true),
                 new(BusinessRole.School, VerificationOperation.DeleteSignatureAttachment, SchoolName, true),
                 new(BusinessRole.School, VerificationOperation.ReadSignatureAttachment, SchoolName, true)]));
        private string Encode(string value) => new LegacyResourceIdentifier().Encode(value);
    }
}
