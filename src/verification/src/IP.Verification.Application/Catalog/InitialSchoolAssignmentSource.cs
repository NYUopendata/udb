namespace IP.Verification.Application.Catalog;

// Server-owned, complete first-stage snapshot, independent of the caller's readable subset.
// Implementations must resolve authoritative school/report identities; counts are completeness declarations.
public sealed record InitialReportAssignment(string ReportConfigName, string ReportConfigETag,
    string ReportId, string DataRevision);
public sealed record InitialSchoolAssignment(string Name, string StatisticalCode, int ExpectedReportCount,
    IReadOnlyList<InitialReportAssignment> Reports);
public sealed record InitialSchoolAssignmentPlan(string Parent, string SourceRevision, DateTimeOffset ObservedAt,
    string FirstStageETag, int ExpectedSchoolCount, IReadOnlyList<InitialSchoolAssignment> Schools);
public interface IInitialSchoolAssignmentSource
{
    Task<InitialSchoolAssignmentPlan?> ReadAsync(string parent, CancellationToken cancellationToken);
}
public sealed class InitialSchoolAssignmentSourceUnavailableException : Exception
{
    public InitialSchoolAssignmentSourceUnavailableException() : base("Initial school assignment source is unavailable.") { }
}
public sealed class UnconfiguredInitialSchoolAssignmentSource : IInitialSchoolAssignmentSource
{
    public Task<InitialSchoolAssignmentPlan?> ReadAsync(string parent, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        throw new InitialSchoolAssignmentSourceUnavailableException();
    }
}
public sealed class InitialSchoolAssignmentPolicy
{
    public InitialSchoolAssignmentPolicy(TimeSpan maximumSourceAge)
    {
        if (maximumSourceAge <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(maximumSourceAge));
        MaximumSourceAge = maximumSourceAge;
    }
    public TimeSpan MaximumSourceAge { get; }
}
