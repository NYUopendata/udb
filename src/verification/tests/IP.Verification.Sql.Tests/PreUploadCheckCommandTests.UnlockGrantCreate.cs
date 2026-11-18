using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Text;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Admin_unlock_http_requires_management_scope_and_returns_actual_actor()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var before = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("https://identity.example.invalid", Guid.NewGuid(), "actual-admin");
        var access = new AdminUnlockAccess(admin, school) { Role = BusinessRole.DataProvider };
        await using var host = new HistoryHttpHost(s.F, new CommandAccess(s.F.Name), configure: builder =>
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = "IsolatedLocal",
                ["VerificationSignatures:RootPath"] = s.Root,
                ["VerificationSignatures:DependencyTimeoutSeconds"] = "5"
            }));
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>();
                services.AddSingleton<IAccessGrantSource>(access);
            });
        });
        var url = "/v1/" + school + "/unlockGrants?schoolVerificationEtag="
            + Uri.EscapeDataString(before.ETag) + "&requestId=" + Guid.NewGuid().ToString("D");
        using (var anonymous = host.CreateClient())
        using (var response = await anonymous.PostAsync(url, new StringContent("{", Encoding.UTF8, "application/json")))
            await UploadHttpResult(response, 401, "IDENTITY_REQUIRED");
        using var client = host.Client(admin.Subject, admin.LegacyUserKey);
        using (var denied = await client.PostAsync(url, new StringContent("{", Encoding.UTF8, "application/json")))
            await UploadHttpResult(denied, 403, "ACCESS_DENIED");
        access.Role = BusinessRole.Workgroup;
        using (var invalid = await client.PostAsync("/v1/" + school + "/unlockGrants", new StringContent("{}", Encoding.UTF8, "application/json")))
            await UploadHttpResult(invalid, 400, "REQUEST_INVALID");
        const string body = """
            {"scope":"SCHOOL_PERIOD","reason":"核准重新檢核","name":"forged","state":"REVOKED","actor":"forged","expireTime":"2000-01-01T00:00:00Z"}
            """;
        using var submitted = await client.PostAsync(url, new StringContent(body, Encoding.UTF8, "application/json"));
        var result = await UploadHttpResult(submitted, 200, null);
        Assert.StartsWith(school + "/unlockGrants/", result.GetProperty("name").GetString());
        Assert.Equal("ACTIVE", result.GetProperty("state").GetString());
        Assert.Equal(admin.Subject.ToString("D"), result.GetProperty("actor").GetProperty("subject").GetString());
        Assert.Equal("actual-admin", result.GetProperty("actor").GetProperty("legacyUserKey").GetString());
        Assert.NotEqual("2000-01-01T00:00:00Z", result.GetProperty("expireTime").GetString());
        using var replay = await client.PostAsync(url, new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.Equal(result.ToString(), (await UploadHttpResult(replay, 200, null)).ToString());
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(SchoolProgressState.InProgress,
            SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
    }

    [Theory]
    [InlineData("REPORT_CHECK")]
    [InlineData("SCHOOL_PERIOD")]
    public async Task Admin_unlock_commits_new_requirement_audit_and_yellow_progress_once(string scope)
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F); var other = await s.F.OtherFacts();
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var signed = await progress.ReadAsync(school, default);
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate(signed!.Facts).State);
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var access = new AdminUnlockAccess(admin, school);
        var service = UnlockService(s.F.Db, progress, access);
        var request = new CreateUnlockGrant(school, scope,
            scope == "REPORT_CHECK" ? school + "/reportChecks/c1" : null,
            "核准重新檢核", signed.ETag, Guid.NewGuid());
        var audits = await s.F.Audits();
        var created = await service.CreateAsync(admin, request);
        Assert.Equal(UnlockGrantCreateOutcome.Success, created.Outcome);
        Assert.NotNull(created.Resource);
        Assert.Equal(scope, created.Resource.Scope);
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(1, await s.F.Count("SignatureSubmission"));
        Assert.Equal(2, await s.F.Count("SchoolSignatureEvidence"));
        Assert.Equal(audits + 1, await s.F.Audits());
        Assert.Equal(true, await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
        Assert.Equal(other, await s.F.OtherFacts());
        var unlocked = await progress.ReadAsync(school, default);
        Assert.Equal(signed.Facts.RequirementRevision + 1, unlocked!.Facts.RequirementRevision);
        Assert.Equal(signed.Facts.Reports!.Count, unlocked.Facts.Reports!.Count);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, SchoolProgress.Evaluate(unlocked.Facts).SignatureState);
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(unlocked.Facts).State);

        var after = await s.F.Facts();
        var replay = await service.CreateAsync(admin, request);
        Assert.Equal(UnlockGrantCreateOutcome.Success, replay.Outcome);
        Assert.Equal(created.Resource, replay.Resource);
        Assert.Equal(after, await s.F.Facts());
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(UnlockGrantCreateOutcome.RequestIdReused,
            (await service.CreateAsync(admin, request with { Reason = "不同理由" })).Outcome);
        Assert.Equal(UnlockGrantCreateOutcome.VersionConflict,
            (await service.CreateAsync(admin, request with { RequestId = Guid.NewGuid() })).Outcome);
        Assert.Equal(UnlockGrantCreateOutcome.InvalidRequest,
            (await service.CreateAsync(admin, request with { ReportCheck = school.Replace("/s1", "/s2") + "/reportChecks/c1" })).Outcome);
        Assert.Equal(after, await s.F.Facts());
        access.Role = BusinessRole.DataProvider;
        Assert.Equal(UnlockGrantCreateOutcome.Denied, (await service.CreateAsync(admin, request)).Outcome);
    }

    [Fact]
    public async Task Concurrent_same_unlock_request_creates_one_grant_and_one_new_requirement()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var service = UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school));
        var request = new CreateUnlockGrant(school, "SCHOOL_PERIOD", null, "核准重新檢核", signed.ETag, Guid.NewGuid());
        var attempts = await Task.WhenAll(service.CreateAsync(admin, request), service.CreateAsync(admin, request));
        Assert.All(attempts, x => Assert.Equal(UnlockGrantCreateOutcome.Success, x.Outcome));
        Assert.Equal(attempts[0].Resource, attempts[1].Resource);
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(signed.Facts.RequirementRevision + 1,
            (long)(await s.F.Scalar("SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"))!);
    }

    [Fact]
    public async Task Admin_unlock_crossing_deadline_rolls_back_new_requirement_and_grant()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,2,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        var school = SummaryParent(s.F);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var service = UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school));
        var before = await s.F.Facts();
        await s.F.Execute("""
            CREATE TRIGGER verification.wi12_unlock_delay ON verification.AuditEvent AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateUnlockGrant') WAITFOR DELAY '00:00:03'; END
            """);
        try
        {
            var request = new CreateUnlockGrant(school, "SCHOOL_PERIOD", null, "核准重新檢核", signed.ETag, Guid.NewGuid());
            Assert.Equal(UnlockGrantCreateOutcome.PeriodClosed, (await service.CreateAsync(admin, request)).Outcome);
        }
        finally { await s.F.Execute("DROP TRIGGER verification.wi12_unlock_delay"); }
        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(0, await s.F.Count("UnlockGrant"));
        Assert.Equal(1, await s.F.Count("SchoolSignatureEvidence"));
    }

    [Fact]
    public async Task Admin_unlock_audit_failure_rolls_back_grant_requirement_and_pending_evidence()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var school = SummaryParent(s.F);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var signed = await progress.ReadAsync(school, default);
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var service = UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school));
        var before = await s.F.Facts();
        await s.F.Execute("""
            CREATE TRIGGER verification.wi12_unlock_fault ON verification.AuditEvent AFTER INSERT AS
            BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE Operation='CreateUnlockGrant') THROW 51049,'Synthetic unlock audit fault',1; END
            """);
        try
        {
            var request = new CreateUnlockGrant(school, "SCHOOL_PERIOD", null, "核准重新檢核", signed!.ETag, Guid.NewGuid());
            var error = await Assert.ThrowsAsync<SqlException>(() => service.CreateAsync(admin, request));
            Assert.Contains(error.Errors.Cast<SqlError>(), x => x.Number == 51049);
        }
        finally { await s.F.Execute("DROP TRIGGER verification.wi12_unlock_fault"); }
        Assert.Equal(before, await s.F.Facts());
        Assert.Equal(0, await s.F.Count("UnlockGrant"));
        Assert.Equal(1, await s.F.Count("SchoolSignatureEvidence"));
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate((await progress.ReadAsync(school, default))!.Facts).State);
    }

    private static UnlockGrantCreationService UnlockService(IsolatedSqlDatabase db,
        SqlSchoolProgressReadRepository progress, AdminUnlockAccess access)
    {
        var authorizer = new ResourceAuthorizer(access);
        return new(authorizer, progress, new SqlUnlockGrantCreationRepository(db, authorizer, TimeSpan.FromHours(24)),
            new SchoolProgressReadPolicy(TimeSpan.FromSeconds(30)), TimeProvider.System);
    }

    private sealed class AdminUnlockAccess(VerificationActor admin, string school) : IAccessGrantSource
    {
        public BusinessRole Role = BusinessRole.Workgroup;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
            => Task.FromResult<AccessSnapshot?>(new(actor, actor == admin, [],
                [new(Role, VerificationOperation.CreateUnlockGrant, school, true)]));
    }
}
