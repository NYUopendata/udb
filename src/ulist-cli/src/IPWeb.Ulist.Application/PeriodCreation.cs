namespace IPWeb.Ulist.Application;

public sealed record PeriodCreateRequest(int Year, int? Semester = null, bool Commit = false, string Operator = "Robot")
{
    public IReadOnlyList<int> Semesters => Semester is int value ? [value] : [0, 1, 2];
    public void Validate()
    {
        if (Year < 0 || Semester is < 0 or > 2 || string.IsNullOrEmpty(Operator) || Operator.Length > 12 ||
            Operator.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('_' or '-' or '.')))
            throw new ArgumentException("InvalidPeriodCreateRequest");
    }
}

public sealed record PeriodChange(int Semester, string? PeriodKey, string Status);
public sealed record PeriodCreateResult(string Status, bool Committed, string Database, int Year,
    int Created, string Operator, IReadOnlyList<PeriodChange> Periods);
public sealed class PeriodConflictException(string code) : Exception(code);
public sealed class PeriodCommitUnknownException : Exception;
public interface IPeriodStore
{
    Task<PeriodCreateResult> CreateAsync(PeriodCreateRequest request, CancellationToken cancellationToken = default);
}
