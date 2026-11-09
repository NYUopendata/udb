using System.Text;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

internal static class StatForeignStudentStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<StatForeignStudentStatisticsField, string[]> Aliases =
        new Dictionary<StatForeignStudentStatisticsField, string[]>
        {
            [StatForeignStudentStatisticsField.Year] = ["學年度", "年度"],
            [StatForeignStudentStatisticsField.UniversityId] = ["學校代碼", "學校代號", "學校統計處代碼"],
            [StatForeignStudentStatisticsField.DepartmentId] = ["科系代碼", "科系代號"],
            [StatForeignStudentStatisticsField.DepartmentName] = ["科系名稱", "系所名稱"],
            [StatForeignStudentStatisticsField.Dns] = ["日夜別", "日間/進修別", "日間∕進修別"],
            [StatForeignStudentStatisticsField.Level] = ["等級別"],
            [StatForeignStudentStatisticsField.Nation] = ["國別代碼"],
            [StatForeignStudentStatisticsField.AreaName] = ["國別名稱", "國家名稱"],
            [StatForeignStudentStatisticsField.Admission] = ["就學辦法", "入學管道"],
            [StatForeignStudentStatisticsField.Class] = ["班次", "班別"],
            [StatForeignStudentStatisticsField.Grade] = ["年級", "年級別"],
            [StatForeignStudentStatisticsField.Total] = ["合計", "計", "總計"],
            [StatForeignStudentStatisticsField.Male] = ["合計男", "男", "境外男"],
            [StatForeignStudentStatisticsField.Female] = ["合計女", "女", "境外女"],
            [StatForeignStudentStatisticsField.ForeignPercent] = ["日間學制境外學位生比例", "境外學生比例"],
            [StatForeignStudentStatisticsField.NormalTotal] = ["在學總學生", "總學生數"],
            [StatForeignStudentStatisticsField.Foreign] = ["外籍生", "外生", "外生-計", "外國學生", "畢業外國學生"],
            [StatForeignStudentStatisticsField.ForeignMale] = ["外籍生男", "外生男", "外生-男", "外國學生男", "畢業外國學生男"],
            [StatForeignStudentStatisticsField.ForeignFemale] = ["外籍生女", "外生女", "外生-女", "外國學生女", "畢業外國學生女"],
            [StatForeignStudentStatisticsField.Overseas] = ["僑生", "僑生-計", "畢業僑生"],
            [StatForeignStudentStatisticsField.OverseasMale] = ["僑生男", "僑生-男", "畢業僑生男"],
            [StatForeignStudentStatisticsField.OverseasFemale] = ["僑生女", "僑生-女", "畢業僑生女"],
            [StatForeignStudentStatisticsField.Hk] = ["港澳生", "港澳生-計", "畢業港澳生"],
            [StatForeignStudentStatisticsField.HkMale] = ["港澳生男", "港澳生-男", "畢業港澳生男"],
            [StatForeignStudentStatisticsField.HkFemale] = ["港澳生女", "港澳生-女", "畢業港澳生女"],
            [StatForeignStudentStatisticsField.China] = ["陸生", "陸生-計", "大陸地區來臺學位生", "畢業大陸地區來臺學位生"],
            [StatForeignStudentStatisticsField.ChinaMale] = ["陸生男", "陸生-男", "大陸地區來臺學位生男", "畢業大陸地區來臺學位生男"],
            [StatForeignStudentStatisticsField.Semester] = ["學期"],
            [StatForeignStudentStatisticsField.ChinaFemale] = ["陸生女", "陸生-女", "大陸地區來臺學位生女", "畢業大陸地區來臺學位生女"],
        };

    internal static IReadOnlyList<StatForeignStudentStatisticsField> CommonRequiredFields { get; } = Array.AsReadOnly<StatForeignStudentStatisticsField>(
    [
        StatForeignStudentStatisticsField.Year,
        StatForeignStudentStatisticsField.UniversityId,
        StatForeignStudentStatisticsField.DepartmentId,
        StatForeignStudentStatisticsField.DepartmentName,
        StatForeignStudentStatisticsField.Dns,
        StatForeignStudentStatisticsField.Level,
    ]);

    internal static IReadOnlyDictionary<StatForeignStudentStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        if (TryBuild(headers, out var headerMap, out var failureReason))
        {
            return headerMap;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("HeaderMappingFailed", failureReason ?? "Unable to resolve sheet headers.", null, null),
        ]);
    }

    internal static bool TryBuild(
        IReadOnlyList<string> headers,
        out IReadOnlyDictionary<StatForeignStudentStatisticsField, int> headerMap,
        out string? failureReason)
    {
        var normalizedHeaders = headers
            .Select((header, index) => new KeyValuePair<int, string>(index, NormalizeHeader(header)))
            .ToArray();

        var result = new Dictionary<StatForeignStudentStatisticsField, int>();
        var missingFields = new List<string>();
        foreach (var field in CommonRequiredFields)
        {
            if (!TryResolve(field, normalizedHeaders, out var index))
            {
                missingFields.Add(field.ToString());
                continue;
            }

            result[field] = index;
        }

        if (missingFields.Count > 0)
        {
            headerMap = new Dictionary<StatForeignStudentStatisticsField, int>();
            failureReason = $"Missing required headers: {string.Join(", ", missingFields)}.";
            return false;
        }

        foreach (var pair in Aliases.Where(static pair => !CommonRequiredFields.Contains(pair.Key)))
        {
            if (TryResolve(pair.Key, normalizedHeaders, out var index))
            {
                result[pair.Key] = index;
            }
        }

        if (!result.ContainsKey(StatForeignStudentStatisticsField.ForeignPercent) &&
            !result.ContainsKey(StatForeignStudentStatisticsField.Nation))
        {
            headerMap = new Dictionary<StatForeignStudentStatisticsField, int>();
            failureReason = "Expected either foreign percentage headers or nation headers.";
            return false;
        }

        headerMap = result;
        failureReason = null;
        return true;
    }

    internal static string CombineGroupedHeader(string? groupHeader, string? subHeader)
    {
        var normalizedGroup = NormalizeHeader(groupHeader);
        var normalizedSub = NormalizeHeader(subHeader);
        if (string.IsNullOrEmpty(normalizedGroup))
        {
            return normalizedSub;
        }

        if (string.IsNullOrEmpty(normalizedSub) || normalizedSub == "計")
        {
            return normalizedGroup;
        }

        return normalizedGroup + normalizedSub;
    }

    private static string NormalizeHeader(string? header)
    {
        if (string.IsNullOrWhiteSpace(header))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(header.Length);
        foreach (var ch in header.Trim())
        {
            if (!char.IsWhiteSpace(ch))
            {
                builder.Append(ch);
            }
        }

        return builder
            .ToString()
            .Replace("∕", "/", StringComparison.Ordinal)
            .Replace("／", "/", StringComparison.Ordinal);
    }

    private static bool TryResolve(
        StatForeignStudentStatisticsField field,
        IReadOnlyList<KeyValuePair<int, string>> normalizedHeaders,
        out int index)
    {
        foreach (var alias in Aliases[field].Select(NormalizeHeader))
        {
            var match = normalizedHeaders.FirstOrDefault(pair => pair.Value == alias);
            if (!match.Equals(default(KeyValuePair<int, string>)))
            {
                index = match.Key;
                return true;
            }
        }

        index = -1;
        return false;
    }
}
