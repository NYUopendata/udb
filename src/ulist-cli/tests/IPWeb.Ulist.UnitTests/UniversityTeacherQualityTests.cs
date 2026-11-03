using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class UniversityTeacherQualityTests
{
    private static readonly string[] TeacherSheets = ["行政教師", "院聘教師", "系聘教師"];

    [Theory]
    [InlineData(null, 1)]
    [InlineData("行政教師", 0)]
    [InlineData("院聘教師", 0)]
    [InlineData("系聘教師", 0)]
    public void AnyOneTeacherPathSatisfiesSchoolButManagersAloneDoNot(string? sheet, int missing)
    {
        var p = Package(sheet);
        var plan = Build(p);
        Assert.Equal(sheet is null ? 0 : 1, plan.Candidates.Count(c => c.Table == "SYS_B_TEACHER" && Equals(c.Values["TEACHER_TYPE"], "Teacher")));
        Assert.Contains(plan.Candidates, c => c.Table == "SYS_B_TEACHER" && Equals(c.Values["TEACHER_TYPE"], "Manager"));
        Assert.Equal(missing, plan.Issues.Count(i => i.Code == "UL-R24"));
        if (missing == 1)
        {
            var school = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY");
            var error = Assert.Single(plan.Candidates, c => c.Table == "SBR_IMPORT_ERROR" && Equals(c.Values["ERROR_DATA_KIND"], "ERROR_TEACHER"));
            Assert.Equal(school.SourceRowId, error.SourceRowId);
            Assert.Equal(school.Key, error.Values["UNIVERSITY_KEY"]);
            Assert.Equal("", error.Values["DATA_KEY"]);
            Assert.Equal("SYS_B_TEACHER", error.Values["TABLE_NAME"]);
            Assert.Equal("U_TEACHER", error.Values["ERROR_DATA_FORM"]);
            Assert.Equal("學校無任何師資", error.Values["COMMENT"]);
        }
        var comparison = QualityComparison.Compare(p, plan, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p));
        Assert.Empty(comparison.Mismatches);
        Assert.Equal(missing, comparison.ApprovedDifferences.GetValueOrDefault("ApprovedUniversityTeacherRequired"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RejectedOrWrongTeacherCannotSatisfySchool(bool wrong)
    {
        var p = ImportCandidateTests.Change(Package("系聘教師"), "系聘教師", wrong
            ? new() { ["校庫學系唯一識別碼"] = "absent" }
            : new() { ["教師姓名"] = new string('文', 1000) });
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_TEACHER" && Equals(c.Values["TEACHER_TYPE"], "Teacher"));
        if (wrong) Assert.Single(plan.Candidates, c => c.Table == "SYS_B_TEACHER_WRONG");
        Assert.Single(plan.Issues, i => i.Code == "UL-R24");
    }

    [Fact]
    public void AcceptedTeacherWithQualityIssuesStillCountsBeforePublication()
    {
        var p = ImportCandidateTests.Change(Package("系聘教師"), "系聘教師", new() { ["學術專長"] = "?" });
        var plan = Build(p);
        var teacher = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_TEACHER" && Equals(c.Values["TEACHER_TYPE"], "Teacher"));
        Assert.Equal("N", teacher.Values["ACTIVE"]);
        Assert.Contains(plan.Issues, i => i.SourceRowId == teacher.SourceRowId && i.Disposition == "Quality");
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R24");
    }

    [Fact]
    public void AnotherSchoolOrProviderCannotSupplyTheMissingSchoolsTeacher()
    {
        var p = Package("行政教師");
        var school = p.Tables.Single(t => t.Schema.Name == "學校").Rows.Single();
        var extras = new[] { (Id: "other-school", Provider: school.Provider, SchoolId: "S2"),
            (Id: "other-provider", Provider: school.Provider == "HEDB" ? "TVEDB" : "HEDB", SchoolId: school.Text("校庫學校唯一識別碼")) }
            .Select((v, n) => new StandardSourceRow(school.Schema, school.RowNumber + n + 1,
                school.Schema.Headers.Select((h, i) => h switch
                { "來源列識別碼" => v.Id, "來源單位" => v.Provider, "校庫學校唯一識別碼" => v.SchoolId, _ => school.Values[i] }))).ToArray();
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        foreach (var row in extras) origins[row.SourceRowId] = origins[school.SourceRowId] with { SourceRowId = row.SourceRowId, StandardRow = row.RowNumber };
        p = p with { Origins = origins, Tables = p.Tables.Select(t => t.Schema.Name == "學校" ? new StandardSourceTable(t.Schema, [school, ..extras]) : t).ToArray() };
        var plan = Build(p);
        Assert.Equal(3, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY"));
        Assert.Equal(new[] { "other-provider", "other-school" }, plan.Issues.Where(i => i.Code == "UL-R24").Select(i => i.SourceRowId).Order().ToArray());
    }

    [Fact]
    public void RejectedSchoolDoesNotProduceOrphanSchoolQualityError()
    {
        var p = ImportCandidateTests.Change(Package(null), "學校", new() { ["學校中文名稱"] = new string('文', 81) });
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY");
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R24");
    }

    private static VerifiedImportPackage Package(string? onlySheet)
    {
        var p = ImportCandidateTests.Fixture();
        foreach (var sheet in new[] { "行政主管", "學院主管", "系所主管" })
            p = ImportCandidateTests.Change(p, sheet, new() { ["是否代理"] = "否", ["職稱"] = "主任" });
        var tables = p.Tables.Select(t => TeacherSheets.Contains(t.Schema.Name)
            ? new StandardSourceTable(t.Schema, t.Schema.Name == onlySheet ? t.Rows.Take(1).ToArray() : []) : t).ToArray();
        var retained = tables.SelectMany(t => t.Rows).Select(r => r.SourceRowId).ToHashSet();
        return p with { Tables = tables, Origins = p.Origins.Where(x => retained.Contains(x.Key) || x.Value.Disposition != "emitted").ToDictionary(x => x.Key, x => x.Value) };
    }
    private static ImportCandidatePlan Build(VerifiedImportPackage p) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
}
