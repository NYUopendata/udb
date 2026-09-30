using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdJointDualDegreeStudentsStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, string[]> Aliases =
        new Dictionary<SirdJointDualDegreeStudentsStatisticsField, string[]>
        {
            [SirdJointDualDegreeStudentsStatisticsField.Year] = ["學年度", "年度"],
            [SirdJointDualDegreeStudentsStatisticsField.Semester] = ["學期"],
            [SirdJointDualDegreeStudentsStatisticsField.UniversityId] = ["學校代碼", "學校代碼(統計處)", "學校代號"],
            [SirdJointDualDegreeStudentsStatisticsField.CollegeName] = ["學院", "學院名稱"],
            [SirdJointDualDegreeStudentsStatisticsField.DepartmentId] = ["單位代碼", "單位代碼(統計處)", "單位代碼(統計處代碼)", "科系代碼"],
            [SirdJointDualDegreeStudentsStatisticsField.DepartmentName] = ["單位名稱", "學系名稱", "科系名稱"],
            [SirdJointDualDegreeStudentsStatisticsField.EducationSystemCode] = ["學制代碼"],
            [SirdJointDualDegreeStudentsStatisticsField.EducationSystemName] = ["學制名稱", "學制班別", "學制班別(日間)"],
            [SirdJointDualDegreeStudentsStatisticsField.NationId] = ["國別代碼", "合作學校國別代碼", "合作學校國別(地區)代碼", "對方學校(機構)國別(地區)代碼"],
            [SirdJointDualDegreeStudentsStatisticsField.NationName] = ["國別名稱", "合作學校國別(地區)", "對方學校(機構)國別(地區)", "對方學校國別名稱"],
            [SirdJointDualDegreeStudentsStatisticsField.CooperationName] = ["中文名稱", "合作學校中文名稱", "合作學校名稱(中文)", "對方學校(機構)中文名稱", "對方學校(機構)名稱-中文名稱"],
            [SirdJointDualDegreeStudentsStatisticsField.CooperationEnglishName] = ["英文名稱", "合作學校英文名稱", "合作學校名稱(英文)", "對方學校(機構)英文名稱", "對方學校(機構)名稱-英文名稱"],
            [SirdJointDualDegreeStudentsStatisticsField.Degree] = ["授予學位", "授予學位名稱", "授予學位代碼"],
            [SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount] = ["修讀本國男", "修讀學生數本國學生男"],
            [SirdJointDualDegreeStudentsStatisticsField.NativeFemaleCount] = ["修讀本國女", "修讀學生數本國學生女"],
            [SirdJointDualDegreeStudentsStatisticsField.OppositeMaleCount] = ["修讀對方男", "修讀學生數對方學校學生男"],
            [SirdJointDualDegreeStudentsStatisticsField.OppositeFemaleCount] = ["修讀對方女", "修讀學生數對方學校學生女"],
            [SirdJointDualDegreeStudentsStatisticsField.TotalNativeMaleCount] = ["累計本國男", "已取得學位之累計學生數本國學生男"],
            [SirdJointDualDegreeStudentsStatisticsField.TotalNativeFemaleCount] = ["累計本國女", "已取得學位之累計學生數本國學生女"],
            [SirdJointDualDegreeStudentsStatisticsField.TotalOppositeMaleCount] = ["累計對方男", "已取得學位之累計學生數對方學校學生男"],
            [SirdJointDualDegreeStudentsStatisticsField.TotalOppositeFemaleCount] = ["累計對方女", "已取得學位之累計學生數對方學校學生女"],
            [SirdJointDualDegreeStudentsStatisticsField.UnitCategory] = ["單位類別"],
        };

    private static readonly SirdJointDualDegreeStudentsStatisticsField[] RequiredFields =
    [
        SirdJointDualDegreeStudentsStatisticsField.Year,
        SirdJointDualDegreeStudentsStatisticsField.Semester,
        SirdJointDualDegreeStudentsStatisticsField.UniversityId,
        SirdJointDualDegreeStudentsStatisticsField.CollegeName,
        SirdJointDualDegreeStudentsStatisticsField.DepartmentId,
        SirdJointDualDegreeStudentsStatisticsField.DepartmentName,
        SirdJointDualDegreeStudentsStatisticsField.EducationSystemName,
        SirdJointDualDegreeStudentsStatisticsField.NationId,
        SirdJointDualDegreeStudentsStatisticsField.NationName,
        SirdJointDualDegreeStudentsStatisticsField.CooperationName,
        SirdJointDualDegreeStudentsStatisticsField.CooperationEnglishName,
        SirdJointDualDegreeStudentsStatisticsField.Degree,
        SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount,
        SirdJointDualDegreeStudentsStatisticsField.NativeFemaleCount,
        SirdJointDualDegreeStudentsStatisticsField.OppositeMaleCount,
        SirdJointDualDegreeStudentsStatisticsField.OppositeFemaleCount,
        SirdJointDualDegreeStudentsStatisticsField.TotalNativeMaleCount,
        SirdJointDualDegreeStudentsStatisticsField.TotalNativeFemaleCount,
        SirdJointDualDegreeStudentsStatisticsField.TotalOppositeMaleCount,
        SirdJointDualDegreeStudentsStatisticsField.TotalOppositeFemaleCount,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學期",
        "學校代碼",
        "學校名稱",
        "學院名稱",
        "單位代碼",
        "單位名稱",
        "學制代碼",
        "學制名稱",
        "國別代碼",
        "國別名稱",
        "中文名稱",
        "英文名稱",
        "授予學位",
        "修讀本國男",
        "修讀本國女",
        "修讀對方男",
        "修讀對方女",
        "累計本國男",
        "累計本國女",
        "累計對方男",
        "累計對方女",
        "單位類別",
    ];

    public static IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdJointDualDegreeStudentsStatisticsField, int>();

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
            .Select(field => new SirdJointDualDegreeStudentsStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(missing);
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
        catch (SirdJointDualDegreeStudentsStatisticsImportException)
        {
            return false;
        }
    }
}
