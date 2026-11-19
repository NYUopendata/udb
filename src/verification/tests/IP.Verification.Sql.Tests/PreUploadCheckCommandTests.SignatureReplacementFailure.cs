using IP.Verification.Application;
using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Failed_second_file_of_replacement_keeps_previous_signature_current()
    {
        await using var u = await UploadAppFixture.Create();
        var first = await u.Service().UploadAsync(u.F.Actor, await u.Request());
        var oldEvidence = await u.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        u.Bytes[0][0] = 9;
        var replacement = await u.Request();
        var calls = 0;
        var files = new UploadAppFileHook(u.Disk, (id, cancellationToken) =>
            ++calls == 2 ? Task.FromException(new IOException("Synthetic replacement file failure")) : Task.CompletedTask);

        var failed = await u.Service(files).UploadAsync(u.F.Actor, replacement);
        var currentEvidence = await u.F.Scalar("SELECT CurrentSignatureEvidenceId FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'");
        var submissions = await u.F.Count("SignatureSubmission");
        var progress = new SqlSchoolProgressReadRepository(u.F.Db,
            new SqlNativeSignatureEvidenceVerifier(u.F.Db, u.Disk, TimeSpan.FromSeconds(5)));
        var state = SchoolProgress.Evaluate((await progress.ReadAsync(SummaryParent(u.F), default))!.Facts).State;
        var oldFile = first.Files![0];
        var oldBytes = await u.Disk.ReadAsync(new(oldFile.Id, oldFile.File.SizeBytes, oldFile.File.Sha256), default);

        Assert.Equal(SignatureUploadOutcome.Success, first.Outcome);
        Assert.Equal(SignatureUploadOutcome.FilesUnavailable, failed.Outcome);
        Assert.Equal(oldEvidence, currentEvidence);
        Assert.Equal(1, submissions);
        Assert.Equal(SchoolProgressState.Completed, state);
        Assert.Equal(new byte[] { 1, 2 }, oldBytes);
    }
}
