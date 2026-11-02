using IPWeb.Ulist.Domain.Rules;
using Xunit;
namespace IPWeb.Ulist.UnitTests;

public sealed class ExpertiseDifferenceTests
{
    [Theory]
    [InlineData("專長", "專長", true, false, "Equal")]
    [InlineData("新專長", "舊專長", false, true, "Changed")]
    [InlineData("專長", null, null, true, "HistoricalNullOrUnmatched")]
    [InlineData(null, null, null, true, "HistoricalNullOrUnmatched")]
    [InlineData(null, "舊專長", null, false, "CurrentNullSqlUnknown")]
    [InlineData("AI ", "ai", true, false, "Equal")]
    [InlineData("", "", true, false, "Equal")]
    public void LegacySqlTruthTableIsPreserved(string? current,string? previous,bool? equals,bool selected,string reason)
        => Assert.Equal(new(selected,reason),ExpertiseDifference.Apply(current,previous,equals));
}
