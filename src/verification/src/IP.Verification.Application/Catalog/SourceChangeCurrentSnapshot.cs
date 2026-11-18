namespace IP.Verification.Application.Catalog;

// A read-only preflight view. A later write transaction must recheck every revision and
// applicability pointer; this snapshot does not prove source authority or permit edits.
public sealed record SourceChangeCurrentSnapshot(string Parent, long RosterRevision,
    int ExpectedSchoolCount, string RosterSourceRevision, DateTimeOffset ObservedAt,
    IReadOnlyList<CurrentSourceCheck> Checks);

public interface ISourceChangeCurrentRepository
{
    // Null means the full current period assignment cannot be trusted, not an empty period.
    Task<SourceChangeCurrentSnapshot?> ReadAsync(string parent, CancellationToken cancellationToken);
}
