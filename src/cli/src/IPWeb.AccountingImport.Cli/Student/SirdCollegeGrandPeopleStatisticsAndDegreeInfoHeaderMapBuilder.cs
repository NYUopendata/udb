using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, string[]> Aliases =
        new Dictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, string[]>
        {
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year] = ["學年度", "年度"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校代號"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityName] = ["學校名稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName] = ["學院", "學院名稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId] = ["單位代碼", "單位代碼(統計處)", "科系代碼"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName] = ["單位名稱", "科系名稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemCode] = ["學制代碼"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName] = ["學制名稱", "學制班別"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentGroup] = ["學籍分組"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeChineseName] = ["畢業授予學位中文名稱", "畢業授予學位-中文名稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishName] = ["畢業授予學位英文名稱全稱", "畢業授予學位-英文名稱-全稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishShortName] = ["畢業授予學位英文名稱簡稱", "畢業授予學位-英文名稱-簡稱"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount] = ["畢業總人數男", "畢業生數男", "畢業生數-男", "男"],
            [SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount] = ["畢業總人數女", "畢業生數女", "畢業生數-女", "女"],
        };

    private static readonly SirdCollegeGrandPeopleStatisticsAndDegreeInfoField[] RequiredFields =
    [
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentGroup,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeChineseName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishShortName,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學校代碼",
        "學校名稱",
        "學院",
        "單位代碼",
        "單位名稱",
        "學制代碼",
        "學制名稱",
        "學籍分組",
        "畢業授予學位中文名稱",
        "畢業授予學位英文名稱全稱",
        "畢業授予學位英文名稱簡稱",
        "畢業總人數小計",
        "畢業總人數男",
        "畢業總人數女",
    ];

    public static IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int>();

        foreach (var (field, aliases) in Aliases)
        {
            var normalizedAliases = aliases.Select(HeaderMapBuilder.Normalize).ToArray();
            for (var index = 0; index < normalizedHeaders.Length; index++)
            {
                if (normalizedAliases.Contains(normalizedHeaders[index], StringComparer.OrdinalIgnoreCase))
                {
                    map[field] = index;
                    break;
                }
            }
        }

        var missing = RequiredFields
            .Where(field => !map.ContainsKey(field))
            .Select(field => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(missing);
        }

        return map;
    }

    public static bool ContainsAllRequiredHeaders(IReadOnlyList<string> headers)
    {
        try
        {
            _ = Build(headers);
            return true;
        }
        catch (SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException)
        {
            return false;
        }
    }
}
