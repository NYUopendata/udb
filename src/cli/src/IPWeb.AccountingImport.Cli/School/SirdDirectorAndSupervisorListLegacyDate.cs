using System.Text.RegularExpressions;
namespace IPWeb.AccountingImport.Cli.School;

public static class SirdDirectorAndSupervisorListLegacyDate
{
    private const string DateTimeNumberFormat = @"^\d{5}$";
    private const string AdDateTimeFormat = @"(?<year>(^(19|20)[0-9]{2}))[- \/.]?(?<month>(0?[1-9]|1[012]))[- \/.]?(?<date>3[01]|[12][0-9]|0?[1-9]$)";
    private const string ROCDateTimeFormat = @"(?<year>^1[0-9]{2}|^9[0-9]|^8[0-9])[.|\/|-]?(?<month>1[0-2]|0?[1-9]{1,2})[.|\/|-]?(?<date>3[01]|[12][0-9]|0?[1-9]$)";
    public static string Convert(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()) && Regex.IsMatch(value, DateTimeNumberFormat)) return DateTime.FromOADate(double.Parse(value)).ToString("yyyy/MM/dd");
        if (Regex.IsMatch(value, AdDateTimeFormat)) { var match = Regex.Match(value, AdDateTimeFormat, RegexOptions.IgnoreCase); return $"{match.Groups["year"]}/{match.Groups["month"]}/{match.Groups["date"]}"; }
        if (Regex.IsMatch(value, ROCDateTimeFormat)) { var year = (int.Parse(value.Substring(0, 3)) + 1911).ToString(); return $"{year}/{value.Substring(3, 2)}/{value.Substring(5, 2)}"; }
        return "至法人清算完結日止";
    }
}
