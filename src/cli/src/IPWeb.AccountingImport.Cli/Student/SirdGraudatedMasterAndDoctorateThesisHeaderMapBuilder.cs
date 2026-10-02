using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class SirdGraudatedMasterAndDoctorateThesisHeaderMapBuilder
{
    private static readonly IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, string[]> Aliases =
        new Dictionary<SirdGraudatedMasterAndDoctorateThesisField, string[]>
        {
            [SirdGraudatedMasterAndDoctorateThesisField.Year] = ["學年度", "年度"],
            [SirdGraudatedMasterAndDoctorateThesisField.UniversityId] = ["學校代碼", "學校代碼(統計處)"],
            [SirdGraudatedMasterAndDoctorateThesisField.CollegeName] = ["學院名稱", "學院"],
            [SirdGraudatedMasterAndDoctorateThesisField.DepartmentId] = ["單位代碼", "單位代碼(統計處)", "單位代碼(統計處代碼)", "學系代碼"],
            [SirdGraudatedMasterAndDoctorateThesisField.DepartmentName] = ["單位名稱", "學系名稱"],
            [SirdGraudatedMasterAndDoctorateThesisField.EducationSystemCode] = ["學制代碼"],
            [SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName] = ["學制名稱", "學制班別"],
            [SirdGraudatedMasterAndDoctorateThesisField.Grouping] = ["學籍分組"],
            [SirdGraudatedMasterAndDoctorateThesisField.GraudatedCount] = ["畢業總人數(A)", "畢業總人數"],
            [SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA1] =
            [
                "課程必修或畢業條件(A1)",
                "畢業生修讀學術倫理教育課程人數及比率-課程必修或畢業條件(A1)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA2] =
            [
                "自主修讀(A2)",
                "畢業生修讀學術倫理教育課程人數及比率-自主修讀(A2)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA3] =
            [
                "無修讀(A3)",
                "畢業生修讀學術倫理教育課程人數及比率-無修讀(A3)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB] =
            [
                "修習比率(%)(B)",
                "修習比率(%)(B)=[(A1+A2)/A]*100%",
                "畢業生修讀學術倫理教育課程人數及比率-修習比率(%)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ThesisC1] =
            [
                "公開件數(C1)",
                "學位論文-公開件數(C1)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ThesisC2] =
            [
                "延後公開件數(C2)",
                "學位論文-延後公開件數(C2)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ThesisC3] =
            [
                "不公開件數(C3)",
                "學位論文-不公開件數(C3)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ThesisD] =
            [
                "延後及不公開比率(%)(D)",
                "延後及不公開比率(%)(D)=[(C2+C3)/A]*100%",
                "學位論文-延後及不公開比率(%)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeE] =
            [
                "符合各學位考試委員職級之教師或院士(E)",
                "學位論文考試委員人次-符合各學位考試委員職級之教師或院士(E)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeF] =
            [
                "有博士學位且學術有成就(F)",
                "學位論文考試委員人次-有博士學位且學術有成就(F)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeG] =
            [
                "屬稀少或特殊性考試委員(G)",
                "學位論文考試委員人次-屬稀少或特殊性考試委員(G)",
            ],
            [SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH] =
            [
                "遴聘稀少或特殊條件之考試委員人次比率(%)(H)",
                "遴聘稀少或特殊條件之考試委員人次比率(%)(H)=[G/(E+F+G)]*100%",
                "學位論文考試委員人次-遴聘稀少或特殊條件之考試委員人次比率(%)",
            ],
        };

    private static readonly SirdGraudatedMasterAndDoctorateThesisField[] RequiredFields =
    [
        SirdGraudatedMasterAndDoctorateThesisField.Year,
        SirdGraudatedMasterAndDoctorateThesisField.UniversityId,
        SirdGraudatedMasterAndDoctorateThesisField.CollegeName,
        SirdGraudatedMasterAndDoctorateThesisField.DepartmentId,
        SirdGraudatedMasterAndDoctorateThesisField.DepartmentName,
        SirdGraudatedMasterAndDoctorateThesisField.EducationSystemName,
        SirdGraudatedMasterAndDoctorateThesisField.Grouping,
        SirdGraudatedMasterAndDoctorateThesisField.GraudatedCount,
        SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA1,
        SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA2,
        SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationA3,
        SirdGraudatedMasterAndDoctorateThesisField.AcademicResearchEthicsEducationB,
        SirdGraudatedMasterAndDoctorateThesisField.ThesisC1,
        SirdGraudatedMasterAndDoctorateThesisField.ThesisC2,
        SirdGraudatedMasterAndDoctorateThesisField.ThesisC3,
        SirdGraudatedMasterAndDoctorateThesisField.ThesisD,
        SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeE,
        SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeF,
        SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeG,
        SirdGraudatedMasterAndDoctorateThesisField.ExaminationCommitteeH,
    ];

    public static IReadOnlyList<string> GroupedHeaders =>
    [
        "學年度",
        "學校代碼",
        "學校名稱",
        "學院名稱",
        "單位代碼",
        "單位名稱",
        "學制代碼",
        "學制名稱",
        "學籍分組",
        "畢業總人數(A)",
        "課程必修或畢業條件(A1)",
        "自主修讀(A2)",
        "無修讀(A3)",
        "修習比率(%)(B)",
        "公開件數(C1)",
        "延後公開件數(C2)",
        "不公開件數(C3)",
        "延後及不公開比率(%)(D)",
        "符合各學位考試委員職級之教師或院士(E)",
        "有博士學位且學術有成就(F)",
        "屬稀少或特殊性考試委員(G)",
        "遴聘稀少或特殊條件之考試委員人次比率(%)(H)",
        "單位類別",
    ];

    public static IReadOnlyDictionary<SirdGraudatedMasterAndDoctorateThesisField, int> Build(IReadOnlyList<string> headers)
    {
        var normalizedHeaders = headers.Select(HeaderMapBuilder.Normalize).ToArray();
        var map = new Dictionary<SirdGraudatedMasterAndDoctorateThesisField, int>();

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
            .Select(field => new SirdGraudatedMasterAndDoctorateThesisValidationIssue(
                "MissingRequiredHeader",
                $"Missing required header for {field}.",
                null,
                field.ToString()))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new SirdGraudatedMasterAndDoctorateThesisImportException(missing);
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
        catch (SirdGraudatedMasterAndDoctorateThesisImportException)
        {
            return false;
        }
    }
}
