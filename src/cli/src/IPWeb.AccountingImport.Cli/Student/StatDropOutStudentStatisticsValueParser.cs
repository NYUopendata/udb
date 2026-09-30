using System.Text;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatDropOutStudentStatisticsValueParser
{
    public const string DefaultDataSource = "STAT";
    public const string NormalIdentityStatus = "Normal";
    public const string DropOutIdentityStatus = "DropOut";
    public const string DefaultFactor = "-";
    public const string DefaultDropoutStatus = "-";
    public const string StudentInitiatedDropoutStatus = "StudentInitiatedSuspend";
    public const string UniversityOrderedDropoutStatus = "UniversityOrderedSuspend";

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
            StatDropOutStudentStatisticsField.Year);
    }

    public static string ParseSemester(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        if (trimmed is "1" or "2")
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidSemester",
            $"學14 drop-out statistics only supports semester '1' or '2', but got '{value}'.",
            sourceRowNumber,
            StatDropOutStudentStatisticsField.Semester);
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
            StatDropOutStudentStatisticsField.UniversityId);
    }

    public static string NormalizeDepartmentId(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.DepartmentId, maxLength: 12);

    public static string NormalizeDepartmentName(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.DepartmentName, maxLength: 100)
            .Normalize(NormalizationForm.FormKC);

    public static string NormalizeDns(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Dns, maxLength: 12);

    public static string NormalizeLevel(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Level, maxLength: 12);

    public static string? NormalizeClass(string? value, int sourceRowNumber)
    {
        var normalized = NormalizeOptionalText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Class, maxLength: 200);
        return normalized?.Normalize(NormalizationForm.FormKC);
    }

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
                StatDropOutStudentStatisticsField.Gender),
        };
    }

    public static int ParseCount(string value, int sourceRowNumber, StatDropOutStudentStatisticsField field)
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

    public static void EnsureDropOutTotalMatches(int dropOutTotal, int studentInitiatedSubtotal, int universityOrderedSubtotal, int sourceRowNumber)
    {
        var sum = studentInitiatedSubtotal + universityOrderedSubtotal;
        if (dropOutTotal != sum)
        {
            throw ValidationError(
                "DropOutTotalMismatch",
                $"Drop-out total '{dropOutTotal}' does not match subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.DropOutTotal);
        }
    }

    public static void EnsureStudentInitiatedSubtotalMatches(int subtotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum();
        if (subtotal != sum)
        {
            throw ValidationError(
                "StudentInitiatedSubtotalMismatch",
                $"Student-initiated subtotal '{subtotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.StudentInitiatedSubtotal);
        }
    }

    public static void EnsureUniversityOrderedSubtotalMatches(int subtotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum();
        if (subtotal != sum)
        {
            throw ValidationError(
                "UniversityOrderedSubtotalMismatch",
                $"University-ordered subtotal '{subtotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.UniversityOrderedSubtotal);
        }
    }

    public static string NormalizeRequiredText(
        string value,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field,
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

    public static string? NormalizeOptionalText(
        string? value,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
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

    private static StatDropOutStudentStatisticsImportException ValidationError(
        string code,
        string message,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field)
        => new(
        [
            new(code, message, sourceRowNumber, field.ToString()),
        ]);
}
