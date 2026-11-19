using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Sql.Tests;

public sealed partial class InitialSchoolAssignmentSqlTests
{
    [Theory]
    [InlineData(false, 0)][InlineData(false, 1)][InlineData(false, 2)]
    [InlineData(true, 0)][InlineData(true, 1)][InlineData(true, 2)]
    public async Task Native_absence_proves_red_or_yellow_without_external_signature_observation(bool list, int completed)
    {
        await using var f = await NativeInitialized(); await CompleteNative(f, completed); var verifier = new NativeVerifier { FailIfCalled = true };
        var before = await NativeFacts(f); var raw = await NativeSnapshot(f, verifier, list);
        var result = SchoolProgress.Evaluate(raw!.Facts);
        Assert.Equal(completed == 0 ? SchoolProgressState.NotStarted : SchoolProgressState.InProgress, result.State);
        Assert.Equal(2, result.TotalCount); Assert.Equal(completed, result.CompletedCount); Assert.Equal(2 - completed, result.PendingCount);
        Assert.Equal(completed == 2 ? ProgressSignatureState.AwaitingSignature : ProgressSignatureState.AwaitingChecks, result.SignatureState);
        Assert.Equal(new SignatureProgressFact(f.SchoolName(1), completed + 1, null), raw.Facts.Signature);
        Assert.Equal(0, verifier.Calls); Assert.Equal(before, await NativeFacts(f)); Assert.Equal(0, await f.Count("SchoolSignatureEvidence"));
    }

    [Theory]
    [InlineData(null, false)][InlineData(null, true)][InlineData(true, false)][InlineData(true, true)]
    public async Task Unknown_or_submitted_history_without_current_evidence_never_implies_native_absence(bool? submitted, bool list)
    {
        await using var f = await NativeInitialized(); await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=@value WHERE PeriodId=@p", new SqlParameter("@value", (object?)submitted ?? DBNull.Value));
        var verifier = new NativeVerifier { FailIfCalled = true }; var raw = await NativeSnapshot(f, verifier, list);
        Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate(raw!.Facts).State); Assert.Null(raw.Facts.Signature); Assert.Equal(0, verifier.Calls);
    }

    [Theory]
    [InlineData(false, false)][InlineData(false, true)][InlineData(true, false)][InlineData(true, true)]
    public async Task Native_absence_conflicting_with_any_submission_history_is_not_red_yellow_or_green(bool pointer, bool list)
    {
        await using var f = await NativeInitialized(); await CompleteNative(f, 2); await NativeObservation(f, 3, pointer);
        var verifier = new NativeVerifier { Valid = true }; var before = await NativeFacts(f); var raw = await NativeSnapshot(f, verifier, list);
        Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate(raw!.Facts).State); Assert.Null(raw.Facts.Signature);
        Assert.Equal(0, verifier.Calls); Assert.Equal(before, await NativeFacts(f));
    }

    [Theory]
    [InlineData(null, null)][InlineData(null, 3L)][InlineData(true, null)][InlineData(true, 3L)]
    public async Task Legacy_or_submitted_history_still_requires_exact_external_current_evidence(bool? native, long? submitted)
    {
        await using var f = await NativeInitialized(); await CompleteNative(f, 2); await NativeObservation(f, submitted, true);
        await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=@value WHERE PeriodId=@p", new SqlParameter("@value", (object?)native ?? DBNull.Value));
        var verifier = new NativeVerifier();
        Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate((await NativeSnapshot(f, verifier, false))!.Facts).State);
        verifier.Valid = true;
        foreach (var list in new[] { false, true })
        {
            var raw = await NativeSnapshot(f, verifier, list); var result = SchoolProgress.Evaluate(raw!.Facts);
            Assert.Equal(submitted is null ? SchoolProgressState.InProgress : SchoolProgressState.Completed, result.State);
            Assert.Equal(submitted, raw.Facts.Signature!.SubmittedRequirementRevision);
        }
        Assert.Equal(3, verifier.Calls);
    }

    [Theory]
    [InlineData(null)][InlineData(false)][InlineData(true)]
    public async Task Known_empty_applicability_remains_not_required_regardless_of_native_signature_history(bool? native)
    {
        await using var f = await NativeInitialized();
        await f.Execute("UPDATE verification.SchoolVerification SET HasSubmittedSignature=@value WHERE PeriodId=@p AND SchoolId='s003'; INSERT verification.SchoolSignatureEvidence VALUES(@p,'s003',NEWID(),1,1,N'old-file',SYSUTCDATETIME(),N'old-proof')", new SqlParameter("@value", (object?)native ?? DBNull.Value));
        var verifier = new NativeVerifier { FailIfCalled = true }; var repo = new SqlSchoolProgressReadRepository(f.Db, verifier);
        var raw = await repo.ReadAsync(f.SchoolName(3), default); var result = SchoolProgress.Evaluate(raw!.Facts);
        Assert.Equal(SchoolProgressState.NoChecksRequired, result.State); Assert.False(result.RequiresSignature); Assert.Equal(0, verifier.Calls);
    }

    [Theory]
    [InlineData("unknown-set")][InlineData("partial-set")][InlineData("future-set")]
    public async Task Native_absence_does_not_replace_complete_applicability_evidence(string fault)
    {
        await using var f = await NativeInitialized(); await f.Execute(fault switch
        {
            "unknown-set" => "UPDATE verification.SchoolVerification SET CurrentApplicabilityRevision=NULL WHERE PeriodId=@p AND SchoolId='s001'",
            "partial-set" => "DELETE verification.SchoolApplicabilityMember WHERE PeriodId=@p AND SchoolId='s001' AND CheckId='r2'",
            _ => "UPDATE verification.SchoolApplicabilityRevision SET EstablishedAtUtc=DATEADD(day,1,SYSUTCDATETIME()) WHERE PeriodId=@p AND SchoolId='s001'"
        });
        foreach (var list in new[] { false, true }) Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate((await NativeSnapshot(f, new() { FailIfCalled = true }, list))!.Facts).State);
    }

    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Native_reader_waits_for_atomic_signature_fact_change_and_never_combines_old_absence_with_new_submission(bool list)
    {
        await using var f = await NativeInitialized(); await CompleteNative(f, 2); var verifier = new NativeVerifier { Valid = true };
        var before = await NativeSnapshot(f, verifier, list); Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(before!.Facts).State);
        await using var c = await f.Db.OpenAsync(); await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var cmd = new SqlCommand("""
            UPDATE verification.SchoolVerification SET HasSubmittedSignature=1 WHERE PeriodId=@p AND SchoolId='s001';
            INSERT verification.SchoolSignatureEvidence VALUES(@p,'s001','11111111-1111-1111-1111-111111111111',3,3,N'synthetic-file',SYSUTCDATETIME(),N'synthetic-proof');
            UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId=@p AND SchoolId='s001';
            """, c, t)) { cmd.Parameters.AddWithValue("@p", f.Period); await cmd.ExecuteNonQueryAsync(); }
        // This is a synthetic atomic writer, not the unfinished signature-upload workflow.
        var pending = NativeSnapshot(f, verifier, list); await Task.Delay(200); Assert.False(pending.IsCompleted); await t.CommitAsync();
        var after = await pending; Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate(after!.Facts).State);
        Assert.NotEqual(before.ETag, after.ETag); Assert.Equal(1, verifier.Calls);
    }

    [Fact]
    public async Task Product_http_initialization_response_and_withdrawal_update_get_and_list_red_yellow_states_without_fake_signature()
    {
        await using var f = await Fixture.Create(); await using var host = new NativeHost(f); using var admin = host.Client("native-admin"); using var school = host.Client("native-school");
        using (var initialized = await admin.PostAsJsonAsync("/v1/" + f.Parent + "/schoolVerifications:initialize", new { requestId = f.Request.RequestId })) Assert.Equal(HttpStatusCode.OK, initialized.StatusCode);
        var baseline = await NativeHttp(admin, f.Parent + "/schoolVerifications?pageSize=200");
        Assert.Equal(2, baseline.GetProperty("schoolVerifications").EnumerateArray().Count(x => x.GetProperty("progressState").GetString() == "NOT_STARTED"));
        Assert.Single(baseline.GetProperty("schoolVerifications").EnumerateArray(), x => x.GetProperty("progressState").GetString() == "NOT_REQUIRED");
        var other = await NativeHttp(admin, f.SchoolName(2));
        await AssertNativeProgress(admin, school, f, 0, 1);
        var checks = new List<JsonElement>();
        foreach (var check in new[] { "r1", "r2" })
        {
            var current = await NativeHttp(school, f.SchoolName(1) + "/reportChecks/" + check);
            checks.Add(await NativePost(school, current.GetProperty("name").GetString()! + ":respond", new { etag = current.GetProperty("etag").GetString(), dataRevision = current.GetProperty("dataRevision").GetString(), comment = check == "r1" ? "問題待資料單位處理" : "", requestId = Guid.NewGuid() }));
            await AssertNativeProgress(admin, school, f, checks.Count, checks.Count + 1);
        }
        for (var i = 0; i < checks.Count; i++)
        {
            var request = new { etag = checks[i].GetProperty("etag").GetString(), requestId = Guid.NewGuid() }; var path = checks[i].GetProperty("name").GetString()! + ":withdraw";
            var withdrawn = await NativePost(school, path, request); Assert.Equal(withdrawn.ToString(), (await NativePost(school, path, request)).ToString());
            await AssertNativeProgress(admin, school, f, 1 - i, 4 + i);
        }
        Assert.Equal(other.GetProperty("etag").GetString(), (await NativeHttp(admin, f.SchoolName(2))).GetProperty("etag").GetString());
        Assert.Equal(2, await f.Count("CheckResponseHistory")); Assert.Equal(0, await f.Count("SchoolSignatureEvidence")); Assert.Equal(0, host.Verifier.Calls);
        Assert.Equal(5, await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName=@parent OR ResourceName LIKE @parent+'/%'"));
        Assert.Equal(4, await f.Scalar("SELECT COUNT(*) FROM verification.AuditEvent WHERE ResourceName LIKE @parent+'/%' AND LegacyUserKey=N'native-school'"));
    }

    [Fact]
    public async Task Product_http_lists_all_150_new_schools_with_known_zero_applicability_and_no_external_signature_adapter()
    {
        await using var f = await Fixture.Create(150, 10); await using var host = new NativeHost(f); using var admin = host.Client("native-admin");
        using (var response = await admin.PostAsJsonAsync("/v1/" + f.Parent + "/schoolVerifications:initialize", new { requestId = f.Request.RequestId })) Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var before = await NativeFacts(f); var page = await NativeHttp(admin, f.Parent + "/schoolVerifications?pageSize=200");
        var rows = page.GetProperty("schoolVerifications").EnumerateArray().ToArray(); Assert.Equal(150, rows.Length); Assert.Equal("", page.GetProperty("nextPageToken").GetString());
        Assert.Equal(149, rows.Count(x => x.GetProperty("progressState").GetString() == "NOT_STARTED")); Assert.Single(rows, x => x.GetProperty("progressState").GetString() == "NOT_REQUIRED");
        Assert.All(rows, x => Assert.Equal(0, x.GetProperty("completedCount").GetInt32())); Assert.Equal(before, await NativeFacts(f)); Assert.Equal(0, host.Verifier.Calls);
    }

    private static async Task<Fixture> NativeInitialized()
    { var f = await Fixture.Create(); Assert.Equal(InitialSchoolAssignmentOutcome.Success, (await f.Service.InitializeAsync(f.Actor, f.Request)).Outcome); return f; }
    private static async Task CompleteNative(Fixture f, int count)
    {
        var actor = new VerificationActor("fixture-issuer", Guid.NewGuid(), "native-school"); var service = new ReportCheckCommandService(new(new NativeAccess(f)), new SqlPreUploadCheckRepository(f.Db, TimeSpan.FromMinutes(5)));
        for (var i = 1; i <= count; i++)
        {
            var check = (await new SqlReportCheckReadRepository(f.Db).ReadAsync(f.SchoolName(1) + "/reportChecks/r" + i, default))!.Check;
            Assert.Equal(ReportCheckCommandOutcome.Success, (await service.ExecuteAsync(actor, new(new(PreUploadCheckOperation.Respond, check.Name, check.ETag, check.DataRevision, ""), Guid.NewGuid()))).Outcome);
        }
    }
    private static Task NativeObservation(Fixture f, long? submitted, bool pointer) => f.Execute("""
        INSERT verification.SchoolSignatureEvidence VALUES(@p,'s001','11111111-1111-1111-1111-111111111111',3,@submitted,@reference,SYSUTCDATETIME(),N'fixture-proof');
        IF @pointer=1 UPDATE verification.SchoolVerification SET CurrentSignatureEvidenceId='11111111-1111-1111-1111-111111111111' WHERE PeriodId=@p AND SchoolId='s001';
        """, new SqlParameter("@submitted", (object?)submitted ?? DBNull.Value), new SqlParameter("@reference", submitted is null ? DBNull.Value : "synthetic-file"), new SqlParameter("@pointer", pointer));
    private static async Task<SchoolProgressReadSnapshot?> NativeSnapshot(Fixture f, NativeVerifier verifier, bool list)
    {
        var repo = new SqlSchoolProgressReadRepository(f.Db, verifier);
        return list ? (await repo.ReadAsync(f.Parent, [f.SchoolName(1)], default))!.Schools!.Single().Snapshot : await repo.ReadAsync(f.SchoolName(1), default);
    }
    private static async Task<string> NativeFacts(Fixture f)
    {
        var text = new System.Text.StringBuilder(); await using var c = await f.Db.OpenAsync();
        foreach (var table in new[] { "SchoolVerification", "ReportCheck", "CheckResponseHistory", "SchoolSignatureEvidence", "SchoolApplicabilityRevision", "SchoolApplicabilityMember" })
        {
            using var cmd = new SqlCommand("SELECT * FROM verification.[" + table + "] WHERE PeriodId=@p ORDER BY 1,2,3 FOR JSON PATH,INCLUDE_NULL_VALUES", c);
            cmd.Parameters.AddWithValue("@p", f.Period); await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync()) text.Append(reader.GetString(0)); text.AppendLine();
        }
        return text.ToString();
    }
    private static async Task<JsonElement> NativeHttp(HttpClient client, string path)
    { using var response = await client.GetAsync("/v1/" + path); return await NativeJson(response); }
    private static async Task<JsonElement> NativePost(HttpClient client, string path, object body)
    { using var response = await client.PostAsJsonAsync("/v1/" + path, body); return await NativeJson(response); }
    private static async Task<JsonElement> NativeJson(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); return json.RootElement.Clone();
    }
    private static async Task AssertNativeProgress(HttpClient admin, HttpClient school, Fixture f, int completed, int revision)
    {
        var get = await NativeHttp(school, f.SchoolName(1)); var page = await NativeHttp(admin, f.Parent + "/schoolVerifications?pageSize=200");
        var row = page.GetProperty("schoolVerifications").EnumerateArray().Single(x => x.GetProperty("name").GetString() == f.SchoolName(1));
        Assert.Equal(completed == 0 ? "NOT_STARTED" : "IN_PROGRESS", get.GetProperty("progressState").GetString());
        Assert.Equal(completed == 2 ? "AWAITING_SIGNATURE" : "AWAITING_CHECKS", get.GetProperty("signatureState").GetString());
        Assert.Equal(2, get.GetProperty("totalCount").GetInt32()); Assert.Equal(completed, get.GetProperty("completedCount").GetInt32()); Assert.Equal(2 - completed, get.GetProperty("pendingCount").GetInt32());
        Assert.Equal(revision.ToString(), get.GetProperty("signatureRequirementRevision").GetString());
        foreach (var field in new[] { "etag", "signatureRequirementRevision", "totalCount", "completedCount", "pendingCount", "progressState", "signatureState" }) Assert.Equal(get.GetProperty(field).ToString(), row.GetProperty(field).ToString());
    }
    private sealed class NativeVerifier : ISignatureEvidenceVerifier
    {
        public bool Valid, FailIfCalled; public int Calls;
        public Task<bool> VerifyAsync(SignatureEvidenceObservation observation, CancellationToken token)
        { Calls++; if (FailIfCalled) throw new InvalidOperationException("Native absence must not need an external signature assertion."); return Task.FromResult(Valid); }
    }
    private sealed class NativeAccess(Fixture f) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken token)
        {
            if (actor.LegacyUserKey == "native-admin") return Task.FromResult<AccessSnapshot?>(new(actor, true, [], [
                new(BusinessRole.SystemAdministrator, VerificationOperation.InitializeSchoolAssignments, f.Parent, true),
                new(BusinessRole.SystemAdministrator, VerificationOperation.ListSchoolVerifications, f.Parent, true),
                ..f.Plan.Schools.Select(s => new ResourceGrant(BusinessRole.SystemAdministrator, VerificationOperation.ReadSchoolProgress, s.Name, true))]));
            var school = f.SchoolName(1);
            var grants = new List<ResourceGrant> { new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, school, true) };
            foreach (var r in f.Plan.Schools[0].Reports) foreach (var op in new[] { VerificationOperation.ReadReportCheck, VerificationOperation.RespondReportCheck, VerificationOperation.WithdrawReportCheck }) grants.Add(new(BusinessRole.School, op, school + "/reportChecks/" + r.ReportId, true));
            return Task.FromResult<AccessSnapshot?>(new(actor, actor.LegacyUserKey == "native-school", ["s001"], grants));
        }
    }
    private sealed class NativeHost(Fixture f) : WebApplicationFactory<Program>
    {
        private readonly RSA key = RSA.Create(2048); public NativeVerifier Verifier { get; } = new() { FailIfCalled = true };
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "native-progress",
                ["Identity:PublicKeyPem"] = key.ExportSubjectPublicKeyInfoPem(), ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60",
                ["VerificationLists:Mode"] = "Enabled", ["VerificationLists:DefaultPageSize"] = "50", ["VerificationLists:MaximumPageSize"] = "200",
                ["VerificationLists:TokenLifetimeSeconds"] = "300", ["VerificationLists:TokenKeyBase64"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
                ["VerificationInitialization:Mode"] = "Enabled", ["VerificationInitialization:MaximumSourceAgeSeconds"] = "300"
            }));
            builder.ConfigureServices(s =>
            {
                s.RemoveAll<IAccessGrantSource>(); s.AddSingleton<IAccessGrantSource>(new NativeAccess(f));
                s.RemoveAll<IInitialSchoolAssignmentSource>(); s.AddSingleton<IInitialSchoolAssignmentSource>(f);
                s.RemoveAll<ISignatureEvidenceVerifier>(); s.AddSingleton<ISignatureEvidenceVerifier>(Verifier);
                s.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new NativeSession());
            });
        }
        public HttpClient Client(string user)
        {
            var c = CreateClient(); var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken("https://identity.example.invalid", "native-progress",
                [new Claim("sub", user == "native-admin" ? "11111111-1111-1111-1111-111111111111" : "33333333-3333-3333-3333-333333333333"), new Claim("auth_ver", "22222222-2222-2222-2222-222222222222"), new Claim("user_key", user)],
                DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(5), new SigningCredentials(new RsaSecurityKey(key), SecurityAlgorithms.RsaSha256)));
            c.DefaultRequestHeaders.Authorization = new("Bearer", token); return c;
        }
        protected override void Dispose(bool disposing) { base.Dispose(disposing); if (disposing) key.Dispose(); }
        private sealed class NativeSession : HttpMessageHandler
        { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)); }
    }
}
