namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherUnqualifiedAcadDirectorIssue(
    string Source, int SourceRowNumber, IReadOnlyList<string> OriginalCells, string Reason);

public sealed class TeacherUnqualifiedAcadDirectorValidationException : IOException
{
    public TeacherUnqualifiedAcadDirectorValidationException(string message,
        IEnumerable<TeacherUnqualifiedAcadDirectorSourceRow> rows) : base(message)
    {
        Issues = rows.Select(row => new TeacherUnqualifiedAcadDirectorIssue(
            row.SourceId, row.OriginalRowNumber, row.OriginalCells, message)).ToArray();
    }

    public IReadOnlyList<TeacherUnqualifiedAcadDirectorIssue> Issues { get; }
}
