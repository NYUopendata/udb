using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherDepartmentStoredName(string SourceName, string StoredName, int Bytes);
public sealed record TeacherDepartmentComparisonKey(string PeriodKey, string DataSource,
    string UniversityId, string IscedId, string DepartmentName, string Class);

/// <summary>使用 SQL 欄位本身的儲存字形比較既存鍵；寫入值仍保留來源原字。</summary>
public static class TeacherDepartmentStorageComparison
{
    private sealed record Storage(string TypeName, int MaxLength, string CollationName);

    public static IReadOnlyDictionary<string, string> ReadStoredNames(IAccountingDbContext context,
        string tableName, IEnumerable<string> names)
    {
        var sourceNames = names.Distinct(StringComparer.Ordinal).ToArray();
        if (sourceNames.Length == 0) return new Dictionary<string, string>();
        const string metadata = """
            SELECT t.name AS TypeName, CAST(c.max_length AS int) AS MaxLength,
                   c.collation_name AS CollationName
            FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
            WHERE c.object_id=OBJECT_ID(@TableName) AND c.name='department_name'
            """;
        var storage = context.Connection.QuerySingle<Storage>(metadata,
            new { TableName = tableName }, context.Transaction);
        if (storage.TypeName is not ("varchar" or "nvarchar")
            || !Regex.IsMatch(storage.CollationName, "^[A-Za-z0-9_]+$"))
            throw new InvalidDataException("系名 SQL 欄位不是可比較的文字型別或定序無效。");
        // max avoids silent truncation; capacity is checked from actual encoded bytes below.
        var expression = $"CONVERT({storage.TypeName}(max), [value] COLLATE {storage.CollationName})";
        var sql = $"SELECT [value] AS SourceName, CONVERT(nvarchar(max), {expression}) AS StoredName, CAST(DATALENGTH({expression}) AS int) AS Bytes FROM OPENJSON(@Names)";
        var converted = context.Connection.Query<TeacherDepartmentStoredName>(sql,
            new { Names = JsonSerializer.Serialize(sourceNames) }, context.Transaction).ToArray();
        return BuildMap(converted, storage.MaxLength);
    }

    public static IReadOnlyDictionary<string, string> BuildMap(
        IReadOnlyList<TeacherDepartmentStoredName> converted, int maxBytes)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in converted)
        {
            if (maxBytes >= 0 && name.Bytes > maxBytes)
                throw new InvalidDataException($"系名超出 SQL 實際儲存長度：{name.SourceName} ({name.Bytes}>{maxBytes} bytes)。");
            result[name.SourceName] = name.StoredName;
        }
        return result;
    }

    public static IReadOnlyDictionary<TeacherDepartmentComparisonKey, string> BuildSourceLookup(
        IReadOnlyDictionary<string, string> storedNames,
        IEnumerable<TeacherDepartmentComparisonKey> sourceKeys)
    {
        var result = new Dictionary<TeacherDepartmentComparisonKey, string>();
        foreach (var source in sourceKeys)
        {
            var stored = source with { DepartmentName = storedNames[source.DepartmentName] };
            if (result.TryGetValue(stored, out var previous) && previous != source.DepartmentName)
                throw new InvalidDataException($"SQL 系名字形在同一期間/來源/學校/系碼/職級產生歧義，未寫入：{previous} / {source.DepartmentName} → {stored.DepartmentName}；{stored.PeriodKey}/{stored.DataSource}/{stored.UniversityId}/{stored.IscedId}/{stored.Class}。");
            result[stored] = source.DepartmentName;
        }
        return result;
    }
}
