using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

public sealed record SignatureUploadFilePlan(string DisplayName, string ContentType, int SizeBytes, string Sha256);
// AttemptId is internal and server-owned. Public requestId remains optional; its mapping is a separate concern.
public sealed record SignatureUploadPlan(Guid AttemptId, string SchoolName, long RequirementRevision,
    string SummaryEtag, IReadOnlyList<SignatureUploadFilePlan> Files);
public sealed record ReservedSignatureFile(Guid Id, SignatureUploadFilePlan File);
public sealed record PreparedSignatureUpload(int FormatVersion, Guid AttemptId, string SchoolName,
    long RequirementRevision, string SummaryEtag, VerificationActor Actor, DateTimeOffset CreatedAt,
    IReadOnlyList<ReservedSignatureFile> Files);
public enum SignatureUploadPrepareStatus { Created, Existing, Conflict, SchoolNotFound }
public sealed record SignatureUploadPrepareResult(SignatureUploadPrepareStatus Status, PreparedSignatureUpload? Attempt = null);

public interface ISignatureUploadJournal
{
    // Current authorization and eligibility are required upstream; this only reserves immutable identities.
    // Await the committed reservation before writing any file. Preparation does not lock or complete a school.
    Task<SignatureUploadPrepareResult> PrepareAsync(VerificationActor actor, SignatureUploadPlan plan, CancellationToken cancellationToken);
    Task<SignatureStorageRecordStatus> RecordStorageAsync(VerificationActor actor, PreparedSignatureUpload attempt,
        SignatureStorageObservation observation, CancellationToken cancellationToken);
    Task<PreparedSignatureUpload?> FindAsync(VerificationActor actor, string schoolName, Guid attemptId, CancellationToken cancellationToken);
}

public static class SignatureUploadPlanValidation
{
    public static SignatureUploadPlan Copy(VerificationActor actor, SignatureUploadPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ValidateScope(actor, plan.SchoolName, plan.AttemptId);
        if (plan.RequirementRevision <= 0 || !Text(plan.SummaryEtag) || plan.Files is null)
            throw new ArgumentException("Invalid signature upload plan.");
        var files = plan.Files.ToArray();
        if (files.Length is < 1 or > SignatureUploadLimits.MaximumFiles) throw new ArgumentException("Invalid signature upload file count.");
        long size = 0;
        foreach (var file in files)
        {
            if (file is null || !Text(file.DisplayName) || !Text(file.ContentType)
                || file.SizeBytes is <= 0 or > SignatureUploadLimits.MaximumFileBytes
                || file.Sha256 is not { Length: 64 } || !file.Sha256.All(Uri.IsHexDigit))
                throw new ArgumentException("Invalid signature upload file metadata.");
            size += file.SizeBytes;
        }
        if (size > SignatureUploadLimits.MaximumGroupBytes) throw new ArgumentException("Signature upload group is too large.");
        var normalized = new SignatureUploadFilePlan[files.Length];
        for (var i = 0; i < files.Length; i++)
            normalized[i] = files[i] with { Sha256 = files[i].Sha256.ToUpperInvariant() };
        return plan with { Files = normalized };
    }

    public static VerificationTarget ValidateScope(VerificationActor actor, string schoolName, Guid attemptId)
    {
        if (actor is null || actor.Subject == Guid.Empty || !Text(actor.Issuer) || !Text(actor.LegacyUserKey)
            || attemptId == Guid.Empty || !VerificationTarget.TryParse(schoolName, out var school)
            || school!.Kind != VerificationTargetKind.SchoolVerification) throw new ArgumentException("Invalid signature upload scope.");
        return school;
    }

    private static bool Text(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        for (var i = 0; i < value.Length; i++)
        {
            if (!char.IsSurrogate(value[i])) continue;
            if (!char.IsHighSurrogate(value[i]) || i + 1 == value.Length || !char.IsLowSurrogate(value[i + 1]))
                return false;
            i++;
        }
        return true;
    }
}
