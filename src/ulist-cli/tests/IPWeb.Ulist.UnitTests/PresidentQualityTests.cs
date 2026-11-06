using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.UnitTests;

public sealed class PresidentQualityTests
{
    [Theory]
    [InlineData("President")]
    [InlineData("V_President")]
    public void ValidPresidentHasNoQualityIssues(string role)
    {
        var phone = TelecomNumber.Parse("02", "12345678", "").Value;
        Assert.Empty(TeacherImportQuality.Apply(new("University", role, "王大明", "-", phone, phone, "a@example.test")));
    }

    [Theory]
    [InlineData("校長", "President", false)]
    [InlineData("副校長", "V_President", false)]
    [InlineData("校長", "President", true)]
    [InlineData("副校長", "V_President", true)]
    [InlineData("代理校長", "President", true)]
    [InlineData("學術副校長", "V_President", true)]
    public void PresidentIssuesAccumulateAndProduceSeparateErrorRows(string title, string role, bool badName)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "行政主管", new()
        {
            ["職稱"] = title, ["教師姓名"] = badName ? "王?明" : "王大明",
            ["電話區碼"] = "02", ["電話號碼"] = "1",
            ["傳真區碼"] = "02", ["傳真號碼"] = "2", ["電子郵件"] = "invalid"
        });
        var id = package.Tables.Single(t => t.Schema.Name == "行政主管").Rows.Single().SourceRowId;
        var plan = ImportProjectionTests.Plan(package);
        var teacher = Assert.Single(plan.Candidates, c => c.SourceRowId == id && c.Table == "SYS_B_TEACHER");
        Assert.Equal(role, teacher.Values["TEACHER_TYPE"]);
        var expected = badName ? new[] { "ERROR_FAX", "ERROR_MAIL", "ERROR_PHONE", "ERROR_STRING" }
            : new[] { "ERROR_FAX", "ERROR_MAIL", "ERROR_PHONE" };
        var issues = plan.Issues.Where(i => i.SourceRowId == id && i.Code == "LegacyTeacherQuality").ToArray();
        Assert.Equal(expected, issues.Select(i => i.LegacyKind).OrderBy(k => k).ToArray());
        Assert.All(issues, i => Assert.Equal("U_MANAGER", i.LegacyForm));
        var errors = plan.Candidates.Where(c => c.SourceRowId == id && c.Table == "SBR_IMPORT_ERROR").ToArray();
        Assert.Equal(expected, errors.Select(c => (string)c.Values["ERROR_DATA_KIND"]!).OrderBy(k => k).ToArray());
        Assert.All(errors, c =>
        {
            Assert.Equal(teacher.Key, c.Values["DATA_KEY"]);
            Assert.Equal("SYS_B_UNI_TEA", c.Values["TABLE_NAME"]);
            Assert.Equal("U_MANAGER", c.Values["ERROR_DATA_FORM"]);
        });
    }
}
