using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class UniversityLookupTests
{
    [Fact]
    public void DapperUniversityKeyResolver_resolves_current_non_old_university_key()
    {
        var resolver = new DapperUniversityKeyResolver(
        [
            new UniversityDto("私立", "一般大學", "UNI-KEY-1", "0001", "測試大學", IsOld: false, State: "CURRENT"),
        ]);

        var key = resolver.Resolve("0001", sourceRowNumber: 2);

        Assert.Equal("UNI-KEY-1", key);
        Assert.Equal("Dapper", resolver.Mode);
    }

    [Fact]
    public void DapperUniversityKeyResolver_ignores_old_university_records()
    {
        var resolver = new DapperUniversityKeyResolver(
        [
            new UniversityDto("私立", "一般大學", "OLD-KEY", "0001", "舊大學", IsOld: true, State: "CURRENT"),
        ]);

        var exception = Assert.Throws<CashFlowsImportException>(() => resolver.Resolve("0001", sourceRowNumber: 2));

        Assert.Contains(exception.Issues, issue => issue.Code == "UniversityLookupNotFound");
    }
}
