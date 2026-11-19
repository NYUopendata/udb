using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Upload_winning_school_lock_rejects_stale_applicability_change()
    {
        await using var s = await SignatureFixture.Create();
        await s.F.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r3','r3','first')");
        var school = SummaryParent(s.F);
        var source = await SignedSource(s.F, school);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db, new UnconfiguredSignatureEvidenceVerifier());
        var before = (await progress.ReadAsync(school, default))!;
        var request = new ChangeSchoolApplicability(school, source.Reports.Select(x => x.ReportConfigName).ToArray(),
            before.ETag, "新增待檢表冊", Guid.NewGuid());
        var repo = new SqlSchoolApplicabilityChangeRepository(s.F.Db,
            new(new SignedApplicabilityAccess(school)), TimeSpan.FromMinutes(5));
        var gate = new SignatureReadGate(s.Disk);
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var uploadTask = s.Repo(gate).CommitAsync(s.F.Actor, s.Request, stop.Token);
        Task<SchoolApplicabilityChangeResult>? changeTask = null;
        bool waiting = false;
        try
        {
            await gate.Entered.Task.WaitAsync(stop.Token);
            changeTask = repo.ChangeAsync(s.F.Actor, new(request, source, TimeSpan.FromMinutes(5)), stop.Token);
            await Task.Delay(100, stop.Token);
            waiting = !changeTask.IsCompleted;
        }
        finally
        {
            gate.Release.TrySetResult();
            await uploadTask;
            if (changeTask is not null) await changeTask;
        }
        var upload = await uploadTask;
        var change = await changeTask!;
        var changedRows = await s.F.Count("SchoolApplicabilityChange");
        var currentRevision = await s.F.Scalar("SELECT CurrentApplicabilityRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var signed = await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");

        Assert.True(waiting);
        Assert.Equal(SignatureSubmissionCommitStatus.Committed, upload.Status);
        Assert.Equal(SchoolApplicabilityChangeStatus.VersionConflict, change.Status);
        Assert.Equal(0, changedRows);
        Assert.Equal(1L, currentRevision);
        Assert.Equal(true, signed);
    }

    [Fact]
    public async Task Applicability_change_winning_school_lock_rejects_old_signature_submission()
    {
        await using var s = await SignatureFixture.Create();
        await s.F.Execute("INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,'r3','r3','first')");
        var school = SummaryParent(s.F);
        var source = await SignedSource(s.F, school);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db, new UnconfiguredSignatureEvidenceVerifier());
        var before = (await progress.ReadAsync(school, default))!;
        var request = new ChangeSchoolApplicability(school, source.Reports.Select(x => x.ReportConfigName).ToArray(),
            before.ETag, "新增待檢表冊", Guid.NewGuid());
        var repo = new SqlSchoolApplicabilityChangeRepository(s.F.Db,
            new(new SignedApplicabilityAccess(school)), TimeSpan.FromMinutes(5));
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await using var c = await s.F.Db.OpenAsync();
        await using var t = (SqlTransaction)await c.BeginTransactionAsync();
        using (var hold = new SqlCommand("SELECT COUNT(*) FROM verification.AuditEvent WITH(TABLOCKX,HOLDLOCK)", c, t))
            await hold.ExecuteScalarAsync();
        var changeTask = repo.ChangeAsync(s.F.Actor, new(request, source, TimeSpan.FromMinutes(5)), stop.Token);
        Task<SignatureSubmissionCommitResult>? uploadTask = null;
        bool waiting = false;
        try
        {
            await WaitForApplicabilityRevision(s.F, 2, stop.Token);
            uploadTask = s.Repo().CommitAsync(s.F.Actor, s.Request, stop.Token);
            await Task.Delay(100, stop.Token);
            waiting = !uploadTask.IsCompleted;
        }
        finally
        {
            await t.RollbackAsync();
            await changeTask;
            if (uploadTask is not null) await uploadTask;
        }
        var change = await changeTask;
        var upload = await uploadTask!;
        var submissions = await s.F.Count("SignatureSubmission");
        var signed = await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var pending = await s.F.Scalar("SELECT State FROM verification.ReportCheck WHERE PeriodId=@p AND SchoolId='s1' AND CheckId='r3'");

        Assert.True(waiting);
        Assert.Equal(SchoolApplicabilityChangeStatus.Committed, change.Status);
        Assert.Equal(SignatureSubmissionCommitStatus.ChecksIncomplete, upload.Status);
        Assert.Equal(0, submissions);
        Assert.Equal(false, signed);
        Assert.Equal("PENDING", pending);
    }

    private static async Task WaitForApplicabilityRevision(Fixture fixture, long revision, CancellationToken cancellationToken)
    {
        while ((long)(await fixture.Scalar("SELECT CurrentApplicabilityRevision FROM verification.SchoolVerification WITH(READUNCOMMITTED) WHERE PeriodId=@p AND SchoolId='s1'"))! != revision)
            await Task.Delay(20, cancellationToken);
    }
}
