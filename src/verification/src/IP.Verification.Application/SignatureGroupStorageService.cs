using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

// Internal storage coordination; final school eligibility and submission remain a separate transaction.
public sealed class SignatureGroupStorageService
{
    private readonly ResourceAuthorizer authorizer;
    private readonly ISignatureUploadJournal journal;
    private readonly ISignatureFileStore files;
    private readonly TimeSpan observationWriteTimeout;

    public SignatureGroupStorageService(ResourceAuthorizer authorizer, ISignatureUploadJournal journal,
        ISignatureFileStore files, TimeSpan observationWriteTimeout)
    {
        if (observationWriteTimeout <= TimeSpan.Zero || observationWriteTimeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(observationWriteTimeout));
        this.authorizer = authorizer; this.journal = journal; this.files = files;
        this.observationWriteTimeout = observationWriteTimeout;
    }

    public async Task<SignatureGroupStorageResult> StoreAsync(VerificationActor actor, SignatureGroupStorageRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        var runId = Guid.NewGuid();
        SignatureGroupStorageResult Result(SignatureGroupStorageOutcome outcome, PreparedSignatureUpload? verified = null,
            Guid? failed = null, Guid? temporary = null) => new(outcome, request.AttemptId, runId, verified, failed, temporary);
        SignatureUploadPlan plan; VerificationTarget school; byte[][] contents;
        try
        {
            school = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, request.AttemptId);
            if (request.Files is null || request.Files.Count is < 1 or > SignatureUploadLimits.MaximumFiles)
                return Result(SignatureGroupStorageOutcome.InvalidRequest);
            var input = request.Files.ToArray();
            if (input.Any(x => x is null) || SignatureUploadLimits.Validate(input.Select(x => x.Content).ToArray()) != SignatureUploadLimitFailure.None)
                return Result(SignatureGroupStorageOutcome.InvalidRequest);
            // Own all bytes before the first await; callers cannot change data after a manifest is committed.
            contents = input.Select(x => x.Content.ToArray()).ToArray();
            plan = SignatureUploadPlanValidation.Copy(actor, new(request.AttemptId, request.SchoolName, request.RequirementRevision,
                request.SummaryEtag, input.Select((x, i) => new SignatureUploadFilePlan(x.DisplayName, x.ContentType,
                    contents[i].Length, Hash(contents[i]))).ToArray()));
        }
        catch (ArgumentException) { return Result(SignatureGroupStorageOutcome.InvalidRequest); }
        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.UploadSignature, school, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Result(AccessOutcome(access.Status));
        SignatureUploadPrepareResult prepared;
        try { prepared = await journal.PrepareAsync(actor, plan, cancellationToken); }
        catch (VerificationPersistenceUnavailableException) { return Result(SignatureGroupStorageOutcome.JournalUnavailable); }
        if (prepared.Status == SignatureUploadPrepareStatus.Conflict) return Result(SignatureGroupStorageOutcome.PreparationConflict);
        if (prepared.Status == SignatureUploadPrepareStatus.SchoolNotFound) return Result(SignatureGroupStorageOutcome.SchoolNotFound);
        var attempt = prepared.Attempt;
        if (prepared.Status is not (SignatureUploadPrepareStatus.Created or SignatureUploadPrepareStatus.Existing)
            || !Matches(attempt, actor, plan)) return Result(SignatureGroupStorageOutcome.JournalInvalid);
        // Copy the collection from the provider before any subsequent await.
        attempt = attempt! with { Files = attempt!.Files.ToArray() };
        Guid? currentFile = null; Guid? temporaryId = null;
        var outcome = SignatureStorageOutcome.FilesVerified;
        try
        {
            for (var i = 0; i < attempt.Files.Count; i++)
            {
                var file = attempt.Files[i]; currentFile = file.Id;
                var actual = await files.SaveAsync(file.Id, contents[i], cancellationToken);
                if (actual != Receipt(file)) throw new SignatureFileIntegrityException();
            }
            foreach (var file in attempt.Files)
            {
                currentFile = file.Id;
                var bytes = await files.ReadAsync(Receipt(file), cancellationToken);
                if (bytes is null) throw new IOException("Signature file unavailable after save.");
                if (bytes.Length != file.File.SizeBytes || Hash(bytes) != file.File.Sha256) throw new SignatureFileIntegrityException();
            }
            currentFile = null;
        }
        catch (OperationCanceledException)
        {
            try { await Record(SignatureStorageOutcome.Cancelled); }
            catch (Exception e) { throw new OperationCanceledException("Upload cancelled; storage observation could not be committed.", e, cancellationToken); }
            throw;
        }
        catch (SignatureFileCleanupException e) { outcome = SignatureStorageOutcome.CleanupRequired; temporaryId = e.TemporaryId; }
        catch (SignatureFileConflictException) { outcome = SignatureStorageOutcome.ContentConflict; }
        catch (SignatureFileIntegrityException) { outcome = SignatureStorageOutcome.IntegrityMismatch; }
        catch (IOException) { outcome = SignatureStorageOutcome.Unavailable; }
        catch (Exception error)
        {
            try { await Record(SignatureStorageOutcome.UnexpectedFailure); }
            catch (Exception recordError) { throw new AggregateException("Storage and observation failed; reconcile the durable manifest.", error, recordError); }
            throw;
        }
        SignatureStorageRecordStatus recorded;
        try { recorded = await Record(outcome); }
        catch (VerificationPersistenceUnavailableException) { return Result(SignatureGroupStorageOutcome.JournalUnavailable); }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { return Result(SignatureGroupStorageOutcome.JournalUnavailable); }
        if (recorded is not (SignatureStorageRecordStatus.Stored or SignatureStorageRecordStatus.Existing))
            return Result(SignatureGroupStorageOutcome.JournalInvalid);
        access = await authorizer.AuthorizeAsync(actor, VerificationOperation.UploadSignature, school, cancellationToken);
        if (access.Status != AccessStatus.Allowed) return Result(AccessOutcome(access.Status));
        return outcome switch
        {
            SignatureStorageOutcome.FilesVerified => Result(SignatureGroupStorageOutcome.FilesVerified, attempt),
            SignatureStorageOutcome.ContentConflict => Result(SignatureGroupStorageOutcome.ContentConflict, failed: currentFile),
            SignatureStorageOutcome.IntegrityMismatch => Result(SignatureGroupStorageOutcome.IntegrityMismatch, failed: currentFile),
            SignatureStorageOutcome.CleanupRequired => Result(SignatureGroupStorageOutcome.CleanupRequired, failed: currentFile, temporary: temporaryId),
            _ => Result(SignatureGroupStorageOutcome.FileUnavailable, failed: currentFile)
        };

        async Task<SignatureStorageRecordStatus> Record(SignatureStorageOutcome value)
        {
            // Also usable after request cancellation. An unavailable journal never licenses deletion or completion.
            using var timeout = new CancellationTokenSource(observationWriteTimeout);
            return await journal.RecordStorageAsync(actor, attempt, new(runId, value, currentFile, temporaryId), timeout.Token);
        }
    }

    private static SignatureGroupStorageOutcome AccessOutcome(AccessStatus status) => status == AccessStatus.Unavailable
        ? SignatureGroupStorageOutcome.AccessUnavailable : SignatureGroupStorageOutcome.Denied;
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    private static StoredSignatureFile Receipt(ReservedSignatureFile file) => new(file.Id, file.File.SizeBytes, file.File.Sha256);
    private static bool Matches(PreparedSignatureUpload? a, VerificationActor actor, SignatureUploadPlan plan)
    {
        if (a is null || a.FormatVersion != 1 || a.AttemptId != plan.AttemptId || a.SchoolName != plan.SchoolName
            || a.RequirementRevision != plan.RequirementRevision || a.SummaryEtag != plan.SummaryEtag
            || a.Actor is null || a.Actor.Issuer != actor.Issuer || a.Actor.Subject != actor.Subject
            || string.IsNullOrWhiteSpace(a.Actor.LegacyUserKey) || a.CreatedAt == default || a.CreatedAt.Offset != TimeSpan.Zero
            || a.Files is null || a.Files.Count != plan.Files.Count) return false;

        var ids = new HashSet<Guid>();
        for (var i = 0; i < a.Files.Count; i++)
        {
            var file = a.Files[i];
            if (file is null || file.Id == Guid.Empty || file.File is null || !ids.Add(file.Id)
                || !EqualityComparer<SignatureUploadFilePlan>.Default.Equals(file.File, plan.Files[i])) return false;
        }
        return true;
    }
}
