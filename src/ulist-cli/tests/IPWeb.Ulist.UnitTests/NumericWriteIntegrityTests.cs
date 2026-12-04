using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class NumericWriteIntegrityTests
{
    private static VerifiedImportPackage Package(string? credit, string? required = "4", string? maximum = "6") =>
        ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "學制", new()
        { ["學制狀態"] = "Y", ["畢業學分"] = credit, ["一般修業年限"] = required, ["最高修業年限"] = maximum });
    private static ImportCandidatePlan Build(VerifiedImportPackage p) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);

    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData("-")] [InlineData(" NULL ")]
    public void MissingNumericValuesStayNullAndRemainVisibleForReview(string? marker)
    {
        var p = Package(marker, marker, marker); var plan = Build(p);
        var candidate = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        foreach (var column in new[] { "REQUIRED_CREDIT", "REQUIRED_YEAR", "MAX_REQUIRED_YEAR" }) Assert.Null(candidate.Values[column]);
        Assert.Equal(3, plan.Issues.Count(i => i.CheckId?.EndsWith("-missing", StringComparison.Ordinal) == true));
    }
    [Theory]
    [InlineData("無")] [InlineData("abc")] [InlineData("NaN")]
    public void ArbitraryTextIsNotTreatedAsMissing(string input)
    {
        var plan = Build(Package(input));
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Contains(plan.Issues, i => i.Code == "CreditValue.Format");
    }
    [Fact]
    public void ZeroIsRetainedAsZero()
    {
        var plan = Build(Package("0"));
        Assert.Equal(0m, Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEP_DET").Values["REQUIRED_CREDIT"]);
    }
    [Theory]
    [InlineData("2.5", "4", "6", "REQUIRED_CREDIT")]
    [InlineData("128", "2.5", "6", "REQUIRED_YEAR")]
    [InlineData("128", "4", "5.5", "MAX_REQUIRED_YEAR")]
    public void ValuesThatLoseFractionalDigitsCannotBeWritten(string credit, string required, string maximum, string column)
    {
        var plan = Build(Package(credit, required, maximum));
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Contains(plan.Issues, i => i.Code == "Storage.DecimalScale" && i.Column == column && i.Disposition == "Rejected");
    }
    [Fact]
    public void SameProgramWithConflictingCreditIsNotSilentlyChosenOrDuplicated()
    {
        var p = Package("NULL");
        var t = p.Tables.Single(t => t.Schema.Name == "學制"); var first = t.Rows.Single();
        var second = new StandardSourceRow(first.Schema, first.RowNumber + 1, first.Schema.Headers.Select((h, i) =>
            h == "來源列識別碼" ? "second-program" : h == "畢業學分" ? "128" : first.Values[i]));
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        origins[second.SourceRowId] = origins[first.SourceRowId] with { SourceRowId = second.SourceRowId, StandardRow = second.RowNumber };
        p = p with { Origins = origins, Tables = p.Tables.Select(x => x == t ? new StandardSourceTable(t.Schema, [first, second]) : x).ToArray() };
        var plan = Build(p);
        Assert.DoesNotContain(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Equal(2, plan.Issues.Count(i => i.Code == "Program.ConflictingValues"));
    }
}
