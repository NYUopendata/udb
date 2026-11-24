using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{

    [Fact]
    public async Task NativeEvidence_binds_exact_immutable_observation_without_substituting_new_school_state()
    {
        await using var s = await SignatureFixture.Create(); await s.Repo().CommitAsync(s.F.Actor, s.Request);
        var original = await NativeObservation(s.F); var verifier = new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        Assert.True(await verifier.VerifyAsync(original, default));
        Assert.False(await verifier.VerifyAsync(original with { SchoolName = original.SchoolName.Replace("/s1", "/s2") }, default));
        Assert.False(await verifier.VerifyAsync(original with { SourceRevision = "untrusted" }, default));
        Assert.False(await verifier.VerifyAsync(original with { VerifiedAt = original.VerifiedAt.AddTicks(1) }, default));
        await s.F.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@p AND SchoolId='s1'");
        Assert.True(await verifier.VerifyAsync(original, default));
        Assert.False(await verifier.VerifyAsync(original with { ObservedRequirementRevision = original.ObservedRequirementRevision + 1 }, default));
    }

    [Theory]
    [InlineData("manifest")] [InlineData("receipt")]
    public async Task NativeEvidence_corrupt_durable_binding_never_confirms_signature(string fault)
    {
        await using var s = await SignatureFixture.Create(); await s.Repo().CommitAsync(s.F.Actor, s.Request);
        var original = await NativeObservation(s.F); var verifier = new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5));
        Assert.True(await verifier.VerifyAsync(original, default));
        await s.F.Execute(fault == "manifest"
            ? "UPDATE verification.SignatureUploadAttempt SET ManifestJson=JSON_MODIFY(ManifestJson,'$.files[0].file.sizeBytes',1) WHERE PeriodId=@p"
            : "UPDATE verification.SignatureSubmission SET ManifestHash=0x00 WHERE PeriodId=@p");
        Assert.False(await verifier.VerifyAsync(original, default));
        Assert.Equal(true, await s.F.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
    }

    [Fact]
    public async Task NativeEvidence_bounds_dependency_wait_preserves_cancellation_and_does_not_hide_wrong_database_guard()
    {
        await using var s = await SignatureFixture.Create(); await s.Repo().CommitAsync(s.F.Actor, s.Request); var observation = await NativeObservation(s.F);
        Assert.True(await new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)).VerifyAsync(observation, default));
        var slow = new SignatureDelayedRead();
        Assert.False(await new SqlNativeSignatureEvidenceVerifier(s.F.Db, slow, TimeSpan.FromMilliseconds(150)).VerifyAsync(observation, default));
        Assert.True(slow.Called);
        using var stop = new CancellationTokenSource(); stop.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new SqlNativeSignatureEvidenceVerifier(s.F.Db, s.Disk, TimeSpan.FromSeconds(5)).VerifyAsync(observation, stop.Token));
        var wrong = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION")!, "wrong-machine");
        await Assert.ThrowsAsync<InvalidOperationException>(() => new SqlNativeSignatureEvidenceVerifier(wrong, s.Disk, TimeSpan.FromSeconds(5)).VerifyAsync(observation, default));
    }


    private sealed class NativeProgressAccess(Fixture f) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"], [
                new(BusinessRole.Workgroup, VerificationOperation.ReadSchoolProgress, SummaryParent(f), true),
                new(BusinessRole.Workgroup, VerificationOperation.ListSchoolVerifications, $"verificationPeriods/{f.Period}", true)]));
    }
    private static async Task<SignatureEvidenceObservation> NativeObservation(Fixture f)
    {
        await using var c = await f.Db.OpenAsync(); using var cmd = new SqlCommand("SELECT EvidenceId,ObservedRequirementRevision,SubmittedRequirementRevision,SubmissionReference,VerifiedAtUtc,SourceRevision FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period AND SchoolId='s1'", c);
        cmd.Parameters.AddWithValue("@period", f.Period); await using var r = await cmd.ExecuteReaderAsync(); Assert.True(await r.ReadAsync());
        return new(SummaryParent(f), r.GetGuid(0), r.GetInt64(1), r.GetInt64(2), r.GetString(3), new(DateTime.SpecifyKind(r.GetDateTime(4), DateTimeKind.Utc)), r.GetString(5));
    }
    private sealed class SignatureDelayedRead : ISignatureFileStore
    {
        public bool Called;
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct) => throw new InvalidOperationException();
        public async Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct)
        { Called = true; await Task.Delay(Timeout.Infinite, ct); return null; }
    }
}
