using IP.Verification.Application.Authorization;

namespace IP.Verification.Application.Persistence;

// Internal scan position, never accepted through HTTP and never an authorization grant.
// Raw persisted keys allow a corrupt record to be bypassed without losing later candidates.
public sealed record BatchWorkCursor(string Period, string School, string Operation);
public sealed record BatchWorkCandidate(string Name, VerificationActor OriginalActor);
public sealed record BatchWorkPage(IReadOnlyList<BatchWorkCandidate> Candidates, BatchWorkCursor? NextCursor, int UnavailableCount);
public interface IBatchWorkSource
{
    // Discover bounded existing running journals with pending items. Before returning a
    // candidate, validate its full journal while holding the shared school transaction lock.
    Task<BatchWorkPage> ReadAsync(BatchWorkCursor? after, int limit, CancellationToken cancellationToken);
}
