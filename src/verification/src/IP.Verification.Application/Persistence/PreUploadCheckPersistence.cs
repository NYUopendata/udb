using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Internal transaction request. Each invocation still requires current resource authorization upstream.
public sealed record PreUploadCheckWrite(PreUploadCheckCommand Command, Guid? RequestId);
public enum PreUploadCheckWriteStatus
{
    Committed, Replayed, NotFound, DataUnavailable, VersionConflict, DataRevisionConflict,
    RequestIdReused, PeriodNotOpen, PeriodClosed, ReportClosed, PostUploadPolicyRequired, CheckNotCompleted,
    // Valid API input the durable store cannot hold exactly (e.g. legacy UTF-16 column width); never truncated.
    InvalidRequest
}
// Historical receipt, not a new read of current state. Format protects against incompatible old receipts.
public sealed record PersistedCheckMutation(int FormatVersion, PreUploadCheckOperation Operation, ReportCheckView Resource,
    long RequirementRevision, VerificationActor Actor, DateTimeOffset UpdateTime);
public sealed record PreUploadCheckWriteResult(PreUploadCheckWriteStatus Status, PersistedCheckMutation? Receipt = null);
public interface IPreUploadCheckRepository
{
    // Receipt, target/current response, school requirement version and actual-actor audit commit together.
    // Unknown/previously submitted school histories cannot use this pre-upload workflow.
    Task<PreUploadCheckWriteResult> ExecuteAsync(VerificationActor actor, PreUploadCheckWrite request,
        CancellationToken cancellationToken = default);
}
