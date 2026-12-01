using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class CollegeManagerQualityTests
{
    [Theory]
    [InlineData(false, true, "Y", "一般系所", "工程學院", 1, 0)]
    [InlineData(false, false, "Y", "一般系所", "工程學院", 1, 1)]
    [InlineData(true, false, "Y", "一般系所", "工程學院", 0, 1)]
    [InlineData(false, true, "N", "一般系所", "工程學院", 0, 0)]
    [InlineData(false, false, "N", "一般系所", "工程學院", 0, 0)]
    [InlineData(false, true, "Y", "一般系所", "不分院", 0, 0)]
    [InlineData(false, true, "Y", "特殊專班", "工程學院", 1, 0)]
    // U25: the TVEDB fixture has no 單位類別; a blank is stored as 一般系所, so the department rule now applies to TVEDB too.
    [InlineData(false, false, "Y", "", "工程學院", 1, 1)]
    [InlineData(false, false, "正常", "", "工程學院", 1, 1)]
    [InlineData(false, false, "已停招", "", "工程學院", 0, 0)]
    public void CollegeAndDepartmentManagerRequirementsAreIndependent(bool collegeManager, bool departmentManager,
        string status, string category, string collegeName, int collegeErrors, int departmentErrors)
    {
        var p = Package(collegeManager, departmentManager, status, category, collegeName);
        var plan = Build(p);
        Assert.Equal(collegeErrors, plan.Issues.Count(i => i.Code == "UL-R06"));
        Assert.Equal(departmentErrors, plan.Issues.Count(i => i.Code == "UL-R05"));
        if (collegeErrors == 1)
        {
            var college = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_COLLEGE");
            var error = Assert.Single(plan.Candidates, c => c.Table == "SBR_IMPORT_ERROR" && Equals(c.Values["ERROR_DATA_KIND"], "ERROR_COL_M"));
            Assert.Equal(college.Key, error.Values["DATA_KEY"]);
            Assert.Equal(college.SourceRowId, error.SourceRowId);
            Assert.Equal("SYS_B_COL_TEA", error.Values["TABLE_NAME"]);
            Assert.Equal("C_MANAGER", error.Values["ERROR_DATA_FORM"]);
            Assert.Equal("學院無任何學院主管", error.Values["COMMENT"]);
        }
    }

    [Fact]
    public void CorrectedCollegeRuleIsAnExplicitDifferenceFromTheUntouchedLegacyLoop()
    {
        var p = Package(false, true, "Y", "一般系所", "工程學院");
        var comparison = QualityComparison.Compare(p, Build(p), ImportCandidateTests.References(), ImportCandidateTests.Campuses(p));
        Assert.Empty(comparison.Mismatches);
        Assert.Equal(1, comparison.ApprovedDifferences["ApprovedCollegeManagerRecruitingDepartment"]);
        Assert.Single(comparison.ExpectedIssues, i => i.Kind == "ERROR_COL_M");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MissingOrRejectedProgramDoesNotEstablishRecruitingDepartment(bool rejected)
    {
        var p = Package(false, true, "Y", "一般系所", "工程學院");
        p = rejected ? ImportCandidateTests.Change(p, "學制", new() { ["最高修業年限"] = "invalid-number" }) : Without(p, "學制");
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R06");
        Assert.Contains(plan.Issues, i => i.Message == "學系無任何學制");
    }

    [Fact]
    public void OneRecruitingProgramIsEnoughAndDoesNotLeakToAnotherCollege()
    {
        var p = Package(false, true, "N", "一般系所", "工程學院");
        p = Append(p, "學制", new() { ["學制狀態"] = "Y", ["班別名稱"] = "另一班別" }, "recruiting-program");
        p = Append(p, "學系", new() { ["校庫學院唯一識別碼"] = "C2", ["學院名稱"] = "另一學院",
            ["校庫學系唯一識別碼"] = "D2" }, "other-college-department");
        var plan = Build(p);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_COLLEGE"));
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_DEP_DET"));
        var college = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_COLLEGE" && Equals(c.Values["COLLEGE_NAME"], "工程學院"));
        Assert.Equal(college.SourceRowId, Assert.Single(plan.Issues, i => i.Code == "UL-R06").SourceRowId);
    }

    private static VerifiedImportPackage Package(bool collegeManager, bool departmentManager, string status, string category, string name)
    {
        var p = ImportCandidateTests.Change(ImportCandidateTests.Fixture(), "學制", new()
        { ["最高修業年限"] = "6", ["一般修業年限"] = "4", ["畢業學分"] = "128", ["學制狀態"] = status, ["單位類別"] = category });
        p = ImportCandidateTests.Change(p, "學系", new() { ["學院名稱"] = name });
        foreach (var sheet in new[] { "學院主管", "系所主管" })
            p = ImportCandidateTests.Change(p, sheet, new() { ["是否代理"] = "否", ["職稱"] = "主任" });
        if (!collegeManager) p = Without(p, "學院主管");
        if (!departmentManager) p = Without(p, "系所主管");
        return p;
    }
    private static VerifiedImportPackage Without(VerifiedImportPackage p, string sheet) => p with
    {
        Tables = p.Tables.Select(t => t.Schema.Name == sheet ? new StandardSourceTable(t.Schema, []) : t).ToArray(),
        Origins = p.Origins.Where(x => x.Value.StandardSheet != sheet).ToDictionary(x => x.Key, x => x.Value)
    };
    private static VerifiedImportPackage Append(VerifiedImportPackage p, string sheet, Dictionary<string, string?> changes, string id)
    {
        var table = p.Tables.Single(t => t.Schema.Name == sheet);
        var original = table.Rows[0];
        changes["來源列識別碼"] = id;
        var row = new StandardSourceRow(table.Schema, table.Rows.Max(r => r.RowNumber) + 1,
            table.Schema.Headers.Select((h, i) => changes.GetValueOrDefault(h, original.Values[i])));
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        origins[id] = origins[original.SourceRowId] with { SourceRowId = id, StandardRow = row.RowNumber };
        return p with { Tables = p.Tables.Select(t => t == table ? new StandardSourceTable(t.Schema, [..t.Rows, row]) : t).ToArray(), Origins = origins };
    }
    private static ImportCandidatePlan Build(VerifiedImportPackage p) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
}
