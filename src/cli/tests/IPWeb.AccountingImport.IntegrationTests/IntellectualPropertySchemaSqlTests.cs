using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class IntellectualPropertySchemaSqlTests
{
    [LocalSqlTheory]
    [InlineData("ALTER COLUMN DOLLAR numeric(20,0) NOT NULL")]
    [InlineData("ALTER COLUMN DOLLAR numeric(19,2) NOT NULL")]
    [InlineData("ALTER COLUMN DOLLAR numeric(20,2) NULL")]
    [InlineData("ALTER COLUMN COMMENT varchar(399) NULL")]
    [InlineData("ALTER COLUMN KIND nvarchar(50) NOT NULL")]
    [InlineData("ALTER COLUMN KIND varchar(50) COLLATE Latin1_General_CI_AS NOT NULL")]
    [InlineData("DROP COLUMN REPRESENTATIVE_UNIT")]
    [InlineData("ADD EXTRA int NULL")]
    public void Schema_drift_keeps_sequence_and_existing_rows_unchanged(string alteration)
    {
        using var db = CreateDatabase();
        Import(db);
        db.Execute("ALTER TABLE dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS " + alteration);
        var before = db.Scalar<string>("SELECT * FROM dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS FOR JSON PATH,INCLUDE_NULL_VALUES");
        var error = Assert.Throws<AccountingImportException>(() => Import(db));
        Assert.Equal("TargetSchemaMismatch", Assert.Single(error.Issues).Code);
        Assert.Equal(1, db.Scalar<long>("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(before, db.Scalar<string>("SELECT * FROM dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS FOR JSON PATH,INCLUDE_NULL_VALUES"));
    }

    [LocalSqlTheory]
    [InlineData("numeric")]
    [InlineData("decimal")]
    public void Exact_fractional_amounts_survive_two_imports_with_server_identity(string amountType)
    {
        using var db = CreateDatabase(amountType);
        Assert.Equal(1, Import(db).CommittedRowCount);
        Assert.Equal(1, Import(db).CommittedRowCount);
        using var connection = new SqlConnection(db.ConnectionString);
        var rows = connection.Query<(int Id, string Key, decimal Amount)>(
            "SELECT RPT_SEQ,INTELLECTUAL_KEY,DOLLAR FROM dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS ORDER BY RPT_SEQ").ToArray();
        Assert.Equal(new[] {101,104}, rows.Select(x => x.Id));
        Assert.Equal(new[] {"000000000001","000000000002"}, rows.Select(x => x.Key));
        Assert.All(rows, x => Assert.Equal(1.25m, x.Amount));
    }

    private static LocalSqlDatabase CreateDatabase(string amountType = "numeric")
    {
        var db = new LocalSqlDatabase();
        try
        {
            db.CreateSequence(0);
            db.Execute($"""
                CREATE TABLE dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS (
                  RPT_SEQ int IDENTITY(101,3) NOT NULL PRIMARY KEY,
                  INTELLECTUAL_KEY varchar(12) NOT NULL, INTELLECTUAL_SERIAL_KEY int NOT NULL,
                  DATA_SOURCE varchar(12) NOT NULL, YEAR int NOT NULL, UNIVERSITY_KEY varchar(12) NOT NULL,
                  ORGANIZE varchar(12) NULL, DOLLAR {amountType}(20,2) NOT NULL,
                  HAVE_DATA varchar(1) NOT NULL, ACTIVE varchar(1) NOT NULL,
                  TRX_DATE varchar(19) NOT NULL, TRX_USER_KEY varchar(12) NOT NULL,
                  TRX_USER_SERIAL_KEY int NOT NULL, KIND varchar(50) NOT NULL,
                  COMMENT varchar(400) NULL, REPRESENTATIVE_UNIT varchar(100) NULL);
                """);
            return db;
        }
        catch { db.Dispose(); throw; }
    }

    private static IntellectualPropertyPersistenceResult Import(LocalSqlDatabase db)
    {
        var row = new IntellectualPropertyDataModel(0,"000000000000",1,"HEDB",113,"UNI","A",1.25m,
            "Y","N","2026/10/21 00:00:00","Robot",1,"Cash","-","學校");
        return new SqlIntellectualPropertyPersistence(new SqlAccountingDbContextFactory(db.ConnectionString),new DapperSysSequenceService(database: null))
            .Commit(new(false,[row],[]),new("source.xlsx",null,false,"json",null,ReportPersistenceTarget.Mssql));
    }
}
