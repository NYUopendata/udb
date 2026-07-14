using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Evaluation;

namespace IPWeb.AccountingImport.Cli.Evaluation;

public static class InstitutionalEvaluationValueParser
{
    public static int ParseInteger(string rawValue, int rowNumber, InstitutionalEvaluationField field)
    {
        if (int.TryParse(rawValue.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            return value;
        }

        throw Invalid("InvalidInteger", $"Invalid integer '{rawValue}'.", rowNumber, field);
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw Invalid("MissingUniversityId", "University id is required.", rowNumber, InstitutionalEvaluationField.UniversityId);
        }

        var universityId = UniversityCode.FromText(normalized).Value;
        if (universityId.Length != 4)
        {
            throw Invalid("InvalidUniversityId", "University id must normalize to exactly four characters.", rowNumber, InstitutionalEvaluationField.UniversityId);
        }

        return universityId;
    }

    public static string Required(string? rawValue, int rowNumber, InstitutionalEvaluationField field)
    {
        var value = rawValue?.Trim();
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw Invalid("MissingCellValue", $"Missing required value for {field}.", rowNumber, field);
    }

    public static void RequireExpected(int actual, int expected, int rowNumber, InstitutionalEvaluationField field)
    {
        if (actual != expected)
        {
            throw Invalid("UnexpectedFixedValue", $"Expected {field} to be {expected}, but got {actual}.", rowNumber, field);
        }
    }

    private static InstitutionalEvaluationImportException Invalid(
        string code,
        string message,
        int rowNumber,
        InstitutionalEvaluationField field)
        => new([new InstitutionalEvaluationValidationIssue(code, message, rowNumber, field.ToString())]);
}
