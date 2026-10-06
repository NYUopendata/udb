using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatForeignStudentStatisticsReportMasterResolverTests
{
    /// <summary>測試目標：QueryService 的唯讀結果由 resolver 處理鍵值，並原樣傳入查詢條件。</summary>
    [Fact]
    public void Resolver_consumes_query_dto_and_trims_key()
    {
        var query = new StubQuery("  MASTER  ");
        Assert.Equal("MASTER", new DapperStatForeignStudentStatisticsRptMstKeyResolver(query).Resolve("114", "1", 7));
        Assert.Equal(("114", "1"), query.Parameters);
    }

    /// <summary>測試目標：查無資料及空白鍵值均保留原錯誤碼與來源欄列歸屬。</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Resolver_reports_missing_key(string? key)
    {
        var ex = Assert.Throws<StatForeignStudentStatisticsImportException>(() =>
            new DapperStatForeignStudentStatisticsRptMstKeyResolver(new StubQuery(key)).Resolve("114", "1", 7));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal("ReportMasterLookupNotFound", issue.Code);
        Assert.Equal(7, issue.SourceRowNumber);
        Assert.Equal("Year", issue.Field);
    }

    /// <summary>測試目標：資料查詢失敗由 resolver 對應既有業務錯誤，保留來源欄列。</summary>
    [Fact]
    public void Resolver_reports_query_failure()
    {
        var ex = Assert.Throws<StatForeignStudentStatisticsImportException>(() =>
            new DapperStatForeignStudentStatisticsRptMstKeyResolver(new StubQuery(null, true)).Resolve("114", "1", 7));
        var issue = Assert.Single(ex.Issues);
        Assert.Equal("ReportMasterLookupUnavailable", issue.Code);
        Assert.Equal(7, issue.SourceRowNumber);
        Assert.Equal("Year", issue.Field);
        Assert.Equal("lookup failed", issue.Message);
    }

    private sealed class StubQuery(string? key, bool fail = false) : IStatForeignStudentStatisticsReportMasterQueryService
    {
        public (string Year, string Semester) Parameters { get; private set; }
        public StatForeignStudentStatisticsReportMasterKeyDto? GetReportMasterKey(string year, string semester)
        {
            Parameters = (year, semester);
            if (fail) throw new IOException("lookup failed");
            return key is null ? null : new(key);
        }
    }
}
