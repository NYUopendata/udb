using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.UnitTests;

public sealed class DecimalPrecisionTests
{
    [Theory]
    [InlineData("12.4999999999999999999999999999")]
    [InlineData("-12.4999999999999999999999999999")]
    [InlineData("0.00000000000000000000000000001")]
    [InlineData("0.00000000000000000000000000015")]
    public void UnrepresentableValuesAreRejectedWithOriginalText(string raw)
    {
        var credit = CreditValue.Parse(raw); var duration = StudyDuration.Parse(raw);
        Assert.False(credit.HasValue); Assert.False(duration.HasValue);
        Assert.Equal(raw, credit.Raw); Assert.Equal(raw, duration.Raw);
        Assert.Contains(credit.Issues, i => i.Code == "CreditValue.Precision");
        Assert.Contains(duration.Issues, i => i.Code == "StudyDuration.Precision");
    }
    [Theory]
    [InlineData("2.5")]
    [InlineData("12.499999999999999999999999999")]
    [InlineData("79228162514264337593543950335")]
    [InlineData("-79228162514264337593543950335")]
    [InlineData("0.0000000000000000000000000001")]
    [InlineData("12.500000000000000000000000000000000000")]
    [InlineData("0.00000000000000000000000000000000000")]
    [InlineData("  +1,234.500  ")]
    [InlineData("1.5-")]
    public void ExactlyRepresentableValuesIncludingTrailingZeroesRemainAccepted(string raw)
    {
        Assert.True(CreditValue.Parse(raw).HasValue);
        Assert.True(StudyDuration.Parse(raw).HasValue);
    }
    [Theory]
    [InlineData("畢業學分", "CreditValue.Precision")]
    [InlineData("一般修業年限", "StudyDuration.Precision")]
    [InlineData("最高修業年限", "StudyDuration.Precision")]
    public void ProjectionRejectsBeforeStorageRounding(string column, string code)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "學制", new() { [column] = "12.4999999999999999999999999999" });
        var source = package.Tables.Single(t => t.Schema.Name == "學制").Rows.Single();
        var plan = new ImportCandidatePlanner(new ImportStorageContract()).Build(package, ImportCandidateTests.References(),
            ImportCandidateTests.Campuses(package), DateTimeOffset.UnixEpoch);
        Assert.Contains(plan.Issues, i => i.SourceRowId == source.SourceRowId && i.Code == code);
        Assert.DoesNotContain(plan.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == "SYS_B_DEP_DET");
        Assert.DoesNotContain(plan.Issues, i => i.SourceRowId == source.SourceRowId && i.Code == "Storage.DecimalRounding");
    }
}
