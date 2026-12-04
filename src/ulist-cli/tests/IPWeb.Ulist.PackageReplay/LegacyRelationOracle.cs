using IPWeb.Ulist.Application;
using Legacy = ImportExcel;
using Model = ImportExcel.UlistInputModel;

internal static class LegacyRelationOracle
{
    // Runs unchanged Organization/College/Department relation methods. It does
    // not run WinForms, field conversions, SQL writes, or quality validation.
    internal static object Verify(VerifiedImportPackage package, ImportSourceRelationPlan plan)
    {
        var schools = new Dictionary<(string Provider, string School), Model.Organization>();
        var rows = package.Tables.SelectMany(t => t.Rows).ToArray();
        (string, string) Key(StandardSourceRow r) => (r.Provider, r.Text("校庫學校唯一識別碼"));
        foreach (var row in rows.Where(r => r.Schema.Name == "學校"))
        {
            // UlistAppService.AddUniversity's first-school lookup, scoped by
            // provider because the new input explicitly combines two sources.
            schools.TryAdd(Key(row), new Model.Organization
            {
                CUSTOMIEZ_UNIVERSITY_ID = row.Text("校庫學校唯一識別碼"),
                University_Key = row.SourceRowId
            });
        }
        foreach (var row in rows.Where(r => r.Schema.Name == "學系"))
        {
            if (!schools.TryGetValue(Key(row), out var school)) continue;
            school.AddCollege(new Legacy.College
            {
                CUSTOMIEZ_COLLEGE_ID = row.Text("校庫學院唯一識別碼"),
                Name = row.Text("學院名稱"), CollegeKey = row.SourceRowId
            });
            school.AddDepartment(new Legacy.Department
            {
                CUSTOMIEZ_COLLEGE_ID = row.Text("校庫學院唯一識別碼"),
                CUSTOMIEZ_DEPARTMENT_ID = row.Text("校庫學系唯一識別碼"), DepartmentKey = row.SourceRowId
            });
        }
        if (schools.Values.Sum(s => s.Colleges.Count()) != plan.Colleges.Count)
            throw new InvalidOperationException("LegacyCollegeCountMismatch");
        var exceptions = 0;
        foreach (var result in plan.Rows)
        {
            var row = result.Source;
            schools.TryGetValue(Key(row), out var school);
            if (school?.University_Key != result.SchoolSourceRowId)
                throw new InvalidOperationException("LegacySchoolReferenceMismatch");
            var name = row.Schema.Name;
            var needsCollege = name is "學系" or "學制" or "學院主管" or "院聘教師" or "系所主管" or "系聘教師";
            var needsDepartment = name is "學系" or "學制" or "系所主管" or "系聘教師";
            var college = needsCollege ? school?.Colleges.FirstOrDefault(c => c.CUSTOMIEZ_COLLEGE_ID == row.Text("校庫學院唯一識別碼")) : null;
            var department = needsDepartment ? college?.Departments.FirstOrDefault(d => d.CUSTOMIEZ_DEPARTMENT_ID == row.Text("校庫學系唯一識別碼")) : null;
            if (college?.CollegeKey != result.College?.RepresentativeSourceRowId || department?.DepartmentKey != result.DepartmentSourceRowId)
                throw new InvalidOperationException("LegacyParentReferenceMismatch");
            var expectedResolved = school is not null && (!needsCollege || college is not null) && (!needsDepartment || department is not null);
            if (expectedResolved != result.IsResolved) throw new InvalidOperationException("LegacyRelationOutcomeMismatch");
            if (school is null) continue;
            if (name == "學制")
            {
                var added = school.AddEduSustem(new Model.Domain.SchoolSystem
                {
                    CUSTOMIEZ_COLLEGE_ID = row.Text("校庫學院唯一識別碼"),
                    CUSTOMIEZ_DEPARTMENT_ID = row.Text("校庫學系唯一識別碼")
                });
                if (added != result.IsResolved) throw new InvalidOperationException("LegacyProgramAttachmentMismatch");
            }
            if (name is "行政主管" or "行政教師" or "學院主管" or "院聘教師" or "系所主管" or "系聘教師")
            {
                var teacher = new Model.Teacher
                {
                    // Only original external ID participates in this method.
                    // Other personal fields are synthetic to isolate relations.
                    Information = Model.PersonalInformation.FromString("", "測試人員", "男", row.Text("校庫人員唯一識別碼")),
                    CollegeId = needsCollege ? row.Text("校庫學院唯一識別碼") : "",
                    ExternalDepartmentId = needsDepartment ? row.Text("校庫學系唯一識別碼") : ""
                };
                var objective = needsDepartment ? Model.Objective.Department : needsCollege ? Model.Objective.College : Model.Objective.Unit;
                var old = school.AddTeacher(objective, teacher);
                if (old.Success && !result.IsResolved) throw new InvalidOperationException("LegacyTeacherUnexpectedRejection");
                if (!old.Success && result.IsResolved) exceptions++; // User expressly removes old teacher-ID deduplication.
            }
        }
        return new { RowsCompared = plan.Rows.Count, ParentReferencesMatched = true,
            LegacyTeacherIdDedupExceptions = exceptions, SourceProviderIsolationIsExplicit = true,
            LegacyWinFormsExecuted = false, FieldAndBusinessValidationExecuted = false };
    }
}
