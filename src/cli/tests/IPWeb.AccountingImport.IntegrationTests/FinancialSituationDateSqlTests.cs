using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Queries;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialSituationDateSqlTests
{
    /// <summary>D01：查詢保留已儲存的日期字串，交易結束後復原測試修改。</summary>
    [FinancialSituationLocalSqlFact]
    public void Existing_audit_date_is_returned_verbatim()
    {
        var value = Environment.GetEnvironmentVariable("IPWEB_FINANCIAL_DATE_TEST_CONNECTION")!;
        var settings = new SqlConnectionStringBuilder(value);
        Assert.Equal("127.0.0.1,14341", settings.DataSource);
        Assert.Equal("IPWEB_ACCOUNTING_SH01_FINANCIAL_SITUATION", settings.InitialCatalog);
        using var context = new SqlAccountingDbContext(value);
        var row = context.Connection.QuerySingle<(string Key, int Serial, int Year, string UniversityKey)>(
            "SELECT TOP 1 FINANCIAL_SITUATION_KEY, FINANCIAL_SITUATION_SERIAL_KEY, YEAR, UNIVERSITY_KEY FROM dbo.ACCOUNTING_FINANCIAL_SITUATION WHERE ACTIVE='N' ORDER BY FINANCIAL_SITUATION_KEY",
            transaction: context.Transaction);
        const string expected = "2026/01/02 03:04:05";
        Assert.Equal(1, context.Connection.Execute(
            "UPDATE dbo.ACCOUNTING_FINANCIAL_SITUATION SET TRX_DATE=@Date WHERE FINANCIAL_SITUATION_KEY=@Key AND FINANCIAL_SITUATION_SERIAL_KEY=@Serial",
            new { Date = expected, row.Key, row.Serial }, context.Transaction));
        var found = new SqlFinancialSituationQueryService().FindByYearAndUniversity(context, row.Year, row.UniversityKey);
        Assert.Equal(expected, Assert.Single(found, r => r.FinancialSituationKey == row.Key && r.SerialKey == row.Serial).TrxDate);
        // No commit: disposal rolls back the fixture update, including on assertion failure.
    }
}

public sealed class FinancialSituationLocalSqlFactAttribute : FactAttribute
{
    public FinancialSituationLocalSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IPWEB_FINANCIAL_DATE_TEST_CONNECTION")))
            Skip = "Requires the isolated financial-situation DB on port 14341.";
    }
}
