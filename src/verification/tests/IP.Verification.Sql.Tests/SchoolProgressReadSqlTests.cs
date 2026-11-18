using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed class SchoolProgressReadSqlTests
{
    [Theory]
    [InlineData(0, null, SchoolProgressState.NotStarted)]
    [InlineData(4, null, SchoolProgressState.InProgress)]
    [InlineData(10, null, SchoolProgressState.InProgress)]
    [InlineData(10, 11L, SchoolProgressState.Completed)]
    public async Task Sql_snapshot_and_application_project_full_school_matrix(int completed, long? submitted, SchoolProgressState expected)
    {
        await using var f = await Fixture.Create(10, completed, submitted); var before = await f.FactsText();
        var result = await f.Get(); Assert.Equal(SchoolProgressReadOutcome.Success, result.Outcome); var view = result.Resource!;
        Assert.Equal(expected, view.Progress.State); Assert.Equal(10, view.Progress.TotalCount); Assert.Equal(completed, view.Progress.CompletedCount);
        Assert.Equal(10 - completed, view.Progress.PendingCount); Assert.Equal(f.Name, view.Name); Assert.Equal(11, view.RequirementRevision);
        Assert.Equal(TimeSpan.Zero, view.SnapshotTime.Offset); Assert.NotEmpty(view.ETag); Assert.Equal(SchoolPeriodState.Open, view.PeriodState);
        Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
        Assert.Equal(f.Name, f.Verifier.Last!.SchoolName); Assert.Equal(submitted, f.Verifier.Last.SubmittedRequirementRevision);
    }

    [Fact]
    public async Task School_progress_includes_ten_checks_despite_only_three_individual_read_grants()
    {
        await using var f = await Fixture.Create(10, 9); f.Grants.OnlyThreeChecks = true;
        var result = await f.Get(); Assert.Equal(10, result.Resource!.Progress.TotalCount); Assert.Equal(9, result.Resource.Progress.CompletedCount); Assert.Equal(1, result.Resource.Progress.PendingCount);
    }
    [Fact]
    public async Task Explicit_zero_manifest_is_no_checks_without_signature_confirmation()
    {
        await using var f = await Fixture.Create(0); f.Verifier.Valid = false;
        await f.Execute("UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p");
        var result = await f.Get(); Assert.Equal(SchoolProgressState.NoChecksRequired, result.Resource!.Progress.State); Assert.False(result.Resource.Progress.RequiresSignature); Assert.Equal(0, f.Verifier.Calls);
    }

    [Theory]
    [InlineData("manifest-unknown")]
    [InlineData("partial-members")]
    [InlineData("signature-unknown")]
    [InlineData("signature-wrong-revision")]
    [InlineData("signature-future-time")]
    [InlineData("manifest-future-time")]
    [InlineData("manifest-blank-source")]
    [InlineData("signature-blank-source")]
    [InlineData("missing-first-config")]
    public async Task Incomplete_or_invalid_evidence_does_not_become_zero_or_green(string variant)
    {
        await using var f = await Fixture.Create(2, 2, 11);
        var sql = variant switch
        {
            "manifest-unknown" => "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p",
            "partial-members" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND CheckId='c2'",
            "signature-unknown" => "UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p",
            "signature-wrong-revision" => "UPDATE verification.SchoolVerification SET RequirementRevision=12 WHERE PeriodId=@p",
            "signature-future-time" => "UPDATE verification.SchoolSignatureEvidence SET VerifiedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            "manifest-future-time" => "UPDATE verification.SchoolApplicabilityRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p",
            "manifest-blank-source" => "UPDATE verification.SchoolApplicabilityRevision SET SourceRevision=NCHAR(9) WHERE PeriodId=@p",
            "signature-blank-source" => "UPDATE verification.SchoolSignatureEvidence SET SourceRevision=NCHAR(9) WHERE PeriodId=@p",
            _ => "DELETE verification.ReportConfig WHERE PeriodId=@p AND ReportId='r2'"
        };
        await f.Execute(sql); var result = await f.Get(); Assert.Equal(SchoolProgressReadOutcome.DataUnavailable, result.Outcome); Assert.Null(result.Resource);
    }

    [Fact]
    public async Task Completed_response_for_old_data_revision_requires_recheck()
    {
        await using var f = await Fixture.Create(2, 2);
        await f.Execute("UPDATE verification.ReportCheck SET DataRevision=N'new-data' WHERE PeriodId=@p AND CheckId='c1'");
        var raw = await f.Repo.ReadAsync(f.Name, default); Assert.Equal(CheckProgressState.RecheckRequired, raw!.Facts.Reports!.Single(x => x.ReportId == "r1").State);
        var result = await f.Get(); Assert.Equal(2, result.Resource!.Progress.TotalCount); Assert.Equal(1, result.Resource.Progress.CompletedCount); Assert.Equal(1, result.Resource.Progress.PendingCount);
    }
    [Fact]
    public async Task Removed_check_is_not_in_current_denominator_but_history_remains()
    {
        await using var f = await Fixture.Create(2, 2);
        await f.Execute("""
            INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',2,1,SYSUTCDATETIME(),N'fixture-set-v2');
            INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',2,'c1');
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=2 WHERE PeriodId=@p;
            """);
        var result = await f.Get(); Assert.Equal(1, result.Resource!.Progress.TotalCount); Assert.Equal(1, result.Resource.Progress.CompletedCount);
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(2, await f.Count("ReportCheck")); Assert.Equal(3, await f.Count("SchoolApplicabilityMember"));
    }
    [Fact]
    public async Task Closed_config_and_expired_period_do_not_shrink_denominator_or_complete_pending_items()
    {
        await using var f = await Fixture.Create(2, 1);
        await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p; UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        var result = await f.Get(); Assert.Equal(2, result.Resource!.Progress.TotalCount); Assert.Equal(1, result.Resource.Progress.PendingCount);
        Assert.Equal(SchoolPeriodState.Ended, result.Resource.PeriodState); Assert.Contains(SchoolProgressStatusReason.PeriodEndedIncomplete, result.Resource.StatusReasons);
    }
    [Fact]
    public async Task Same_school_in_other_period_does_not_leak_into_snapshot()
    {
        await using var f = await Fixture.Create(2, 1); await using var other = await Fixture.Create(10, 10, 11);
        var raw = await f.Repo.ReadAsync(f.Name, default); Assert.Equal(2, raw!.Facts.ExpectedReportCount); Assert.All(raw.Facts.Reports!, x => Assert.StartsWith(f.Name + "/", x.Name));
        Assert.Null(await f.Repo.ReadAsync("verificationPeriods/absent/schoolVerifications/s01", default));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Unverified_or_unconfigured_signature_source_cannot_turn_green(bool unconfigured)
    {
        await using var f = await Fixture.Create(2, 2, 11); f.Verifier.Valid = false;
        var repo = unconfigured ? new SqlSchoolProgressReadRepository(f.Db, new UnconfiguredSignatureEvidenceVerifier()) : f.Repo;
        var raw = await repo.ReadAsync(f.Name, default); Assert.Null(raw!.Facts.Signature); Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate(raw.Facts).State);
    }
    [Fact]
    public async Task External_evidence_confirmation_occurs_after_sql_locks_are_released()
    {
        await using var f = await Fixture.Create(2, 2, 11);
        f.Verifier.OnVerify = () => f.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=12 WHERE PeriodId=@p");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var raw = await f.Repo.ReadAsync(f.Name, timeout.Token); Assert.Equal(11, raw!.Facts.RequirementRevision);
        Assert.Equal(11, raw.Facts.Signature!.ObservedRequirementRevision); Assert.Equal(12L, await f.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p"));
    }
    [Fact]
    public async Task Aggregate_etag_changes_when_config_or_evidence_changes_without_school_version_change()
    {
        await using var f = await Fixture.Create(2, 1); var a = await f.Repo.ReadAsync(f.Name, default);
        await f.Execute("UPDATE verification.ReportConfig SET State='CLOSED',ClosedAtUtc=SYSUTCDATETIME() WHERE PeriodId=@p AND ReportId='r1'");
        var b = await f.Repo.ReadAsync(f.Name, default); Assert.NotEqual(a!.ETag, b!.ETag);
        await f.Execute("UPDATE verification.SchoolSignatureEvidence SET SourceRevision=N'new-source-proof' WHERE PeriodId=@p");
        var c = await f.Repo.ReadAsync(f.Name, default); Assert.NotEqual(b.ETag, c!.ETag);
    }
    [Fact]
    public async Task Concurrent_atomic_writer_and_reader_never_mix_school_response_and_signature_revisions()
    {
        await using var f = await Fixture.Create(2, 2, 11);
        await f.Execute("INSERT verification.SchoolSignatureEvidence VALUES(@p,'s01','22222222-2222-2222-2222-222222222222',12,11,N'fixture-file',SYSUTCDATETIME(),N'fixture-proof-v2')");
        var writer = Task.Run(async () =>
        {
            for (var i = 0; i < 20; i++)
            {
                await f.Execute("""
                    SET XACT_ABORT ON; BEGIN TRANSACTION;
                    SELECT RequirementRevision FROM verification.SchoolVerification WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p;
                    UPDATE verification.ReportCheck SET State=@state,CurrentResponseRevision=@response WHERE PeriodId=@p AND CheckId='c1';
                    UPDATE verification.SchoolVerification SET RequirementRevision=@rev,CurrentSignatureEvidenceId=@evidence WHERE PeriodId=@p;
                    COMMIT;
                    """, ("@state", i % 2 == 0 ? "PENDING" : "COMPLETED"), ("@response", i % 2 == 0 ? DBNull.Value : 1),
                    ("@rev", i % 2 == 0 ? 12L : 11L), ("@evidence", Guid.Parse(i % 2 == 0 ? "22222222-2222-2222-2222-222222222222" : "11111111-1111-1111-1111-111111111111")));
                await Task.Yield();
            }
        });
        try
        {
            for (var i = 0; i < 20; i++)
            {
                var raw = await f.Repo.ReadAsync(f.Name, default); var progress = SchoolProgress.Evaluate(raw!.Facts);
                Assert.NotEqual(SchoolProgressState.DataUnavailable, progress.State);
                Assert.Equal(raw.Facts.RequirementRevision == 11 ? 2 : 1, progress.CompletedCount);
                Assert.Equal(raw.Facts.RequirementRevision, raw.Facts.Signature!.ObservedRequirementRevision);
            }
        }
        finally { await writer; }
    }
    [Fact]
    public async Task Existing_response_writer_and_progress_reader_preserve_revision_consistency_and_reject_stale_signature_evidence()
    {
        await using var f = await Fixture.Create(2, 1);
        var writer = new SqlReportRepository(f.Db, TimeSpan.FromHours(1));
        var check = (await writer.ReadAsync(f.Name + "/reportChecks/c2"))!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var write = writer.PersistResponseAsync(new("fixture", Guid.Parse("11111111-1111-1111-1111-111111111111"), "fixture"),
            new(check.Name, check.ETag, check.DataRevision, "", Guid.NewGuid()), timeout.Token);
        try
        {
            for (var i = 0; i < 10; i++)
            {
                var raw = (await f.Repo.ReadAsync(f.Name, timeout.Token))!;
                Assert.Contains(raw.Facts.RequirementRevision, new long[] { 11, 12 });
                Assert.Equal(raw.Facts.RequirementRevision == 11 ? 1 : 2, raw.Facts.Reports!.Count(x => x.State == CheckProgressState.Completed));
                Assert.All(raw.Facts.Reports!, x => Assert.Equal(raw.Facts.RequirementRevision, x.RequirementRevision));
                if (raw.Facts.RequirementRevision == 12) Assert.Null(raw.Facts.Signature);
            }
        }
        finally { await write; }
        Assert.Equal(ResponseWriteStatus.Committed, (await write).Status);
        var after = (await f.Repo.ReadAsync(f.Name, timeout.Token))!;
        Assert.Equal(12, after.Facts.RequirementRevision); Assert.Null(after.Facts.Signature);
        Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate(after.Facts).State);
    }
    [Theory]
    [InlineData("verificationPeriods/p115")]
    [InlineData("verificationPeriods/p115/stages/second/internalChecks/c1")]
    [InlineData("verificationPeriods/p115/schoolVerifications/s01/reportChecks/c1")]
    public async Task Invalid_resource_is_rejected_before_opening_database(string name)
    {
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", "wrong-machine");
        await Assert.ThrowsAsync<ArgumentException>(() => new SqlSchoolProgressReadRepository(db, new UnconfiguredSignatureEvidenceVerifier()).ReadAsync(name, default));
    }
    [Fact]
    public async Task Cancellation_precedes_database_open()
    {
        var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", "wrong-machine"); using var cancel = new CancellationTokenSource(); cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SqlSchoolProgressReadRepository(db, new UnconfiguredSignatureEvidenceVerifier()).ReadAsync("verificationPeriods/p115/schoolVerifications/s01", cancel.Token));
    }

    [Theory]
    [InlineData(0, null, "NOT_STARTED")]
    [InlineData(4, null, "IN_PROGRESS")]
    [InlineData(10, null, "IN_PROGRESS")]
    [InlineData(10, 11L, "COMPLETED")]
    public async Task Product_http_reads_real_sql_school_snapshot_without_mutations(int completed, long? submitted, string progress)
    {
        await using var f = await Fixture.Create(10, completed, submitted); var before = await f.FactsText();
        await using var host = new ProgressHost(f.Grants, f.Verifier); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + f.Name);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var data = json.RootElement;
        Assert.Equal(f.Name, data.GetProperty("name").GetString()); Assert.Equal(10, data.GetProperty("totalCount").GetInt32());
        Assert.Equal(completed, data.GetProperty("completedCount").GetInt32()); Assert.Equal(progress, data.GetProperty("progressState").GetString());
        Assert.Equal("11", data.GetProperty("signatureRequirementRevision").GetString()); Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
        using var scope = host.Services.CreateScope(); Assert.IsType<SqlSchoolProgressReadRepository>(scope.ServiceProvider.GetRequiredService<ISchoolProgressReadRepository>());
    }
    [Theory]
    [InlineData(0, false, false, 200)]
    [InlineData(2, false, false, 503)]
    [InlineData(2, true, true, 503)]
    public async Task Product_http_never_treats_unknown_signature_as_valid_submission(int total, bool configureVerifier, bool removeEvidence, int status)
    {
        await using var f = await Fixture.Create(total, total, total == 0 ? null : 11);
        if (removeEvidence) await f.Execute("UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p");
        await using var host = new ProgressHost(f.Grants, configureVerifier ? f.Verifier : null); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token()); using var response = await client.GetAsync("/v1/" + f.Name);
        Assert.Equal(status, (int)response.StatusCode); using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        if (status == 200) Assert.Equal("NOT_REQUIRED", json.RootElement.GetProperty("progressState").GetString());
        else Assert.Contains(json.RootElement.GetProperty("error").GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == "SCHOOL_PROGRESS_DATA_UNAVAILABLE");
        Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Real_sql_command_timeout_becomes_unavailable_and_reader_recovers_without_writes()
    {
        await using var f = await Fixture.Create(2, 1); var before = await f.FactsText();
        var db = ShortTimeoutDatabase(); var repo = new SqlSchoolProgressReadRepository(db, f.Verifier);
        await using (var connection = await db.OpenAsync()) { using var command = connection.CreateCommand(); Assert.Equal(1, command.CommandTimeout); }
        await using (var blocker = await f.Db.OpenAsync())
        await using (var transaction = (SqlTransaction)await blocker.BeginTransactionAsync())
        {
            await HoldStage(blocker, transaction, f.Period);
            try { await Assert.ThrowsAsync<VerificationPersistenceUnavailableException>(() => repo.ReadAsync(f.Name, default)); }
            finally { await transaction.RollbackAsync(); }
        }
        var recovered = await repo.ReadAsync(f.Name, default); Assert.Equal(2, recovered!.Facts.ExpectedReportCount);
        Assert.Equal(1, SchoolProgress.Evaluate(recovered.Facts).CompletedCount); Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Product_http_timeout_releases_single_connection_pool_and_same_client_recovers()
    {
        await using var f = await Fixture.Create(2, 1); var before = await f.FactsText();
        await using var host = new ProgressHost(f.Grants, f.Verifier, shortTimeout: true); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var baseline = await client.GetAsync("/v1/" + f.Name); Assert.Equal(HttpStatusCode.OK, baseline.StatusCode);
        await using (var blocker = await f.Db.OpenAsync())
        await using (var transaction = (SqlTransaction)await blocker.BeginTransactionAsync())
        {
            await HoldStage(blocker, transaction, f.Period);
            try
            {
                for (var i = 0; i < 2; i++)
                {
                    using var failed = await client.GetAsync("/v1/" + f.Name);
                    await AssertHttpError(failed, 503, "PERSISTENCE_UNAVAILABLE");
                }
                Assert.Equal(1, f.Verifier.Calls); // Only the baseline reached the external verifier.
            }
            finally { await transaction.RollbackAsync(); }
        }
        using var response = await client.GetAsync("/v1/" + f.Name); Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); Assert.Equal(1, json.RootElement.GetProperty("completedCount").GetInt32());
        Assert.Equal(2, f.Verifier.Calls); Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Cancellation_with_blocked_sql_stays_cancellation_and_reader_can_be_reused()
    {
        await using var f = await Fixture.Create(2, 1);
        await using (var blocker = await f.Db.OpenAsync())
        await using (var transaction = (SqlTransaction)await blocker.BeginTransactionAsync())
        {
            await HoldStage(blocker, transaction, f.Period); using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));
            try { await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Repo.ReadAsync(f.Name, cancel.Token)); }
            finally { await transaction.RollbackAsync(); }
        }
        Assert.Equal(0, f.Verifier.Calls); Assert.NotNull(await f.Repo.ReadAsync(f.Name, default)); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Unexpected_external_verifier_fault_is_not_mislabeled_as_sql_unavailability()
    {
        await using var f = await Fixture.Create(2, 1); var before = await f.FactsText();
        f.Verifier.OnVerify = () => throw new InvalidOperationException("secret-sentinel external source error");
        await using var host = new ProgressHost(f.Grants, f.Verifier); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + f.Name); await AssertHttpError(response, 500, "INTERNAL_ERROR");
        Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
    }
    [Fact]
    public async Task Sql_machine_guard_failure_remains_safe_internal_error()
    {
        await using var f = await Fixture.Create(2, 1); var before = await f.FactsText();
        await using var host = new ProgressHost(f.Grants, f.Verifier, wrongMachine: true); using var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", host.Token());
        using var response = await client.GetAsync("/v1/" + f.Name); await AssertHttpError(response, 500, "INTERNAL_ERROR");
        Assert.Equal(0, f.Verifier.Calls); Assert.Equal(before, await f.FactsText()); Assert.Equal(0, await f.Audits());
    }
    private static async Task AssertHttpError(HttpResponseMessage response, int status, string reason)
    {
        Assert.Equal(status, (int)response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        var text = await response.Content.ReadAsStringAsync(); Assert.DoesNotContain("secret-sentinel", text); Assert.DoesNotContain("SqlException", text); Assert.DoesNotContain("Password", text); Assert.DoesNotContain("completedCount", text);
        using var json = JsonDocument.Parse(text); var error = json.RootElement.GetProperty("error"); Assert.Equal(status, error.GetProperty("code").GetInt32());
        Assert.Contains(error.GetProperty("details").EnumerateArray(), x => x.GetProperty("@type").GetString() == "type.googleapis.com/google.rpc.ErrorInfo" && x.GetProperty("reason").GetString() == reason);
    }
    private static async Task HoldStage(SqlConnection connection, SqlTransaction transaction, string period)
    {
        using var cmd = new SqlCommand("SELECT Stage FROM verification.VerificationStage WITH(XLOCK,HOLDLOCK) WHERE PeriodId=@p AND Stage='first'", connection, transaction);
        cmd.Parameters.AddWithValue("@p", period); Assert.Equal("first", await cmd.ExecuteScalarAsync());
    }
    private static string TimeoutConnectionString()
    {
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "")
        { CommandTimeout = 1, MaxPoolSize = 1, ConnectTimeout = 3, ApplicationName = "verification-progress-fault-test" };
        return settings.ConnectionString;
    }
    private static IsolatedSqlDatabase ShortTimeoutDatabase() => new(TimeoutConnectionString(), Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");

    private sealed class ProgressHost(Grants grants, ISignatureEvidenceVerifier? verifier, bool shortTimeout = false, bool wrongMachine = false) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048);
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "progress-sql",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = shortTimeout ? TimeoutConnectionString() : Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = wrongMachine ? "secret-sentinel-machine" : Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60"
            }));
            builder.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(grants);
                if (verifier is not null) { s.RemoveAll<ISignatureEvidenceVerifier>(); s.AddSingleton(verifier); }
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new Session());
            });
        }
        public string Token() => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "progress-sql",
            [new Claim("sub", "11111111-1111-1111-1111-111111111111"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", "http-user")],
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class Session : HttpMessageHandler
        { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
    }

    private sealed class Verifier : ISignatureEvidenceVerifier
    {
        public bool Valid = true; public int Calls; public SignatureEvidenceObservation? Last; public Func<Task>? OnVerify;
        public async Task<bool> VerifyAsync(SignatureEvidenceObservation observation, CancellationToken token)
        { token.ThrowIfCancellationRequested(); Calls++; Last = observation; if (OnVerify is not null) await OnVerify(); return Valid; }
    }
    private sealed class Grants(string name) : IAccessGrantSource
    {
        public bool OnlyThreeChecks;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s01"], [new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, name, true),
                .. Enumerable.Range(1, OnlyThreeChecks ? 3 : 0).Select(i => new ResourceGrant(BusinessRole.School, VerificationOperation.ReadReportCheck, name + "/reportChecks/c" + i, true))]));
    }
    private sealed class Fixture : IAsyncDisposable
    {
        public IsolatedSqlDatabase Db { get; } public string Period { get; } = "fixture-progress-" + Guid.NewGuid().ToString("N"); public string Name => "verificationPeriods/" + Period + "/schoolVerifications/s01";
        public Verifier Verifier { get; } = new(); public SqlSchoolProgressReadRepository Repo { get; } public Grants Grants { get; }
        private Fixture(IsolatedSqlDatabase db) { Db = db; Repo = new(db, Verifier); Grants = new(Name); }
        public static async Task<Fixture> Create(int total, int completed = 0, long? signature = null)
        {
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "", Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? ""); await new SchemaMigrator(db).ApplyAsync(); var f = new Fixture(db);
            await f.Execute("""
                INSERT verification.VerificationStage(PeriodId,Stage,OpenTimeUtc,CloseTimeUtc) VALUES(@p,'first',DATEADD(day,-1,SYSUTCDATETIME()),DATEADD(day,1,SYSUTCDATETIME()));
                INSERT verification.SchoolVerification(PeriodId,SchoolId,RequirementRevision) VALUES(@p,'s01',11);
                INSERT verification.SchoolApplicabilityRevision VALUES(@p,'s01',1,@total,SYSUTCDATETIME(),N'fixture-set-v1');
                DECLARE @i int=1; WHILE @i<=@total BEGIN
                  DECLARE @check varchar(63)=CONCAT('c',@i), @report varchar(63)=CONCAT('r',@i);
                  INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,@check,@report,'first');
                  INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s01',@check,@report,N'd1');
                  INSERT verification.SchoolApplicabilityMember VALUES(@p,'s01',1,@check);
                  IF @i<=@completed BEGIN
                    INSERT verification.CheckResponseHistory(PeriodId,SchoolId,CheckId,ResponseRevision,DataRevision,Comment,ActorIssuer,ActorSubject,LegacyUserKey)
                      VALUES(@p,'s01',@check,1,N'd1',N'fixture',N'fixture','11111111-1111-1111-1111-111111111111',N'fixture');
                    UPDATE verification.ReportCheck SET ResponseRevision=1,CurrentResponseRevision=1,State='COMPLETED' WHERE PeriodId=@p AND CheckId=@check;
                  END;
                  SET @i=@i+1;
                END;
                INSERT verification.SchoolSignatureEvidence VALUES(@p,'s01','11111111-1111-1111-1111-111111111111',11,@signature,@reference,SYSUTCDATETIME(),N'fixture-proof');
                UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=1,CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId=@p;
                """, ("@total", total), ("@completed", completed), ("@signature", signature is null ? DBNull.Value : signature.Value), ("@reference", signature is null ? DBNull.Value : "fixture-file")); return f;
        }
        public Task<SchoolProgressReadResult> Get() => new SchoolProgressReadService(new(Grants), Repo, new(TimeSpan.FromMinutes(1)), TimeProvider.System).GetAsync(new("fixture", Guid.Parse("11111111-1111-1111-1111-111111111111"), "fixture"), Name);
        public async Task<object?> Scalar(string sql) { await using var c = await Db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); return await cmd.ExecuteScalarAsync(); }
        public async Task Execute(string sql, params (string Name, object Value)[] values)
        { await using var c = await Db.OpenAsync(); using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.Parameters.AddWithValue("@p", Period); foreach (var value in values) cmd.Parameters.AddWithValue(value.Name, value.Value); await cmd.ExecuteNonQueryAsync(); }
        public async Task<int> Count(string table) => (int)(await Scalar("SELECT COUNT(*) FROM verification.[" + table + "] WHERE PeriodId=@p"))!;
        public async Task<int> Audits() => (int)(await Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%'"))!;
        public async Task<string> FactsText() => string.Join("\n", await Scalar("SELECT * FROM verification.SchoolVerification WHERE PeriodId=@p FOR JSON PATH,INCLUDE_NULL_VALUES"), await Scalar("SELECT * FROM verification.ReportCheck WHERE PeriodId=@p ORDER BY CheckId FOR JSON PATH,INCLUDE_NULL_VALUES"));
        public async ValueTask DisposeAsync() => await Execute("""
            DELETE verification.IdempotencyRecord WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            DELETE verification.AuditEvent WHERE ResourceName LIKE 'verificationPeriods/'+@p+'/%';
            UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL,CurrentSignatureEvidenceId=NULL WHERE PeriodId=@p;
            DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p; DELETE verification.SchoolApplicabilityRevision WHERE PeriodId=@p; DELETE verification.SchoolSignatureEvidence WHERE PeriodId=@p;
            UPDATE verification.ReportCheck SET CurrentResponseRevision=NULL,State='PENDING' WHERE PeriodId=@p;
            DELETE verification.CheckResponseHistory WHERE PeriodId=@p; DELETE verification.ReportCheck WHERE PeriodId=@p; DELETE verification.SchoolVerification WHERE PeriodId=@p;
            DELETE verification.ReportConfig WHERE PeriodId=@p; DELETE verification.VerificationStage WHERE PeriodId=@p;
            """);
    }
}
