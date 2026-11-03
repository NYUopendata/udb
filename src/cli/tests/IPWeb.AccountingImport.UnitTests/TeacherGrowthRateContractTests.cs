using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherGrowthRateContractTests
{
    [Fact]
    public void T6_01_unapproved_source_hash_is_rejected()
    {
        var accepted = new TeacherGrowthRateContractBoundary().IsApprovedSource(
            new string('0', 64), TeacherGrowthRateContractBoundary.ApprovedConfigSha256,
            TeacherGrowthRateContractBoundary.ApprovedConfigId);
        Assert.False(accepted);
    }

    [Fact]
    public void T6_02_wrong_same_width_header_is_rejected()
    {
        var headers = TeacherGrowthRateContractBoundary.Headers.ToArray();
        headers[3] = "學校代號";
        Assert.False(new TeacherGrowthRateContractBoundary().HasExpectedHeaders(headers));
    }

    [Fact]
    public void T6_03_percentages_preserve_114_source_values_without_recalculation()
    {
        var row = Assert.Single(new TeacherGrowthRateContractBoundary().ApplyBusinessRules([
            SourceRow(currentCount: "720", nearly1Count: "722", currentRate: "-0.28",
                nearly1Rate: "-0.96", nearly2Rate: "-0.82")]));
        Assert.Equal(-0.28m, row.CurrentRate);
        Assert.Equal(-0.96m, row.Nearly1Rate);
        Assert.Equal(-0.82m, row.Nearly2Rate);
    }

    [Fact]
    public void T6_04_1R10_source_values_and_zeroes_are_preserved()
    {
        var row = Assert.Single(new TeacherGrowthRateContractBoundary().ApplyBusinessRules([
            SourceRow(universityId: "1R10", currentCount: "7", nearly1Count: "3",
                nearly2Count: "0", nearly3Count: "0", currentRate: "133.33",
                nearly1Rate: "0", nearly2Rate: "0")]));
        Assert.Equal(7, row.CurrentCount);
        Assert.Equal(3, row.Nearly1Count);
        Assert.Equal(114, row.Year);
        Assert.Equal("1R10", row.UniversityId);
        Assert.Equal(0, row.Nearly2Count);
        Assert.Equal(0, row.Nearly3Count);
        Assert.Equal(0m, row.Nearly1Rate);
        Assert.Equal(0m, row.Nearly2Rate);
        Assert.Equal("STAT", row.DataSource);
        Assert.Equal("Full", row.Regular);
        Assert.Equal("Y", row.HaveData);
        Assert.Equal("N", row.Active);
    }

    [Fact]
    public void T6_05_duplicate_school_in_source_rejects_whole_batch()
    {
        Assert.Throws<InvalidDataException>(() => new TeacherGrowthRateContractBoundary().ApplyBusinessRules([
            SourceRow(), SourceRow(rowNumber: 3)]));
    }

    [Fact]
    public void T6_06_existing_same_year_source_school_regular_is_duplicate()
    {
        var existing = new[] { (Year: 114, DataSource: "STAT", UniversityKey: "key1", Regular: "Full") };
        Assert.True(new TeacherGrowthRateContractBoundary().IsExistingBatchDuplicate(
            114, "STAT", "key1", "Full", existing));
    }

    private static TeacherGrowthRateSourceRow SourceRow(
        int rowNumber = 2, string universityId = "0001",
        string currentCount = "720", string nearly1Count = "722",
        string nearly2Count = "729", string nearly3Count = "735",
        string currentRate = "-0.28", string nearly1Rate = "-0.96",
        string nearly2Rate = "-0.82")
        => new(rowNumber, "114", universityId,
            currentCount, nearly1Count, nearly2Count, nearly3Count,
            currentRate, nearly1Rate, nearly2Rate);
}
