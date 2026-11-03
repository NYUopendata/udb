namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherPartTimeHourlyFareValidationException : Exception
{
    public TeacherPartTimeHourlyFareValidationException(string message,
        IReadOnlyList<TeacherPartTimeHourlyFareSourceRow> sourceRows) : base(message)
        => SourceRows = sourceRows;

    public IReadOnlyList<TeacherPartTimeHourlyFareSourceRow> SourceRows { get; }
}
