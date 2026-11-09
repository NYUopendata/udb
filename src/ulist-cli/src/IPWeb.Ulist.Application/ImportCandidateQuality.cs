using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.Application;

internal sealed record ProjectedQuality(CandidateIssue Issue, CandidateKey? DataKey);
internal static class ImportCandidateQuality
{
    internal static IReadOnlyList<ProjectedQuality> Apply(IReadOnlyList<DatabaseCandidate> candidates,
        IReadOnlyDictionary<string, StandardSourceRow> source, IReadOnlyDictionary<string, SourceRelationResult> relations)
    {
        var result = new List<ProjectedQuality>();
        var byTable = candidates.ToLookup(c => c.Table);
        var children = candidates.SelectMany(c => c.Values.Where(p => p.Value is CandidateKey && p.Key != c.KeyColumn)
            .Select(p => (Parent: (CandidateKey)p.Value!, Child: c))).ToLookup(p => p.Parent, p => p.Child);
        var teachers = byTable["SYS_B_TEACHER"].ToDictionary(c => c.Key);
        string S(DatabaseCandidate c, string column) => c.Values.GetValueOrDefault(column) as string ?? "";
        void Add(DatabaseCandidate c, string table, string form, string kind, string message, string check,
            string column = "", string rule = "LegacyImportQuality", bool emptyDataKey = false, string? eligibility = null)
            => result.Add(new(new(c.SourceRowId, rule, column, message, "Quality", table, form, kind, check, eligibility), emptyDataKey ? null : c.Key));
        TelecomNumber Phone(DatabaseCandidate c) => TelecomNumber.Parse(S(c, "AREA_PHONE_NUMBER"), S(c, "PHONE"), S(c, "EXTENSION")).Value!;
        TelecomNumber Fax(DatabaseCandidate c) => TelecomNumber.Parse(S(c, "AREA_FAX_NUMBER"), S(c, "FAX"), "").Value!;
        bool HasManager(CandidateKey parent, string relationTable) => children[parent].Where(c => c.Table == relationTable)
            .Any(c => teachers.TryGetValue((CandidateKey)c.Values["TEACHER_KEY"]!, out var teacher) && S(teacher, "TEACHER_TYPE") == "Manager");
        // Normal candidates have already passed parent closure. Group the three
        // teacher paths by their resolved school source, preserving provider isolation.
        var schoolsWithTeachers = teachers.Values.Where(c => S(c, "TEACHER_TYPE") == "Teacher")
            .Select(c => relations[c.SourceRowId].SchoolSourceRowId!).ToHashSet(StringComparer.Ordinal);
        foreach (var c in byTable["SYS_B_TEACHER"])
        {
            var path = ImportRowProjector.TeacherPath(source[c.SourceRowId]);
            var quality = TeacherImportQuality.Apply(new(path, S(c, "TEACHER_TYPE"), S(c, "TEACHER_NAME"), S(c, "EXPERTISE"),
                TelecomNumber.Parse(S(c, "AREA_PHONE_NUMBER"), S(c, "PHONE"), S(c, "EXTENSION")).Value,
                TelecomNumber.Parse(S(c, "AREA_FAX_NUMBER"), S(c, "FAX"), "").Value, S(c, "EMAIL")));
            foreach (var issue in quality) Add(c, issue.Table, issue.Form, issue.Kind, issue.Message, issue.CheckId,
                rule: issue.CheckId == "approved-reporting-length" ? "UL-R21" : "LegacyTeacherQuality");
        }
        foreach (var c in byTable["SYS_B_UNIVERSITY_AREA"])
            foreach (var issue in CampusImportQuality.Apply(S(c, "ADDRESS_NUMBER"), Phone(c), Fax(c), S(c, "ADDRESS"), S(c, "AREA_NAME")))
                Add(c, issue.Table, issue.Form, issue.Kind, issue.Message, issue.CheckId,
                    rule: issue.CheckId == "postal-code" ? "UL-R20" : "LegacyCampusQuality");
        foreach (var c in byTable["SYS_B_UNIT"].Concat(byTable["SYS_B_DEPARTMENT"]))
            foreach (var issue in OrganizationContactQuality.Apply(c.Table == "SYS_B_UNIT", Phone(c), Fax(c), S(c, "E_MAIL"), S(c, "WEB_ADDRESS")))
                Add(c, issue.Table, issue.Form, issue.Kind, issue.Message, issue.CheckId, rule: "LegacyOrganizationContact");
        foreach (var school in byTable["SYS_B_UNIVERSITY"])
        {
            var group = children[school.Key].ToLookup(c => c.Table);
            foreach (var issue in UniversityTeacherCanNotBeEmpty.Apply(schoolsWithTeachers.Contains(school.SourceRowId)).Issues)
                Add(school, "SYS_B_TEACHER", "U_TEACHER", issue.ErrorKind, issue.Message, issue.CheckId,
                    rule: issue.RuleId, emptyDataKey: true);
            var mainCampus = MainCampusCanNotBeEmpty.Apply(group["SYS_B_UNIVERSITY_AREA"].Select(c => S(c, "UNIVERSITY_TYPE")));
            foreach (var issue in mainCampus.Issues)
                Add(school, "SYS_B_UNIVERSITY_AREA", "U_AREA", issue.ErrorKind, issue.Message, issue.CheckId,
                    column: "校區分類", rule: issue.RuleId, emptyDataKey: true);
            foreach (var issue in UniversityImportQuality.Apply(S(school, "COMMENT"), group["SYS_B_UNIVERSITY_DETAIL"].Select(c => S(c, "MODFIY_TYPE")).ToArray(),
                group["SYS_B_UNIVERSITY_AREA"].Any(), HasManager(school.Key, "SYS_B_UNI_TEA"), group["SYS_B_COLLEGE"].Any()))
                Add(school, issue.Table, issue.Form, issue.Kind, issue.Message, issue.CheckId, rule: "LegacyUniversityQuality", emptyDataKey: true);
        }
        var schools = byTable["SYS_B_UNIVERSITY"].ToDictionary(c => c.Key);
        var departments = byTable["SYS_B_DEPARTMENT"].ToDictionary(c => c.Key);
        foreach (var college in byTable["SYS_B_COLLEGE"])
        {
            var school = schools[(CandidateKey)college.Values["UNIVERSITY_KEY"]!];
            foreach (var issue in CollegeSchoolFieldsMustBeNone.Apply(S(school, "UNIVERSITY_SORT"),
                S(college, "CUSTOMIEZ_COLLEGE_ID"), S(college, "COLLEGE_NAME")).Issues)
                Add(college, "SYS_B_COLLEGE", "U_COLLEGE", issue.ErrorKind, issue.Message, issue.CheckId,
                    column: "校庫學院唯一識別碼、學院名稱", rule: issue.RuleId);
            var group = children[college.Key].Where(c => c.Table == "SYS_B_COLLEGE_GROUP").Select(c => departments[(CandidateKey)c.Values["DEPARTMENT_KEY"]!]).ToArray();
            if (group.Length == 0) Add(college, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系", "college-department-empty");
            var hasRecruitingDepartment = false;
            foreach (var department in group)
            {
                var programs = children[department.Key].Where(c => c.Table == "SYS_B_DEP_DET").ToArray();
                if (programs.Any(c => S(c, "STATUS") == "Y")) hasRecruitingDepartment = true;
                var managerRule = DepartmentManagerCanNotBeEmpty.Apply(HasManager(department.Key, "SYS_B_DEP_TEA"),
                    programs.Select(c => new DepartmentProgram(S(c, "STATUS"), S(c, "SchoolSystemType"))).ToArray());
                foreach (var issue in managerRule.Issues) Add(department, "SYS_B_DEP_TEA", "D_MANAGER", issue.ErrorKind, issue.Message, issue.CheckId, rule: issue.RuleId);
                if (programs.Length == 0) Add(department, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制", "program-empty");
                foreach (var program in programs)
                {
                    var duration = ImportDurationValidation.Apply(S(program, "STATUS"), (decimal?)program.Values["REQUIRED_YEAR"]!,
                        (decimal?)program.Values["MAX_REQUIRED_YEAR"]!, (decimal?)program.Values["REQUIRED_CREDIT"]!, S(program, "COMMENT"));
                    var eligibility = DurationErrorReportEligibility.Apply(S(program, "Additional"), S(department, "DEPARTMENT_NAME"), S(program, "COMMENT")).ToString();
                    foreach (var issue in duration.Issues) Add(program, "SYS_B_DEP_DET", "U_DEP_DET", issue.ErrorKind, issue.Message, issue.CheckId, rule: issue.RuleId, eligibility: eligibility);
                }
            }
            var collegeRule = CollegeManagerCanNotBeEmpty.Apply(HasManager(college.Key, "SYS_B_COL_TEA"), hasRecruitingDepartment, S(college, "COLLEGE_NAME"),
                S(school, "UNIVERSITY_TYPE") == "Air");
            foreach (var issue in collegeRule.Issues) Add(college, "SYS_B_COL_TEA", "C_MANAGER", issue.ErrorKind, issue.Message, issue.CheckId, rule: issue.RuleId);
        }
        return result.AsReadOnly();
    }
}
