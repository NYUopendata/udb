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
    public async Task NativeEvidence_product_http_moves_yellow_to_green_only_after_commit_and_loses_color_on_missing_file_without_unlocking()
    {
        await using var s = await SignatureFixture.Create(); var f = s.F; var school = SummaryParent(f);
        await f.Execute("""
            INSERT verification.PeriodSchoolRoster(PeriodId) VALUES(@p);
            INSERT verification.PeriodSchoolRosterRevision VALUES(@p,1,1,SYSUTCDATETIME(),N'native-progress-fixture');
            INSERT verification.PeriodSchoolRosterMember VALUES(@p,1,'s1',N'0001');
            UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=1 WHERE PeriodId=@p;
            """);
        try
        {
            await using var host = EvidenceHost(s); using var client = host.Client();
            Assert.Equal("IN_PROGRESS", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
            Assert.Equal(SignatureSubmissionCommitStatus.Committed, (await s.Repo().CommitAsync(f.Actor, s.Request)).Status);
            var before = await f.Facts();
            Assert.Equal("COMPLETED", (await HistoryHttp(client, school)).GetProperty("progressState").GetString());
            var listName = $"verificationPeriods/{f.Period}/schoolVerifications";
            var listed = Assert.Single((await HistoryHttp(client, listName)).GetProperty("schoolVerifications").EnumerateArray());
            Assert.Equal("SUBMITTED", listed.GetProperty("signatureState").GetString()); Assert.Equal(2, listed.GetProperty("completedCount").GetInt32());
            using (var scope = host.Services.CreateScope()) Assert.IsType<SqlNativeSignatureEvidenceVerifier>(scope.ServiceProvider.GetRequiredService<ISignatureEvidenceVerifier>());
            await using (var unconfigured = EvidenceHost(s, enabled: false))
            { using var withoutStorage = unconfigured.Client(); await HistoryHttp(withoutStorage, school, 503, "SCHOOL_PROGRESS_DATA_UNAVAILABLE"); }
            var file = s.Stored.VerifiedAttempt!.Files[1]; var receipt = new StoredSignatureFile(file.Id, file.File.SizeBytes, file.File.Sha256);
            var bytes = await s.Disk.ReadAsync(receipt, default); Assert.NotNull(bytes);
            File.Delete(Path.Combine(s.Root, file.Id.ToString("N") + ".blob")); // Simulate external loss only in this private fixture directory.
            await HistoryHttp(client, school, 503, "SCHOOL_PROGRESS_DATA_UNAVAILABLE");
            await HistoryHttp(client, listName, 503, "SCHOOL_PROGRESS_DATA_UNAVAILABLE");
            Assert.Equal(before, await f.Facts()); Assert.Equal(true, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@p AND SchoolId='s1'"));
            await s.Disk.SaveAsync(file.Id, bytes, default);
            Assert.Equal("COMPLETED", (await HistoryHttp(client, school)).GetProperty("progressState").GetString()); Assert.Equal(before, await f.Facts());
        }
        finally
        {
            await f.Execute("UPDATE verification.PeriodSchoolRoster SET CurrentRosterRevision=NULL WHERE PeriodId=@p; DELETE verification.PeriodSchoolRosterMember WHERE PeriodId=@p; DELETE verification.PeriodSchoolRosterRevision WHERE PeriodId=@p; DELETE verification.PeriodSchoolRoster WHERE PeriodId=@p");
        }
    }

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

    [Theory]
    [InlineData("relative")] [InlineData("timeout")] [InlineData("webroot")] [InlineData("webroot-link")]
    public async Task NativeEvidence_invalid_enabled_storage_configuration_fails_product_startup(string kind)
    {
        await using var s = await SignatureFixture.Create();
        var link = Path.Combine(Path.GetTempPath(), "verification-web-link-" + Guid.NewGuid().ToString("N"));
        try
        {
            if (kind == "webroot-link") Directory.CreateSymbolicLink(link, s.Root);
            await using var host = EvidenceHost(s, configure: b =>
            {
                if (kind is "webroot" or "webroot-link") b.UseWebRoot(kind == "webroot" ? s.Root : link);
                b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    [kind == "timeout" ? "VerificationSignatures:DependencyTimeoutSeconds" : "VerificationSignatures:RootPath"] = kind == "timeout" ? "0" : kind == "relative" ? "relative-dir" : s.Root
                }));
            });
            var error = Assert.Throws<OptionsValidationException>(() => host.CreateClient()); Assert.DoesNotContain(s.Root, error.Message);
        }
        finally { if (kind == "webroot-link" && Directory.Exists(link)) Directory.Delete(link); }
    }

    private static HistoryHttpHost EvidenceHost(SignatureFixture s, bool enabled = true, Action<IWebHostBuilder>? configure = null)
        => new(s.F, new CommandAccess(SummaryParent(s.F)), configure: b =>
        {
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VerificationSignatures:Mode"] = enabled ? "IsolatedLocal" : "Unconfigured",
                ["VerificationSignatures:RootPath"] = s.Root, ["VerificationSignatures:DependencyTimeoutSeconds"] = "5"
            }));
            b.ConfigureServices(services => { services.RemoveAll<IAccessGrantSource>(); services.AddSingleton<IAccessGrantSource>(new NativeProgressAccess(s.F)); });
            configure?.Invoke(b);
        });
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
