using System.Collections.ObjectModel;
using System.Globalization;
using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Domain.Validation;

namespace IPWeb.Ulist.Application;

internal sealed class ImportFieldException(string code, string column, string message) : Exception(message)
{
    internal string Code { get; } = code;
    internal string Column { get; } = column;
}

/// <summary>逐欄投影依原Form與AppService。鍵保留為參照，尚未配置SYS_SEQ或寫資料庫。</summary>
internal sealed class ImportRowProjector(ImportScope scope, ImportReferenceSnapshot references, DateTimeOffset now)
{
    internal static string Text(StandardSourceRow row, string header) => LegacyImportText.Cell(row[header]);
    internal static string Optional(StandardSourceRow row, string header) => row.Schema.Headers.Contains(header) ? Text(row, header) : "";
    internal static CandidateKey Key(string sourceId, string kind) => new(sourceId + ":" + kind);
    internal static string TeacherPath(StandardSourceRow row) => row.Schema.Name switch
    {
        "行政主管" or "行政教師" => "University", "學院主管" or "院聘教師" => "College", _ => "Department"
    };
    private static T Parsed<T>(FieldResult<T> value, string column) where T : class => value.Value
        ?? throw new ImportFieldException(value.Issues[0].Code, column, value.Issues[0].Message);
    internal static Dictionary<string, object?> Fields(StandardSourceRow row, ImportReferenceSnapshot references)
    {
        string T(string h) => Text(row, h);
        string O(string h) => Optional(row, h);
        decimal? Number<TValue>(string header, Func<string?, FieldResult<TValue>> parse, Func<TValue, decimal> value) where TValue : class
        {
            var raw = T(header);
            return raw.Length == 0 || raw == "-" || raw.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                ? null : value(Parsed(parse(raw), header));
        }
        var values = new Dictionary<string, object?>();
        void Map(params (string Column, string Header)[] pairs)
        { foreach (var (column, header) in pairs) values[column] = T(header); }
        void Contact(bool transform, bool stripFaxArea = true)
        {
            values["AREA_PHONE_NUMBER"] = LegacyImportText.AreaNumber(T("電話區碼"));
            values["AREA_FAX_NUMBER"] = stripFaxArea ? LegacyImportText.AreaNumber(T("傳真區碼")) : T("傳真區碼");
            values["PHONE"] = transform ? LegacyImportText.Phone(T("電話號碼")) : T("電話號碼");
            values["FAX"] = transform ? LegacyImportText.Phone(T("傳真號碼")) : T("傳真號碼");
            values["EXTENSION"] = T("分機號碼");
        }
        switch (row.Schema.Name)
        {
            case "學校":
                Map(("CUSTOMIEZ_UNIVERSITY_ID", "校庫學校唯一識別碼"), ("UNIVERSITY_ID", "學校代碼"),
                    ("UNIVERSITY_NAME", "學校中文名稱"), ("ENGLISH_NAME", "學校英文名稱"), ("COMMENT", "學校簡史"));
                values["UNIVERSITY_KIND"] = Parsed(UniversityKind.Parse(T("國私立")), "國私立").Id;
                values["UNIVERSITY_TYPE"] = LegacyImportText.UniversityType(T("學校類別"), T("學校代碼"), T("學校中文名稱"));
                values["UNIVERSITY_SORT"] = LegacyImportText.UniversitySort(T("學校中文名稱"));
                values["SHORT_NAME"] = "";
                values["WEB_ADDRESS"] = LegacyImportText.UniversityUrl(T("學校網址"));
                break;
            case "沿革":
                values["MODFIY_TYPE"] = Parsed(HistoryMilestone.Parse(T("學校沿革")), "學校沿革").Id;
                values["DATE"] = LegacyImportText.HistoryDate(T("年月"));
                values["COMMENT"] = T("備註");
                break;
            case "校區":
                Map(("AREA_NAME", "校區名稱"), ("ADDRESS_NUMBER", "郵遞區號"), ("ADDRESS", "地址"), ("THIRD_DISTRICT", "第三級行政區"));
                values["UNIVERSITY_TYPE"] = Parsed(CampusCategory.Parse(T("校區分類")), "校區分類").Id;
                values["COUNTY_ID"] = row.Provider == "HEDB" ? references.City(T("縣市別名稱")) : T("縣市別代碼");
                values["WEB_ADDRESS"] = "";
                Contact(true);
                break;
            case "行政單位":
                Map(("CUSTOMIEZ_UNIT_ID", "校庫單位唯一識別碼"), ("UNIT_NAME", "單位名稱"), ("E_MAIL", "電子郵件"), ("WEB_ADDRESS", "網址"));
                values["UNIT_TYPE"] = Parsed(OrganizationUnitType.Parse(T("單位類型")), "單位類型").Id;
                values["INDEPENDENT_ENGAGE"] = Parsed(YesOrNo.Parse(T("是否獨立聘任教師")), "是否獨立聘任教師").Value;
                values["INDEPENDENT_RESEARCH"] = Parsed(YesOrNo.Parse(T("是否有獨立研究成效者")), "是否有獨立研究成效者").Value;
                Contact(true);
                break;
            case "學系":
                Map(("CUSTOMIEZ_DEPARTMENT_ID", "校庫學系唯一識別碼"), ("DEPARTMENT_ID", "學系代碼"), ("ISCED_ID", "學系代碼"),
                    ("DEPARTMENT_NAME", "學系名稱"), ("E_MAIL", "電子郵件"), ("WEB_ADDRESS", "學系網址"));
                Contact(false);
                break;
            case "學制":
                Map(("DEP_CLASS_NAME", "班別名稱"), ("DEP_DET_NAME", "學制名稱"), ("COMMENT", "備註"), ("Additional", "系統補充"));
                // U25: 技專學制狀態填「正常」／「已停招」、沒有單位類別欄；往年人工整合檔改成Y／N並於庫內補「一般系所」。
                values["STATUS"] = Parsed(ProgramStatus.Parse(T("學制狀態")), "學制狀態").Value;
                var systemType = T("單位類別");
                values["SchoolSystemType"] = systemType.Length == 0 && row.Provider == "TVEDB" ? "一般系所" : systemType;
                values["CUSTOMIEZ_SYSTEM_ID"] = "-"; // Original command never sets this field.
                values["DEP_DET_ID"] = references.SchoolSystem(row.Provider, T("學制代碼"));
                values["REQUIRED_CREDIT"] = Number("畢業學分", CreditValue.Parse, v => v.Value);
                values["REQUIRED_YEAR"] = Number("一般修業年限", StudyDuration.Parse, v => v.Value);
                values["MAX_REQUIRED_YEAR"] = Number("最高修業年限", StudyDuration.Parse, v => v.Value);
                break;
            default:
                var manager = row.Schema.Name.EndsWith("主管", StringComparison.Ordinal);
                var name = Parsed(PersonName.Parse(T("教師姓名")), "教師姓名");
                values["TEACHER_NAME"] = name.Value;
                values["CUSTOMIEZ_TEACHER_ID"] = T("校庫人員唯一識別碼");
                values["TEACHER_TYPE"] = manager ? "Manager" : "Teacher";
                var title = manager ? T("職稱") : "教師";
                if (manager && (title.Length == 0 || title == "-" || title.Equals("NULL", StringComparison.OrdinalIgnoreCase)))
                    throw new ImportFieldException("JobTitle.Required", "職稱", "主管職稱必填；保留原文，不補成教師或其他職稱");
                values["JOB_TITLE"] = title;
                // Ulist consumers join RANK to the Chinese DATA_NAME, not the legacy internal English Id.
                // U25: a blank rank is stored as 「無」, as every published period before 115 did.
                var rank = T("聘書職級");
                values["RANK"] = rank.Length == 0 || rank == "-" || rank.Equals("NULL", StringComparison.OrdinalIgnoreCase)
                    ? "無" : Parsed(ContractRank.Parse(rank), "聘書職級").Value;
                values["GENDER"] = Parsed(Gender.Parse(T("性別")), "性別").Id;
                values["ORGAN"] = TeacherPath(row) == "University" ? T("單位名稱") : null;
                values["OFFICE"] = "-";
                values["EXPERTISE"] = manager ? "-" : Parsed(ExpertiseText.Parse(T("學術專長")), "學術專長").Value;
                values["EDUCATION_SCHOOL"] = manager ? "-" : T("最高學歷學校");
                values["EDUCATION_DEPARTMENT"] = manager ? "-" : T("最高學歷學系");
                values["EDUCATION_RANK"] = manager ? "-" : T("最高學歷學位");
                values["TRANSFER"] = manager ? null : T("借調");
                values["EMPLOYED_STATE"] = manager ? null : T("任職狀態");
                if (manager)
                {
                    Contact(true, false);
                    values["EMAIL"] = T("電子郵件");
                    var agency = Parsed(YesOrNo.Parse(T("是否代理")), "是否代理");
                    values["IS_AGENT"] = agency.Value;
                    values["AGENT_NAME"] = ActingManagerUsesOwnName.Apply(agency, name, O("代理人姓名"));
                }
                else
                {
                    foreach (var column in new[] { "AREA_PHONE_NUMBER", "PHONE", "EXTENSION", "AREA_FAX_NUMBER", "FAX", "EMAIL" }) values[column] = "-";
                    values["IS_AGENT"] = null;
                    values["AGENT_NAME"] = null;
                }
                break;
        }
        return values;
    }

    internal DatabaseCandidate Candidate(StandardSourceRow row, string table, string keyColumn, string kind, Dictionary<string, object?> values)
    {
        var key = Key(row.SourceRowId, kind);
        var result = new Dictionary<string, object?>(values)
        {
            [keyColumn] = key, [keyColumn.Replace("_KEY", "_SERIAL_KEY", StringComparison.Ordinal)] = 1,
            ["ACTIVE"] = table == "SBR_IMPORT_ERROR" ? "Y" : "N", ["TRX_DATE"] = now.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["TRX_USER_KEY"] = "Robot", ["TRX_USER_SERIAL_KEY"] = 1
        };
        return new(row.SourceRowId, table, keyColumn, key, new ReadOnlyDictionary<string, object?>(result));
    }
    internal DatabaseCandidate College(StandardSourceRow row, DerivedCollege college) => Candidate(row, "SYS_B_COLLEGE", "COLLEGE_KEY", "college", new()
    {
        ["UNIVERSITY_KEY"] = Key(college.SchoolSourceRowId, "school"),
        ["CUSTOMIEZ_COLLEGE_ID"] = Text(row, "校庫學院唯一識別碼"), ["COLLEGE_NAME"] = Text(row, "學院名稱")
    });
    internal List<DatabaseCandidate> Normal(SourceRelationResult relation, Dictionary<string, object?> fields, string? delivery)
    {
        var row = relation.Source;
        var v = new Dictionary<string, object?>(fields);
        var school = Key(relation.SchoolSourceRowId!, "school");
        switch (row.Schema.Name)
        {
            case "學校":
                v["RPT_MST_KEY"] = references.PeriodKey; v["IMPORT_TYPE"] = scope.Section.ToUpperInvariant();
                return [Candidate(row, "SYS_B_UNIVERSITY", "UNIVERSITY_KEY", "school", v)];
            case "沿革":
                v["UNIVERSITY_KEY"] = school;
                return [Candidate(row, "SYS_B_UNIVERSITY_DETAIL", "DETAIL_KEY", "history", v)];
            case "校區":
                v["UNIVERSITY_KEY"] = school; v["COL_OF_LEETER"] = delivery;
                return [Candidate(row, "SYS_B_UNIVERSITY_AREA", "UNIVERSITY_AREA_KEY", "campus", v)];
            case "行政單位":
                v["UNIVERSITY_KEY"] = school;
                return [Candidate(row, "SYS_B_UNIT", "UNIT_KEY", "unit", v)];
            case "學系":
                v["RPT_MST_KEY"] = references.PeriodKey; v["IMPORT_TYPE"] = scope.Section.ToUpperInvariant();
                return [Candidate(row, "SYS_B_DEPARTMENT", "DEPARTMENT_KEY", "department", v),
                    Candidate(row, "SYS_B_COLLEGE_GROUP", "COLLEGE_GROUP_KEY", "college-group", new()
                    { ["COLLEGE_KEY"] = Key(relation.College!.RepresentativeSourceRowId, "college"), ["DEPARTMENT_KEY"] = Key(row.SourceRowId, "department") })];
            case "學制":
                v["DEPARTMENT_KEY"] = Key(relation.DepartmentSourceRowId!, "department");
                return [Candidate(row, "SYS_B_DEP_DET", "DEP_DET_KEY", "program", v)];
            default:
                v["RPT_MST_KEY"] = references.PeriodKey; v["IMPORT_TYPE"] = scope.Section.ToUpperInvariant();
                v["TEACHER_TYPE"] = TeacherRoleClassifier.Apply((string)v["TEACHER_TYPE"]!, (string)v["JOB_TITLE"]!);
                var path = TeacherPath(row);
                var (table, keyColumn, parentColumn, parentKey) = path switch
                {
                    "University" => ("SYS_B_UNI_TEA", "UNI_TEA_KEY", "UNIVERSITY_KEY", school),
                    "College" => ("SYS_B_COL_TEA", "COL_TEA_KEY", "COLLEGE_KEY", Key(relation.College!.RepresentativeSourceRowId, "college")),
                    _ => ("SYS_B_DEP_TEA", "DEP_TEA_KEY", "DEPARTMENT_KEY", Key(relation.DepartmentSourceRowId!, "department"))
                };
                return [Candidate(row, "SYS_B_TEACHER", "TEACHER_KEY", "teacher", v),
                    Candidate(row, table, keyColumn, "teacher-relation", new()
                    {
                        [parentColumn] = parentKey, ["TEACHER_KEY"] = Key(row.SourceRowId, "teacher"),
                        ["REGULAR"] = row.Schema.Name.EndsWith("主管", StringComparison.Ordinal) ? "-" : EmploymentType.Parse(Text(row, "專兼任")).Value!.Id
                    })];
        }
    }
    internal List<DatabaseCandidate> Wrong(StandardSourceRow row, Dictionary<string, object?> fields)
    {
        var v = new Dictionary<string, object?>(fields) { ["DATA_SOURCE"] = row.Provider, ["CUSTOMIEZ_UNIVERSITY_ID"] = Text(row, "校庫學校唯一識別碼") };
        if (row.Schema.Name == "學系")
        {
            v.Remove("ISCED_ID"); v["CUSTOMIEZ_COLLEGE_ID"] = Text(row, "校庫學院唯一識別碼");
            return [Candidate(row, "SYS_B_COLLEGE_WRONG", "COLLEGE_KEY", "wrong-college", new()
                { ["DATA_SOURCE"] = row.Provider, ["CUSTOMIEZ_UNIVERSITY_ID"] = Text(row, "校庫學校唯一識別碼"),
                    ["CUSTOMIEZ_COLLEGE_ID"] = Text(row, "校庫學院唯一識別碼"), ["COLLEGE_NAME"] = Text(row, "學院名稱") }),
                Candidate(row, "SYS_B_DEPARTMENT_WRONG", "DEPARTMENT_KEY", "wrong-department", v)];
        }
        if (row.Schema.Name == "學制")
        {
            foreach (var column in new[] { "CUSTOMIEZ_SYSTEM_ID", "Additional", "SchoolSystemType" }) v.Remove(column);
            v["CUSTOMIEZ_COLLEGE_ID"] = Text(row, "校庫學院唯一識別碼"); v["CUSTOMIEZ_DEPARTMENT_ID"] = Text(row, "校庫學系唯一識別碼");
            v["UniversityName"] = Text(row, "學校名稱"); v["CollegeName"] = Text(row, "學院名稱"); v["DepartmentName"] = Text(row, "學系名稱");
            v["COMMENT"] = "無法匯入資料列";
            return [Candidate(row, "SYS_B_DEP_DET_WRONG", "DET_WRONG_KEY", "wrong-program", v)];
        }
        if (!fields.ContainsKey("TEACHER_TYPE")) return [];
        v.Remove("IS_AGENT"); v.Remove("AGENT_NAME"); v["RPT_MST_KEY"] = references.PeriodKey; v["OFFICE"] = null;
        var path = TeacherPath(row);
        v["CUSTOMIEZ_COLLEGE_ID"] = path == "University" ? "-" : Text(row, "校庫學院唯一識別碼");
        v["CUSTOMIEZ_COLLEGE_NAME"] = path == "University" ? "-" : Text(row, "學院名稱");
        v["CUSTOMIEZ_DEPARTMENT_ID"] = path == "Department" ? Text(row, "校庫學系唯一識別碼") : "-";
        v["CUSTOMIEZ_DEPARTMENT_NAME"] = path == "Department" ? Text(row, "學系名稱") : null;
        v["CUSTOMIEZ_UNIT_ID"] = path == "University" ? Text(row, "校庫單位唯一識別碼") : null;
        v["CUSTOMIEZ_UNIT_NAME"] = path == "University" ? Text(row, "單位名稱") : null;
        return [Candidate(row, "SYS_B_TEACHER_WRONG", "TEACHER_WRONG_KEY", "wrong-teacher", v)];
    }
}
