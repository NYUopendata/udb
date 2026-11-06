using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.UnitTests;

public sealed class CollegeTeacherQualityTests
{
    [Theory]
    [InlineData("王大明", "物理", 0)]
    [InlineData("王?明", "物理", 1)]
    [InlineData("王大明", "物理?", 1)]
    [InlineData("王?明", "物理?", 2)]
    public void CollegeTeacherIssuesReachSeparateErrorCandidates(string name, string expertise, int count)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "院聘教師",
            new() { ["教師姓名"] = name, ["學術專長"] = expertise });
        var id = package.Tables.Single(t => t.Schema.Name == "院聘教師").Rows.Single().SourceRowId;
        var plan = ImportProjectionTests.Plan(package);
        var teacher = Assert.Single(plan.Candidates, c => c.SourceRowId == id && c.Table == "SYS_B_TEACHER");
        var expected = new List<string>();
        if (name.Contains('?')) expected.Add("學院聘教師姓名亂碼");
        if (expertise.Contains('?')) expected.Add("學院聘教師學術專長亂碼");
        Assert.Equal(count, expected.Count);
        Assert.Equal(expected.Order(), plan.Issues.Where(i => i.SourceRowId == id && i.Code == "LegacyTeacherQuality")
            .Select(i => i.Message).Order());
        var errors = plan.Candidates.Where(c => c.SourceRowId == id && c.Table == "SBR_IMPORT_ERROR").ToArray();
        Assert.Equal(expected.Order(), errors.Select(c => (string)c.Values["COMMENT"]!).Order());
        Assert.All(errors, c =>
        {
            Assert.Equal(teacher.Key, c.Values["DATA_KEY"]);
            Assert.Equal("SYS_B_COL_TEA", c.Values["TABLE_NAME"]);
            Assert.Equal("C_TEACHER", c.Values["ERROR_DATA_FORM"]);
            Assert.Equal("ERROR_STRING", c.Values["ERROR_DATA_KIND"]);
        });
    }

    [Fact]
    public void EmptyExpertiseIsReportedByQualityRule()
    {
        var issue = Assert.Single(TeacherImportQuality.Apply(new("College", "Teacher", "王大明", "", null, null, null)));
        Assert.Equal("teacher-expertise", issue.CheckId);
    }

    [Fact]
    public void NameUnreadableExpertiseAndLengthAccumulateIndependently()
    {
        var issues = TeacherImportQuality.Apply(new("College", "Teacher", "王?明", new string('文', 35) + "?", null, null, null));
        Assert.Equal(new[] { "teacher-name", "teacher-expertise", "approved-reporting-length" }, issues.Select(i => i.CheckId));
    }
}
