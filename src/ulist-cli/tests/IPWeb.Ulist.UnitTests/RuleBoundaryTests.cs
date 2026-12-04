using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.UnitTests;

public sealed class RuleBoundaryTests
{
    [Fact]
    public void DepartmentManager_PreservesAnyShortCircuitBeforeNull()
    {
        DepartmentProgram recruiting = new("Y", "一般系所");
        DepartmentProgram missing = new(null, "一般系所");
        Assert.Equal(RuleOutcome.Violated, DepartmentManagerCanNotBeEmpty.Apply(false, [recruiting, missing]).Outcome);
        Assert.Equal(RuleOutcome.Indeterminate, DepartmentManagerCanNotBeEmpty.Apply(false, [missing, recruiting]).Outcome);
        Assert.Equal(RuleOutcome.NotApplicable, DepartmentManagerCanNotBeEmpty.Apply(false, []).Outcome);
    }

    [Theory]
    [InlineData(true, true, "學院", RuleOutcome.Passed)]
    [InlineData(false, false, "學院", RuleOutcome.NotApplicable)]
    [InlineData(false, true, "學院", RuleOutcome.Violated)]
    [InlineData(false, true, "不分院", RuleOutcome.NotApplicable)]
    [InlineData(false, true, null, RuleOutcome.Indeterminate)]
    public void CollegeManager_RequiresManagerOnlyForRecruitingCollege(bool hasManager, bool hasRecruitingDepartment, string? name, RuleOutcome expected)
    {
        var result = CollegeManagerCanNotBeEmpty.Apply(hasManager, hasRecruitingDepartment, name);
        Assert.Equal(expected, result.Outcome);
        if (expected == RuleOutcome.Violated) Assert.Equal("ERROR_COL_M", Assert.Single(result.Issues).ErrorKind);
    }

    [Fact]
    public void Duration_NullCommentRetainsEarlierIssuesWithoutClaimingPassed()
    {
        var result = ImportDurationValidation.Apply("Y", 0, 0, 0, null);
        Assert.Equal(RuleOutcome.Indeterminate, result.Outcome);
        Assert.Equal(5, result.Issues.Count(i => i.ErrorKind == "ERROR_DEP_DET"));
        Assert.Equal("DATA_INDETERMINATE", result.Issues.Last().ErrorKind);
    }
}
