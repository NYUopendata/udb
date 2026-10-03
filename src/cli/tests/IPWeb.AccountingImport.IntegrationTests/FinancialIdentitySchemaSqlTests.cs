using Dapper;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class FinancialIdentitySchemaSqlTests
{
    /// <summary>Owned databases preserve the accounting collation and Chinese varchar values independently of the server default.</summary>
    [LocalSqlFact]
    public void Owned_database_uses_accounting_collation_and_preserves_Chinese_varchar()
    {
        using var db = new LocalSqlDatabase();
        Assert.Equal("Chinese_Taiwan_Stroke_CI_AS", db.Scalar<string>("SELECT CONVERT(varchar(128),DATABASEPROPERTYEX(DB_NAME(),'Collation'))"));
        db.CreateFinancialTables();
        Assert.Equal("Chinese_Taiwan_Stroke_CI_AS", db.Scalar<string>("SELECT collation_name FROM sys.columns WHERE object_id=OBJECT_ID('dbo.ACCOUNTING_FINANCIAL_SITUATION') AND name='RESULT'"));
        Assert.Equal("學校查核結果", db.Scalar<string>("SELECT CONVERT(varchar(40),N'學校查核結果')"));
    }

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
