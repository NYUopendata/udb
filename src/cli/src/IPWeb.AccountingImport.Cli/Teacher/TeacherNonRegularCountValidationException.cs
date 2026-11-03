namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherNonRegularCountIssue(
    string Source, int SourceRowNumber, IReadOnlyList<string> OriginalCells, string Reason);

public sealed class TeacherNonRegularCountValidationException : IOException
{
    public TeacherNonRegularCountValidationException(string message,
        IEnumerable<TeacherNonRegularCountSourceRow> rows) : base(message)
    {
        Issues = rows.Select(row => new TeacherNonRegularCountIssue(
            row.SourceId, row.OriginalRowNumber, row.OriginalCells, message)).ToArray();
    }

    public IReadOnlyList<TeacherNonRegularCountIssue> Issues { get; }
}
