namespace IPWeb.AccountingImport.Contracts.Student;
public sealed record NumericZeroWarning(string Code, string SourcePath, string SourceSheet,
    int SourceRowNumber, string Field, string RawValue, int ReplacementValue,
    IReadOnlyList<string> Headers, IReadOnlyList<string> OriginalValues);
