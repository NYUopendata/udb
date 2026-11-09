using IPWeb.Ulist.Domain.Rules;

namespace IPWeb.Ulist.UnitTests;

public sealed class AirUniversityCollegeManagerTests
{
    [Theory]
    [InlineData(false, "Violated")]
    [InlineData(true, "NotApplicable")]
    public void AirUniversityCollegeNeedsNoCollegeManager(bool air, string outcome) =>
        Assert.Equal(outcome, CollegeManagerCanNotBeEmpty.Apply(false, true, "國立空中大學(學院)", air).Outcome.ToString());
}
