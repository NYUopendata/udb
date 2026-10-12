namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherWorkingAfterRetirementValidationException : Exception
{
    public TeacherWorkingAfterRetirementValidationException(string message,
        IReadOnlyList<TeacherWorkingAfterRetirementSourceRow> sourceRows)
        : base(message) => SourceRows = sourceRows;

    public IReadOnlyList<TeacherWorkingAfterRetirementSourceRow> SourceRows { get; }
}
