using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class CollegeSchoolQualityTests
{
    [Theory]
    [InlineData("示範學院", "無", "無", 0)]
    [InlineData("示範技術學院", "C1", "無", 1)]
    [InlineData("示範學院", "無", "工程學院", 1)]
    [InlineData("示範學院", "C1", "工程學院", 1)]
    [InlineData("示範學院", "", "", 1)]
    [InlineData("示範學院", "-", "-", 1)]
    [InlineData("示範大學", "C1", "工程學院", 0)]
    [InlineData("示範大學學院", "C1", "工程學院", 1)]
    [InlineData("示範學院附設專科", "C1", "工程學院", 0)]
    public void CollegeSchoolRequiresBothNoneWithoutChangingSource(string schoolName, string id, string name, int errors)
    {
        var p = Package(schoolName, id, name);
        var plan = Build(p);
        var college = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_COLLEGE");
        Assert.Equal(id, college.Values["CUSTOMIEZ_COLLEGE_ID"]);
        Assert.Equal(name, college.Values["COLLEGE_NAME"]);
        Assert.Equal(errors, plan.Issues.Count(i => i.Code == "UL-R25"));
        if (errors != 0)
        {
            var issue = Assert.Single(plan.Issues, i => i.Code == "UL-R25");
            Assert.Equal("Quality", issue.Disposition);
            Assert.Equal(college.SourceRowId, issue.SourceRowId);
            var error = Assert.Single(plan.Candidates, c => c.Table == "SBR_IMPORT_ERROR" && Equals(c.Values["COMMENT"], "學校本身為學院時，校庫學院唯一識別碼及學院名稱須皆為無"));
            Assert.Equal(college.Key, error.Values["DATA_KEY"]);
            Assert.Equal("SYS_B_COLLEGE", error.Values["TABLE_NAME"]);
            Assert.Equal("U_COLLEGE", error.Values["ERROR_DATA_FORM"]);
        }
    }

    [Fact]
    public void ApprovedCollegeRequirementIsSeparateFromOriginalQualityErrors()
    {
        var p = Package("示範學院", "C1", "工程學院");
        var comparison = QualityComparison.Compare(p, Build(p), ImportCandidateTests.References(), ImportCandidateTests.Campuses(p));
        Assert.Empty(comparison.Mismatches);
        Assert.Equal(1, comparison.ApprovedDifferences["ApprovedCollegeSchoolFields"]);
    }

    [Fact]
    public void RejectedSchoolDoesNotProduceOrphanCollegeError()
    {
        var p = Package(new string('文', 81) + "學院", "C1", "工程學院");
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_COLLEGE");
        Assert.DoesNotContain(plan.Issues, i => i.Code == "UL-R25");
    }

    [Fact]
    public void ValidCollegeDoesNotHideAnotherInvalidCollegeOrAffectOtherSchool()
    {
        var p = Package("示範學院", "無", "無");
        void Append(string sheet, string sourceId, Dictionary<string, string?> changes)
        {
            var table = p.Tables.Single(t => t.Schema.Name == sheet);
            var original = table.Rows[0];
            changes["來源列識別碼"] = sourceId;
            var row = new StandardSourceRow(table.Schema, table.Rows.Max(r => r.RowNumber) + 1,
                table.Schema.Headers.Select((h, i) => changes.GetValueOrDefault(h, original.Values[i])));
            var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
            origins[sourceId] = origins[original.SourceRowId] with { SourceRowId = sourceId, StandardRow = row.RowNumber };
            p = p with { Tables = p.Tables.Select(t => t == table ? new StandardSourceTable(t.Schema, [..t.Rows, row]) : t).ToArray(), Origins = origins };
        }
        Append("學系", "invalid-college", new() { ["校庫學院唯一識別碼"] = "C2", ["學院名稱"] = "工程學院", ["校庫學系唯一識別碼"] = "D2" });
        Append("學校", "other-school", new() { ["校庫學校唯一識別碼"] = "S2", ["學校中文名稱"] = "另一大學" });
        Append("學系", "other-school-college", new() { ["校庫學校唯一識別碼"] = "S2", ["校庫學院唯一識別碼"] = "C2", ["學院名稱"] = "工程學院" });
        var plan = Build(p);
        Assert.Equal(3, plan.Candidates.Count(c => c.Table == "SYS_B_COLLEGE"));
        Assert.Equal("invalid-college", Assert.Single(plan.Issues, i => i.Code == "UL-R25").SourceRowId);
    }

    private static VerifiedImportPackage Package(string schoolName, string id, string name)
    {
        var p = ImportCandidateTests.Change(ImportCandidateTests.Fixture(), "學校", new() { ["學校中文名稱"] = schoolName });
        foreach (var sheet in new[] { "學系", "學制", "學院主管", "院聘教師", "系所主管", "系聘教師" })
            p = ImportCandidateTests.Change(p, sheet, new() { ["校庫學院唯一識別碼"] = id, ["學院名稱"] = name });
        foreach (var sheet in new[] { "行政主管", "學院主管", "系所主管" })
            p = ImportCandidateTests.Change(p, sheet, new() { ["是否代理"] = "否", ["職稱"] = "主任" });
        return p;
    }
    private static ImportCandidatePlan Build(VerifiedImportPackage p) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
}
