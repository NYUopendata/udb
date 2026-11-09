using System.Globalization;
namespace IPWeb.ReportImport.Cli.Teacher;

/// <summary>當期教職來源的年度、學期檢查；期間鍵仍須由資料庫唯一參照解析。</summary>
public static class CurrentTeacherPeriod
{
    public static string Semester(string value) => value switch { "上" => "1", "下" => "2", _ => value };
    public static bool IsValid(string year, string semester)
        => int.TryParse(year, NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            && value > 0 && Semester(semester) is "1" or "2";
}
