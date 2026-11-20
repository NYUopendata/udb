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
    public async Task Storage_second_file_failure_retains_partial_files_without_completing_school()
    {
        await using var f = await Fixture.Create();
        using var files = new StorageDirectory();
        var before = await f.SchoolState();

        var failed = await Service(f, new StorageFault(files.Store, failSecond: true)).StoreAsync(f.Actor, Request(f));
        var original = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;
        var firstFile = await files.Store.ReadAsync(Receipt(original.Files[0]), default);
        var secondFile = await files.Store.ReadAsync(Receipt(original.Files[1]), default);
        var events = await Observations(f);
        var after = await f.SchoolState();
        var evidenceCount = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period");

        Assert.Equal(SignatureGroupStorageOutcome.FileUnavailable, failed.Outcome);
        Assert.Null(failed.VerifiedAttempt);
        Assert.Equal(f.Bytes[0], firstFile);
        Assert.Null(secondFile);
        var observation = Assert.Single(events);
        Assert.Equal("Unavailable", observation.GetProperty("outcome").GetString());
        Assert.Equal(original.Files[1].Id, observation.GetProperty("failedFileId").GetGuid());
        Assert.Equal(before, after);
        Assert.Equal(0, evidenceCount);
    }

    [Fact]
    public async Task Storage_retry_after_partial_failure_reuses_reserved_files_without_completing_school()
    {
        await using var f = await Fixture.Create();
        using var files = new StorageDirectory();
        var before = await f.SchoolState();
        await Service(f, new StorageFault(files.Store, failSecond: true)).StoreAsync(f.Actor, Request(f));
        var original = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;

        var recovered = await Service(f, files.Store).StoreAsync(f.Actor, Request(f));
        var events = await Observations(f);
        var after = await f.SchoolState();
        var attemptCount = await f.Count();
        var evidenceCount = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period");

        Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, recovered.Outcome);
        Assert.Equal(original.Files.Select(x => x.Id), recovered.VerifiedAttempt!.Files.Select(x => x.Id));
        Assert.Equal(new[] { "Unavailable", "FilesVerified" }, events.Select(x => x.GetProperty("outcome").GetString()));
        Assert.Equal(before, after);
        Assert.Equal(1, attemptCount);
        Assert.Equal(0, evidenceCount);
    }

    [Fact]
    public async Task Storage_observation_replay_preserves_original_event_after_school_revision_changes()
    {
        await using var f = await Fixture.Create();
        var prepared = (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Attempt!;
        var observation = new SignatureStorageObservation(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified);
        await f.Journal.RecordStorageAsync(f.Actor, prepared, observation, default);
        var original = (await Observations(f))[0].GetRawText();
        await f.Execute("UPDATE verification.SchoolVerification SET RequirementRevision=RequirementRevision+1 WHERE PeriodId=@period AND SchoolId='s1'");

        var replay = await f.Journal.RecordStorageAsync(f.Actor, prepared, observation, default);
        var events = await Observations(f);

        Assert.Equal(SignatureStorageRecordStatus.Existing, replay);
        Assert.Equal(original, Assert.Single(events).GetRawText());
    }

    [Fact]
    public async Task Storage_observation_run_id_cannot_be_rebound_to_a_different_outcome()
    {
        await using var f = await Fixture.Create();
        var prepared = (await f.Journal.PrepareAsync(f.Actor, f.Plan, default)).Attempt!;
        var observation = new SignatureStorageObservation(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified);
        await f.Journal.RecordStorageAsync(f.Actor, prepared, observation, default);
        var original = (await Observations(f))[0].GetRawText();
        var altered = observation with { Outcome = SignatureStorageOutcome.Unavailable, FailedFileId = prepared.Files[0].Id };

        var conflict = await f.Journal.RecordStorageAsync(f.Actor, prepared, altered, default);
        var events = await Observations(f);

        Assert.Equal(SignatureStorageRecordStatus.Conflict, conflict);
        Assert.Equal(original, Assert.Single(events).GetRawText());
    }

    [Fact]
    public async Task Storage_audit_failure_keeps_saved_files_but_does_not_report_verified()
    {
        await using var f = await Fixture.Create();
        using var files = new StorageDirectory();
        await using var fault = await StorageAuditFault.Create(f);
        var before = await f.SchoolState();

        var error = await Record.ExceptionAsync(() => Service(f, files.Store).StoreAsync(f.Actor, Request(f)));
        var events = await Observations(f);
        var after = await f.SchoolState();
        var prepared = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;
        var saved = await files.Store.ReadAsync(Receipt(prepared.Files[1]), default);

        var sql = Assert.IsType<SqlException>(error);
        Assert.Contains(sql.Errors.Cast<SqlError>(), x => x.Number == 51045);
        Assert.Empty(events);
        Assert.Equal(before, after);
        Assert.Equal(f.Bytes[1], saved);
    }

    [Fact]
    public async Task Storage_retry_after_audit_failure_verifies_original_saved_files()
    {
        await using var f = await Fixture.Create();
        using var files = new StorageDirectory();
        await using (var fault = await StorageAuditFault.Create(f))
            await Record.ExceptionAsync(() => Service(f, files.Store).StoreAsync(f.Actor, Request(f)));
        var prepared = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;

        var retried = await Service(f, files.Store).StoreAsync(f.Actor, Request(f));
        var events = await Observations(f);

        Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, retried.Outcome);
        Assert.Equal(prepared.Files.Select(x => x.Id), retried.VerifiedAttempt!.Files.Select(x => x.Id));
        Assert.Equal("FilesVerified", Assert.Single(events).GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Storage_cancellation_after_save_preserves_files_and_records_cancellation()
    {
        await using var f = await Fixture.Create();
        using var stop = new CancellationTokenSource();
        using var files = new StorageDirectory();

        var error = await Record.ExceptionAsync(() => Service(f, new StorageFault(files.Store, cancelAfterSecond: stop.Cancel))
            .StoreAsync(f.Actor, Request(f), stop.Token));
        var events = await Observations(f);
        var original = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;
        var saved = await files.Store.ReadAsync(Receipt(original.Files[1]), default);

        Assert.IsAssignableFrom<OperationCanceledException>(error);
        Assert.Equal("Cancelled", Assert.Single(events).GetProperty("outcome").GetString());
        Assert.Equal(f.Bytes[1], saved);
    }

    [Fact]
    public async Task Storage_retry_after_cancellation_reuses_files_without_submitting_signature()
    {
        await using var f = await Fixture.Create();
        using var stop = new CancellationTokenSource();
        using var files = new StorageDirectory();
        await Record.ExceptionAsync(() => Service(f, new StorageFault(files.Store, cancelAfterSecond: stop.Cancel))
            .StoreAsync(f.Actor, Request(f), stop.Token));
        var original = (await f.Journal.FindAsync(f.Actor, f.School, f.Plan.AttemptId, default))!;

        var retried = await Service(f, files.Store).StoreAsync(f.Actor, Request(f));
        var events = await Observations(f);
        var submitted = await f.Scalar("SELECT HasSubmittedSignature FROM verification.SchoolVerification WHERE PeriodId=@period AND SchoolId='s1'");

        Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, retried.Outcome);
        Assert.Equal(original.Files.Select(x => x.Id), retried.VerifiedAttempt!.Files.Select(x => x.Id));
        Assert.Equal(new[] { "Cancelled", "FilesVerified" }, events.Select(x => x.GetProperty("outcome").GetString()));
        Assert.Equal(false, submitted);
    }

    private sealed class StorageDirectory : IDisposable
    {
        private readonly string root = Path.Combine(Path.GetTempPath(), "verification-group-" + Guid.NewGuid().ToString("N"));
        public LocalSignatureFileStore Store { get; }
        public StorageDirectory() => Store = new(root);
        public void Dispose()
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    private sealed class StorageAuditFault(Fixture fixture) : IAsyncDisposable
    {
        public static async Task<StorageAuditFault> Create(Fixture fixture)
        {
            await fixture.Execute("""
                CREATE TRIGGER verification.wi11_storage_audit_fault ON verification.AuditEvent AFTER INSERT AS
                BEGIN
                    IF EXISTS(SELECT 1 FROM inserted WHERE Operation='StoreSignatureFiles')
                        THROW 51045,'Synthetic storage observation fault',1;
                END
                """);
            return new(fixture);
        }
        public async ValueTask DisposeAsync() => await fixture.Execute("DROP TRIGGER verification.wi11_storage_audit_fault");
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
