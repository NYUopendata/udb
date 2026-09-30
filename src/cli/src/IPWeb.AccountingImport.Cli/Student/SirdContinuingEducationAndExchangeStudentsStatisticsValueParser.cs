using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdContinuingEducationAndExchangeStudentsStatisticsValueParser
{
    public const string DefaultLearnChinese = "-";
    public const string MaleGender = "Male";
    public const string FemaleGender = "Female";

    private static readonly IReadOnlyDictionary<string, string> DateTypeCodes =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["001"] = "001",
            ["002"] = "002",
            ["003"] = "003",
            ["004"] = "004",
            ["005"] = "005",
            ["006"] = "006",
            ["007"] = "007",
            ["008"] = "008",
            ["009"] = "009",
            ["010"] = "010",
            ["就讀一學年(含)以上(修讀學分者)"] = "001",
            ["就讀一學年(含)以上(未修讀學分者)"] = "002",
            ["就讀一學期(含)以上未滿一學年(修讀學分者)"] = "003",
            ["就讀一學期(含)以上未滿一學年(未修讀學分者)"] = "004",
            ["交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)"] = "005",
            ["交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)"] = "006",
            ["校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)"] = "007",
            ["校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)"] = "008",
            ["個人身份選讀生"] = "009",
            ["其他"] = "010",
        };

    public static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Year.ToString()),
        ]);
    }

    public static int ParseSemester(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        return normalized switch
        {
            "上" => 1,
            "下" => 2,
            "1" => 1,
            "2" => 2,
            _ => throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.Semester.ToString()),
            ]),
        };
    }

    public static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    public static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdContinuingEducationAndExchangeStudentsStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    public static string NormalizeDateType(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (DateTypeCodes.TryGetValue(normalized, out var code))
        {
            return code;
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("InvalidDateType", $"Invalid date type '{rawValue}'.", rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.DateType.ToString()),
        ]);
    }

    public static string NormalizeLearnChineseOrDash(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return DefaultLearnChinese;
        }

        return normalized switch
        {
            "是" or "Y" or "y" => "Y",
            "否" or "N" or "n" => "N",
            "-" => "-",
            _ => throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
            [
                new("InvalidLearnChineseValue", $"Invalid learn-Chinese flag '{rawValue}'.", rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField.LearnChinese.ToString()),
            ]),
        };
    }

    public static int ParseCount(string rawValue, int rowNumber, SirdContinuingEducationAndExchangeStudentsStatisticsField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    public static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("校庫", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new SirdContinuingEducationAndExchangeStudentsStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }
}
