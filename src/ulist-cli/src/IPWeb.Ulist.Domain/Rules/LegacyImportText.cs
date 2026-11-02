using System.Text.RegularExpressions;
namespace IPWeb.Ulist.Domain.Rules;

public static class LegacyImportText
{
    // Canonical cells are data, not SQL literals. N09 preserves apostrophes;
    // parameterized SQL/bulk mapping must never add escaping to stored values.
    public static string Cell(string? value) => (value ?? "").Trim();
    public static string AreaNumber(string value) => Regex.Replace(value, "[^0-9]", "");
    public static string Phone(string value)
    {
        var number = value.Replace("-", "", StringComparison.Ordinal);
        if (number.Contains('轉'))
        {
            var parts = number.Split('轉');
            if (parts[0].Length is 7 or 8) parts[0] = parts[0].Insert(parts[0].Length == 7 ? 3 : 4, "-");
            return string.Join('轉', parts);
        }
        return number.Length switch { 6 or 7 => number.Insert(3, "-"), 8 => number.Insert(4, "-"), _ => value };
    }
    public static string HistoryDate(string value) => value.Length == 0 ? "0001/01" : value;
    public static string UniversityUrl(string value) => value.Contains("http://", StringComparison.Ordinal) || value.Contains("https://", StringComparison.Ordinal) ? value : "http://" + value;
    public static string UniversityType(string value, string statCode, string name)
    {
        var type = value switch { "科技大學" or "技術學院" or "專科學校" => "Tech", "一般大學" => "Reg", _ => value };
        if (statCode.Contains('R')) type = "Rel";
        if (name.Contains("空中", StringComparison.Ordinal)) type = "Air";
        return type;
    }
    public static string UniversitySort(string name)
    {
        var sort = name.Contains("大學", StringComparison.Ordinal) ? "Uni" : "";
        if (name.Contains("學院", StringComparison.Ordinal)) sort = "Col";
        if (name.Contains("專科", StringComparison.Ordinal)) sort = "Tra";
        return sort;
    }
}
public static class TeacherRoleClassifier
{
    public static string Apply(string initialRole, string jobTitle) => jobTitle.Contains("副校長", StringComparison.Ordinal)
        ? "V_President" : jobTitle.Contains("校長", StringComparison.Ordinal) ? "President" : initialRole;
}
