using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Internal accepted request and durable snapshot, never an HTTP DTO or an authorization grant.
public sealed record BatchRespondRequest(string Parent, Guid? RequestId, IReadOnlyList<PreUploadCheckWrite> Requests);
public enum BatchItemState { Pending, Running, Succeeded, Failed }
// StorageRolledBack requires positive rollback evidence. An exception or absent receipt is not proof.
public enum BatchItemFailure
{
    InvalidRequest, Denied, AccessUnavailable, NotFound, DataUnavailable, VersionConflict,
    DataRevisionConflict, RequestIdReused, PeriodNotOpen, PeriodClosed, ReportClosed,
    PostUploadPolicyRequired, StorageRolledBack
}
public sealed record BatchItemJournal(int Index, string Name, BatchItemState State,
    Guid? AttemptId = null, PersistedCheckMutation? Success = null, BatchItemFailure? Failure = null);
public sealed record BatchRespondJournal(int FormatVersion, string Name, long Revision,
    VerificationActor Actor, BatchRespondRequest Request, IReadOnlyList<BatchItemJournal> Items);

// Evidence must be obtained under an exclusive, fenced recovery boundary for this operation/attempt.
// NotCommitted proves no effects AND no surviving writer, not just absence in an expiring receipt store.
public enum BatchReconciliationOutcome { Unknown, NotCommitted, Committed, Failed }
public sealed record BatchItemReconciliation(string OperationName, int Index, Guid AttemptId,
    BatchReconciliationOutcome Outcome, PersistedCheckMutation? Success = null, BatchItemFailure? Failure = null);
public enum BatchRecoveryOutcome { Valid, JournalCorrupt }
public sealed record BatchRecoveryPlan(string OperationName, long ExpectedRevision, IReadOnlyList<BatchItemJournal> Items,
    IReadOnlyList<int> RevalidateBeforeExecution, IReadOnlyList<int> AwaitReconciliation,
    int SucceededCount, int FailedCount, int PendingCount, bool NormallyCompleted);
public sealed record BatchRecoveryDecision(BatchRecoveryOutcome Outcome, BatchRecoveryPlan? Plan = null);
