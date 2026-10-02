using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialSituationDateSqlTests
{
    /// <summary>查詢保留已儲存的日期字串，交易結束後復原測試修改。</summary>
    [LocalSqlFact]
    public void Existing_audit_date_is_returned_verbatim()
    {
        using var database = new LocalSqlDatabase();
        database.CreateFinancialTables();
        const string original = "2025/01/02 03:04:05";
        database.Execute("""
            INSERT dbo.ACCOUNTING_FINANCIAL_SITUATION VALUES
            (0,'DATE00000001',1,114,'ACCOUNTING','SCHOOL','113','NONE',NULL,1,NULL,NULL,'Y','N',@original,'Robot',1);
            """, new { original });
        const string expected = "2026/01/02 03:04:05";
        using (var context = new SqlAccountingDbContext(database.ConnectionString))
        {
            Assert.Equal(1, context.Connection.Execute(
                "UPDATE dbo.ACCOUNTING_FINANCIAL_SITUATION SET TRX_DATE=@Date WHERE FINANCIAL_SITUATION_KEY='DATE00000001' AND FINANCIAL_SITUATION_SERIAL_KEY=1",
                new { Date = expected }, context.Transaction));
            var found = new SqlFinancialSituationQueryService().FindByYearAndUniversity(context, 114, "SCHOOL");
            Assert.Equal(expected, Assert.Single(found).TrxDate);
        }
        Assert.Equal(original, database.Scalar<string>("SELECT TRX_DATE FROM dbo.ACCOUNTING_FINANCIAL_SITUATION"));
    }
}
