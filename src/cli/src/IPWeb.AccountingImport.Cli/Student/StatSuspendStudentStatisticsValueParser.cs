using System.Text;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatSuspendStudentStatisticsValueParser
{
    public const string DefaultSemester = "2";
    public const string DefaultDataSource = "STAT";
    public const string NormalIdentityStatus = "Normal";
    public const string SuspendIdentityStatus = "Suspend";
    public const string StudentInitiatedSuspendStatus = "StudentInitiatedSuspend";
    public const string UniversityOrderedSuspendStatus = "UniversityOrderedSuspend";
    public const string TotalTerm = "TOTAL";
    public const string DefaultTerm = "-";
    public const string DefaultFactor = "-";
    public const string DefaultSuspendStatus = "-";
    public const string DefaultClass = "";

    public static string ParseYear(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        if (trimmed.Length == 3 && trimmed.All(char.IsDigit))
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidYear",
            $"Invalid year '{value}'.",
            sourceRowNumber,
            StatSuspendStudentStatisticsField.Year);
    }

    public static string ParseSemester(string? value, int sourceRowNumber)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DefaultSemester;
        }

        var trimmed = value.Trim();
        if (trimmed == DefaultSemester)
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidSemester",
            $"學13 suspend statistics only supports semester '{DefaultSemester}', but got '{value}'.",
            sourceRowNumber,
            StatSuspendStudentStatisticsField.Semester);
    }

    public static string NormalizeUniversityId(string value, int sourceRowNumber)
    {
        var normalized = value.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return UniversityCode.FromText(normalized);
        }

        throw ValidationError(
            "InvalidUniversityId",
            $"Invalid university id '{value}'.",
            sourceRowNumber,
            StatSuspendStudentStatisticsField.UniversityId);
    }

    public static string NormalizeDepartmentId(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.DepartmentId, maxLength: 12);

    public static string NormalizeDepartmentName(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.DepartmentName, maxLength: 100)
            .Normalize(NormalizationForm.FormKC);

    public static string NormalizeDns(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.Dns, maxLength: 12);

    public static string NormalizeLevel(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.Level, maxLength: 12);

    public static string ParseGender(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        return trimmed switch
        {
            "男" or "Male" => "Male",
            "女" or "Female" => "Female",
            _ when !string.IsNullOrWhiteSpace(trimmed) && trimmed.Length <= 40 => trimmed,
            _ => throw ValidationError(
                "InvalidGender",
                $"Invalid gender '{value}'.",
                sourceRowNumber,
                StatSuspendStudentStatisticsField.Gender),
        };
    }

    public static int ParseCount(string value, int sourceRowNumber, StatSuspendStudentStatisticsField field)
    {
        var trimmed = value.Trim();
        if (int.TryParse(trimmed, out var parsed))
        {
            return parsed;
        }

        throw ValidationError(
            "InvalidCount",
            $"Invalid integer value '{value}' for {field}.",
            sourceRowNumber,
            field);
    }

    public static void EnsureSuspendTotalMatches(int suspendTotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum();
        if (suspendTotal != sum)
        {
            throw ValidationError(
                "SuspendTotalMismatch",
                $"Suspend total '{suspendTotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatSuspendStudentStatisticsField.SuspendTotal);
        }
    }

    public static string NormalizeRequiredText(
        string value,
        int sourceRowNumber,
        StatSuspendStudentStatisticsField field,
        int maxLength)
    {
        var trimmed = value.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw ValidationError(
                "MissingCellValue",
                $"Missing required value for {field}.",
                sourceRowNumber,
                field);
        }

        if (trimmed.Length > maxLength)
        {
            throw ValidationError(
                "FieldTooLong",
                $"{field} exceeds max length {maxLength}.",
                sourceRowNumber,
                field);
        }

        return trimmed;
    }

    private static StatSuspendStudentStatisticsImportException ValidationError(
        string code,
        string message,
        int sourceRowNumber,
        StatSuspendStudentStatisticsField field)
        => new(
        [
            new(code, message, sourceRowNumber, field.ToString()),
        ]);
}
