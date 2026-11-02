using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class ImportSourceRelationTests
{
    private readonly StandardWorkbookContract contract = new();
    private StandardSourceRow Row(string sheet, string id, string provider = "HEDB", string school = "s1", string college = "c1", string department = "d1")
    {
        var schema = contract.Sheets.Single(s => s.Name == sheet);
        var values = schema.Headers.Select(h => h switch
        {
            "來源單位" => provider, "來源列識別碼" => id, "校庫學校唯一識別碼" => school,
            "校庫學院唯一識別碼" => college, "校庫學系唯一識別碼" => department,
            "學院名稱" => "測試學院", "校庫人員唯一識別碼" => "same-person-id", _ => ""
        }).ToArray();
        return new(schema, 2, values);
    }
    private ImportSourceRelationPlan Build(params StandardSourceRow[] rows) =>
        new ImportSourceRelationService().Build(rows.GroupBy(r => r.Schema.Name).Select(g => new StandardSourceTable(g.First().Schema, g.ToArray())).ToArray());

    [Fact]
    public void DepartmentDerivesCollege_AndAllThreeTeacherPathsRetainRepeatedRows()
    {
        var rows = new[] { Row("學校", "s"), Row("學系", "d"), Row("學制", "program") }
            .Concat(new[] { "行政教師", "行政主管", "院聘教師", "學院主管", "系聘教師", "系所主管" }
                .SelectMany((name, i) => new[] { Row(name, $"person{i}-1"), Row(name, $"person{i}-2") })).ToArray();
        var plan = Build(rows);
        Assert.Equal(15, plan.Rows.Count);
        Assert.All(plan.Rows, result => Assert.True(result.IsResolved, result.IssueCode));
        var college = Assert.Single(plan.Colleges);
        Assert.Equal("d", college.RepresentativeSourceRowId);
        Assert.Equal("測試學院", college.Name);
        Assert.Equal("d", plan.Rows.Single(r => r.Source.SourceRowId == "program").DepartmentSourceRowId);
        Assert.Equal(12, plan.Rows.Count(r => r.Source.Text("來源列識別碼").StartsWith("person", StringComparison.Ordinal)));
    }

    [Fact]
    public void SameExternalIdentifiers_InTwoProviders_NeverShareParents()
    {
        var plan = Build(Row("學校", "hs"), Row("學系", "hd"), Row("學校", "ts", "TVEDB"), Row("學系", "td", "TVEDB"),
            Row("系聘教師", "ht"), Row("系聘教師", "tt", "TVEDB"));
        Assert.Equal(2, plan.Colleges.Count);
        Assert.Equal("hd", plan.Rows.Single(r => r.Source.SourceRowId == "ht").DepartmentSourceRowId);
        Assert.Equal("td", plan.Rows.Single(r => r.Source.SourceRowId == "tt").DepartmentSourceRowId);
    }

    [Fact]
    public void MissingSchool_DoesNotBorrowOtherProvidersSchool()
    {
        var plan = Build(Row("學校", "s"), Row("系聘教師", "t", "TVEDB"));
        Assert.Equal("SchoolNotFound", plan.Rows.Single(r => r.Source.SourceRowId == "t").IssueCode);
    }

    [Fact]
    public void DepartmentLookup_RequiresBothSchoolAndCollege()
    {
        var plan = Build(Row("學校", "s1"), Row("學校", "s2", school: "s2"), Row("學系", "d1"),
            Row("學系", "d2", college: "c2", department: "d2"), Row("系聘教師", "wrong-college", college: "c2"),
            Row("系聘教師", "wrong-school", school: "s2"));
        Assert.Equal("DepartmentNotFound", plan.Rows.Single(r => r.Source.SourceRowId == "wrong-college").IssueCode);
        Assert.Equal("CollegeNotFound", plan.Rows.Single(r => r.Source.SourceRowId == "wrong-school").IssueCode);
    }

    [Fact]
    public void DuplicateDepartmentIdentity_UsesLegacyFirstParent_WhileRetainingEverySourceRow()
    {
        var legacy = new ImportExcel.College();
        legacy.AddDepartment(new ImportExcel.Department { CUSTOMIEZ_DEPARTMENT_ID = "d1", DepartmentKey = "first" });
        legacy.AddDepartment(new ImportExcel.Department { CUSTOMIEZ_DEPARTMENT_ID = "d1", DepartmentKey = "second" });
        Assert.Equal("first", Assert.Single(legacy.Departments).DepartmentKey);
        var plan = Build(Row("學校", "s"), Row("學系", "d1"), Row("學系", "d2"), Row("系聘教師", "t"));
        Assert.Single(plan.Colleges);
        Assert.Equal(4, plan.Rows.Count);
        Assert.All(plan.Rows, r => Assert.True(r.IsResolved, r.IssueCode));
        Assert.All(plan.Rows.Where(r => r.Source.Schema.Name != "學校"), r => Assert.Equal("d1", r.DepartmentSourceRowId));
        Assert.True(plan.Rows.Single(r => r.Source.SourceRowId == "d2").ReusesExistingParent);
        Assert.False(plan.Rows.Single(r => r.Source.SourceRowId == "t").ReusesExistingParent);
    }

    [Fact]
    public void DuplicateSchoolIdentity_UsesFirstParentWithoutDroppingSourceRows()
    {
        var plan = Build(Row("學校", "s1"), Row("學校", "s2"), Row("學系", "d"));
        Assert.Equal(3, plan.Rows.Count);
        Assert.All(plan.Rows, r => Assert.Equal("s1", r.SchoolSourceRowId));
        Assert.All(plan.Rows, r => Assert.True(r.IsResolved, r.IssueCode));
        Assert.True(plan.Rows.Single(r => r.Source.SourceRowId == "s2").ReusesExistingParent);
    }

    [Fact]
    public void RejectedSchool_CascadesToChildrenWithoutDroppingTheirSourceRows()
    {
        var rows = new[] { Row("學校", "s"), Row("學系", "d"), Row("系聘教師", "t") };
        var tables = rows.GroupBy(r => r.Schema.Name).Select(g => new StandardSourceTable(g.First().Schema, g.ToArray())).ToArray();
        var plan = new ImportSourceRelationService().Build(tables, new HashSet<string> { "s" });
        Assert.Equal(3, plan.Rows.Count);
        Assert.Equal("SourceRowRejectedBeforeRelations", plan.Rows[0].IssueCode);
        Assert.Equal("SchoolNotFound", plan.Rows[1].IssueCode);
        Assert.Equal("SchoolNotFound", plan.Rows[2].IssueCode);
    }

    [Fact]
    public void AdministrativeTeacher_DoesNotRequireAnAdministrativeUnitRow()
    {
        var plan = Build(Row("學校", "s"), Row("行政教師", "t"));
        Assert.True(plan.Rows[1].IsResolved);
        Assert.Equal("s", plan.Rows[1].SchoolSourceRowId);
    }

    [Fact]
    public void TeacherDuplication_IsAnExplicitUserExceptionToLegacyBehavior()
    {
        var legacy = new ImportExcel.Department();
        var first = ImportExcel.UlistInputModel.Teacher.CreateNew("same-person-id", "測試人員", "男", "", "講師");
        var second = ImportExcel.UlistInputModel.Teacher.CreateNew("same-person-id", "測試人員", "男", "", "講師");
        Assert.True(legacy.AddTeacher(first).Success);
        Assert.False(legacy.AddTeacher(second).Success);
        var plan = Build(Row("學校", "s"), Row("學系", "d"), Row("系聘教師", "t1"), Row("系聘教師", "t2"));
        Assert.Equal(2, plan.Rows.Count(r => r.Source.Schema.Name == "系聘教師" && r.IsResolved));
        Assert.All(plan.Rows.Where(r => r.Source.Schema.Name == "系聘教師"), r => Assert.False(r.ReusesExistingParent));
    }
}
