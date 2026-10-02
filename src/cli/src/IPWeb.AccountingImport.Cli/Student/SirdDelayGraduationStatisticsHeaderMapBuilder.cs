using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdDelayGraduationStatisticsHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdDelayGraduationStatisticsField, string[]> Aliases =
        new Dictionary<SirdDelayGraduationStatisticsField, string[]>
        {
            [SirdDelayGraduationStatisticsField.Year] = ["學年度", "年度"],
            [SirdDelayGraduationStatisticsField.Semester] = ["學期"],
            [SirdDelayGraduationStatisticsField.UniversityId] = ["學校代碼", "學校統計處代碼", "學校代碼(統計處)", "學校代號"],
            [SirdDelayGraduationStatisticsField.UniversityName] = ["學校名稱"],
            [SirdDelayGraduationStatisticsField.CollegeName] = ["學院"],
            [SirdDelayGraduationStatisticsField.DepartmentId] = ["單位代碼", "單位代碼(統計處代碼)", "單位代碼(統計處)", "科系代碼"],
            [SirdDelayGraduationStatisticsField.DepartmentName] = ["單位名稱", "學系名稱", "科系名稱"],
            [SirdDelayGraduationStatisticsField.EducationSystemCode] = ["學制代碼"],
            [SirdDelayGraduationStatisticsField.EducationSystemName] = ["學制名稱", "學制班別", "學制名稱(標準化)"],
            [SirdDelayGraduationStatisticsField.Gender] = ["性別"],
            [SirdDelayGraduationStatisticsField.Status] = ["身份類別"],
            [SirdDelayGraduationStatisticsField.DelayTime] = ["延長修業學期數"],
            [SirdDelayGraduationStatisticsField.SubTotal] = ["小計"],
            [SirdDelayGraduationStatisticsField.NotEnough] = ["因畢業學分未修滿因素"],
            [SirdDelayGraduationStatisticsField.DoNotPass] = ["因未通過畢業門檻因素", "因未通過畢業門檻(修件)因素", "因未通過畢業門檻(條件)因素"],
            [SirdDelayGraduationStatisticsField.DoubleMajor] = ["因修讀雙主修因素"],
            [SirdDelayGraduationStatisticsField.Minor] = ["因修讀輔系因素"],
            [SirdDelayGraduationStatisticsField.CrossSchool] = ["因修讀跨校學位因素"],
            [SirdDelayGraduationStatisticsField.StudyAbroad] = ["因出國學習因素"],
            [SirdDelayGraduationStatisticsField.TeacherEducationProgram] = ["因修讀教育學程(學分學程)因素", "因修讀教育學程因素"],
            [SirdDelayGraduationStatisticsField.Sick] = ["因病因素"],
            [SirdDelayGraduationStatisticsField.Personal] = ["因個人因素"],
            [SirdDelayGraduationStatisticsField.Other] = ["其他因素"],
            [SirdDelayGraduationStatisticsField.UnitCategory] = ["單位類別"],
        };

    private static readonly SirdDelayGraduationStatisticsField[] RequiredFields =
    [
        SirdDelayGraduationStatisticsField.Year,
        SirdDelayGraduationStatisticsField.Semester,
        SirdDelayGraduationStatisticsField.UniversityId,
        SirdDelayGraduationStatisticsField.DepartmentName,
        SirdDelayGraduationStatisticsField.EducationSystemName,
        SirdDelayGraduationStatisticsField.Gender,
        SirdDelayGraduationStatisticsField.Status,
        SirdDelayGraduationStatisticsField.DelayTime,
        SirdDelayGraduationStatisticsField.NotEnough,
        SirdDelayGraduationStatisticsField.DoNotPass,
        SirdDelayGraduationStatisticsField.DoubleMajor,
        SirdDelayGraduationStatisticsField.Minor,
        SirdDelayGraduationStatisticsField.CrossSchool,
        SirdDelayGraduationStatisticsField.StudyAbroad,
        SirdDelayGraduationStatisticsField.TeacherEducationProgram,
        SirdDelayGraduationStatisticsField.Sick,
        SirdDelayGraduationStatisticsField.Personal,
        SirdDelayGraduationStatisticsField.Other,
    ];

    public static IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdDelayGraduationStatisticsField, int>();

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
            .Select(field => new SirdDelayGraduationStatisticsValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdDelayGraduationStatisticsImportException(missing);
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
        catch (SirdDelayGraduationStatisticsImportException)
        {
            return false;
        }
    }
}
