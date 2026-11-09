namespace IPWeb.ReportImport.Cli.Teacher;

/// <summary>將來源的文字 NULL 解讀為空白；不變更來源證據或進行字形轉換。</summary>
public static class TeacherSourceText
{
    public static string NullToEmpty(string value)
        => string.Equals(value.Trim(), "NULL", StringComparison.OrdinalIgnoreCase) ? "" : value;
}
