using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Unlock_reads_reject_inconsistent_pending_evidence_instead_of_reporting_active()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var (name, _, _) = await CreateReadGrant(s);
        await s.F.Execute("""
            UPDATE verification.SchoolSignatureEvidence SET SourceRevision=N'forged'
            WHERE PeriodId=@p AND EvidenceId=(SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification
                WHERE PeriodId=@p AND SchoolId='s1')
            """);
        var before = await s.F.Facts();
        await using var host = UnlockReadHost(s); using var school = host.Client();
        await HistoryHttp(school, name, 503, "UNLOCK_DATA_UNAVAILABLE");
        await HistoryHttp(school, SummaryParent(s.F) + "/unlockGrants", 503, "UNLOCK_DATA_UNAVAILABLE");
        Assert.Equal(before, await s.F.Facts());
    }

    [Fact]
    public async Task Unlock_list_pages_history_and_filters_current_state_with_exact_school_access()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var (firstName, _, _) = await CreateReadGrant(s);
        await s.RefreshManifest();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var (secondName, _, _) = await CreateReadGrant(s);
        var parent = SummaryParent(s.F) + "/unlockGrants";
        await using var host = UnlockReadHost(s); using var school = host.Client();
        var first = await HistoryHttp(school, parent + "?pageSize=1");
        var token = first.GetProperty("nextPageToken").GetString();
        Assert.False(string.IsNullOrEmpty(token));
        var second = await HistoryHttp(school, parent + "?pageSize=1&pageToken=" + Uri.EscapeDataString(token!));
        Assert.Equal("", second.GetProperty("nextPageToken").GetString());
        Assert.Equal(new[] { firstName, secondName }.Order(StringComparer.Ordinal),
            first.GetProperty("unlockGrants").EnumerateArray().Concat(second.GetProperty("unlockGrants").EnumerateArray())
                .Select(x => x.GetProperty("name").GetString()));
        var active = await HistoryHttp(school, parent + "?filter=" + Uri.EscapeDataString("state=\"ACTIVE\""));
        Assert.Equal(secondName, Assert.Single(active.GetProperty("unlockGrants").EnumerateArray()).GetProperty("name").GetString());
        await HistoryHttp(school, parent + "?filter=" + Uri.EscapeDataString("state=\"CONSUMED\"")
            + "&pageToken=" + Uri.EscapeDataString(token!), 400, "REQUEST_INVALID");
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(day,1,CloseTimeUtc) WHERE PeriodId=@p AND Stage='first'");
        await HistoryHttp(school, parent + "?pageSize=1&pageToken=" + Uri.EscapeDataString(token!), 400, "REQUEST_INVALID");
        await HistoryHttp(school, parent.Replace("/s1/", "/s2/"), 403, "ACCESS_DENIED");
        await using var providerHost = UnlockReadHost(s, BusinessRole.DataProvider);
        using var provider = providerHost.Client(Guid.NewGuid());
        await HistoryHttp(provider, firstName, 403, "ACCESS_DENIED");
        await HistoryHttp(provider, parent, 403, "ACCESS_DENIED");
    }

    [Fact]
    public async Task Unlock_get_reflects_current_deadline_and_consumption_without_mutating_history()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var (name, progress, createEtag) = await CreateReadGrant(s);
        await using var host = UnlockReadHost(s); using var school = host.Client();
        var active = await HistoryHttp(school, name);
        Assert.Equal("ACTIVE", active.GetProperty("state").GetString());
        Assert.Equal(createEtag, active.GetProperty("etag").GetString());
        Assert.Equal("SCHOOL_PERIOD", active.GetProperty("scope").GetString());
        var oldExpiry = active.GetProperty("expireTime").GetString();
        var before = await s.F.Facts();
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        var expired = await HistoryHttp(school, name);
        Assert.Equal("EXPIRED", expired.GetProperty("state").GetString());
        Assert.NotEqual(createEtag, expired.GetProperty("etag").GetString());
        Assert.NotEqual(oldExpiry, expired.GetProperty("expireTime").GetString());
        Assert.Equal(PreUploadCheckWriteStatus.PeriodClosed,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(day,2,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        var reopened = await HistoryHttp(school, name);
        Assert.Equal("ACTIVE", reopened.GetProperty("state").GetString());
        Assert.NotEqual(createEtag, reopened.GetProperty("etag").GetString());
        await s.RefreshManifest();
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var consumed = await HistoryHttp(school, name);
        Assert.Equal("CONSUMED", consumed.GetProperty("state").GetString());
        Assert.NotEqual(reopened.GetProperty("etag").GetString(), consumed.GetProperty("etag").GetString());
        Assert.Equal(PreUploadCheckWriteStatus.PostUploadPolicyRequired,
            (await s.F.Repo.ExecuteAsync(s.F.Actor, await s.F.Write())).Status);
        await s.F.Execute("UPDATE verification.VerificationStage SET CloseTimeUtc=DATEADD(second,-1,SYSUTCDATETIME()) WHERE PeriodId=@p AND Stage='first'");
        Assert.Equal("CONSUMED", (await HistoryHttp(school, name)).GetProperty("state").GetString());
        Assert.NotEqual(before, await s.F.Facts());
        Assert.Equal(1, await s.F.Count("UnlockGrant"));
        Assert.Equal(2, await s.F.Count("SignatureSubmission"));
    }

    private static async Task<(string Name, SqlSchoolProgressReadRepository Progress, string CreateEtag)> CreateReadGrant(SignatureFixture s)
    {
        var school = SummaryParent(s.F); var progress = NativeProgress(s);
        var signed = (await progress.ReadAsync(school, default))!;
        var admin = new VerificationActor("fixture-issuer", Guid.NewGuid(), "actual-admin");
        var result = await UnlockService(s.F.Db, progress, new AdminUnlockAccess(admin, school)).CreateAsync(admin,
            new(school, "SCHOOL_PERIOD", null, "再次檢核", signed.ETag, Guid.NewGuid()));
        Assert.Equal(UnlockGrantCreateOutcome.Success, result.Outcome);
        return (result.Resource!.Name, progress, result.Resource.ETag);
    }

    private static HistoryHttpHost UnlockReadHost(SignatureFixture s, BusinessRole otherRole = BusinessRole.Workgroup)
        => new(s.F, new CommandAccess(s.F.Name), configure: builder =>
    {
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["VerificationSignatures:Mode"] = "IsolatedLocal", ["VerificationSignatures:RootPath"] = s.Root,
            ["VerificationSignatures:DependencyTimeoutSeconds"] = "5"
        }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IAccessGrantSource>();
            services.AddSingleton<IAccessGrantSource>(new UnlockReadAccess(SummaryParent(s.F), s.F.Actor.Subject, otherRole));
        });
    });

    private sealed class UnlockReadAccess(string school, Guid schoolSubject, BusinessRole otherRole) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            var role = actor.Subject == schoolSubject ? BusinessRole.School : otherRole;
            return Task.FromResult<AccessSnapshot?>(new(actor, true, role == BusinessRole.School ? ["s1"] : [],
                [new(role, VerificationOperation.ReadUnlockGrant, school, true),
                 new(role, VerificationOperation.ListUnlockGrants, school, true)]));
        }
    }
}
