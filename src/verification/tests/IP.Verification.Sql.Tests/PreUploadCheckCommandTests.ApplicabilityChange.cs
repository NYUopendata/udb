using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Catalog;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Signed_school_applicability_change_invalidates_old_signature_and_allows_recheck()
    {
        await using var u = await UploadAppFixture.Create();
        await u.Service().UploadAsync(u.F.Actor, await u.Request());
        await u.F.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r3','r3','first')");
        var school = $"verificationPeriods/{u.F.Period}/schoolVerifications/s1";
        var verifier = new SqlNativeSignatureEvidenceVerifier(u.F.Db, u.Disk, TimeSpan.FromSeconds(5));
        var progress = new SqlSchoolProgressReadRepository(u.F.Db, verifier);
        var before = (await progress.ReadAsync(school, default))!;
        var originalEvidence = await u.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var source = await SignedSource(u.F, school);
        var request = new ChangeSchoolApplicability(school,
            source.Reports.Select(x => x.ReportConfigName).ToArray(), before.ETag, "新增待檢表冊", Guid.NewGuid());
        var repo = new SqlSchoolApplicabilityChangeRepository(u.F.Db,
            new(new SignedApplicabilityAccess(school)), TimeSpan.FromMinutes(5));

        var changed = await repo.ChangeAsync(u.F.Actor, new(request, source, TimeSpan.FromMinutes(5)), default);
        if (changed.Status != SchoolApplicabilityChangeStatus.Committed) throw new InvalidOperationException(changed.Status.ToString());
        var after = (await progress.ReadAsync(school, default))!;
        var pendingEvidence = await u.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var retained = await u.F.Scalar("SELECT COUNT(*) FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s1' AND CheckId IN ('c1','c2') AND State='COMPLETED'");
        var lifetime = await u.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var check = (await new SqlReportCheckReadRepository(u.F.Db).ReadAsync(school + "/reportChecks/r3", default))!.Check;
        var response = await u.F.Repo.ExecuteAsync(u.F.Actor,
            new(new(PreUploadCheckOperation.Respond, check.Name, check.ETag, check.DataRevision, "已確認"), Guid.NewGuid()));
        var afterResponse = (await progress.ReadAsync(school, default))!;

        Assert.Equal(SchoolApplicabilityChangeStatus.Committed, changed.Status);
        Assert.NotEqual(originalEvidence, pendingEvidence);
        Assert.Equal(2, retained);
        Assert.Equal(true, lifetime);
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(after.Facts).State);
        Assert.Equal(PreUploadCheckWriteStatus.Committed, response.Status);
        Assert.Equal(SchoolProgressState.InProgress, SchoolProgress.Evaluate(afterResponse.Facts).State);
    }

    private static async Task<SchoolApplicabilitySourceSnapshot> SignedSource(Fixture f, string school)
    {
        var reports = await Task.WhenAll(SignedBinding(f, "r1", "資料:1"),
            SignedBinding(f, "r2", "資料:1"), SignedBinding(f, "r3", "新資料"));
        var observed = new DateTimeOffset(DateTime.SpecifyKind(
            (DateTime)(await f.Scalar("SELECT SYSUTCDATETIME()"))!, DateTimeKind.Utc));
        return new(school, "signed-applicability-v1", observed.AddSeconds(-1), reports);
    }

    private static async Task<SchoolApplicabilityReportSource> SignedBinding(Fixture f, string id, string data)
    {
        await using var c = await f.Db.OpenAsync();
        using var cmd = new SqlCommand("SELECT ReportId,Version FROM verification.ReportConfig WHERE PeriodId=@p AND ConfigId=@config", c);
        cmd.Parameters.AddWithValue("@p", f.Period);
        cmd.Parameters.AddWithValue("@config", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return new($"verificationPeriods/{f.Period}/reportConfigs/{id}",
            "\"" + Convert.ToBase64String((byte[])reader[1]) + "\"", reader.GetString(0), data);
    }

    private sealed class SignedApplicabilityAccess(string school) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, [],
                [new(BusinessRole.Workgroup, VerificationOperation.ChangeSchoolApplicability, school, true)]));
    }
}
