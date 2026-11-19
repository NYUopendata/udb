using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Signed_school_can_replace_current_signature_before_deadline_without_unlock()
    {
        await using var upload = await SignedSchool();
        upload.Bytes[0][0] = 9;

        var replacement = await upload.Service().UploadAsync(upload.F.Actor, await upload.Request());
        var submissions = await upload.F.Count("SignatureSubmission");
        var grants = await upload.F.Count("UnlockGrant");
        var current = await upload.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var state = SchoolProgress.Evaluate((await NativeProgress(upload).ReadAsync(SummaryParent(upload.F), default))!.Facts).State;

        Assert.Equal(SignatureUploadOutcome.Success, replacement.Outcome);
        Assert.Equal(2, submissions);
        Assert.Equal(0, grants);
        Assert.Equal(Guid.ParseExact(replacement.Receipt!.Name.Split('/')[^1], "N"), current);
        Assert.Equal(SchoolProgressState.Completed, state);
    }

    [Fact]
    public async Task Signed_school_can_edit_after_reupload_and_current_signature_becomes_invalid()
    {
        await using var upload = await SignedSchool();
        upload.Bytes[0][0] = 9;
        var replacement = await upload.Service().UploadAsync(upload.F.Actor, await upload.Request());
        if (replacement.Outcome != SignatureUploadOutcome.Success)
            throw new InvalidOperationException("Replacement fixture must have a current signature.");

        var edit = await upload.F.Repo.ExecuteAsync(upload.F.Actor, await upload.F.Write());
        var progress = SchoolProgress.Evaluate((await NativeProgress(upload).ReadAsync(SummaryParent(upload.F), default))!.Facts);
        var grants = await upload.F.Count("UnlockGrant");

        Assert.Equal(PreUploadCheckWriteStatus.Committed, edit.Status);
        Assert.Equal(SchoolProgressState.InProgress, progress.State);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, progress.SignatureState);
        Assert.Equal(0, grants);
    }

    private static async Task<UploadAppFixture> SignedSchool()
    {
        var upload = await UploadAppFixture.Create();
        var initial = await upload.Service().UploadAsync(upload.F.Actor, await upload.Request());
        if (initial.Outcome == SignatureUploadOutcome.Success) return upload;
        await upload.DisposeAsync();
        throw new InvalidOperationException("Fixture must begin with a current signature.");
    }

    private static SqlSchoolProgressReadRepository NativeProgress(UploadAppFixture upload)
        => new(upload.F.Db, new SqlNativeSignatureEvidenceVerifier(upload.F.Db, upload.Disk, TimeSpan.FromSeconds(5)));
}
