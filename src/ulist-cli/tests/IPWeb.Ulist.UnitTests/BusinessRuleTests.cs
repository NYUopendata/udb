using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.UnitTests;

public sealed class BusinessRuleTests
{
    [Theory]
    [InlineData(true, "Y", "一般系所", RuleOutcome.Passed)]
    [InlineData(false, "Y", "一般系所", RuleOutcome.Violated)]
    [InlineData(false, "Y", "院設班別/學位學程", RuleOutcome.Violated)]
    [InlineData(false, "N", "一般系所", RuleOutcome.NotApplicable)]
    [InlineData(false, "Y", "", RuleOutcome.NotApplicable)]
    [InlineData(false, null, "一般系所", RuleOutcome.Indeterminate)]
    public void DepartmentManager_UsesStopAndCategory(bool manager, string? stop, string category, RuleOutcome expected)
    {
        var result = DepartmentManagerCanNotBeEmpty.Apply(manager, [new(stop, category)]);
        Assert.Equal(expected, result.Outcome);
        if (expected == RuleOutcome.Violated) Assert.Equal("ERROR_DEP_M", Assert.Single(result.Issues).ErrorKind);
        else Assert.Empty(result.Issues);
    }

    [Theory]
    [InlineData("Y", 0, 0, 0, "", 6)] [InlineData("Y", 0, 0, 0, "不分系", 5)]
    [InlineData("Y", 4, 6, 0, "不分", 1)] [InlineData("Y", 4, 6, 0, "", 2)]
    [InlineData("Y", 4, 6, 128, "", 0)] [InlineData("N", 0, 0, 0, "", 0)]
    public void ImportDuration_RetainsEveryLegacyIssue(string stop, int year, int maxYear, int credit, string comment, int count)
    {
        var result = ImportDurationValidation.Apply(stop, year, maxYear, credit, comment);
        Assert.Equal(count, result.Issues.Count);
        Assert.Equal(count > 0 ? RuleOutcome.Violated : stop == "Y" ? RuleOutcome.Passed : RuleOutcome.NotApplicable, result.Outcome);
        Assert.Equal(count, result.Issues.Select(x => x.CheckId).Distinct().Count());
        Assert.All(result.Issues, i => Assert.Equal("ERROR_DEP_DET", i.ErrorKind));
    }

    [Theory]
    [InlineData("", "系", "", ErrorReportEligibility.Included)]
    [InlineData("不分系", "系", "", ErrorReportEligibility.ExcludedUndeclaredDepartment)]
    [InlineData("", "不分系", "", ErrorReportEligibility.ExcludedUndeclaredDepartment)]
    [InlineData("", "系", "不分系", ErrorReportEligibility.ExcludedUndeclaredDepartment)]
    [InlineData("", "系", "不分", ErrorReportEligibility.Included)]
    [InlineData(null, "系", "", ErrorReportEligibility.ExcludedSqlNull)]
    public void DurationReport_DistinguishesSqlNull(string? additional, string name, string comment, ErrorReportEligibility expected)
        => Assert.Equal(expected, DurationErrorReportEligibility.Apply(additional, name, comment));

    [Theory]
    [InlineData("是", "本列姓名", "", "本列姓名")]
    [InlineData("Y", "本列姓名", "其他姓名", "本列姓名")]
    [InlineData("N", "本列姓名", "", "無")]
    [InlineData("否", "本列姓名", "原欄姓名", "原欄姓名")]
    public void ActingManager_UsesOwnNameWhenYes(string flag, string name, string other, string expected)
        => Assert.Equal(expected, ActingManagerUsesOwnName.Apply(YesOrNo.Parse(flag).Value!, PersonName.Parse(name).Value!, other));
}
