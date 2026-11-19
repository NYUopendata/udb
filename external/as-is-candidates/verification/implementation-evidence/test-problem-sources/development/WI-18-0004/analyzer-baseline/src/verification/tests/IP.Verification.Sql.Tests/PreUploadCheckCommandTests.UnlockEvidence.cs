using IP.Verification.Application.Progress;
using IP.Verification.Infrastructure;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    [Fact]
    public async Task Native_unlock_evidence_changes_signed_school_to_awaiting_signature_only_with_a_matching_grant()
    {
        await using var s = await SignatureFixture.Create();
        Assert.Equal(IP.Verification.Application.Persistence.SignatureSubmissionCommitStatus.Committed,
            (await s.Repo().CommitAsync(s.F.Actor, s.Request)).Status);
        var progress = new SqlSchoolProgressReadRepository(s.F.Db,
            new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)));
        var name = SummaryParent(s.F);
        var signed = await progress.ReadAsync(name, default);
        Assert.Equal(SchoolProgressState.Completed, SchoolProgress.Evaluate(signed!.Facts).State);

        await s.F.Execute("""
            DECLARE @old bigint=(SELECT RequirementRevision FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1');
            DECLARE @now datetime2(7)=SYSUTCDATETIME();
            INSERT verification.UnlockGrant(PeriodId,SchoolId,GrantId,Stage,Scope,CheckId,Reason,
                CreatedRequirementRevision,ActorIssuer,ActorSubject,LegacyUserKey,CreatedAtUtc)
            VALUES(@p,'s1','11111111-2222-3333-4444-555555555555','first','SCHOOL_PERIOD',NULL,
                N'重新檢核',@old,N'fixture',NEWID(),N'admin',@now);
            INSERT verification.SchoolSignatureEvidence(PeriodId,SchoolId,EvidenceId,ObservedRequirementRevision,
                SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision)
            VALUES(@p,'s1','aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee',@old+1,NULL,NULL,@now,
                N'native-unlock-v1:11111111222233334444555555555555');
            UPDATE verification.SchoolVerification
            SET RequirementRevision=@old+1,CurrentSignatureEvidenceId='aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee'
            WHERE PeriodId=@p AND SchoolId='s1' AND HasSubmittedSignature=1;
            """);
        var unlocked = await progress.ReadAsync(name, default);
        var state = SchoolProgress.Evaluate(unlocked!.Facts);
        Assert.Equal(SchoolProgressState.InProgress, state.State);
        Assert.Equal(ProgressSignatureState.AwaitingSignature, state.SignatureState);
        Assert.Equal(signed.Facts.Reports!.Count, unlocked.Facts.Reports!.Count);

        await s.F.Execute("""
            UPDATE verification.SchoolSignatureEvidence SET SourceRevision=N'native-unlock-v1:00000000000000000000000000000001'
            WHERE PeriodId=@p AND SchoolId='s1' AND EvidenceId='aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee';
            """);
        var forged = await progress.ReadAsync(name, default);
        Assert.Equal(SchoolProgressState.DataUnavailable, SchoolProgress.Evaluate(forged!.Facts).State);
    }
}
