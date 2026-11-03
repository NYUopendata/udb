using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.UnitTests;

public sealed class MainCampusQualityTests
{
    [Fact]
    public void MultipleMainCampusesAreAllowedAndNullOrUnknownCategoriesDoNotCount()
    {
        Assert.Equal(RuleOutcome.Passed, MainCampusCanNotBeEmpty.Apply(["0", "0", "1"]).Outcome);
        Assert.Equal(RuleOutcome.Violated, MainCampusCanNotBeEmpty.Apply([null, "", "-1", "1", "2", "3"]).Outcome);
        Assert.Equal(RuleOutcome.Violated, MainCampusCanNotBeEmpty.Apply([]).Outcome);
    }

    [Theory]
    [InlineData("校本部", false)]
    [InlineData("本部", false)]
    [InlineData("分部", true)]
    [InlineData("校區", true)]
    [InlineData("校外教學", true)]
    [InlineData("未知", true)]
    [InlineData("", true)]
    public void CampusCategoryDeterminesMainCampusEvenWhenDeliveryIsYes(string category, bool missing)
    {
        var p = ImportCandidateTests.Change(ImportCandidateTests.Fixture(), "校區", new()
        { ["校區分類"] = category, ["郵遞區號"] = "001234" });
        var plan = Build(p);
        if (category is "未知" or "")
            Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
        else
        {
            var campus = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
            Assert.Equal("Y", campus.Values["COL_OF_LEETER"]);
        }
        Assert.Equal(missing ? 1 : 0, plan.Issues.Count(i => i.Message == "無校本部"));
        if (missing)
        {
            var school = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY");
            var issue = Assert.Single(plan.Issues, i => i.Message == "無校本部");
            Assert.Equal("UL-R04", issue.Code);
            Assert.Equal("Quality", issue.Disposition);
            Assert.Equal(school.SourceRowId, issue.SourceRowId);
            var error = Assert.Single(plan.Candidates, c => c.Table == "SBR_IMPORT_ERROR" && Equals(c.Values["COMMENT"], "無校本部"));
            Assert.Equal(school.Key, error.Values["UNIVERSITY_KEY"]);
            Assert.Equal("", error.Values["DATA_KEY"]);
            Assert.Equal("ERROR_ADDRESS", error.Values["ERROR_DATA_KIND"]);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MissingOrRejectedMainCampusStillProducesOneSchoolIssue(bool rejected)
    {
        var p = ImportCandidateTests.Change(ImportCandidateTests.Fixture(), "校區", new()
        { ["校區分類"] = "校本部", ["校區名稱"] = new string('文', 1000) });
        if (!rejected) p = p with
        {
            Tables = p.Tables.Select(t => t.Schema.Name == "校區" ? new StandardSourceTable(t.Schema, []) : t).ToArray(),
            Origins = p.Origins.Where(x => x.Value.StandardSheet != "校區").ToDictionary(x => x.Key, x => x.Value)
        };
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_UNIVERSITY_AREA");
        Assert.Single(plan.Issues, i => i.Message == "無校本部");
        Assert.Contains(plan.Issues, i => i.Message == "無校區資料");
    }

    [Fact]
    public void AnotherSchoolsMainCampusCannotSatisfyTheMissingSchool()
    {
        var p = ImportCandidateTests.Change(ImportCandidateTests.Fixture(), "校區", new()
        { ["校區分類"] = "校本部", ["郵遞區號"] = "001234" });
        var school = p.Tables.Single(t => t.Schema.Name == "學校").Rows.Single();
        var other = new StandardSourceRow(school.Schema, school.RowNumber + 1,
            school.Schema.Headers.Select((h, i) => h switch
            { "來源列識別碼" => "other-school", "校庫學校唯一識別碼" => "other", _ => school.Values[i] }));
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        origins.Add(other.SourceRowId, origins[school.SourceRowId] with { SourceRowId = other.SourceRowId, StandardRow = other.RowNumber });
        p = p with
        {
            Tables = p.Tables.Select(t => t.Schema.Name == "學校" ? new StandardSourceTable(t.Schema, [school, other]) : t).ToArray(),
            Origins = origins
        };
        var plan = Build(p);
        Assert.Equal(2, plan.Candidates.Count(c => c.Table == "SYS_B_UNIVERSITY"));
        var issue = Assert.Single(plan.Issues, i => i.Message == "無校本部");
        Assert.Equal("other-school", issue.SourceRowId);
    }

    private static ImportCandidatePlan Build(VerifiedImportPackage p) =>
        new ImportCandidatePlanner(new ImportStorageContract()).Build(p, ImportCandidateTests.References(),
            ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
}
