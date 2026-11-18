using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Catalog;

// This is a trust boundary, not a request DTO. A production implementation must
// independently prove the exact source batch was committed and is visible to checks.
// No production implementation or API registration exists while Q02/X03 remain open.
public interface ISourceChangeBatchAuthority
{
    Task<CommittedVisibleSourceChangeBatch?> ReadCommittedVisibleAsync(string sourceSystem,
        string sourceBatchId, CancellationToken cancellationToken);
}

public sealed record CommittedVisibleSourceChangeBatch(string SourceSystem, string SourceBatchId,
    string Parent, VerificationActor Actor, byte[] SourceEvidenceSha256, int ExpectedPairCount,
    IReadOnlyList<SourceChangeCandidate> Changes);

public enum SourceChangeApplyStatus
{
    Committed, Replayed, SourceUnavailable, InvalidSourceEvidence, BatchIdReused,
    Stale, PeriodNotOpen, PeriodClosed, DataUnavailable
}

public sealed record SourceChangeApplyResult(SourceChangeApplyStatus Status, Guid? ReceiptId = null,
    int AppliedPairCount = 0);
