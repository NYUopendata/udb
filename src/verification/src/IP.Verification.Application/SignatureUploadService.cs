using System.Security.Cryptography;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Application;

public sealed record SignatureUploadRequest(string SchoolName, long SignatureRequirementRevision, string SummaryEtag,
    IReadOnlyList<SignatureGroupFile> Files, Guid? RequestId);
public enum SignatureUploadOutcome
{
    Success, InvalidRequest, Denied, AccessUnavailable, RequestIdReused, NotFound, DataUnavailable, SummaryOutdated,
    ChecksIncomplete, SignatureNotApplicable, PeriodNotOpen, PeriodClosed, PostUploadPolicyRequired,
    PersistenceUnavailable, FilesUnavailable, FileIntegrityMismatch, FileConflict, FileCleanupRequired
}
public sealed record SignatureUploadResult(SignatureUploadOutcome Outcome, SignatureSubmissionReceipt? Receipt = null,
    IReadOnlyList<ReservedSignatureFile>? Files = null, bool Replayed = false, bool IsCurrent = false);

public sealed class SignatureUploadService(ResourceAuthorizer authorizer, ISignatureUploadRequestJournal requests,
    SignatureGroupStorageService storage, ISignatureSubmissionRepository submissions)
{
    public async Task<SignatureUploadResult> UploadAsync(VerificationActor actor, SignatureUploadRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request); cancellationToken.ThrowIfCancellationRequested();
        SignatureUploadRequestPlan plan; VerificationTarget target; SignatureGroupFile[] input;
        try
        {
            target = SignatureUploadPlanValidation.ValidateScope(actor, request.SchoolName, Guid.NewGuid());
            if (request.RequestId is Guid id && (id.ToString("D")[14] != '4' || !"89ab".Contains(id.ToString("D")[19])))
                return new(SignatureUploadOutcome.InvalidRequest);
            if (request.Files is null || request.Files.Count is < 1 or > SignatureUploadLimits.MaximumFiles)
                return new(SignatureUploadOutcome.InvalidRequest);
            input = request.Files.ToArray();
            if (input.Any(x => x is null) || SignatureUploadLimits.Validate(input.Select(x => x.Content).ToArray()) != SignatureUploadLimitFailure.None)
                return new(SignatureUploadOutcome.InvalidRequest);
            // Business rule: uploaded file names must not contain emoji (EmojiTextPolicy).
            foreach (var file in input)
                if (EmojiTextPolicy.ContainsEmoji(file.DisplayName)) return new(SignatureUploadOutcome.InvalidRequest);
            // Own bytes and the ordered list before the first await. Public size/hash declarations are never accepted.
            var owned = new SignatureGroupFile[input.Length];
            for (var i = 0; i < input.Length; i++)
                owned[i] = input[i] with { Content = input[i].Content.ToArray() };
            input = owned;
            var filePlans = new SignatureUploadFilePlan[input.Length];
            for (var i = 0; i < input.Length; i++)
            {
                var file = input[i];
                filePlans[i] = new(file.DisplayName, file.ContentType, file.Content.Length,
                    Convert.ToHexString(SHA256.HashData(file.Content.Span)));
            }
            var copied = SignatureUploadPlanValidation.Copy(actor, new(Guid.NewGuid(), request.SchoolName,
                request.SignatureRequirementRevision, request.SummaryEtag, filePlans));
            plan = new(copied.SchoolName, copied.RequirementRevision, copied.SummaryEtag, copied.Files, request.RequestId);
        }
        catch (ArgumentException) { return new(SignatureUploadOutcome.InvalidRequest); }

        var access = await authorizer.AuthorizeAsync(actor, VerificationOperation.UploadSignature, target, cancellationToken);
        if (access.Status != AccessStatus.Allowed)
            return new(access.Status == AccessStatus.Unavailable ? SignatureUploadOutcome.AccessUnavailable : SignatureUploadOutcome.Denied);
        try
        {
            var found = await requests.FindRequestAsync(actor, plan, cancellationToken);
            if (found?.Status == SignatureUploadPrepareStatus.Conflict) return new(SignatureUploadOutcome.RequestIdReused);
            if (found is not null && (found.Status != SignatureUploadPrepareStatus.Existing || !Matches(found.Attempt, actor, plan)))
                return new(SignatureUploadOutcome.DataUnavailable);
            // A successful old request reuses its receipt, while the repository checks whether it is still current.
            var inspection = await submissions.InspectAsync(actor,
                new(plan.SchoolName, plan.RequirementRevision, plan.SummaryEtag, found?.Attempt?.AttemptId), cancellationToken);
            if (inspection.Status == SignatureSubmissionCommitStatus.Replayed)
                return Success(inspection, found?.Attempt, actor);
            if (inspection.Status != SignatureSubmissionCommitStatus.ReadyToStore) return new(Outcome(inspection.Status));

            var prepared = found ?? await requests.PrepareRequestAsync(actor, plan, cancellationToken);
            if (prepared.Status == SignatureUploadPrepareStatus.Conflict) return new(SignatureUploadOutcome.RequestIdReused);
            if (prepared.Status == SignatureUploadPrepareStatus.SchoolNotFound) return new(SignatureUploadOutcome.NotFound);
            if (prepared.Status is not (SignatureUploadPrepareStatus.Created or SignatureUploadPrepareStatus.Existing)
                || !Matches(prepared.Attempt, actor, plan)) return new(SignatureUploadOutcome.DataUnavailable);
            var attempt = prepared.Attempt!;
            var stored = await storage.StoreAsync(actor, new(attempt.AttemptId, plan.SchoolName,
                plan.RequirementRevision, plan.SummaryEtag, input), cancellationToken);
            if (stored.Outcome != SignatureGroupStorageOutcome.FilesVerified) return new(stored.Outcome switch
            {
                SignatureGroupStorageOutcome.Denied => SignatureUploadOutcome.Denied,
                SignatureGroupStorageOutcome.AccessUnavailable => SignatureUploadOutcome.AccessUnavailable,
                SignatureGroupStorageOutcome.SchoolNotFound => SignatureUploadOutcome.NotFound,
                SignatureGroupStorageOutcome.JournalUnavailable => SignatureUploadOutcome.PersistenceUnavailable,
                SignatureGroupStorageOutcome.FileUnavailable => SignatureUploadOutcome.FilesUnavailable,
                SignatureGroupStorageOutcome.IntegrityMismatch => SignatureUploadOutcome.FileIntegrityMismatch,
                SignatureGroupStorageOutcome.ContentConflict => SignatureUploadOutcome.FileConflict,
                SignatureGroupStorageOutcome.CleanupRequired => SignatureUploadOutcome.FileCleanupRequired,
                _ => SignatureUploadOutcome.DataUnavailable
            });
            var committed = await submissions.CommitAsync(actor, new(plan.SchoolName, attempt.AttemptId), cancellationToken);
            return committed.Status is SignatureSubmissionCommitStatus.Committed or SignatureSubmissionCommitStatus.Replayed
                ? Success(committed, attempt, actor) : new(Outcome(committed.Status));
        }
        catch (VerificationPersistenceUnavailableException)
        { cancellationToken.ThrowIfCancellationRequested(); return new(SignatureUploadOutcome.PersistenceUnavailable); }
    }

    private static bool Matches(PreparedSignatureUpload? a, VerificationActor actor, SignatureUploadRequestPlan plan)
    {
        if (a is null || a.FormatVersion != 1 || a.AttemptId == Guid.Empty || a.SchoolName != plan.SchoolName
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

    private static SignatureUploadResult Success(SignatureSubmissionCommitResult result, PreparedSignatureUpload? a, VerificationActor actor)
    {
        var r = result.Receipt;
        if (a is null || r is null || r.AttemptId != a.AttemptId || r.RequirementRevision != a.RequirementRevision
            || r.SummaryEtag != a.SummaryEtag || r.Actor.Issuer != actor.Issuer || r.Actor.Subject != actor.Subject
            || !r.Name.StartsWith(a.SchoolName + "/signatureSubmissions/", StringComparison.Ordinal)) return new(SignatureUploadOutcome.DataUnavailable);
        return new(SignatureUploadOutcome.Success, r, Array.AsReadOnly(a.Files.ToArray()),
            result.Status == SignatureSubmissionCommitStatus.Replayed, result.IsCurrent);
    }

    private static SignatureUploadOutcome Outcome(SignatureSubmissionCommitStatus status) => status switch
    {
        SignatureSubmissionCommitStatus.Denied => SignatureUploadOutcome.Denied,
        SignatureSubmissionCommitStatus.AccessUnavailable => SignatureUploadOutcome.AccessUnavailable,
        SignatureSubmissionCommitStatus.NotFound => SignatureUploadOutcome.NotFound,
        SignatureSubmissionCommitStatus.SummaryOutdated => SignatureUploadOutcome.SummaryOutdated,
        SignatureSubmissionCommitStatus.ChecksIncomplete => SignatureUploadOutcome.ChecksIncomplete,
        SignatureSubmissionCommitStatus.SignatureNotApplicable => SignatureUploadOutcome.SignatureNotApplicable,
        SignatureSubmissionCommitStatus.PeriodNotOpen => SignatureUploadOutcome.PeriodNotOpen,
        SignatureSubmissionCommitStatus.PeriodClosed => SignatureUploadOutcome.PeriodClosed,
        SignatureSubmissionCommitStatus.PostUploadPolicyRequired => SignatureUploadOutcome.PostUploadPolicyRequired,
        SignatureSubmissionCommitStatus.FilesUnavailable => SignatureUploadOutcome.FilesUnavailable,
        SignatureSubmissionCommitStatus.FileIntegrityMismatch => SignatureUploadOutcome.FileIntegrityMismatch,
        SignatureSubmissionCommitStatus.InvalidRequest => SignatureUploadOutcome.InvalidRequest,
        _ => SignatureUploadOutcome.DataUnavailable
    };
}
