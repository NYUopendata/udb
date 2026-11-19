using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class SignatureUploadJournalTests
{
    [Fact]
    public async Task Storage_second_file_failure_is_recorded_and_retry_reuses_original_files_without_completing_school()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState();
        var root = Path.Combine(Path.GetTempPath(), "verification-group-" + Guid.NewGuid().ToString("N"));
        try
        {
            var disk = new LocalSignatureFileStore(root);
            var failed = await Service(f, new StorageFault(disk, failSecond: true)).StoreAsync(f.Actor, Request(f));
            Assert.Equal(SignatureGroupStorageOutcome.FileUnavailable, failed.Outcome); Assert.Null(failed.VerifiedAttempt);
            var original = await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default); Assert.NotNull(original);
            Assert.Equal(f.Bytes[0], await disk.ReadAsync(Receipt(original.Files[0]), default));
            Assert.Null(await disk.ReadAsync(Receipt(original.Files[1]), default));
            var first = Assert.Single(await Observations(f)); Assert.Equal("Unavailable", first.GetProperty("outcome").GetString());
            Assert.Equal(original.Files[1].Id, first.GetProperty("failedFileId").GetGuid());
            var recovered = await Service(f, new LocalSignatureFileStore(root)).StoreAsync(f.Actor, Request(f));
            Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, recovered.Outcome);
            Assert.Equal(original.Files.Select(x => x.Id), recovered.VerifiedAttempt!.Files.Select(x => x.Id));
            Assert.Equal(new[] { "Unavailable", "FilesVerified" }, (await Observations(f)).Select(x => x.GetProperty("outcome").GetString()));
            Assert.Equal(before, await f.SchoolState()); Assert.Equal(1, await f.Count());
            Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task Storage_observation_replay_keeps_original_event_and_rejects_rebinding_its_run_id()
    {
        await using var f = await Fixture.Create(); var prepared = (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Attempt!;
        var observation = new SignatureStorageObservation(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified);
        Assert.Equal(SignatureStorageRecordStatus.Stored, await f.Journal.RecordStorageAsync(f.Actor, prepared, observation, default));
        var original = (await Observations(f))[0].GetRawText();
        await f.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@period AND SchoolId='s1'");
        Assert.Equal(SignatureStorageRecordStatus.Existing, await f.Journal.RecordStorageAsync(f.Actor, prepared, observation, default));
        Assert.Equal(original, Assert.Single(await Observations(f)).GetRawText());
        var altered = observation with { Outcome = SignatureStorageOutcome.Unavailable, FailedFileId = prepared.Files[0].Id };
        Assert.Equal(SignatureStorageRecordStatus.Conflict, await f.Journal.RecordStorageAsync(f.Actor, prepared, altered, default));
        Assert.Single(await Observations(f));
    }

    [Fact]
    public async Task Storage_audit_insert_failure_cannot_return_verified_and_retry_preserves_saved_files()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState();
        var root = Path.Combine(Path.GetTempPath(), "verification-group-" + Guid.NewGuid().ToString("N"));
        try
        {
            var disk = new LocalSignatureFileStore(root);
            await f.Execute("""
                CREATE TRIGGER verification.wi11_storage_audit_fault ON verification.AuditEvent AFTER INSERT AS
                BEGIN
                    IF EXISTS(SELECT 1 FROM inserted WHERE Operation='StoreSignatureFiles')
                        THROW 51045,'Synthetic storage observation fault',1;
                END
                """);
            try
            {
                Assert.Contains((await Assert.ThrowsAsync<SqlException>(() => Service(f, disk).StoreAsync(f.Actor, Request(f)))).Errors.Cast<SqlError>(), x => x.Number == 51045);
                Assert.Empty(await Observations(f)); Assert.Equal(before, await f.SchoolState());
            }
            finally { await f.Execute("DROP TRIGGER verification.wi11_storage_audit_fault"); }
            var prepared = await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default); Assert.NotNull(prepared);
            Assert.Equal(f.Bytes[1], await disk.ReadAsync(Receipt(prepared.Files[1]), default));
            var retried = await Service(f, disk).StoreAsync(f.Actor, Request(f));
            Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, retried.Outcome);
            Assert.Equal(prepared.Files.Select(x => x.Id), retried.VerifiedAttempt!.Files.Select(x => x.Id));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task Storage_cancel_after_file_save_keeps_evidence_and_records_cancelled_before_retry()
    {
        await using var f = await Fixture.Create(); using var stop = new CancellationTokenSource();
        var root = Path.Combine(Path.GetTempPath(), "verification-group-" + Guid.NewGuid().ToString("N"));
        try
        {
            var disk = new LocalSignatureFileStore(root);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service(f, new StorageFault(disk, cancelAfterSecond: stop.Cancel)).StoreAsync(f.Actor, Request(f), stop.Token));
            Assert.Equal("Cancelled", Assert.Single(await Observations(f)).GetProperty("outcome").GetString());
            var original = await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default); Assert.NotNull(original);
            Assert.Equal(f.Bytes[1], await disk.ReadAsync(Receipt(original.Files[1]), default));
            var retried = await Service(f, disk).StoreAsync(f.Actor, Request(f));
            Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, retried.Outcome);
            Assert.Equal(original.Files.Select(x => x.Id), retried.VerifiedAttempt!.Files.Select(x => x.Id));
            Assert.Equal(false, await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s1'"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    private static SignatureGroupStorageRequest Request(Fixture f) => new(f.Plan.AttemptId, f.School, f.Plan.RequirementRevision,
        f.Plan.SummaryEtag, f.Bytes.Select((b, i) => new SignatureGroupFile(f.Plan.Files[i].DisplayName, f.Plan.Files[i].ContentType, b)).ToArray());
    private static SignatureGroupStorageService Service(Fixture f, ISignatureFileStore files)
        => new(new(new UploadAccess(f.School)), f.Journal, files, TimeSpan.FromSeconds(5));
    private static StoredSignatureFile Receipt(ReservedSignatureFile file) => new(file.Id, file.File.SizeBytes, file.File.Sha256);
    private static async Task<IReadOnlyList<JsonElement>> Observations(Fixture f)
    {
        await using var c = await f.Database.OpenAsync();
        using var cmd = new SqlCommand("SELECT Reason FROM verification.AuditEvent WHERE Operation='StoreSignatureFiles' AND RequestId=@id ORDER BY OccurredAtUtc,AuditId", c);
        cmd.Parameters.AddWithValue("@id", f.Plan.AttemptId); await using var r = await cmd.ExecuteReaderAsync(); var items = new List<JsonElement>();
        while (await r.ReadAsync()) { using var json = JsonDocument.Parse(r.GetString(0)); items.Add(json.RootElement.Clone()); }
        return items;
    }
    private sealed class UploadAccess(string school) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
            => Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"], [new(BusinessRole.School, VerificationOperation.UploadSignature, school, true)]));
    }
    private sealed class StorageFault(ISignatureFileStore inner, bool failSecond = false, Action? cancelAfterSecond = null) : ISignatureFileStore
    {
        private int writes;
        public async Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken ct)
        {
            var current = ++writes;
            if (current == 2 && failSecond) throw new IOException("Synthetic second-file failure");
            var receipt = await inner.SaveAsync(id, content, ct);
            if (current == 2) { cancelAfterSecond?.Invoke(); ct.ThrowIfCancellationRequested(); }
            return receipt;
        }
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct) => inner.ReadAsync(expected, ct);
    }
}
