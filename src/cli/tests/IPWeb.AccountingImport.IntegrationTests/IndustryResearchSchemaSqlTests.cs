using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class IndustryResearchSchemaSqlTests
{
    /// <summary>Nonidentity schema must fail before allocating keys or attempting a bulk insert.</summary>
    [Research1SqlFact]
    public void Nonidentity_target_is_rejected_without_sequence_or_rows()
    {
        using var db=new CaseDatabase(identity:false);
        var error=Assert.Throws<AccountingImportException>(()=>db.Import());
        Assert.Equal("TargetSchemaMismatch",Assert.Single(error.Issues).Code);
        Assert.Equal(0,db.Scalar("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(0,db.Scalar("SELECT COUNT(*) FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT"));
    }

    /// <summary>Decimal drift is rejected before any business sequence change.</summary>
    [Research1SqlFact]
    public void Wrong_decimal_precision_is_rejected_without_sequence_or_rows()
    {
        using var db=new CaseDatabase();
        db.Execute("ALTER TABLE dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT ALTER COLUMN NT decimal(11,0) NOT NULL");
        var error=Assert.Throws<AccountingImportException>(()=>db.Import());
        Assert.Equal("TargetSchemaMismatch",Assert.Single(error.Issues).Code);
        Assert.Equal(0,db.Scalar("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(0,db.Scalar("SELECT COUNT(*) FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT"));
    }

    /// <summary>Valid schema delegates identity to SQL Server across repeated imports, independently of business keys.</summary>
    [Research1SqlFact]
    public void Valid_schema_generates_identity_and_business_keys_independently()
    {
        using var db=new CaseDatabase();
        var first=db.Import();var second=db.Import();
        Assert.Equal(2,first.CommittedRowCount);Assert.Equal(2,second.CommittedRowCount);
        using var connection=new SqlConnection(db.ConnectionString);
        var rows=connection.Query<(int Id,string Key)>("SELECT RPT_SEQ,RESEARCH_PROJECT_KEY FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT ORDER BY RPT_SEQ").ToArray();
        Assert.Equal(new[]{101,104,107,110},rows.Select(x=>x.Id));
        Assert.Equal(new[]{"000000000001","000000000002","000000000003","000000000004"},rows.Select(x=>x.Key));
        Assert.Equal(4,db.Scalar("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
    }

    /// <summary>A late bulk failure rolls back rows and sequence; retry tolerates database identity gaps.</summary>
    [Research1SqlFact]
    public void Bulk_failure_preserves_existing_rows_and_sequence_then_retry_succeeds()
    {
        using var db=new CaseDatabase();
        db.Import();
        var before=db.Snapshot();
        db.Execute("ALTER TABLE dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT WITH NOCHECK ADD CONSTRAINT CK_review_failure CHECK (NT<>2)");
        Assert.Throws<SqlException>(()=>db.Import());
        Assert.Equal(before,db.Snapshot());
        Assert.Equal(2,db.Scalar("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        db.Execute("ALTER TABLE dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT DROP CONSTRAINT CK_review_failure");
        Assert.Equal(2,db.Import().CommittedRowCount);
        Assert.Equal(4,db.Scalar("SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT'"));
        Assert.Equal(4,db.Scalar("SELECT COUNT(DISTINCT RPT_SEQ) FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT"));
        Assert.Equal(0,db.Scalar("SELECT COUNT(*) FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT WHERE (RPT_SEQ-101)%3<>0"));
    }

    private sealed class CaseDatabase : IDisposable
    {
        private readonly string name="IPWEB_RESEARCH1_REVIEW_"+Guid.NewGuid().ToString("N");
        private readonly string admin;
        public string ConnectionString { get; }
        public CaseDatabase(bool identity=true)
        {
            var settings=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("IPWEB_RESEARCH1_TEST_CONNECTION"));
            // Validate before opening any connection; never fall back to production settings.
            if(settings.DataSource!="127.0.0.1,14363"||settings.InitialCatalog!="IPWEB_RESEARCH_REAL_20261005")
                throw new InvalidOperationException("Explicit research acceptance loopback connection required.");
            settings.InitialCatalog="master";admin=settings.ConnectionString;
            using(var connection=new SqlConnection(admin))
                connection.Execute($"CREATE DATABASE [{name}] COLLATE Chinese_Taiwan_Stroke_CI_AS");
            settings.InitialCatalog=name;ConnectionString=settings.ConnectionString;
            try
            {
                Execute($"""
                    CREATE TABLE dbo.SYS_SEQ (ID varchar(12) NOT NULL PRIMARY KEY,NOW_VALUE int NOT NULL);
                    INSERT INTO dbo.SYS_SEQ VALUES ('SEQ_RPT',0);
                    CREATE TABLE dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT (
                      RPT_SEQ int {(identity?"IDENTITY(101,3)":"")} NOT NULL PRIMARY KEY,
                      RESEARCH_PROJECT_KEY varchar(12) NOT NULL, RESEARCH_PROJECT_SERIAL_KEY int NOT NULL,
                      DATA_SOURCE varchar(12) NOT NULL, YEAR int NOT NULL, UNIVERSITY_KEY varchar(12) NOT NULL,
                      FUND_CATEGORY varchar(12) NOT NULL, PROJECT_CATEGORY varchar(12) NOT NULL,
                      NT decimal(12,0) NOT NULL, HAVE_DATA varchar(1) NOT NULL, ACTIVE varchar(1) NOT NULL,
                      TRX_DATE varchar(19) NOT NULL, TRX_USER_KEY varchar(12) NOT NULL,
                      TRX_USER_SERIAL_KEY int NOT NULL, REPRESENTATIVE_UNIT varchar(100) NULL);
                    """);
            }
            catch { Dispose();throw; }
        }
        public IndustryResearchPersistenceResult Import()
        {
            var row=new IndustryResearchDataModel(0,"000000000000",1,"HEDB",113,"UNI","T","N",1,"Y","N","2026/10/06 00:00:00","Robot",1,"學校");
            var plan=new IndustryResearchWritePlan(false,row.TRX_DATE,[row,row with{NT=2,PROJECT_CATEGORY="A"}]);
            return new SqlIndustryResearchPersistence(new SqlAccountingDbContextFactory(ConnectionString),new DapperSysSequenceService(database: null))
                .Commit(plan,new("source.xlsx",null,false,"json",null,ReportPersistenceTarget.Mssql));
        }
        public void Execute(string sql) { using var connection=new SqlConnection(ConnectionString);connection.Execute(sql); }
        public int Scalar(string sql) { using var connection=new SqlConnection(ConnectionString);return connection.ExecuteScalar<int>(sql); }
        public string Snapshot()
        {
            using var connection=new SqlConnection(ConnectionString);
            return connection.ExecuteScalar<string>("SELECT (SELECT * FROM dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES)")!;
        }
        public void Dispose()
        {
            using var connection=new SqlConnection(admin);
            // Only the GUID-owned test database is removed; existing acceptance databases stay intact.
            connection.Execute($"ALTER DATABASE [{name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{name}]");
        }
    }
}

public sealed class Research1SqlFactAttribute : FactAttribute
{
    public Research1SqlFactAttribute()
    {
        if(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IPWEB_RESEARCH1_TEST_CONNECTION")))
            Skip="Requires explicit loopback research acceptance connection; each test owns a fresh database.";
    }
}
