using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

public sealed class SignatureGroupStorageTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private static readonly VerificationActor Actor = new("fixture", Guid.NewGuid(), "fixture-user");

    [Fact]
    public async Task Content_is_frozen_before_journal_io_and_all_files_are_read_back_before_verified_result()
    {
        var f = new Fixture(); f.Journal.BeforePrepare = () => f.Bytes[0][0] = 99;
        var result = await f.Store();
        Assert.Equal(SignatureGroupStorageOutcome.FilesVerified, result.Outcome); Assert.NotNull(result.VerifiedAttempt);
        Assert.Equal(new byte[] { 1, 2 }, f.Files.Saved[result.VerifiedAttempt.Files[0].Id]);
        Assert.Equal(SignatureStorageOutcome.FilesVerified, Assert.Single(f.Journal.Observations).Outcome);
        Assert.Equal(result.RunId, f.Journal.Observations[0].RunId);
    }

    [Fact]
    public async Task Missing_upload_permission_cannot_reserve_or_store_files()
    {
        var f = new Fixture(); f.Access.Grants = [];
        Assert.Equal(SignatureGroupStorageOutcome.Denied, (await f.Store()).Outcome);
        Assert.Null(f.Journal.Attempt); Assert.Empty(f.Files.Saved);
    }

    [Fact]
    public async Task Combined_over_limit_is_rejected_before_journal_and_file_writes()
    {
        var f = new Fixture(); var request = f.Request with { Files = [new("a", "application/octet-stream", new byte[2_097_197]), new("b", "application/octet-stream", new byte[2_097_198])] };
        Assert.Equal(SignatureGroupStorageOutcome.InvalidRequest, (await f.Service.StoreAsync(Actor, request)).Outcome);
        Assert.Null(f.Journal.Attempt); Assert.Empty(f.Files.Saved);
    }

    [Fact]
    public async Task Revocation_during_storage_prevents_returning_verified_attempt()
    {
        var f = new Fixture(); f.Files.OnSave = _ => f.Access.Grants = [];
        var result = await f.Store();
        Assert.Equal(SignatureGroupStorageOutcome.Denied, result.Outcome); Assert.Null(result.VerifiedAttempt);
        Assert.Equal(SignatureStorageOutcome.FilesVerified, Assert.Single(f.Journal.Observations).Outcome);
    }

    [Fact]
    public async Task Journal_returning_another_scope_is_not_used_for_file_writes()
    {
        var f = new Fixture(); f.Journal.Transform = a => a with { SchoolName = School.Replace("s01", "s02") };
        Assert.Equal(SignatureGroupStorageOutcome.JournalInvalid, (await f.Store()).Outcome);
        Assert.Empty(f.Files.Saved);
    }

    [Fact]
    public async Task Mismatched_save_receipt_cannot_certify_the_expected_file()
    {
        var f = new Fixture(); f.Files.ReceiptTransform = receipt => receipt with { Id = Guid.NewGuid() };
        var result = await f.Store();
        Assert.Equal(SignatureGroupStorageOutcome.IntegrityMismatch, result.Outcome); Assert.Null(result.VerifiedAttempt);
        Assert.Equal(f.Journal.Attempt!.Files[0].Id, Assert.Single(f.Journal.Observations).FailedFileId);
    }

    [Theory]
    [InlineData(false, SignatureGroupStorageOutcome.FileUnavailable)]
    [InlineData(true, SignatureGroupStorageOutcome.IntegrityMismatch)]
    public async Task Successful_save_receipts_still_require_readable_matching_bytes(bool corrupt, SignatureGroupStorageOutcome expected)
    {
        var f = new Fixture(); f.Files.ReadTransform = _ => corrupt ? [9, 9] : null;
        var result = await f.Store();
        Assert.Equal(expected, result.Outcome); Assert.Null(result.VerifiedAttempt);
    }

    [Fact]
    public async Task Lost_observation_persistence_never_returns_verified_even_when_all_files_exist()
    {
        var f = new Fixture(); f.Journal.FailObservation = true;
        var result = await f.Store();
        Assert.Equal(SignatureGroupStorageOutcome.JournalUnavailable, result.Outcome); Assert.Null(result.VerifiedAttempt);
        Assert.Equal(new byte[] { 1, 2 }, f.Files.Saved[f.Journal.Attempt!.Files[0].Id]);
    }

    [Fact]
    public async Task Cancellation_is_recorded_with_a_separate_bounded_token_then_propagated()
    {
        var f = new Fixture(); using var stop = new CancellationTokenSource();
        f.Files.OnSave = _ => { stop.Cancel(); stop.Token.ThrowIfCancellationRequested(); };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.StoreAsync(Actor, f.Request, stop.Token));
        Assert.Equal(SignatureStorageOutcome.Cancelled, Assert.Single(f.Journal.Observations).Outcome);
    }

    [Fact]
    public async Task Unexpected_storage_error_is_recorded_without_converting_it_to_a_success()
    {
        var f = new Fixture(); f.Files.OnSave = _ => throw new InvalidOperationException("fixture-provider-error");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => f.Store());
        Assert.Equal("fixture-provider-error", error.Message);
        Assert.Equal(SignatureStorageOutcome.UnexpectedFailure, Assert.Single(f.Journal.Observations).Outcome);
    }

    private sealed class Fixture
    {
        public byte[][] Bytes = [[1, 2], [3]];
        public FakeAccessSource Access = new() { Grants = [new(BusinessRole.School, VerificationOperation.UploadSignature, School, true)] };
        public Journal Journal = new(); public Files Files = new();
        public SignatureGroupStorageRequest Request;
        public SignatureGroupStorageService Service => new(new(Access), Journal, Files, TimeSpan.FromSeconds(5));
        public Fixture() { Request = new(Guid.NewGuid(), School, 1, "summary-v1", Bytes.Select((b, i) => new SignatureGroupFile($"證據-{i}.bin", "application/octet-stream", b)).ToArray()); }
        public Task<SignatureGroupStorageResult> Store() => Service.StoreAsync(Actor, Request);
    }
    private sealed class Journal : ISignatureUploadJournal
    {
        public PreparedSignatureUpload? Attempt; public Action? BeforePrepare; public Func<PreparedSignatureUpload, PreparedSignatureUpload>? Transform;
        public List<SignatureStorageObservation> Observations = []; public bool FailObservation;
        public Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan plan, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); BeforePrepare?.Invoke();
            Attempt = new(1, plan.AttemptId, plan.SchoolName, plan.RequirementRevision, plan.SummaryEtag, actor, DateTimeOffset.UtcNow,
                plan.Files.Select(x => new ReservedSignatureFile(Guid.NewGuid(), x)).ToArray());
            return Task.FromResult(new SignatureUploadPrepareResult(SignatureUploadPrepareStatus.Created, Transform?.Invoke(Attempt) ?? Attempt));
        }
        public Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, string school, Guid id, CancellationToken ct) => Task.FromResult(Attempt);
        public Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor, PreparedSignatureUpload attempt, SignatureStorageObservation observation, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); if (FailObservation) throw new VerificationPersistenceUnavailableException();
            Observations.Add(observation); return Task.FromResult(SignatureStorageRecordStatus.Stored);
        }
    }
    private sealed class Files : ISignatureFileStore
    {
        public Dictionary<Guid, byte[]> Saved = []; public Action<Guid>? OnSave;
        public Func<StoredSignatureFile, StoredSignatureFile>? ReceiptTransform;
        public Func<StoredSignatureFile, byte[]?>? ReadTransform;
        public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); OnSave?.Invoke(id); var bytes = content.ToArray(); Saved[id] = bytes;
            var receipt = new StoredSignatureFile(id, bytes.Length, Convert.ToHexString(SHA256.HashData(bytes)));
            return Task.FromResult(ReceiptTransform?.Invoke(receipt) ?? receipt);
        }
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); return Task.FromResult(ReadTransform is null ? Saved.GetValueOrDefault(expected.Id)?.ToArray() : ReadTransform(expected)); }
    }
}
