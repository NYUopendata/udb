using Dapper;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialIdentitySchemaSqlTests
{
    [LocalSqlFact]
    public void Financial_main_uses_independent_database_identity()
    {
        using var db = new LocalSqlDatabase();
        db.CreateFinancialTables();
        using var connection = new SqlConnection(db.ConnectionString);
        Assert.Equal(1, connection.ExecuteScalar<int>("SELECT COLUMNPROPERTY(OBJECT_ID('dbo.ACCOUNTING_FINANCIAL_SITUATION'),'RPT_SEQ','IsIdentity')"));
        Assert.Equal(101, connection.ExecuteScalar<int>("SELECT CONVERT(int,seed_value) FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.ACCOUNTING_FINANCIAL_SITUATION')"));
        Assert.Equal(3, connection.ExecuteScalar<int>("SELECT CONVERT(int,increment_value) FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.ACCOUNTING_FINANCIAL_SITUATION')"));
    }
}
