using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Trusted execution boundary, not client input. Rejections originate in current Application
// authorization; persistence still validates original input, identity, journal and version.
public sealed record BatchItemExecutionRequest(string Name, int Index, long ExpectedRevision, BatchItemFailure? Rejection = null);
public enum BatchItemExecutionStatus
{
    Applied, AlreadyTerminal, NotFound, InvalidRequest, IdentityMismatch, JournalCorrupt,
    VersionConflict, OperationStopped, OutcomeUnknown
}
public sealed record BatchItemExecutionResult(BatchItemExecutionStatus Status, BatchOperationSnapshot? Operation = null);
public interface IBatchItemExecutor
{
    Task<BatchItemExecutionResult> ExecuteAsync(VerificationActor actor, BatchItemExecutionRequest request,
        CancellationToken cancellationToken = default);
}

// Runs one authorized original item, with fenced reconciliation of recognized storage faults.
// Unknown outcomes never become an inferred rollback or an automatic command retry.
public interface IBatchItemRunner
{
    Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request,
        CancellationToken cancellationToken = default);
}
